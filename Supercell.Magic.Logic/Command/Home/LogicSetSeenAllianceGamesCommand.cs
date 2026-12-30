using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSetSeenAllianceGamesCommand : LogicCommand
	{
		private int i_gamesId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_gamesId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_gamesId);
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetState() != 1)
			{
				return -1;
			}

			if (level.GetAllianceGamesManager().GetLastSeenGamesId() == i_gamesId)
			{
				return -2;
			}

			level.GetAllianceGamesManager().SetLastSeenGamesId(i_gamesId);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_SEEN_ALLIANCE_GAMES;
		}
	}
}