using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// v17.360.13 0x100CBA728 / 0x100CBA758
	public sealed class RequestAllianceNoticesFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21679;

		private int i_errorCode;

		public RequestAllianceNoticesFailedMessage() : this(0) { }
		public RequestAllianceNoticesFailedMessage(short messageVersion) : base(messageVersion) { }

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