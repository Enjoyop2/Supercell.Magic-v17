using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Takes all units of one kind out of an army: troops, spells, siege machines or clan castle troops.</summary>
	public sealed class LogicRemoveAllUnitsFromArmyLoadoutCommand : LogicCommand
	{
		private int i_loadoutIndex;
		private int i_slotType;
		private int i_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_loadoutIndex = stream.ReadVInt();
			i_slotType = stream.ReadVInt();
			i_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_loadoutIndex);
			encoder.WriteVInt(i_slotType);
			encoder.WriteVInt(i_loadoutType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REMOVE_ALL_UNITS_FROM_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicRemoveAllUnitsFromArmyLoadoutCommand::execute (0x1008AC438)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (i_slotType == LogicArmySlotType.COUNT)
			{
				return -3;
			}

			if (!LogicArmySlotType.IsUnit(i_slotType))
			{
				return -4;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);

			if (loadout.GetSlotsCount(i_slotType) == 0)
			{
				return -5;
			}

			LogicCombatItemData data = loadout.GetSlotAt(i_slotType, 0).GetCombatItemData();

			if (data == null)
			{
				return -9;
			}

			loadout.ClearSlots(i_slotType);

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToUnits(data.GetProductionQueueType());
			}
			else if (i_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				if (i_slotType == LogicArmySlotType.CLAN_CASTLE)
				{
					level.GetHomeOwnerAvatar().ClearFriendlyAllianceUnits();
				}
				else
				{
					level.ApplyFriendlyArmyLoadoutToUnits();
				}
			}

			return 0;
		}
	}
}