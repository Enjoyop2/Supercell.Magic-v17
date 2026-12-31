namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSelectAlchemistResourceSourceCommand : LogicCommand
    {
        private int m_apprenticeType;
        private LogicResourceData m_resourceData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_apprenticeType = stream.ReadVInt();
            this.m_resourceData = (LogicResourceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.RESOURCE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_apprenticeType);
            ByteStreamHelper.WriteDataReference(encoder, this.m_resourceData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_ALCHEMIST_RESOURCE_SOURCE;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_resourceData = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_resourceData == null)
            {
                return -2;
            }

            if (this.m_apprenticeType != 3 && this.m_apprenticeType != 4)
                return -7;

            if (level.GetVillageType() != 0)
            {
                return -3;
            }

            LogicVillagerApprenticeManager manager = level.GetVillagerApprenticeManager();
            if (manager == null)
                return -4;

            LogicAlchemistApprentice apprentice = manager.GetApprentice(this.m_apprenticeType) as LogicAlchemistApprentice;

            if (apprentice == null)
            {
                return -5;
            }

            if (apprentice.GetData().GetMaxSourceResourceBase(this.m_resourceData) == 0)
            {
                return -6;
            }

            apprentice.SetSourceResource(this.m_resourceData);
            apprentice.SetAmountSelected(LogicResourceConversion.GetAmountSelected(apprentice, apprentice.GetTargetResource()));
            return 0;
        }
    }
}
