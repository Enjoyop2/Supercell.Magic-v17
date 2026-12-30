using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	// MapScreen::attackNpcChallenge (0x10033F6BC) stores the event id at +144.
	public sealed class AttackNpcChallengeEventMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 10400;

		private int m_value144;
		private int m_value148;
		private bool m_value152;

		public AttackNpcChallengeEventMessage() : this(0)
		{
		}

		public AttackNpcChallengeEventMessage(short messageVersion) : base(messageVersion)
		{
		}

		public override void Decode()
		{
			base.Decode();
			m_value148 = m_stream.ReadVInt();
			m_value152 = m_stream.ReadBoolean();
			m_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(m_value148);
			m_stream.WriteBoolean(m_value152);
			m_stream.WriteVInt(m_value144);
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 10;

		public int GetValue144() => m_value144;
		public void SetValue144(int value) => m_value144 = value;
		public int GetValue148() => m_value148;
		public void SetValue148(int value) => m_value148 = value;
		public bool GetValue152() => m_value152;
		public void SetValue152(bool value) => m_value152 = value;
	}
}