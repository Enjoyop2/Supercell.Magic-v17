using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Avatar
{
	public sealed class LogicBuilderBaseUnitSlot
	{
		private LogicData m_slot;
		private LogicData m_unit;
		private int i_stage;
		private int i_unitCount;
		private int i_totalUnitCount;

		public LogicData Slot
		{
			get => m_slot; set => m_slot = value;
		}
		public LogicData Unit
		{
			get => m_unit; set => m_unit = value;
		}
		public int Stage
		{
			get => i_stage; set => i_stage = value;
		}
		public int UnitCount
		{
			get => i_unitCount; set => i_unitCount = value;
		}
		public int TotalUnitCount
		{
			get => i_totalUnitCount; set => i_totalUnitCount = value;
		}

		// The deployed units are used by the checksum, outside the avatar wire record.
		private readonly LogicArrayList<LogicCharacter> m_units = new LogicArrayList<LogicCharacter>();

		// True once a unit of the slot was placed.
		private bool b_value48;

		public LogicArrayList<LogicCharacter> GetUnits()
		{
			return m_units;
		}

		public void AddUnit(LogicCharacter character)
		{
			// v17.360.13 LogicBuilderBaseUnitSlot::addUnit (0x100E4F4DC)
			m_units.Add(character);
			b_value48 = true;
		}

		public bool RemoveUnit(LogicCharacter character)
		{
			int idx = m_units.IndexOf(character);

			if (idx == -1)
			{
				return false;
			}

			m_units.Remove(idx);

			return true;
		}

		public bool ContainsUnit(LogicCharacter character)
		{
			return m_units.IndexOf(character) != -1;
		}

		public bool ContainsUnitByData(LogicCharacterData data)
		{
			for (int i = 0; i < m_units.Size(); i++)
			{
				if (m_units[i].GetData() == data)
				{
					return true;
				}
			}

			return false;
		}

		public LogicCharacter GetHighestHPRecalledUnit()
		{
			LogicCharacter highest = null;
			int highestHitpoints = 0;

			for (int i = 0; i < m_units.Size(); i++)
			{
				LogicCharacter character = m_units[i];

				if (character.GetRecalled() && !character.GetValue394())
				{
					int hitpoints = character.GetHitpointComponent().GetHitpoints();

					if (hitpoints > highestHitpoints)
					{
						highestHitpoints = hitpoints;
						highest = character;
					}
				}
			}

			return highest;
		}

		public bool HasRecalledUnits()
		{
			return GetRecalledUnitCount() > 0;
		}

		public int GetRecalledUnitCount()
		{
			bool heroSlot = IsHeroSlot();
			int count = 0;

			for (int i = 0; i < m_units.Size(); i++)
			{
				LogicCharacter character = m_units[i];

				if (character.GetRecalled() && !character.GetValue394() && (!heroSlot || character.GetData() == this.Unit))
				{
					++count;
				}
			}

			return count;
		}

		public bool GetValue48()
		{
			return b_value48;
		}

		// Inlined store at +48 in LogicAvatar::refreshBuilderBaseUnitCounts (0x10073ED58).
		internal void SetValue48(bool value)
		{
			b_value48 = value;
		}

		public void Decode(ByteStream stream)
		{
			this.TotalUnitCount = stream.ReadVInt();
			this.Slot = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BB_UNIT_SLOT);
			this.Stage = stream.ReadVInt();
			this.UnitCount = stream.ReadVInt();
			this.Unit = ByteStreamHelper.ReadDataReference(stream, IsHeroSlot() ? LogicDataType.HERO : LogicDataType.CHARACTER);
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(this.TotalUnitCount);
			ByteStreamHelper.WriteDataReference(encoder, this.Slot);
			encoder.WriteVInt(this.Stage);
			encoder.WriteVInt(this.UnitCount);
			ByteStreamHelper.WriteDataReference(encoder, this.Unit);
		}

		public void GetChecksum(ChecksumHelper checksumHelper)
		{
			checksumHelper.StartObject("LogicBuilderBaseUnitSlot");
			if (this.Unit != null)
				checksumHelper.WriteValue("globalID", this.Unit.GetGlobalID());
			checksumHelper.WriteValue("m_unitCount", this.UnitCount);
			checksumHelper.WriteValue("m_totalUnitCount", this.TotalUnitCount);
			checksumHelper.WriteValue("m_stage", this.Stage);
			checksumHelper.StartArray("units");
			for (int i = 0; i < m_units.Size(); i++)
				checksumHelper.WriteValue("gid", m_units[i].GetGlobalID());
			checksumHelper.EndArray();
			checksumHelper.EndObject();
		}

		internal void Load(LogicJSONObject json)
		{
			this.Slot = LogicJSONHelper.GetDataFromObject(json, "slot", LogicDataType.BB_UNIT_SLOT, null);
			this.Stage = LogicJSONHelper.GetInt(json, "stage", 0);
			this.UnitCount = LogicJSONHelper.GetInt(json, "count", 0);
			this.TotalUnitCount = LogicJSONHelper.GetInt(json, "total", 0);
			this.Unit = LogicJSONHelper.GetDataFromObject(json, "unit", IsHeroSlot() ? LogicDataType.HERO : LogicDataType.CHARACTER, null);
		}

		internal void Save(LogicJSONObject json)
		{
			if (this.Slot != null)
			{
				LogicJSONHelper.PutDataToObjectAsInt(json, "slot", this.Slot);
			}

			LogicJSONHelper.SetInt(json, "stage", this.Stage);
			LogicJSONHelper.SetInt(json, "count", this.UnitCount);
			LogicJSONHelper.SetInt(json, "total", this.TotalUnitCount);
			LogicJSONHelper.PutDataToObjectAsInt(json, "unit", this.Unit);
		}

		public bool IsHeroSlot()
		{
			return this.Slot?.GetBooleanValue("Hero", 0) == true;
		}
	}
}