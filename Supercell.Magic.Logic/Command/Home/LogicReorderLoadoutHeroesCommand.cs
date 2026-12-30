using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Moves a hero of an army to another place.</summary>
	public sealed class LogicReorderLoadoutHeroesCommand : LogicCommand
	{
		private int i_toIndex;
		private int i_loadoutIndex;
		private int i_loadoutType;
		private int i_fromIndex;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_toIndex = stream.ReadVInt();
			i_loadoutIndex = stream.ReadVInt();
			i_loadoutType = stream.ReadVInt();
			i_fromIndex = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_toIndex);
			encoder.WriteVInt(i_loadoutIndex);
			encoder.WriteVInt(i_loadoutType);
			encoder.WriteVInt(i_fromIndex);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REORDER_LOADOUT_HEROES;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicReorderLoadoutHeroesCommand::execute (0x1008B2A44)
			if (i_fromIndex == i_toIndex)
			{
				return -1;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);

			if (loadout.IsEmpty())
			{
				return -2;
			}

			int slotsCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

			if (i_fromIndex < 0 || i_fromIndex >= slotsCount)
			{
				return -3;
			}

			if (i_toIndex < 0 || i_toIndex >= slotsCount)
			{
				return -4;
			}

			loadout.ReorderSlot(LogicArmySlotType.HERO, i_fromIndex, i_toIndex);

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadoutToHeroes(false);
			}

			return 0;
		}
	}
}