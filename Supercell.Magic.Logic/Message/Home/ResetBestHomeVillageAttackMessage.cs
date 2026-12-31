namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    public sealed class ResetBestHomeVillageAttackMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 13390;

        private long m_value144;

        public ResetBestHomeVillageAttackMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public long GetValue144() => this.m_value144;

        public void SetValue144(long value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadVLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVLong(this.m_value144);
        }
    }
}
