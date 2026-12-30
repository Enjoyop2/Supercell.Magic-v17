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
		private int m_loadoutIndex;
		private int m_slotType;
		private int m_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_loadoutIndex = stream.ReadVInt();
			m_slotType = stream.ReadVInt();
			m_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_loadoutIndex);
			encoder.WriteVInt(m_slotType);
			encoder.WriteVInt(m_loadoutType);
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

			if (m_slotType == LogicArmySlotType.COUNT)
			{
				return -3;
			}

			if (!LogicArmySlotType.IsUnit(m_slotType))
			{
				return -4;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);

			if (loadout.GetSlotsCount(m_slotType) == 0)
			{
				return -5;
			}

			LogicCombatItemData data = loadout.GetSlotAt(m_slotType, 0).GetCombatItemData();

			if (data == null)
			{
				return -9;
			}

			loadout.ClearSlots(m_slotType);

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToUnits(data.GetProductionQueueType());
			}
			else if (m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				if (m_slotType == LogicArmySlotType.CLAN_CASTLE)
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