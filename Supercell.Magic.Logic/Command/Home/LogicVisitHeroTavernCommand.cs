namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;

    public sealed class LogicVisitHeroTavernCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.VISIT_HERO_TAVERN;
        }

        public override int Execute(LogicLevel level)
        {
            LogicBuilding heroTavern = level.GetGameObjectManager().GetHeroTavern();

            if (heroTavern == null)
            {
                return -1;
            }

            LogicHeroTavernComponent heroTavernComponent = heroTavern.GetHeroTavernComponent();

            if (heroTavernComponent == null)
            {
                return -2;
            }

            if (heroTavern.IsConstructing() && !heroTavern.IsUpgrading())
            {
                return -3;
            }

            heroTavernComponent.AttemptToUnlockNewHeroes();
            return 0;
        }
    }
}
