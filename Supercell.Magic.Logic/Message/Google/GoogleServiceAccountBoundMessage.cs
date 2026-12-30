using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Google
{
	public class GoogleServiceAccountBoundMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22377;

		private int i_resultCode;

		public GoogleServiceAccountBoundMessage() : this(0)
		{
			// GoogleServiceAccountBoundMessage.
		}

		public GoogleServiceAccountBoundMessage(short messageVersion) : base(messageVersion)
		{
			i_resultCode = -1;
		}

		public override void Decode()
		{
			base.Decode();
			i_resultCode = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(i_resultCode);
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

			i_resultCode = -1;
		}

		public int GetResultCode()
		{
			return i_resultCode;
		}

		public void SetResultCode(int value)
		{
			i_resultCode = value;
		}
	}
}