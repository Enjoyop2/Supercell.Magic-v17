namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c45908 / 0x100c45930.</summary>
    public sealed class AskForAllianceDataForFriendlyWarMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12041;

        private LogicLong m_streamEntryId;

        public AskForAllianceDataForFriendlyWarMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_streamEntryId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteLong(this.m_streamEntryId);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_streamEntryId = null;
        }

        public LogicLong GetStreamEntryId() => this.m_streamEntryId;

        public void SetStreamEntryId(LogicLong value) => this.m_streamEntryId = value;
    }
}
