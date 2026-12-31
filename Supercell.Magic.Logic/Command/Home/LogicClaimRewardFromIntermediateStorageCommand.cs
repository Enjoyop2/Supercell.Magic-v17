namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicClaimRewardFromIntermediateStorageCommand : LogicCommand
    {
        private int m_index;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_index = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_index);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_REWARD_FROM_INTERMEDIATE_STORAGE;
        }

        public override int Execute(LogicLevel level)
        {
            LogicIntermediateStorageManager intermediateStorageManager = level.GetIntermediateStorageManager();

            if (this.m_index < 0 || this.m_index >= intermediateStorageManager.GetItemCount())
            {
                return -2;
            }

            intermediateStorageManager.ClaimRewardFromIntermediateStorage(this.m_index, false);
            return 0;
        }
    }
}
