namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode at 0x100c2b6f0.</summary>
    public sealed class AllianceGamesTaskUpdatedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27915;

        private AllianceGamesTaskEntry m_taskEntry;
        private AllianceMemberEntry m_memberEntry;

        public AllianceGamesTaskUpdatedMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_taskEntry = new AllianceGamesTaskEntry();
            this.m_taskEntry.Decode(this.m_stream);
            if (this.m_stream.ReadBoolean())
            {
                this.m_memberEntry = new AllianceMemberEntry();
                this.m_memberEntry.Decode(this.m_stream);
            }
            else
            {
                this.m_memberEntry = null;
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_taskEntry.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_memberEntry != null);
            if (this.m_memberEntry != null)
            {
                this.m_memberEntry.Encode(this.m_stream);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
            this.m_taskEntry = null;
            this.m_memberEntry = null;
        }

        public AllianceGamesTaskEntry GetTaskEntry() => this.m_taskEntry;

        public void SetTaskEntry(AllianceGamesTaskEntry value) => this.m_taskEntry = value;

        public AllianceGamesTaskEntry RemoveTaskEntry()
        {
            AllianceGamesTaskEntry value = this.m_taskEntry;
            this.m_taskEntry = null;
            return value;
        }

        public AllianceMemberEntry GetMemberEntry() => this.m_memberEntry;

        public void SetMemberEntry(AllianceMemberEntry value) => this.m_memberEntry = value;

        public AllianceMemberEntry RemoveMemberEntry()
        {
            AllianceMemberEntry value = this.m_memberEntry;
            this.m_memberEntry = null;
            return value;
        }
    }
}
