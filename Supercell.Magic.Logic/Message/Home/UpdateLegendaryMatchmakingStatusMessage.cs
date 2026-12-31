namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.Message;

    public sealed class UpdateLegendaryMatchmakingStatusMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26533;

        private int m_status;
        private LegendsMatchmakingInfo m_matchmakingInfo;

        public UpdateLegendaryMatchmakingStatusMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_status = this.m_stream.ReadVInt();
            if (this.m_stream.ReadBoolean())
            {
                this.m_matchmakingInfo = new LegendsMatchmakingInfo();
                this.m_matchmakingInfo.Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_status);
            this.m_stream.WriteBoolean(this.m_status == 1);
            if (this.m_status == 1)
                this.m_matchmakingInfo.Encode(this.m_stream);
        }

        public LegendsMatchmakingInfo RemoveMatchmakingInfo()
        {
            LegendsMatchmakingInfo info = this.m_matchmakingInfo;
            this.m_matchmakingInfo = null;
            return info;
        }

        public override int GetMessageType()
        {
            return UpdateLegendaryMatchmakingStatusMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 9;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_status = 0;
            this.m_matchmakingInfo = null;
        }
    }
}
