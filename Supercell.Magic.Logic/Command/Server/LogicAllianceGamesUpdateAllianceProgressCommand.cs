using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceGamesUpdateAllianceProgressCommand : LogicServerCommand
	{
		private int i_value24;
		private LogicLong m_allianceId;
		private int i_allianceScore;
		private int i_personalScore;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_value24 = stream.ReadInt();
			m_allianceId = stream.ReadLong();
			i_allianceScore = stream.ReadInt();
			i_personalScore = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_value24);
			encoder.WriteLong(m_allianceId);
			encoder.WriteInt(i_allianceScore);
			encoder.WriteInt(i_personalScore);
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
				i_allianceScore >= 0 && i_allianceScore >= i_personalScore)
			{
				allianceGamesManager.SetAllianceScore(i_allianceScore);
				allianceGamesManager.SetPersonalScore(i_personalScore);
			}

			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_GAMES_UPDATE_ALLIANCE_PROGRESS;
		}

		public int GetValue24() => i_value24;

		public void SetValue24(int value) => i_value24 = value;

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public int GetAllianceScore() => i_allianceScore;

		public void SetAllianceScore(int value) => i_allianceScore = value;

		public int GetPersonalScore() => i_personalScore;

		public void SetPersonalScore(int value) => i_personalScore = value;
	}
}