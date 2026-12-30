namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class AmazonBillingRequestMessage : BillingRequestMessage
	{
		public const int MESSAGE_TYPE = 10155;

		private string m_value232 = string.Empty;

		public AmazonBillingRequestMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value232 = m_stream.ReadString(900000) ?? string.Empty;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteString(m_value232);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public string GetValue232() => m_value232;
		public void SetValue232(string value) => m_value232 = value;
	}
}