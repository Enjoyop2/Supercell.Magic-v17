namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class LeagueActionResultMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 20512;

        private string m_value152 = string.Empty;
        private int m_result;

        public LeagueActionResultMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 73;

        public string GetValue152() => this.m_value152;

        public void SetValue152(string value) => this.m_value152 = value;

        public int GetResult() => this.m_result;

        public void SetResult(int value) => this.m_result = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value152 = this.m_stream.ReadStringReference(4096) ?? string.Empty;
            this.m_result = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value152);
            this.m_stream.WriteVInt(this.m_result);
        }
    }
}
