using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Puts units into an army. The units of the active army are ready at once.</summary>
	public sealed class LogicAddUnitToArmyLoadoutCommand : LogicCommand
	{
		private LogicCombatItemData m_data;
		private int m_count;
		private int m_loadoutIndex;
		private int m_slotType;
		private int m_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_data = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
			m_count = stream.ReadVInt();
			m_loadoutIndex = stream.ReadVInt();
			m_slotType = stream.ReadVInt();
			m_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			ByteStreamHelper.WriteDataReference(encoder, m_data);
			encoder.WriteVInt(m_count);
			encoder.WriteVInt(m_loadoutIndex);
			encoder.WriteVInt(m_slotType);
			encoder.WriteVInt(m_loadoutType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ADD_UNIT_TO_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicAddUnitToArmyLoadoutCommand::execute (0x100813644)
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

			if (m_data == null)
			{
				return -5;
			}

			if (!LogicArmySlotType.IsCombatItemAllowed(m_slotType, m_data))
			{
				return -6;
			}

			if (m_count < 1)
			{
				return -7;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);

			if (loadout.GetCanAddItemCount(m_slotType, m_data, level) < m_count)
			{
				return -10;
			}

			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
			int maxDonationLevel = m_data.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel());
			int slotIndex = loadout.GetItemIndex(m_slotType, m_data);

			if (slotIndex != -1)
			{
				loadout.TryChangeCount(m_slotType, slotIndex, m_count);
			}
			else
			{
				loadout.TryAddSlot(LogicArmySlot.TryCreate(m_slotType, m_data, m_count, maxDonationLevel));
			}

			bool clanCastle = m_slotType == LogicArmySlotType.CLAN_CASTLE;

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				if (clanCastle)
				{
					level.SetRequiredReinforcementsFromLoadout(loadout);
					level.ApplyRequiredReinforcementsToActiveLoadout();
				}
				else
				{
					level.ApplyActiveArmyLoadoutToUnits(m_data.GetProductionQueueType());
				}
			}
			else if (m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				if (clanCastle)
				{
					for (int i = 0; i < m_count; i++)
					{
						homeOwnerAvatar.AddFriendlyAllianceUnit(m_data, maxDonationLevel);
					}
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