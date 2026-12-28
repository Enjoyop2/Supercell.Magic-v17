namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c429fc / 0x100c42a2c.</summary>
    public sealed class AllianceWarMemberMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22121;

        private AllianceWarMemberEntry m_allianceWarMemberEntry;

        public AllianceWarMemberMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceWarMemberEntry = new AllianceWarMemberEntry();
            this.m_allianceWarMemberEntry.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_allianceWarMemberEntry.Encode(this.m_stream);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarMemberEntry = null;
        }

        public LogicLong GetWarId() => this.m_allianceWarMemberEntry?.GetWarId();

        public AllianceWarMemberEntry RemoveAllianceWarMemberEntry()
        {
            AllianceWarMemberEntry value = this.m_allianceWarMemberEntry;
            this.m_allianceWarMemberEntry = null;
            return value;
        }

        public void SetAllianceWarMemberEntry(AllianceWarMemberEntry value) => this.m_allianceWarMemberEntry = value;
    }
}
