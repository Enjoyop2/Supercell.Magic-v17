namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class LeagueMemberListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23805;

        private int m_nextEndTimeSeconds;
        private LogicArrayList<LeagueMemberEntry> m_leagueMemberList;

        public LeagueMemberListMessage() : this(0)
        {
            // LeagueMemberListMessage.
        }

        public LeagueMemberListMessage(short messageVersion) : base(messageVersion)
        {
            // LeagueMemberListMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_nextEndTimeSeconds = this.m_stream.ReadInt();

            int count = this.m_stream.ReadInt();

            if (count > -1)
            {
                this.m_leagueMemberList = new LogicArrayList<LeagueMemberEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    LeagueMemberEntry leagueMemberEntry = new LeagueMemberEntry();
                    leagueMemberEntry.Decode(this.m_stream);
                    this.m_leagueMemberList.Add(leagueMemberEntry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_nextEndTimeSeconds);

            if (this.m_leagueMemberList != null)
            {
                this.m_stream.WriteInt(this.m_leagueMemberList.Size());

                for (int i = 0; i < this.m_leagueMemberList.Size(); i++)
                {
                    this.m_leagueMemberList[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }
        }

        public override short GetMessageType()
        {
            return LeagueMemberListMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 13;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_nextEndTimeSeconds = 0;
            this.m_leagueMemberList = null;
        }

        public int GetNextEndTimeSeconds()
        {
            return this.m_nextEndTimeSeconds;
        }

        public void SetNextEndTimeSeconds(int value)
        {
            this.m_nextEndTimeSeconds = value;
        }

        public LogicArrayList<LeagueMemberEntry> RemoveLeagueMemberList()
        {
            LogicArrayList<LeagueMemberEntry> tmp = this.m_leagueMemberList;
            this.m_leagueMemberList = null;
            return tmp;
        }

        public void SetLeagueMemberList(LogicArrayList<LeagueMemberEntry> value)
        {
            this.m_leagueMemberList = value;
        }
    }
}