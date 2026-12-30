using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSeenBattlePassSeasonCommand : LogicCommand
	{
		public override int Execute(LogicLevel level)
		{
			LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

			if (battlePassManager.GetSeason() == null)
			{
				return -1;
			}

			if (battlePassManager.HasSeenSeasonStart())
			{
				return -2;
			}

			battlePassManager.SetSeenSeasonStart(true);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEEN_BATTLE_PASS_SEASON;
		}
	}
}