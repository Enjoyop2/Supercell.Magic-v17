using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Switches the mode of a hero in an army.</summary>
	public sealed class LogicSelectHeroModeInArmyLoadoutCommand : LogicCommand
	{
		private int i_loadoutType;
		private int i_heroMode;
		private int i_loadoutIndex;
		private int i_heroSlotIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_loadoutType = stream.ReadVInt();
			i_heroMode = stream.ReadVInt();
			i_loadoutIndex = stream.ReadVInt();
			i_heroSlotIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_loadoutType);
			encoder.WriteVInt(i_heroMode);
			encoder.WriteVInt(i_loadoutIndex);
			encoder.WriteVInt(i_heroSlotIndex);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SELECT_HERO_MODE_IN_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSelectHeroModeInArmyLoadoutCommand::execute (0x1008D336C)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (i_heroSlotIndex < 0)
			{
				return -3;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);

			if (i_heroSlotIndex >= loadout.GetSlotsCount(LogicArmySlotType.HERO))
			{
				return -5;
			}

			LogicHeroArmySlot slot = loadout.GetHeroSlotAt(i_heroSlotIndex);

			if (i_heroMode == slot.GetHeroMode())
			{
				return 0;
			}

			if (!slot.TrySetHeroMode(i_heroMode))
			{
				return -6;
			}

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

				playerAvatar.SetHeroMode(slot.GetHeroData(), i_heroMode);
				playerAvatar.GetChangeListener().CommodityCountChanged(3, slot.GetHeroData(), i_heroMode);
			}

			return 0;
		}
	}
}