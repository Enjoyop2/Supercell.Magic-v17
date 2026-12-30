using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Takes units out of a slot of an army.</summary>
	public sealed class LogicRemoveUnitFromArmyLoadoutCommand : LogicCommand
	{
		private int m_count;
		private int m_slotType;
		private int m_loadoutType;
		private int m_loadoutIndex;
		private int m_slotIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_count = stream.ReadVInt();
			m_slotType = stream.ReadVInt();
			m_loadoutType = stream.ReadVInt();
			m_loadoutIndex = stream.ReadVInt();
			m_slotIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_count);
			encoder.WriteVInt(m_slotType);
			encoder.WriteVInt(m_loadoutType);
			encoder.WriteVInt(m_loadoutIndex);
			encoder.WriteVInt(m_slotIndex);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REMOVE_UNIT_FROM_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicRemoveUnitFromArmyLoadoutCommand::execute (0x1008B1788)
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

			if (m_slotIndex < 0)
			{
				return -5;
			}

			if (m_count < 1)
			{
				return -6;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);

			if (m_slotIndex >= loadout.GetSlotsCount(m_slotType))
			{
				return -7;
			}

			LogicArmySlot slot = loadout.GetSlotAt(m_slotType, m_slotIndex);
			LogicCombatItemData data = slot.GetCombatItemData();

			if (slot.GetCount() < 1)
			{
				return -8;
			}

			if (data == null)
			{
				return -9;
			}

			loadout.TryChangeCount(m_slotType, m_slotIndex, -LogicMath.Min(slot.GetCount(), m_count));

			bool clanCastle = m_slotType == LogicArmySlotType.CLAN_CASTLE;

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				if (clanCastle)
				{
					level.SetRequiredReinforcementsFromLoadout(loadout);
				}
				else
				{
					level.ApplyActiveArmyLoadoutToUnits(data.GetProductionQueueType());
				}
			}
			else if (m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				if (clanCastle)
				{
					LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
					homeOwnerAvatar.RemoveFriendlyAllianceUnits(data, data.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel()), m_count);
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