namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AvatarRankingListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26679;

        private LogicArrayList<AvatarRankingEntry> m_avatarRankingList;
        private LogicArrayList<AvatarTournamentResultEntry> m_previousSeasonTopPlayers;
        private int m_tournamentEndTimeSeconds;
        private int m_seasonYear;
        private int m_seasonMonth;
        private int m_prevSeasonYear;
        private int m_prevSeasonMonth;

        public AvatarRankingListMessage() : this(0)
        {
            // AvatarRankingListMessage.
        }

        public AvatarRankingListMessage(short messageVersion) : base(messageVersion)
        {
            // AvatarRankingListMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();

            if (count > -1)
            {
                this.m_avatarRankingList = new LogicArrayList<AvatarRankingEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AvatarRankingEntry avatarRankingEntry = new AvatarRankingEntry();
                    avatarRankingEntry.Decode(this.m_stream);
                    this.m_avatarRankingList.Add(avatarRankingEntry);
                }
            }

            int count2 = this.m_stream.ReadInt();

            if (count2 > -1)
            {
                this.m_previousSeasonTopPlayers = new LogicArrayList<AvatarTournamentResultEntry>(count2);

                for (int i = 0; i < count2; i++)
                {
                    AvatarTournamentResultEntry avatarTournamentResultEntry = new AvatarTournamentResultEntry();
                    avatarTournamentResultEntry.Decode(this.m_stream);
                    this.m_previousSeasonTopPlayers.Add(avatarTournamentResultEntry);
                }
            }

            this.m_tournamentEndTimeSeconds = this.m_stream.ReadInt();
            this.m_seasonYear = this.m_stream.ReadInt();
            this.m_seasonMonth = this.m_stream.ReadInt();
            this.m_prevSeasonYear = this.m_stream.ReadInt();
            this.m_prevSeasonMonth = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            if (this.m_avatarRankingList != null)
            {
                this.m_stream.WriteInt(this.m_avatarRankingList.Size());

                for (int i = 0; i < this.m_avatarRankingList.Size(); i++)
                {
                    this.m_avatarRankingList[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }

            if (this.m_previousSeasonTopPlayers != null)
            {
                this.m_stream.WriteInt(this.m_previousSeasonTopPlayers.Size());

                for (int i = 0; i < this.m_previousSeasonTopPlayers.Size(); i++)
                {
                    this.m_previousSeasonTopPlayers[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }

            this.m_stream.WriteInt(this.m_tournamentEndTimeSeconds);
            this.m_stream.WriteInt(this.m_seasonYear);
            this.m_stream.WriteInt(this.m_seasonMonth);
            this.m_stream.WriteInt(this.m_prevSeasonYear);
            this.m_stream.WriteInt(this.m_prevSeasonMonth);
        }

        public override short GetMessageType()
        {
            return AvatarRankingListMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 13;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarRankingList = null;
            this.m_previousSeasonTopPlayers = null;
            this.m_tournamentEndTimeSeconds = 0;
            this.m_seasonYear = 0;
            this.m_seasonMonth = 0;
            this.m_prevSeasonYear = 0;
            this.m_prevSeasonMonth = 0;
        }

        public LogicArrayList<AvatarRankingEntry> RemoveAvatarRankingList()
        {
            LogicArrayList<AvatarRankingEntry> tmp = this.m_avatarRankingList;
            this.m_avatarRankingList = null;
            return tmp;
        }

        public void SetAvatarRankingList(LogicArrayList<AvatarRankingEntry> value)
        {
            this.m_avatarRankingList = value;
        }

        public LogicArrayList<AvatarTournamentResultEntry> RemovePreviousSeasonTopPlayers()
        {
            LogicArrayList<AvatarTournamentResultEntry> tmp = this.m_previousSeasonTopPlayers;
            this.m_previousSeasonTopPlayers = null;
            return tmp;
        }

        public void SetPreviousSeasonTopPlayers(LogicArrayList<AvatarTournamentResultEntry> value)
        {
            this.m_previousSeasonTopPlayers = value;
        }

        public int GetTournamentEndTimeSeconds()
        {
            return this.m_tournamentEndTimeSeconds;
        }

        public void SetTournamentEndTimeSeconds(int value)
        {
            this.m_tournamentEndTimeSeconds = value;
        }

        public int GetSeasonYear()
        {
            return this.m_seasonYear;
        }

        public void SetSeasonYear(int value)
        {
            this.m_seasonYear = value;
        }

        public int GetSeasonMonth()
        {
            return this.m_seasonMonth;
        }

        public void SetSeasonMonth(int value)
        {
            this.m_seasonMonth = value;
        }

        public int GetPrevSeasonYear()
        {
            return this.m_prevSeasonYear;
        }

        public void SetPrevSeasonYear(int value)
        {
            this.m_prevSeasonYear = value;
        }

        public int GetPrevSeasonMonth()
        {
            return this.m_prevSeasonMonth;
        }

        public void SetPrevSeasonMonth(int value)
        {
            this.m_prevSeasonMonth = value;
        }
    }
}