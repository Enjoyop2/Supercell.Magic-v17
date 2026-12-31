namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicUnitSlot
    {
        private LogicData m_data;

        private int m_level;
        private int m_count;

        public LogicUnitSlot(LogicData data, int level, int count)
        {
            this.m_data = data;
            this.m_level = level;
            this.m_count = count;
        }

        public void Destruct()
        {
            this.m_data = null;
        }

        public void Decode(ByteStream stream)
        {
            this.m_data = ByteStreamHelper.ReadDataReference(stream);
            this.m_count = stream.ReadVInt();
            int persistedLevel = stream.ReadVInt();
            this.m_level = this.m_data is LogicCombatItemData combatItem
                ? combatItem.PersistedLevelToUnitLevel(persistedLevel)
                : persistedLevel;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_count);
            int persistedLevel = this.m_data is LogicCombatItemData combatItem
                ? combatItem.UnitLevelToPersistedLevel(this.m_level)
                : this.m_level;
            encoder.WriteVInt(persistedLevel);
        }

        public LogicData GetData()
        {
            return this.m_data;
        }

        public int GetCount()
        {
            return this.m_count;
        }

        public int GetLevel()
        {
            return this.m_level;
        }

        public void GetChecksum(ChecksumHelper checksumHelper)
        {
            checksumHelper.StartObject("LogicUnitSlot");

            if (this.m_data != null)
            {
                checksumHelper.WriteValue("globalID", this.m_data.GetGlobalID());
            }

            checksumHelper.WriteValue("m_level", this.m_level);
            checksumHelper.WriteValue("m_count", this.m_count);
            checksumHelper.EndObject();
        }

        public void SetCount(int count)
        {
            this.m_count = count;
        }

        public LogicUnitSlot Clone()
        {
            return new LogicUnitSlot(this.m_data, this.m_level, this.m_count);
        }

        public static LogicArrayList<LogicUnitSlot> CloneArray(LogicArrayList<LogicUnitSlot> slots)
        {
            LogicArrayList<LogicUnitSlot> clone = new LogicArrayList<LogicUnitSlot>(slots.Size());

            for (int i = 0; i < slots.Size(); i++)
            {
                clone.Add(slots[i].Clone());
            }

            return clone;
        }

        public static int GetDataIndex(LogicArrayList<LogicUnitSlot> slots, LogicCombatItemData data, int level)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].m_data == data && slots[i].m_level == level)
                {
                    return i;
                }
            }

            return -1;
        }

        public static int GetCount(LogicArrayList<LogicUnitSlot> slots, LogicCombatItemData data, int level)
        {
            int index = LogicUnitSlot.GetDataIndex(slots, data, level);
            return index != -1 ? slots[index].m_count : 0;
        }

        public static int GetCountAnyLevel(LogicArrayList<LogicUnitSlot> slots, LogicData data)
        {
            int count = 0;

            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].m_data == data)
                {
                    count += slots[i].m_count;
                }
            }

            return count;
        }

        public static void AddCount(LogicArrayList<LogicUnitSlot> slots, LogicCombatItemData data, int level, int count)
        {
            int index = LogicUnitSlot.GetDataIndex(slots, data, level);

            if (index != -1)
            {
                slots[index].SetCount(slots[index].GetCount() + count);
            }
            else
            {
                slots.Add(new LogicUnitSlot(data, level, count));
            }
        }

        public static void SortArray(LogicArrayList<LogicUnitSlot> slots)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                int first = i;

                for (int j = i + 1; j < slots.Size(); j++)
                {
                    if (LogicUnitSlot.GetSortKey(slots[j]).CompareTo(LogicUnitSlot.GetSortKey(slots[first])) < 0)
                    {
                        first = j;
                    }
                }

                (slots[i], slots[first]) = (slots[first], slots[i]);
            }
        }

        private static (int, int, int) GetSortKey(LogicUnitSlot slot)
        {
            return (LogicGamePlayUtil.GetHousingSpace((LogicCombatItemData) slot.m_data, slot.m_level), slot.m_data.GetGlobalID(), slot.m_level);
        }

        public void ReadFromJSON(LogicJSONObject jsonObject)
        {
            LogicJSONNumber id = jsonObject.GetJSONNumber("id");

            if (id != null && id.GetIntValue() != 0)
            {
                this.m_data = LogicDataTables.GetDataById(id.GetIntValue());
            }

            this.m_count = LogicJSONHelper.GetInt(jsonObject, "cnt");
            int persistedLevel = LogicJSONHelper.GetInt(jsonObject, "lvl");
            this.m_level = this.m_data is LogicCombatItemData combatItem ? combatItem.PersistedLevelToUnitLevel(persistedLevel) : persistedLevel;
        }

        public void WriteToJSON(LogicJSONObject jsonObject)
        {
            jsonObject.Put("id", new LogicJSONNumber(this.m_data != null ? this.m_data.GetGlobalID() : 0));
            jsonObject.Put("cnt", new LogicJSONNumber(this.m_count));
            jsonObject.Put("lvl", new LogicJSONNumber(this.m_data is LogicCombatItemData combatItem ? combatItem.UnitLevelToPersistedLevel(this.m_level) : this.m_level));
        }
    }
}
