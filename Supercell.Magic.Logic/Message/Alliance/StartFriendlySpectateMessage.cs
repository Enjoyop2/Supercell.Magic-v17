namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class StartFriendlySpectateMessage : PiranhaMessage
    {
        private bool m_value144;

        public const int MESSAGE_TYPE = 15758;

        private int m_type;
        private LogicLong m_challengeEntryId;

        public StartFriendlySpectateMessage() : base(0)
        {
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBoolean();
            this.m_type = this.m_stream.ReadInt();
            this.m_challengeEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144);
            this.m_stream.WriteInt(this.m_type);
            this.m_stream.WriteBoolean(this.m_challengeEntryId != null);
            if (this.m_challengeEntryId != null)
                this.m_stream.WriteLong(this.m_challengeEntryId);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_value144 = false;
            this.m_type = 0;
            this.m_challengeEntryId = null;
        }

        public void SetType(int value) => this.m_type = value;

        public void SetChallengeEntryId(LogicLong value) => this.m_challengeEntryId = value;

        public bool GetValue144() => this.m_value144;
        public void SetValue144(bool value) => this.m_value144 = value;
    }
}
