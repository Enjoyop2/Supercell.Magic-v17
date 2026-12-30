using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Moves a hero of an army to another place.</summary>
	public sealed class LogicReorderLoadoutHeroesCommand : LogicCommand
	{
		private int m_toIndex;
		private int m_loadoutIndex;
		private int m_loadoutType;
		private int m_fromIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_toIndex = stream.ReadVInt();
			m_loadoutIndex = stream.ReadVInt();
			m_loadoutType = stream.ReadVInt();
			m_fromIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_toIndex);
			encoder.WriteVInt(m_loadoutIndex);
			encoder.WriteVInt(m_loadoutType);
			encoder.WriteVInt(m_fromIndex);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REORDER_LOADOUT_HEROES;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicReorderLoadoutHeroesCommand::execute (0x1008B2A44)
			if (m_fromIndex == m_toIndex)
			{
				return -1;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(m_loadoutType, m_loadoutIndex);

			if (loadout.IsEmpty())
			{
				return -2;
			}

			int slotsCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

			if (m_fromIndex < 0 || m_fromIndex >= slotsCount)
			{
				return -3;
			}

			if (m_toIndex < 0 || m_toIndex >= slotsCount)
			{
				return -4;
			}

			loadout.ReorderSlot(LogicArmySlotType.HERO, m_fromIndex, m_toIndex);

			if (m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToHeroes(false);
			}

			return 0;
		}
	}
}