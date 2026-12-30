using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAvatarTournamentResultCommand : LogicServerCommand
	{
		private int i_seasonId;
		private int i_seasonMonth;
		private int i_seasonYear;
		private int i_rank;
		private int i_score;
		private int i_scoreChange;
		private int i_villageType;

		// On the wire at offset 56, never read by Game.i64.
		private long m_unused56;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			i_seasonId = stream.ReadInt();
			i_seasonMonth = stream.ReadInt();
			i_seasonYear = stream.ReadInt();
			i_score = stream.ReadInt();
			i_rank = stream.ReadInt();
			i_scoreChange = stream.ReadInt();
			i_villageType = stream.ReadInt();
			m_unused56 = stream.ReadLongLong();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_seasonId);
			encoder.WriteInt(i_seasonMonth);
			encoder.WriteInt(i_seasonYear);
			encoder.WriteInt(i_score);
			encoder.WriteInt(i_rank);
			encoder.WriteInt(i_scoreChange);
			encoder.WriteInt(i_villageType);
			encoder.WriteLongLong(m_unused56);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicAvatarTournamentStats stats;

			if (i_villageType == 1)
			{
				stats = playerAvatar.GetAvatarDuelTournamentStats();

				if (stats.LastId == i_seasonId)
				{
					return -1;
				}

				playerAvatar.SetBuilderBaseTrophies(playerAvatar.GetBuilderBaseTrophies() - i_scoreChange);
				playerAvatar.SetDuelPrestigeScore(playerAvatar.GetDuelPrestigeScore() + i_scoreChange);
			}
			else
			{
				if (i_villageType != 0)
				{
					return -2;
				}

				stats = playerAvatar.GetAvatarTournamentStats();

				if (stats.LastId == i_seasonId)
				{
					return -1;
				}

				playerAvatar.SetScore(playerAvatar.GetScore() - i_scoreChange);
				playerAvatar.SetPrestigeScore(playerAvatar.GetPrestigeScore() + i_scoreChange);
			}

			stats.LastId = i_seasonId;
			stats.LastMonth = i_seasonMonth;
			stats.LastYear = i_seasonYear;
			stats.LastRank = i_rank;
			stats.LastScore = i_score;

			bool bestSeason = stats.BestId == 0 || i_rank < stats.BestRank || i_rank == stats.BestRank && i_score > stats.BestScore;

			if (bestSeason)
			{
				stats.BestId = i_seasonId;
				stats.BestMonth = i_seasonMonth;
				stats.BestYear = i_seasonYear;
				stats.BestRank = i_rank;
				stats.BestScore = i_score;
			}

			playerAvatar.GetChangeListener().LegendSeasonScoreChanged(i_seasonId, i_score, i_scoreChange, bestSeason, i_villageType);
			level.GetGameListener().LegendSeasonScoreChanged(i_seasonId, i_score, i_scoreChange, bestSeason, i_villageType);

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.AVATAR_TOURNAMENT_RESULT;
		}
	}
}