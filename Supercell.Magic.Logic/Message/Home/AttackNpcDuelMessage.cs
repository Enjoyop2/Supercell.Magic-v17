namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    public sealed class AttackNpcDuelMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12109;

        private LogicNpcData m_npcData;

        public AttackNpcDuelMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 10;

        public LogicNpcData GetNpcData() => this.m_npcData;

        public void SetNpcData(LogicNpcData value) => this.m_npcData = value;

        public override void Decode()
        {
            base.Decode();
            this.m_npcData = (LogicNpcData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.NPC);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_npcData);
        }
    }
}
