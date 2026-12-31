namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;

    public sealed class LogicClaimHeroProgressionLevelRewardCommand : LogicCommand
    {
        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            var manager = level?.GetPlayerAvatar() != null ? level.GetHeroProgressionManager() : null;
            if (manager == null)
                return -2;
            if (!manager.HasEvent())
                return -3;
            if (manager.GetLevelRewardCount() < 1)
                return -4;
            manager.ClaimLevelReward(level.GetGameMode()?.GetCurrentTime() ?? 0);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_HERO_PROGRESSION_LEVEL_REWARD;
        }
    }
}
