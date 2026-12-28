namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class AskForAvatarProfileMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11734;

        private LogicLong m_avatarId;
        private LogicLong m_homeId;
        private bool m_search;

        public AskForAvatarProfileMessage() : this(0)
        {
            // AskForAvatarProfileMessage.
        }

        public AskForAvatarProfileMessage(short messageVersion) : base(messageVersion)
        {
            // AskForAvatarProfileMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_avatarId = this.m_stream.ReadLong();

            if (this.m_stream.ReadBoolean())
            {
                this.m_homeId = this.m_stream.ReadLong();
            }

            this.m_search = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_avatarId);

            if (this.m_homeId != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_stream.WriteLong(this.m_homeId);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            this.m_stream.WriteBoolean(this.m_search);
        }

        public override short GetMessageType()
        {
            return AskForAvatarProfileMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_avatarId = null;
            this.m_homeId = null;
            this.m_search = false;
        }

        public LogicLong RemoveAvatarId()
        {
            LogicLong tmp = this.m_avatarId;
            this.m_avatarId = null;
            return tmp;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }

        public LogicLong RemoveHomeId()
        {
            LogicLong tmp = this.m_homeId;
            this.m_homeId = null;
            return tmp;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        public bool IsSearch()
        {
            return this.m_search;
        }

        public void SetSearch(bool value)
        {
            this.m_search = value;
        }
    }
}