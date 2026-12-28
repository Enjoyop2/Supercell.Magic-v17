namespace Supercell.Magic.Logic.Message.Battle
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class BuilderBaseBattleStartSpectateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11359;

        private LogicLong m_streamEntryId;

        public void SetStreamEntryId(LogicLong id)
        {
            this.m_streamEntryId = id;
        }

        public override void Decode()
        {
            this.m_streamEntryId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
        }

        public override void Encode()
        {
            this.m_stream.WriteBoolean(this.m_streamEntryId != null);
            if (this.m_streamEntryId != null)
                this.m_stream.WriteLong(this.m_streamEntryId);
        }

        public override void Destruct()
        {
            this.m_streamEntryId = null;
            base.Destruct();
        }

        public BuilderBaseBattleStartSpectateMessage() : base(0)
        {
        }

        public override short GetMessageType() => MESSAGE_TYPE;
        public override int GetServiceNodeType() => 9;
    }
}
