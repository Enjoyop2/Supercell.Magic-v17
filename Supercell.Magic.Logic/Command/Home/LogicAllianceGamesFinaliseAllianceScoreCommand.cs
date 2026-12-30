using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicAllianceGamesFinaliseAllianceScoreCommand : LogicCommand
	{
		private int m_gamesId;
		private LogicLong m_allianceId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_gamesId = stream.ReadInt();
			m_allianceId = stream.ReadLong();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_gamesId);
			encoder.WriteLong(m_allianceId);
		}

		public override int Execute(LogicLevel level)
		{
			LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

			if (allianceGamesManager.GetLastParticipatedGamesId() != m_gamesId)
			{
				return -1;
			}

			if (m_allianceId == null || !LogicLong.Equals(m_allianceId, allianceGamesManager.GetJoinedAllianceId()))
			{
				return -2;
			}

			if (!allianceGamesManager.CanFinaliseAllianceScore())
			{
				return -3;
			}

			if (level.GetGameListener() == null)
			{
				return -4;
			}

			level.GetGameListener().FinaliseAllianceGamesScore(m_allianceId, m_gamesId);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_GAMES_FINALISE_ALLIANCE_SCORE;
		}
	}
}