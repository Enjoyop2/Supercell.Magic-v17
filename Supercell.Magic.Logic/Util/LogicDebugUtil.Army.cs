namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static partial class LogicDebugUtil
    {
        public static void AddDebugTroops(LogicLevel level, int townHallLevel, LogicClientAvatar avatar, int mode)
        {
            LogicDebugUtil.AddDebugTroopsWithSeed(level.GetLogicTime().GetTick(), level, townHallLevel, avatar, mode);
            level.GetGameListener().DebugUnitsAdded();
        }

        // The two debug-menu actions always generate a home army, even when another village is displayed.
        private static void AddDebugTroopsWithSeed(int seed, LogicLevel level, int townHallLevel, LogicClientAvatar avatar, int mode)
        {
            LogicRandom random = new LogicRandom(seed);
            int capacity = LogicDebugUtil.GetTotalCharacterMaxHousing(townHallLevel, true);
            LogicBuildingData dark = LogicDataTables.GetBuildingByName("Dark Elixir Barrack", null);
            int darkLevel = dark.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
            int barrackLevel = LogicDataTables.GetBuildingByName("Barrack", null).GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
            int lab = LogicDataTables.GetLaboratoryData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
            LogicDataTable characters = LogicDataTables.GetTable(LogicDataType.CHARACTER);
            LogicArrayList<LogicCharacterData> troops = new LogicArrayList<LogicCharacterData>();
            bool flying = false;
            for (int i = 0; i < characters.GetItemCount(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) characters.GetItemAt(i);
                if (data.GetVillageType() != 0)
                    continue;

                int upgrade = data.GetUpgradeLevelCount() - 1;
                while (upgrade > 0 && data.GetRequiredLaboratoryLevel(upgrade) > lab)
                    upgrade--;
                avatar.SetUnitCount(data, 0);
                avatar.SetUnitUpgradeLevel(data, upgrade);
                if (mode == 2 && data.GetAttackerItemData(upgrade).GetPreferredTargetDamageMod() == 2)
                    continue;

                if (level.GetCalendar().IsProductionEnabled(data) &&
                    data.IsUnlockedForBarrackLevel(data.GetUnitOfType() == dark.GetProducesUnitsOfType() ? darkLevel : barrackLevel))
                {
                    troops.Add(data);
                    flying |= data.IsFlying() && !data.DoesHealing();
                }
            }

            LogicDebugUtil.AddDebugHeroes(avatar);
            int style = random.Rand(3);
            flying &= style == 0;
            int free = capacity;
            for (int i = 0; i < 1000 && free > 0 && troops.Size() > 0; i++)
            {
                LogicCharacterData data = troops[random.Rand(troops.Size())];
                int space = data.GetHousingSpace();
                if (free < space || flying != (data.IsFlying() && !data.DoesHealing()) || style == 1 && space != 1)
                    continue;

                LogicAttackerItemData attack = data.GetAttackerItemData(0);
                int count = capacity / space / 4 + 1;
                if (attack.GetDamage(0) < 0)
                    count = random.Rand(3) + 1;
                else if (attack.GetPreferredTargetData() is LogicBuildingClassData target && target.IsWall())
                    count = random.Rand(8) + 1;

                while (free >= space && count-- > 0)
                {
                    avatar.SetUnitCount(data, avatar.GetUnitCount(data) + 1);
                    free -= space;
                }
            }

            free = 0;
            LogicDataTable buildings = LogicDataTables.GetTable(LogicDataType.BUILDING);
            LogicTownhallLevelData hall = LogicDataTables.GetTownHallLevel(townHallLevel);
            for (int i = 0; i < buildings.GetItemCount(); i++)
            {
                LogicBuildingData data = (LogicBuildingData) buildings.GetItemAt(i);
                int unlocked = hall.GetUnlockedBuildingCount(data);
                if (unlocked > 0 && data.IsForgesSpells())
                    free += unlocked * data.GetAltUnitStorageCapacity(data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
            }

            LogicDataTable spells = LogicDataTables.GetTable(LogicDataType.SPELL);
            int forge = LogicDataTables.GetBuildingByName("Spell Forge", null).GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
            LogicArrayList<LogicSpellData> candidates = new LogicArrayList<LogicSpellData>();
            for (int i = 0; i < spells.GetItemCount(); i++)
            {
                LogicSpellData data = (LogicSpellData) spells.GetItemAt(i);
                if (data.GetVillageType() != 0)
                    continue;

                int upgrade = data.GetUpgradeLevelCount() - 1;
                while (upgrade > 0 && data.GetRequiredLaboratoryLevel(upgrade) > lab)
                    upgrade--;
                avatar.SetUnitCount(data, 0);
                avatar.SetUnitUpgradeLevel(data, upgrade);
                if (data.GetSpellForgeLevel() != -1 && data.GetSpellForgeLevel() <= forge && data.IsProductionEnabled())
                    candidates.Add(data);
            }

            for (int i = 0; i < 1000 && free > 0 && candidates.Size() > 0; i++)
            {
                LogicSpellData data = candidates[random.Rand(candidates.Size())];
                int space = data.GetHousingSpace();
                if (free < space || flying && data.GetJumpBoostMS(0) != 0)
                    continue;

                int count = free / 4 + 1;
                while (free >= space && count-- > 0)
                {
                    avatar.SetUnitCount(data, avatar.GetUnitCount(data) + 1);
                    free -= space;
                }
            }
        }

        private static void AddDebugHeroes(LogicClientAvatar avatar)
        {
            LogicBuilding hall = avatar.GetLevel().GetGameObjectManagerAt(0).GetHeroTavern();
            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                if (hero.GetVillageType() != 0)
                    continue;

                if (hall == null || hall.GetUpgradeLevel() < hero.GetRequiredHeroTavernLevel(0))
                {
                    avatar.SetHeroState(hero, 0);
                    continue;
                }

                avatar.SetHeroState(hero, 3);
                avatar.SetHeroRegenerationSecondsLeft(hero, 0, true);
                avatar.SetUnitUpgradeLevel(hero, hero.GetMaxUpgradeLevelForHeroTavernLevel(hall.GetUpgradeLevel()));
            }
        }
    }
}
