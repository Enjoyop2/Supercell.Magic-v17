using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class AppleBillingProcessedByServerMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21111;

		private string m_tid;
		private string m_prodId;
		private int m_value176;

		public AppleBillingProcessedByServerMessage() : this(0)
		{
			// AppleBillingProcessedByServerMessage.
		}

		public AppleBillingProcessedByServerMessage(short messageVersion) : base(messageVersion)
		{
			m_tid = string.Empty;
			m_prodId = string.Empty;
			m_value176 = -1;
		}

		public override void Decode()
		{
			base.Decode();

			m_tid = m_stream.ReadString(900000) ?? string.Empty;
			m_prodId = m_stream.ReadString(900000) ?? string.Empty;
			m_value176 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(m_tid);
			m_stream.WriteString(m_prodId);
			m_stream.WriteInt(m_value176);
		}

		public override short GetMessageType()
		{
			return AppleBillingProcessedByServerMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 1;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_tid = string.Empty;
			m_prodId = string.Empty;
			m_value176 = -1;
		}

		public int GetValue176() => m_value176;
		public void SetValue176(int value) => m_value176 = value;

		public string GetTID()
		{
			return m_tid;
		}

		public void SetTID(string value)
		{
			m_tid = value;
		}

		public string GetProdId()
		{
			return m_prodId;
		}

		public void SetProdId(string value)
		{
			m_prodId = value;
		}
	}
}