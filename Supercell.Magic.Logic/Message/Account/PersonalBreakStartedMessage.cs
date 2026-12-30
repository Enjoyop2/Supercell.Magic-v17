using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class PersonalBreakStartedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22060;

		private int i_secondsUntilBreak;

		public PersonalBreakStartedMessage() : this(0)
		{
			// PersonalBreakStartedMessage.
		}

		public PersonalBreakStartedMessage(short messageVersion) : base(messageVersion)
		{
			// PersonalBreakStartedMessage.
		}

		public override void Decode()
		{
			base.Decode();
			i_secondsUntilBreak = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(i_secondsUntilBreak);
		}

		public override short GetMessageType()
		{
			return PersonalBreakStartedMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public int GetSecondsUntilBreak()
		{
			return i_secondsUntilBreak;
		}

		public void SetSecondsUntilBreak(int value)
		{
			i_secondsUntilBreak = value;
		}
	}
}