namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100ccdba8 / 0x100ccdbd0.</summary>
    public sealed class AllianceWarRequestLiveReplayMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 18762;

        private LogicLong m_targetAvatarId;

        public AllianceWarRequestLiveReplayMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_targetAvatarId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_targetAvatarId);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_targetAvatarId = null;
        }

        public LogicLong GetTargetAvatarId() => this.m_targetAvatarId;

        public void SetTargetAvatarId(LogicLong value) => this.m_targetAvatarId = value;
    }
}
