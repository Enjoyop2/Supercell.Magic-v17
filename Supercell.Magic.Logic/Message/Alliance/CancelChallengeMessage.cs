using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class CancelChallengeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13243;

		private LogicLong m_challengeId;

		public CancelChallengeMessage() : this(0)
		{
			// CancelChallengeMessage.
		}

		public CancelChallengeMessage(short messageVersion) : base(messageVersion)
		{
			// CancelChallengeMessage.
		}

		public override void Decode()
		{
			base.Decode();

			if (m_stream.ReadBoolean())
			{
				m_challengeId = m_stream.ReadLong();
			}
		}

		public override void Encode()
		{
			base.Encode();

			if (m_challengeId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_challengeId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return CancelChallengeMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_challengeId = null;
		}

		public LogicLong GetChallengeId()
		{
			return m_challengeId;
		}

		public void SetChallengeId(LogicLong value)
		{
			m_challengeId = value;
		}
	}
}