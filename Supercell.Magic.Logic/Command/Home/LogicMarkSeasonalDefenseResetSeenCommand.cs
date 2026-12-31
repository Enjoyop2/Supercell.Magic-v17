namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicMarkSeasonalDefenseResetSeenCommand : LogicCommand
    {
        private bool m_seen;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_seen = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_seen);
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetSeasonalDefenseManager() == null)
                return -1;
            if (this.m_seen)
            {
                if (level?.HasSeasonalDefenseReset() != true)
                    return -2;
                level.SetSeasonalDefenseResetSeen();
            }
            else
            {
                if (level?.IsSeasonalDefenseResetSeen() != true)
                    return -3;
                level.ClearSeasonalDefenseResetSeen();
            }
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.MARK_SEASONAL_DEFENSE_RESET_SEEN;
        }
    }
}
