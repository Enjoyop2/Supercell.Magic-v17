namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicStartResearcherApprenticeJobCommand : LogicCommand
    {
        private int m_targetId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_targetId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_targetId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_RESEARCHER_APPRENTICE_JOB;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_targetId == 0)
            {
                return -1;
            }

            if (level.GetVillageType() != 0)
            {
                return -2;
            }

            if (level.GetState() != 1)
            {
                return -10;
            }

            LogicResearcherApprentice apprentice = (LogicResearcherApprentice) level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_RESEARCHER);

            if (apprentice == null)
            {
                return -4;
            }

            if (apprentice.GetState() != LogicVillagerApprentice.STATE_READY)
            {
                return -5;
            }

            if (apprentice.GetLevel() < 0)
            {
                return -6;
            }

            LogicData data = LogicDataTables.GetDataById(this.m_targetId);

            if (data == null)
            {
                return -7;
            }

            if (LogicGamePlayUtil.GetWorkTimeRemaining(level, data as LogicCombatItemData) == 0)
            {
                return -8;
            }

            apprentice.StartJob(level, apprentice.GetData().GetBoostTimeSeconds(apprentice.GetLevel()), this.m_targetId);
            level.GetVillagerApprenticeManager().StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
            level.GetGameListener().ApprenticeJobStarted(apprentice.GetData());
            return 0;
        }
    }
}
