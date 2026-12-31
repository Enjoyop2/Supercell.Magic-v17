namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Worker;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicFreeWorkerCommand : LogicCommand
    {
        private int m_villageType = -1;
        private bool m_useMasterBuilder;
        private LogicCommand m_command;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_useMasterBuilder = stream.ReadBoolean();
            this.m_villageType = stream.ReadVInt();

            this.m_command = stream.ReadBoolean() ? LogicCommandManager.DecodeCommand(stream) : null;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_useMasterBuilder);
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
            int villageType = this.m_villageType == -1 ? level.GetVillageType() : this.m_villageType;

            if (villageType < 0 || villageType > 1)
            {
                return -10;
            }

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
