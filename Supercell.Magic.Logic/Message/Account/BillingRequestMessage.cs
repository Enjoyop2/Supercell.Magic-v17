namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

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
            this.m_tid = string.Empty;
            this.m_prodId = string.Empty;
            this.m_currencyCode = string.Empty;
            this.m_price = string.Empty;
            this.m_creatorTag = string.Empty;
            this.m_currentVillageType = -1;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_tid = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_prodId = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_currencyCode = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_price = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_creatorTag = this.m_stream.ReadString(900000) ?? string.Empty;
            this.m_currentVillageType = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteString(this.m_tid);
            this.m_stream.WriteString(this.m_prodId);
            this.m_stream.WriteString(this.m_currencyCode);
            this.m_stream.WriteString(this.m_price);
            this.m_stream.WriteString(this.m_creatorTag);
            this.m_stream.WriteVInt(this.m_currentVillageType);
        }

        public override int GetServiceNodeType()
        {
            return 1;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_tid = string.Empty;
            this.m_prodId = string.Empty;
            this.m_currencyCode = string.Empty;
            this.m_price = string.Empty;
            this.m_creatorTag = string.Empty;
            this.m_currentVillageType = -1;
        }

        public string GetTID()
        {
            return this.m_tid;
        }

        public void SetTID(string value)
        {
            this.m_tid = value;
        }

        public string GetProdID()
        {
            return this.m_prodId;
        }

        public void SetProdID(string value)
        {
            this.m_prodId = value;
        }

        public string GetCurrencyCode()
        {
            return this.m_currencyCode;
        }

        public void SetCurrencyCode(string value)
        {
            this.m_currencyCode = value;
        }

        public string GetPrice()
        {
            return this.m_price;
        }

        public void SetPrice(string value)
        {
            this.m_price = value;
        }

        public string GetCreatorTag()
        {
            return this.m_creatorTag;
        }

        public void SetCreatorTag(string value)
        {
            this.m_creatorTag = value;
        }

        public int GetCurrentVillageType()
        {
            return this.m_currentVillageType;
        }

        public void SetCurrentVillageType(int value)
        {
            this.m_currentVillageType = value;
        }
    }
}
