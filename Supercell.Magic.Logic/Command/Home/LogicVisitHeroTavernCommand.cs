namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;

    /// <summary>The player opened the Hero Hall, which unlocks the heroes and attack slots of its level.</summary>
    public sealed class LogicVisitHeroTavernCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.VISIT_HERO_TAVERN;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicVisitHeroTavernCommand::execute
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

            // Not in Game.i64: its own client only offers the visit once the hall stands.
            if (heroTavern.IsConstructing() && !heroTavern.IsUpgrading())
            {
                return -3;
            }

            heroTavernComponent.AttemptToUnlockNewHeroes();
            return 0;
        }
    }
}
