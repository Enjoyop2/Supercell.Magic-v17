namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class StartFriendlyChallengeSpectateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19005;

        private LogicLong m_challengeId;
        private LogicLong m_homeId;

        public StartFriendlyChallengeSpectateMessage() : this(0)
        {
            // StartFriendlyChallengeSpectateMessage.
        }

        public StartFriendlyChallengeSpectateMessage(short messageVersion) : base(messageVersion)
        {
            // StartFriendlyChallengeSpectateMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_challengeId = this.m_stream.ReadLong();

            if (this.m_stream.ReadBoolean())
            {
                this.m_homeId = this.m_stream.ReadLong();
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_challengeId);

            if (this.m_homeId != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_stream.WriteLong(this.m_homeId);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }
        }

        public override short GetMessageType()
        {
            return StartFriendlyChallengeSpectateMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 23;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_challengeId = null;
            this.m_homeId = null;
        }

        public LogicLong GetChallengeId()
        {
            return this.m_challengeId;
        }

        public void SetChallengeId(LogicLong value)
        {
            this.m_challengeId = value;
        }

        public LogicLong GetHomeId()
        {
            return this.m_homeId;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }
    }
}