namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 CapitalRaidMemberEntry (0x100d30898 / 0x100d30a24).</summary>
    public sealed class CapitalRaidMemberEntry
    {
        private int m_value44;
        private string m_value16 = string.Empty;
        private LogicLong m_value0;
        private LogicArrayList<CapitalRaidAttackReplayEntry> m_value48;
        private int m_value32;
        private int m_value36;
        private int m_value40;
        private LogicLong m_value8;

        public int GetValue44() => this.m_value44;

        public void SetValue44(int value) => this.m_value44 = value;

        public string GetValue16() => this.m_value16;

        public void SetValue16(string value) => this.m_value16 = value;

        public LogicLong GetValue0() => this.m_value0;

        public void SetValue0(LogicLong value) => this.m_value0 = value;

        public LogicArrayList<CapitalRaidAttackReplayEntry> GetValue48() => this.m_value48;

        public void SetValue48(LogicArrayList<CapitalRaidAttackReplayEntry> value) => this.m_value48 = value;

        public int GetValue32() => this.m_value32;

        public void SetValue32(int value) => this.m_value32 = value;

        public int GetValue36() => this.m_value36;

        public void SetValue36(int value) => this.m_value36 = value;

        public int GetValue40() => this.m_value40;

        public void SetValue40(int value) => this.m_value40 = value;

        public LogicLong GetValue8() => this.m_value8;

        public void SetValue8(LogicLong value) => this.m_value8 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value44 = stream.ReadVInt();
            this.m_value16 = stream.ReadStringReference(900000);
            this.m_value0 = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_value48 = null;
            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();
                if (count > 20)
                    Debugger.Error("Too many items in array decode.");
                this.m_value48 = new LogicArrayList<CapitalRaidAttackReplayEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidAttackReplayEntry item = null;
                    if (stream.ReadBoolean())
                    {
                        item = new CapitalRaidAttackReplayEntry();
                        item.Decode(stream);
                    }
                    this.m_value48.Add(item);
                }
            }
            this.m_value32 = stream.ReadVInt();
            this.m_value36 = stream.ReadVInt();
            this.m_value40 = stream.ReadVInt();
            this.m_value8 = stream.ReadBoolean() ? stream.ReadLong() : null;
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value44);
            encoder.WriteStringReference(this.m_value16);
            encoder.WriteBoolean(this.m_value0 != null);
            if (this.m_value0 != null)
                encoder.WriteLong(this.m_value0);
            encoder.WriteBoolean(this.m_value48 != null);
            if (this.m_value48 != null)
            {
                encoder.WriteVInt(this.m_value48.Size());
                for (int i = 0; i < this.m_value48.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_value48[i] != null);
                    this.m_value48[i]?.Encode(encoder);
                }
            }
            encoder.WriteVInt(this.m_value32);
            encoder.WriteVInt(this.m_value36);
            encoder.WriteVInt(this.m_value40);
            encoder.WriteBoolean(this.m_value8 != null);
            if (this.m_value8 != null)
                encoder.WriteLong(this.m_value8);
        }
    }
}
