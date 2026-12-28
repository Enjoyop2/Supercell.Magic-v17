namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The player has seen that a single player level is open.</summary>
    public sealed class LogicNpcUnlockSeenCommand : LogicCommand
    {
        private LogicNpcData m_npcData;

        public override void Decode(ByteStream stream)
        {
            this.m_npcData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.NPC) as LogicNpcData;

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_npcData);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.NPC_UNLOCK_SEEN;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicNpcUnlockSeenCommand::execute (0x1008991E4)
            if (this.m_npcData == null)
            {
                return -2;
            }

            return level.SetNpcUnlockSeen(this.m_npcData) ? 0 : -1;
        }
    }
}
