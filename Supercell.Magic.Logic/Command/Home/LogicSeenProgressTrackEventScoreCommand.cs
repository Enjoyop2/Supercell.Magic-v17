namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicSeenProgressTrackEventScoreCommand : LogicCommand
    {
        private int m_score;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_score = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_score);
        }

        public override int Execute(LogicLevel level)
        {
            LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

            if (!progressTrackEventManager.IsEventShopActive())
            {
                return -1;
            }

            if (this.m_score < progressTrackEventManager.GetLastSeenScore() || this.m_score > progressTrackEventManager.GetScore())
            {
                return -2;
            }

            progressTrackEventManager.SetLastSeenScore(this.m_score);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SEEN_PROGRESS_TRACK_EVENT_SCORE;
        }
    }
}
