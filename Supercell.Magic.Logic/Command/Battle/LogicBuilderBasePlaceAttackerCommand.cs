namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>The player places a troop or the hero of a camp in an attack on a Builder Base.</summary>
    public sealed class LogicBuilderBasePlaceAttackerCommand : LogicCommand
    {
        private int m_y;
        private LogicData m_slotData;
        private int m_x;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_y = stream.ReadVInt();
            this.m_slotData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BB_UNIT_SLOT) as LogicData;
            this.m_x = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_y);
            ByteStreamHelper.WriteDataReference(encoder, this.m_slotData);
            encoder.WriteVInt(this.m_x);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUILDER_BASE_PLACE_ATTACKER;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuilderBasePlaceAttackerCommand::execute (0x10082B3DC)
            if (!level.IsReadyForAttack())
            {
                return -1;
            }

            if (this.m_slotData == null)
            {
                return -2;
            }

            if (level.GetVillageType() != 1 || level.GetValue1296() != null)
            {
                return -3;
            }

            if (this.m_x < 0 || this.m_x >= level.GetWidth() || this.m_y < 0 || this.m_y >= level.GetHeight())
            {
                return -5;
            }

            int tileX = this.m_x >> 9;
            int tileY = this.m_y >> 9;

            LogicTileMap tileMap = level.GetTileMap(level.GetStage());

            if (tileMap.GetTile(tileX, tileY) == null)
            {
                return -5;
            }

            if (!tileMap.IsPassablePathFinder(this.m_x >> 8, this.m_y >> 8))
            {
                return -4;
            }

            if (!tileMap.IsValidAttackPos(tileX, tileY))
            {
                return -6;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -7;
            }

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicAvatar armyAvatar = trainerAvatar ?? (LogicAvatar) playerAvatar;
            LogicBuilderBaseUnitSlot slot = armyAvatar.GetBuilderBaseUnitSlot(this.m_slotData);

            if (slot == null)
            {
                return -8;
            }

            LogicCombatItemData unitData = slot.Unit as LogicCombatItemData;

            if (unitData == null || unitData.GetVillageType() != 1)
            {
                return -9;
            }

            if (slot.IsHeroSlot())
            {
                if (level.IsAnyAttackerHeroPlaced())
                {
                    return -20;
                }

                if (!(unitData is LogicHeroData heroData))
                {
                    return -21;
                }

                if (slot.UnitCount < 1)
                {
                    LogicArrayList<LogicCharacter> units = slot.GetUnits();
                    LogicCharacter recalledHero = null;

                    for (int i = 0; i < units.Size(); i++)
                    {
                        if (units[i].GetData() == slot.Unit && units[i].GetRecalled() && !units[i].GetValue394() && units[i].IsAlive())
                        {
                            recalledHero = units[i];
                            break;
                        }
                    }

                    if (recalledHero == null)
                    {
                        return -25;
                    }

                    if (level.GetGameMode().IsInAttackPreparationMode())
                    {
                        level.GetGameMode().EndAttackPreparation();
                    }

                    recalledHero.SetStage(level.GetStage());
                    recalledHero.SetInitialPosition(this.m_x, this.m_y);
                    recalledHero.DeployRecalled(0);
                    recalledHero.GetCombatComponent().RefreshTarget(true);

                    LogicPlaceHeroCommand.OnHeroDeploy(recalledHero, level);
                    level.SetAttackerHeroPlaced((LogicHeroData) recalledHero.GetData(), recalledHero);
                    level.GetBattleLog().IncrementDeployedAttackerUnits(recalledHero.GetCharacterData(), 1);
                    level.GetBattleLog().SetCombatItemLevel(recalledHero.GetData(), recalledHero.GetUpgradeLevel());
                    level.GetGameListener().RecalledAttackerPlaced(slot);
                    return 0;
                }

                int upgradeLevel;
                int secondsToHeal = 0;

                if (trainerAvatar != null)
                {
                    upgradeLevel = trainerAvatar.GetFixedArmyUnitSlot(heroData).GetLevel();
                }
                else
                {
                    if (!playerAvatar.IsHeroAvailableForAttack(heroData))
                    {
                        return -22;
                    }

                    upgradeLevel = playerAvatar.GetUnitUpgradeLevelWithBooster(heroData);
                    secondsToHeal = playerAvatar.GetHeroRegenerationSecondsLeft(heroData, true);
                }

                int hitpoints = heroData.GetHeroHitpoints(secondsToHeal, upgradeLevel);

                if (level.GetGameMode().IsInAttackPreparationMode())
                {
                    level.GetGameMode().EndAttackPreparation();
                }

                level.SetAttackerHeroPlaced(heroData, LogicPlaceHeroCommand.PlaceHero(playerAvatar, heroData, level, this.m_x, this.m_y, hitpoints, upgradeLevel, trainerAvatar, slot, 0));
                return 0;
            }

            if (slot.Stage > level.GetStage())
            {
                return -10;
            }

            if (unitData.GetDataType() != LogicDataType.CHARACTER)
            {
                return -11;
            }

            if (slot.UnitCount <= 0 && !slot.HasRecalledUnits())
            {
                // Another camp can still have the same troop.
                LogicArrayList<LogicBuilderBaseUnitSlot> slots = armyAvatar.GetBuilderBaseUnitSlots();
                LogicBuilderBaseUnitSlot otherSlot = null;

                for (int i = 0; i < slots.Size(); i++)
                {
                    if (slots[i].Unit == slot.Unit && slots[i].Stage <= level.GetStage() && (slots[i].UnitCount > 0 || slots[i].HasRecalledUnits()))
                    {
                        otherSlot = slots[i];
                        break;
                    }
                }

                if (otherSlot == null)
                {
                    return -12;
                }

                slot = otherSlot;
            }

            LogicCharacter recalledUnit = slot.GetHighestHPRecalledUnit();

            if (level.GetGameMode().IsInAttackPreparationMode())
            {
                level.GetGameMode().EndAttackPreparation();
            }

            if (recalledUnit != null)
            {
                recalledUnit.SetStage(level.GetStage());
                recalledUnit.SetInitialPosition(this.m_x, this.m_y);
                recalledUnit.DeployRecalled(0);
                recalledUnit.GetCombatComponent().RefreshTarget(true);

                level.GetBattleLog().IncrementDeployedAttackerUnits(recalledUnit.GetCharacterData(), 1);
                level.GetBattleLog().SetCombatItemLevel(recalledUnit.GetData(), recalledUnit.GetUpgradeLevel());
                level.GetGameListener().RecalledAttackerPlaced(slot);
                return 0;
            }

            LogicPlaceAttackerCommand.PlaceAttacker(playerAvatar, (LogicCharacterData) unitData, level, this.m_x, this.m_y, false, slot);
            return 0;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());
            if (this.m_slotData != null)
            {
                jsonObject.Put("s", new LogicJSONNumber(this.m_slotData.GetGlobalID()));
            }

            jsonObject.Put("x", new LogicJSONNumber(this.m_x));
            jsonObject.Put("y", new LogicJSONNumber(this.m_y));

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicPlaceAttackerCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);
            this.m_slotData = LogicJSONHelper.GetDataFromObject(jsonRoot, "s", LogicDataType.BB_UNIT_SLOT, null);
            this.m_x = LogicJSONHelper.GetInt(jsonRoot, "x", 0);
            this.m_y = LogicJSONHelper.GetInt(jsonRoot, "y", 0);
        }
    }
}
