namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AvatarStreamMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25418;

        private LogicArrayList<AvatarStreamEntry> m_streamEntries;

        public AvatarStreamMessage() : this(0)
        {
            // AvatarStreamMessage.
        }

        public AvatarStreamMessage(short messageVersion) : base(messageVersion)
        {
            // AvatarStreamMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();

            this.m_streamEntries = null;

            if (count > -1)
            {
                this.m_streamEntries = new LogicArrayList<AvatarStreamEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AvatarStreamEntry streamEntry = AvatarStreamEntryFactory.CreateStreamEntryByType((AvatarStreamEntryType) this.m_stream.ReadInt());
                    streamEntry.Decode(this.m_stream);
                    this.m_streamEntries.Add(streamEntry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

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

        public override short GetMessageType()
        {
            return AvatarStreamMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamEntries = null;
        }

        public LogicArrayList<AvatarStreamEntry> RemoveStreamEntries()
        {
            LogicArrayList<AvatarStreamEntry> tmp = this.m_streamEntries;
            this.m_streamEntries = null;
            return tmp;
        }

        public void SetStreamEntries(LogicArrayList<AvatarStreamEntry> value)
        {
            this.m_streamEntries = value;
        }
    }
}