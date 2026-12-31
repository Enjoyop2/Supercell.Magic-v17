namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicCastSpellCommand : LogicCommand
    {
        private int m_x;
        private int m_y;
        private int m_upgLevel;
        private bool m_allianceSpell;
        private int m_targetGameObjectId = -1;
        private bool m_expendable;

        private LogicData m_data;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_data = ByteStreamHelper.ReadDataReference(stream, LogicDataType.SPELL, LogicDataType.CAPITAL_SPELL);
            this.m_x = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
            this.m_allianceSpell = stream.ReadBoolean();
            this.m_upgLevel = stream.ReadVInt();
            this.m_targetGameObjectId = stream.ReadVInt();
            this.m_expendable = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_y);
            encoder.WriteBoolean(this.m_allianceSpell);
            encoder.WriteVInt(this.m_upgLevel);
            encoder.WriteVInt(this.m_targetGameObjectId);
            encoder.WriteBoolean(this.m_expendable);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CAST_SPELL;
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

            // Margin in tiles, coordinates in 512ths of a tile.
            LogicTileMap map = level.GetTileMap(level.GetStage());
            int margin = LogicDataTables.GetGlobalByName("SPELL_CAST_MAX_TILES_OUTSIDE_MAP", null)?.GetNumberValue() ?? 0;
            if (this.m_x < -512 * margin || this.m_y < -512 * margin ||
                this.m_x >= (map.GetSizeX() + margin) * 512 || this.m_y >= (map.GetSizeY() + margin) * 512)
            {
                return -2;
            }

            if (level.GetVillageType() == 1)
            {
                Debugger.Error("not available for village");
                return -23;
            }

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_data == null || playerAvatar == null)
            {
                return -3;
            }

            if (this.m_data.IsCapitalObject() != (level.GetCapitalDistrict() != null))
            {
                return -11;
            }

            LogicSpellData spellData = (LogicSpellData) this.m_data;
            int spellCount;

            if (this.m_allianceSpell)
            {
                if (this.m_expendable)
                    return -12;

                spellCount = playerAvatar.GetBattleAllianceUnitCount(spellData, this.m_upgLevel);
            }
            else if (trainerAvatar != null)
            {
                spellCount = trainerAvatar.GetFixedArmyUnitCount(spellData);
            }
            else
            {
                spellCount = this.m_expendable ? playerAvatar.GetExpendableCount(spellData, level.GetMatchType()) : playerAvatar.GetUnitCount(spellData);
            }

            if (spellCount < 1)
            {
                return -3;
            }

            if (level.GetGameMode().IsInAttackPreparationMode())
            {
                level.GetGameMode().EndAttackPreparation();
            }

            LogicSpell spell = CastSpell(playerAvatar, spellData, this.m_allianceSpell, this.m_upgLevel, level, this.m_x, this.m_y, this.m_expendable);
            if (spell != null && this.m_targetGameObjectId != -1)
                spell.SetTargetGameObjectId(this.m_targetGameObjectId);

            return 0;
        }

        public static LogicSpell CastSpell(LogicAvatar avatar, LogicSpellData spellData, bool allianceSpell, int upgLevel, LogicLevel level, int x, int y, bool expendable = false)
        {
            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicBattleLog battleLog = level.GetBattleLog();

            if (trainerAvatar != null)
            {
                if (allianceSpell)
                {
                    var units = avatar.GetBattleAllianceUnits();
                    int index = LogicUnitSlot.GetDataIndex(units, spellData, upgLevel);
                    if (index >= 0 && units[index].GetCount() > 0)
                        units[index].SetCount(units[index].GetCount() - 1);
                }
                else
                {
                    LogicUnitSlot fixedArmySlot = trainerAvatar.GetFixedArmyUnitSlot(spellData);

                    fixedArmySlot.SetCount(fixedArmySlot.GetCount() - 1);
                    upgLevel = fixedArmySlot.GetLevel();
                }
            }
            else if (allianceSpell)
            {
                avatar.RemoveAllianceUnit(spellData, upgLevel);
                avatar.GetChangeListener().AllianceUnitRemoved(spellData, upgLevel);
            }
            else
            {
                if (expendable)
                {
                    if (avatar is not LogicClientAvatar player || !player.ConsumeExpendable(spellData, level.GetMatchType()))
                        return null;
                }
                else
                    avatar.CommodityCountChangeHelper(0, spellData, -1);

                if (avatar.IsMaxedOutCombatItem(spellData) && level.GetCapitalDistrict() == null)
                {
                    upgLevel = avatar.GetUnitUpgradeLevelForTH(spellData);

                    if (battleLog != null)
                    {
                        if (avatar.GetMaxedOutArmy())
                        {
                            battleLog.SetMaxOutArmyUsed(true);
                        }

                        battleLog.SetBoostedEventTroop(avatar.GetVariableById(LogicProgressTrackEventUtil.BOOSTED_TROOP_VARIABLE));
                        if (avatar.IsEventBoostedObject(spellData))
                            battleLog.AddEventBoostedObject(spellData);
                    }
                }
                else
                {
                    upgLevel = avatar.GetUnitUpgradeLevel(spellData);
                }
            }

            LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(spellData, level, level.GetVillageType(), level.GetStage());

            spell.SetUpgradeLevel(upgLevel);

            if (spellData.GetSnapToGrid())
            {
                x = x - x % 512 + 256;
                y = y - y % 512 + 256;
            }

            spell.SetInitialPosition(x, y);
            spell.SetAllianceSpell(allianceSpell);
            level.GetGameObjectManager().AddGameObject(spell, -1);
            level.GetGameListener().AttackerPlaced(spellData);

            if (battleLog != null)
            {
                if (allianceSpell)
                {
                    battleLog.IncrementCastedClanCastleSpells(spellData, 1, upgLevel);
                }
                else
                {
                    battleLog.IncrementCastedSpells(spellData, 1);
                    battleLog.SetCombatItemLevel(spellData, upgLevel);
                    if (expendable)
                        battleLog.IncrementExpendableSpells(spellData, 1);
                }
            }

            return spell;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicCastSpellCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            LogicJSONNumber dataNumber = jsonRoot.GetJSONNumber("d");

            if (dataNumber != null)
            {
                this.m_data = LogicDataTables.GetDataById(dataNumber.GetIntValue(), LogicDataType.SPELL, LogicDataType.CAPITAL_SPELL);
            }

            if (this.m_data == null)
            {
                Debugger.Error("Replay LogicCastSpellCommand load failed! Data is NULL!");
            }

            this.m_x = jsonRoot.GetJSONNumber("x").GetIntValue();
            this.m_y = jsonRoot.GetJSONNumber("y").GetIntValue();

            LogicJSONNumber dataLevelNumber = jsonRoot.GetJSONNumber("dl");

            if (dataLevelNumber != null)
            {
                this.m_allianceSpell = true;
                this.m_upgLevel = dataLevelNumber.GetIntValue();
            }

            this.m_targetGameObjectId = jsonRoot.GetJSONNumber("t")?.GetIntValue() ?? -1;
            this.m_expendable = jsonRoot.GetJSONBoolean("e")?.IsTrue() ?? false;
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

            if (this.m_allianceSpell)
            {
                jsonObject.Put("dl", new LogicJSONNumber(this.m_upgLevel));
            }

            if (this.m_targetGameObjectId != -1)
                jsonObject.Put("t", new LogicJSONNumber(this.m_targetGameObjectId));

            if (this.m_expendable)
                jsonObject.Put("e", new LogicJSONBoolean(true));

            return jsonObject;
        }
    }
}