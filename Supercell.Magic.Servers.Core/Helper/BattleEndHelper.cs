namespace Supercell.Magic.Servers.Core.Helper
{
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Mode;

    /// <summary>Ends the battle of a player who left. Nobody answers a pending battle action any more.</summary>
    public static class BattleEndHelper
    {
        public static bool SkipPendingAction(LogicGameMode gameMode)
        {
            if (!gameMode.HasPendingBattleAction())
                return false;

            // The answer of the client when the time runs out.
            var command = new LogicRespondToBattleActionCommand(0, 1);
            command.SetExecuteSubTick(gameMode.GetLevel().GetLogicTime().GetTick());
            gameMode.GetCommandManager().AddCommand(command);
            gameMode.UpdateOneSubTick();
            return true;
        }

        public static void EndBattle(LogicGameMode gameMode, bool byPlayer)
        {
            gameMode.SetBattleOver(byPlayer);
            while (!gameMode.IsBattleOver() && BattleEndHelper.SkipPendingAction(gameMode))
                gameMode.SetBattleOver(byPlayer);
        }
    }
}
