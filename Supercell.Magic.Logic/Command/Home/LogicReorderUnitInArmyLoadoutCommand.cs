using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Moves a unit of an army to another place.</summary>
	public sealed class LogicReorderUnitInArmyLoadoutCommand : LogicCommand
	{
		private int i_loadoutType;
		private int i_loadoutIndex;
		private int i_fromIndex;
		private int i_toIndex;
		private int i_slotType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_loadoutType = stream.ReadVInt();
			i_loadoutIndex = stream.ReadVInt();
			i_fromIndex = stream.ReadVInt();
			i_toIndex = stream.ReadVInt();
			i_slotType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_loadoutType);
			encoder.WriteVInt(i_loadoutIndex);
			encoder.WriteVInt(i_fromIndex);
			encoder.WriteVInt(i_toIndex);
			encoder.WriteVInt(i_slotType);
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

			if (i_slotType == LogicArmySlotType.COUNT)
			{
				return -3;
			}

			if (i_fromIndex < 0 || i_toIndex < 0)
			{
				return -4;
			}

			if (i_fromIndex == i_toIndex)
			{
				return -5;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);
			int slotsCount = loadout.GetSlotsCount(i_slotType);

			if (i_fromIndex >= slotsCount || i_toIndex >= slotsCount)
			{
				return -6;
			}

			loadout.ReorderSlot(i_slotType, i_fromIndex, i_toIndex);

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToUnits();
				level.GetHomeOwnerAvatar().SortAvatarActiveArmyToLoadoutOrder();
			}
			else if (i_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				level.ApplyFriendlyArmyLoadoutToUnits();
			}

			return 0;
		}
	}
}