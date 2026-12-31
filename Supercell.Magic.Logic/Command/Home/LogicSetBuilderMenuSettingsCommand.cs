namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetBuilderMenuSettingsCommand : LogicCommand
    {
        private int m_filters;
        private int m_sorting;
        private int m_menu;
        private int m_villageType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_filters = stream.ReadVInt();
            this.m_sorting = stream.ReadVInt();
            this.m_menu = stream.ReadVInt();
            this.m_villageType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_filters);
            encoder.WriteVInt(this.m_sorting);
            encoder.WriteVInt(this.m_menu);
            encoder.WriteVInt(this.m_villageType);
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1 || level.GetCapitalDistrict() != null)
                return -1;
            if ((uint) this.m_villageType > 1 || (uint) this.m_menu > 3 || this.m_filters < 0 ||
                (uint) this.m_sorting > 11 || (this.m_sorting & 2) != 0)
                return -2;

            return level?.SetBuilderMenuSettings(this.m_villageType, this.m_menu, this.m_filters, this.m_sorting) == false ? -2 : 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_BUILDER_MENU_SETTINGS;
        }
    }
}
