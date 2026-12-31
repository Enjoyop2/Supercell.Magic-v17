namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForCopyLayoutDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18321;

        private int m_villageType;
        private LogicLong m_targetHomeId;

        public AskForCopyLayoutDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public int GetVillageType() => this.m_villageType;

        public void SetVillageType(int value) => this.m_villageType = value;

        public LogicLong GetTargetHomeId() => this.m_targetHomeId;

        public void SetTargetHomeId(LogicLong value) => this.m_targetHomeId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_villageType = this.m_stream.ReadInt();
            if (this.m_stream.ReadBoolean())
                this.m_targetHomeId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteInt(this.m_villageType);
            this.m_stream.WriteBoolean(this.m_targetHomeId != null);
            if (this.m_targetHomeId != null)
                this.m_stream.WriteLong(this.m_targetHomeId);
        }
    }
}
