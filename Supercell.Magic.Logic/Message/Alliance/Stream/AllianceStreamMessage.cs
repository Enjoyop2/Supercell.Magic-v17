namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AllianceStreamMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 23825;

        private int m_ownAgeInClanInSeconds;
        private LogicArrayList<StreamEntry> m_streamEntries;

        public AllianceStreamMessage() : this(0)
        {
            // AllianceStreamMessage.
        }

        public AllianceStreamMessage(short messageVersion) : base(messageVersion)
        {
            // AllianceStreamMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_ownAgeInClanInSeconds = this.m_stream.ReadInt();

            int count = this.m_stream.ReadInt();
            this.m_streamEntries = null;

            if (count > -1)
            {
                this.m_streamEntries = new LogicArrayList<StreamEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    StreamEntry streamEntry = StreamEntryFactory.CreateStreamEntryByType((StreamEntryType) this.m_stream.ReadInt());
                    streamEntry.Decode(this.m_stream);
                    this.m_streamEntries.Add(streamEntry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_ownAgeInClanInSeconds);

            if (this.m_streamEntries != null)
            {
                this.m_stream.WriteInt(this.m_streamEntries.Size());

                for (int i = 0; i < this.m_streamEntries.Size(); i++)
                {
                    this.m_stream.WriteInt((int) this.m_streamEntries[i].GetStreamEntryType());
                    this.m_streamEntries[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }
        }

        public override int GetMessageType()
        {
            return AllianceStreamMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_ownAgeInClanInSeconds = 0;
            this.m_streamEntries = null;
        }

        public int GetOwnAgeInClanInSeconds()
        {
            return this.m_ownAgeInClanInSeconds;
        }

        public void SetOwnAgeInClanInSeconds(int value)
        {
            this.m_ownAgeInClanInSeconds = value;
        }

        public void SetStreamEntries(LogicArrayList<StreamEntry> value)
        {
            this.m_streamEntries = value;
        }

        public LogicArrayList<StreamEntry> RemoveStreamEntries()
        {
            LogicArrayList<StreamEntry> tmp = this.m_streamEntries;
            this.m_streamEntries = null;
            return tmp;
        }
    }
}