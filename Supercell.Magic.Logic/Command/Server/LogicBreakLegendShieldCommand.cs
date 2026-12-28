namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The shield of a player of the Legend League ends.</summary>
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
            // v17.360.13 LogicBreakLegendShieldCommand::execute (0x100982BB8)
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

            level.GetGameMode().SetShieldRemainingSeconds(this.m_shieldSeconds);
            level.GetGameMode().SetVillageGuardRemainingSeconds(0);
            level.GetGameMode().SetPersonalBreakRemainingSeconds(0);
            level.GetHome().GetChangeListener().ShieldActivated(this.m_shieldSeconds, 0);
            return 0;
        }
    }
}
