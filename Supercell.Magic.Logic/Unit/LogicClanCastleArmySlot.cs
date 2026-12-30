using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Unit
{
	/// <summary>v17.360.13 LogicClanCastleArmySlot: donated units, which have a level of their own.</summary>
	public class LogicClanCastleArmySlot : LogicArmySlot
	{
		private int i_count;
		private int i_level;

		public LogicClanCastleArmySlot()
		{
			// LogicClanCastleArmySlot.
		}

		/// <summary>Takes any unit, also one that nobody can donate.</summary>
		public LogicClanCastleArmySlot(LogicCombatItemData data, int count, int level)
		{
			SetCombatItemData(data);
			i_count = count;
			i_level = level;
		}

		public override int GetSlotType()
		{
			return LogicArmySlotType.CLAN_CASTLE;
		}

		public override int GetCount()
		{
			return i_count;
		}

		public override bool TrySetCount(int count)
		{
			if (count < 0)
			{
				return false;
			}

			i_count = count;
			return true;
		}

		public int GetLevel()
		{
			return i_level;
		}

		public override bool TrySetLevel(int level)
		{
			i_level = level;
			return true;
		}

		public override LogicArmySlot Clone()
		{
			return new LogicClanCastleArmySlot(GetCombatItemData(), i_count, i_level);
		}

		public override int GetHashCode()
		{
			uint hash = (uint)base.GetHashCode();

			hash ^= (uint)i_count + (hash << 6) + (hash >> 2) - 1640531527;
			hash ^= (hash << 6) + 2 * (uint)i_level + (hash >> 2) - 1640531527;

			return (int)hash;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_level);
			encoder.WriteVInt(i_count);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_level = stream.ReadVInt();
			i_count = stream.ReadVInt();
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);
			i_count = LogicJSONHelper.GetInt(jsonObject, "m_count", 0);
			i_level = LogicJSONHelper.GetInt(jsonObject, "m_level", 0);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			jsonObject.Put("m_count", new LogicJSONNumber(i_count));
			jsonObject.Put("m_level", new LogicJSONNumber(i_level));
			return jsonObject;
		}
	}
}