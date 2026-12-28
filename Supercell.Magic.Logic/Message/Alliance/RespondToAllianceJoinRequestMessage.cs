namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class RespondToAllianceJoinRequestMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14161;

        private LogicLong m_streamId;
        private bool m_accepted;

        public RespondToAllianceJoinRequestMessage() : this(0)
        {
            // RespondToAllianceJoinRequestMessage.
        }

        public RespondToAllianceJoinRequestMessage(short messageVersion) : base(messageVersion)
        {
            // RespondToAllianceJoinRequestMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_streamId = this.m_stream.ReadLong();
            this.m_accepted = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_streamId);
            this.m_stream.WriteBoolean(this.m_accepted);
        }

        public override short GetMessageType()
        {
            return RespondToAllianceJoinRequestMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamId = null;
            this.m_accepted = false;
        }

        public LogicLong GetStreamId()
        {
            return this.m_streamId;
        }

        public void SetStreamId(LogicLong value)
        {
            this.m_streamId = value;
        }

        public bool IsAccepted()
        {
            return this.m_accepted;
        }

        public void SetAccepted(bool value)
        {
            this.m_accepted = value;
        }
    }
}