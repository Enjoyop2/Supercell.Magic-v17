using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// v17.360.13 0x100CBE5D0 / 0x100CBE600
	public sealed class UnpublishAllianceNoticeFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29668;

		private int i_errorCode;

		public UnpublishAllianceNoticeFailedMessage() : this(0) { }
		public UnpublishAllianceNoticeFailedMessage(short messageVersion) : base(messageVersion) { }

		public override void Decode()
		{
			base.Decode();
			i_errorCode = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_errorCode);
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;

		public override void Destruct()
		{
			base.Destruct();
			i_errorCode = 0;
		}

		public int GetErrorCode() => i_errorCode;
		public void SetErrorCode(int value) => i_errorCode = value;
	}
}