namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Message;

    public class AvatarProfileMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26443;

        private AvatarProfileFullEntry m_avatarProfileFullEntry;

        public AvatarProfileMessage() : this(0)
        {
            // AvatarProfileMessage.
        }

        public AvatarProfileMessage(short messageVersion) : base(messageVersion)
        {
            // AvatarProfileMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_avatarProfileFullEntry = new AvatarProfileFullEntry();
            this.m_avatarProfileFullEntry.Decode(this.m_stream);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_avatarProfileFullEntry.Encode(this.m_stream);
        }

        public override short GetMessageType()
        {
            return AvatarProfileMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarProfileFullEntry = null;
        }

        public AvatarProfileFullEntry RemoveAvatarProfileFullEntry()
        {
            AvatarProfileFullEntry tmp = this.m_avatarProfileFullEntry;
            this.m_avatarProfileFullEntry = null;
            return tmp;
        }

        public void SetAvatarProfileFullEntry(AvatarProfileFullEntry value)
        {
            this.m_avatarProfileFullEntry = value;
        }
    }
}