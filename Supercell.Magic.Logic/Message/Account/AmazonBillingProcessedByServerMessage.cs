using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public sealed class AmazonBillingProcessedByServerMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20879;

		private string m_tid = string.Empty;
		private string m_prodId = string.Empty;
		private int m_value176 = -1;

		public AmazonBillingProcessedByServerMessage() : base(0) { }

		public override void Decode()
		{
			base.Decode();
			m_tid = m_stream.ReadStringReference(900000);
			m_prodId = m_stream.ReadStringReference(900000);
			m_value176 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteStringReference(m_tid);
			m_stream.WriteStringReference(m_prodId);
			m_stream.WriteInt(m_value176);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 1;

		public string GetTID() => m_tid;
		public void SetTID(string value) => m_tid = value;
		public string GetProdId() => m_prodId;
		public void SetProdId(string value) => m_prodId = value;
		public int GetValue176() => m_value176;
		public void SetValue176(int value) => m_value176 = value;
	}
}