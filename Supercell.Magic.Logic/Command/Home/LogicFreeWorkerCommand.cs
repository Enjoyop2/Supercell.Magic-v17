namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Worker;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicFreeWorkerCommand : LogicCommand
    {
        private int m_villageType;
        private bool m_value28;
        private LogicCommand m_command;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value28 = stream.ReadBoolean();
            this.m_villageType = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                this.m_command = LogicCommandManager.DecodeCommand(stream);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_value28);
            encoder.WriteVInt(this.m_villageType);
            encoder.WriteBoolean(this.m_command != null);

            if (this.m_command != null)
            {
                LogicCommandManager.EncodeCommand(encoder, this.m_command);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.FREE_WORKER;
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_command != null)
            {
                this.m_command.Destruct();
                this.m_command = null;
            }
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicFreeWorkerCommand::execute (0x10087C5C0)
            int villageType = this.m_villageType == -1 ? level.GetVillageType() : this.m_villageType;

            if (villageType < 0 || villageType > 1)
            {
                return -10;
            }

            // With m_value28 set, Game.i64 looks for the master builder when the building of the sixth builder (Builder6Home) is being geared up.
            // Only the builders of the other village gear up, so that never happens and any builder will do.
            LogicWorkerManager workerManager = level.GetWorkerManagerById(villageType);

            if (workerManager.GetFreeWorkers() != 0 || !workerManager.FinishTaskOfOneWorker())
            {
                return -1;
            }

            if (this.m_command != null)
            {
                int commandType = (int) this.m_command.GetCommandType();

                if (commandType >= 5000 && commandType < 7000)
                {
                    this.m_command.Execute(level);
                }
            }

            return 0;
        }
    }
}
