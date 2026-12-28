namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    // Game.i64 v17.360.13 encode at 0x100cfd7b0.
    public sealed class StartFriendlyScoutMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17533;

        private LogicLong m_challengeEntryId;
        // Client-side selection only. The request carries just the entry ID.
        private LogicBattleModifierData m_battleModifierData;

        public StartFriendlyScoutMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_challengeEntryId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_challengeEntryId);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_challengeEntryId = null;
            this.m_battleModifierData = null;
        }

        public void SetChallengeEntryId(LogicLong value) => this.m_challengeEntryId = value;

        public void SetBattleModifierData(LogicBattleModifierData value) => this.m_battleModifierData = value;
    }
}
