namespace Supercell.Magic.Logic.Message.Scoring
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AvatarDuelRankingListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26489;

        private LogicArrayList<AvatarDuelRankingEntry> m_avatarDuelRankingList;
        private LogicArrayList<AvatarDuelTournamentResultEntry> m_previousSeasonTopPlayers;
        private int m_tournamentEndTimeSeconds;
        private int m_seasonYear;
        private int m_seasonMonth;
        private int m_prevSeasonYear;
        private int m_prevSeasonMonth;
        private int m_value180;
        private int m_value184;

        public AvatarDuelRankingListMessage() : this(0)
        {
            // AvatarDuelRankingListMessage.
        }

        public AvatarDuelRankingListMessage(short messageVersion) : base(messageVersion)
        {
            // AvatarDuelRankingListMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();

            this.m_avatarDuelRankingList = null;
            if (count > -1)
            {
                this.m_avatarDuelRankingList = new LogicArrayList<AvatarDuelRankingEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AvatarDuelRankingEntry avatarDuelRankingEntry = new AvatarDuelRankingEntry();
                    avatarDuelRankingEntry.Decode(this.m_stream);
                    this.m_avatarDuelRankingList.Add(avatarDuelRankingEntry);
                }
            }

            int count2 = this.m_stream.ReadInt();

            if (count2 > 4999)
            {
                Debugger.Error("Too many top player entries in rank list");
            }

            this.m_previousSeasonTopPlayers = null;
            if (count2 > -1)
            {
                this.m_previousSeasonTopPlayers = new LogicArrayList<AvatarDuelTournamentResultEntry>(count2);

                for (int i = 0; i < count2; i++)
                {
                    AvatarDuelTournamentResultEntry avatarDuelTournamentResultEntry = new AvatarDuelTournamentResultEntry();
                    avatarDuelTournamentResultEntry.Decode(this.m_stream);
                    this.m_previousSeasonTopPlayers.Add(avatarDuelTournamentResultEntry);
                }
            }

            this.m_tournamentEndTimeSeconds = this.m_stream.ReadInt();
            this.m_seasonYear = this.m_stream.ReadInt();
            this.m_seasonMonth = this.m_stream.ReadInt();
            this.m_prevSeasonYear = this.m_stream.ReadInt();
            this.m_prevSeasonMonth = this.m_stream.ReadInt();
            this.m_value180 = this.m_stream.ReadInt();
            this.m_value184 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            if (this.m_avatarDuelRankingList != null)
            {
                this.m_stream.WriteInt(this.m_avatarDuelRankingList.Size());

                for (int i = 0; i < this.m_avatarDuelRankingList.Size(); i++)
                {
                    this.m_avatarDuelRankingList[i].Encode(this.m_stream);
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
            this.m_stream.WriteInt(this.m_value180);
            this.m_stream.WriteInt(this.m_value184);
        }

        public int GetValue180() => this.m_value180;

        public void SetValue180(int value) => this.m_value180 = value;

        public int GetValue184() => this.m_value184;

        public void SetValue184(int value) => this.m_value184 = value;

        public override int GetMessageType()
        {
            return AvatarDuelRankingListMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 13;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarDuelRankingList = null;
            this.m_previousSeasonTopPlayers = null;
            this.m_tournamentEndTimeSeconds = 0;
            this.m_seasonYear = 0;
            this.m_seasonMonth = 0;
            this.m_prevSeasonYear = 0;
            this.m_prevSeasonMonth = 0;
            this.m_value180 = 0;
            this.m_value184 = 0;
        }

        public LogicArrayList<AvatarDuelRankingEntry> RemoveAvatarDuelRankingList()
        {
            LogicArrayList<AvatarDuelRankingEntry> tmp = this.m_avatarDuelRankingList;
            this.m_avatarDuelRankingList = null;
            return tmp;
        }

        public void SetAvatarDuelRankingList(LogicArrayList<AvatarDuelRankingEntry> value)
        {
            this.m_avatarDuelRankingList = value;
        }

        public LogicArrayList<AvatarDuelTournamentResultEntry> RemovePreviousSeasonTopPlayers()
        {
            LogicArrayList<AvatarDuelTournamentResultEntry> tmp = this.m_previousSeasonTopPlayers;
            this.m_previousSeasonTopPlayers = null;
            return tmp;
        }

        public void SetPreviousSeasonTopPlayers(LogicArrayList<AvatarDuelTournamentResultEntry> value)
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