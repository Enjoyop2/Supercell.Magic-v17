namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicCollectForgeCommand : LogicCommand
    {
        private const int ALL_SLOTS = -1;

        private int m_slot;

        public LogicCollectForgeCommand()
        {
        }

        internal LogicCollectForgeCommand(int slot)
        {
            this.m_slot = slot;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_slot = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_slot);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COLLECT_FORGE;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            LogicForge forge = level.GetForge();

            if (!forge.IsUnlocked())
            {
                return -1;
            }

            if (this.m_slot == LogicCollectForgeCommand.ALL_SLOTS)
            {
                if (!forge.CanCollectAny())
                {
                    return -3;
                }

                forge.CollectAll(true);
                return 0;
            }

            if (this.m_slot < 0 || this.m_slot > LogicForge.SLOT_COUNT)
            {
                return -2;
            }

            // The native code reads past the last slot here.
            if (this.m_slot == LogicForge.SLOT_COUNT || !forge.CanCollect(this.m_slot))
            {
                return -4;
            }

            forge.Collect(this.m_slot, true);
            return 0;
        }
    }
}
