namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode at 0x100ce0968.</summary>
    public sealed class WarLeagueWarEntryUpdatedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29025;

        private WarLeagueWarEntry m_warLeagueWarEntry;

        public WarLeagueWarEntryUpdatedMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_warLeagueWarEntry = new WarLeagueWarEntry();
            this.m_warLeagueWarEntry.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_warLeagueWarEntry.Encode(this.m_stream);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 45;

        public override void Destruct()
        {
            base.Destruct();
            this.m_warLeagueWarEntry = null;
        }

        public WarLeagueWarEntry GetWarLeagueWarEntry() => this.m_warLeagueWarEntry;

        public void SetWarLeagueWarEntry(WarLeagueWarEntry value) => this.m_warLeagueWarEntry = value;

        public WarLeagueWarEntry RemoveWarLeagueWarEntry()
        {
            WarLeagueWarEntry value = this.m_warLeagueWarEntry;
            this.m_warLeagueWarEntry = null;
            return value;
        }
    }
}
