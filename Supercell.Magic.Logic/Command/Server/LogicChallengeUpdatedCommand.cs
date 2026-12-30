using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicChallengeUpdatedCommand : LogicServerCommand
	{
		private LogicLong m_challengeId;
		private LogicLong m_argsId;

		private int i_challengeState;

		public override void Destruct()
		{
			base.Destruct();

			m_challengeId = null;
			m_argsId = null;
		}

		public override void Decode(ByteStream stream)
		{
			m_challengeId = stream.ReadLong();
			i_challengeState = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_argsId = stream.ReadLong();
			}

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_challengeId);
			encoder.WriteInt(i_challengeState);
			encoder.WriteBoolean(m_argsId != null);

			if (m_argsId != null)
			{
				encoder.WriteLong(m_argsId);
			}

			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				playerAvatar.SetChallengeId(m_challengeId);
				playerAvatar.SetChallengeState(i_challengeState);

				level.GetGameListener().ChallengeStateChanged(m_challengeId, m_argsId, i_challengeState);

				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CHALLENGE_UPDATED;
		}
	}
}