using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Unit
{
	/// <summary>v17.360.13 LogicUnitArmySlot: a number of units of one kind.</summary>
	public abstract class LogicUnitArmySlot : LogicArmySlot
	{
		private int m_count;

		public override int GetCount()
		{
			return m_count;
		}

		public override bool TrySetCount(int count)
		{
			if (count < 0)
			{
				return false;
			}

			m_count = count;
			return true;
		}

		public override LogicArmySlot Clone()
		{
			LogicUnitArmySlot slot = (LogicUnitArmySlot)LogicArmySlot.Create(GetSlotType());

			slot.SetCombatItemData(GetCombatItemData());
			slot.m_count = m_count;

			return slot;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_count);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_count = stream.ReadVInt();
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);
			m_count = LogicJSONHelper.GetInt(jsonObject, "m_count", 0);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();
			jsonObject.Put("m_count", new LogicJSONNumber(m_count));
			return jsonObject;
		}
	}
}