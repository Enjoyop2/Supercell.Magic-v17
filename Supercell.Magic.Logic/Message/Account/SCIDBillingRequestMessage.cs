using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;

namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class SCIDBillingRequestMessage : BillingRequestMessage
	{
		public const int MESSAGE_TYPE = 10271;

		private string m_value232 = string.Empty;

		private LogicBillingPackageData m_value248;

		public SCIDBillingRequestMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_value248 = (LogicBillingPackageData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.BILLING_PACKAGE);
			m_value232 = m_stream.ReadStringReference(4096);
		}

		public override void Encode()
		{
			base.Encode();
			ByteStreamHelper.WriteDataReference(m_stream, m_value248);
			m_stream.WriteStringReference(m_value232);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public LogicBillingPackageData GetValue248() => m_value248;
		public void SetValue248(LogicBillingPackageData value) => m_value248 = value;
		public string GetValue232() => m_value232;
		public void SetValue232(string value) => m_value232 = value;
	}
}