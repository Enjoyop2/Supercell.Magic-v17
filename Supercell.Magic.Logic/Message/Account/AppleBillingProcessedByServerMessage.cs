using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public class AppleBillingProcessedByServerMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21111;

		private string s_tid;
		private string s_prodId;
		private int i_value176;

		public AppleBillingProcessedByServerMessage() : this(0)
		{
			// AppleBillingProcessedByServerMessage.
		}

		public AppleBillingProcessedByServerMessage(short messageVersion) : base(messageVersion)
		{
			s_tid = string.Empty;
			s_prodId = string.Empty;
			i_value176 = -1;
		}

		public override void Decode()
		{
			base.Decode();

			s_tid = m_stream.ReadString(900000) ?? string.Empty;
			s_prodId = m_stream.ReadString(900000) ?? string.Empty;
			i_value176 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(s_tid);
			m_stream.WriteString(s_prodId);
			m_stream.WriteInt(i_value176);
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

			s_tid = string.Empty;
			s_prodId = string.Empty;
			i_value176 = -1;
		}

		public int GetValue176() => i_value176;
		public void SetValue176(int value) => i_value176 = value;

		public string GetTID()
		{
			return s_tid;
		}

		public void SetTID(string value)
		{
			s_tid = value;
		}

		public string GetProdId()
		{
			return s_prodId;
		}

		public void SetProdId(string value)
		{
			s_prodId = value;
		}
	}
}