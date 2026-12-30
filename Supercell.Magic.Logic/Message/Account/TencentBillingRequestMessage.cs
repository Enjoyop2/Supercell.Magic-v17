namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class TencentBillingRequestMessage : BillingRequestMessage
	{
		public const int MESSAGE_TYPE = 10292;

		private string m_value232 = string.Empty;
		private string m_value248 = string.Empty;

		public TencentBillingRequestMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value232 = m_stream.ReadStringReference(900000);
			m_value248 = m_stream.ReadStringReference(900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteStringReference(m_value232);
			m_stream.WriteStringReference(m_value248);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public string GetValue232() => m_value232;
		public void SetValue232(string value) => m_value232 = value;
		public string GetValue248() => m_value248;
		public void SetValue248(string value) => m_value248 = value;
	}
}