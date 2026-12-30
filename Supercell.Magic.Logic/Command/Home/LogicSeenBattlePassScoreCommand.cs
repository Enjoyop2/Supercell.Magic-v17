using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSeenBattlePassScoreCommand : LogicCommand
	{
		private int m_score;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_score = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_score);
		}

		public override int Execute(LogicLevel level)
		{
			LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

			if (battlePassManager.GetSeason() == null)
			{
				return -1;
			}

			if (m_score < battlePassManager.GetLastSeenScore() || m_score > battlePassManager.GetScore())
			{
				return -2;
			}

			battlePassManager.SetLastSeenScore(m_score);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEEN_BATTLE_PASS_SCORE;
		}
	}
}