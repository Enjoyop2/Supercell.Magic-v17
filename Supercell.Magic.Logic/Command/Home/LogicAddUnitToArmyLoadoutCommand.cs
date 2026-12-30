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
		private int i_count;
		private int i_loadoutIndex;
		private int i_slotType;
		private int i_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_data = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
			i_count = stream.ReadVInt();
			i_loadoutIndex = stream.ReadVInt();
			i_slotType = stream.ReadVInt();
			i_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			ByteStreamHelper.WriteDataReference(encoder, m_data);
			encoder.WriteVInt(i_count);
			encoder.WriteVInt(i_loadoutIndex);
			encoder.WriteVInt(i_slotType);
			encoder.WriteVInt(i_loadoutType);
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

			if (i_slotType == LogicArmySlotType.COUNT)
			{
				return -3;
			}

			if (!LogicArmySlotType.IsUnit(i_slotType))
			{
				return -4;
			}

			if (m_data == null)
			{
				return -5;
			}

			if (!LogicArmySlotType.IsCombatItemAllowed(i_slotType, m_data))
			{
				return -6;
			}

			if (i_count < 1)
			{
				return -7;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);

			if (loadout.GetCanAddItemCount(i_slotType, m_data, level) < i_count)
			{
				return -10;
			}

			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
			int maxDonationLevel = m_data.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel());
			int slotIndex = loadout.GetItemIndex(i_slotType, m_data);

			if (slotIndex != -1)
			{
				loadout.TryChangeCount(i_slotType, slotIndex, i_count);
			}
			else
			{
				loadout.TryAddSlot(LogicArmySlot.TryCreate(i_slotType, m_data, i_count, maxDonationLevel));
			}

			bool clanCastle = i_slotType == LogicArmySlotType.CLAN_CASTLE;

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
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
			else if (i_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				if (clanCastle)
				{
					for (int i = 0; i < i_count; i++)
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