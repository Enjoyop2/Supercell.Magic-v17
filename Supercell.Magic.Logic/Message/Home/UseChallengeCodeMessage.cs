namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    // Game.i64 v17.360.13 encode at 0x100cff770.
    public sealed class UseChallengeCodeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13214;

        private LogicLong m_challengeId;

        public UseChallengeCodeMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 23;

        public override void Decode()
        {
            base.Decode();
            this.m_challengeId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_challengeId);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_challengeId = null;
        }

        public void SetChallengeId(LogicLong value) => this.m_challengeId = value;
    }
}
