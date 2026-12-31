namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class CapitalRaidMemberEntryListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29021;

        private LogicArrayList<CapitalRaidMemberEntry> m_memberEntryList;

        public CapitalRaidMemberEntryListMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public LogicArrayList<CapitalRaidMemberEntry> GetMemberEntryList() => this.m_memberEntryList;

        public void SetMemberEntryList(LogicArrayList<CapitalRaidMemberEntry> value) => this.m_memberEntryList = value;

        public override void Decode()
        {
            base.Decode();
            this.m_memberEntryList = null;
            if (this.m_stream.ReadBoolean())
            {
                int count = this.m_stream.ReadVInt();
                if (count > 50)
                    Debugger.Error("Too many items in array decode.");
                this.m_memberEntryList = new LogicArrayList<CapitalRaidMemberEntry>();
                for (int i = 0; i < count; i++)
                {
                    CapitalRaidMemberEntry item = null;
                    if (this.m_stream.ReadBoolean())
                    {
                        item = new CapitalRaidMemberEntry();
                        item.Decode(this.m_stream);
                    }
                    this.m_memberEntryList.Add(item);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_memberEntryList != null);
            if (this.m_memberEntryList != null)
            {
                this.m_stream.WriteVInt(this.m_memberEntryList.Size());
                for (int i = 0; i < this.m_memberEntryList.Size(); i++)
                {
                    this.m_stream.WriteBoolean(this.m_memberEntryList[i] != null);
                    this.m_memberEntryList[i]?.Encode(this.m_stream);
                }
            }
        }
    }
}
