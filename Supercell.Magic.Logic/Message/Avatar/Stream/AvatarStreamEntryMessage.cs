namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.Message;

    public class AvatarStreamEntryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26659;

        private AvatarStreamEntry m_streamEntry;

        public AvatarStreamEntryMessage() : this(0)
        {
            // AvatarStreamEntryMessage.
        }

        public AvatarStreamEntryMessage(short messageVersion) : base(messageVersion)
        {
            // AvatarStreamEntryMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_streamEntry = AvatarStreamEntryFactory.CreateStreamEntryByType((AvatarStreamEntryType) this.m_stream.ReadInt());
            this.m_streamEntry.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt((int) this.m_streamEntry.GetStreamEntryType());
            this.m_streamEntry.Encode(this.m_stream);
        }

        public override short GetMessageType()
        {
            return AvatarStreamEntryMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamEntry = null;
        }

        public AvatarStreamEntry RemoveStreamEntry()
        {
            AvatarStreamEntry tmp = this.m_streamEntry;
            this.m_streamEntry = null;
            return tmp;
        }

        public void SetStreamEntry(AvatarStreamEntry value)
        {
            this.m_streamEntry = value;
        }
    }
}