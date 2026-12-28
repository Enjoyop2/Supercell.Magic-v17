namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicPlaceAlliancePortalCommand : LogicCommand
    {
        private int m_x;
        private int m_y;
        private LogicAlliancePortalData m_data;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_x = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
            this.m_data = (LogicAlliancePortalData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.ALLIANCE_PORTAL);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_y);
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PLACE_ALLIANCE_PORTAL;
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

            if (level.GetValue1296() != null)
            {
                return -11;
            }

            if (level.GetVillageType() != 0)
            {
                return -22;
            }

            LogicTileMap tileMap = level.GetTileMap(level.GetCurrentStage());

            if (LogicDataTables.GetGlobals().AllowClanCastleDeployOnObstacles())
            {
                if (!tileMap.IsValidAttackPos(this.m_x >> 9, this.m_y >> 9))
                {
                    return -2;
                }
            }
            else
            {
                LogicTile tile = tileMap.GetTile(this.m_x >> 9, this.m_y >> 9);

                if (tile == null)
                {
                    return -4;
                }

                if (tile.GetPassableFlag() == 0)
                {
                    return -3;
                }
            }

            return LogicPlaceAlliancePortalCommand.PlaceAlliancePortal(level, this.m_data, this.m_x, this.m_y) ? 0 : -5;
        }

        public static bool PlaceAlliancePortal(LogicLevel level, LogicAlliancePortalData data, int x, int y)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(0);

            if (playerAvatar == null || data == null || gameObjectManager.GetGameObjectCountByData(data) > 0)
            {
                return false;
            }

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicArrayList<LogicUnitSlot> allianceUnits;
            int capacity = 0;

            if (trainerAvatar != null && trainerAvatar.GetFixedArmyHasAllianceTroops())
            {
                allianceUnits = trainerAvatar.GetFixedArmyAllianceUnits();

                for (int i = 0; i < allianceUnits.Size(); i++)
                {
                    LogicCombatItemData unitData = (LogicCombatItemData) allianceUnits[i].GetData();

                    if (unitData.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    {
                        capacity += allianceUnits[i].GetCount() * unitData.GetHousingSpace();
                    }
                }
            }
            else
            {
                if (playerAvatar.GetAllianceCastleUsedCapacity() < 1)
                {
                    return false;
                }

                allianceUnits = playerAvatar.GetBattleAllianceUnits();
                capacity = playerAvatar.GetAllianceCastleTotalCapacity();
            }

            if (capacity < 1)
            {
                return false;
            }

            LogicAlliancePortal alliancePortal = (LogicAlliancePortal) LogicGameObjectFactory.CreateGameObject(data, level, level.GetVillageType());
            alliancePortal.SetInitialPosition(x, y);

            LogicBunkerComponent bunkerComponent = alliancePortal.GetBunkerComponent();

            if (bunkerComponent != null)
            {
                bunkerComponent.SetMaxCapacity(capacity);

                if (level.GetGameMode().IsInAttackPreparationMode())
                {
                    level.GetGameMode().EndAttackPreparation();
                }

                LogicArrayList<LogicUnitSlot> sortedUnits = new LogicArrayList<LogicUnitSlot>(allianceUnits.Size());

                for (int i = 0; i < allianceUnits.Size(); i++)
                {
                    sortedUnits.Add(allianceUnits[i]);
                }

                LogicUnitSlot.SortArray(sortedUnits);
                bunkerComponent.RemoveAllUnits();

                for (int i = 0; i < sortedUnits.Size(); i++)
                {
                    LogicUnitSlot slot = sortedUnits[i];
                    LogicCombatItemData unitData = (LogicCombatItemData) slot.GetData();

                    if (unitData == null)
                    {
                        Debugger.Error("LogicPlaceAlliancePortalCommand::execute - nullptr alliance character");
                    }

                    if (unitData.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    {
                        for (int j = slot.GetCount(); j >= 1; j--)
                        {
                            if (bunkerComponent.GetUnusedCapacity() >= unitData.GetHousingSpace())
                            {
                                bunkerComponent.AddUnitImpl(unitData, slot.GetLevel());
                            }
                        }
                    }
                }

                bunkerComponent.SetValue187(true);
            }

            gameObjectManager.AddGameObject(alliancePortal, -1);
            level.GetGameListener().AttackerPlaced(data);

            return true;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicPlaceAlliancePortalCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            LogicJSONNumber dataNumber = jsonRoot.GetJSONNumber("d");

            if (dataNumber != null)
            {
                this.m_data = (LogicAlliancePortalData) LogicDataTables.GetDataById(dataNumber.GetIntValue(), LogicDataType.ALLIANCE_PORTAL);
            }

            if (this.m_data == null)
            {
                Debugger.Error("Replay LogicPlaceAlliancePortalCommand load failed! Data is NULL!");
            }

            this.m_x = jsonRoot.GetJSONNumber("x").GetIntValue();
            this.m_y = jsonRoot.GetJSONNumber("y").GetIntValue();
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

            return jsonObject;
        }
    }
}