namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13, LastAvatarDuelTournamentResultsMessage::encode at 0x100ddec74.</summary>
    public sealed class LastAvatarDuelTournamentResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23274;

        private LogicArrayList<AvatarDuelTournamentResultEntry> m_avatarDuelTournamentResults;
        private int m_avatarDuelTournamentMonth;
        private int m_avatarDuelTournamentYear;

        public LastAvatarDuelTournamentResultsMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            this.m_avatarDuelTournamentResults = count < 0 ? null : new LogicArrayList<AvatarDuelTournamentResultEntry>(count);
            for (int i = 0; i < count; i++)
            {
                AvatarDuelTournamentResultEntry entry = new AvatarDuelTournamentResultEntry();
                entry.Decode(this.m_stream);
                this.m_avatarDuelTournamentResults.Add(entry);
            }

            this.m_avatarDuelTournamentMonth = this.m_stream.ReadInt();
            this.m_avatarDuelTournamentYear = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_avatarDuelTournamentResults?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_avatarDuelTournamentResults[i].Encode(this.m_stream);

            this.m_stream.WriteInt(this.m_avatarDuelTournamentMonth);
            this.m_stream.WriteInt(this.m_avatarDuelTournamentYear);
        }

        public LogicArrayList<AvatarDuelTournamentResultEntry> RemoveAvatarDuelTournamentResults()
        {
            LogicArrayList<AvatarDuelTournamentResultEntry> results = this.m_avatarDuelTournamentResults;
            this.m_avatarDuelTournamentResults = null;
            return results;
        }

        public int GetAvatarDuelTournamentYear()
        {
            return this.m_avatarDuelTournamentYear;
        }

        public int GetAvatarDuelTournamentMonth()
        {
            return this.m_avatarDuelTournamentMonth;
        }

        public override short GetMessageType()
        {
            return LastAvatarDuelTournamentResultsMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 13;
        }

        public override void Destruct()
        {
            base.Destruct();
            if (this.m_avatarDuelTournamentResults != null)
            {
                for (int i = 0; i < this.m_avatarDuelTournamentResults.Size(); i++)
                    this.m_avatarDuelTournamentResults[i].Destruct();
                this.m_avatarDuelTournamentResults = null;
            }

            this.m_avatarDuelTournamentMonth = 0;
            this.m_avatarDuelTournamentYear = 0;
        }
    }
}
