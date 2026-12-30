using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class BillingRequestFailedMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24550;

		private int m_value144;
		private string m_value152 = string.Empty;
		private int m_value148;

		public BillingRequestFailedMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value144 = m_stream.ReadInt();
			m_value152 = m_stream.ReadString(900000) ?? string.Empty;
			m_value148 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(m_value144);
			m_stream.WriteString(m_value152);
			m_stream.WriteInt(m_value148);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 1;

		public int GetValue144() => m_value144;
		public void SetValue144(int value) => m_value144 = value;
		public string GetValue152() => m_value152;
		public void SetValue152(string value) => m_value152 = value;
		public int GetValue148() => m_value148;
		public void SetValue148(int value) => m_value148 = value;
	}
}