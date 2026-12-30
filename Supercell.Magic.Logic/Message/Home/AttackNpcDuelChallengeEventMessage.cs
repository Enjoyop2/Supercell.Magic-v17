using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	// MapScreen::attackNpcChallenge (0x10033F6BC) stores the event id at +144.
	public sealed class AttackNpcDuelChallengeEventMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15717;

		private int i_value144;

		public AttackNpcDuelChallengeEventMessage() : this(0)
		{
		}

		public AttackNpcDuelChallengeEventMessage(short messageVersion) : base(messageVersion)
		{
		}

		public override void Decode()
		{
			base.Decode();
			i_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value144);
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 10;

		public int GetValue144() => i_value144;
		public void SetValue144(int value) => i_value144 = value;
	}
}