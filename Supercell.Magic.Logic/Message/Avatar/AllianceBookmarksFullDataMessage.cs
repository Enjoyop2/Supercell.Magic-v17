namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AllianceBookmarksFullDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29377;

        private LogicArrayList<AllianceHeaderEntry> m_bookmarks;

        public AllianceBookmarksFullDataMessage() : this(0)
        {
            // AllianceBookmarksFullDataMessage.
        }

        public AllianceBookmarksFullDataMessage(short messageVersion) : base(messageVersion)
        {
            // AllianceBookmarksFullDataMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();
            this.m_bookmarks = null;

            if (count > -1)
            {
                this.m_bookmarks = new LogicArrayList<AllianceHeaderEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AllianceHeaderEntry allianceHeaderEntry = new AllianceHeaderEntry();
                    allianceHeaderEntry.Decode(this.m_stream);
                    this.m_bookmarks.Add(allianceHeaderEntry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            if (this.m_bookmarks != null)
            {
                this.m_stream.WriteInt(this.m_bookmarks.Size());

                for (int i = 0; i < this.m_bookmarks.Size(); i++)
                {
                    this.m_bookmarks[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }
        }

        public override int GetMessageType()
        {
            return AllianceBookmarksFullDataMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_bookmarks = null;
        }

        public LogicArrayList<AllianceHeaderEntry> RemoveBookmarks()
        {
            LogicArrayList<AllianceHeaderEntry> tmp = this.m_bookmarks;
            this.m_bookmarks = null;
            return tmp;
        }

        public void SetBookmarks(LogicArrayList<AllianceHeaderEntry> value)
        {
            this.m_bookmarks = value;
        }
    }
}