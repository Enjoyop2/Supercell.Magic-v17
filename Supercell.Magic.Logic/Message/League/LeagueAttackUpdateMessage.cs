namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class LeagueAttackUpdateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29476;

        private int m_value144;

        public LeagueAttackUpdateMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 74;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value144);
        }
    }
}
