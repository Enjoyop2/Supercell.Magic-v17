using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Account
{
	public abstract class BillingRequestMessage : PiranhaMessage
	{
		private string m_tid;
		private string m_prodId;
		private string m_currencyCode;
		private string m_price;
		private string m_creatorTag;
		private int m_currentVillageType;

		protected BillingRequestMessage() : this(0)
		{
			// BillingRequestMessage.
		}

		protected BillingRequestMessage(short messageVersion) : base(messageVersion)
		{
			m_tid = string.Empty;
			m_prodId = string.Empty;
			m_currencyCode = string.Empty;
			m_price = string.Empty;
			m_creatorTag = string.Empty;
			m_currentVillageType = -1;
		}

		public override void Decode()
		{
			base.Decode();

			m_tid = m_stream.ReadString(900000) ?? string.Empty;
			m_prodId = m_stream.ReadString(900000) ?? string.Empty;
			m_currencyCode = m_stream.ReadString(900000) ?? string.Empty;
			m_price = m_stream.ReadString(900000) ?? string.Empty;
			m_creatorTag = m_stream.ReadString(900000) ?? string.Empty;
			m_currentVillageType = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(m_tid);
			m_stream.WriteString(m_prodId);
			m_stream.WriteString(m_currencyCode);
			m_stream.WriteString(m_price);
			m_stream.WriteString(m_creatorTag);
			m_stream.WriteVInt(m_currentVillageType);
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
			m_currencyCode = string.Empty;
			m_price = string.Empty;
			m_creatorTag = string.Empty;
			m_currentVillageType = -1;
		}

		public string GetTID()
		{
			return m_tid;
		}

		public void SetTID(string value)
		{
			m_tid = value;
		}

		public string GetProdID()
		{
			return m_prodId;
		}

		public void SetProdID(string value)
		{
			m_prodId = value;
		}

		public string GetCurrencyCode()
		{
			return m_currencyCode;
		}

		public void SetCurrencyCode(string value)
		{
			m_currencyCode = value;
		}

		public string GetPrice()
		{
			return m_price;
		}

		public void SetPrice(string value)
		{
			m_price = value;
		}

		public string GetCreatorTag()
		{
			return m_creatorTag;
		}

		public void SetCreatorTag(string value)
		{
			m_creatorTag = value;
		}

		public int GetCurrentVillageType()
		{
			return m_currentVillageType;
		}

		public void SetCurrentVillageType(int value)
		{
			m_currentVillageType = value;
		}
	}
}