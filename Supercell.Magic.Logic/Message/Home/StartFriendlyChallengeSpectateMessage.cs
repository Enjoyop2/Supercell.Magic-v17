using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class StartFriendlyChallengeSpectateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19005;

		private LogicLong m_challengeId;
		private LogicLong m_homeId;

		public StartFriendlyChallengeSpectateMessage() : this(0)
		{
			// StartFriendlyChallengeSpectateMessage.
		}

		public StartFriendlyChallengeSpectateMessage(short messageVersion) : base(messageVersion)
		{
			// StartFriendlyChallengeSpectateMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_challengeId = m_stream.ReadLong();

			if (m_stream.ReadBoolean())
			{
				m_homeId = m_stream.ReadLong();
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_challengeId);

			if (m_homeId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_homeId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return StartFriendlyChallengeSpectateMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 23;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_challengeId = null;
			m_homeId = null;
		}

		public LogicLong GetChallengeId()
		{
			return m_challengeId;
		}

		public void SetChallengeId(LogicLong value)
		{
			m_challengeId = value;
		}

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}
	}
}