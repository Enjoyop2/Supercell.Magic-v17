namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Message;

    // Leading booleans in derived messages share this byte.
    public abstract class BaseBattleRequestMessage : PiranhaMessage
    {
        private bool m_value144;

        protected BaseBattleRequestMessage(short messageVersion) : base(messageVersion) { }

        public bool GetBaseValue144() => this.m_value144;

        public void SetBaseValue144(bool value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_value144);
        }
    }
}
