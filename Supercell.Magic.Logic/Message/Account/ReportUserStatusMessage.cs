using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class ReportUserStatusMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20911;

		private int i_value144;
		private int i_value148;

		public ReportUserStatusMessage() : this(0)
		{
			// ReportUserStatusMessage.
		}

		public ReportUserStatusMessage(short messageVersion) : base(messageVersion)
		{
			// ReportUserStatusMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_value144 = m_stream.ReadInt();
			i_value148 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_value144);
			m_stream.WriteInt(i_value148);
		}

		public override short GetMessageType()
		{
			return ReportUserStatusMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_value144 = 0;
			i_value148 = 0;
		}
	}
}