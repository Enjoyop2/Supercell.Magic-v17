namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AllianceFullEntryUpdateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22767;

        private string m_description;
        private AllianceWarHeaderList m_allianceWarHeaderList;
        private AllianceHeaderEntry m_allianceHeaderEntry;
        private bool m_value208;
        private AllianceCapitalInfo m_allianceCapitalInfo;
        private AllianceNotice m_allianceNotice;
        private LogicArrayList<AllianceEventProgress> m_allianceEventProgressList;

        public AllianceFullEntryUpdateMessage() : this(0)
        {
            // AllianceFullEntryUpdateMessage.
        }

        public AllianceFullEntryUpdateMessage(short messageVersion) : base(messageVersion)
        {
            this.m_description = string.Empty;
            this.m_allianceWarHeaderList = new AllianceWarHeaderList();
        }

        public override void Decode()
        {
            base.Decode();

            this.m_description = this.m_stream.ReadStringReference(1000);

            this.m_allianceWarHeaderList = new AllianceWarHeaderList();
            this.m_allianceWarHeaderList.Decode(this.m_stream);

            this.m_allianceHeaderEntry = new AllianceHeaderEntry();
            this.m_allianceHeaderEntry.Decode(this.m_stream);

            this.m_value208 = this.m_stream.ReadBoolean();

            if (this.m_stream.ReadBoolean())
            {
                this.m_allianceCapitalInfo = new AllianceCapitalInfo();
                this.m_allianceCapitalInfo.Decode(this.m_stream);
            }

            if (this.m_stream.ReadBoolean())
            {
                this.m_allianceNotice = new AllianceNotice();
                this.m_allianceNotice.Decode(this.m_stream);
            }

            int count = this.m_stream.ReadInt();
            this.m_allianceEventProgressList = null;

            if (count > -1)
            {
                this.m_allianceEventProgressList = new LogicArrayList<AllianceEventProgress>(count);

                for (int i = 0; i < count; i++)
                {
                    AllianceEventProgress allianceEventProgress = new AllianceEventProgress();
                    allianceEventProgress.Decode(this.m_stream);
                    this.m_allianceEventProgressList.Add(allianceEventProgress);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteStringReference(this.m_description);
            this.m_allianceWarHeaderList.Encode(this.m_stream);
            this.m_allianceHeaderEntry.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_value208);

            if (this.m_allianceCapitalInfo != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_allianceCapitalInfo.Encode(this.m_stream);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            if (this.m_allianceNotice != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_allianceNotice.Encode(this.m_stream);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            if (this.m_allianceEventProgressList != null)
            {
                this.m_stream.WriteInt(this.m_allianceEventProgressList.Size());

                for (int i = 0; i < this.m_allianceEventProgressList.Size(); i++)
                {
                    this.m_allianceEventProgressList[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }
        }

        public override int GetMessageType()
        {
            return AllianceFullEntryUpdateMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_description = string.Empty;
            this.m_allianceWarHeaderList = new AllianceWarHeaderList();
            this.m_allianceHeaderEntry = null;
            this.m_value208 = false;
            this.m_allianceCapitalInfo = null;
            this.m_allianceNotice = null;
            this.m_allianceEventProgressList = null;
        }

        public string GetDescription()
        {
            return this.m_description;
        }

        public void SetDescription(string value)
        {
            this.m_description = value;
        }

        public AllianceWarHeaderList GetAllianceWarHeaderList()
        {
            return this.m_allianceWarHeaderList;
        }

        public AllianceHeaderEntry GetAllianceHeaderEntry()
        {
            return this.m_allianceHeaderEntry;
        }

        public AllianceHeaderEntry RemoveAllianceHeaderEntry()
        {
            AllianceHeaderEntry tmp = this.m_allianceHeaderEntry;
            this.m_allianceHeaderEntry = null;
            return tmp;
        }

        public void SetAllianceHeaderEntry(AllianceHeaderEntry value)
        {
            this.m_allianceHeaderEntry = value;
        }

        public AllianceCapitalInfo GetAllianceCapitalInfo()
        {
            return this.m_allianceCapitalInfo;
        }

        public void SetAllianceCapitalInfo(AllianceCapitalInfo value)
        {
            this.m_allianceCapitalInfo = value;
        }

        public AllianceNotice GetAllianceNotice()
        {
            return this.m_allianceNotice;
        }

        public void SetAllianceNotice(AllianceNotice value)
        {
            this.m_allianceNotice = value;
        }

        public LogicArrayList<AllianceEventProgress> GetAllianceEventProgressList()
        {
            return this.m_allianceEventProgressList;
        }

        public void SetAllianceEventProgressList(LogicArrayList<AllianceEventProgress> value)
        {
            this.m_allianceEventProgressList = value;
        }
    }
}