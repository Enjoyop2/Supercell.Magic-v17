namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicBreakLegendShieldCommand : LogicServerCommand
    {
        private int m_shieldSeconds;

        public override void Decode(ByteStream stream)
        {
            this.m_shieldSeconds = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt(this.m_shieldSeconds);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BREAK_LEGEND_SHIELD;
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
            {
                return -1;
            }

            if (level.GetGameMode() == null)
            {
                return -2;
            }

            if (level.GetHome() == null)
            {
                return -3;
            }

            if (level.GetHome().GetChangeListener() == null)
            {
                return -4;
            }

            level.GetGameMode().SetLegendShieldRemainingSeconds(0);
            level.GetHome().GetChangeListener().LegendShieldActivated(0);
            return 0;
        }
    }
}
