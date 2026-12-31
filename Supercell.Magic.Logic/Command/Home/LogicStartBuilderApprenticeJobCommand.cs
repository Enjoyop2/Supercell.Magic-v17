namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicStartBuilderApprenticeJobCommand : LogicCommand
    {
        private int m_targetId;
        private int m_forgeSlot;
        private bool m_recurrentUsage;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_recurrentUsage = stream.ReadBoolean();
            this.m_targetId = stream.ReadVInt();
            this.m_forgeSlot = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_recurrentUsage);
            encoder.WriteVInt(this.m_targetId);
            encoder.WriteVInt(this.m_forgeSlot);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_BUILDER_APPRENTICE_JOB;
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

            LogicBuilderApprentice apprentice = (LogicBuilderApprentice) level.GetVillagerApprenticeManager().GetApprentice(LogicVillagerApprenticeData.TYPE_BUILDER);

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

            if (LogicGamePlayUtil.GetWorkTimeRemaining(level, this.m_targetId, this.m_forgeSlot) == 0)
            {
                return -8;
            }

            apprentice.SetRecurrentUsage(this.m_recurrentUsage);
            apprentice.StartJob(level, apprentice.GetData().GetBoostTimeSeconds(apprentice.GetLevel()), this.m_targetId, this.m_forgeSlot);
            level.GetVillagerApprenticeManager().StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
            level.GetGameListener().ApprenticeJobStarted(apprentice.GetData());
            return 0;
        }
    }
}
