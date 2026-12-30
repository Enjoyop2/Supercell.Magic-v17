using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Empties an army. A saved one also goes to the end of the list.</summary>
	public sealed class LogicClearArmyLoadoutCommand : LogicCommand
	{
		private int i_loadoutIndex;
		private int i_loadoutType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_loadoutIndex = stream.ReadVInt();
			i_loadoutType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_loadoutIndex);
			encoder.WriteVInt(i_loadoutType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLEAR_ARMY_LOADOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicClearArmyLoadoutCommand::execute (0x10085ED40)
			if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
			{
				return -1;
			}

			if (i_loadoutType < LogicArmyLoadout.TYPE_ACTIVE || i_loadoutType > LogicArmyLoadout.TYPE_FRIENDLY)
			{
				return -3;
			}

			LogicArmyLoadout loadout = level.GetArmyLoadout(i_loadoutType, i_loadoutIndex);

			for (int i = 0; i < LogicArmySlotType.COUNT; i++)
			{
				loadout.ClearSlots(i);
			}

			loadout.TryInsertEmptyHeroSlots(level.GetHomeOwnerAvatar().GetNumHeroSlots() - 1);
			loadout.SetCustomName(string.Empty);

			if (i_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
			{
				level.ApplyActiveArmyLoadout(false);
			}
			else if (i_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
			{
				level.ApplyFriendlyArmyLoadoutToUnits();
				level.ApplyFriendlyArmyLoadoutToHeroes();
				level.GetHomeOwnerAvatar().SetFriendlyAllianceUnits(level.GetFriendlyArmyLoadout());
			}
			else
			{
				LogicArrayList<LogicArmyLoadout> savedLoadouts = level.GetSavedArmyLoadouts();

				savedLoadouts.Remove(i_loadoutIndex);
				savedLoadouts.Add(loadout);
			}

			return 0;
		}
	}
}