using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class ResetAccountMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17701;

		private int i_accountPreset;

		public ResetAccountMessage() : this(0)
		{
			// ResetAccountMessage.
		}

		public ResetAccountMessage(short messageVersion) : base(messageVersion)
		{
			// ResetAccountMessage.
		}

		public override void Decode()
		{
			base.Decode();
			i_accountPreset = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(i_accountPreset);
		}

		public override short GetMessageType()
		{
			return ResetAccountMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public int GetAccountPreset()
		{
			return i_accountPreset;
		}

		public void SetAccountPreset(int value)
		{
			i_accountPreset = value;
		}
	}
}