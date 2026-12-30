using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The player has seen the new Town Hall level in the Chief's Journey.</summary>
	public sealed class LogicChiefsJourneySeenNewTownHallCommand : LogicCommand
	{
		private bool b_value20;
		private int i_level;
		private int i_villageType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_value20 = stream.ReadBoolean();
			i_level = stream.ReadVInt();
			i_villageType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_value20);
			encoder.WriteVInt(i_level);
			encoder.WriteVInt(i_villageType);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CHIEFS_JOURNEY_SEEN_NEW_TOWN_HALL;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicChiefsJourneySeenNewTownHallCommand::execute (0x10084D2F0)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -1;
			}

			playerAvatar.MarkChiefsJourneyTownHallAsSeen(i_villageType, i_level);
			level.GetGameListener().Slot1320(i_villageType, i_level, b_value20);
			return 0;
		}
	}
}