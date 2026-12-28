namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetCurrentStageCommand : LogicCommand
    {
        private int m_stage;

        public LogicSetCurrentStageCommand()
        {
            // LogicSetCurrentStageCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_stage = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_stage);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_CURRENT_STAGE;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetCurrentStageCommand::execute (0x1008E9390)
            return ChangeStage(level, this.m_stage);
        }

        internal static int ChangeStage(LogicLevel level, int stage)
        {
            // v17.360.13 LogicSetCurrentStageCommand::changeStage (0x1008E946C)
            if (stage < 0)
            {
                return -1;
            }

            if (level.GetVillageType() != 1)
            {
                return -2;
            }

            int previous = level.GetCurrentStage();
            if (previous == stage)
            {
                return -3;
            }

            if (!level.IsStageUnlocked(1, stage))
            {
                return -4;
            }

            level.SetCurrentStage(stage);
            level.SetValue944(stage);
            level.SaveCurrentVillageType();
            level.GetGameListener().StageChanged(previous, stage);
            return 0;
        }
    }
}
