namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c1c690 / 0x100c1c6b8.</summary>
    public sealed class AllianceDataForFriendlyWarMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24084;

        private AllianceWarEntry m_allianceWarEntry;

        public AllianceDataForFriendlyWarMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceWarEntry = new AllianceWarEntry();
            this.m_allianceWarEntry.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_allianceWarEntry.Encode(this.m_stream);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarEntry = null;
        }

        public AllianceWarEntry RemoveAllianceWarEntry()
        {
            AllianceWarEntry value = this.m_allianceWarEntry;
            this.m_allianceWarEntry = null;
            return value;
        }

        public void SetAllianceWarEntry(AllianceWarEntry value) => this.m_allianceWarEntry = value;
    }
}
