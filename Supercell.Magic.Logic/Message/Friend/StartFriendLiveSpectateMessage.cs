namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class StartFriendLiveSpectateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18956;

        private LogicLong m_avatarId;

        public StartFriendLiveSpectateMessage() : this(0)
        {
            // StartFriendLiveSpectateMessage.
        }

        public StartFriendLiveSpectateMessage(short messageVersion) : base(messageVersion)
        {
            // StartFriendLiveSpectateMessage.
        }

        public override void Decode()
        {
            base.Decode();
            this.m_avatarId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_avatarId);
        }

        public override short GetMessageType()
        {
            return StartFriendLiveSpectateMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 26;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarId = null;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }
    }
}