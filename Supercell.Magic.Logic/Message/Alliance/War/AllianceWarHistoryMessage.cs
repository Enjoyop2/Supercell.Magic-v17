namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AllianceWarHistoryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29023;

        private LogicArrayList<AllianceWarResultEntry> m_allianceWarHistoryList;
        private LogicLong m_allianceId;
        private bool m_ownAlliance;

        public AllianceWarHistoryMessage() : this(0)
        {
            // AllianceWarHistoryMessage.
        }

        public AllianceWarHistoryMessage(short messageVersion) : base(messageVersion)
        {
            // AllianceWarHistoryMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();

            if (count >= 1000)
            {
                Debugger.Error("Too many entries for alliance war history message");
            }

            this.m_allianceWarHistoryList = null;

            if (count > -1)
            {
                this.m_allianceWarHistoryList = new LogicArrayList<AllianceWarResultEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AllianceWarResultEntry allianceWarResultEntry = new AllianceWarResultEntry();
                    allianceWarResultEntry.Decode(this.m_stream);
                    this.m_allianceWarHistoryList.Add(allianceWarResultEntry);
                }
            }

            this.m_allianceId = this.m_stream.ReadLong();
            this.m_ownAlliance = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();

            if (this.m_allianceWarHistoryList != null)
            {
                this.m_stream.WriteInt(this.m_allianceWarHistoryList.Size());

                for (int i = 0; i < this.m_allianceWarHistoryList.Size(); i++)
                {
                    this.m_allianceWarHistoryList[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }

            this.m_stream.WriteLong(this.m_allianceId);
            this.m_stream.WriteBoolean(this.m_ownAlliance);
        }

        public override short GetMessageType()
        {
            return AllianceWarHistoryMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarHistoryList = null;
            this.m_allianceId = null;
            this.m_ownAlliance = false;
        }

        public LogicArrayList<AllianceWarResultEntry> RemoveAllianceWarHistoryList()
        {
            LogicArrayList<AllianceWarResultEntry> tmp = this.m_allianceWarHistoryList;
            this.m_allianceWarHistoryList = null;
            return tmp;
        }

        public void SetAllianceWarHistoryList(LogicArrayList<AllianceWarResultEntry> value)
        {
            this.m_allianceWarHistoryList = value;
        }

        public LogicLong RemoveAllianceId()
        {
            LogicLong tmp = this.m_allianceId;
            this.m_allianceId = null;
            return tmp;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public bool IsOwnAlliance()
        {
            return this.m_ownAlliance;
        }

        public void SetOwnAlliance(bool value)
        {
            this.m_ownAlliance = value;
        }
    }
}