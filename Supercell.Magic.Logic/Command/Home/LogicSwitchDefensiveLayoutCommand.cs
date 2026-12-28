namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSwitchDefensiveLayoutCommand : LogicCommand
    {
        private int m_layoutId;

        public LogicSwitchDefensiveLayoutCommand()
        {
            // LogicSwitchDefensiveLayoutCommand.
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_layoutId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SWITCH_DEFENSIVE_LAYOUT;
        }

        public override bool IsCapitalDistrictEditModeCommand()
        {
            return true;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSwitchDefensiveLayoutCommand::execute (0x100930D90)
            if (this.m_layoutId < 0 || this.m_layoutId > 3 || this.m_layoutId == 1)
            {
                return -10;
            }

            if (this.m_layoutId == level.GetDefensiveLayout())
            {
                return -9;
            }

            int villageType = level.GetVillageType();

            if (villageType != 1 && level.GetValue1296() == null)
            {
                return -2;
            }

            if (!LogicGamePlayUtil.IsValidLayout(level, villageType, this.m_layoutId, true))
            {
                return -3;
            }

            level.SetDefensiveLayout(this.m_layoutId);
            return 0;
        }
    }
}
