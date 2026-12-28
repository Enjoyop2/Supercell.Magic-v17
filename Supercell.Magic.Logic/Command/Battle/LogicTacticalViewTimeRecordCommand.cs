namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Stores how long the player looked at the base before the attack.</summary>
    public sealed class LogicTacticalViewTimeRecordCommand : LogicCommand
    {
        private int m_tacticalViewTime;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_tacticalViewTime = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_tacticalViewTime);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TACTICAL_VIEW_TIME_RECORD;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicTacticalViewTimeRecordCommand::execute (0x1009330AC)
            if (level == null)
            {
                return -1;
            }

            LogicBattleLog battleLog = level.GetBattleLog();

            if (battleLog == null)
            {
                return -2;
            }

            battleLog.SetTacticalViewTime(this.m_tacticalViewTime);
            level.GetGameListener()?.TacticalViewEnded();
            return 0;
        }
    }
}
