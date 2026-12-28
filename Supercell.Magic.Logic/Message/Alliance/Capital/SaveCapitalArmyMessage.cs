namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 SaveCapitalArmyMessage (0x100cfa154 / 0x100cfa218).</summary>
    public sealed class SaveCapitalArmyMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12387;

        private LogicArrayList<LogicDataSlot> m_preset;

        public SaveCapitalArmyMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicArrayList<LogicDataSlot> GetPreset() => this.m_preset;

        public void SetPreset(LogicArrayList<LogicDataSlot> value) => this.m_preset = value;

        public override void Decode()
        {
            base.Decode();
            this.m_preset = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 200)
                    Debugger.Error("Too many items in array decode.");
                this.m_preset = new LogicArrayList<LogicDataSlot>();
                for (int i = 0; i < count; i++)
                {
                    LogicDataSlot item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new LogicDataSlot(null, 0);
                        item.Decode(this.m_stream);
                    }
                    this.m_preset.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_preset != null);
            if (this.m_preset != null)
            {
                this.m_stream.WriteVInt(this.m_preset.Size());
                for (int i = 0; i < this.m_preset.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_preset[i] != null);
                    this.m_preset[i]?.Encode(this.m_stream);
                }
            }
        }
    }
}
