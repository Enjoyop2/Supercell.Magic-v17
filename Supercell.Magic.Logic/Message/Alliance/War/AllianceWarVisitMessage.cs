namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cd4370 / 0x100cd43d8.</summary>
    public sealed class AllianceWarVisitMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19269;

        private LogicLong m_targetAvatarId;
        private int m_visitType;
        private LogicLong m_warId;

        public AllianceWarVisitMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_targetAvatarId = this.m_stream.ReadLong();
            this.m_visitType = this.m_stream.ReadInt();
            this.m_warId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_targetAvatarId);
            this.m_stream.WriteInt(this.m_visitType);
            this.m_stream.WriteBoolean(this.m_warId != null);

            if (this.m_warId != null)
            {
                this.m_stream.WriteLong(this.m_warId);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Destruct()
        {
            base.Destruct();

            this.m_targetAvatarId = null;
            this.m_visitType = 0;
            this.m_warId = null;
        }

        public LogicLong GetTargetAvatarId() => this.m_targetAvatarId;

        public void SetTargetAvatarId(LogicLong value) => this.m_targetAvatarId = value;

        public int GetVisitType() => this.m_visitType;

        public void SetVisitType(int value) => this.m_visitType = value;

        public LogicLong GetWarId() => this.m_warId;

        public void SetWarId(LogicLong value) => this.m_warId = value;
    }
}
