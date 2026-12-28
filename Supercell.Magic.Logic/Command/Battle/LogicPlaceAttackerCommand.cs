namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicPlaceAttackerCommand : LogicCommand
    {
        private int m_x;
        private int m_y;
        private LogicData m_data;

        // The siege machine comes from the clan (m_value32), as number m_value36 of those the clan sent.
        private bool m_value32;
        private int m_value36;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_data = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER, LogicDataType.CAPITAL_CHARACTER);
            this.m_x = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
            this.m_value32 = stream.ReadBoolean();
            this.m_value36 = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_y);
            encoder.WriteBoolean(this.m_value32);
            encoder.WriteInt(this.m_value36);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PLACE_ATTACKER;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_data = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.IsReadyForAttack())
            {
                return -1;
            }

            if (level.GetVillageType() != 0)
            {
                return -6;
            }

            if (this.m_x < 0 || this.m_x >= level.GetWidth() || this.m_y < 0 || this.m_y >= level.GetHeight())
            {
                return -3;
            }

            LogicTileMap tileMap = level.GetTileMap(level.GetCurrentStage());

            if (tileMap.GetTile(this.m_x >> 9, this.m_y >> 9) == null)
            {
                return -3;
            }

            if (!tileMap.IsPassablePathFinder(this.m_x >> 8, this.m_y >> 8))
            {
                return -2;
            }

            if (!tileMap.IsValidAttackPos(this.m_x >> 9, this.m_y >> 9))
            {
                return -4;
            }

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_data == null || playerAvatar == null)
            {
                return -5;
            }

            if (this.m_data.IsCapitalObject() != (level.GetValue1296() != null))
            {
                return -11;
            }

            LogicCharacterData characterData = (LogicCharacterData) this.m_data;
            int unitCount;

            if (trainerAvatar != null)
            {
                unitCount = trainerAvatar.GetFixedArmyUnitCount(characterData);
            }
            else if (characterData.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                if (LogicDataTables.GetGlobals().SiegeMachineUseDoubleTapDeployFix() && level.GetBattleLog().GetValue456() != null)
                {
                    return -7;
                }

                unitCount = this.m_value32 ? playerAvatar.GetAllianceSiegeUnitData(this.m_value36)?.GetCount() ?? 0 : playerAvatar.GetUnitCount(characterData);
            }
            else
            {
                unitCount = playerAvatar.GetUnitCount(characterData);
            }

            if (unitCount < 1)
            {
                return -7;
            }

            if (level.GetGameMode().IsInAttackPreparationMode())
            {
                level.GetGameMode().EndAttackPreparation();
            }

            LogicPlaceAttackerCommand.PlaceAttacker(playerAvatar, characterData, level, this.m_x, this.m_y, this.m_value32, null, this.m_value36);
            level.CheckForReengagementReinforcements();

            return 0;
        }

        /// <param name="allianceUnit">the siege machine comes from the clan</param>
        /// <param name="slot">the slot of a Builder Base unit</param>
        /// <param name="siegeIndex">which siege machine of the clan it is</param>
        public static LogicCharacter PlaceAttacker(LogicAvatar avatar, LogicCharacterData characterData, LogicLevel level, int x, int y, bool allianceUnit = false,
                                                   LogicBuilderBaseUnitSlot slot = null, int siegeIndex = 0)
        {
            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicBattleLog battleLog = level.GetBattleLog();

            bool allianceSiege = allianceUnit && characterData.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
            LogicUnitSlot allianceSiegeSlot = allianceSiege ? avatar.GetAllianceSiegeUnitData(siegeIndex) : null;
            int upgLevel;

            if (allianceSiege)
            {
                upgLevel = allianceSiegeSlot?.GetLevel() ?? 0;
            }
            else if (trainerAvatar != null && slot != null)
            {
                upgLevel = trainerAvatar.GetFixedArmyUnitSlot(characterData).GetLevel();
            }
            else if (trainerAvatar == null && avatar.IsMaxedOutCombatItem(characterData) && level.GetValue1296() == null)
            {
                upgLevel = avatar.GetUnitUpgradeLevelForTH(characterData);

                if (battleLog != null)
                {
                    if (avatar.GetMaxedOutArmy())
                    {
                        battleLog.SetMaxOutArmyUsed(true);
                    }

                    battleLog.SetBoostedEventTroop(avatar.GetVariableById(LogicProgressTrackEventUtil.BOOSTED_TROOP_VARIABLE));
                }
            }
            else
            {
                upgLevel = avatar.GetUnitUpgradeLevel(characterData);
            }

            if (level.GetMissionManager().GetTutorialByCategoryIfOpen(2) != null && level.GetVillageType() == 1 && trainerAvatar == null &&
                level.GetHomeOwnerAvatar() != null && level.GetHomeOwnerAvatar().IsNpcAvatar())
            {
                upgLevel = LogicMath.Clamp(LogicDataTables.GetGlobals().GetVillage2StartUnitLevel(), 0, characterData.GetUpgradeLevelCount() - 1);
            }

            if (allianceSiege)
            {
                if (allianceSiegeSlot != null)
                {
                    avatar.RemoveAllianceUnit(characterData, allianceSiegeSlot.GetLevel());
                    avatar.GetChangeListener().AllianceUnitRemoved(characterData, allianceSiegeSlot.GetLevel());
                }
            }
            else if (level.GetVillageType() == 1)
            {
                if (slot != null)
                {
                    slot.UnitCount -= 1;
                }
            }
            else if (trainerAvatar != null)
            {
                LogicUnitSlot fixedArmySlot = trainerAvatar.GetFixedArmyUnitSlot(characterData);

                upgLevel = fixedArmySlot.GetLevel();
                fixedArmySlot.SetCount(fixedArmySlot.GetCount() - 1);
            }
            else
            {
                avatar.CommodityCountChangeHelper(0, characterData, -1);
            }

            LogicCapitalSquadData squadData = characterData.GetSquad();
            LogicCharacter character = null;

            if (squadData != null)
            {
                LogicArrayList<LogicUnitSlot> troops = squadData.GetValue136();
                LogicTileMap tileMap = level.GetTileMap(level.GetCurrentStage());

                for (int i = 0; i < troops.Size(); i++)
                {
                    LogicCharacterData troopData = (LogicCharacterData) troops[i].GetData();
                    LogicVector2 position = new LogicVector2(x, y);

                    if (!troopData.IsFlying() && !tileMap.GetNearestPassablePosition(x, y, position, 1536))
                    {
                        continue;
                    }

                    int count = troops[i].GetCount();
                    int distance = troops[i].GetLevel();

                    for (int j = 0; j < count; j++)
                    {
                        int angle = 59 * squadData.GetGlobalID() % 360 + 360 * j / count;
                        int troopX = position.m_x + LogicMath.Sin(angle + 90) * distance / 1024;
                        int troopY = position.m_y + LogicMath.Sin(angle) * distance / 1024;

                        if (!troopData.IsFlying() && !tileMap.IsPassablePathFinder(troopX >> 8, troopY >> 8))
                        {
                            troopX = position.m_x;
                            troopY = position.m_y;
                        }

                        character = LogicPlaceAttackerCommand.CreateAttacker(troopData, level, upgLevel, troopX, troopY);
                        character.GetCombatComponent().SetTotalTargets(0);
                        slot?.AddUnit(character);
                    }
                }
            }
            else
            {
                character = LogicPlaceAttackerCommand.CreateAttacker(characterData, level, upgLevel, x, y);
                slot?.AddUnit(character);
            }

            if (slot != null)
            {
                level.GetGameListener().AttackerPlaced(slot);
            }
            else
            {
                level.GetGameListener().AttackerPlaced(characterData);
            }

            if (battleLog != null)
            {
                if (allianceUnit)
                {
                    battleLog.IncrementDeployedAttackerClanCastleUnits(characterData, 1, upgLevel);
                }
                else
                {
                    battleLog.IncrementDeployedAttackerUnits(characterData, 1);
                    battleLog.SetCombatItemLevel(characterData, upgLevel);
                }
            }

            return character;
        }

        private static LogicCharacter CreateAttacker(LogicCharacterData characterData, LogicLevel level, int upgLevel, int x, int y)
        {
            LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(characterData, level, level.GetVillageType(), level.GetStage());

            character.SetSpawnTimer(characterData.GetSpawnIdle());
            character.SetUpgradeLevel(upgLevel);
            character.SetInitialPosition(x, y);

            if (character.GetCharacterData().IsJumper())
            {
                character.GetMovementComponent().EnableJump(3600000);
                character.GetCombatComponent().RefreshTarget(true);
            }

            if (character.GetCharacterData().GetNoClipping())
            {
                character.GetMovementComponent().SetValue410(true);
            }

            level.GetGameObjectManager().AddGameObject(character, -1);

            character.DoAutoMergeForAttacker();
            character.ActivateSpecialAbility(false, true);
            LogicSpell.ApplyActiveSpells(character);
            LogicTriggerComponent.CheckTriggers(character);

            return character;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicPlaceAttackerCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            LogicJSONNumber dataNumber = jsonRoot.GetJSONNumber("d");

            if (dataNumber != null)
            {
                this.m_data = LogicDataTables.GetDataById(dataNumber.GetIntValue(), LogicDataType.CHARACTER, LogicDataType.CAPITAL_CHARACTER);
            }

            if (this.m_data == null)
            {
                Debugger.Error("Replay LogicPlaceAttackerCommand load failed! Character is NULL!");
            }

            this.m_x = jsonRoot.GetJSONNumber("x").GetIntValue();
            this.m_y = jsonRoot.GetJSONNumber("y").GetIntValue();
            this.m_value32 = jsonRoot.GetJSONBoolean("a")?.IsTrue() ?? false;
            this.m_value36 = jsonRoot.GetJSONNumber("s")?.GetIntValue() ?? 0;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());

            if (this.m_data != null)
            {
                jsonObject.Put("d", new LogicJSONNumber(this.m_data.GetGlobalID()));
            }

            jsonObject.Put("x", new LogicJSONNumber(this.m_x));
            jsonObject.Put("y", new LogicJSONNumber(this.m_y));
            jsonObject.Put("a", new LogicJSONBoolean(this.m_value32));
            jsonObject.Put("s", new LogicJSONNumber(this.m_value36));

            return jsonObject;
        }
    }
}