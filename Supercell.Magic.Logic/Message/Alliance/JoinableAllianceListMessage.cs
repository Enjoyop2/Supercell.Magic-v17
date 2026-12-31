namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class JoinableAllianceListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23429;

        private LogicArrayList<AllianceHeaderEntry> m_joinableAlliances;
        private LogicArrayList<LogicLong> m_friendsAllianceIds;

        public JoinableAllianceListMessage() : this(0)
        {
            // JoinableAllianceListMessage.
        }

        public JoinableAllianceListMessage(short messageVersion) : base(messageVersion)
        {
            // JoinableAllianceListMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();
            this.m_joinableAlliances = null;

            if (count > -1)
            {
                this.m_joinableAlliances = new LogicArrayList<AllianceHeaderEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AllianceHeaderEntry allianceHeaderEntry = new AllianceHeaderEntry();
                    allianceHeaderEntry.Decode(this.m_stream);
                    this.m_joinableAlliances.Add(allianceHeaderEntry);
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

            if (this.m_joinableAlliances != null)
            {
                this.m_stream.WriteInt(this.m_joinableAlliances.Size());

                for (int i = 0; i < this.m_joinableAlliances.Size(); i++)
                {
                    this.m_joinableAlliances[i].Encode(this.m_stream);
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
            return JoinableAllianceListMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_joinableAlliances = null;
            this.m_friendsAllianceIds = null;
        }

        public LogicArrayList<AllianceHeaderEntry> RemoveJoinableAlliances()
        {
            LogicArrayList<AllianceHeaderEntry> tmp = this.m_joinableAlliances;
            this.m_joinableAlliances = null;
            return tmp;
        }

        public void SetJoinableAlliances(LogicArrayList<AllianceHeaderEntry> value)
        {
            this.m_joinableAlliances = value;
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