namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13, LegendMatchmakingDebugInfoMessage::encode at 0x100d9a474.</summary>
    public sealed class LegendMatchmakingDebugInfoMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21001;

        private string m_debugInfo;

        public LegendMatchmakingDebugInfoMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_debugInfo = this.m_stream.ReadString(900000);
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteString(this.m_debugInfo);
        }

        public string RemoveDebugInfo()
        {
            string info = this.m_debugInfo;
            this.m_debugInfo = null;
            return info;
        }

        public override short GetMessageType()
        {
            return LegendMatchmakingDebugInfoMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 50;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_debugInfo = null;
        }
    }
}
