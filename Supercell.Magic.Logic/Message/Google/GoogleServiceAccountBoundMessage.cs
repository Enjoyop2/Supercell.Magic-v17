using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Google
{
	public class GoogleServiceAccountBoundMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22377;

		private int m_resultCode;

		public GoogleServiceAccountBoundMessage() : this(0)
		{
			// GoogleServiceAccountBoundMessage.
		}

		public GoogleServiceAccountBoundMessage(short messageVersion) : base(messageVersion)
		{
			m_resultCode = -1;
		}

		public override void Decode()
		{
			base.Decode();
			m_resultCode = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_resultCode);
		}

		public override short GetMessageType()
		{
			return GoogleServiceAccountBoundMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_resultCode = -1;
		}

		public int GetResultCode()
		{
			return m_resultCode;
		}

		public void SetResultCode(int value)
		{
			m_resultCode = value;
		}
	}
}