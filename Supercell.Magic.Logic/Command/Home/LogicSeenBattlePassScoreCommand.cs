using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSeenBattlePassScoreCommand : LogicCommand
	{
		private int i_score;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_score = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_score);
		}

		public override int Execute(LogicLevel level)
		{
			LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

			if (battlePassManager.GetSeason() == null)
			{
				return -1;
			}

			if (i_score < battlePassManager.GetLastSeenScore() || i_score > battlePassManager.GetScore())
			{
				return -2;
			}

			battlePassManager.SetLastSeenScore(i_score);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEEN_BATTLE_PASS_SCORE;
		}
	}
}