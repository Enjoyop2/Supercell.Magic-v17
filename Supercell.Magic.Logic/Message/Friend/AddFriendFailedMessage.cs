using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Friend
{
	public sealed class AddFriendFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20302;

		private int m_errorCode;

		public AddFriendFailedMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_errorCode = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_errorCode);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 1;

		public int GetErrorCode() => m_errorCode;
		public void SetErrorCode(int value) => m_errorCode = value;
	}
}