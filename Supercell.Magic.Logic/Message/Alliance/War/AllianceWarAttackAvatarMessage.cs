namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Titan.Math;

    public sealed class AllianceWarAttackAvatarMessage : BaseBattleRequestMessage
    {
        public const int MESSAGE_TYPE = 11563;

        private LogicLong m_targetAvatarId;

        public AllianceWarAttackAvatarMessage() : base(0)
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

        public override int GetMessageType() => MESSAGE_TYPE;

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
