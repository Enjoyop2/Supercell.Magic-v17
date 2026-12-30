using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicLeagueNotificationsSeenCommand : LogicCommand
	{
		private int i_lastLeagueRank;
		private int i_lastSeasonSeen;

		public override void Decode(ByteStream stream)
		{
			i_lastLeagueRank = stream.ReadInt();
			i_lastSeasonSeen = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_lastLeagueRank);
			encoder.WriteInt(i_lastSeasonSeen);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.LEAGUE_NOTIFICATIONS_SEEN;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			level.SetLastSeenLeague(i_lastLeagueRank);
			level.SetLeagueShuffleInfoPending(false);
			level.SetLastSeenSeason(i_lastSeasonSeen);

			return 0;
		}
	}
}