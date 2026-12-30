namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class CafeBazaarBillingRequestMessage : BillingRequestMessage
	{
		public const int MESSAGE_TYPE = 14595;

		private string m_value232 = string.Empty;
		private string m_value248 = string.Empty;

		public CafeBazaarBillingRequestMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value232 = m_stream.ReadString(900000) ?? string.Empty;
			m_value248 = m_stream.ReadString(900000) ?? string.Empty;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteString(m_value232);
			m_stream.WriteString(m_value248);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public string GetValue232() => m_value232;
		public void SetValue232(string value) => m_value232 = value;
		public string GetValue248() => m_value248;
		public void SetValue248(string value) => m_value248 = value;
	}
}