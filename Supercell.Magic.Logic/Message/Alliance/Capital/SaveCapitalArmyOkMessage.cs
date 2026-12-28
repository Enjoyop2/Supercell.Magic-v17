namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 SaveCapitalArmyOkMessage (0x100cfb568 / 0x100cfb62c).</summary>
    public sealed class SaveCapitalArmyOkMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24471;

        private LogicArrayList<LogicDataSlot> m_value144;

        public SaveCapitalArmyOkMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicArrayList<LogicDataSlot> GetValue144() => this.m_value144;

        public void SetValue144(LogicArrayList<LogicDataSlot> value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_value144 = new LogicArrayList<LogicDataSlot>();
                for (int i = 0; i < count; i++)
                {
                    LogicDataSlot item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new LogicDataSlot(null, 0);
                        item.Decode(this.m_stream);
                    }
                    this.m_value144.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144 != null);
            if (this.m_value144 != null)
            {
                this.m_stream.WriteVInt(this.m_value144.Size());
                for (int i = 0; i < this.m_value144.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_value144[i] != null);
                    this.m_value144[i]?.Encode(this.m_stream);
                }
            }
        }
    }
}
