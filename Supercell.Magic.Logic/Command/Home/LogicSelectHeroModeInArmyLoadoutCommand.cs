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
		private int m_loadoutType;
		private int m_heroMode;
		private int m_loadoutIndex;
		private int m_heroSlotIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_loadoutType = stream.ReadVInt();
			m_heroMode = stream.ReadVInt();
			m_loadoutIndex = stream.ReadVInt();
			m_heroSlotIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_loadoutType);
			encoder.WriteVInt(m_heroMode);
			encoder.WriteVInt(m_loadoutIndex);
			encoder.WriteVInt(m_heroSlotIndex);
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

			if (m_heroSlotIndex < 0)
			{
				return -3;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);

			if (m_heroSlotIndex >= loadout.GetSlotsCount(LogicArmySlotType.HERO))
			{
				return -5;
			}

			LogicHeroArmySlot slot = loadout.GetHeroSlotAt(m_heroSlotIndex);

			if (m_heroMode == slot.GetHeroMode())
			{
				return 0;
			}

			if (!slot.TrySetHeroMode(m_heroMode))
			{
				return -6;
			}

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

				playerAvatar.SetHeroMode(slot.GetHeroData(), m_heroMode);
				playerAvatar.GetChangeListener().CommodityCountChanged(3, slot.GetHeroData(), m_heroMode);
			}

			return 0;
		}
	}
}