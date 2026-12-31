namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Message;

    public sealed class MidasPendingOrdersMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29931;
        private LogicArrayList<string> m_value152;
        private LogicArrayList<string> m_value144;

        public MidasPendingOrdersMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_value152 = new LogicArrayList<string>();
                for (int count = this.m_stream.ReadVInt(); count > 0; count--)
                    this.m_value152.Add(this.m_stream.ReadString(256));
            }
            this.m_value144 = null;
            if (this.m_stream.ReadBoolean())
            {
                this.m_value144 = new LogicArrayList<string>();
                for (int count = this.m_stream.ReadVInt(); count > 0; count--)
                    this.m_value144.Add(this.m_stream.ReadString(2048));
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value152 != null);
            if (this.m_value152 != null)
            {
                this.m_stream.WriteVInt(this.m_value152.Size());
                for (int i = 0; i < this.m_value152.Size(); i++)
                    this.m_stream.WriteString(this.m_value152[i]);
            }
            this.m_stream.WriteBoolean(this.m_value144 != null);
            if (this.m_value144 != null)
            {
                this.m_stream.WriteVInt(this.m_value144.Size());
                for (int i = 0; i < this.m_value144.Size(); i++)
                    this.m_stream.WriteString(this.m_value144[i]);
            }
        }

        public LogicArrayList<string> GetValue152() => this.m_value152;
        public void SetValue152(LogicArrayList<string> value) => this.m_value152 = value;
        public LogicArrayList<string> GetValue144() => this.m_value144;
        public void SetValue144(LogicArrayList<string> value) => this.m_value144 = value;
    }
}
