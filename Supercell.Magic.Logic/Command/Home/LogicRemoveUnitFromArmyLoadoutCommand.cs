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
		private int i_count;
		private int i_slotType;
		private int i_loadoutType;
		private int i_loadoutIndex;
		private int i_slotIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_count = stream.ReadVInt();
			i_slotType = stream.ReadVInt();
			i_loadoutType = stream.ReadVInt();
			i_loadoutIndex = stream.ReadVInt();
			i_slotIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_count);
			encoder.WriteVInt(i_slotType);
			encoder.WriteVInt(i_loadoutType);
			encoder.WriteVInt(i_loadoutIndex);
			encoder.WriteVInt(i_slotIndex);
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

			if (i_slotType == LogicArmySlotType.COUNT)
			{
				return -3;
			}

			if (!LogicArmySlotType.IsUnit(i_slotType))
			{
				return -4;
			}

			if (i_slotIndex < 0)
			{
				return -5;
			}

			if (i_count < 1)
			{
				return -6;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);

			if (i_slotIndex >= loadout.GetSlotsCount(i_slotType))
			{
				return -7;
			}

			LogicArmySlot slot = loadout.GetSlotAt(i_slotType, i_slotIndex);
			LogicCombatItemData data = slot.GetCombatItemData();

			if (slot.GetCount() < 1)
			{
				return -8;
			}

			if (data == null)
			{
				return -9;
			}

			loadout.TryChangeCount(i_slotType, i_slotIndex, -LogicMath.Min(slot.GetCount(), i_count));

			bool clanCastle = i_slotType == LogicArmySlotType.CLAN_CASTLE;

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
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
			else if (i_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				if (clanCastle)
				{
					LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
					homeOwnerAvatar.RemoveFriendlyAllianceUnits(data, data.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel()), i_count);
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