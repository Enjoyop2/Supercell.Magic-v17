namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mission;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicMissionProgressCommand : LogicCommand
    {
        private bool m_failsafeComplete;
        private LogicMissionData m_missionData;

        public LogicMissionProgressCommand()
        {
            // LogicMissionProgressCommand.
        }

        public LogicMissionProgressCommand(LogicMissionData missionData)
        {
            this.m_missionData = missionData;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_failsafeComplete = stream.ReadBoolean();
            this.m_missionData = (LogicMissionData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.MISSION);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_failsafeComplete);
            ByteStreamHelper.WriteDataReference(encoder, this.m_missionData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MISSION_PROGRESS;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_missionData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() == 5)
            {
                return 0;
            }

            if (this.m_missionData == null)
            {
                return -1;
            }

            LogicMission mission = level.GetMissionManager().GetMissionByData(this.m_missionData);

            if (mission == null)
            {
                int category = this.m_missionData.GetMissionCategory();

                if (category == 8 || category == 10)
                {
                    mission = level.GetMissionManager().GetTutorialByCategoryIfOpen(category);
                }
            }

            if (mission == null)
            {
                return -2;
            }

            if (this.m_failsafeComplete)
            {
                if (!mission.GetMissionData().GetFailsafeComplete())
                    return -3;

                mission.FinishEarly();
            }
            else
            {
                mission.StateChangeConfirmed();
            }
            return 0;
        }
    }
}