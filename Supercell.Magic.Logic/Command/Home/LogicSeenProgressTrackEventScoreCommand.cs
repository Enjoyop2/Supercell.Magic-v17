using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSeenProgressTrackEventScoreCommand : LogicCommand
	{
		private int m_score;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_score = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_score);
		}

		public override int Execute(LogicLevel level)
		{
			LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

			if (!progressTrackEventManager.IsEventShopActive())
			{
				return -1;
			}

			if (m_score < progressTrackEventManager.GetLastSeenScore() || m_score > progressTrackEventManager.GetScore())
			{
				return -2;
			}

			progressTrackEventManager.SetLastSeenScore(m_score);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEEN_PROGRESS_TRACK_EVENT_SCORE;
		}
	}
}