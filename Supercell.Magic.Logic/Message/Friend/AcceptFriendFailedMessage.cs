namespace Supercell.Magic.Logic.Message.Friend
{
	public sealed class AcceptFriendFailedMessage : FriendAvatarBaseMessage
	{
		public const int MESSAGE_TYPE = 22425;

		private int m_errorCode;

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

		public int GetErrorCode() => m_errorCode;
		public void SetErrorCode(int value) => m_errorCode = value;
	}
}