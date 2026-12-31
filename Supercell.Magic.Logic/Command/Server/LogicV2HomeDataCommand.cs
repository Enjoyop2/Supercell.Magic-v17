namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicV2HomeDataCommand : LogicServerCommand
    {
        private byte[] m_compressedHomeJSON;
        private int m_stage;

        public override void Destruct()
        {
            base.Destruct();
            this.m_compressedHomeJSON = null;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_compressedHomeJSON = null;
            if (stream.ReadBoolean())
            {
                this.m_compressedHomeJSON = stream.ReadBytes(stream.ReadBytesLength(), 900000);
            }

            this.m_stage = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_compressedHomeJSON != null);

            if (this.m_compressedHomeJSON != null)
            {
                encoder.WriteBytes(this.m_compressedHomeJSON, this.m_compressedHomeJSON.Length);
            }

            encoder.WriteVInt(this.m_stage);
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_stage < 0)
            {
                return -3;
            }

            if (this.m_stage != 0)
            {
                if (level.GetMaxUnlockedStage(1) != this.m_stage - 1)
                {
                    return -4;
                }

                if (LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(level) < this.m_stage)
                {
                    return -5;
                }
            }

            if (this.m_compressedHomeJSON == null)
            {
                return -6;
            }

            if (this.m_stage == 0)
            {
                if ((level.GetGameObjectManagerAt(0).GetShipyard()?.GetUpgradeLevel() ?? 0) < 1)
                    return -8;
                if (level.IsBuilderBaseStageLoaded())
                    return -9;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            if (level.GetGameObjectManagerAt(1).GetTownHall(this.m_stage) == null)
            {
                LogicJSONObject jsonObject = level.GetGameListener().ParseCompressedHomeJSON(this.m_compressedHomeJSON, this.m_compressedHomeJSON.Length);

                if (jsonObject == null)
                {
                    return -7;
                }

                level.SetMaxUnlockedStage(this.m_stage);

                this.LoadLevelArray(level, jsonObject.GetJSONArray("buildings2"));
                this.LoadLevelArray(level, jsonObject.GetJSONArray("obstacles2"));
                this.LoadLevelArray(level, jsonObject.GetJSONArray("traps2"));
                this.LoadLevelArray(level, jsonObject.GetJSONArray("decos2"));
                this.LoadLevelArray(level, jsonObject.GetJSONArray("heroFlags2"));

                level.GetGameObjectManagerAt(1).AddVillageObjects();
                level.GetTileMap(this.m_stage).UpdateRoomIndices();
                level.GetGameListener().BuilderBaseStageLoaded(this.m_stage);
            }
            else if (this.m_stage > 0)
            {
                level.SetMaxUnlockedStage(this.m_stage);
            }

            if (this.m_stage != 0)
            {
                return 0;
            }

            level.SetBuilderBaseHomeInitialized(true);
            level.SetBuilderBaseStageLoaded(true);
            this.SetStartingResource(playerAvatar, LogicDataTables.GetGold2Data(), LogicDataTables.GetGlobals().GetStartingGold2());
            this.SetStartingResource(playerAvatar, LogicDataTables.GetElixir2Data(), LogicDataTables.GetGlobals().GetStartingElixir2());

            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.V2_HOME_DATA;
        }

        public void SetData(byte[] compressedHomeJSON)
        {
            this.m_compressedHomeJSON = compressedHomeJSON;
        }

        private void SetStartingResource(LogicClientAvatar playerAvatar, LogicResourceData resource, int count)
        {
            if (playerAvatar.GetResourceCount(resource) != count)
            {
                playerAvatar.SetResourceCount(resource, count);
                playerAvatar.GetChangeListener().CommodityCountChanged(0, resource, count, 0);
            }
        }

        private bool PlaceOwnedObject(LogicLevel level, LogicGameObjectData data, LogicJSONObject jsonObject)
        {
            LogicBuildingData buildingData = data as LogicBuildingData;
            LogicTrapData trapData = data as LogicTrapData;

            if (this.m_stage < 1 || buildingData == null && trapData == null || buildingData != null && buildingData.IsOutpost())
            {
                return false;
            }

            LogicGameObjectManager gameObjectManager = level.GetGameObjectManagerAt(1);
            LogicTownhallLevelData builderHallLevel = LogicDataTables.GetTownHallLevel(level.GetTownHallLevel(1));
            int unlockedCount = buildingData != null ? builderHallLevel.GetUnlockedBuildingCount(buildingData) : builderHallLevel.GetUnlockedTrapCount(trapData);
            LogicDataSlot unplacedObject = level.GetUnplacedBuildingDataSlotPerData(data);

            if (gameObjectManager.GetGameObjectCountByData(data) + level.GetUnplacedBuildingCountPerData(data) < unlockedCount)
            {
                return false;
            }

            int x = LogicJSONHelper.GetInt(jsonObject, "x", 0) << 9;
            int y = LogicJSONHelper.GetInt(jsonObject, "y", 0) << 9;

            if (unplacedObject != null)
            {
                int upgradeLevel = unplacedObject.GetCount();
                LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, level, 1, this.m_stage);

                if (gameObject is LogicBuilding building)
                {
                    building.SetUpgradeLevel(upgradeLevel);
                }
                else
                {
                    ((LogicTrap) gameObject).SetUpgradeLevel(upgradeLevel);
                }

                level.UnplacedBuildingConsumed(data, upgradeLevel);
                gameObject.SetInitialPosition(x, y);
                gameObjectManager.AddGameObject(gameObject, -1);
                return true;
            }

            LogicArrayList<LogicGameObject> gameObjects = gameObjectManager.GetGameObjects(buildingData != null ? LogicGameObjectType.BUILDING : LogicGameObjectType.TRAP);

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                if (gameObjects[i].GetData() == data)
                {
                    gameObjects[i].SetPositionXY(x, y, this.m_stage);
                    LogicV2HomeDataCommand.ResetPositionInOtherLayouts(gameObjects[i]);
                    break;
                }
            }

            return true;
        }

        public static void ResetPositionInOtherLayouts(LogicGameObject gameObject)
        {
            int activeLayout = gameObject.GetLevel().GetActiveLayout(1);

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (i != activeLayout)
                {
                    gameObject.SetPositionLayoutXY(-1, -1, i, true);
                    gameObject.SetPositionLayoutXY(-1, -1, i, false);
                }
            }
        }

        private void LoadLevelArray(LogicLevel level, LogicJSONArray array)
        {
            if (array != null)
            {
                for (int i = 0; i < array.Size(); i++)
                {
                    LogicJSONObject jsonObject = array.GetJSONObject(i);

                    if (jsonObject != null)
                    {
                        LogicGameObjectData data = (LogicGameObjectData) LogicDataTables.GetDataById(jsonObject.GetJSONNumber("data").GetIntValue());

                        if (data != null && LogicJSONHelper.GetInt(jsonObject, "s", 0) == this.m_stage)
                        {
                            if (this.PlaceOwnedObject(level, data, jsonObject))
                            {
                                continue;
                            }

                            LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, level, 1, this.m_stage);
                            gameObject.Load(jsonObject);
                            LogicV2HomeDataCommand.ResetPositionInOtherLayouts(gameObject);

                            if (!level.GetGameObjectManagerAt(1).AddGameObject(gameObject, -1))
                            {
                                gameObject.Destruct();
                                continue;
                            }

                            (gameObject as LogicBuilding)?.GetVillage2UnitComponent(false)?.AssignFirstUnusedSlot(true);
                        }
                    }
                }
            }
        }
    }
}