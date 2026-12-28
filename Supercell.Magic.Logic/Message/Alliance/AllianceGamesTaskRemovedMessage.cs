namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode at 0x100c2a7a4.</summary>
    public sealed class AllianceGamesTaskRemovedMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21595;

        private int m_taskId = -1;

        public AllianceGamesTaskRemovedMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            this.m_taskId = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_taskId);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            this.m_taskId = -1;
            base.Destruct();
        }

        public int GetTaskId() => this.m_taskId;

        public void SetTaskId(int value) => this.m_taskId = value;
    }
}
