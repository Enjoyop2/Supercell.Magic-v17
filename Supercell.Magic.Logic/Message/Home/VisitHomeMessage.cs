namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class VisitHomeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 14322;

        private bool m_flag144;
        private LogicLong m_homeId;
        private int m_visitType;

        public VisitHomeMessage() : this(0)
        {
            // VisitHomeMessage.
        }

        public VisitHomeMessage(short messageVersion) : base(messageVersion)
        {
            // VisitHomeMessage.
        }

        public override void Decode()
        {
            base.Decode();
            this.m_flag144 = this.m_stream.ReadBoolean();

            this.m_homeId = this.m_stream.ReadLong();
            this.m_visitType = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_flag144);

            this.m_stream.WriteLong(this.m_homeId);
            this.m_stream.WriteInt(this.m_visitType);
        }

        public override int GetMessageType()
        {
            return VisitHomeMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_homeId = null;
            this.m_visitType = 0;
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

        public int GetVisitType()
        {
            return this.m_visitType;
        }

        public void SetVisitType(int value)
        {
            this.m_visitType = value;
        }

        public bool GetFlag144() => this.m_flag144;
        public void SetFlag144(bool value) => this.m_flag144 = value;
    }
}
