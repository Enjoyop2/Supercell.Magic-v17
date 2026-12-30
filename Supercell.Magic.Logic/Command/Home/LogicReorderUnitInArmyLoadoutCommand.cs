using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Moves a unit of an army to another place.</summary>
	public sealed class LogicReorderUnitInArmyLoadoutCommand : LogicCommand
	{
		private int m_loadoutType;
		private int m_loadoutIndex;
		private int m_fromIndex;
		private int m_toIndex;
		private int m_slotType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_loadoutType = stream.ReadVInt();
			m_loadoutIndex = stream.ReadVInt();
			m_fromIndex = stream.ReadVInt();
			m_toIndex = stream.ReadVInt();
			m_slotType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_loadoutType);
			encoder.WriteVInt(m_loadoutIndex);
			encoder.WriteVInt(m_fromIndex);
			encoder.WriteVInt(m_toIndex);
			encoder.WriteVInt(m_slotType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REORDER_UNIT_IN_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicReorderUnitInArmyLoadoutCommand::execute (0x1008B620C)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (m_slotType == LogicArmySlotType.COUNT)
			{
				return -3;
			}

			if (m_fromIndex < 0 || m_toIndex < 0)
			{
				return -4;
			}

			if (m_fromIndex == m_toIndex)
			{
				return -5;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);
			int slotsCount = loadout.GetSlotsCount(m_slotType);

			if (m_fromIndex >= slotsCount || m_toIndex >= slotsCount)
			{
				return -6;
			}

			loadout.ReorderSlot(m_slotType, m_fromIndex, m_toIndex);

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToUnits();
				level.GetHomeOwnerAvatar().SortAvatarActiveArmyToLoadoutOrder();
			}
			else if (m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				level.ApplyFriendlyArmyLoadoutToUnits();
			}

			return 0;
		}
	}
}