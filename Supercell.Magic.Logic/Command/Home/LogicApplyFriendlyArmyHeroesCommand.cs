namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Sends the heroes of the army for friendly challenges to attack.</summary>
    public sealed class LogicApplyFriendlyArmyHeroesCommand : LogicCommand
    {
        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.APPLY_FRIENDLY_ARMY_HEROES;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicApplyFriendlyArmyHeroesCommand::execute (0x10081DB6C)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            LogicArmyLoadout loadout = level.GetFriendlyArmyLoadout();
            LogicHeroTavernComponent heroTavernComponent = level.GetGameObjectManager().GetHeroTavern()?.GetHeroTavernComponent();
            int slotsCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

            if (heroTavernComponent == null)
            {
                if (slotsCount > 0)
                {
                    return -5;
                }
            }
            else if (slotsCount > heroTavernComponent.GetNumHeroSlots())
            {
                return -6;
            }

            for (int i = 0; i < slotsCount; i++)
            {
                if (!LogicArmySlotType.IsCombatItemAllowed(LogicArmySlotType.HERO, loadout.GetSlotAt(LogicArmySlotType.HERO, i).GetCombatItemData()))
                {
                    return -7;
                }
            }

            level.ApplyFriendlyArmyLoadoutToHeroes();
            return 0;
        }
    }
}
