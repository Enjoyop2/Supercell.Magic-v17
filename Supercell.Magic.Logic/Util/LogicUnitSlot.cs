using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Util
{
	public class LogicUnitSlot
	{
		private LogicData m_data;

		private int i_level;
		private int i_count;

		public LogicUnitSlot(LogicData data, int level, int count)
		{
			m_data = data;
			i_level = level;
			i_count = count;
		}

		public void Destruct()
		{
			m_data = null;
		}

		public void Decode(ByteStream stream)
		{
			m_data = ByteStreamHelper.ReadDataReference(stream);
			i_count = stream.ReadVInt();
			int persistedLevel = stream.ReadVInt();
			i_level = m_data is LogicCombatItemData combatItem
				? combatItem.PersistedLevelToUnitLevel(persistedLevel)
				: persistedLevel;
		}

		public void Encode(ChecksumEncoder encoder)
		{
			ByteStreamHelper.WriteDataReference(encoder, m_data);
			encoder.WriteVInt(i_count);
			int persistedLevel = m_data is LogicCombatItemData combatItem
				? combatItem.UnitLevelToPersistedLevel(i_level)
				: i_level;
			encoder.WriteVInt(persistedLevel);
		}

		public LogicData GetData()
		{
			return m_data;
		}

		public int GetCount()
		{
			return i_count;
		}

		public int GetLevel()
		{
			return i_level;
		}

		public void GetChecksum(ChecksumHelper checksumHelper)
		{
			checksumHelper.StartObject("LogicUnitSlot");

			if (m_data != null)
			{
				checksumHelper.WriteValue("globalID", m_data.GetGlobalID());
			}

			checksumHelper.WriteValue("m_level", i_level);
			checksumHelper.WriteValue("m_count", i_count);
			checksumHelper.EndObject();
		}

		public void SetCount(int count)
		{
			i_count = count;
		}

		public LogicUnitSlot Clone()
		{
			return new LogicUnitSlot(m_data, i_level, i_count);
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
				if (slots[i].m_data == data && slots[i].i_level == level)
				{
					return i;
				}
			}

			return -1;
		}

		public static int GetCount(LogicArrayList<LogicUnitSlot> slots, LogicCombatItemData data, int level)
		{
			int index = LogicUnitSlot.GetDataIndex(slots, data, level);
			return index != -1 ? slots[index].i_count : 0;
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

		/// <summary>Small units first, then by id and level.</summary>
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
			return (((LogicCombatItemData)slot.m_data).GetHousingSpace(), slot.m_data.GetGlobalID(), slot.i_level);
		}

		public void ReadFromJSON(LogicJSONObject jsonObject)
		{
			LogicJSONNumber id = jsonObject.GetJSONNumber("id");

			if (id != null && id.GetIntValue() != 0)
			{
				m_data = LogicDataTables.GetDataById(id.GetIntValue());
			}

			i_count = LogicJSONHelper.GetInt(jsonObject, "cnt");
			int persistedLevel = LogicJSONHelper.GetInt(jsonObject, "lvl");
			i_level = m_data is LogicCombatItemData combatItem ? combatItem.PersistedLevelToUnitLevel(persistedLevel) : persistedLevel;
		}

		public void WriteToJSON(LogicJSONObject jsonObject)
		{
			jsonObject.Put("id", new LogicJSONNumber(m_data != null ? m_data.GetGlobalID() : 0));
			jsonObject.Put("cnt", new LogicJSONNumber(i_count));
			jsonObject.Put("lvl", new LogicJSONNumber(m_data is LogicCombatItemData combatItem ? combatItem.UnitLevelToPersistedLevel(i_level) : i_level));
		}
	}
}