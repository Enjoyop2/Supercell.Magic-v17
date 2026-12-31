namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicRemoveUnitCommand : LogicCommand
    {
        private const int MAX_UNIT_TYPES = 50;

        private readonly LogicArrayList<int> m_removeType;
        private readonly LogicArrayList<int> m_unitsUpgLevel;
        private readonly LogicArrayList<int> m_unitsCount;
        private readonly LogicArrayList<LogicCombatItemData> m_unitsData;

        public LogicRemoveUnitCommand()
        {
            this.m_removeType = new LogicArrayList<int>();
            this.m_unitsUpgLevel = new LogicArrayList<int>();
            this.m_unitsCount = new LogicArrayList<int>();
            this.m_unitsData = new LogicArrayList<LogicCombatItemData>();
        }

        public override void Decode(ByteStream stream)
        {
            for (int i = 0, size = LogicMath.Min(stream.ReadVInt(), LogicRemoveUnitCommand.MAX_UNIT_TYPES); i < size; i++)
            {
                this.m_removeType.Add(stream.ReadVInt());

                int combatItemType = stream.ReadVInt();
                bool character = combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ||
                                 combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;

                this.m_unitsData.Add((LogicCombatItemData) ByteStreamHelper.ReadDataReference(stream, character ? LogicDataType.CHARACTER : LogicDataType.SPELL));
                this.m_unitsCount.Add(stream.ReadVInt());
                this.m_unitsUpgLevel.Add(stream.ReadVInt());
            }

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_unitsData.Size());

            for (int i = 0; i < this.m_unitsData.Size(); i++)
            {
                encoder.WriteVInt(this.m_removeType[i]);
                encoder.WriteVInt(this.m_unitsData[i].GetProductionQueueType());
                ByteStreamHelper.WriteDataReference(encoder, this.m_unitsData[i]);
                encoder.WriteVInt(this.m_unitsCount[i]);
                encoder.WriteVInt(this.m_unitsUpgLevel[i]);
            }

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REMOVE_UNIT;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_unitsData.Size() == 0)
            {
                return -1;
            }

            for (int i = 0; i < this.m_unitsData.Size(); i++)
            {
                if (this.m_unitsData[i] == null || this.m_unitsCount[i] < 0 || this.m_unitsUpgLevel[i] < 0 || this.m_removeType[i] < 0 || this.m_removeType[i] > 1)
                {
                    return -1;
                }
            }

            if (!LogicDataTables.GetGlobals().EnableTroopDeletion() || level.GetState() != 1)
            {
                return 0;
            }

            bool[] removedTypes = new bool[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE + 1];
            bool allianceUnitsRemoved = false;

            for (int i = 0; i < this.m_unitsData.Size(); i++)
            {
                int productionType = this.m_unitsData[i].GetProductionQueueType();

                if (this.m_removeType[i] == 0)
                {
                    removedTypes[productionType] |= LogicRemoveUnitCommand.RemoveFromCamps(level, this.m_unitsData[i], this.m_unitsCount[i]);
                }
                else
                {
                    LogicRemoveUnitCommand.RemoveFromAllianceCastle(level, this.m_unitsData[i], this.m_unitsUpgLevel[i], this.m_unitsCount[i]);
                    removedTypes[productionType] = true;
                    allianceUnitsRemoved = true;
                }
            }

            if (allianceUnitsRemoved)
            {
                level.GetPlayerAvatar().RefreshBattleAllianceUnits();
            }

            for (int i = 0; i < removedTypes.Length; i++)
            {
                if (removedTypes[i])
                {
                    level.GetGameObjectManager().GetUnitProduction(i)?.MergeSlots();
                }
            }

            if (level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                level.ApplyActiveArmyLoadoutToUnits();
            }

            return 0;
        }

        private static bool RemoveFromCamps(LogicLevel level, LogicCombatItemData data, int count)
        {
            int removedCount = 0;

            LogicArrayList<LogicComponent> components = level.GetComponentManager().GetComponents(LogicComponentType.UNIT_STORAGE);

            for (int i = 0; i < components.Size() && count > 0; i++)
            {
                LogicUnitStorageComponent storageComponent = (LogicUnitStorageComponent) components[i];
                int unitTypeIndex = storageComponent.GetUnitTypeIndex(data);

                if (unitTypeIndex != -1)
                {
                    int removeCount = LogicMath.Min(storageComponent.GetUnitCount(unitTypeIndex), count);

                    storageComponent.RemoveUnits(data, removeCount);
                    removedCount += removeCount;
                    count -= removeCount;
                }
            }

            if (removedCount > 0)
            {
                level.GetPlayerAvatar().CommodityCountChangeHelper(0, data, -removedCount);
            }

            return removedCount > 0;
        }

        private static void RemoveFromAllianceCastle(LogicLevel level, LogicCombatItemData data, int upgLevel, int count)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            int allianceUnitCount = playerAvatar.GetAllianceUnitCount(data, upgLevel);
            count = LogicMath.Min(count, allianceUnitCount);

            if (count == 0)
            {
                return;
            }

            playerAvatar.SetAllianceUnitCount(data, upgLevel, allianceUnitCount - count);

            for (int i = 0; i < count; i++)
            {
                playerAvatar.GetChangeListener().AllianceUnitRemoved(data, upgLevel);
            }

            LogicBunkerComponent bunkerComponent = level.GetGameObjectManagerAt(0).GetAllianceCastle()?.GetBunkerComponent();

            if (bunkerComponent != null && bunkerComponent.GetUnitTypeIndex(data, upgLevel) != -1)
            {
                bunkerComponent.RemoveUnits(data, upgLevel, count);
            }
        }
    }
}
