using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public abstract class BillingRequestMessage : PiranhaMessage
	{
		private string s_tid;
		private string s_prodId;
		private string s_currencyCode;
		private string s_price;
		private string s_creatorTag;
		private int i_currentVillageType;

		protected BillingRequestMessage() : this(0)
		{
			// BillingRequestMessage.
		}

		protected BillingRequestMessage(short messageVersion) : base(messageVersion)
		{
			s_tid = string.Empty;
			s_prodId = string.Empty;
			s_currencyCode = string.Empty;
			s_price = string.Empty;
			s_creatorTag = string.Empty;
			i_currentVillageType = -1;
		}

		public override void Decode()
		{
			base.Decode();

			s_tid = m_stream.ReadString(900000) ?? string.Empty;
			s_prodId = m_stream.ReadString(900000) ?? string.Empty;
			s_currencyCode = m_stream.ReadString(900000) ?? string.Empty;
			s_price = m_stream.ReadString(900000) ?? string.Empty;
			s_creatorTag = m_stream.ReadString(900000) ?? string.Empty;
			i_currentVillageType = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(s_tid);
			m_stream.WriteString(s_prodId);
			m_stream.WriteString(s_currencyCode);
			m_stream.WriteString(s_price);
			m_stream.WriteString(s_creatorTag);
			m_stream.WriteVInt(i_currentVillageType);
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
			s_currencyCode = string.Empty;
			s_price = string.Empty;
			s_creatorTag = string.Empty;
			i_currentVillageType = -1;
		}

		public string GetTID()
		{
			return s_tid;
		}

		public void SetTID(string value)
		{
			s_tid = value;
		}

		public string GetProdID()
		{
			return s_prodId;
		}

		public void SetProdID(string value)
		{
			s_prodId = value;
		}

		public string GetCurrencyCode()
		{
			return s_currencyCode;
		}

		public void SetCurrencyCode(string value)
		{
			s_currencyCode = value;
		}

		public string GetPrice()
		{
			return s_price;
		}

		public void SetPrice(string value)
		{
			s_price = value;
		}

		public string GetCreatorTag()
		{
			return s_creatorTag;
		}

		public void SetCreatorTag(string value)
		{
			s_creatorTag = value;
		}

		public int GetCurrentVillageType()
		{
			return i_currentVillageType;
		}

		public void SetCurrentVillageType(int value)
		{
			i_currentVillageType = value;
		}
	}
}