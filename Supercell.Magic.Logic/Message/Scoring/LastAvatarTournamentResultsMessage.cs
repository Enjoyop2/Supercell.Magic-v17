namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class LastAvatarTournamentResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26782;

        private LogicArrayList<AvatarTournamentResultEntry> m_avatarTournamentResults;
        private int m_avatarTournamentMonth;
        private int m_avatarTournamentYear;
        private int m_avatarTournamentDay;

        public LastAvatarTournamentResultsMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            this.m_avatarTournamentResults = count < 0 ? null : new LogicArrayList<AvatarTournamentResultEntry>(count);
            for (int i = 0; i < count; i++)
            {
                AvatarTournamentResultEntry entry = new AvatarTournamentResultEntry();
                entry.Decode(this.m_stream);
                this.m_avatarTournamentResults.Add(entry);
            }

            this.m_avatarTournamentMonth = this.m_stream.ReadInt();
            this.m_avatarTournamentYear = this.m_stream.ReadInt();
            this.m_avatarTournamentDay = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_avatarTournamentResults?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_avatarTournamentResults[i].Encode(this.m_stream);

            this.m_stream.WriteInt(this.m_avatarTournamentMonth);
            this.m_stream.WriteInt(this.m_avatarTournamentYear);
            this.m_stream.WriteInt(this.m_avatarTournamentDay);
        }

        public LogicArrayList<AvatarTournamentResultEntry> RemoveAvatarTournamentResults()
        {
            LogicArrayList<AvatarTournamentResultEntry> results = this.m_avatarTournamentResults;
            this.m_avatarTournamentResults = null;
            return results;
        }

        public int GetAvatarTournamentYear()
        {
            return this.m_avatarTournamentYear;
        }

        public int GetAvatarTournamentMonth()
        {
            return this.m_avatarTournamentMonth;
        }

        public int GetAvatarTournamentDay() => this.m_avatarTournamentDay;

        public void SetAvatarTournamentDay(int value) => this.m_avatarTournamentDay = value;

        public override int GetMessageType()
        {
            return LastAvatarTournamentResultsMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 13;
        }

        public override void Destruct()
        {
            base.Destruct();
            if (this.m_avatarTournamentResults != null)
            {
                for (int i = 0; i < this.m_avatarTournamentResults.Size(); i++)
                    this.m_avatarTournamentResults[i].Destruct();
                this.m_avatarTournamentResults = null;
            }

            this.m_avatarTournamentMonth = 0;
            this.m_avatarTournamentYear = 0;
            this.m_avatarTournamentDay = 0;
        }
    }
}
