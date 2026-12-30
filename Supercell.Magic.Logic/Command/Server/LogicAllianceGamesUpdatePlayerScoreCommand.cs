using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceGamesUpdatePlayerScoreCommand : LogicServerCommand
	{
		private int m_gamesId;
		private int m_score;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_gamesId = stream.ReadInt();
			m_score = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_gamesId);
			encoder.WriteInt(m_score);
		}

		public override int Execute(LogicLevel level)
		{
			LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

			if (level.GetState() != 1)
			{
				return -1;
			}

			if (level.GetHomeOwnerAvatar() == null)
			{
				return -2;
			}

			if (allianceGamesManager.GetLastParticipatedGamesId() != m_gamesId)
			{
				return -3;
			}

			int points = m_score - allianceGamesManager.GetPersonalScore();

			allianceGamesManager.SetPersonalScore(m_score);

			if (points >= 1)
			{
				level.GetActionsTracker().EarnedAllianceGamesPoints(points, points);
			}

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_GAMES_UPDATE_PLAYER_SCORE;
		}

		public int GetGamesId() => m_gamesId;

		public void SetGamesId(int value) => m_gamesId = value;

		public int GetScore() => m_score;

		public void SetScore(int value) => m_score = value;
	}
}