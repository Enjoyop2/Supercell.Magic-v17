namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13, UpdateLegendaryMatchmakingStatusMessage::encode at 0x100dac0cc.</summary>
    public sealed class UpdateLegendaryMatchmakingStatusMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26533;

        private int m_value144;
        private LegendsMatchmakingInfo m_matchmakingInfo;

        public UpdateLegendaryMatchmakingStatusMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadVInt();
            if (this.m_stream.ReadBoolean())
            {
                this.m_matchmakingInfo = new LegendsMatchmakingInfo();
                this.m_matchmakingInfo.Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_value144);
            this.m_stream.WriteBoolean(this.m_value144 == 1);
            if (this.m_value144 == 1)
                this.m_matchmakingInfo.Encode(this.m_stream);
        }

        public LegendsMatchmakingInfo RemoveMatchmakingInfo()
        {
            LegendsMatchmakingInfo info = this.m_matchmakingInfo;
            this.m_matchmakingInfo = null;
            return info;
        }

        public override short GetMessageType()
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
            this.m_value144 = 0;
            this.m_matchmakingInfo = null;
        }
    }
}
