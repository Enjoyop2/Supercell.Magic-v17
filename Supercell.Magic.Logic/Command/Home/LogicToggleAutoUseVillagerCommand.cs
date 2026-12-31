namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicToggleAutoUseVillagerCommand : LogicCommand
    {
        private LogicVillagerApprenticeData m_villagerApprenticeData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_villagerApprenticeData = (LogicVillagerApprenticeData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGER_APPRENTICE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_villagerApprenticeData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TOGGLE_AUTO_USE_VILLAGER;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_villagerApprenticeData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_villagerApprenticeData == null)
            {
                return -1;
            }

            if (level.GetVillageType() != 0)
            {
                return -2;
            }

            LogicVillagerApprentice apprentice = level.GetVillagerApprenticeManager().GetApprentice(this.m_villagerApprenticeData.GetApprenticeType());

            if (apprentice == null)
            {
                return -4;
            }

            if (apprentice.GetState() == LogicVillagerApprentice.STATE_LOCKED)
            {
                return -5;
            }

            apprentice.SetRecurrentUsage(!apprentice.IsRecurrentUsage());
            return 0;
        }
    }
}
