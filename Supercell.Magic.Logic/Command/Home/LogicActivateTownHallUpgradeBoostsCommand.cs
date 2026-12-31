namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Avatar.Change;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicActivateTownHallUpgradeBoostsCommand : LogicCommand
    {
        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ACTIVATE_TOWN_HALL_UPGRADE_BOOSTS;
        }

        public override int Execute(LogicLevel level)
        {
            int boostLevel = level.GetNextTownHallBoostLevel();

            if (level.GetHomeOwnerAvatar().GetTownHallLevel() < boostLevel)
            {
                return -1;
            }

            LogicTownhallLevelData townHallLevel = LogicDataTables.GetTownHallLevel(boostLevel);

            if (townHallLevel == null)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicAvatarChangeListener changeListener = playerAvatar.GetChangeListener();
            int heroBoostSeconds = 3600 * townHallLevel.GetHeroBoostHours();
            int powerBoostSeconds = 3600 * townHallLevel.GetPowerBoostHours();
            int resourceBoostSeconds = 3600 * townHallLevel.GetResourceProductionBoostHours();
            int starBonusBoostSeconds = 3600 * townHallLevel.GetStarBonusBoostHours();

            if (heroBoostSeconds > 0)
            {
                playerAvatar.SetBoosterHp(true);
                playerAvatar.StartHeroPotionTimer(heroBoostSeconds);
                changeListener.TownHallUpgradeBoostActivated("TH_UPGRADE", "HERO_BOOST", heroBoostSeconds, 0);
            }

            if (powerBoostSeconds > 0)
            {
                playerAvatar.SetMaxedOutArmy(true, true);
                playerAvatar.StartMaxArmyTimer(powerBoostSeconds);
                changeListener.TownHallUpgradeBoostActivated("TH_UPGRADE", "POWER_BOOST", powerBoostSeconds, 0);
            }

            if (resourceBoostSeconds > 0)
            {
                LogicArrayList<LogicComponent> components = level.GetGameObjectManagerAt(0).GetComponentManager().GetComponents(LogicComponentType.RESOURCE_PRODUCTION);

                for (int i = 0; i < components.Size(); i++)
                {
                    if (components[i].GetParent() is LogicBuilding building)
                    {
                        building.SetBoostPause(false);
                        building.Boost(resourceBoostSeconds, true);
                        building.GetListener()?.RefreshState();
                    }
                }

                changeListener.TownHallUpgradeBoostActivated("TH_UPGRADE", "RESOURCE_BOOST", resourceBoostSeconds, 0);
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();

            if (starBonusBoostSeconds > 0)
            {
                playerAvatar.StartStarBonusMultiplierTimer(starBonusBoostSeconds);
                playerAvatar.SetStarBonusMultiplier(globals.GetThUpgradeStarBonusBoostMultiplier());
                changeListener.TownHallUpgradeBoostActivated("TH_UPGRADE", "STAR_BONUS_BOOST", starBonusBoostSeconds, 0);
            }

            if (globals.GetTownHallUpgradeEasyAttackCount() >= 1 && playerAvatar.GetVariableById(100) == 0)
            {
                playerAvatar.SetVariableById(100, 2);
                playerAvatar.SetVariableById(99, globals.GetTownHallUpgradeEasyAttackCount());
            }

            level.SetNextTownHallBoostLevel(boostLevel + 1);
            return 0;
        }
    }
}
