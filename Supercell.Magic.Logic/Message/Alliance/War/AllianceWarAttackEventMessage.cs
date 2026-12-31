namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AllianceWarAttackEventMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25364;

        private AllianceWarMemberEntry m_allianceWarMemberEntry;
        private int m_value152;

        public AllianceWarAttackEventMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceWarMemberEntry = new AllianceWarMemberEntry();
            this.m_allianceWarMemberEntry.Decode(this.m_stream);
            this.m_value152 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_allianceWarMemberEntry.Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_value152);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarMemberEntry = null;
            this.m_value152 = 0;
        }

        public LogicLong GetWarId() => this.m_allianceWarMemberEntry?.GetWarId();

        public AllianceWarMemberEntry RemoveAllianceWarMemberEntry()
        {
            AllianceWarMemberEntry value = this.m_allianceWarMemberEntry;
            this.m_allianceWarMemberEntry = null;
            return value;
        }

        public void SetAllianceWarMemberEntry(AllianceWarMemberEntry value) => this.m_allianceWarMemberEntry = value;

        public int GetValue152() => this.m_value152;

        public void SetValue152(int value) => this.m_value152 = value;
    }
}
