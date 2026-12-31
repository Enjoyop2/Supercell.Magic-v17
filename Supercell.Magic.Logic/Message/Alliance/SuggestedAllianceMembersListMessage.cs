namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Message;

    public sealed class SuggestedAllianceMembersListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21155;
        private LogicArrayList<SuggestedAllianceMemberEntry> m_members;

        public SuggestedAllianceMembersListMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 29;

        public override void Decode()
        {
            base.Decode();
            this.m_members = new LogicArrayList<SuggestedAllianceMemberEntry>();
            for (int count = this.m_stream.ReadInt(); count > 0; count--)
            {
                var entry = new SuggestedAllianceMemberEntry();
                entry.Decode(this.m_stream);
                this.m_members.Add(entry);
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_members?.Size() ?? 0;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_members[i].Encode(this.m_stream);
        }

        public LogicArrayList<SuggestedAllianceMemberEntry> GetMembers() => this.m_members;
        public void SetMembers(LogicArrayList<SuggestedAllianceMemberEntry> value) => this.m_members = value;
    }
}
