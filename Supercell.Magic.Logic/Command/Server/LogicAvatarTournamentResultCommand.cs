using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAvatarTournamentResultCommand : LogicServerCommand
	{
		private int m_seasonId;
		private int m_seasonMonth;
		private int m_seasonYear;
		private int m_rank;
		private int m_score;
		private int m_scoreChange;
		private int m_villageType;

		// On the wire at offset 56, never read by Game.i64.
		private long m_unused56;

		public override void Destruct()
		{
			base.Destruct();
		}

		public override void Decode(ByteStream stream)
		{
			m_seasonId = stream.ReadInt();
			m_seasonMonth = stream.ReadInt();
			m_seasonYear = stream.ReadInt();
			m_score = stream.ReadInt();
			m_rank = stream.ReadInt();
			m_scoreChange = stream.ReadInt();
			m_villageType = stream.ReadInt();
			m_unused56 = stream.ReadLongLong();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_seasonId);
			encoder.WriteInt(m_seasonMonth);
			encoder.WriteInt(m_seasonYear);
			encoder.WriteInt(m_score);
			encoder.WriteInt(m_rank);
			encoder.WriteInt(m_scoreChange);
			encoder.WriteInt(m_villageType);
			encoder.WriteLongLong(m_unused56);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicAvatarTournamentStats stats;

			if (m_villageType == 1)
			{
				stats = playerAvatar.GetAvatarDuelTournamentStats();

				if (stats.LastId == m_seasonId)
				{
					return -1;
				}

				playerAvatar.SetBuilderBaseTrophies(playerAvatar.GetBuilderBaseTrophies() - m_scoreChange);
				playerAvatar.SetDuelPrestigeScore(playerAvatar.GetDuelPrestigeScore() + m_scoreChange);
			}
			else
			{
				if (m_villageType != 0)
				{
					return -2;
				}

				stats = playerAvatar.GetAvatarTournamentStats();

				if (stats.LastId == m_seasonId)
				{
					return -1;
				}

				playerAvatar.SetScore(playerAvatar.GetScore() - m_scoreChange);
				playerAvatar.SetPrestigeScore(playerAvatar.GetPrestigeScore() + m_scoreChange);
			}

			stats.LastId = m_seasonId;
			stats.LastMonth = m_seasonMonth;
			stats.LastYear = m_seasonYear;
			stats.LastRank = m_rank;
			stats.LastScore = m_score;

			bool bestSeason = stats.BestId == 0 || m_rank < stats.BestRank || m_rank == stats.BestRank && m_score > stats.BestScore;

			if (bestSeason)
			{
				stats.BestId = m_seasonId;
				stats.BestMonth = m_seasonMonth;
				stats.BestYear = m_seasonYear;
				stats.BestRank = m_rank;
				stats.BestScore = m_score;
			}

			playerAvatar.GetChangeListener().LegendSeasonScoreChanged(m_seasonId, m_score, m_scoreChange, bestSeason, m_villageType);
			level.GetGameListener().LegendSeasonScoreChanged(m_seasonId, m_score, m_scoreChange, bestSeason, m_villageType);

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.AVATAR_TOURNAMENT_RESULT;
		}
	}
}