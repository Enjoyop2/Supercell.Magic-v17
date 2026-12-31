namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicSetAlchemistResourceAmountCommand : LogicCommand
    {
        private int m_apprenticeType;
        private int m_amount;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_apprenticeType = stream.ReadVInt();
            this.m_amount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_apprenticeType);
            encoder.WriteVInt(this.m_amount);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_ALCHEMIST_RESOURCE_AMOUNT;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_apprenticeType != 3 && this.m_apprenticeType != 4)
                return -4;

            if (level.GetVillageType() != 0)
            {
                return -1;
            }

            LogicVillagerApprenticeManager manager = level.GetVillagerApprenticeManager();
            if (manager == null)
                return -2;

            LogicAlchemistApprentice apprentice = manager.GetApprentice(this.m_apprenticeType) as LogicAlchemistApprentice;

            if (apprentice == null)
            {
                return -3;
            }

            this.m_amount = LogicMath.Clamp(this.m_amount, 0, 100);
            apprentice.SetAmountSelected(this.m_amount);
            return 0;
        }
    }
}
