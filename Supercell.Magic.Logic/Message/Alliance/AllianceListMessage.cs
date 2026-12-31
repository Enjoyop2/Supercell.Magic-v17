namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AllianceListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29511;

        private string m_searchString;
        private LogicArrayList<AllianceHeaderEntry> m_alliances;
        private LogicArrayList<LogicLong> m_friendsAllianceIds;

        public AllianceListMessage() : this(0)
        {
            // AllianceListMessage.
        }

        public AllianceListMessage(short messageVersion) : base(messageVersion)
        {
            // AllianceListMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_searchString = this.m_stream.ReadString(900000);

            int count = this.m_stream.ReadInt();
            this.m_alliances = null;

            if (count > -1 && count <= 10000)
            {
                this.m_alliances = new LogicArrayList<AllianceHeaderEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AllianceHeaderEntry allianceHeaderEntry = new AllianceHeaderEntry();
                    allianceHeaderEntry.Decode(this.m_stream);
                    this.m_alliances.Add(allianceHeaderEntry);
                }
            }

            int count2 = this.m_stream.ReadInt();
            this.m_friendsAllianceIds = null;

            if (count2 > -1)
            {
                this.m_friendsAllianceIds = new LogicArrayList<LogicLong>(count2);

                for (int i = 0; i < count2; i++)
                {
                    this.m_friendsAllianceIds.Add(this.m_stream.ReadLong());
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteString(this.m_searchString);

            if (this.m_alliances != null)
            {
                this.m_stream.WriteInt(this.m_alliances.Size());

                for (int i = 0; i < this.m_alliances.Size(); i++)
                {
                    this.m_alliances[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }

            if (this.m_friendsAllianceIds != null)
            {
                this.m_stream.WriteInt(this.m_friendsAllianceIds.Size());

                for (int i = 0; i < this.m_friendsAllianceIds.Size(); i++)
                {
                    this.m_stream.WriteLong(this.m_friendsAllianceIds[i]);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }
        }

        public override int GetMessageType()
        {
            return AllianceListMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_searchString = null;
            this.m_alliances = null;
            this.m_friendsAllianceIds = null;
        }

        public string RemoveSearchString()
        {
            string tmp = this.m_searchString;
            this.m_searchString = null;
            return tmp;
        }

        public void SetSearchString(string value)
        {
            this.m_searchString = value;
        }

        public LogicArrayList<AllianceHeaderEntry> RemoveAlliances()
        {
            LogicArrayList<AllianceHeaderEntry> tmp = this.m_alliances;
            this.m_alliances = null;
            return tmp;
        }

        public void SetAlliances(LogicArrayList<AllianceHeaderEntry> value)
        {
            this.m_alliances = value;
        }

        public LogicArrayList<LogicLong> GetFriendsAllianceIds()
        {
            return this.m_friendsAllianceIds;
        }

        public void SetFriendsAllianceIds(LogicArrayList<LogicLong> value)
        {
            this.m_friendsAllianceIds = value;
        }
    }
}