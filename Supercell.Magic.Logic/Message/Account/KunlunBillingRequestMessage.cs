namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class KunlunBillingRequestMessage : BillingRequestMessage
	{
		public const int MESSAGE_TYPE = 15554;

		private string m_value232 = string.Empty;

		public KunlunBillingRequestMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value232 = m_stream.ReadStringReference(900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteStringReference(m_value232);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public string GetValue232() => m_value232;
		public void SetValue232(string value) => m_value232 = value;
	}
}