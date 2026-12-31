namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class SaveCapitalArmyOkMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29498;

        private LogicArrayList<LogicDataSlot> m_army;

        public SaveCapitalArmyOkMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicArrayList<LogicDataSlot> GetArmy() => this.m_army;

        public void SetArmy(LogicArrayList<LogicDataSlot> value) => this.m_army = value;

        public override void Decode()
        {
            base.Decode();
            this.m_army = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_army = new LogicArrayList<LogicDataSlot>();
                for (int i = 0; i < count; i++)
                {
                    LogicDataSlot item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new LogicDataSlot(null, 0);
                        item.Decode(this.m_stream);
                    }
                    this.m_army.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_army != null);
            if (this.m_army != null)
            {
                this.m_stream.WriteVInt(this.m_army.Size());
                for (int i = 0; i < this.m_army.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_army[i] != null);
                    this.m_army[i]?.Encode(this.m_stream);
                }
            }
        }
    }
}
