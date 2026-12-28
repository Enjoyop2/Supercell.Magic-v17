namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class JoinAllianceUsingInvitationMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19662;

        private LogicLong m_avatarStreamEntryId;
        private LogicLong m_inviterAvatarId;
        private LogicLong m_currentAllianceId;

        public JoinAllianceUsingInvitationMessage() : this(0)
        {
            // JoinAllianceUsingInvitationMessage.
        }

        public JoinAllianceUsingInvitationMessage(short messageVersion) : base(messageVersion)
        {
            // JoinAllianceUsingInvitationMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_avatarStreamEntryId = this.m_stream.ReadLong();
            this.m_inviterAvatarId = this.m_stream.ReadLong();

            if (this.m_stream.ReadBoolean())
            {
                this.m_currentAllianceId = this.m_stream.ReadLong();
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_avatarStreamEntryId);
            this.m_stream.WriteLong(this.m_inviterAvatarId);

            if (this.m_currentAllianceId != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_stream.WriteLong(this.m_currentAllianceId);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }
        }

        public override short GetMessageType()
        {
            return JoinAllianceUsingInvitationMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarStreamEntryId = null;
            this.m_inviterAvatarId = null;
            this.m_currentAllianceId = null;
        }

        public LogicLong GetAvatarStreamEntryId()
        {
            return this.m_avatarStreamEntryId;
        }

        public void SetAvatarStreamEntryId(LogicLong value)
        {
            this.m_avatarStreamEntryId = value;
        }

        public LogicLong GetInviterAvatarId()
        {
            return this.m_inviterAvatarId;
        }

        public void SetInviterAvatarId(LogicLong value)
        {
            this.m_inviterAvatarId = value;
        }

        public LogicLong GetCurrentAllianceId()
        {
            return this.m_currentAllianceId;
        }

        public void SetCurrentAllianceId(LogicLong value)
        {
            this.m_currentAllianceId = value;
        }
    }
}