namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>Sends the heroes of the active army to attack.</summary>
    public sealed class LogicApplyActiveArmyHeroesCommand : LogicCommand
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
            return LogicCommandType.APPLY_ACTIVE_ARMY_HEROES;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicApplyActiveArmyHeroesCommand::execute (0x10081B9B8)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            LogicArmyLoadout loadout = level.GetActiveArmyLoadout();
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
                LogicHeroData heroData = loadout.GetHeroSlotAt(i).GetHeroData();

                if (!LogicArmySlotType.IsCombatItemAllowed(LogicArmySlotType.HERO, heroData))
                {
                    return -7;
                }

                if (heroData != null && !heroTavernComponent.IsHeroUnlocked(heroData))
                {
                    return -8;
                }
            }

            level.ApplyActiveArmyLoadoutToHeroes(false);
            return 0;
        }
    }
}
