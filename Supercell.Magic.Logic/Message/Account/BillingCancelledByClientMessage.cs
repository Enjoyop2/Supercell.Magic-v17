namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class BillingCancelledByClientMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10570;

        private LogicArrayList<string> m_productNames;

        public BillingCancelledByClientMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            if (count >= 0 && count <= 100)
            {
                this.m_productNames ??= new LogicArrayList<string>(count);
                for (int i = 0; i < count; i++)
                    this.m_productNames.Add(this.m_stream.ReadString(900000));
            }
            else
            {
                this.m_productNames = null;
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_productNames?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteString(this.m_productNames[i]);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicArrayList<string> GetProductNames() => this.m_productNames;
        public void SetProductNames(LogicArrayList<string> value) => this.m_productNames = value;
    }
}
