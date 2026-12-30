namespace Supercell.Magic.Logic.Message.Friend
{
	public sealed class AcceptFriendFailedMessage : FriendAvatarBaseMessage
	{
		public const int MESSAGE_TYPE = 22425;

		private int i_errorCode;

		public override void Decode()
		{
			base.Decode();
			i_errorCode = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(i_errorCode);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public int GetErrorCode() => i_errorCode;
		public void SetErrorCode(int value) => i_errorCode = value;
	}
}