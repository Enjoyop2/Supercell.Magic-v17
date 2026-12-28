namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class CancelChallengeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13243;

        private LogicLong m_challengeId;

        public CancelChallengeMessage() : this(0)
        {
            // CancelChallengeMessage.
        }

        public CancelChallengeMessage(short messageVersion) : base(messageVersion)
        {
            // CancelChallengeMessage.
        }

        public override void Decode()
        {
            base.Decode();

            if (this.m_stream.ReadBoolean())
            {
                this.m_challengeId = this.m_stream.ReadLong();
            }
        }

        public override void Encode()
        {
            base.Encode();

            if (this.m_challengeId != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_stream.WriteLong(this.m_challengeId);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }
        }

        public override short GetMessageType()
        {
            return CancelChallengeMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_challengeId = null;
        }

        public LogicLong GetChallengeId()
        {
            return this.m_challengeId;
        }

        public void SetChallengeId(LogicLong value)
        {
            this.m_challengeId = value;
        }
    }
}