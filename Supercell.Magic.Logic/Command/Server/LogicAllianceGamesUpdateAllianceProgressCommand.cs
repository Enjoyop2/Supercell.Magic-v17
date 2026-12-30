using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceGamesUpdateAllianceProgressCommand : LogicServerCommand
	{
		private int m_value24;
		private LogicLong m_allianceId;
		private int m_allianceScore;
		private int m_personalScore;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_value24 = stream.ReadInt();
			m_allianceId = stream.ReadLong();
			m_allianceScore = stream.ReadInt();
			m_personalScore = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_value24);
			encoder.WriteLong(m_allianceId);
			encoder.WriteInt(m_allianceScore);
			encoder.WriteInt(m_personalScore);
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

			if (!LogicLong.Equals(m_allianceId, allianceGamesManager.GetJoinedAllianceId()))
			{
				return -3;
			}

			if (level.GetGameMode().GetCurrentTime() < allianceGamesManager.GetLastParticipatedGamesEndTime() ||
				m_allianceScore >= 0 && m_allianceScore >= m_personalScore)
			{
				allianceGamesManager.SetAllianceScore(m_allianceScore);
				allianceGamesManager.SetPersonalScore(m_personalScore);
			}

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_GAMES_UPDATE_ALLIANCE_PROGRESS;
		}

		public int GetValue24() => m_value24;

		public void SetValue24(int value) => m_value24 = value;

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public int GetAllianceScore() => m_allianceScore;

		public void SetAllianceScore(int value) => m_allianceScore = value;

		public int GetPersonalScore() => m_personalScore;

		public void SetPersonalScore(int value) => m_personalScore = value;
	}
}