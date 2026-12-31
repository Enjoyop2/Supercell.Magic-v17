namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class StartFriendlyScoutMessage : PiranhaMessage
    {
        private bool m_value144;

        public const int MESSAGE_TYPE = 17533;

        private LogicLong m_challengeEntryId;
        private LogicBattleModifierData m_battleModifierData;

        public StartFriendlyScoutMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBoolean();
            this.m_challengeEntryId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144);
            this.m_stream.WriteLong(this.m_challengeEntryId);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_value144 = false;
            this.m_challengeEntryId = null;
            this.m_battleModifierData = null;
        }

        public void SetChallengeEntryId(LogicLong value) => this.m_challengeEntryId = value;

        public void SetBattleModifierData(LogicBattleModifierData value) => this.m_battleModifierData = value;

        public bool GetValue144() => this.m_value144;
        public void SetValue144(bool value) => this.m_value144 = value;
    }
}
