namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetBattleFastForwardCommand : LogicCommand
    {
        private int m_battleSpeedMultiplier = 1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_battleSpeedMultiplier = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_battleSpeedMultiplier);
        }

        public override int Execute(LogicLevel level)
        {
            var mode = level.GetGameMode();
            if (level.GetState() == 5)
            {
                if (!mode.IsLiveReplayMode())
                    return 0;
                if (this.m_battleSpeedMultiplier < 1)
                    return -3;
                level.SetBattleSpeedMultiplier(this.m_battleSpeedMultiplier);
                return 0;
            }

            if (mode.HasPendingBattleAction())
                return -4;
            if (level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventBattleFastForward.EVENT_TYPE)
                is not LogicCalendarEventBattleFastForward settings)
                return -1;
            if (level.GetState() != 2)
                return -2;
            if (this.m_battleSpeedMultiplier != 1 && this.m_battleSpeedMultiplier != settings.GetMaxSpeed())
                return -3;
            if (!level.CanFastForwardBattle(settings))
                return -4;

            int tick = level.GetLogicTime().GetTick();
            if (level.m_lastBattleSpeedChangeTick >= 0 && tick - level.m_lastBattleSpeedChangeTick < 60)
                return -5;

            level.SetBattleSpeedMultiplier(this.m_battleSpeedMultiplier);
            level.GetGameListener()?.BattleSpeedChanged(tick, this.m_battleSpeedMultiplier, false);
            level.GetBattleLog()?.BattleSpeedChanged(level.GetElapsedBattleSeconds());
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_BATTLE_FAST_FORWARD;
        }
    }
}
