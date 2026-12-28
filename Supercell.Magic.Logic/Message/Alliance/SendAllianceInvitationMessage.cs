namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class SendAllianceInvitationMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11720;

        private LogicLong m_avatarId;
        private string m_inviteSource;

        public SendAllianceInvitationMessage() : this(0)
        {
            // SendAllianceInvitationMessage.
        }

        public SendAllianceInvitationMessage(short messageVersion) : base(messageVersion)
        {
            // SendAllianceInvitationMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_avatarId = this.m_stream.ReadLong();
            this.m_inviteSource = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_avatarId);
            this.m_stream.WriteString(this.m_inviteSource);
        }

        public override short GetMessageType()
        {
            return SendAllianceInvitationMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarId = null;
            this.m_inviteSource = null;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }

        public string GetInviteSource()
        {
            return this.m_inviteSource;
        }

        public void SetInviteSource(string value)
        {
            this.m_inviteSource = value;
        }
    }
}