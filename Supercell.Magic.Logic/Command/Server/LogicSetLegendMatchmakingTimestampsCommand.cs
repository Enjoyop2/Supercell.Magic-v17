namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetLegendMatchmakingTimestampsCommand : LogicServerCommand
    {
        private int m_secondsUntilEnd;
        private int m_duration;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_secondsUntilEnd = stream.ReadInt();
            this.m_duration = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_secondsUntilEnd);
            encoder.WriteInt(this.m_duration);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_LEGEND_MATCHMAKING_TIMESTAMPS;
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

            if (level.GetGameMode().GetCurrentTime() == -1)
            {
                return -3;
            }

            level.GetGameMode().SetLegendMatchmakingTimestamps(this.m_secondsUntilEnd, this.m_duration);
            level.UpdateLegendLayouts();
            return 0;
        }
    }
}
