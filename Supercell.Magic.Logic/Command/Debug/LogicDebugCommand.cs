namespace Supercell.Magic.Logic.Command.Debug
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Offer;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicDebugCommand : LogicCommand
    {
        private LogicDebugActionType m_debugAction;
        private int m_globalId;
        private int m_debugInt;
        private long m_int64;
        private string m_debugString;

        private LogicArrayList<int> m_globalIds;
        private LogicArrayList<int> m_intArrayArg2;

        public LogicDebugCommand()
        {
            this.m_debugString = string.Empty;
            this.m_globalIds = new LogicArrayList<int>();
            this.m_intArrayArg2 = new LogicArrayList<int>();
        }

        public LogicDebugCommand(LogicDebugActionType actionType) : this()
        {
            this.m_debugAction = actionType;
        }

        public void SetDebugString(string str)
        {
            this.m_debugString = str;
        }

        private static void ChangeUpgradeLevel(LogicLevel level, LogicClientAvatar player, LogicCombatItemData unit, int upgrade)
        {
            LogicDebugUtil.ChangeUnitUpgradeLevel(level, player, unit, upgrade - player.GetUnitUpgradeLevel(unit));
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            switch (this.m_debugAction)
            {
                case LogicDebugActionType.FAST_FORWARD_1_HOUR:
                    LogicDebugCommand.FastForward(level, playerAvatar, 3600);
                    break;
                case LogicDebugActionType.FAST_FORWARD_24_HOUR:
                    LogicDebugCommand.FastForward(level, playerAvatar, 86400);
                    break;
                case LogicDebugActionType.ADD_UNITS:
                    AddUnits(level, 300, 300, false);
                    break;
                case LogicDebugActionType.ADD_RESOURCES:
                case LogicDebugActionType.ADD_WAR_RESOURCES:
                {
                    bool war = this.m_debugAction == LogicDebugActionType.ADD_WAR_RESOURCES;
                    int diamonds = playerAvatar.GetDiamonds();
                    if (!war && diamonds < 50000)
                    {
                        playerAvatar.SetDiamonds(50000);
                        playerAvatar.GetChangeListener().FreeDiamondsAdded(50000 - diamonds, 3);
                    }

                    LogicDataTable resources = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                    for (int i = 0; i < resources.GetItemCount(); i++)
                    {
                        LogicResourceData data = (LogicResourceData) resources.GetItemAt(i);
                        if (data.IsPremiumCurrency() || data.IsBankedResource() ||
                            data == LogicDataTables.GetSourElixirData() || data == LogicDataTables.GetEventTokenData())
                            continue;

                        if (data == LogicDataTables.GetCapitalResourceData())
                        {
                            playerAvatar.AddCapitalResource(playerAvatar.GetResourceCap(data) / 2);
                            continue;
                        }

                        LogicResourceData reference = data.GetWarResourceReferenceData();
                        if (war != (reference != null))
                            continue;

                        int count;
                        if (war)
                        {
                            bool dark = reference == LogicDataTables.GetDarkElixirData();
                            if (dark && !playerAvatar.IsDarkElixirUnlocked())
                                continue;
                            count = dark ? 10000 : 1500000;
                        }
                        else if (data.IsNormalResource())
                            count = playerAvatar.GetResourceCap(data);
                        else if (data == LogicDataTables.GetMedalsData())
                            count = LogicDataTables.GetGlobals().GetMaxMedals();
                        else if (data == LogicDataTables.GetCapitalRewardData())
                            count = LogicDataTables.GetGlobals().GetCapitalRewardCaps()[LogicGamePlayUtil.GetCapitalEstateLevel(playerAvatar)];
                        else
                            continue;

                        if (count > 0)
                        {
                            playerAvatar.SetResourceCount(data, count);
                            playerAvatar.GetChangeListener().CommodityCountChanged(0, data, playerAvatar.GetResourceCount(data));
                        }
                    }
                    break;
                }
                case LogicDebugActionType.INCREASE_XP_LEVEL:
                {
                    int expLevel = playerAvatar.GetExpLevel();
                    if (expLevel < LogicExperienceLevelData.GetLevelCap())
                    {
                        playerAvatar.SetExpLevel(expLevel + 1);
                        playerAvatar.SetExpPoints(0);
                        playerAvatar.GetChangeListener().ExpLevelGained(-playerAvatar.GetExpPoints());
                    }
                    break;
                }
                case LogicDebugActionType.COMPLETE_TUTORIAL:
                    level.GetMissionManager().DebugCompleteAllTutorials();
                    level.GetGameListener().DebugCompleteAllTutorials();
                    break;
                case LogicDebugActionType.UNLOCK_MAP:
                case LogicDebugActionType.RESET_MAP_PROGRESS:
                {
                    bool unlock = this.m_debugAction == LogicDebugActionType.UNLOCK_MAP;
                    LogicDataTable npcs = LogicDataTables.GetTable(LogicDataType.NPC);
                    for (int i = 0; i < npcs.GetItemCount(); i++)
                    {
                        LogicNpcData npc = (LogicNpcData) npcs.GetItemAt(i);
                        int previous = playerAvatar.GetNpcStars(npc);
                        if (unlock ? previous <= 0 : previous > 0)
                        {
                            int stars = unlock ? 1 : 0;
                            playerAvatar.SetNpcStars(npc, stars);
                            playerAvatar.GetChangeListener().CommodityCountChanged(0, npc, stars);
                        }
                    }
                    level.GetGameListener().MapUnlocked();
                    break;
                }
                case LogicDebugActionType.SHIELD_TO_HALF:
                case LogicDebugActionType.SET_ONE_HOUR_SHIELD:
                {
                    bool setHour = this.m_debugAction == LogicDebugActionType.SET_ONE_HOUR_SHIELD;
                    if (setHour && level.GetState() != 1)
                        break;

                    LogicGameMode mode = level.GetGameMode();
                    int shield = mode.GetShieldRemainingSeconds();
                    int guard = mode.GetVillageGuardRemainingSeconds();
                    if (setHour || shield >= 122)
                    {
                        shield = setHour ? 3600 : shield / 2;
                        mode.SetShieldRemainingSeconds(shield);
                        level.GetHome().GetChangeListener().ShieldActivated(shield, 900);
                        mode.SetPersonalBreakRemainingSeconds(LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds() + shield);
                    }
                    else if ((uint) (shield + 1) <= 2 && guard >= 122)
                    {
                        guard /= 2;
                        mode.SetPersonalBreakRemainingSeconds(mode.GetPersonalBreakRemainingSeconds() - guard);
                        mode.SetVillageGuardRemainingSeconds(guard);
                        level.GetHome().GetChangeListener().ShieldActivated(0, guard);
                    }
                    break;
                }
                case LogicDebugActionType.FAST_FORWARD_1_MIN:
                    LogicDebugCommand.FastForward(level, playerAvatar, 60);
                    break;
                case LogicDebugActionType.INCREASE_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, 5);
                    break;
                case LogicDebugActionType.DECREASE_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, -5);
                    break;
                case LogicDebugActionType.ADD_ALLIANCE_UNITS:
                {
                    if (level.GetState() != 1 || level.GetCapitalDistrict() != null || !playerAvatar.HasAllianceCastle())
                        break;

                    LogicDataTable characters = LogicDataTables.GetTable(LogicDataType.CHARACTER);
                    LogicDataTable spells = LogicDataTables.GetTable(LogicDataType.SPELL);
                    for (int i = 0; i < characters.GetItemCount(); i++)
                    {
                        LogicCharacterData data = (LogicCharacterData) characters.GetItemAt(i);
                        for (int j = 0; j < data.GetUpgradeLevelCount(); j++)
                        {
                            int count = playerAvatar.GetAllianceUnitCount(data, j);
                            if (count < 1)
                                continue;

                            playerAvatar.SetAllianceUnitCount(data, j, 0);
                            for (int k = 0; k < count; k++)
                                playerAvatar.GetChangeListener().AllianceUnitRemoved(data, j);
                        }
                    }
                    playerAvatar.RefreshBattleAllianceUnits();

                    LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
                    int capacity = playerAvatar.GetAllianceCastleFreeCapacity();
                    int free = capacity;
                    for (int i = 0; i < 10 && free > 0; i++)
                    {
                        LogicCharacterData data = (LogicCharacterData) characters.GetItemAt(random.Rand(characters.GetItemCount()));
                        int space = data.GetHousingSpace();
                        if (!level.GetCalendar().IsProductionEnabled(data) || data.IsDonationDisabled() || space > free || space <= 0 ||
                            data.GetVillageType() != 0 || data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                            continue;

                        LogicAttackerItemData attack = data.GetAttackerItemData(0);
                        if (attack.GetPreferredTargetData() is LogicBuildingClassData target && target.IsWall() ||
                            attack.GetDamage(0) < 0 || data.DisallowDonation(0, playerAvatar.GetAllianceCastleLevel()))
                            continue;

                        int min = data.GetMinDonationLevel();
                        int upgrade = LogicMath.Min(min + (data.GetUpgradeLevelCount() - min) / 2, data.GetMaxDonationLevel(playerAvatar.GetAllianceCastleLevel()));
                        int count = capacity / space / 3 + 1;
                        for (int j = 0; j < count && free >= space; j++)
                        {
                            playerAvatar.SetAllianceUnitCount(data, upgrade, playerAvatar.GetAllianceUnitCount(data, upgrade) + 1);
                            playerAvatar.GetChangeListener().AllianceUnitAdded(data, upgrade);
                            free -= space;
                        }
                    }

                    free = playerAvatar.GetAllianceCastleFreeSpellCapacity();
                    for (int i = 0; i < 10 && free > 0; i++)
                    {
                        LogicSpellData spell = (LogicSpellData) spells.GetItemAt(random.Rand(spells.GetItemCount()));
                        if (spell.GetHousingSpace() <= free && spell.GetVillageType() == 0 && !spell.IsDonationDisabled() &&
                            spell.IsProductionEnabled() && level.GetCalendar().IsProductionEnabled(spell))
                        {
                            int upgrade = spell.GetUpgradeLevelCount() / 2;
                            playerAvatar.SetAllianceUnitCount(spell, upgrade, playerAvatar.GetAllianceUnitCount(spell, upgrade) + 1);
                            playerAvatar.GetChangeListener().AllianceUnitAdded(spell, upgrade);
                            free -= spell.GetHousingSpace();
                        }
                    }

                    playerAvatar.RefreshBattleAllianceUnits();
                    level.GetComponentManager().AddAvatarAllianceUnitsToCastle();
                    break;
                }
                case LogicDebugActionType.INCREASE_HERO_LEVELS:
                case LogicDebugActionType.RESET_HERO_LEVELS:
                case LogicDebugActionType.SET_MAX_HERO_LEVELS:
                {
                    if (level.GetState() != 1)
                        break;

                    LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
                    for (int i = 0; i < heroes.GetItemCount(); i++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                        if (playerAvatar.GetHeroState(hero) == 0)
                            continue;

                        switch (this.m_debugAction)
                        {
                            case LogicDebugActionType.INCREASE_HERO_LEVELS:
                                LogicDebugUtil.ChangeHeroUpgradeLevel(level, playerAvatar, hero, 1);
                                break;
                            case LogicDebugActionType.RESET_HERO_LEVELS:
                                LogicDebugUtil.ChangeHeroUpgradeLevel(level, playerAvatar, hero, -199);
                                break;
                            case LogicDebugActionType.SET_MAX_HERO_LEVELS:
                                LogicDebugUtil.ChangeHeroUpgradeLevel(level, playerAvatar, hero, 199);
                                break;
                        }
                    }
                    if (this.m_debugAction == LogicDebugActionType.SET_MAX_HERO_LEVELS)
                        level.GetUpgradeTaskManager().RefreshProgress(null);
                    break;
                }
                case LogicDebugActionType.REMOVE_RESOURCES:
                case LogicDebugActionType.REMOVE_WAR_RESOURCES:
                {
                    bool war = this.m_debugAction == LogicDebugActionType.REMOVE_WAR_RESOURCES;
                    if (!war)
                    {
                        int diamonds = playerAvatar.GetDiamonds();
                        playerAvatar.SetDiamonds(0);
                        playerAvatar.GetChangeListener().FreeDiamondsAdded(-diamonds, 3);
                    }

                    LogicDataTable resources = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                    for (int i = 0; i < resources.GetItemCount(); i++)
                    {
                        LogicResourceData data = (LogicResourceData) resources.GetItemAt(i);
                        if (data == LogicDataTables.GetCapitalResourceData())
                        {
                            playerAvatar.UseCapitalResource(playerAvatar.GetCapitalResources());
                        }
                        else if (!data.IsPremiumCurrency() && war == (data.GetWarResourceReferenceData() != null))
                        {
                            playerAvatar.SetResourceCount(data, 0);
                            playerAvatar.GetChangeListener().CommodityCountChanged(0, data, playerAvatar.GetResourceCount(data));
                        }
                    }
                    break;
                }
                case LogicDebugActionType.ADD_TROOPS_1:
                case LogicDebugActionType.ADD_TROOPS_3:
                case LogicDebugActionType.ADD_TROOPS_2:
                case LogicDebugActionType.ADD_TROOPS_4:
                {
                    if (level.GetVillageType() == 1)
                        AddUnits(level, 300, 300, false);
                    else
                        AddTroopsHelper(level, this.m_debugAction switch
                        {
                            LogicDebugActionType.ADD_TROOPS_1 => 1,
                            LogicDebugActionType.ADD_TROOPS_3 => 3,
                            LogicDebugActionType.ADD_TROOPS_2 => 2,
                            _ => 4
                        });
                    break;
                }
                case LogicDebugActionType.DEPLOY_ALL_TROOPS:
                    if (level.GetVisitorAvatar() == null)
                        break;
                    if (level.GetCapitalDistrict() != null)
                        LogicDebugCommand.LoadTestDeployClanCapitalUnits(level);
                    else if (level.GetVillageType() == 1)
                        LogicDebugCommand.LoadTestDeployBuilderBaseUnits(level);
                    else
                        LogicDebugCommand.LoadTestDeployUnits(level);
                    break;
                case LogicDebugActionType.DEPLOY_CONTROLLABLE_HERO:
                    LogicDebugCommand.LoadTestDeployControllableHero(level);
                    break;
                case LogicDebugActionType.MOVE_CONTROLLABLE_HERO:
                    LogicDebugCommand.LoadTestMoveControllableHero(level);
                    break;
                case LogicDebugActionType.ADD_100_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, 100);
                    break;
                case LogicDebugActionType.REMOVE_100_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, -100);
                    break;
                case LogicDebugActionType.UPGRADE_TO_MAX_FOR_TH:
                    LogicDebugCommand.MaxUpgradeLevelsForTH(level);
                    break;
                case LogicDebugActionType.REMOVE_UNITS:
                    RemoveUnits(level);
                    break;
                case LogicDebugActionType.DISARM_TRAPS:
                {
                    LogicArrayList<LogicGameObject> traps = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.TRAP);
                    for (int i = 0; i < traps.Size(); i++)
                    {
                        LogicTrap trap = (LogicTrap) traps[i];
                        if (trap.IsConstructing())
                            trap.FinishConstruction(true);

                        if (!trap.IsDisarmed())
                        {
                            trap.Disarm();
                            trap.GetListener()?.RefreshState();
                        }
                    }
                    break;
                }
                case LogicDebugActionType.REMOVE_OBSTACLES:
                {
                    LogicGameObjectManager manager = level.GetGameObjectManager();
                    LogicArrayList<LogicGameObject> obstacles = manager.GetGameObjects(LogicGameObjectType.OBSTACLE);
                    for (int i = obstacles.Size() - 1; i >= 0; i--)
                    {
                        if (obstacles[i] is LogicObstacle obstacle && !obstacle.IsShoveled())
                            manager.RemoveGameObject(obstacle);
                    }
                    break;
                }
                case LogicDebugActionType.FILL_WAR_RESOURCES:
                {
                    LogicDataTable resources = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                    for (int i = 0; i < resources.GetItemCount(); i++)
                    {
                        LogicResourceData data = (LogicResourceData) resources.GetItemAt(i);
                        if (data.GetWarResourceReferenceData() == null)
                            continue;

                        int count = data.GetName() == "WarDarkElixir" ? 1000 : 1000000;
                        playerAvatar.SetResourceCount(data, count);
                        playerAvatar.GetChangeListener().CommodityCountChanged(0, data, playerAvatar.GetResourceCount(data));
                    }
                    break;
                }
                case LogicDebugActionType.COLLECT_WAR_RESOURCES:
                {
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        LogicBuilding building = (LogicBuilding) buildings[i];

                        if (building.GetBuildingData() == LogicDataTables.GetAllianceCastleData())
                        {
                            building.GetWarResourceStorageComponent().CollectResources();
                        }
                    }

                    break;
                }
                case LogicDebugActionType.SET_RANDOM_TROPHIES:
                    if (level.GetVillageType() == 0)
                    {
                        LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());

                        int prevScore = playerAvatar.GetScore();
                        int score = random.Rand(1000) + 2000;

                        playerAvatar.SetScore(score);
                        playerAvatar.GetChangeListener()
                                    .ScoreChanged(playerAvatar.GetAllianceId(), score - prevScore, 0, true, playerAvatar.GetLeagueTier(), 0, 0, false, level.GetState());
                    }
                    break;
                case LogicDebugActionType.COMPLETE_WAR_TUTORIAL:
                    level.GetMissionManager().DebugCompleteTutorialsUntilFirstWithType(5);
                    break;
                case LogicDebugActionType.RESET_WAR_TUTORIAL:
                case LogicDebugActionType.RESET_WAR_LEAGUE_TUTORIAL:
                    level.GetMissionManager().DebugResetTutorials(this.m_debugAction == LogicDebugActionType.RESET_WAR_TUTORIAL ? 1 : 4);
                    level.GetGameListener()?.DebugResetWarTutorial();
                    break;
                case LogicDebugActionType.ADD_UNIT:
                    AddUnits(level, 1, 0, true);
                    break;
                case LogicDebugActionType.SET_MAX_UNIT_SPELL_LEVELS:
                    SetUnitLevels(level, true);
                    if (level.GetVillageType() == 1)
                        level.GetGameObjectManagerAt(1).RefreshArmyCampSize();
                    level.GetUpgradeTaskManager().RefreshProgress(null);
                    break;
                case LogicDebugActionType.REMOVE_ALL_AMMO:
                {
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        LogicCombatComponent combat = buildings[i].GetCombatComponent(false);
                        if (combat != null && combat.UsesAmmo())
                        {
                            combat.UnLoadAmmo();
                            buildings[i].GetListener()?.RefreshState();
                        }
                    }
                    break;
                }
                case LogicDebugActionType.RESET_ALL_LAYOUTS:
                {
                    level.SetWarBase(false);
                    level.SetActiveLayout(0, 0);
                    level.SetActiveLayout(0, 1);
                    level.SetActiveWarLayout(0);

                    LogicArrayList<LogicComponent> layouts = level.GetComponentManager().GetComponents(LogicComponentType.LAYOUT);
                    for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                    {
                        for (int j = 0; j < layouts.Size(); j++)
                        {
                            LogicLayoutComponent layout = (LogicLayoutComponent) layouts[j];
                            if (i != 0)
                                layout.SetPositionLayout(i, -1, -1, 0);
                            layout.SetEditModePositionLayout(i, -1, -1, 0);
                        }

                        level.SetLayoutState(i, level.GetVillageType(), 0);
                    }
                    break;
                }
                case LogicDebugActionType.LOCK_CLAN_CASTLE:
                    if (!level.GetHomeOwnerAvatar().IsInAlliance())
                        level.GetGameObjectManagerAt(0).GetAllianceCastle()?.Lock();
                    break;
                case LogicDebugActionType.ADD_RANDOM_UNITS:
                case LogicDebugActionType.ADD_RANDOM_UNITS_NO_GOBLINS:
                    // Test the full seed before truncating it.
                    if (this.m_debugAction == LogicDebugActionType.ADD_RANDOM_UNITS_NO_GOBLINS && this.m_int64 > 0)
                    {
                        LogicDebugUtil.AddDebugTroopsWithSeed((int) this.m_int64, level, playerAvatar.GetTownHallLevel(), playerAvatar, 2);
                        level.GetGameListener().DebugUnitsAdded();
                    }
                    else
                    {
                        LogicDebugUtil.AddDebugTroops(level, playerAvatar.GetTownHallLevel(), playerAvatar,
                            this.m_debugAction == LogicDebugActionType.ADD_RANDOM_UNITS ? 0 : 2);
                    }
                    break;
                case LogicDebugActionType.RANDOM_RESOURCES_TROPHY_XP:
                {
                    LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
                    int previous = playerAvatar.GetDiamonds();
                    int diamonds = random.Rand(400) + 100;
                    playerAvatar.SetDiamonds(diamonds);
                    if (diamonds > previous)
                        playerAvatar.GetChangeListener().FreeDiamondsAdded(diamonds - previous, 3);

                    LogicDataTable resources = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                    for (int i = 0; i < resources.GetItemCount(); i++)
                    {
                        LogicResourceData data = (LogicResourceData) resources.GetItemAt(i);
                        if (data.IsPremiumCurrency() || data.IsUncapped() ||
                            data == LogicDataTables.GetDarkElixirData() && !playerAvatar.IsDarkElixirUnlocked())
                            continue;

                        int count = random.Rand(playerAvatar.GetResourceCap(data));
                        // Capital gold still consumes a draw and triggers the callback.
                        if (data != LogicDataTables.GetCapitalResourceData())
                            playerAvatar.SetResourceCount(data, count);
                        playerAvatar.GetChangeListener().CommodityCountChanged(0, data, playerAvatar.GetResourceCount(data));
                    }
                    break;
                }
                case LogicDebugActionType.LOAD_LEVEL:
                    if (!string.IsNullOrEmpty(this.m_debugString))
                        LogicDebugUtil.LoadDebugJSON(level, this.m_debugString);
                    break;
                case LogicDebugActionType.UPGRADE_BUILDING:
                    LogicDebugUtil.SetBuildingUpgradeLevel(level, this.m_globalId, this.m_debugInt, level.GetVillageType());
                    break;
                case LogicDebugActionType.UPGRADE_BUILDINGS:
                    for (int i = 0, count = LogicMath.Min(this.m_globalIds.Size(), this.m_intArrayArg2.Size()); i < count; i++)
                        LogicDebugUtil.SetBuildingUpgradeLevel(level, this.m_globalIds[i], this.m_intArrayArg2[i], level.GetVillageType());
                    break;
                case LogicDebugActionType.ADD_1000_CLAN_XP:
                    playerAvatar.GetChangeListener().AllianceXpGained(1000);
                    break;
                case LogicDebugActionType.RESET_ALL_TUTORIALS:
                    level.GetMissionManager().DebugResetAllTutorials();
                    break;
                case LogicDebugActionType.COMPLETE_MISSION:
                    break;
                case LogicDebugActionType.ADD_1000_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, 1000);
                    break;
                case LogicDebugActionType.REMOVE_1000_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, -1000);
                    break;
                case LogicDebugActionType.CAUSE_DAMAGE:
                {
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
                    for (int i = 0; i < buildings.Size(); i++)
                        buildings[i]?.GetHitpointComponent()?.CauseDamage(1, 0, null);
                    break;
                }
                case LogicDebugActionType.ADD_PRESET_TROOPS:
                    LogicDebugUtil.AddDebugTroopsPreset(level, playerAvatar.GetTownHallLevel(), playerAvatar);
                    break;
                case LogicDebugActionType.TOGGLE_INVULNERABILITY:
                    level.SetInvulnerable(!level.IsInvulnerable());
                    break;
                case LogicDebugActionType.ADD_GEMS:
                {
                    int diamonds = playerAvatar.GetDiamonds();
                    if (diamonds < 50000)
                    {
                        playerAvatar.SetDiamonds(50000);
                        playerAvatar.GetChangeListener().FreeDiamondsAdded(50000 - diamonds, 3);
                    }

                    break;
                }
                case LogicDebugActionType.PAUSE_ALL_BOOSTS:
                {
                    for (int village = 0; village < 2; village++)
                    {
                        LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManagerAt(village).GetGameObjects(LogicGameObjectType.BUILDING);
                        for (int i = 0; i < buildings.Size(); i++)
                        {
                            if (buildings[i] is LogicBuilding building && building.AllowBoostPausing() && building.GetRemainingBoostTime() > 0)
                                building.SetBoostPause(true);
                        }

                        for (int i = 0; i < buildings.Size(); i++)
                            buildings[i]?.GetListener()?.RefreshState();
                    }

                    playerAvatar?.PauseMaxArmyTimer();
                    playerAvatar?.PauseHeroPotionTimer();
                    break;
                }
                case LogicDebugActionType.START_OFFER_PURCHASE:
                    LogicDebugCommand.LoadTestStartOfferPurchase(level);
                    break;
                case LogicDebugActionType.TRAVEL:
                {
                    LogicVillageObject shipyard = level.GetGameObjectManagerAt(0).GetShipyard();
                    if (shipyard != null && shipyard.GetUpgradeLevel() == 0)
                    {
                        shipyard.StartUpgrading(false);
                        shipyard.FinishConstruction(false, false);
                    }

                    LogicSetCurrentVillageCommand command = new LogicSetCurrentVillageCommand(level.GetVillageType() == 0 ? 1 : 0);
                    command.ChangeVillage(level, true);
                    command.Destruct();
                    break;
                }
                case LogicDebugActionType.TOGGLE_RED:
                {
                    int badges = playerAvatar.GetNumberOfRedPackageBadges();
                    playerAvatar.SetRedPackageState(badges == 3 ? 0 : badges <= 0 ? 19 : badges > 4 ? 31 : 23);
                    level.GetGameListener()?.RefreshRedState();
                    break;
                }
                case LogicDebugActionType.COMPLETE_HOME_TUTORIALS:
                    level.GetMissionManager().DebugCompleteTutorial(0);
                    level.GetGameListener()?.DebugCompleteAllTutorials();
                    break;
                case LogicDebugActionType.UNLOCK_SHIPYARD:
                {
                    LogicVillageObject shipyard = level.GetGameObjectManagerAt(0).GetShipyard();
                    if (shipyard == null)
                        return -31;
                    if (shipyard.GetUpgradeLevel() > 0)
                        return -33;
                    shipyard.StartUpgrading(false);
                    if (!shipyard.SpeedUpCostruction())
                        return -32;
                    goto case LogicDebugActionType.COMPLETE_TUTORIAL;
                }
                case LogicDebugActionType.GIVE_REENGAGEMENT_LOOT_FOR_30_DAYS:
                    level.GiveReengagementLoot(30 * 86400);
                    break;
                case LogicDebugActionType.ADD_FREE_UNITS:
                    MaxFreeUnits(level, playerAvatar);
                    break;
                case LogicDebugActionType.RANDOM_ALLIANCE_EXP_LEVEL:
                {
                    int allianceLevel = level.GetLogicTime().GetTotalMS() % 25;
                    playerAvatar.SetAllianceExpLevel(allianceLevel);
                    level.GetGameListener()?.AllianceExpEarned(0, 0, allianceLevel, true);
                    break;
                }
                case LogicDebugActionType.MAX_MAGIC_ITEMS:
                case LogicDebugActionType.ADD_MAGIC_ITEMS:
                case LogicDebugActionType.REMOVE_MAGIC_ITEMS:
                {
                    LogicDataTable boosters = LogicDataTables.GetTable(LogicDataType.BOOSTER);
                    for (int i = 0; i < boosters.GetItemCount(); i++)
                    {
                        LogicBoosterData booster = (LogicBoosterData) boosters.GetItemAt(i);
                        int previous = playerAvatar.GetBoosterCount(booster);
                        int max = booster.GetMaxItems();
                        int next = this.m_debugAction switch
                        {
                            LogicDebugActionType.ADD_MAGIC_ITEMS => previous + max,
                            LogicDebugActionType.MAX_MAGIC_ITEMS => max,
                            _ => 0
                        };

                        playerAvatar.SetBoosterCount(booster, next);
                        var listener = playerAvatar.GetChangeListener();
                        listener.CommodityCountChanged(0, booster, playerAvatar.GetBoosterCount(booster));
                        if (this.m_debugAction == LogicDebugActionType.REMOVE_MAGIC_ITEMS)
                            listener.BoosterUsed(booster, 4, 0, 0, previous, 0, level.GetVillageType());
                        else
                            listener.BoosterAdded(booster, 3, next - previous, max, null, 0);
                    }
                    break;
                }
                case LogicDebugActionType.ADD_CLAN_GAMES_PROGRESS:
                case LogicDebugActionType.ALMOST_FINISH_CLAN_GAMES_TASK:
                case LogicDebugActionType.FINISH_CLAN_GAMES_TASK:
                {
                    LogicTask task = playerAvatar.GetAllianceGamesTask();
                    LogicTaskProgress progress = playerAvatar.GetAllianceGamesTaskProgress();
                    if (task != null && progress != null)
                    {
                        int target = task.GetQuantity();
                        if (this.m_debugAction == LogicDebugActionType.ADD_CLAN_GAMES_PROGRESS)
                            target = LogicMath.Min(target, progress.GetProgress() + 1);
                        else if (this.m_debugAction == LogicDebugActionType.ALMOST_FINISH_CLAN_GAMES_TASK)
                            target--;

                        progress.SetProgress(target);
                        playerAvatar.GetChangeListener().AllianceGamesTaskChanged(task, target, -1);
                    }

                    break;
                }
                case LogicDebugActionType.ADD_SIEGE_MACHINE:
                {
                    if (level.GetState() != 1 || level.GetCapitalDistrict() != null || !playerAvatar.HasAllianceCastle())
                        break;
                    for (int i = 0; i < playerAvatar.GetAllianceCastleUsedSiegeMachineCapacity(); i++)
                    {
                        LogicUnitSlot slot = playerAvatar.GetAllianceSiegeUnitData(i);
                        if (slot != null)
                        {
                            LogicCombatItemData machine = (LogicCombatItemData) slot.GetData();
                            playerAvatar.SetAllianceUnitCount(machine, slot.GetLevel(), 0);
                            playerAvatar.GetChangeListener().AllianceUnitRemoved(machine, slot.GetLevel());
                        }
                    }

                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER);
                    LogicArrayList<LogicCharacterData> machines = new LogicArrayList<LogicCharacterData>();
                    int free = playerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicCharacterData unit = (LogicCharacterData) table.GetItemAt(i);
                        if (unit.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE && unit.GetHousingSpace() <= free)
                            machines.Add(unit);
                    }

                    if (machines.Size() > 0)
                    {
                        LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
                        LogicCharacterData machine = machines[random.Rand(machines.Size())];
                        int upgrade = random.Rand(machine.GetUpgradeLevelCount());
                        playerAvatar.SetAllianceUnitCount(machine, upgrade, 1);
                        playerAvatar.RefreshBattleAllianceUnits();
                        playerAvatar.GetChangeListener().AllianceUnitAdded(machine, upgrade);
                        level.GetComponentManager().AddAvatarAllianceUnitsToCastle();
                    }
                    break;
                }
                case LogicDebugActionType.RESET_LAST_NEWS_STORY_SEEN:
                    level.SetLastNewsStorySeen(0);
                    break;
                case LogicDebugActionType.FAST_FORWARD_WAR:
                    level.GetGameListener()?.FastForwardWar();
                    break;
                case LogicDebugActionType.START_CALENDAR_EVENTS:
                {
                    int now = level.GetGameMode().GetCurrentTime();
                    LogicArrayList<LogicCalendarEvent> events = level.GetCalendar().GetCalendarEvents();
                    for (int i = 0; i < events.Size(); i++)
                    {
                        LogicCalendarEvent entry = events[i];
                        int duration = entry.GetEndTime() - entry.GetStartTime();
                        entry.SetStartTime(now);
                        entry.SetEndTime(now + duration);
                        if (entry.GetVisibleTime() != 0 && entry.GetVisibleTime() > now)
                            entry.SetVisibleTime(now);
                        if (entry.GetVisibleEndTime() != 0 && entry.GetVisibleEndTime() < entry.GetEndTime())
                            entry.SetVisibleEndTime(entry.GetEndTime());
                        entry.TimesChanged();
                    }

                    break;
                }
                case LogicDebugActionType.RESET_UNIT_SPELL_LEVELS:
                    SetUnitLevels(level, false);
                    break;
                case LogicDebugActionType.INCREASE_WAR_LEAGUE_LEVEL:
                case LogicDebugActionType.DECREASE_WAR_LEAGUE_LEVEL:
                    if (playerAvatar.IsInAlliance())
                        level.GetGameListener()?.WarLeagueTypeChanged(playerAvatar.GetAllianceId(), this.m_debugAction == LogicDebugActionType.INCREASE_WAR_LEAGUE_LEVEL ? 1 : -1);
                    break;
                case LogicDebugActionType.ADD_MEDALS:
                    playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetMedalsData(), 5000);
                    break;
                case LogicDebugActionType.ADD_CHALLENGE_POINTS:
                    if (level.GetBattlePassManager().GetSeason() != null)
                        level.GetBattlePassManager().AddScore(100);
                    break;
                case LogicDebugActionType.MAX_PASS_PERKS:
                case LogicDebugActionType.REMOVE_PASS_PERKS:
                {
                    LogicArrayList<LogicVariableData> perks = LogicVariableData.GetAllPassPerkData();
                    for (int i = 0; i < perks.Size(); i++)
                        playerAvatar.SetVariable(perks[i], this.m_debugAction == LogicDebugActionType.MAX_PASS_PERKS ? perks[i].GetMaxValue() : 0);
                    break;
                }
                case LogicDebugActionType.MAX_CHALLENGE_POINTS:
                {
                    LogicBattlePassManager pass = level.GetBattlePassManager();
                    LogicArrayList<int> tiers = pass.GetSeason()?.GetTierScores();
                    if (tiers != null && tiers.Size() > 0)
                        pass.AddScore(tiers[tiers.Size() - 1] - pass.GetScore());
                    break;
                }
                case LogicDebugActionType.GIVE_ALL_SKINS:
                {
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SKIN);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicSkinData skin = (LogicSkinData) table.GetItemAt(i);
                        if (!skin.IsDefaultSkin())
                            level.AddSkin(skin);
                    }

                    level.GetOfferManager().RefreshStatus();
                    break;
                }
                case LogicDebugActionType.REMOVE_ALL_SKINS:
                    level.ClearSkins();
                    playerAvatar.ClearSkins();
                    level.GetOfferManager().RefreshStatus();
                    break;
                case LogicDebugActionType.RESET_INFO_TUTORIALS:
                    level.GetMissionManager().DebugResetTutorials(3);
                    break;
                case LogicDebugActionType.SPAWN_LEGACY_LOOT_CART:
                {
                    LogicGameObjectManager home = level.GetGameObjectManagerAt(0);
                    if (level.GetCapitalDistrict() != null)
                        break;

                    LogicObstacleData cart = LogicDataTables.GetObstacleByName("LegacyLootCart", null);
                    if (cart != null && home.CreateSpecialObstacle(cart, true))
                    {
                        LogicArrayList<LogicGameObject> obstacles = home.GetGameObjects(LogicGameObjectType.OBSTACLE);
                        for (int i = 0; i < obstacles.Size(); i++)
                        {
                            if (obstacles[i].GetData() == cart)
                                obstacles[i].GetSafeResourceStorageComponent()?.SetCount(1, 10000);
                        }
                    }

                    break;
                }
                case LogicDebugActionType.MAX_CLAN_GAMES:
                {
                    LogicAllianceGamesManager games = level.GetAllianceGamesManager();
                    if (games.GetCurrentAllianceGames()?.GetId() == games.GetLastParticipatedGamesId() && games.GetJoinedAllianceId() != null)
                    {
                        games.m_lastId = -1;
                        games.SetPersonalScore(games.GetPersonalMaxScore());
                        LogicArrayList<int> thresholds = games.GetRewardThresholdScoreTargets();
                        if (thresholds.Size() > 0)
                            games.SetAllianceScore(thresholds[thresholds.Size() - 1]);
                    }

                    break;
                }
                case LogicDebugActionType.MOVE_DECORATIONS_TO_LEGACY_STORAGE:
                    level.MoveAllDecosToLegacyStorage();
                    break;
                case LogicDebugActionType.ENABLE_ALL_SUPER_TROOPS:
                {
                    LogicSuperLicencesManager manager = level.GetSuperLicencesManager();
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicSuperLicenceData licence = (LogicSuperLicenceData) table.GetItemAt(i);
                        if (!manager.HasActiveLicence(licence) && manager.MeetsLicenceUnlockRestriction(licence) && licence.IsEnabled(level.GetCalendar()))
                            manager.AddLicence(licence);
                    }

                    break;
                }
                case LogicDebugActionType.CANCEL_ALL_SUPER_TROOPS:
                    level.GetSuperLicencesManager().RemoveAllLicences();
                    break;
                case LogicDebugActionType.GIVE_ALL_SCENERIES:
                {
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.VILLAGE_BACKGROUND);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicVillageBackgroundData scenery = (LogicVillageBackgroundData) table.GetItemAt(i);
                        if (!scenery.IsDefaultBackground() && scenery.GetHomeType() != LogicVillageBackgroundData.HOME_TYPE_NPC &&
                            !scenery.IsFreeBackground() && (!scenery.IsEnableByCalendar() || level.HasSceneryEvent(scenery)))
                            level.AddVillageBackground(scenery);
                    }

                    level.GetOfferManager().RefreshStatus();
                    break;
                }
                case LogicDebugActionType.REMOVE_ALL_SCENERIES:
                {
                    level.ClearVillageBackgrounds();
                    level.GetOfferManager().RefreshStatus();
                    int homeType = level.GetVillageType() == 0 ? LogicVillageBackgroundData.HOME_TYPE_HOME : LogicVillageBackgroundData.HOME_TYPE_BUILDER_BASE;
                    level.GetGameListener()?.OnVillageBackgroundChanged(null, homeType, 0);
                    level.GetGameListener()?.OnVillageBackgroundChanged(null, homeType, 1);
                    break;
                }
                case LogicDebugActionType.FINISH_REENGAGEMENT:
                    level.GetReengagementManager().CancelReengagement();
                    level.GetMissionManager().DebugCompleteTutorial(5);
                    break;
                case LogicDebugActionType.START_REENGAGEMENT_90_DAYS:
                case LogicDebugActionType.START_REENGAGEMENT_365_DAYS:
                    level.GetReengagementManager().ForceActivateFlow(this.m_debugAction == LogicDebugActionType.START_REENGAGEMENT_365_DAYS);
                    break;
                case LogicDebugActionType.DESTROY_ALL_BUILDINGS:
                    if (level.IsInCombatState() && level.GetBattleLog()?.GetBattleStarted() == true)
                    {
                        LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
                        for (int i = 0; i < buildings.Size(); i++)
                        {
                            LogicHitpointComponent hp = buildings[i].GetHitpointComponent();
                            hp?.CauseDamage(hp.GetMaxHitpoints(), -1, null);
                        }
                    }
                    break;
                case LogicDebugActionType.REMOVE_ALL_BOOSTS:
                {
                    if (level.GetState() != 1)
                        return -1;

                    LogicGameObjectManager home = level.GetGameObjectManagerAt(0);
                    LogicArrayList<LogicGameObject> buildings = home.GetGameObjects(LogicGameObjectType.BUILDING);
                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        if (buildings[i] is LogicBuilding building && building.GetRemainingBoostTime() > 0)
                        {
                            building.DestructBoost();
                            if (building.GetBuildingData().IsClockTower())
                                level.GetGameListener()?.ClockTowerBoostStateChanged();
                            building.GetListener()?.RefreshState();
                        }
                    }

                    int now = level.GetGameMode().GetCurrentTime();
                    if (playerAvatar.GetMaxedOutArmy())
                        playerAvatar.FastForwardMaxArmyTimerSeconds(2 * playerAvatar.GetMaxArmyRemainingSeconds(), now);
                    if (playerAvatar.GetBoosterHp())
                        playerAvatar.FastForwardHeroPotionTimerSeconds(2 * playerAvatar.GetHeroPotionRemainingSeconds(), now);
                    if (playerAvatar.GetStarBonusMultiplier() > 0)
                        playerAvatar.FastForwardStarBonusMultiplierTimerSeconds(2 * playerAvatar.GetStarBonusMultiplierSeconds(), now);
                    break;
                }
                case LogicDebugActionType.SET_LAST_PLAYED_34_DAYS_AGO:
                case LogicDebugActionType.SET_LAST_PLAYED_35_DAYS_AGO:
                case LogicDebugActionType.SET_LAST_PLAYED_90_DAYS_AGO:
                case LogicDebugActionType.SET_LAST_PLAYED_91_DAYS_AGO:
                case LogicDebugActionType.SET_LAST_PLAYED_365_DAYS_AGO:
                case LogicDebugActionType.SET_LAST_PLAYED_500_DAYS_AGO:
                {
                    int days = this.m_debugAction switch
                    {
                        LogicDebugActionType.SET_LAST_PLAYED_34_DAYS_AGO => 34,
                        LogicDebugActionType.SET_LAST_PLAYED_35_DAYS_AGO => 35,
                        LogicDebugActionType.SET_LAST_PLAYED_90_DAYS_AGO => 90,
                        LogicDebugActionType.SET_LAST_PLAYED_91_DAYS_AGO => 91,
                        LogicDebugActionType.SET_LAST_PLAYED_365_DAYS_AGO => 365,
                        _ => 500
                    };
                    int absence = days * 86400 + 3600;
                    level.m_lastPlayed = level.GetGameMode().GetCurrentTime() - absence;
                    level.GetGameListener()?.ReengagementTimeChanged(level.GetLastPlayed(), absence);

                    LogicBattlePassManager pass = level.GetBattlePassManager();
                    if (pass.GetSeason() != null && pass.GetSeason().GetSeasonType() != LogicBattlePassSeason.TYPE_STARTER_PASS)
                    {
                        pass.EndSeason();
                        pass.DebugDisable();
                    }

                    level.GetGameListener()?.ReloadGame();
                    break;
                }
                case LogicDebugActionType.FORGET_LAST_REENGAGEMENT:
                    level.GetReengagementManager().SetLastTimeReengaged(0);
                    break;
                case LogicDebugActionType.FORGET_LAST_PLAYED:
                    level.m_lastPlayed = 0;
                    level.GetGameListener()?.ReengagementTimeChanged(0, -1);
                    break;
                case LogicDebugActionType.ADD_OFFLINE_UPGRADES:
                    level.UpgradeCompleted(LogicDataTables.GetDataById(1000007), 0, true);
                    level.UpgradeCompleted(LogicDataTables.GetDataById(1000012), 6, true);
                    level.UpgradeCompleted(LogicDataTables.GetDataById(1000042), 7, true);
                    level.UpgradeCompleted(LogicDataTables.GetDataById(28000001), 25, true);
                    level.UpgradeCompleted(LogicDataTables.GetDataById(4000004), 8, true);
                    break;
                case LogicDebugActionType.RESET_ESTIMATED_BIRTH_DATE:
                case LogicDebugActionType.SET_AGE_5_YEARS:
                case LogicDebugActionType.SET_AGE_33_YEARS:
                case LogicDebugActionType.SET_BIRTHDAY_TOMORROW:
                {
                    int now = level.GetGameMode().GetCurrentTime();
                    int timestamp = 0;
                    if (this.m_debugAction == LogicDebugActionType.SET_AGE_5_YEARS)
                        timestamp = now - 157680000;
                    else if (this.m_debugAction == LogicDebugActionType.SET_AGE_33_YEARS)
                        timestamp = now - 1040688000;
                    else if (this.m_debugAction == LogicDebugActionType.SET_BIRTHDAY_TOMORROW)
                    {
                        LogicGregDate birth = new LogicGregDate(playerAvatar.GetEstimatedBirthDate() / 86400);
                        LogicGregDate today = new LogicGregDate(now / 86400);
                        int year = birth.GetYear();
                        if (birth.GetMonth() == today.GetMonth() && today.GetDay() >= birth.GetDay())
                            year--;

                        birth.SetDate(year, today.GetMonth(), today.GetDay());
                        timestamp = (birth.GetIndex() + 1) * 86400;
                    }

                    playerAvatar.SetEstimatedBirthDate(timestamp);
                    playerAvatar.GetChangeListener().EstimatedBirthDateChanged(timestamp);
                    level.GetGameListener()?.PlayerAgeChanged();
                    break;
                }
                case LogicDebugActionType.PAUSE_CLOCK_TOWER:
                {
                    LogicBuilding tower = level.GetGameObjectManagerAt(1).GetClockTower();
                    if (tower != null && !tower.IsBoostPaused() && tower.GetRemainingBoostTime() > 0)
                    {
                        tower.SetBoostPause(true);
                        tower.GetListener()?.RefreshState();
                        level.GetGameListener()?.ClockTowerBoostStateChanged();
                    }

                    break;
                }
                case LogicDebugActionType.COMPLETE_PASS_TASKS:
                case LogicDebugActionType.COMPLETE_PASS_TASK:
                case LogicDebugActionType.ADD_PASS_TASK_POINT:
                case LogicDebugActionType.ADD_ALL_PASS_TASK_POINTS:
                case LogicDebugActionType.ADD_TEN_PASS_TASK_POINTS:
                case LogicDebugActionType.ADD_TEN_ALL_PASS_TASK_POINTS:
                {
                    bool complete = this.m_debugAction == LogicDebugActionType.COMPLETE_PASS_TASKS || this.m_debugAction == LogicDebugActionType.COMPLETE_PASS_TASK;
                    bool single = this.m_debugAction == LogicDebugActionType.COMPLETE_PASS_TASK ||
                                  this.m_debugAction == LogicDebugActionType.ADD_PASS_TASK_POINT ||
                                  this.m_debugAction == LogicDebugActionType.ADD_TEN_PASS_TASK_POINTS;
                    int points = this.m_debugAction == LogicDebugActionType.ADD_TEN_PASS_TASK_POINTS ||
                                 this.m_debugAction == LogicDebugActionType.ADD_TEN_ALL_PASS_TASK_POINTS ? 10 : 1;
                    LogicBattlePassManager pass = level.GetBattlePassManager();
                    LogicArrayList<LogicTaskInfo> tasks = pass.GetTasks();
                    for (int i = 0; i < tasks.Size(); i++)
                    {
                        LogicTask task = tasks[i].GetTask();
                        LogicTaskProgress progress = tasks[i].GetTaskProgress();
                        if (progress.IsTaskComplete(task))
                            continue;

                        progress.SetProgress(complete ? task.GetQuantity() : progress.GetProgress() + points);
                        pass.OnProgressChanged(tasks[i]);
                        if (single)
                            break;
                    }

                    break;
                }
                case LogicDebugActionType.COMPLETE_ACHIEVEMENTS:
                case LogicDebugActionType.RESET_ACHIEVEMENTS:
                {
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.ACHIEVEMENT);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicAchievementData data = (LogicAchievementData) table.GetItemAt(i);
                        if (this.m_debugAction == LogicDebugActionType.RESET_ACHIEVEMENTS)
                        {
                            playerAvatar.SetAchievementProgress(data, 0);
                            playerAvatar.SetAchievementRewardClaimed(data, false);
                        }
                        else if (!playerAvatar.IsAchievementCompleted(data))
                        {
                            playerAvatar.SetAchievementProgress(data, data.GetActionCount());
                        }
                    }

                    break;
                }
                case LogicDebugActionType.EXPIRE_RECRUIT_RECOMMENDATION:
                    if (playerAvatar.GetAvailableForRecruitment())
                    {
                        playerAvatar.SetAvailableInRecruitRecommenderEndTime(5);
                        playerAvatar.GetChangeListener().RecruitingEndTimeChanged(5);
                    }
                    break;
                case LogicDebugActionType.CHANGE_PETS:
                {
                    if (playerAvatar.GetPetShopLevel() < 0)
                        break;

                    LogicArrayList<LogicHeroData> heroes = new LogicArrayList<LogicHeroData>();
                    LogicArrayList<LogicPetData> pets = new LogicArrayList<LogicPetData>();
                    LogicDataTable petTable = LogicDataTables.GetTable(LogicDataType.PET);
                    for (int i = 0; i < petTable.GetItemCount(); i++)
                    {
                        LogicPetData pet = (LogicPetData) petTable.GetItemAt(i);
                        if (!pet.IsSecondaryTroop() && !pet.IsDeprecated() && !pet.IsEnableByCalendar() &&
                            pet.GetRequiredLaboratoryLevel(0) <= playerAvatar.GetPetShopLevel())
                            pets.Add(pet);
                    }

                    LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);
                    for (int i = 0; i < heroTable.GetItemCount(); i++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroTable.GetItemAt(i);
                        if (hero.GetVillageType() == 0 && playerAvatar.GetHeroState(hero) != 0)
                            heroes.Add(hero);
                    }

                    LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
                    while (heroes.Size() > 0 && pets.Size() > 0)
                    {
                        int hero = heroes.Size() == 1 ? 0 : random.Rand(heroes.Size());
                        int pet = pets.Size() == 1 ? 0 : random.Rand(pets.Size());
                        new LogicChangePetCommand(heroes[hero], pets[pet]).Execute(level);
                        heroes.Remove(hero);
                        pets.Remove(pet);
                    }
                    break;
                }
                case LogicDebugActionType.CLEAR_SEEN_SCENERIES:
                    level.ClearSeenVillageBackgrounds();
                    break;
                case LogicDebugActionType.COMPLETE_UPGRADE_TASKS:
                    level.GetUpgradeTaskManager().DebugCompleteAllTasks();
                    break;
                case LogicDebugActionType.MOVE_OBSTACLE:
                {
                    if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_globalId) is LogicObstacle obstacle) || this.m_intArrayArg2.Size() != 3)
                        return -3;

                    int x = this.m_intArrayArg2[0];
                    int y = this.m_intArrayArg2[1];
                    int stage = this.m_intArrayArg2[2];
                    if ((uint) stage >= LogicLevel.STAGE_COUNT || level.GetTileMap(stage) == null ||
                        !level.IsValidPlaceForObstacle(x, y, stage, obstacle.GetWidthInTiles(), obstacle.GetHeightInTiles(), false, true, obstacle))
                        return -4;

                    obstacle.SetPositionXY(x << 9, y << 9, stage);
                    level.GetGameListener().RemoveCrater(x, y, stage, obstacle.GetWidthInTiles(), obstacle.GetHeightInTiles());
                    level.GetGameListener().MapChanged();
                    level.GetTileMap(stage).OnMapChanged();
                    break;
                }
                case LogicDebugActionType.PLACE_OBJECT:
                {
                    if (!(LogicDataTables.GetDataById(this.m_globalId) is LogicGameObjectData data) ||
                        this.m_intArrayArg2.Size() != 3 && this.m_intArrayArg2.Size() != 6)
                        return -5;

                    LogicGameObjectManager manager = level.GetGameObjectManager();
                    int x = this.m_intArrayArg2[0];
                    int y = this.m_intArrayArg2[1];
                    int stage = this.m_intArrayArg2[2];
                    if (!data.IsEnabledOnStage(stage))
                        return -21;
                    if ((uint) stage >= LogicLevel.STAGE_COUNT)
                        return -8;

                    bool valid;
                    switch (data)
                    {
                        case LogicBuildingData buildingData:
                            if ((buildingData.IsTownHall() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost()) && manager.GetTownHall(stage) != null ||
                                buildingData.IsAllianceCastle() && manager.GetAllianceCastle() != null || buildingData.IsLaboratory() && manager.GetLaboratory() != null)
                                return -7;
                            valid = LogicDebugCommand.IsValidPlaceForBuilding(level, x, y, stage, buildingData.GetWidth(), buildingData.GetHeight());
                            break;
                        case LogicTrapData trapData:
                            valid = LogicDebugCommand.IsValidPlaceForBuilding(level, x, y, stage, trapData.GetWidth(), trapData.GetHeight());
                            break;
                        case LogicObstacleData obstacleData:
                            valid = level.IsValidPlaceForObstacle(x, y, stage, obstacleData.GetWidth(), obstacleData.GetHeight(), false, true);
                            break;
                        case LogicDecoData decoData:
                            valid = level.IsValidPlaceForDecoration(x, y, stage, decoData.GetWidth(), decoData.GetHeight(), null);
                            break;
                        case LogicCompoundBuildingData compoundData:
                            valid = level.IsValidPlaceForCompoundBuilding(compoundData, x, y, stage, null);
                            break;
                        case LogicHeroFlagData flagData:
                            valid = LogicDebugCommand.IsValidPlaceForBuilding(level, x, y, stage, flagData.GetWidth(), flagData.GetHeight());
                            break;
                        default:
                            return -9;
                    }

                    if (!valid)
                        return -8;

                    LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, level, level.GetVillageType(), stage);
                    if (gameObject is LogicBuilding building)
                    {
                        if (building.GetBuildingData().IsLocked())
                            building.Lock();
                        else
                        {
                            building.SetUpgradeLevel(LogicMath.Clamp(this.m_debugInt, 0, building.GetBuildingData().GetUpgradeLevelCount() - 1));
                            LogicCombatComponent combat = building.GetCombatComponent();
                            if (combat != null && combat.UsesAmmo())
                                combat.LoadAmmo();
                            if (this.m_intArrayArg2.Size() == 6 && this.m_intArrayArg2[3] > 0 &&
                                LogicDataTables.GetDataById(this.m_intArrayArg2[3]) is LogicCombatItemData unit)
                                building.SetReinforcements(unit, this.m_intArrayArg2[4], this.m_intArrayArg2[5]);
                        }

                        building.GetVillage2UnitComponent(false)?.AssignFirstUnusedSlot(false);
                    }
                    else if (gameObject is LogicTrap trap)
                    {
                        trap.SetUpgradeLevel(LogicMath.Clamp(this.m_debugInt, 0, trap.GetTrapData().GetUpgradeLevelCount() - 1));
                    }

                    if ((gameObject is LogicBuilding || gameObject is LogicTrap) && (level.GetVillageType() == 1 || level.GetCapitalDistrict() != null))
                        level.SetDefensiveLayout(level.GetActiveLayout(level.GetVillageType()));

                    gameObject.SetPositionXY(x << 9, y << 9, stage);
                    gameObject.GetListener()?.RefreshState();
                    manager.AddGameObject(gameObject, -1);
                    level.GetGameListener().MapChanged();
                    level.GetTileMap(stage).OnMapChanged();
                    break;
                }
                case LogicDebugActionType.REMOVE_OBJECT:
                case LogicDebugActionType.UNPLACE_BUILDING:
                {
                    if (this.m_globalIds.Size() == 0)
                        return -10;
                    bool store = this.m_debugAction == LogicDebugActionType.UNPLACE_BUILDING;
                    if (store && level.GetCapitalDistrict() != null)
                        return -20;

                    bool heroRemoved = false;
                    LogicGameObjectManager manager = level.GetGameObjectManager();
                    for (int i = 0; i < this.m_globalIds.Size(); i++)
                    {
                        LogicGameObject gameObject = manager.GetGameObjectByID(this.m_globalIds[i]);
                        if (gameObject == null)
                            return -11;

                        if (gameObject is LogicBuilding building)
                        {
                            LogicBuildingData data = building.GetBuildingData();
                            if (data.IsTownHall() || data.IsTownHallVillage2() || data.IsOutpost() ||
                                store && (data.IsLaboratory() || data.IsAllianceCastle()))
                                return -12;
                        }

                        if (store)
                        {
                            int upgrade = gameObject is LogicBuilding b ? b.GetUpgradeLevel() : gameObject is LogicTrap t ? t.GetUpgradeLevel() : 0;
                            level.AddUnplacedBuilding(new LogicDataSlot(gameObject.GetData(), upgrade));
                            if (gameObject.GetVillageType() == 1 && (gameObject is LogicBuilding || gameObject is LogicTrap))
                                level.SetDefensiveLayout(level.GetActiveLayout(1));
                        }
                        else
                        {
                            if (gameObject.IsWall() && level.GetCapitalDistrict() != null)
                            {
                                LogicArrayList<LogicGameObject> buildings = manager.GetGameObjects(LogicGameObjectType.BUILDING);
                                for (int j = 0; j < buildings.Size(); j++)
                                {
                                    LogicBuilding other = (LogicBuilding) buildings[j];
                                    if (other == gameObject || !other.IsWall() || !other.IsGate(level.GetLayoutIndex(), false))
                                        continue;
                                    int dx = gameObject.GetTileX() - other.GetTileX();
                                    int dy = gameObject.GetTileY() - other.GetTileY();
                                    if (dx * dx + dy * dy <= 1)
                                    {
                                        other.SetGate(level.GetLayoutIndex(), false, false);
                                        other.GetListener()?.RefreshState();
                                    }
                                }
                            }

                            LogicArrayList<LogicHeroData> heroes = new LogicArrayList<LogicHeroData>();
                            LogicHeroData altarHero = gameObject.GetHeroBaseComponent()?.GetHeroData();
                            if (altarHero != null && playerAvatar.GetHeroState(altarHero) != 0)
                                heroes.Add(altarHero);
                            LogicHeroTavernComponent tavern = (gameObject as LogicBuilding)?.GetHeroTavernComponent();
                            if (tavern != null)
                            {
                                playerAvatar.GetHomeVillageHeroLineUp().Clear();
                                playerAvatar.SetNumHeroSlots(0);
                                heroes.AddAll(tavern.GetHeroes56());
                            }

                            for (int j = 0; j < heroes.Size(); j++)
                            {
                                LogicHeroData hero = heroes[j];
                                if (playerAvatar.GetPet(hero, false) != null)
                                {
                                    playerAvatar.SetPet(hero, 0);
                                    playerAvatar.GetChangeListener().CommodityCountChanged(112, hero, 0);
                                }
                                LogicDebugUtil.CancelHeroUpgrade(level, hero);
                                int upgrade = playerAvatar.GetUnitUpgradeLevel(hero);
                                if (upgrade != 0)
                                    playerAvatar.CommodityCountChangeHelper(1, hero, -upgrade);
                                playerAvatar.SetHeroState(hero, 0);
                                playerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 0);
                                if (hero == playerAvatar.GetSelectedBuilderBaseHero())
                                    playerAvatar.SetSelectedBuilderBaseHero(null);
                                heroRemoved = true;
                            }

                            LogicSeasonalDefenseComponent defense = gameObject.GetSeasonalDefenseComponent();
                            if (defense != null)
                            {
                                LogicDataTable modules = LogicDataTables.GetTable(LogicDataType.SEASONAL_DEFENSE_MODULE);
                                for (int j = 0; j < modules.GetItemCount(); j++)
                                {
                                    LogicSeasonalDefenseModuleData data = (LogicSeasonalDefenseModuleData) modules.GetItemAt(j);
                                    if (defense.IsModuleUpgrading(data))
                                        defense.CancelUpgrading(data, 0);
                                }
                            }
                        }

                        manager.RemoveGameObject(gameObject);
                    }

                    if (heroRemoved)
                        level.ValidateArmyHeroesLoadout(level.GetActiveArmyLoadout(), 0);
                    level.GetGameListener().MapChanged();
                    level.GetTileMap(0).OnMapChanged();
                    break;
                }
                case LogicDebugActionType.SET_BUILDING_LEVEL:
                {
                    LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_globalId);
                    LogicAvatar owner = level.GetHomeOwnerAvatar();
                    LogicBuilding building = gameObject as LogicBuilding;
                    LogicHeroData hero;
                    if (gameObject == null)
                    {
                        hero = LogicDataTables.GetDataById(this.m_globalId) as LogicHeroData;
                        if (hero == null)
                            return -13;
                    }
                    else if (building != null)
                    {
                        if (building.GetHeroBaseComponent() == null)
                            return -14;
                        hero = building.GetHeroBaseComponent().GetHeroData();
                    }
                    else if (gameObject is LogicHeroFlag flag)
                    {
                        hero = flag.GetDefendingHero(level.GetActiveLayout(0), false);
                        if (hero == null)
                            return -16;
                    }
                    else
                        return -15;

                    int current = owner.GetUnitUpgradeLevel(hero);
                    if ((uint) this.m_debugInt >= hero.GetUpgradeLevelCount() || this.m_debugInt == current)
                        break;
                    if (building != null && building.IsConstructing())
                        building.CancelConstruction();
                    LogicDebugUtil.ChangeHeroUpgradeLevel(level, owner, hero, this.m_debugInt - current);
                    gameObject?.GetListener()?.RefreshState();
                    break;
                }
                case LogicDebugActionType.SET_WEAPON_LEVEL:
                {
                    if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_globalId) is LogicBuilding building) ||
                        !(building.GetComponent(LogicComponentType.WEAPON, true) is LogicWeaponComponent weapon))
                        return -13;

                    if ((uint) this.m_debugInt >= weapon.GetWeaponData().GetUpgradeLevelCount() ||
                        weapon.GetWeaponLevel() == this.m_debugInt || weapon.GetWeaponData().CopyOwnerUpgradeLevel())
                        break;
                    if (building.IsConstructing())
                        building.CancelConstruction();
                    if (weapon.IsUpgrading())
                        weapon.CancelUpgrade();
                    weapon.SetWeaponLevel(this.m_debugInt);
                    building.OnWeaponUpgradeFinished();
                    building.GetListener()?.RefreshState();
                    break;
                }
                case LogicDebugActionType.SET_MINI_LEVEL:
                {
                    if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_globalId) is LogicBuilding building))
                        return -13;
                    if (!building.HasVisibleMiniLevelUpgrades())
                        return -110;
                    LogicMiniLevelData data = building.GetMiniLevelData();
                    if (data == null || this.m_debugInt < -1 || this.m_debugInt >= data.GetLevelCount())
                        return -111;
                    if (building.IsConstructing())
                        building.FinishConstruction(false, false);
                    building.SetMiniLevel(this.m_debugInt);
                    building.SetUpgradeLevel(building.GetUpgradeLevel());
                    building.GetListener()?.RefreshState();
                    break;
                }
                case LogicDebugActionType.SET_MODULE_LEVEL:
                {
                    if (this.m_globalIds.Size() != 2)
                        return -115;
                    if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_globalIds[0]) is LogicBuilding building))
                        return -13;
                    LogicSeasonalDefenseComponent defense = building.GetSeasonalDefenseComponent();
                    if (defense == null)
                        return -112;
                    if (!(LogicDataTables.GetDataById(this.m_globalIds[1]) is LogicSeasonalDefenseModuleData data) || defense.GetLogicModule(data) == null)
                        return -113;
                    if (this.m_debugInt < 0 || this.m_debugInt > data.GetLevelCount())
                        return -114;
                    if (defense.IsModuleUpgrading(data))
                        defense.FinishUpgrading(data, false);
                    defense.DebugSetModuleLevel(data, this.m_debugInt);
                    break;
                }
                case LogicDebugActionType.ADD_CAPITAL_REPUTATION:
                    playerAvatar.AddCapitalReputation(100);
                    break;
                case LogicDebugActionType.INCREASE_CAPITAL_REPUTATION_LEVEL:
                case LogicDebugActionType.ADVANCE_CAPITAL_REPUTATION_100_LEVELS:
                {
                    int levelIndex = playerAvatar.GetCapitalReputationLevel();
                    if (this.m_debugAction == LogicDebugActionType.ADVANCE_CAPITAL_REPUTATION_100_LEVELS)
                        levelIndex = LogicMath.Min(levelIndex + 99, LogicCapitalReputationData.GetMaxReputationLevel());

                    LogicCapitalReputationData next = LogicDataTables.GetCapitalReputationLevel(levelIndex);
                    playerAvatar.AddCapitalReputation(next.GetReputation() - playerAvatar.GetCapitalReputation());
                    break;
                }
                case LogicDebugActionType.START_FORGE:
                {
                    LogicForge forge = level.GetForge();
                    int slot = 1;
                    while (slot < LogicForge.SLOT_COUNT && (!forge.IsSlotUnlocked(slot) || !forge.IsVacant(slot)))
                        slot++;
                    if (slot == LogicForge.SLOT_COUNT)
                        break;

                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.FORGE);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicForgeData data = (LogicForgeData) table.GetItemAt(i);
                        int tier = data.GetTier(level);
                        if (tier < 0)
                            continue;
                        int available = data.GetCostResource() == null ? 0 : playerAvatar.GetResourceCount(data.GetCostResource());
                        if (available >= data.GetCost(tier, level))
                        {
                            LogicStartForgeCommand command = new LogicStartForgeCommand(slot, data);
                            command.Execute(level);
                            command.Destruct();
                            break;
                        }
                    }
                    break;
                }
                case LogicDebugActionType.COLLECT_FORGE:
                    if (level.GetForge().CanCollectAny())
                    {
                        LogicCollectForgeCommand command = new LogicCollectForgeCommand(-1);
                        command.Execute(level);
                        command.Destruct();
                    }
                    break;
                case LogicDebugActionType.REMOVE_BUILDINGS:
                {
                    LogicGameObjectManager manager = level.GetGameObjectManager();
                    LogicArrayList<LogicGameObject> removed = new LogicArrayList<LogicGameObject>();
                    LogicArrayList<LogicGameObject> buildings = manager.GetGameObjects(LogicGameObjectType.BUILDING);
                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        LogicBuildingData data = ((LogicBuilding) buildings[i]).GetBuildingData();
                        if (!data.IsTownHall() && !data.IsTownHallVillage2() && !data.IsAllianceCastle() && !data.IsOutpost())
                            removed.Add(buildings[i]);
                    }

                    removed.AddAll(manager.GetGameObjects(LogicGameObjectType.TRAP));
                    removed.AddAll(manager.GetGameObjects(LogicGameObjectType.DECO));
                    removed.AddAll(manager.GetGameObjects(LogicGameObjectType.HERO_FLAG));
                    LogicArrayList<LogicGameObject> obstacles = manager.GetGameObjects(LogicGameObjectType.OBSTACLE);
                    for (int i = 0; i < obstacles.Size(); i++)
                    {
                        if (((LogicObstacle) obstacles[i]).IsShoveled())
                            removed.Add(obstacles[i]);
                    }

                    for (int i = 0; i < removed.Size(); i++)
                        manager.RemoveGameObject(removed[i]);

                    level.GetGameListener().MapChanged();
                    level.GetTileMap(0).OnMapChanged();
                    break;
                }
                case LogicDebugActionType.ADD_CAPITAL_RESOURCE:
                    playerAvatar.AddCapitalResource(1000000);
                    break;
                case LogicDebugActionType.RESET_TUTORIAL_6:
                    level.GetMissionManager().DebugResetTutorials(6);
                    break;
                case LogicDebugActionType.RESET_TUTORIAL_8:
                    level.GetMissionManager().DebugResetTutorials(8);
                    break;
                case LogicDebugActionType.UNLOCK_ALL_TROOPS:
                    level.GetProgressTrackEventManager()?.DebugUnlockAllTroops();
                    break;
                case LogicDebugActionType.SET_VILLAGE_BACKGROUND:
                {
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.VILLAGE_BACKGROUND);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicVillageBackgroundData scenery = (LogicVillageBackgroundData) table.GetItemAt(i);
                        if (scenery.GetRequiredTownHallLevel() > level.GetTownHallLevel(0))
                        {
                            level.SetCurrentVillageBackground(scenery, scenery.GetHomeType(), 0);
                            level.GetGameListener()?.OnVillageBackgroundChanged(scenery, scenery.GetHomeType(), 0);
                            break;
                        }
                    }

                    break;
                }
                case LogicDebugActionType.ADD_CAPITAL_REWARD:
                {
                    LogicResourceData reward = LogicDataTables.GetCapitalRewardData();
                    int cap = LogicDataTables.GetGlobals().GetCapitalRewardCaps()[LogicGamePlayUtil.GetCapitalEstateLevel(playerAvatar)];
                    playerAvatar.SetResourceCount(reward, cap * 15 / 10);
                    playerAvatar.GetChangeListener().CommodityCountChanged(0, reward, playerAvatar.GetResourceCount(reward));
                    break;
                }
                case LogicDebugActionType.UNLOCK_HOUSE_PARTS:
                {
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BUILDING_PART);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicBuildingPartData part = (LogicBuildingPartData) table.GetItemAt(i);
                        if (part.GetCapitalRepLevelUnlock() < 0 && !part.IsDeprecated() && part.GetLayout() == LogicDataTables.GetCapitalHousePartLayout())
                        {
                            playerAvatar.SetBuildingPartOwned(part, true);
                            playerAvatar.GetChangeListener().CommodityCountChanged(0, part, 1);
                        }
                    }

                    break;
                }
                case LogicDebugActionType.NEXT_STAGE:
                    return LogicSetCurrentStageCommand.ChangeStage(level, level.GetCurrentStage() + 1);
                case LogicDebugActionType.PREVIOUS_STAGE:
                    return LogicSetCurrentStageCommand.ChangeStage(level, level.GetCurrentStage() - 1);
                case LogicDebugActionType.ADD_UNPLACED_BUILDINGS:
                {
                    LogicDataTable decos = LogicDataTables.GetTable(LogicDataType.DECO);
                    LogicGameObjectManager manager = level.GetGameObjectManager();
                    if (this.m_globalId != 0)
                    {
                        if (GlobalID.GetClassID(this.m_globalId) != (int) LogicDataType.DECO + 1)
                            break;
                        if (GlobalID.GetInstanceID(this.m_globalId) < decos.GetItemCount())
                            level.AddUnplacedBuilding(new LogicDataSlot(decos.GetItemAt(GlobalID.GetInstanceID(this.m_globalId)), 0));
                        else
                            level.AddDormantDecoration(this.m_globalId);
                        break;
                    }

                    for (int i = 0; i < decos.GetItemCount(); i++)
                    {
                        LogicDecoData deco = (LogicDecoData) decos.GetItemAt(i);
                        if (!deco.IsNationalFlag() && manager.GetFirstGameObjectByData(deco) == null && level.GetUnplacedBuildingCountPerData(deco) == 0)
                        {
                            level.AddUnplacedBuilding(new LogicDataSlot(deco, 0));
                            break;
                        }
                    }
                    break;
                }
                case LogicDebugActionType.MIGRATE_LAYOUTS:
                    new LogicLayoutMigrator(level).MigrateLayouts(level.GetHomeOwnerAvatar());
                    level.SetDefensiveLayout(level.GetActiveLayout(1));
                    break;
                case LogicDebugActionType.AWARD_BUILDER_DEFENSE_LOOT:
                {
                    LogicGameObject cart = level.GetGameObjectManagerAt(1).GetLootCart();
                    if (cart == null)
                        return -2;
                    LogicSafeResourceStorageComponent storage = cart.GetSafeResourceStorageComponent();
                    if (storage == null)
                        return -1;
                    storage.SetCount(LogicDataTables.GetElixir2Data(), storage.GetMax(LogicDataTables.GetElixir2Data()));
                    break;
                }
                case LogicDebugActionType.CREATE_DEBUG_EVENT:
                {
                    LogicDailyLoginManager login = level.GetDailyLoginManager();
                    if (!login.m_active)
                        login.CreateDebugEvent();
                    level.GetGameListener()?.DebugOpenDailyLoginPopup();
                    break;
                }
                case LogicDebugActionType.REMOVE_ONGOING_EVENT:
                    level.GetDailyLoginManager().RemoveOngoingEvent(0);
                    break;
                case LogicDebugActionType.ENABLE_ALL_CALENDAR_DATA:
                    level.GetCalendar().m_enableAllData = true;
                    break;
                case LogicDebugActionType.INCREASE_TROOP_LEVELS:
                    ChangeAllTroopsLevels(level, 1);
                    break;
                case LogicDebugActionType.DECREASE_TROOP_LEVELS:
                    ChangeAllTroopsLevels(level, -1);
                    break;
                case LogicDebugActionType.INCREASE_SPELL_LEVELS:
                    ChangeAllSpellLevels(level, 1);
                    break;
                case LogicDebugActionType.DECREASE_SPELL_LEVELS:
                    ChangeAllSpellLevels(level, -1);
                    break;
                case LogicDebugActionType.INCREASE_PET_LEVELS:
                    ChangeAllPetLevels(level, 1);
                    break;
                case LogicDebugActionType.DECREASE_PET_LEVELS:
                    ChangeAllPetLevels(level, -1);
                    break;
                case LogicDebugActionType.END_EVENT:
                    level.GetCalendar()?.GetCalendarEventById(LogicStringUtil.ConvertToInt(this.m_debugString ?? string.Empty))?.SetEndTime(level.GetGameMode().GetCurrentTime());
                    break;
                case LogicDebugActionType.ADD_100_SOUR_ELIXIR:
                case LogicDebugActionType.ADD_1000_SOUR_ELIXIR:
                case LogicDebugActionType.ADD_10000_SOUR_ELIXIR:
                case LogicDebugActionType.REMOVE_SOUR_ELIXIR:
                case LogicDebugActionType.ADD_100_EVENT_TOKENS:
                case LogicDebugActionType.ADD_1000_EVENT_TOKENS:
                case LogicDebugActionType.ADD_10000_EVENT_TOKENS:
                case LogicDebugActionType.REMOVE_EVENT_TOKENS:
                {
                    LogicResourceData data = this.m_debugAction <= LogicDebugActionType.REMOVE_SOUR_ELIXIR
                        ? LogicDataTables.GetSourElixirData()
                        : LogicDataTables.GetEventTokenData();
                    switch (this.m_debugAction)
                    {
                        case LogicDebugActionType.ADD_100_SOUR_ELIXIR:
                        case LogicDebugActionType.ADD_100_EVENT_TOKENS:
                            playerAvatar.CommodityCountChangeHelper(0, data, 100);
                            break;
                        case LogicDebugActionType.ADD_1000_SOUR_ELIXIR:
                        case LogicDebugActionType.ADD_1000_EVENT_TOKENS:
                            playerAvatar.CommodityCountChangeHelper(0, data, 1000);
                            break;
                        case LogicDebugActionType.ADD_10000_SOUR_ELIXIR:
                        case LogicDebugActionType.ADD_10000_EVENT_TOKENS:
                            playerAvatar.CommodityCountChangeHelper(0, data, 10000);
                            break;
                        default:
                            playerAvatar.SetResourceCount(data, 0);
                            break;
                    }
                    break;
                }
                case LogicDebugActionType.GIVE_PREMIUM_EVENT_ACCESS:
                case LogicDebugActionType.GIVE_PREMIUM_EVENT_ACCESS_WITH_BONUS:
                {
                    LogicProgressTrackEventManager manager = level.GetProgressTrackEventManager();
                    if (manager.IsEventTrackActive() && !manager.HasPremiumEventAccess())
                    {
                        manager.GivePremiumEventAccess(this.m_debugAction == LogicDebugActionType.GIVE_PREMIUM_EVENT_ACCESS_WITH_BONUS);
                        level.GetOfferManager().RefreshStatus();
                    }

                    break;
                }
                case LogicDebugActionType.RESET_TUTORIAL_9:
                    level.GetMissionManager().DebugResetTutorials(9);
                    break;
                case LogicDebugActionType.ADD_EQUIPMENT:
                case LogicDebugActionType.REMOVE_EQUIPMENT:
                {
                    bool grant = this.m_debugAction == LogicDebugActionType.ADD_EQUIPMENT;
                    LogicDataTable items = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
                    LogicArrayList<LogicHeroData> restore = new LogicArrayList<LogicHeroData>();
                    for (int i = 0; i < items.GetItemCount(); i++)
                    {
                        LogicCharacterItemData item = (LogicCharacterItemData) items.GetItemAt(i);
                        if (!item.IsClaimable())
                            continue;

                        playerAvatar.CommodityCountChangeHelper(0, item, grant ? 1 : -1);
                        if (!grant)
                        {
                            playerAvatar.SetCharacterItemEquippedSlot(item, -1);
                            if (LogicDataPair.GetSecond(playerAvatar.GetCharacterItemEquippedCharacter(), item) is LogicHeroData hero)
                            {
                                playerAvatar.SetCharacterItemEquippedCharacter(item, null);
                                restore.Add(hero);
                            }
                        }
                    }
                    for (int i = 0; i < restore.Size(); i++)
                        level.FillCharacterItemsWithDefault(restore[i]);
                    level.GetOfferManager().RefreshStatus();
                    break;
                }
                case LogicDebugActionType.MAX_BLACKSMITH:
                {
                    LogicGameObjectManager manager = level.GetGameObjectManager();
                    LogicBuilding blacksmith = manager.GetBlacksmith();
                    if (blacksmith == null)
                        break;
                    if (blacksmith.IsConstructing())
                        blacksmith.FinishConstruction(false, true);
                    int max = blacksmith.GetBuildingData().GetMaxUpgradeLevelForTownHallLevel(manager.GetTownHall()?.GetUpgradeLevel() ?? 1);
                    blacksmith.SetUpgradeLevel(LogicMath.Max(0, max));
                    blacksmith.GetListener()?.RefreshState();
                    break;
                }
                case LogicDebugActionType.MAX_EQUIPMENT_LEVELS:
                case LogicDebugActionType.RESET_EQUIPMENT_LEVELS:
                    SetAllCharacterItemLevels(level, this.m_debugAction == LogicDebugActionType.MAX_EQUIPMENT_LEVELS);
                    break;
                case LogicDebugActionType.INCREASE_EQUIPMENT_LEVELS:
                case LogicDebugActionType.DECREASE_EQUIPMENT_LEVELS:
                    ChangeAllCharacterItemLevels(level, this.m_debugAction == LogicDebugActionType.INCREASE_EQUIPMENT_LEVELS ? 1 : -1);
                    break;
                case LogicDebugActionType.MAX_COMMON_ORE:
                    SetResourcePercent(level, LogicDataTables.GetCommonOreData(), 10000);
                    break;
                case LogicDebugActionType.MAX_RARE_ORE:
                    SetResourcePercent(level, LogicDataTables.GetRareOreData(), 10000);
                    break;
                case LogicDebugActionType.MAX_EPIC_ORE:
                    SetResourcePercent(level, LogicDataTables.GetEpicOreData(), 10000);
                    break;
                case LogicDebugActionType.MAX_ORES:
                    SetResourcePercent(level, LogicDataTables.GetCommonOreData(), 10000);
                    SetResourcePercent(level, LogicDataTables.GetRareOreData(), 10000);
                    goto case LogicDebugActionType.MAX_EPIC_ORE;
                case LogicDebugActionType.REMOVE_ORES:
                    SetResourceValue(level, LogicDataTables.GetCommonOreData(), 0);
                    SetResourceValue(level, LogicDataTables.GetRareOreData(), 0);
                    SetResourceValue(level, LogicDataTables.GetEpicOreData(), 0);
                    break;
                case LogicDebugActionType.UNEQUIP_ITEMS:
                case LogicDebugActionType.SET_EQUIPMENT_FROM_HERO_LEVELS:
                {
                    LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
                    for (int i = 0; i < heroes.GetItemCount(); i++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                        for (int slot = 0; slot < hero.GetItemSlotCount(); slot++)
                        {
                            if (this.m_debugAction == LogicDebugActionType.UNEQUIP_ITEMS)
                            {
                                LogicCharacterItemData item = playerAvatar.GetEquippedCharacterItemInSlot(hero, slot);
                                if (item == null)
                                    continue;

                                playerAvatar.SetCharacterItemEquippedSlot(item, -1);
                                playerAvatar.SetCharacterItemEquippedCharacter(item, null);
                                playerAvatar.GetChangeListener().CommodityCountChanged(2, item, 0);
                                playerAvatar.GetChangeListener().CommodityCountChanged(3, item, -1);
                                playerAvatar.GetChangeListener().CharacterItemUnequipped(hero, item, slot);
                                level.GetGameListener().CharacterItemUnequipped(hero, item, slot);
                            }
                            else
                            {
                                LogicCharacterItemData item = (LogicCharacterItemData) hero.GetDefaultItems()[slot];
                                int upgrade = LogicMath.Max(0, hero.GetMigrationGearLevel(playerAvatar.GetUnitUpgradeLevel(hero)));
                                playerAvatar.SetCharacterItemUpgradeLevel(item, upgrade);
                                playerAvatar.GetChangeListener().CommodityCountChanged(1, item, upgrade);
                            }
                        }
                    }
                    break;
                }
                case LogicDebugActionType.SET_EQUIPMENT_STATE_0:
                case LogicDebugActionType.SET_EQUIPMENT_STATE_1:
                case LogicDebugActionType.SET_EQUIPMENT_STATE_2:
                    SetAllCharacterItemInteractionStates(level, this.m_debugAction - LogicDebugActionType.SET_EQUIPMENT_STATE_0);
                    break;
                case LogicDebugActionType.RELOAD_OFFERS:
                    level.GetOfferManager().ReloadOffers(level.GetHomeOwnerStoreGroup());
                    break;
                case LogicDebugActionType.ADD_TOMBSTONES:
                    if (int.TryParse(this.m_debugString, out int id) && LogicDataTables.GetDataById(id, LogicDataType.OBSTACLE) is LogicObstacleData tombstone)
                        AddTombstones(level, tombstone, 10);
                    break;
                case LogicDebugActionType.AVATAR_NOTIFICATION_208:
                    playerAvatar.GetChangeListener().StreakResetTimeChanged();
                    break;
                case LogicDebugActionType.AVATAR_NOTIFICATION_216:
                    playerAvatar.GetChangeListener().StreakUnlockScheduled(60000);
                    break;
                case LogicDebugActionType.ADVANCE_STREAK:
                    if (level.GetStreakEventManager().GetEvent() != null)
                        level.GetStreakEventManager().DebugAdvanceStreak();
                    break;
                case LogicDebugActionType.RESET_STREAK:
                    if (level.GetState() == 1)
                        level.GetStreakEventManager().DebugResetStreak();
                    break;
                case LogicDebugActionType.GIVE_STREAK_PASS:
                    level.GetStreakEventManager().DebugGivePass();
                    break;
                case LogicDebugActionType.CLAIM_STREAK_BANK:
                    if (level.GetState() == 1)
                        level.GetStreakEventManager().CollectStreakBank();
                    break;
                case LogicDebugActionType.AVATAR_NOTIFICATION_752:
                    playerAvatar.GetChangeListener().RemoveCurrentWarSignupEntry();
                    break;
                case LogicDebugActionType.CLEAR_ANNIVERSARY_REWARDS:
                    level.ClearClaimedAnniversaryRewards();
                    break;
                case LogicDebugActionType.RESET_NPC_TASKS:
                case LogicDebugActionType.RESET_EVENT_NPC_STARS:
                {
                    if (level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicChallengeCampaignEvent.EVENT_TYPE) is LogicChallengeCampaignEvent campaign)
                    {
                        bool reset = this.m_debugAction == LogicDebugActionType.RESET_NPC_TASKS;
                        for (int i = 0; i < campaign.GetLevels().Size(); i++)
                        {
                            LogicNpcData slot = campaign.GetLevels()[i].GetEventSlot();
                            if (reset)
                                playerAvatar.ResetNpcTaskData(slot);
                            else
                                playerAvatar.SetNpcStars(slot, 1);
                        }

                        if (reset)
                            level.GetLastSeenManager().SetLastSeen(0, 0);
                    }

                    break;
                }
                case LogicDebugActionType.INCREASE_WALL_LEVELS:
                case LogicDebugActionType.DECREASE_WALL_LEVELS:
                    DebugSetWallsLevel(level, this.m_debugAction == LogicDebugActionType.INCREASE_WALL_LEVELS ? 1 : -1);
                    break;
                case LogicDebugActionType.GENERATE_REWARD:
                    level.GetRewardBoxManager().DebugGenerateReward();
                    break;
                case LogicDebugActionType.GIVE_TEN_EPIC_BOXES:
                case LogicDebugActionType.GIVE_TEN_COMMON_BOXES:
                case LogicDebugActionType.GIVE_ONE_COMMON_BOX:
                {
                    string pool = this.m_debugAction == LogicDebugActionType.GIVE_TEN_EPIC_BOXES ? "EpicPool" : "CommonPool";
                    level.GetRewardBoxManager().GiveBox(pool, this.m_debugAction == LogicDebugActionType.GIVE_ONE_COMMON_BOX ? 1 : 10, 0, 0, 0, 2);
                    break;
                }
                case LogicDebugActionType.ADD_CONSUMABLES:
                {
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CONSUMABLE);
                    int expiration = level.GetGameMode().GetCurrentTime() + 86400;
                    for (int i = 0; i < table.GetItemCount(); i++)
                        level.GetIntermediateStorageManager().AddToIntermediateStorage(table.GetItemAt(i), 1, expiration, 3);
                    break;
                }
                case LogicDebugActionType.CLEAR_CONSUMABLES:
                    level.GetConsumableManager().ClearConsumables();
                    break;
                case LogicDebugActionType.REFRESH_BUILDING_LEVELS:
                {
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        LogicBuilding building = (LogicBuilding) buildings[i];
                        if (building.GetMiniLevel() >= 0)
                        {
                            building.SetMiniLevel(-1);
                            building.SetUpgradeLevel(building.GetUpgradeLevel());
                            building.GetListener()?.RefreshState();
                        }
                    }
                    break;
                }
                case LogicDebugActionType.REMOVE_MINI_LEVELS:
                case LogicDebugActionType.START_AND_REMOVE_MINI_LEVELS:
                {
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
                    LogicMiniLevelManager manager = level.GetMiniLevelManager();
                    int remaining = level.GetLogicTime().GetTick() % 10 + 1;
                    for (int i = 0; i < buildings.Size() && remaining > 0; i++)
                    {
                        LogicBuilding building = (LogicBuilding) buildings[i];
                        LogicMiniLevelData data = building.GetMiniLevelData();
                        if (data == null || building.GetConstructionTimer() != null && building.m_upgradingMiniLevel)
                            continue;
                        if (this.m_debugAction == LogicDebugActionType.START_AND_REMOVE_MINI_LEVELS)
                            manager.UpgradeStarted(building, data.GetBuildResource(), data.GetUpgradeCost(0, level));
                        manager.MiniLevelsRemoved(building);
                        remaining--;
                    }
                    break;
                }
                case LogicDebugActionType.SET_REINFORCEMENTS:
                {
                    if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_globalId) is LogicBuilding building))
                        return -1;
                    if (this.m_intArrayArg2.Size() != 3)
                        return -2;
                    if (!(LogicDataTables.GetDataById(this.m_intArrayArg2[0]) is LogicCombatItemData unit))
                        return -3;
                    if ((uint) this.m_intArrayArg2[1] >= unit.GetUpgradeLevelCount())
                        return -4;
                    building.SetReinforcements(unit, this.m_intArrayArg2[1], this.m_intArrayArg2[2]);
                    building.GetListener()?.RefreshState();
                    break;
                }
                case LogicDebugActionType.PRINT_REWARD_CHANCES:
                    break;
                case LogicDebugActionType.TOGGLE_DIRECT_HERO_CONTROL:
                {
                    bool allow = !playerAvatar.GetAllowDirectHeroControlWhenAttacked();
                    playerAvatar.SetAllowDirectHeroControlWhenAttacked(allow);
                    level.GetGameListener()?.HudPrint(allow ? "Hero control ENABLED" : "Hero control DISABLED", false);
                    break;
                }
                case LogicDebugActionType.FILL_RESOURCES_95_PERCENT:
                case LogicDebugActionType.SET_RESOURCE_PERCENT:
                    AddAllResources(level, this.m_debugAction == LogicDebugActionType.FILL_RESOURCES_95_PERCENT ? 9500 : this.m_debugInt);
                    break;
                case LogicDebugActionType.RESET_TUTORIAL_11:
                    for (int type = 1; type <= 4; type++)
                        level.GetVillagerApprenticeManager().SetHasSeenVillagerApprentice(type, false);
                    level.GetMissionManager().DebugResetTutorials(11);
                    break;
                case LogicDebugActionType.GENERATE_ARMY_LOADOUTS:
                    LogicDebugCommand.GenerateArmyLoadouts(level);
                    break;
                case LogicDebugActionType.RANDOMIZE_ARMY_LOADOUT:
                    LogicDebugCommand.RandomizeActiveArmyLoadout(level);
                    break;
                case LogicDebugActionType.PRINT_ARMY_LOADOUTS:
                    break;
                case LogicDebugActionType.SET_DEFENDING_HERO:
                {
                    if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_globalId) is LogicHeroFlag flag))
                        return -1;
                    if (this.m_intArrayArg2.Size() != 3)
                        return -2;
                    int layout = this.m_intArrayArg2[0];
                    if ((uint) layout >= LogicLevel.LAYOUT_COUNT)
                        return -3;
                    if (!(LogicDataTables.GetDataById(this.m_intArrayArg2[1]) is LogicHeroData hero))
                        return -4;
                    flag.SetDefendingHero(hero, layout, this.m_intArrayArg2[2] != 0);
                    flag.GetListener()?.RefreshState();
                    break;
                }
                case LogicDebugActionType.SET_RESOURCE_VALUE:
                {
                    if (this.m_debugString == "Gems")
                        playerAvatar.SetDiamonds(this.m_debugInt);
                    else if (this.m_debugString == "CapitalResource")
                        playerAvatar.AddCapitalResource(this.m_debugInt - playerAvatar.GetCapitalResources());
                    else
                    {
                        LogicDataTable resources = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                        for (int i = 0; i < resources.GetItemCount(); i++)
                        {
                            LogicResourceData data = (LogicResourceData) resources.GetItemAt(i);
                            if (data.GetName() == this.m_debugString)
                            {
                                SetResourceValue(level, data, this.m_debugInt);
                                break;
                            }
                        }
                    }
                    break;
                }
                case LogicDebugActionType.FILL_SAFE_STORAGE:
                {
                    LogicSafeResourceStorageComponent cart = level.GetGameObjectManagerAt(0).GetLootCart()?.GetSafeResourceStorageComponent();
                    if (cart != null)
                    {
                        cart.SetCount(LogicDataTables.GetGoldData(), 1234);
                        cart.SetCount(LogicDataTables.GetElixirData(), 5678);
                        if (playerAvatar.IsDarkElixirUnlocked())
                            cart.SetCount(LogicDataTables.GetDarkElixirData(), 90);
                    }
                    break;
                }
                case LogicDebugActionType.RANDOMIZE_OFFENSIVE_HEROES:
                    LogicDebugCommand.RandomizeSelectedOffensiveHeroes(level, playerAvatar.GetId().GetLowerInt());
                    break;
                case LogicDebugActionType.SETUP_HERO_TAVERN:
                    LogicDebugCommand.LoadtestSetupHeroTavern(level, playerAvatar.GetId().GetLowerInt());
                    break;
                case LogicDebugActionType.COLLECT_HIDDEN_TREASURE:
                case LogicDebugActionType.ACCUMULATE_HIDDEN_TREASURE:
                {
                    int now = level.GetGameMode().GetCurrentTime();
                    LogicCalendarEventHiddenTreasure treasure = LogicHiddenTreasureEventUtil.GetPlayerActiveHiddenTreasureEvent(level, now);
                    if (treasure != null)
                    {
                        int count = LogicHiddenTreasureEventUtil.GetTreasureAccumulated(treasure, now);
                        if (this.m_debugAction == LogicDebugActionType.COLLECT_HIDDEN_TREASURE)
                            count = LogicMath.Min(count, LogicHiddenTreasureEventUtil.GetTreasureCollected(playerAvatar) + 1);
                        playerAvatar.SetVariableById(150, count);
                    }

                    break;
                }
                case LogicDebugActionType.RESET_VARIABLE_150:
                    playerAvatar.SetVariableById(150, 0);
                    break;
                case LogicDebugActionType.RESET_HERO_TAVERN_TUTORIALS:
                    level.GetMissionManager().DebugResetHeroTavernTutorials();
                    break;
                case LogicDebugActionType.RESET_SEASONAL_DEFENSE_TUTORIALS:
                    level.GetMissionManager().DebugResetSeasonalDefenseTutorials();
                    break;
                case LogicDebugActionType.ADD_CLAN_EVENT_RESOURCES:
                    playerAvatar?.CommodityCountChangeHelper(0, LogicDataTables.GetClanEventResourceData(), this.m_debugInt);
                    break;
                case LogicDebugActionType.CONTRIBUTE_CLAN_EVENT_RESOURCES:
                case LogicDebugActionType.ADD_EXACT_CLAN_EVENT_CONTRIBUTION:
                {
                    LogicCalendarEventClanProgress progress = LogicClanProgressEventUtil.GetPlayerActiveContributionEvent(level, playerAvatar, level.GetGameMode().GetCurrentTime());
                    if (progress != null && LogicClanProgressEventUtil.CanContributeToEvent(playerAvatar, progress))
                    {
                        int count = this.m_debugInt;
                        if (this.m_debugAction == LogicDebugActionType.CONTRIBUTE_CLAN_EVENT_RESOURCES)
                        {
                            LogicResourceData resource = LogicDataTables.GetClanEventResourceData();
                            if (resource == null)
                                break;

                            count = playerAvatar.GetResourceCount(resource);
                            playerAvatar.CommodityCountChangeHelper(0, resource, -count);
                        }

                        level.GetHomeOwnerAvatarChangeListener().ClanProgressEventContributionAdded(progress.GetId(), count);
                    }

                    break;
                }
                case LogicDebugActionType.CLAIM_NEXT_CLAN_EVENT_REWARD:
                    if (level.GetState() == 1 && level.GetCapitalDistrict() == null && playerAvatar?.GetAllianceId() != null)
                    {
                        LogicCalendarEventClanProgress progress = LogicClanProgressEventUtil.GetPlayerActiveEvent(level, playerAvatar, level.GetGameMode().GetCurrentTime());
                        LogicEventRewardTrack track = progress == null ? null : level.GetEventRewardTrackManager()?.GetTrack(progress.GetId(), 0);
                        if (track != null)
                        {
                            for (int i = 0; i < track.GetTiers().Size(); i++)
                            {
                                if (track.GetClaimed().IndexOf(i) == -1)
                                {
                                    level.GetHomeOwnerAvatarChangeListener().ClanProgressEventRewardClaimed(playerAvatar.GetAllianceId(), progress.GetId(), i, track.GetTiers()[i].GetProgress());
                                    break;
                                }
                            }
                        }
                    }
                    break;
                case LogicDebugActionType.SET_ANTI_SPAM_COOLDOWN:
                    if (level.GetState() == 1)
                    {
                        if (level.GetVillageType() == 0)
                            LogicDebugCommand.ChangeAntiSpamCooldown(level, 161, 60);
                        LogicDebugCommand.ChangeAntiSpamCooldown(level, 172, 60);
                    }
                    break;
                case LogicDebugActionType.RESET_ANTI_SPAM_COOLDOWNS:
                    playerAvatar.SetVariableById(161, 0);
                    playerAvatar.SetVariableById(172, 0);
                    playerAvatar.SetVariableById(162, 0);
                    break;
                case LogicDebugActionType.INCREMENT_BUILDER_ATTACKS:
                    playerAvatar.SetBuilderBaseAttackCount(playerAvatar.GetBuilderBaseAttackCount() + 1);
                    playerAvatar.GetChangeListener().BuilderBaseAttackCountIncreased();
                    break;
                case LogicDebugActionType.INCREMENT_BUILDER_DEFENSES:
                    playerAvatar.SetBuilderBaseDefenseCount(playerAvatar.GetBuilderBaseDefenseCount() + 1);
                    playerAvatar.GetChangeListener().BuilderBaseDefenseCountIncreased();
                    break;
                case LogicDebugActionType.GIVE_COMMON_ORE_CHEST:
                case LogicDebugActionType.GIVE_RARE_ORE_CHEST:
                case LogicDebugActionType.GIVE_EPIC_ORE_CHEST:
                case LogicDebugActionType.GIVE_SMALL_STAR_BONUS_CHEST:
                case LogicDebugActionType.GIVE_LARGE_STAR_BONUS_CHEST:
                case LogicDebugActionType.GIVE_EMOTE_CHEST:
                {
                    string box = this.m_debugAction switch
                    {
                        LogicDebugActionType.GIVE_COMMON_ORE_CHEST => "HeroOreChestCommon",
                        LogicDebugActionType.GIVE_RARE_ORE_CHEST => "HeroOreChestRare",
                        LogicDebugActionType.GIVE_EPIC_ORE_CHEST => "HeroOreChestEpic",
                        LogicDebugActionType.GIVE_SMALL_STAR_BONUS_CHEST => "StarBonusChestSmall",
                        LogicDebugActionType.GIVE_LARGE_STAR_BONUS_CHEST => "StarBonusChestLarge",
                        _ => "EmoteChest"
                    };
                    if (LogicDataTables.GetRandomRewardBoxByName(box, null) != null)
                        level.GetRewardBoxManager().GiveSpecificBox(box, 1, 0, 0, 0, 2);
                    break;
                }
                case LogicDebugActionType.GIVE_ALL_ORE_CHESTS:
                    level.GetRewardBoxManager().GiveSpecificBox("HeroOreChestCommon", 1, 0, 0, 0, 2);
                    level.GetRewardBoxManager().GiveSpecificBox("HeroOreChestRare", 1, 0, 0, 0, 2);
                    level.GetRewardBoxManager().GiveSpecificBox("HeroOreChestEpic", 1, 0, 0, 0, 2);
                    break;
                case LogicDebugActionType.GIVE_TEN_EVENT_CHESTS:
                case LogicDebugActionType.GIVE_ONE_EVENT_CHEST:
                    level.GetRewardBoxManager().GiveBox("EventChestPool", this.m_debugAction == LogicDebugActionType.GIVE_ONE_EVENT_CHEST ? 1 : 10, 0, 0, 0, 2);
                    break;
                case LogicDebugActionType.SET_VARIABLE_174:
                    level.GetReengagementManager().SetLootBattlesSinceReengaged(this.m_debugInt);
                    break;
                case LogicDebugActionType.DECREMENT_VARIABLE_174:
                    playerAvatar.SetVariableById(174, LogicMath.Clamp(playerAvatar.GetVariableById(174), 1, 11) - 1);
                    break;
                case LogicDebugActionType.FAST_FORWARD_5_MIN:
                    FastForward(level, playerAvatar, 300);
                    break;
                case LogicDebugActionType.FAST_FORWARD_10_MIN:
                    FastForward(level, playerAvatar, 600);
                    break;
                case LogicDebugActionType.FAST_FORWARD_15_MIN:
                    FastForward(level, playerAvatar, 900);
                    break;
                case LogicDebugActionType.SET_BUILDER_TROPHIES:
                {
                    int score = LogicMath.Clamp(this.m_debugInt, 0, 8000);
                    int delta = score - playerAvatar.GetBuilderBaseTrophies();
                    if (delta != 0)
                    {
                        playerAvatar.SetBuilderBaseTrophies(score);
                        playerAvatar.GetChangeListener().DuelScoreChanged(playerAvatar.GetAllianceId(), delta, -1, false);
                    }
                    break;
                }
                case LogicDebugActionType.RESET_VARIABLE_33:
                    playerAvatar.SetVariableById(33, 30000000);
                    break;
                case LogicDebugActionType.SET_MAGIC_ITEM_COUNT:
                {
                    var item = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.BOOSTER) as LogicBoosterData;
                    if (item == null || this.m_debugInt < 0)
                        return -13;
                    int previous = playerAvatar.GetBoosterCount(item);
                    if (previous != this.m_debugInt)
                    {
                        playerAvatar.SetBoosterCount(item, this.m_debugInt);
                        playerAvatar.GetChangeListener().CommodityCountChanged(0, item, this.m_debugInt);
                        if (this.m_debugInt > previous)
                            playerAvatar.GetChangeListener().BoosterAdded(item, 3, this.m_debugInt - previous, this.m_debugInt, null, 0);
                    }
                    break;
                }
                case LogicDebugActionType.SET_COMBAT_ITEM_LEVEL:
                {
                    LogicData data = LogicDataTables.GetDataById(this.m_globalId);
                    if (data == null)
                        return -13;
                    if (data is LogicCharacterItemData item)
                    {
                        if ((uint) this.m_debugInt >= item.GetUpgradeLevelCount())
                            return -14;
                        int change = this.m_debugInt - playerAvatar.GetCharacterItemUpgradeLevel(item);
                        if (change != 0)
                            playerAvatar.CommodityCountChangeHelper(1, item, change);
                    }
                    else
                    {
                        if (data is not LogicCombatItemData unit)
                            return -15;
                        if (unit.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                            return -16;
                        if ((uint) this.m_debugInt >= unit.GetUpgradeLevelCount())
                            return -14;
                        ChangeUpgradeLevel(level, playerAvatar, unit, this.m_debugInt);
                    }
                    break;
                }
                case LogicDebugActionType.SET_PRODUCTION_BUILDING_LEVEL:
                {
                    var data = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.BUILDING) as LogicBuildingData;
                    if (data == null)
                        return -13;
                    if (data.IsPetShop())
                        playerAvatar.SetPetShopLevel(this.m_debugInt);
                    else if (data.IsBlacksmith())
                        playerAvatar.SetBlacksmithLevel(this.m_debugInt);
                    else if (data == LogicDataTables.GetRecoveryBuildingData())
                        playerAvatar.SetRecoveryBuildingLevel(this.m_debugInt);
                    else
                        return -14;
                    break;
                }
                case LogicDebugActionType.SET_HERO_PET:
                case LogicDebugActionType.SET_LOADOUT_PET:
                case LogicDebugActionType.SET_HERO_PET_AND_EQUIPMENT:
                {
                    var hero = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.HERO) as LogicHeroData;
                    if (hero == null)
                        return -13;
                    if (this.m_debugAction == LogicDebugActionType.SET_HERO_PET && playerAvatar.GetHeroState(hero) == 0)
                        return -14;
                    LogicPetData pet = null;
                    if (this.m_debugInt > 0)
                    {
                        pet = LogicDataTables.GetDataById(this.m_debugInt, LogicDataType.PET) as LogicPetData;
                        if (pet == null)
                            return -15;
                    }

                    if (this.m_debugAction == LogicDebugActionType.SET_LOADOUT_PET)
                    {
                        LogicArmyLoadout army = level.GetActiveArmyLoadout();
                        for (int i = 0; i < army.GetSlotsCount(Unit.LogicArmySlotType.HERO); i++)
                        {
                            LogicHeroArmySlot slot = army.GetHeroSlotAt(i);
                            if (slot.GetHeroData() == hero)
                                slot.TrySetPetData(pet);
                        }
                        break;
                    }

                    if (this.m_debugAction == LogicDebugActionType.SET_HERO_PET_AND_EQUIPMENT)
                        return this.SetHeroPetAndEquipment(level, playerAvatar, hero, pet);

                    if (!LogicHeroArmySlot.IsPetDataAllowedForHero(pet, hero))
                        return -16;
                    if (pet != null && playerAvatar.GetPetShopLevel() < pet.GetRequiredLaboratoryLevel(0))
                        return -17;
                    SetHeroPet(level, playerAvatar, hero, pet);
                    break;
                }
                case LogicDebugActionType.SET_ACTIVE_LOADOUT_HERO:
                {
                    var hero = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.HERO) as LogicHeroData;
                    if (hero == null)
                        return -13;
                    int error = new LogicSelectHeroInArmyLoadoutCommand(hero, this.m_debugInt, LogicArmyLoadout.TYPE_ACTIVE, 0).Execute(level);
                    if (error != 0)
                        level.GetGameListener().HudPrint($"Cannot set {hero.GetName()} into active loadout hero slot {this.m_debugInt}: {error}", true);
                    break;
                }
                case LogicDebugActionType.CLEAR_SHIELD_AND_GUARD:
                case LogicDebugActionType.EXTEND_SHIELD_ONE_HOUR:
                case LogicDebugActionType.CLEAR_SHIELD_GUARD_AND_BREAK:
                case LogicDebugActionType.SET_ONE_SECOND_SHIELD:
                {
                    if (level.GetState() != 1)
                        break;
                    LogicGameMode mode = level.GetGameMode();
                    int seconds = this.m_debugAction switch
                    {
                        LogicDebugActionType.EXTEND_SHIELD_ONE_HOUR => mode.GetShieldRemainingSeconds() + 3600,
                        LogicDebugActionType.SET_ONE_SECOND_SHIELD => 1,
                        _ => 0
                    };
                    mode.SetShieldRemainingSeconds(seconds);
                    if (this.m_debugAction != LogicDebugActionType.SET_ONE_SECOND_SHIELD)
                        mode.SetPersonalBreakRemainingSeconds(this.m_debugAction == LogicDebugActionType.CLEAR_SHIELD_GUARD_AND_BREAK
                            ? 0 : LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds());
                    mode.SetVillageGuardRemainingSeconds(0);
                    level.GetHome().GetChangeListener().ShieldActivated(seconds, 0);
                    if (this.m_debugAction is LogicDebugActionType.CLEAR_SHIELD_AND_GUARD or LogicDebugActionType.CLEAR_SHIELD_GUARD_AND_BREAK)
                        level.GetHome().GetChangeListener().LegendShieldActivated(0);
                    break;
                }
                case LogicDebugActionType.RESET_NAMED_TUTORIAL:
                    if (this.m_debugInt == 1 && this.m_debugString == "hud_migration")
                        playerAvatar.SetVariableFlag(512, false);
                    level.GetMissionManager().DebugResetNamedTutorials(this.m_debugString);
                    break;
                case LogicDebugActionType.RESET_RANKED_TUTORIALS:
                    level.GetMissionManager().DebugResetTutorials(-1, "ranked");
                    break;
                case LogicDebugActionType.RESET_SHIELD_TUTORIALS:
                case LogicDebugActionType.COMPLETE_MAGIC_SHIELD_TUTORIAL:
                case LogicDebugActionType.RESET_MAGIC_SHIELD_TUTORIAL:
                {
                    LogicMissionData magic = LogicDataTables.GetMissionByName("magic_shield_attract", null);
                    if (magic == null)
                        break;
                    if (this.m_debugAction == LogicDebugActionType.RESET_SHIELD_TUTORIALS)
                    {
                        LogicMissionData legend = LogicDataTables.GetMissionByName("legend_shield_attract", null);
                        if (legend == null)
                            break;
                        playerAvatar.SetMissionCompleted(legend, false);
                    }
                    playerAvatar.SetMissionCompleted(magic, this.m_debugAction == LogicDebugActionType.COMPLETE_MAGIC_SHIELD_TUTORIAL);
                    level.GetMissionManager().RefreshOpenMissions(-1);
                    break;
                }
                case LogicDebugActionType.COMPLETE_TUTORIAL_UNTIL_TYPE_2:
                    level.GetMissionManager().DebugCompleteTutorial(2);
                    level.GetGameListener().DebugCompleteAllTutorials();
                    break;
                case LogicDebugActionType.RESET_TUTORIAL_13:
                    level.GetMissionManager().DebugResetTutorials(13);
                    break;
                case LogicDebugActionType.SET_NPC_PROGRESS:
                {
                    var npc = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.NPC) as LogicNpcData;
                    if (npc == null || this.m_intArrayArg2.Size() < 3)
                        break;
                    playerAvatar.SetNpcStars(npc, this.m_intArrayArg2[0]);
                    playerAvatar.SetLootedNpcGold(npc, this.m_intArrayArg2[1]);
                    playerAvatar.SetLootedNpcElixir(npc, this.m_intArrayArg2[2]);
                    for (int i = 0; i < 3; i++)
                        playerAvatar.GetChangeListener().CommodityCountChanged(i, npc, this.m_intArrayArg2[i]);
                    break;
                }
                case LogicDebugActionType.SET_MISSION_COMPLETIONS:
                    if (this.m_globalIds.Size() != this.m_intArrayArg2.Size())
                        break;
                    for (int i = 0; i < this.m_globalIds.Size(); i++)
                    {
                        LogicData mission = LogicDataTables.GetDataById(this.m_globalIds[i], LogicDataType.MISSION, LogicDataType.CAPITAL_MISSION);
                        bool completed = this.m_intArrayArg2[i] != 0;
                        if (mission != null && playerAvatar.IsMissionCompleted(mission) != completed)
                        {
                            playerAvatar.SetMissionCompleted(mission, completed);
                            playerAvatar.GetChangeListener().CommodityCountChanged(0, mission, completed ? 1 : 0, 0);
                        }
                    }
                    level.GetMissionManager().DebugRefreshMissions();
                    break;
                case LogicDebugActionType.QUEUE_BATTLE_ACTION:
                    if (level.IsInCombatState())
                        level.GetGameMode().GetBattleActionManager().AddAction(1, 5000, null);
                    break;
                case LogicDebugActionType.SET_DAYS_SINCE_REENGAGEMENT:
                    level.GetReengagementManager().SetLastTimeReengaged(
                        LogicMath.Max(0, level.GetGameMode().GetCurrentTime() - 86400 * this.m_debugInt - 3600));
                    break;
                case LogicDebugActionType.RESET_REENGAGEMENT_90_DAYS:
                    level.m_lastPlayed = level.GetGameMode().GetCurrentTime() - 7779600;
                    level.GetGameListener()?.ReengagementTimeChanged(level.GetLastPlayed(), 7779600);
                    level.GetReengagementManager().SetLastTimeReengaged(0);
                    break;
                case LogicDebugActionType.ADD_STORED_CONSUMABLE:
                {
                    LogicData consumable = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.CONSUMABLE);
                    if (consumable != null && this.m_debugInt > 0)
                        level.GetIntermediateStorageManager().AddToIntermediateStorage(consumable, this.m_debugInt,
                            level.GetGameMode().GetCurrentTime() + 86400, 3);
                    break;
                }
                case LogicDebugActionType.DESTROY_RANDOM_BUILDINGS:
                {
                    if (!level.IsInCombatState() || level.GetBattleLog()?.GetBattleStarted() != true)
                        break;
                    LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
                    int chance = random.Rand(98);
                    LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        LogicHitpointComponent hp = buildings[i].GetHitpointComponent();
                        if (hp != null && hp.GetHitpoints() > 0 && random.Rand(100) <= chance)
                            hp.CauseDamage(hp.GetMaxHitpoints(), -1, null);
                    }
                    break;
                }
                case LogicDebugActionType.CLEAR_HERO_PETS:
                {
                    if (playerAvatar.GetPetShopLevel() < 0 || level.GetGameObjectManagerAt(0).GetPetShop() == null)
                        break;
                    LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
                    for (int i = 0; i < heroes.GetItemCount(); i++)
                    {
                        var hero = (LogicHeroData) heroes.GetItemAt(i);
                        if (hero.GetVillageType() == 0 && playerAvatar.GetHeroState(hero) != 0)
                            SetHeroPet(level, playerAvatar, hero, null);
                    }
                    break;
                }
                case LogicDebugActionType.SET_NEGATIVE_RESOURCES:
                case LogicDebugActionType.DEDUCT_RESOURCES:
                {
                    bool set = this.m_debugAction == LogicDebugActionType.SET_NEGATIVE_RESOURCES;
                    LogicDataTable resources = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                    for (int i = 0; i < resources.GetItemCount(); i++)
                    {
                        var resource = (LogicResourceData) resources.GetItemAt(i);
                        if (resource == LogicDataTables.GetDiamondsData() || resource == LogicDataTables.GetCapitalResourceData() ||
                            !resource.GetSupportNegativeBalances())
                            continue;
                        if (set)
                            playerAvatar.SetResourceCount(resource, -1000);
                        else
                            playerAvatar.CommodityCountChangeHelper(0, resource, -100);
                    }
                    int diamonds = playerAvatar.GetDiamonds();
                    int delta = set ? -1000 - diamonds : -100;
                    playerAvatar.SetDiamonds(diamonds + delta);
                    playerAvatar.GetChangeListener().FreeDiamondsAdded(delta, 3);
                    int capital = playerAvatar.GetCapitalResources();
                    delta = set ? -1000 - capital : -100;
                    playerAvatar.SetCapitalResources(capital + delta);
                    playerAvatar.GetChangeListener().CapitalResourceChanged(delta);
                    break;
                }
                case LogicDebugActionType.GRANT_EQUIPMENT:
                case LogicDebugActionType.REVOKE_EQUIPMENT:
                {
                    var item = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.CHARACTER_ITEM) as LogicCharacterItemData;
                    if (item == null)
                        break;
                    bool grant = this.m_debugAction == LogicDebugActionType.GRANT_EQUIPMENT;
                    if (playerAvatar.IsCharacterItemClaimed(item) != grant)
                    {
                        playerAvatar.CommodityCountChangeHelper(0, item, grant ? 1 : -1);
                        if (!grant)
                        {
                            playerAvatar.SetCharacterItemEquippedSlot(item, -1);
                            if (LogicDataPair.GetSecond(playerAvatar.GetCharacterItemEquippedCharacter(), item) is LogicHeroData hero)
                            {
                                playerAvatar.SetCharacterItemEquippedCharacter(item, null);
                                level.FillCharacterItemsWithDefault(hero);
                            }
                        }
                    }
                    level.GetOfferManager().RefreshStatus();
                    break;
                }
                case LogicDebugActionType.SELECT_NAMED_SKIN:
                {
                    var skin = LogicDataTables.GetTable(LogicDataType.SKIN).GetDataByName(this.m_debugString, null) as LogicSkinData;
                    if (skin?.GetCharacter() is not LogicCharacterData hero)
                        break;
                    if (!skin.IsDefaultSkin() && !level.HasSkin(skin))
                    {
                        level.AddSkin(skin);
                        level.GetOfferManager().RefreshStatus();
                    }
                    if (playerAvatar.GetSkin(hero) != skin)
                    {
                        playerAvatar.SetSkin(hero, skin);
                        playerAvatar.GetChangeListener().CommodityCountChanged(111, hero, skin.GetGlobalID());
                    }
                    break;
                }
                case LogicDebugActionType.SCRAMBLE_BASE:
                case LogicDebugActionType.SCRAMBLE_ARMY:
                    if (level.GetCapitalDistrict() != null || level.GetState() != 1 || level.GetVillageType() != 0)
                    {
                        string target = this.m_debugAction == LogicDebugActionType.SCRAMBLE_BASE ? "base" : "army";
                        level.GetGameListener().HudPrint($"Scramble {target} only works in the Home Village", true);
                    }
                    else if (playerAvatar != null)
                    {
                        int seed = (int) this.m_int64;
                        LogicRandom random = new LogicRandom(seed);
                        if (this.m_debugAction == LogicDebugActionType.SCRAMBLE_BASE)
                        {
                            ScrambleBase(level, this.m_debugInt - 1, random, seed);
                        }
                        else
                        {
                            ScrambleSuperLicences(level, random);
                            ScrambleHeroes(level, random);
                            level.GetGameListener().HudPrint($"Scrambled army seed {seed}", false);
                        }
                    }
                    break;
                case LogicDebugActionType.GIVE_EXPENDABLE_DRAGONS:
                case LogicDebugActionType.GIVE_EXPENDABLE_RAGE:
                case LogicDebugActionType.GIVE_EXPENDABLE:
                {
                    string name = this.m_debugAction switch
                    {
                        LogicDebugActionType.GIVE_EXPENDABLE_DRAGONS => "Dragon",
                        LogicDebugActionType.GIVE_EXPENDABLE_RAGE => "Rage",
                        _ => this.m_debugString
                    };
                    var data = (LogicExpendableCombatItemData) LogicDataTables.GetTable(LogicDataType.EXPENDABLE_COMBAT_ITEM).GetDataByName(name, null);
                    if (data == null)
                        break;
                    int count = 20;
                    int hours = 1;
                    int mask = 82;
                    if (this.m_debugAction == LogicDebugActionType.GIVE_EXPENDABLE)
                    {
                        count = this.m_debugInt;
                        if (this.m_intArrayArg2.Size() != 0)
                        {
                            if (this.m_intArrayArg2.Size() != 2)
                                break;
                            hours = this.m_intArrayArg2[0];
                            mask = this.m_intArrayArg2[1];
                        }
                        if (count <= 0 || hours < 1 || hours > 87600 || mask < 1 || mask > 65535)
                            break;
                    }
                    int now = level.GetGameMode().GetCurrentTime();
                    int expiresAt = now > int.MaxValue - hours * 3600 ? int.MaxValue : now + hours * 3600;
                    level.GetExpendableCombatItemManager().Add(data, count, expiresAt, mask, 3, 0);
                    break;
                }
                case LogicDebugActionType.CLEAR_EXPENDABLES:
                    level.GetExpendableCombatItemManager().Clear();
                    break;
                case LogicDebugActionType.EXPIRE_EXPENDABLES:
                    level.GetExpendableCombatItemManager().ExpireAll();
                    break;
                case LogicDebugActionType.PRINT_EXPENDABLES:
                {
                    var stockpile = level.GetExpendableCombatItemManager();
                    var entries = stockpile.GetEntries();
                    int now = level.GetGameMode().GetCurrentTime();
                    Debugger.Print($"Expendable: {entries.Size()} line(s) in the stockpile");
                    for (int i = 0; i < entries.Size(); i++)
                    {
                        var entry = entries[i];
                        int seconds = entry.GetExpiresAt() - now;
                        Debugger.Print($"  {entry.GetCount()} x {entry.GetData()?.GetName() ?? "?"}, expires in {seconds / 60} min, match type mask {entry.GetMatchTypeMask()}");
                    }
                    var pending = playerAvatar?.GetPendingExpendableConsumptions();
                    if (pending != null)
                    {
                        Debugger.Print($"Expendable: {pending.Size()} pending consumption(s) on the avatar");
                        for (int i = 0; i < pending.Size(); i++)
                            Debugger.Print($"  {pending[i].GetCount()} x {pending[i].GetData()?.GetName() ?? "?"} spent in match type {pending[i].GetLevel()}");
                    }
                    var cursors = stockpile.GetRefreshCursors();
                    Debugger.Print($"Expendable: {cursors.Size()} refresh cursor(s)");
                    for (int i = 0; i < cursors.Size(); i++)
                    {
                        var cursor = cursors[i];
                        string name = LogicDataTables.GetDataById(cursor.GetExpendableGlobalId())?.GetName() ?? "?";
                        Debugger.Print($"  event {cursor.GetEventId()}, {name}, last applied {(now - cursor.GetLastApplied()) / 60} min ago, event ends in {(cursor.GetEventEnd() - now) / 60} min");
                    }
                    break;
                }
                case LogicDebugActionType.TOGGLE_LEVEL_FLAG_1156:
                    level.SetValue1156(!level.GetValue1156());
                    break;
                case LogicDebugActionType.RESET_LEVEL_VALUE_1828:
                    level.SetDebugSelectedDefensiveLayout(-1);
                    break;
                case LogicDebugActionType.CYCLE_QUEEN_PROJECTILES:
                    LogicDebugCommand.CycleQueenProjectiles(level, playerAvatar);
                    break;
                case LogicDebugActionType.AVATAR_NOTIFICATION_872:
                    playerAvatar.GetChangeListener().DebugAvatarNotification();
                    break;
                case LogicDebugActionType.AVATAR_NOTIFICATION_880:
                    playerAvatar.GetChangeListener().DebugAvatarNotificationWithArgument(this.m_debugInt);
                    break;
                case LogicDebugActionType.REMOVE_STORED_CONSUMABLE:
                case LogicDebugActionType.HALVE_CONSUMABLE_DURATION:
                case LogicDebugActionType.HALVE_STORED_CONSUMABLE_EXPIRY:
                case LogicDebugActionType.ADJUST_CONSUMABLE_USES:
                {
                    var data = LogicDataTables.GetDataById(this.m_globalId, LogicDataType.CONSUMABLE) as LogicConsumableData;
                    if (data == null)
                        break;

                    LogicGameListener listener = level.GetGameListener();
                    switch (this.m_debugAction)
                    {
                        case LogicDebugActionType.REMOVE_STORED_CONSUMABLE when this.m_debugInt > 0:
                            int removed = level.GetIntermediateStorageManager().RemoveFromIntermediateStorage(data, this.m_debugInt);
                            listener.HudPrint($"Removed {removed} x {data.GetName()} from intermediate storage", false);
                            break;
                        case LogicDebugActionType.HALVE_CONSUMABLE_DURATION:
                            int seconds = level.GetConsumableManager().HalveDuration(data);
                            listener.HudPrint(seconds == -1 ? $"{data.GetName()} is not an activated consumable with a duration" :
                                $"Halved {data.GetName()} duration, {seconds} s left", seconds == -1);
                            break;
                        case LogicDebugActionType.HALVE_STORED_CONSUMABLE_EXPIRY:
                            int count = level.GetIntermediateStorageManager().HalveActivationExpiry(data, out int left);
                            listener.HudPrint(count == 0 ? $"No {data.GetName()} waiting in intermediate storage" :
                                $"Halved activation expiry of {count} x {data.GetName()}, {left} s left", count == 0);
                            break;
                        case LogicDebugActionType.ADJUST_CONSUMABLE_USES when this.m_debugInt != 0:
                            int uses = level.GetConsumableManager().AdjustUses(data, this.m_debugInt);
                            listener.HudPrint(uses == -1 ? $"{data.GetName()} is not an activated consumable with uses" :
                                $"Adjusted {data.GetName()} uses by {this.m_debugInt}, {uses} left", uses == -1);
                            break;
                    }
                    break;
                }
                case LogicDebugActionType.MAX_WAR_LEAGUE:
                    if (playerAvatar.IsInAlliance())
                        level.GetGameListener().WarLeagueTypeChanged(playerAvatar.GetAllianceId(), LogicDataTables.GetTable(LogicDataType.WAR_LEAGUE).GetItemCount() - 1);
                    break;
                case LogicDebugActionType.SET_DEBUG_REWARD:
                    level.GetRewardBoxManager().SetDebugReward(this.m_debugString, this.m_debugInt);
                    break;
                case LogicDebugActionType.DEPLOY_ALL_TROOPS_IN_ROWS:
                    LogicDebugCommand.DeployAllTroops(level);
                    break;
                case LogicDebugActionType.PARSE_ACTION_ARGUMENTS:
                    break;
                case LogicDebugActionType.SET_EVENT_VARIABLE:
                    if (this.m_intArrayArg2.Size() >= 2)
                    {
                        playerAvatar.SetVariableById(this.m_intArrayArg2[0], this.m_intArrayArg2[1]);
                        level.GetSeasonPassManager().ApplyPendingStamps();
                    }
                    break;
                case LogicDebugActionType.GIVE_ALL_EMOTES:
                case LogicDebugActionType.GIVE_EMOTE_SETS:
                {
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.EMOTE);
                    int set = 0;
                    if (this.m_debugAction == LogicDebugActionType.GIVE_EMOTE_SETS)
                    {
                        for (int i = 0; i < table.GetItemCount() && set == 0; i++)
                        {
                            set = ((LogicEmoteData) table.GetItemAt(i))?.GetSetID() ?? 0;
                            for (int j = 0; set != 0 && j < table.GetItemCount(); j++)
                            {
                                var item = (LogicEmoteData) table.GetItemAt(j);
                                if (item != null && item.GetSetID() == set && item.GetDefaultSet())
                                    set = 0;
                            }
                        }
                        if (set == 0)
                            break;
                    }
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        var item = (LogicEmoteData) table.GetItemAt(i);
                        if (item != null && (set == 0 || item.GetSetID() == set && !item.GetIsBonusEmote()))
                            level.GetEmoteManager().GiveEmote(item, 7, 0, 0);
                    }
                    break;
                }
                case LogicDebugActionType.CLEAR_EMOTES:
                    level.GetEmoteManager().ClearEmotes();
                    break;
                case LogicDebugActionType.GIVE_NAMED_EMOTE:
                    level.GetEmoteManager().GiveEmote(LogicDataTables.GetTable(LogicDataType.EMOTE).GetDataByName(this.m_debugString, null) as LogicEmoteData, 7, 0, 0);
                    break;
                case LogicDebugActionType.SET_ACHIEVEMENT_PROGRESS:
                    level.GetAchievementManager().DebugClaimLeagueAchievements(this.m_debugInt);
                    break;
                case LogicDebugActionType.RESET_ACHIEVEMENT_PROGRESS:
                    level.GetAchievementManager().DebugMigrateLeagueAchievements();
                    break;
                case LogicDebugActionType.EXTEND_LEGEND_SHIELD_ONE_HOUR:
                case LogicDebugActionType.SET_LEAGUE_SHIELD:
                {
                    LogicGameMode mode = level.GetGameMode();
                    int seconds = mode.GetLegendShieldRemainingSeconds();
                    int limit = LogicDataTables.GetGlobals().GetPersonalBreakLimitSeconds();
                    if (this.m_debugAction == LogicDebugActionType.SET_LEAGUE_SHIELD)
                    {
                        if (playerAvatar.GetLeagueTier() != LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER).GetItemCount() - 1 || seconds < 122)
                            break;
                        seconds /= 2;
                        mode.SetLegendShieldRemainingSeconds(seconds);
                        level.GetHome()?.GetChangeListener().LegendShieldActivated(seconds);
                        mode.SetPersonalBreakRemainingSeconds(limit + seconds);
                    }
                    else if (level.GetState() == 1)
                    {
                        seconds += 3600;
                        mode.SetLegendShieldRemainingSeconds(seconds);
                        mode.SetPersonalBreakRemainingSeconds(limit);
                        level.GetHome()?.GetChangeListener().LegendShieldActivated(seconds);
                    }
                    break;
                }
                case LogicDebugActionType.LOAD_RANKED_VILLAGE:
                case LogicDebugActionType.RESET_RANKED_SCORE:
                case LogicDebugActionType.INCREASE_RANKED_LEAGUE:
                case LogicDebugActionType.DECREASE_RANKED_LEAGUE:
                case LogicDebugActionType.MAX_RANKED_LEAGUE:
                case LogicDebugActionType.SET_RANKED_LEAGUE:
                    this.ChangeRankedLeague(level, playerAvatar);
                    break;
                case LogicDebugActionType.GIVE_SPARKY_STONE:
                    playerAvatar.CommodityCountChangeHelper(0, LogicDataTables.GetResourceByName("SparkyStone", null),
                        LogicDataTables.GetGlobalByName("MAX_PRESTIGE_RESOURCE_AMOUNT", null).GetNumberValue());
                    break;
                case LogicDebugActionType.GIVE_RANKED_PRESTIGE:
                {
                    LogicResourceData prestige = LogicDataTables.GetResourceByName("RankedPrestige", null);
                    int previous = playerAvatar.GetResourceCount(prestige);
                    int amount = LogicDataTables.GetTownHallLevel(playerAvatar.GetTownHallLevel()).GetRankedPrestigeCap();
                    playerAvatar.CommodityCountChangeHelper(0, prestige, amount);
                    playerAvatar.SetVariableById(209, playerAvatar.GetVariableById(209) + amount);
                    if (playerAvatar.GetResourceCount(prestige) > previous)
                        level.GetGameListener()?.RankedPrestigeAdded();
                    break;
                }
                case LogicDebugActionType.DESTROY_TROOP_TARGETS:
                {
                    if (!level.IsInCombatState() || level.GetBattleLog()?.GetBattleStarted() != true)
                        break;
                    LogicArrayList<LogicGameObject> units = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
                    LogicArrayList<LogicGameObject> targets = new LogicArrayList<LogicGameObject>();
                    for (int i = 0; i < units.Size(); i++)
                    {
                        var unit = (LogicCharacter) units[i];
                        if (!unit.IsAlive() || !unit.IsValidTarget272() || unit.IsPet() || unit.GetIsClonedUnit() ||
                            unit.GetSpawner() != null || unit.GetHitpointComponent()?.GetTeam() != 0)
                            continue;

                        LogicCombatComponent combat = unit.GetCombatComponent();
                        for (int j = 0; combat != null && j < 10; j++)
                        {
                            LogicGameObject target = combat.GetTarget(j);
                            if (target?.GetHitpointComponent()?.GetHitpoints() > 0 && targets.IndexOf(target) < 0)
                                targets.Add(target);
                        }
                    }
                    for (int i = 0; i < targets.Size(); i++)
                    {
                        LogicHitpointComponent hp = targets[i].GetHitpointComponent();
                        hp.CauseDamage(hp.GetMaxHitpoints(), -1, null);
                    }
                    Debugger.Print($"Destroyed {targets.Size()} troop/hero target(s)");
                    break;
                }
                case LogicDebugActionType.END_SEASONAL_DEFENSE:
                case LogicDebugActionType.RESTART_SEASONAL_DEFENSE:
                case LogicDebugActionType.RESET_SEASONAL_DEFENSE:
                {
                    bool end = this.m_debugAction == LogicDebugActionType.END_SEASONAL_DEFENSE;
                    if (!end)
                        level.GetSeasonalDefenseManager().DebugResetSeason(this.m_debugAction == LogicDebugActionType.RESET_SEASONAL_DEFENSE);

                    int now = level.GetGameMode().GetCurrentTime();
                    LogicArrayList<LogicCalendarEvent> events = level.GetCalendar().GetCalendarEvents();
                    for (int i = 0; i < events.Size(); i++)
                    {
                        LogicCalendarEvent entry = events[i];
                        if (entry.GetCalendarEventType() != LogicCalendarEventSeasonalDefense.EVENT_TYPE)
                            continue;
                        int duration = entry.GetEndTime() - entry.GetStartTime();
                        if (!end)
                        {
                            entry.SetStartTime(now);
                            if (entry.GetVisibleTime() != 0 && entry.GetVisibleTime() > now)
                                entry.SetVisibleTime(now);
                        }
                        entry.SetEndTime(end ? now : now + duration);
                        if (entry.GetVisibleEndTime() != 0 && entry.GetVisibleEndTime() < entry.GetEndTime())
                            entry.SetVisibleEndTime(entry.GetEndTime());
                        entry.TimesChanged();
                    }
                    break;
                }
                case LogicDebugActionType.GIVE_ONE_COLLECTION_BOX:
                case LogicDebugActionType.GIVE_TEN_COLLECTION_BOXES:
                {
                    LogicRandomRewardPoolData pool = level.GetCollectionItemManager().GetCurrentCardPool();
                    if (pool == null)
                        level.GetGameListener().HudPrint("No card pool for the current collection season", true);
                    else
                        level.GetRewardBoxManager().GiveBox(pool.GetName(), this.m_debugAction == LogicDebugActionType.GIVE_ONE_COLLECTION_BOX ? 1 : 10, 0, 0, 0, 2);
                    break;
                }
                case LogicDebugActionType.ADD_ALL_COLLECTION_ITEMS:
                case LogicDebugActionType.ADD_RANDOM_COLLECTION_ITEMS:
                case LogicDebugActionType.CLEAR_COLLECTION_ITEMS:
                {
                    LogicCollectionItemManager manager = level.GetCollectionItemManager();
                    LogicDataTable table = LogicDataTables.GetTable(LogicDataType.COLLECTION_ITEM);
                    var items = new LogicArrayList<LogicCollectionItemData>();
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        var item = (LogicCollectionItemData) table.GetItemAt(i);
                        if (this.m_debugAction == LogicDebugActionType.CLEAR_COLLECTION_ITEMS)
                            manager.RemoveItem(item, 1, manager.GetItemCount(item));
                        else if (manager.IsItemInCurrentSeason(item))
                            items.Add(item);
                    }
                    if (this.m_debugAction == LogicDebugActionType.CLEAR_COLLECTION_ITEMS)
                        level.GetGameListener().HudPrint("Cleared all collection items", false);
                    else if (items.Size() > 0)
                    {
                        if (this.m_debugAction == LogicDebugActionType.ADD_ALL_COLLECTION_ITEMS)
                        {
                            for (int i = 0; i < items.Size(); i++)
                                manager.AddItem(items[i], 8, 1);
                            level.GetGameListener().HudPrint("Added all collection items from current season", false);
                        }
                        else
                        {
                            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
                            for (int i = 0; i < this.m_debugInt; i++)
                                manager.AddItem(items[random.Rand(items.Size())], 8, 1);
                            level.GetGameListener().HudPrint($"Added {this.m_debugInt} random collection items from current season", false);
                        }
                    }
                    break;
                }
                case LogicDebugActionType.PLACE_RANDOM_DECORATIONS:
                    LogicDebugCommand.PlaceRandomDecorations(level, playerAvatar);
                    break;
                case LogicDebugActionType.QUEUE_BATTLE_OPTION:
                    if (level.IsInCombatState() && !level.GetGameMode().HasPendingBattleAction())
                        level.GetBattleOptionsManager().QueueDebugOption();
                    break;
                case LogicDebugActionType.RESET_VARIABLE_167:
                    playerAvatar.SetVariableById(167, 0);
                    LogicEventRewardTrackUtil.RefreshProspector(level);
                    break;
                case LogicDebugActionType.SELECT_CRAFTING_RESOURCE:
                    level.GetCraftingEventManager().SelectResource();
                    break;
                case LogicDebugActionType.GIVE_CRAFTING_PASS:
                    level.GetCraftingEventManager().DebugGivePass();
                    break;
                case LogicDebugActionType.GIVE_CRAFTING_MATERIALS:
                case LogicDebugActionType.CLEAR_CRAFTING_MATERIALS:
                case LogicDebugActionType.GIVE_CRAFTING_MATERIAL:
                {
                    LogicCraftingEventManager manager = level.GetCraftingEventManager();
                    LogicCalendarEventCrafting entry = manager.GetEvent();
                    bool single = this.m_debugAction == LogicDebugActionType.GIVE_CRAFTING_MATERIAL;
                    if (entry == null || playerAvatar == null || single && this.m_intArrayArg2.Size() < 2)
                        break;

                    int amount = single ? this.m_intArrayArg2[1] : this.m_debugInt <= 0 ? 1000 : this.m_debugInt;
                    for (int i = 0; i <= entry.GetCommonResourceCount(); i++)
                    {
                        LogicResourceData resource = i < entry.GetCommonResourceCount() ? entry.GetCommonResource(i) : entry.GetRareResource();
                        if (resource == null || single && resource.GetGlobalID() != this.m_intArrayArg2[0])
                            continue;
                        if (this.m_debugAction == LogicDebugActionType.CLEAR_CRAFTING_MATERIALS)
                        {
                            playerAvatar.SetResourceCount(resource, 0);
                            playerAvatar.GetChangeListener()?.CommodityCountChanged(0, resource, 0);
                        }
                        else
                        {
                            int grant = manager.ClampAmount(resource, amount);
                            if (grant > 0)
                                playerAvatar.CommodityCountChangeHelper(0, resource, grant, true);
                        }
                        if (single)
                            break;
                    }
                    break;
                }
                case LogicDebugActionType.RESET_HERO_TAVERN:
                {
                    LogicBuilding hall = level.GetGameObjectManagerAt(0).GetHeroTavern();
                    if (hall?.GetHeroTavernComponent() != null)
                        LogicDebugUtil.ResetHeroTavern(level, hall);
                    break;
                }
                case LogicDebugActionType.SET_DEFENSE_STRENGTH_PERCENT:
                    LogicDebugCommand.SetDefenseStrengthPercent(level, this.m_debugInt);
                    break;
                case LogicDebugActionType.GIVE_SEASON_PASS:
                    level.GetSeasonPassManager().SetPremium(true);
                    level.GetGameListener().SeasonPassGranted();
                    break;
                case LogicDebugActionType.REMOVE_SEASON_PASS:
                    level.GetSeasonPassManager().SetPremium(false);
                    break;
                case LogicDebugActionType.ADD_100_EVENT_POINTS:
                    level.GetSeasonPassManager().AddPoints(100);
                    break;
                case LogicDebugActionType.MAX_SEASON_PASS_PROGRESS:
                    level.GetSeasonPassManager().AddPoints(level.GetSeasonPassManager().GetMaximumPoints());
                    break;
                case LogicDebugActionType.ADD_SEASON_PASS_STAMP:
                    level.GetSeasonPassManager().AddStamp(4);
                    break;
                case LogicDebugActionType.FILL_SEASON_PASS_STAMP_CARDS:
                    level.GetSeasonPassManager().FillCards();
                    break;
                case LogicDebugActionType.MARK_SEASON_PASS_PURCHASED:
                    level.GetSeasonPassManager().MarkPurchased();
                    break;
                case LogicDebugActionType.END_ACTIVE_EVENT:
                {
                    int eventId = level.GetSeasonPassManager().GetEventId();
                    if (eventId != 0)
                        level.GetCalendar().RemoveCalendarEvent(eventId);
                    break;
                }
                case LogicDebugActionType.RESET_GUARDIANS:
                {
                    LogicGuardianManager manager = level.GetGuardianManager();
                    LogicArrayList<LogicGuardianData> guardians = manager.GetGuardians();
                    for (int i = 0; i < guardians.Size(); i++)
                        manager.CancelUpgrade(guardians[i]);
                    manager.Clear();
                    manager.Initialize();
                    level.GetGameObjectManagerAt(0).GetTownHall()?.GetListener()?.RefreshState();
                    break;
                }
                case LogicDebugActionType.RANDOMIZE_GUARDIAN:
                {
                    if (level.GetVillageType() != 0)
                        break;
                    var guardians = level.GetGuardianManager().GetGuardians();
                    if (guardians.Size() == 0)
                        break;
                    LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
                    LogicGuardianData data = guardians[random.Rand(guardians.Size())];
                    if (level.IsInHomeState() &&
                        level.GetGameObjectManager().GetGameObjectByID(data.GetGlobalID()) is LogicBuilding building &&
                        building.GetComponent(LogicComponentType.GUARDIAN) is LogicGuardianComponent component)
                    {
                        component.SetGuardian(data, level.GetActiveLayout(0), false);
                        building.GetListener()?.RefreshState();
                    }
                    break;
                }
                case LogicDebugActionType.CLAIM_CHAIN_OFFER_STEP:
                case LogicDebugActionType.CLAIM_CHAIN_OFFER:
                {
                    var manager = level.GetChainOfferManager();
                    if (level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicCalendarEventChainOffer.EVENT_TYPE) is LogicCalendarEventChainOffer offer)
                    {
                        for (int i = 0; i < offer.GetStepCount(); i++)
                        {
                            if (manager.IsClaimed(offer.GetId(), i))
                                continue;
                            LogicDeliverableBundle bundle = offer.GetDeliverables(i);
                            if (bundle?.GetDeliverableCount() >= 1)
                                LogicDeliveryHelper.Deliver(level, bundle.CloneFinal(level.GetPlayerAvatar()));
                            manager.StepPurchased(offer.GetId(), i, false);
                            if (this.m_debugAction == LogicDebugActionType.CLAIM_CHAIN_OFFER_STEP)
                                break;
                        }
                    }
                    break;
                }
            }

            return 0;
        }

        private static void SetHeroPet(LogicLevel level, LogicClientAvatar player, LogicHeroData hero, LogicPetData pet)
        {
            if (player.GetPet(hero, false) == pet)
                return;

            if (pet != null)
            {
                LogicHeroData previous = player.GetHeroForPet(pet);
                while (previous != null)
                {
                    player.SetPet(previous, 0);
                    player.GetChangeListener().CommodityCountChanged(112, previous, 0);
                    level.GetGameListener().OnPetChanged(previous, null);
                    previous = player.GetHeroForPet(pet);
                }
            }
            int id = pet?.GetGlobalID() ?? 0;
            player.SetPet(hero, id);
            player.GetChangeListener().CommodityCountChanged(112, hero, id);
            level.GetGameListener().OnPetChanged(hero, pet);
        }

        private int SetHeroPetAndEquipment(LogicLevel level, LogicClientAvatar player, LogicHeroData hero, LogicPetData pet)
        {
            if (this.m_globalIds.Size() != hero.GetItemSlotCount())
                return -16;

            for (int i = 0; i < this.m_globalIds.Size(); i++)
            {
                int id = this.m_globalIds[i];
                if (id > 0 && LogicDataTables.GetDataById(id, LogicDataType.CHARACTER_ITEM) == null)
                    return -17;
            }

            SetHeroPet(level, player, hero, pet);
            for (int i = 0; i < this.m_globalIds.Size(); i++)
            {
                int id = this.m_globalIds[i];
                LogicCharacterItemData item = id > 0 ? (LogicCharacterItemData) LogicDataTables.GetDataById(id) : null;
                LogicCharacterItemData current = player.GetEquippedCharacterItemInSlot(hero, i);
                if (current == item)
                    continue;
                if (current != null)
                    Unequip(hero, current, i);
                if (item == null)
                    continue;

                if (LogicDataPair.GetSecond(player.GetCharacterItemEquippedCharacter(), item) is LogicCharacterData previous)
                    Unequip(previous, item, player.GetCharacterItemEquippedSlot(item));

                player.SetCharacterItemEquippedCharacter(item, hero);
                player.SetCharacterItemEquippedSlot(item, i);
                player.GetChangeListener().CommodityCountChanged(2, item, hero.GetGlobalID());
                player.GetChangeListener().CommodityCountChanged(3, item, i);
                player.GetChangeListener().CharacterItemEquipped(hero, item, i);
                level.GetGameListener().OnCharacterItemEquipped(hero, item, i);
            }
            return 0;

            void Unequip(LogicCharacterData owner, LogicCharacterItemData item, int slot)
            {
                player.SetCharacterItemEquippedSlot(item, -1);
                player.SetCharacterItemEquippedCharacter(item, null);
                player.GetChangeListener().CommodityCountChanged(2, item, 0);
                player.GetChangeListener().CommodityCountChanged(3, item, -1);
                player.GetChangeListener().CharacterItemUnequipped(owner, item, slot);
                level.GetGameListener().CharacterItemUnequipped(owner, item, slot);
            }
        }

        private static void CycleQueenProjectiles(LogicLevel level, LogicClientAvatar avatar)
        {
            static bool OverridesProjectile(LogicArrayList<LogicSpecialAbilityData> abilities, LogicArrayList<int> levels)
            {
                for (int i = 0; i < (abilities?.Size() ?? 0); i++)
                {
                    int index = i < (levels?.Size() ?? 0) ? levels[i] : 0;
                    if (!string.IsNullOrEmpty(abilities[i]?.GetProjectileVisOverride(index)))
                        return true;
                }
                return false;
            }

            LogicHeroData queen = LogicDataTables.GetHeroByName("Archer Queen", null);
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            LogicArrayList<LogicCharacterItemData> choices = new LogicArrayList<LogicCharacterItemData>();
            choices.Add(null);
            int current = avatar.GetVariableById(173);
            int selected = 0;
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var item = (LogicCharacterItemData) table.GetItemAt(i);
                if (item.IsDeprecated() || !avatar.IsCharacterItemClaimed(item) || !item.IsAllowedForCharacter(queen))
                    continue;

                for (int j = 0; j < item.GetUpgradeLevelCount(); j++)
                {
                    if (!OverridesProjectile(item.GetMainAbilities(j), item.GetMainAbilityLevels(j)) &&
                        !OverridesProjectile(item.GetExtraAbilities(j), item.GetExtraAbilityLevels(j)))
                        continue;

                    if (item.GetGlobalID() == current)
                        selected = choices.Size();
                    choices.Add(item);
                    break;
                }
            }
            if (choices.Size() > 1)
            {
                LogicCharacterItemData item = choices[(selected + 1) % choices.Size()];
                avatar.SetVariableById(173, item?.GetGlobalID() ?? 0);
                level.GetGameListener().HudPrint($"AQ using {item?.GetName() ?? "skin"} projectiles", false);
            }
        }


        private void ChangeRankedLeague(LogicLevel level, LogicClientAvatar player)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
            int last = table.GetItemCount() - 1;
            int current = player.GetLeagueTier();
            int next = current;
            if (this.m_debugAction != LogicDebugActionType.LOAD_RANKED_VILLAGE)
            {
                if (current != last && player.GetDebugLeagueGroupId() != 0)
                    return;
                if (this.m_int64 > 0 && (player.GetDebugLeagueSignUp() >= this.m_int64 || player.GetDebugLeagueSeasonId() == this.m_int64))
                    return;
            }

            switch (this.m_debugAction)
            {
                case LogicDebugActionType.LOAD_RANKED_VILLAGE:
                    if (!string.IsNullOrEmpty(this.m_debugString))
                        LogicDebugUtil.LoadDebugJSON(level, this.m_debugString);
                    LogicDebugCommand.MaxUpgradeLevelsForTH(level);
                    current = next = this.m_debugInt;
                    level.GetLastSeenManager().SetLastSeen(5, next);
                    break;
                case LogicDebugActionType.INCREASE_RANKED_LEAGUE:
                    next = LogicMath.Max(current + 1, LogicDataTables.GetTownHallLevel(player.GetTownHallLevel()).GetLeagueTier());
                    break;
                case LogicDebugActionType.DECREASE_RANKED_LEAGUE:
                    next = current <= LogicDataTables.GetTownHallLevel(player.GetTownHallLevel()).GetLeagueTier() ? 0 : current - 1;
                    break;
                case LogicDebugActionType.MAX_RANKED_LEAGUE:
                    next = last;
                    break;
                case LogicDebugActionType.SET_RANKED_LEAGUE:
                    next = this.m_debugInt;
                    break;
            }
            if ((uint) next >= table.GetItemCount())
                return;

            bool loading = this.m_debugAction == LogicDebugActionType.LOAD_RANKED_VILLAGE;
            bool setting = this.m_debugAction == LogicDebugActionType.SET_RANKED_LEAGUE;
            if (!setting && !loading && next == current && this.m_debugAction != LogicDebugActionType.RESET_RANKED_SCORE)
                return;

            int score = player.GetScore();
            if (!setting)
                player.SetVariableFlag(32, !loading);
            player.SetLeagueTier(next);
            if (!setting)
            {
                if (next == last && current != next)
                    player.SetVariableFlag(128, false);
                player.SetScore(((LogicLeagueTierData) table.GetItemAt(next)).GetTrophyFloor());
            }
            player.GetChangeListener().LeagueTierChanged(next, 0);
            if (!setting && !loading)
                player.GetChangeListener().ScoreChanged(player.GetAllianceId(), player.GetScore() - score, 0, true, next, 0, 0, false, level.GetState());
            level.GetGameListener().LeagueTierChanged(current, next);
            if (!setting && !loading && player.GetDebugLeagueSeasonId() > 0)
                player.SetDebugLeaguePreviousSeasonId(player.GetDebugLeagueSeasonId());
        }


        // Both counts are fixed-width integers.
        public override void Decode(ByteStream stream)
        {
            this.m_debugAction = (LogicDebugActionType) stream.ReadInt();
            this.m_debugString = stream.ReadStringReference(900000);
            this.m_globalId = stream.ReadInt();
            this.m_debugInt = stream.ReadInt();
            this.m_int64 = stream.ReadVLong();
            this.m_globalIds = LogicDebugCommand.DecodeIntArray(stream, this.m_globalIds);
            this.m_intArrayArg2 = LogicDebugCommand.DecodeIntArray(stream, this.m_intArrayArg2);

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt((int) this.m_debugAction);
            encoder.WriteStringReference(this.m_debugString);
            encoder.WriteInt(this.m_globalId);
            encoder.WriteInt(this.m_debugInt);
            encoder.WriteVLong(this.m_int64);
            LogicDebugCommand.EncodeIntArray(encoder, this.m_globalIds);
            LogicDebugCommand.EncodeIntArray(encoder, this.m_intArrayArg2);

            base.Encode(encoder);
        }

        private static LogicArrayList<int> DecodeIntArray(ByteStream stream, LogicArrayList<int> previous)
        {
            int count = stream.ReadInt();
            if (count <= 0)
                return previous;

            LogicArrayList<int> values = new LogicArrayList<int>();

            for (int i = 0; i < count; i++)
            {
                values.Add(stream.ReadInt());
            }

            return values;
        }

        private static void EncodeIntArray(ChecksumEncoder encoder, LogicArrayList<int> values)
        {
            encoder.WriteInt(values.Size());

            for (int i = 0; i < values.Size(); i++)
            {
                encoder.WriteInt(values[i]);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.DEBUG;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_debugString = null;
            this.m_globalIds = null;
            this.m_intArrayArg2 = null;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());
            jsonObject.Put("dA", new LogicJSONNumber((int) this.m_debugAction));
            jsonObject.Put("gi", new LogicJSONNumber(this.m_globalId));
            jsonObject.Put("int", new LogicJSONNumber(this.m_debugInt));
            jsonObject.Put("int64", new LogicJSONNumber(this.m_int64));

            if (!string.IsNullOrEmpty(this.m_debugString))
            {
                Debugger.Warning("DebugCommand m_pString not saved for replay");
            }

            if (this.m_globalIds.Size() > 0)
            {
                Debugger.Warning("DebugCommand globalsID's not saved for replay");
            }

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicDebugCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            LogicJSONNumber debugActionObject = jsonRoot.GetJSONNumber("dA");

            if (debugActionObject != null)
            {
                this.m_debugAction = (LogicDebugActionType) debugActionObject.GetIntValue();
            }

            LogicJSONNumber globalIdNumber = jsonRoot.GetJSONNumber("gi");

            if (globalIdNumber != null)
            {
                this.m_globalId = globalIdNumber.GetIntValue();
            }

            LogicJSONNumber intArgNumber = jsonRoot.GetJSONNumber("int");

            if (intArgNumber != null)
            {
                this.m_debugInt = intArgNumber.GetIntValue();
            }

            this.m_int64 = jsonRoot.GetJSONNumber("int64")?.GetLongValue() ?? this.m_int64;
        }

        // Upgrades compare their end times against the new clock.
        private static void FastForward(LogicLevel level, LogicClientAvatar playerAvatar, int secs)
        {
            playerAvatar.SetVariableById(15, 0);
            level.GetGameMode().SetDebugFastForwardSecs(level.GetGameMode().GetDebugFastForwardSecs() + secs);
            level.GetGameMode().SetDebugFastForward(true);
            level.FastForwardTime(secs);
            level.GetGameMode().SetDebugFastForward(false);
        }

        private static void ChangeTrophyScore(LogicLevel level, LogicClientAvatar playerAvatar, int gain)
        {
            bool builder = level.GetVillageType() != 0;
            int previous = builder ? playerAvatar.GetBuilderBaseTrophies() : playerAvatar.GetScore();
            int score = LogicMath.Clamp(previous + gain, 0, 8000);
            if (builder)
            {
                playerAvatar.SetBuilderBaseTrophies(score);
                playerAvatar.GetChangeListener().DuelScoreChanged(playerAvatar.GetAllianceId(), score - previous, -1, false);
            }
            else
            {
                playerAvatar.SetScore(score);
                playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetAllianceId(), score - previous, 0, true,
                                                              playerAvatar.GetLeagueTier(), 0, 0, false, level.GetState());
            }
        }

        public static void AddUnits(LogicLevel level, int unitCount, int spellCount, bool requireDonation)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicCalendar calendar = level.GetCalendar();
            bool capital = level.GetCapitalDistrict() != null;
            bool directReplay = level.GetState() == 5;
            LogicDataTable characters = LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER);

            if (level.GetVillageType() == 1)
            {
                LogicRandom random = new LogicRandom(avatar.GetId().GetLowerInt());
                avatar.SetupBuilderBaseHeroSlot(calendar);
                LogicArrayList<LogicCharacterData> unlocked = new LogicArrayList<LogicCharacterData>();
                for (int i = 0; i < characters.GetItemCount(); i++)
                {
                    LogicCharacterData data = (LogicCharacterData) characters.GetItemAt(i);
                    if (data.GetVillageType() == 1 && !data.IsSecondaryTroop() && calendar.IsProductionEnabled(data) &&
                        data.IsUnlockedForProductionHouseLevel(level.GetGameObjectManager().GetHighestBuildingLevel(data.GetProductionHouseData()), level))
                    {
                        unlocked.Add(data);
                    }
                }

                if (unlocked.Size() > 0)
                {
                    LogicArrayList<LogicComponent> camps = level.GetComponentManagerById(1).GetComponents(LogicComponentType.VILLAGE2_UNIT);
                    for (int i = 0; i < camps.Size(); i++)
                    {
                        if (camps[i] is LogicVillage2UnitComponent camp)
                            camp.SetUnitType(unlocked[random.Rand(unlocked.Size())]);
                    }
                    level.GetGameListener()?.BuilderBaseUnitsChanged();
                }
                return;
            }

            for (int i = 0; i < characters.GetItemCount(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) characters.GetItemAt(i);
                if (data.IsSecondaryTroop() || !directReplay && !calendar.IsProductionEnabled(data) || data.GetVillageType() != level.GetVillageType() ||
                    requireDonation && (!data.CanBeDonated() || level.GetVillageType() != 0) ||
                    !directReplay && data.IsEnabledBySuperLicence() && LogicSuperLicenceData.FindLicenceGivingItem(data)?.IsEnabled(calendar) != true)
                    continue;

                avatar.SetCommodityCount(0, data, unitCount);
                avatar.GetChangeListener().CommodityCountChanged(0, data, unitCount);
                level.GetGameListener().DebugUnitsAdded();
            }

            LogicDataTable spells = LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL);
            for (int i = 0; i < spells.GetItemCount(); i++)
            {
                LogicSpellData data = (LogicSpellData) spells.GetItemAt(i);
                if ((directReplay || calendar.IsProductionEnabled(data)) && level.GetVillageType() == 0)
                {
                    int count = data.GetRecallHousing(0) > 0 ? 10 : spellCount;
                    avatar.SetCommodityCount(0, data, count);
                    avatar.GetChangeListener().CommodityCountChanged(0, data, count);
                    level.GetGameListener().DebugUnitsAdded();
                }
            }
        }

        private static void RemoveUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (level.GetVillageType() == 1)
            {
                avatar.GetBuilderBaseUnitSlots().Clear();
                LogicArrayList<LogicComponent> camps = level.GetComponentManagerById(1).GetComponents(LogicComponentType.VILLAGE2_UNIT);
                for (int i = 0; i < camps.Size(); i++)
                {
                    if (camps[i] is LogicVillage2UnitComponent camp)
                    {
                        camp.SetUnitType(null);
                        camp.GetParentListener()?.ExtraCharacterRemoveAll();
                    }
                }
                level.GetGameListener().BuilderBaseUnitsChanged();
                return;
            }

            foreach (int type in new[] { LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL,
                                        LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE })
            {
                LogicArrayList<LogicDataSlot> slots = avatar.GetCombatItemCount(type);
                for (int i = 0; i < slots.Size(); i++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) slots[i].GetData();
                    if (data.GetVillageType() == level.GetVillageType())
                        avatar.CommodityCountChangeHelper(0, data, -slots[i].GetCount());
                }
                level.GetGameObjectManager().GetUnitProduction(type)?.RemoveAllUnits();
            }

            level.GetComponentManager().DivideAvatarUnitsToStorages(level.GetVillageType());
            level.GetGameListener().DebugUnitsAdded();
        }

        private static void SetUnitLevels(LogicLevel level, bool max)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL, LogicDataType.PET })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);
                    if (data is LogicCharacterData character && character.IsSecondaryTroop() ||
                        data is LogicSpellData && !data.IsProductionEnabled() ||
                        data is LogicPetData && (data.IsDeprecated() || data.IsEnableByCalendar()))
                        continue;

                    int target = 0;
                    if (max)
                    {
                        int village = data.GetVillageType();
                        if (data is LogicPetData)
                            target = data.GetMaxUpgradeLevelForTownHallLevel(level.GetTownHallLevel(village));
                        else if (level.GetGameObjectManagerAt(village).GetLaboratory() is LogicBuilding lab)
                            target = data.GetMaxUpgradeLevelForLaboratoryLevel(lab.GetUpgradeLevel());
                    }

                    LogicDebugUtil.ChangeUnitUpgradeLevel(level, avatar, data, target - avatar.GetUnitUpgradeLevel(data));
                }
            }
        }

        private static void ChangeAllTroopsLevels(LogicLevel level, int delta)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterData troop = (LogicCharacterData) table.GetItemAt(i);
                if (troop.GetVillageType() == level.GetVillageType() && !troop.IsSecondaryTroop() && !troop.UseUpgradeLevelByTownHall())
                    LogicDebugUtil.ChangeUnitUpgradeLevel(level, level.GetPlayerAvatar(), troop, delta);
            }
        }

        private static void ChangeAllSpellLevels(LogicLevel level, int delta)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SPELL);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicSpellData spell = (LogicSpellData) table.GetItemAt(i);
                if (spell.GetVillageType() == level.GetVillageType() && !spell.UseUpgradeLevelByTownHall())
                    LogicDebugUtil.ChangeUnitUpgradeLevel(level, level.GetPlayerAvatar(), spell, delta);
            }
        }

        private static void ChangeAllPetLevels(LogicLevel level, int delta)
        {
            LogicUnitUpgradeComponent shop = level.GetGameObjectManager().GetPetShop()?.GetUnitUpgradeComponent();
            if (shop == null)
                return;
            if (shop.GetCurrentlyUpgradedUnit() != null)
                shop.CancelUpgrade();

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.PET);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicPetData pet = (LogicPetData) table.GetItemAt(i);
                if (pet.GetVillageType() == level.GetVillageType() && !pet.IsSecondaryTroop() && !pet.IsDeprecated() && !pet.IsEnableByCalendar())
                    level.GetPlayerAvatar().CommodityCountChangeHelper(1, pet, delta);
            }
        }

        private static void MaxFreeUnits(LogicLevel level, LogicClientAvatar playerAvatar)
        {
            foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL, LogicDataType.HERO })
            {
                LogicDataTable table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);
                    if (data.IsProductionEnabled() && data.GetVillageType() == level.GetVillageType())
                        playerAvatar.SetFreeUnitCount(data, 1000000, level);
                }
            }
        }

        // Rejected draws still advance the seed.
        private static void AddTroopsHelper(LogicLevel level, int troopType)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            int hallLevel = avatar.GetTownHallLevel();
            LogicTownhallLevelData hall = LogicDataTables.GetTownHallLevel(hallLevel);
            LogicBuildingData camp = LogicDataTables.GetBuildingByName("Army Camp", null) ?? LogicDataTables.GetBuildingByName("Troop Housing", null);
            LogicBuildingData workshop = LogicDataTables.GetBuildingByName("Siege Workshop", null) ?? LogicDataTables.GetBuildingByName("SiegeWorkshop", null);
            int campLevel = camp.GetMaxUpgradeLevelForTownHallLevel(hallLevel);
            int workshopLevel = workshop.GetMaxUpgradeLevelForTownHallLevel(hallLevel);
            int capacity = campLevel < 0 ? 0 : hall.GetUnlockedBuildingCount(camp) * camp.GetUnitStorageCapacity(campLevel);
            int siegeCapacity = workshopLevel < 0 ? 0 : hall.GetUnlockedBuildingCount(workshop) *
                workshop.GetCombatStorageCapacity(workshopLevel, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);

            LogicArrayList<LogicCharacterData> troops = new LogicArrayList<LogicCharacterData>();
            LogicArrayList<LogicCharacterData> machines = new LogicArrayList<LogicCharacterData>();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER);
            LogicGameObjectManager manager = level.GetGameObjectManager();
            int lab = manager.GetHighestBuildingLevel(LogicDataTables.GetLaboratoryData());
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) table.GetItemAt(i);
                avatar.SetUnitCount(data, 0);
                if (!level.GetCalendar().IsProductionEnabled(data) || data.GetVillageType() != level.GetVillageType())
                    continue;

                if (troopType == 2 && (data.IsFlying() || data.GetHousingSpace() != 1 || data.GetAttackerItemData(0).GetAttackRange(false) < 1500) ||
                    troopType == 3 && (data.GetHousingSpace() != 2 || !(data.GetAttackerItemData(0).GetPreferredTargetData() is LogicBuildingClassData target && target.IsWall())) ||
                    troopType == 4 && data.GetName() != "Witch")
                    continue;

                if (data.IsSecondaryTroop() || !data.IsUnlockedForProductionHouseLevel(manager.GetHighestBuildingLevel(data.GetProductionHouseData()), level) ||
                    !level.GetSuperLicencesManager().CouldBeAllowed(data))
                    continue;

                int upgrade = data.GetUpgradeLevelCount() - 1;
                while (upgrade > 0 && data.GetRequiredLaboratoryLevel(upgrade) > lab)
                    upgrade--;
                if (avatar == level.GetHomeOwnerAvatar() && avatar.GetUnitUpgradeLevel(data) != upgrade)
                    LogicDebugUtil.CancelUnitUpgrade(level, data);
                avatar.SetUnitUpgradeLevel(data, upgrade);
                if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                    machines.Add(data);
                else
                    troops.Add(data);
            }

            if (troops.Size() == 0)
                troops.Add((LogicCharacterData) table.GetItemAt(0));

            int min = int.MaxValue;
            for (int i = 0; i < troops.Size(); i++)
                min = LogicMath.Min(min, LogicGamePlayUtil.GetHousingSpace(troops[i], avatar.GetUnitUpgradeLevel(troops[i])));

            int licences = level.GetSuperLicencesManager().GetMaxActiveLicences();
            int free = capacity;
            while (free > 0)
            {
                LogicCharacterData troop = troops[random.Rand(troops.Size())];
                if (troop.IsEnabledBySuperLicence() && licences <= 0)
                    continue;
                int space = LogicGamePlayUtil.GetHousingSpace(troop, avatar.GetUnitUpgradeLevel(troop));
                if (free < space)
                {
                    if (free < min)
                        break;
                    continue;
                }

                LogicAttackerItemData attack = troop.GetAttackerItemData(0);
                int count = attack.GetDamage(0) < 0 ? random.Rand(3) + 1 :
                    attack.GetPreferredTargetData() is LogicBuildingClassData target && target.IsWall() ? random.Rand(16) + 4 :
                    capacity / space / 4 + 1;

                for (int i = 0; i < count && free >= space; i++)
                {
                    avatar.SetUnitCount(troop, avatar.GetUnitCount(troop) + 1);
                    free -= space;
                }
                if (troop.IsEnabledBySuperLicence())
                    licences--;
            }

            if (siegeCapacity > 0 && machines.Size() > 0)
            {
                int minSiege = int.MaxValue;
                for (int i = 0; i < machines.Size(); i++)
                    minSiege = LogicMath.Min(minSiege, machines[i].GetHousingSpace());
                if (minSiege <= siegeCapacity)
                {
                    LogicCharacterData machine;
                    do
                        machine = machines[random.Rand(machines.Size())];
                    while (machine.GetHousingSpace() > siegeCapacity);
                    avatar.SetUnitCount(machine, avatar.GetUnitCount(machine) + 1);
                }
            }
        }

        private static void GenerateArmyLoadouts(LogicLevel level)
        {
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicDebugCommand.GenerateArmyLoadout(level, level.GetActiveArmyLoadout(), random.Rand(1000));
            for (int i = 0; i < 8; i++)
                LogicDebugCommand.GenerateArmyLoadout(level, level.GetSavedArmyLoadouts()[i], random.Rand(1000));
            level.ApplyActiveArmyLoadout(false);
        }

        private static void RandomizeActiveArmyLoadout(LogicLevel level)
        {
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            level.SetActiveArmyLoadout(level.GetSavedArmyLoadouts()[random.Rand(8)], false);
            LogicDebugCommand.InsertEmptyHeroSlots(level, level.GetActiveArmyLoadout());
            level.ApplyActiveArmyLoadout(false);
        }

        private static void InsertEmptyHeroSlots(LogicLevel level, LogicArmyLoadout loadout)
        {
            LogicHeroTavernComponent tavern = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();
            if (tavern?.GetNumHeroSlots() >= 1)
                loadout.TryInsertEmptyHeroSlots(tavern.GetNumHeroSlots() - 1);
        }

        private static void GenerateArmyLoadout(LogicLevel level, LogicArmyLoadout loadout, int seed)
        {
            LogicAvatar avatar = level.GetHomeOwnerAvatar();
            LogicGameObjectManager manager = level.GetGameObjectManagerAt(0);
            LogicRandom random = new LogicRandom(seed);
            LogicArrayList<LogicArmySlot> castle = new LogicArrayList<LogicArmySlot>();
            for (int type = LogicArmySlotType.TROOP; type <= LogicArmySlotType.SPELL; type++)
            {
                int free = manager.GetUnitProduction(type)?.GetMaxArmyCapacity() ?? 0;
                int castleFree = avatar.GetAllianceCastleTotalCapacity(type);
                LogicDataTable table = LogicDataTables.GetTable(type == LogicArmySlotType.TROOP ? LogicDataType.CHARACTER : LogicDataType.SPELL);
                LogicArrayList<LogicArmySlot> slots = new LogicArrayList<LogicArmySlot>();
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    if (random.Rand(2) == 0)
                        continue;

                    LogicCombatItemData data = (LogicCombatItemData) table.GetItemAt(i);
                    if (data is LogicCharacterData character && (character.GetProductionQueueType() == 3 || character.IsSecondaryTroop()) ||
                        !level.GetCalendar().IsProductionEnabled(data) || !level.GetSuperLicencesManager().IsAllowed(data) ||
                        data.GetVillageType() != 0 || level.GetVillageType() != 0)
                        continue;

                    LogicBuilding house = manager.GetHighestBuilding(data.GetProductionHouseData());
                    if (house == null || !data.IsUnlockedForProductionHouseLevel(house.GetUpgradeLevel(), level))
                        continue;

                    // Roll troops before donations and spells afterwards.
                    int space = LogicGamePlayUtil.GetHousingSpace(data, avatar.GetUnitUpgradeLevel(data));
                    int count = type == LogicArmySlotType.TROOP ? random.Rand(free / space) : 0;
                    if (data.CanBeDonated() && !data.DisallowDonation(0, avatar.GetAllianceCastleLevel()))
                    {
                        int donations = random.Rand(castleFree / space);
                        if (donations > 0)
                        {
                            castle.Add(new LogicClanCastleArmySlot(data, donations, avatar.GetUnitUpgradeLevel(data)));
                            castleFree -= donations * space;
                        }
                    }
                    if (type == LogicArmySlotType.SPELL)
                        count = random.Rand(free / space);
                    if (count > 0 && free >= count * space)
                    {
                        slots.Add(LogicArmySlot.TryCreate(type, data, count, 0));
                        free -= count * space;
                        if (free == 0)
                            break;
                    }
                }
                loadout.SetSlots(type, slots);
            }
            loadout.SetSlots(LogicArmySlotType.CLAN_CASTLE, castle);

            LogicArrayList<LogicData> lineUp = avatar.GetHomeVillageHeroLineUp();
            LogicArrayList<LogicArmySlot> heroes = new LogicArrayList<LogicArmySlot>();
            for (int i = 0; i < lineUp.Size(); i++)
            {
                if (lineUp[i] is not LogicHeroData hero || hero.GetVillageType() != 0)
                    continue;

                heroes.Add(LogicHeroArmySlot.CreateFromAvatar(avatar, hero));
            }
            if (heroes.Size() > 0)
                loadout.SetSlots(LogicArmySlotType.HERO, heroes);
            LogicDebugCommand.InsertEmptyHeroSlots(level, loadout);
        }

        private static void RandomizeSelectedOffensiveHeroes(LogicLevel level, int seed)
        {
            if (level.GetVillageType() != 0)
                return;

            LogicHeroTavernComponent hall = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();
            if (hall == null || hall.GetNumHeroSlots() == 0 || hall.GetHeroes56().Size() == 0)
                return;

            int slots = hall.GetNumHeroSlots();
            LogicRandom random = new LogicRandom(seed);
            int start = LogicMath.Clamp(random.Rand(hall.GetHeroes56().Size() - slots + 1), 0, 1000);
            hall.ClearAttackingLineup();
            for (int i = 0; i < slots && start + i < hall.GetHeroes56().Size(); i++)
                new LogicSwapOffensiveHeroCommand(hall.GetHeroes56()[start + i], i).Execute(level);
        }

        private static int LoadtestSetupHeroTavern(LogicLevel level, int seed)
        {
            if (level.GetVillageType() != 0)
                return -1;

            LogicArrayList<LogicDataSlot> pending = level.GetUnplacedBuildings();
            LogicBuildingData hall = null;
            int upgrade = -1;
            for (int i = 0; i < pending.Size(); i++)
            {
                if (pending[i].GetData() is LogicBuildingData building && building.IsHeroTavern())
                {
                    hall = building;
                    upgrade = pending[i].GetCount();
                }
            }
            if (hall == null)
                return -2;

            int width = hall.GetWidth();
            int height = hall.GetHeight();
            int stage = level.GetCurrentStage();
            for (int x = 0; x <= level.GetWidthInTiles(0) - width; x++)
            {
                for (int y = 0; y <= level.GetHeightInTiles(0) - height; y++)
                {
                    if (!level.IsValidPlaceForBuilding(x, y, stage, width, height, null))
                        continue;

                    if (new LogicPlacePendingBuildingCommand(hall, upgrade, x, y, stage).Execute(level) != 0)
                        return -4;
                    if (new LogicVisitHeroTavernCommand().Execute(level) != 0)
                        return -5;

                    LogicDebugCommand.RandomizeSelectedOffensiveHeroes(level, seed);
                    return 0;
                }
            }
            return -3;
        }

        private static bool CanDeployUnit(LogicTileMap map, int x, int y, LogicVector2 position)
        {
            LogicTile tile = map.GetTile(x, y);
            if (tile == null)
                return false;

            position.m_x = x << 9;
            position.m_y = y << 9;
            return (tile.IsPassable() && map.IsValidAttackPos(x, y) ||
                    map.GetNearestPassablePosition(position.m_x, position.m_y, position, 512, null)) &&
                   map.IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8);
        }

        private static void LoadTestDeployControllableHero(LogicLevel level)
        {
            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            if (trainer == null)
                return;

            LogicTileMap map = level.GetTileMap(0);
            LogicArrayList<LogicUnitSlot> army = trainer.GetFixedArmyUnits();
            LogicVector2 position = new LogicVector2();
            int width = level.GetWidth() >> 9;
            int height = level.GetHeight() >> 9;
            for (int i = 0; i < army.Size(); i++)
            {
                LogicUnitSlot slot = army[i];
                for (int n = slot.GetCount(); n > 0; n--)
                {
                    int x = 0;
                    int y = 0;
                    while (x < width && !map.IsValidAttackPos(x, y))
                    {
                        if (++y == height)
                        {
                            y = 0;
                            x++;
                        }
                    }

                    if (x == width || !LogicDebugCommand.CanDeployUnit(map, x, y, position) || slot.GetCount() < 1)
                        continue;

                    if (level.GetGameMode().IsInAttackPreparationMode())
                        level.GetGameMode().EndAttackPreparation();
                    if (slot.GetData() is LogicHeroData hero && !level.IsAttackerHeroPlaced(hero))
                        new LogicPlaceHeroCommand(hero, position.m_x, position.m_y).Execute(level);
                }
            }
        }

        private static void LoadTestMoveControllableHero(LogicLevel level)
        {
            LogicCharacter hero = level.GetGameObjectManager().GetControlledHero();
            if (hero == null)
                return;

            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            int dx = random.Rand(2) << 9;
            int dy = random.Rand(2) << 9;
            if (random.Rand(2) != 0)
                dx = -dx;
            if (random.Rand(2) != 0)
                dy = -dy;
            new LogicMoveControlledCommand(hero.GetX() + dx, hero.GetY() + dy).Execute(level);
        }

        private static void LoadTestDeployUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicGameMode mode = level.GetGameMode();
            int width = level.GetWidth() >> 9;
            int height = level.GetHeight() >> 9;
            int left = random.Rand(255) >= 128 ? width - 3 : 0;
            bool transpose = random.Rand(255) >= 128;
            LogicVector2 position = new LogicVector2();
            LogicTileMap map = level.GetTileMap(0);

            bool FindPosition()
            {
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    int x = transpose ? random.Rand(height) : left + random.Rand(3);
                    int y = transpose ? left + random.Rand(3) : random.Rand(height);
                    if (LogicDebugCommand.CanDeployUnit(map, x, y, position))
                        return true;
                }
                return false;
            }

            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            if (trainer != null)
            {
                LogicArrayList<LogicUnitSlot> army = trainer.GetFixedArmyUnits();
                bool siege = false;
                for (int i = 0; i < army.Size(); i++)
                {
                    LogicUnitSlot slot = army[i];
                    if (slot.GetData() is not LogicCharacterData data || data.GetVillageType() != level.GetVillageType())
                        continue;

                    siege |= data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
                    for (int n = slot.GetCount(); n > 0; n--)
                    {
                        if (!FindPosition() || slot.GetCount() < 1)
                            continue;

                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        if (data is LogicHeroData hero)
                        {
                            if (!level.IsAttackerHeroPlaced(hero))
                            {
                                level.SetAttackerHeroPlaced(hero, LogicPlaceHeroCommand.PlaceHero(avatar, hero, level, position.m_x, position.m_y,
                                                                                               slot.GetLevel(), trainer, null, 0));
                            }
                        }
                        else
                        {
                            LogicPlaceAttackerCommand.PlaceAttacker(avatar, data, level, position.m_x, position.m_y);
                        }
                    }
                }
                if (!siege && level.GetBattleLog()?.GetFirstSiegeMachine() == null && trainer.GetFixedArmyHasAllianceTroops() && FindPosition())
                {
                    LogicAlliancePortalData portal = LogicDataTables.GetAlliancePortalData("Portal", null);
                    if (portal != null)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        LogicPlaceAlliancePortalCommand.PlaceAlliancePortal(level, portal, position.m_x, position.m_y);
                    }
                }
                return;
            }

            LogicArrayList<LogicDataSlot> spells = avatar.GetSpells();
            for (int i = 0; i < spells.Size(); i++)
            {
                LogicSpellData data = (LogicSpellData) spells[i].GetData();
                for (int n = spells[i].GetCount(); n > 0; n--)
                {
                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    int x = width / 4 + random.Rand(3 * width / 4 - width / 4);
                    int y = height / 4 + random.Rand(3 * height / 4 - height / 4);
                    LogicCastSpellCommand.CastSpell(avatar, data, false, 0, level, x << 9, y << 9);
                }
            }

            LogicArrayList<LogicDataSlot> units = avatar.GetUnits();
            for (int i = 0; i < units.Size(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) units[i].GetData();
                if (data.GetVillageType() != level.GetVillageType())
                    continue;

                for (int n = units[i].GetCount(); n > 0; n--)
                {
                    if (!FindPosition() || avatar.GetUnitCount(data) < 1)
                        continue;

                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    LogicPlaceAttackerCommand.PlaceAttacker(avatar, data, level, position.m_x, position.m_y);
                }
            }

            if (level.GetVillageType() == 0 && avatar.HasAllianceCastle() &&
                (avatar.GetAllianceCastleUsedCapacity() > 0 || avatar.GetAllianceCastleUsedSiegeMachineCapacity() > 0) && FindPosition())
            {
                if (avatar.GetAllianceCastleUsedSiegeMachineCapacity() < 1)
                {
                    LogicAlliancePortalData portal = LogicDataTables.GetAlliancePortalData("Portal", null);
                    if (portal != null)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        LogicPlaceAlliancePortalCommand.PlaceAlliancePortal(level, portal, position.m_x, position.m_y);
                    }
                }
                else if (avatar.GetAllianceSiegeUnitData(0)?.GetData() is LogicCharacterData siege)
                {
                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    LogicPlaceAttackerCommand.PlaceAttacker(avatar, siege, level, position.m_x, position.m_y, true);
                }
            }

            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                if (hero.GetVillageType() != level.GetVillageType() || !avatar.IsHeroAvailableForAttack(hero, level.CanDeployUpgradingHeroes()) ||
                    level.IsAttackerHeroPlaced(hero) || !FindPosition())
                    continue;

                if (mode.IsInAttackPreparationMode())
                    mode.EndAttackPreparation();
                int upgrade = avatar.GetUnitUpgradeLevelWithBooster(hero);
                level.SetAttackerHeroPlaced(hero, LogicPlaceHeroCommand.PlaceHero(avatar, hero, level, position.m_x, position.m_y,
                                                                                upgrade, null, null, 0));
            }
            if (level.IsBorrowedArmyAttack())
                level.CheckForReengagementReinforcements();
        }

        private static void DeployAllTroops(LogicLevel level)
        {
            if (level.GetVillageType() != 0)
                return;

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicGameMode mode = level.GetGameMode();
            int width = level.GetWidth() >> 9;
            int height = level.GetHeight() >> 9;
            int cursor = 0;
            LogicVector2 position = new LogicVector2();
            LogicTileMap map = level.GetTileMap(0);

            bool FindPosition()
            {
                for (int i = 0; i < width * 3; i++)
                {
                    int tile = cursor;
                    cursor = (cursor + 1) % (width * 3);
                    if (LogicDebugCommand.CanDeployUnit(map, tile % width, height - 1 - tile / width, position))
                        return true;
                }
                return false;
            }

            int remaining = LogicDataTables.GetTownHallLevel(avatar.GetTownHallLevel()).GetMaxHousingSpace();
            LogicArrayList<LogicDataSlot> units = avatar.GetUnits();
            for (int i = 0; i < units.Size(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) units[i].GetData();
                if (data.GetVillageType() != 0)
                    continue;

                int space = LogicGamePlayUtil.GetHousingSpace(data, avatar.GetUnitUpgradeLevelWithBooster(data));
                for (int n = units[i].GetCount(); n > 0 && remaining >= space; n--)
                {
                    if (!FindPosition() || avatar.GetUnitCount(data) < 1)
                        break;
                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    LogicPlaceAttackerCommand.PlaceAttacker(avatar, data, level, position.m_x, position.m_y);
                    remaining -= space;
                }
            }

            if (level.GetVillageType() == 0 && avatar.HasAllianceCastle() &&
                (avatar.GetAllianceCastleUsedCapacity() > 0 || avatar.GetAllianceCastleUsedSiegeMachineCapacity() > 0) && FindPosition())
            {
                if (avatar.GetAllianceCastleUsedSiegeMachineCapacity() < 1)
                {
                    LogicAlliancePortalData portal = LogicDataTables.GetAlliancePortalData("Portal", null);
                    if (portal != null)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        LogicPlaceAlliancePortalCommand.PlaceAlliancePortal(level, portal, position.m_x, position.m_y);
                    }
                }
                else if (avatar.GetAllianceSiegeUnitData(0)?.GetData() is LogicCharacterData siege)
                {
                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    LogicPlaceAttackerCommand.PlaceAttacker(avatar, siege, level, position.m_x, position.m_y, true);
                }
            }

            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                if (hero.GetVillageType() != level.GetVillageType() || !avatar.IsHeroAvailableForAttack(hero, level.CanDeployUpgradingHeroes()) ||
                    level.IsAttackerHeroPlaced(hero) || !FindPosition())
                    continue;

                if (mode.IsInAttackPreparationMode())
                    mode.EndAttackPreparation();
                int upgrade = avatar.GetUnitUpgradeLevelWithBooster(hero);
                level.SetAttackerHeroPlaced(hero, LogicPlaceHeroCommand.PlaceHero(avatar, hero, level, position.m_x, position.m_y,
                                                                                upgrade, null, null, 0));
            }

            LogicArrayList<LogicDataSlot> spells = avatar.GetSpells();
            for (int i = 0; i < spells.Size(); i++)
            {
                LogicSpellData data = (LogicSpellData) spells[i].GetData();
                for (int n = spells[i].GetCount(); n > 0; n--)
                {
                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    LogicCastSpellCommand.CastSpell(avatar, data, false, 0, level, (width / 2) << 9, (height / 2) << 9);
                }
            }
            if (level.IsBorrowedArmyAttack())
                level.CheckForReengagementReinforcements();
        }

        private static void LoadTestDeployClanCapitalUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicCompoundArea areas = level.GetCapitalDistrict().GetDeployArea();
            LogicVector2 position = new LogicVector2();
            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicArrayList<LogicUnitSlot> fixedArmy = trainer?.GetFixedArmyUnits();
            LogicArrayList<LogicDataSlot> units = avatar.GetUnits();
            if (areas.Size() == 0)
                return;

            for (int i = 0; i < (fixedArmy?.Size() ?? units.Size()); i++)
            {
                LogicData item = fixedArmy != null ? fixedArmy[i].GetData() : units[i].GetData();
                if (item is not LogicCharacterData data || data.GetDataType() != LogicDataType.CAPITAL_CHARACTER)
                    continue;

                int count = fixedArmy != null ? fixedArmy[i].GetCount() : units[i].GetCount();
                for (int n = 0; n < count; n++)
                {
                    for (int attempt = 0; attempt < 10; attempt++)
                    {
                        LogicRect area = areas[random.Rand(areas.Size())];
                        int x = area.GetStartX() + random.Rand(area.GetEndX() - area.GetStartX());
                        int y = area.GetStartY() + random.Rand(area.GetEndY() - area.GetStartY());
                        if (!LogicDebugCommand.CanDeployUnit(level.GetTileMap(0), x, y, position))
                            continue;

                        if (fixedArmy == null || fixedArmy[i].GetCount() > 0)
                        {
                            if (level.GetGameMode().IsInAttackPreparationMode())
                                level.GetGameMode().EndAttackPreparation();
                            LogicPlaceAttackerCommand.PlaceAttacker(avatar, data, level, position.m_x, position.m_y);
                        }
                        break;
                    }
                }
            }
        }

        private static void LoadTestDeployBuilderBaseUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicGameMode mode = level.GetGameMode();
            int height = level.GetHeight() >> 9;
            int left = random.Rand(100) < 50 ? (level.GetWidth() >> 9) - 3 : 0;
            bool transpose = random.Rand(100) < 50;
            LogicTileMap map = level.GetTileMap(level.GetStage());
            LogicVector2 position = new LogicVector2();
            LogicDataTable slots = LogicDataTables.GetTable(LogicDataType.BB_UNIT_SLOT);
            for (int i = 0; i < slots.GetItemCount(); i++)
            {
                LogicBuilderBaseUnitSlot slot = avatar.GetBuilderBaseUnitSlot(slots.GetItemAt(i));
                if (slot == null)
                    continue;

                for (int attempt = 0; attempt < 10; attempt++)
                {
                    int x = transpose ? random.Rand(height) : left + random.Rand(3);
                    int y = transpose ? left + random.Rand(3) : random.Rand(height);
                    if (!LogicDebugCommand.CanDeployUnit(map, x, y, position))
                        continue;

                    int count = slot.UnitCount;
                    if (slot.IsHeroSlot())
                    {
                        if (count > 0)
                        {
                            if (slot.Unit is LogicHeroData hero && avatar.IsHeroAvailableForAttack(hero, level.CanDeployUpgradingHeroes()))
                            {
                                int upgrade = avatar.GetUnitUpgradeLevelWithBooster(hero);
                                if (mode.IsInAttackPreparationMode())
                                    mode.EndAttackPreparation();
                                level.SetAttackerHeroPlaced(hero, LogicPlaceHeroCommand.PlaceHero(avatar, hero, level, position.m_x, position.m_y,
                                                                                               upgrade, null, slot, 0));
                            }
                            break;
                        }

                        bool placed = false;
                        LogicArrayList<LogicCharacter> characters = slot.GetUnits();
                        for (int j = 0; j < characters.Size(); j++)
                        {
                            LogicCharacter unit = characters[j];
                            if (unit.GetData() != slot.Unit || !unit.GetRecalled() || unit.IsRedeploying() || !unit.IsAlive())
                                continue;

                            if (mode.IsInAttackPreparationMode())
                                mode.EndAttackPreparation();
                            unit.SetStage(level.GetStage());
                            unit.SetInitialPosition(position.m_x, position.m_y);
                            unit.DeployRecalled(0);
                            unit.GetCombatComponent().RefreshTarget(true);
                            LogicPlaceHeroCommand.OnHeroDeploy(unit, level);
                            level.SetAttackerHeroPlaced((LogicHeroData) unit.GetData(), unit);
                            level.GetBattleLog().IncrementDeployedAttackerUnits(unit.GetCharacterData(), 1);
                            level.GetBattleLog().SetCombatItemLevel(unit.GetData(), unit.GetUpgradeLevel());
                            level.GetGameListener().RecalledAttackerPlaced(slot);
                            placed = true;
                        }
                        if (placed)
                            break;
                        continue;
                    }

                    while (slot.GetHighestHPRecalledUnit() is LogicCharacter recalled)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        recalled.SetStage(level.GetStage());
                        recalled.SetInitialPosition(position.m_x, position.m_y);
                        recalled.DeployRecalled(0);
                        recalled.GetCombatComponent().RefreshTarget(true);
                        level.GetBattleLog().IncrementDeployedAttackerUnits(recalled.GetCharacterData(), 1);
                        level.GetBattleLog().SetCombatItemLevel(recalled.GetData(), recalled.GetUpgradeLevel());
                        level.GetGameListener().RecalledAttackerPlaced(slot);
                    }

                    if (count > 0)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        for (int n = 0; n < count; n++)
                            LogicPlaceAttackerCommand.PlaceAttacker(avatar, (LogicCharacterData) slot.Unit, level, position.m_x, position.m_y, false, slot);
                    }
                    break;
                }
            }
        }

        private static void LoadTestStartOfferPurchase(LogicLevel level)
        {
            LogicArrayList<LogicOffer> offers = level.GetOfferManager().GetActiveOffers();
            if (offers == null)
                return;

            LogicArrayList<LogicOffer> available = new LogicArrayList<LogicOffer>();
            for (int i = 0; i < offers.Size(); i++)
            {
                if (offers[i].IsAvailable())
                    available.Add(offers[i]);
            }

            if (available.Size() > 0)
            {
                int index = level.GetLogicTime().GetTick() % available.Size();
                LogicStartOfferPurchaseCommand.StartPurchase(level, available[index].GetUid(), false);
            }
        }

        private static void ChangeAntiSpamCooldown(LogicLevel level, int variableId, int seconds)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            int until = LogicMath.Max(avatar.GetVariableById(variableId), level.GetGameMode().GetCurrentTime());
            avatar.SetVariableById(variableId, until + seconds);
        }

        private static void AddAllResources(LogicLevel level, int percent)
        {
            if (level.GetVillageType() != 0)
            {
                SetResourcePercent(level, LogicDataTables.GetGold2Data(), percent);
                SetResourcePercent(level, LogicDataTables.GetElixir2Data(), percent);
                return;
            }

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            SetResourcePercent(level, LogicDataTables.GetGoldData(), percent);
            SetResourcePercent(level, LogicDataTables.GetElixirData(), percent);
            if (avatar.IsDarkElixirUnlocked())
                SetResourcePercent(level, LogicDataTables.GetDarkElixirData(), percent);

            if (avatar.GetBlacksmithLevel() >= 1)
            {
                SetResourcePercent(level, LogicDataTables.GetCommonOreData(), percent);
                SetResourcePercent(level, LogicDataTables.GetRareOreData(), percent);
                SetResourcePercent(level, LogicDataTables.GetEpicOreData(), percent);
            }
        }

        private static void SetResourcePercent(LogicLevel level, LogicResourceData data, int percent)
        {
            long cap = level.GetPlayerAvatar().GetResourceCap(data);
            SetResourceValue(level, data, (int) (cap * LogicMath.Clamp(percent, 0, 10000) / 10000));
        }

        private static void SetResourceValue(LogicLevel level, LogicResourceData data, int value)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            avatar.CommodityCountChangeHelper(0, data, value - avatar.GetResourceCount(data), true);
        }

        private static void ScrambleSuperLicences(LogicLevel level, LogicRandom random)
        {
            var manager = level.GetSuperLicencesManager();
            manager.RemoveAllLicences();
            var candidates = new List<LogicSuperLicenceData>();
            var table = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                if (table.GetItemAt(i) is LogicSuperLicenceData data && !manager.HasActiveLicence(data) &&
                    !manager.IsCurrentlyActivatedFromEvent(data) && data.IsEnabled(level.GetCalendar()) && manager.MeetsLicenceUnlockRestriction(data))
                    candidates.Add(data);
            }

            int max = LogicMath.Min(3, LogicMath.Min(candidates.Count, manager.GetMaxActiveLicences()));
            int count = random.Rand(max + 1);
            for (int i = candidates.Count; i > 1; i--)
            {
                int index = random.Rand(i);
                (candidates[index], candidates[i - 1]) = (candidates[i - 1], candidates[index]);
            }

            for (int i = 0; i < count; i++)
                manager.AddLicence(candidates[i]);
            level.GetGameListener().HudPrint($"Scramble super licences: {manager.GetActiveLicenceCount()}/{max}", false);
        }

        private static void ScrambleHeroes(LogicLevel level, LogicRandom random)
        {
            var tavern = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();
            if (tavern != null && tavern.GetNumHeroSlots() > 0 && tavern.GetHeroes56().Size() > 0)
            {
                var player = level.GetPlayerAvatar();
                var heroes = new List<LogicHeroData>();
                for (int i = 0; i < tavern.GetHeroes56().Size(); i++)
                    heroes.Add(tavern.GetHeroes56()[i]);
                for (int i = heroes.Count; i > 1; i--)
                {
                    int index = random.Rand(i);
                    (heroes[index], heroes[i - 1]) = (heroes[i - 1], heroes[index]);
                }

                var pets = new List<LogicPetData>();
                var table = LogicDataTables.GetTable(LogicDataType.PET);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    if (table.GetItemAt(i) is LogicPetData pet && !pet.IsDeprecated() && !pet.IsSecondaryTroop() &&
                        !pet.IsEnableByCalendar() && pet.GetVillageType() == 0 && pet.GetRequiredLaboratoryLevel(0) <= player.GetPetShopLevel())
                        pets.Add(pet);
                }
                for (int i = pets.Count; i > 1; i--)
                {
                    int index = random.Rand(i);
                    (pets[index], pets[i - 1]) = (pets[i - 1], pets[index]);
                }

                int nextPet = 0;
                LogicPetData petInTraining = null;
                var used = new HashSet<LogicData>();
                var army = level.GetActiveArmyLoadout();
                army.TryInsertEmptyHeroSlots(tavern.GetNumHeroSlots() - 1);
                for (int i = 0; i < heroes.Count && i < tavern.GetNumHeroSlots(); i++)
                {
                    var hero = heroes[i];
                    int petRoll = nextPet < pets.Count ? random.Rand(4) : 0;
                    var pet = petRoll != 0 ? pets[nextPet++] : null;
                    if (petRoll == 1)
                        petInTraining ??= pet;
                    var items = new List<LogicCharacterItemData>();
                    table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
                    for (int j = 0; j < table.GetItemCount(); j++)
                    {
                        if (table.GetItemAt(j) is LogicCharacterItemData item && LogicHeroArmySlot.IsItemDataAllowedForHero(item, hero) &&
                            (hero.GetDefaultItems().IndexOf(item) >= 0 || player.IsCharacterItemUnlocked(item)) && !used.Contains(item))
                            items.Add(item);
                    }
                    for (int j = items.Count; j > 1; j--)
                    {
                        int index = random.Rand(j);
                        (items[index], items[j - 1]) = (items[j - 1], items[index]);
                    }

                    var selected = new LogicArrayList<LogicData>();
                    for (int j = 0; j < hero.GetItemSlotCount() && j < items.Count; j++)
                        selected.Add(items[j]);
                    var defaultItems = hero.GetDefaultItems();
                    for (int j = 0; j < defaultItems.Size() && selected.Size() < hero.GetItemSlotCount(); j++)
                    {
                        if (selected.IndexOf(defaultItems[j]) < 0)
                            selected.Add(defaultItems[j]);
                    }
                    for (int j = 0; j < selected.Size(); j++)
                        used.Add(selected[j]);
                    int mode = hero.HasHasAltMode() ? random.Rand(2) : 0;
                    var slot = army.GetHeroSlotAt(i);
                    if (slot.TrySetHeroData(hero, pet, selected, mode) || slot.TrySetHeroData(hero, null, selected, 0))
                        continue;
                    selected = new LogicArrayList<LogicData>();
                    for (int j = 0; j < defaultItems.Size() && selected.Size() < hero.GetItemSlotCount(); j++)
                    {
                        if (LogicHeroArmySlot.IsItemDataAllowedForHero((LogicCharacterItemData) defaultItems[j], hero))
                            selected.Add(defaultItems[j]);
                    }
                    slot.TrySetHeroData(hero, null, selected, 0);
                }
                ScramblePetUpgrade(level, petInTraining);
            }
            ScrambleArmy(level, random);
        }

        private static void ScramblePetUpgrade(LogicLevel level, LogicPetData pet)
        {
            var shop = level.GetGameObjectManagerAt(0).GetPetShop();
            var component = shop?.GetUnitUpgradeComponent();
            if (pet == null || component == null || shop.IsLocked() || !component.GetUpgradeSlot().CanUpgrade(pet))
                return;
            var current = component.GetUpgradeSlot().GetUnit();
            if (current == pet)
                return;
            if (current != null)
                component.AbortUpgrade();
            component.StartUpgrading(pet);
            var player = level.GetPlayerAvatar();
            int next = player.GetUnitUpgradeLevel(pet) + 1;
            level.GetGameListener().UnitUpgradeStarted(pet, next);
            player.GetChangeListener().UpgradeStarted(pet.GetGlobalID(), next);
        }

        private static bool CanScrambleUnit(LogicLevel level, LogicCombatItemData data)
        {
            if (!data.IsProductionEnabled() || data.GetVillageType() != 0 || !level.GetCalendar().IsProductionEnabled(data) ||
                data.IsEnabledBySuperLicence() && !level.GetSuperLicencesManager().IsAllowed(data) || data.GetProductionHouseData() == null)
                return false;
            var house = level.GetGameObjectManagerAt(0).GetHighestBuilding(data.GetProductionHouseData());
            return house != null && data.IsUnlockedForProductionHouseLevel(house.GetUpgradeLevel(), level);
        }

        private static void ScrambleArmy(LogicLevel level, LogicRandom random)
        {
            var player = level.GetPlayerAvatar();
            var manager = level.GetGameObjectManagerAt(0);
            var army = level.GetActiveArmyLoadout();
            var troops = new List<LogicCombatItemData>();
            var spells = new List<LogicCombatItemData>();
            var machines = new List<LogicCombatItemData>();
            var guide = LogicDataTables.GetCharacterByName("Baby Dragon Squad", null);
            var barracks = guide?.GetProductionHouseData();
            if (barracks == null || level.GetTownHallLevel(0) < barracks.GetRequiredTownHallLevel(barracks.GetUpgradeLevelCount() - 1) ||
                random.Rand(100) > 4)
            {
                guide = null;
            }
            else
            {
                var house = manager.GetHighestBuilding(barracks);
                if (house == null && !level.IsBuildingCapReached(barracks, false) &&
                    PlaceScrambledObjects(level, barracks, 1, barracks.GetWidth(), barracks.GetHeight(), random) == 0)
                    house = manager.GetHighestBuilding(barracks);
                if (house != null && house.IsLocked() && house.CanUnlock(false))
                    house.StartConstructing(false);
                if (house == null || house.IsLocked() && !house.IsConstructing())
                    guide = null;
                else
                {
                    LogicDebugUtil.SetBuildingUpgradeLevel(level, house.GetGlobalID(), barracks.GetUpgradeLevelCount() - 1, 0);
                    if (!CanScrambleUnit(level, guide))
                        guide = null;
                }
            }

            var characters = LogicDataTables.GetTable(LogicDataType.CHARACTER);
            for (int i = 0; i < characters.GetItemCount(); i++)
            {
                if (characters.GetItemAt(i) is not LogicCharacterData character || !CanScrambleUnit(level, character))
                    continue;
                if (character.GetProductionQueueType() == 3)
                    machines.Add(character);
                else if (!character.IsSecondaryTroop())
                    troops.Add(character);
            }
            var spellTable = LogicDataTables.GetTable(LogicDataType.SPELL);
            for (int i = 0; i < spellTable.GetItemCount(); i++)
            {
                if (spellTable.GetItemAt(i) is LogicSpellData spell && spell.GetProductionQueueType() != 3 && CanScrambleUnit(level, spell))
                    spells.Add(spell);
            }

            var choices = new[] { troops, spells, machines };
            var playerUnits = new LogicArrayList<LogicArmySlot>();
            int free = manager.GetUnitProduction()?.GetMaxArmyCapacity() ?? 0;
            int GetSpace(LogicCombatItemData data) => LogicGamePlayUtil.GetHousingSpace(data, player.GetUnitUpgradeLevel(data));
            if (guide != null && GetSpace(guide) > 0 && GetSpace(guide) <= free)
            {
                playerUnits.Add(LogicArmySlot.TryCreate(LogicArmySlotType.TROOP, guide, 1, 0));
                free -= GetSpace(guide);
                level.GetGameListener().HudPrint("Scramble army guide: max Squad Barracks and Baby Dragon Squad", false);
            }
            if (random.Rand(100) <= 24)
            {
                var supers = troops.FindAll(data => data.IsEnabledBySuperLicence() && GetSpace(data) > 0 && GetSpace(data) <= free);
                if (supers.Count != 0)
                {
                    var data = supers[random.Rand(supers.Count)];
                    playerUnits.Add(LogicArmySlot.TryCreate(LogicArmySlotType.TROOP, data, 1, 0));
                    free -= GetSpace(data);
                    level.GetGameListener().HudPrint($"Scramble army guide: {data.GetName()}", false);
                }
            }

            for (int type = 0; type < choices.Length; type++)
            {
                var slots = type == 0 ? playerUnits : new LogicArrayList<LogicArmySlot>();
                int capacity = type == 0 ? free : manager.GetUnitProduction(LogicArmySlotType.GetQueueType(type))?.GetMaxArmyCapacity() ?? 0;
                ScrambleSlots(player, choices[type], capacity, type, random, slots);
                army.SetSlots(type, slots);
            }
            level.ApplyActiveArmyLoadout(false);
            if (player.HasAllianceCastle())
            {
                var castle = new LogicArrayList<LogicArmySlot>();
                for (int type = 0; type < choices.Length; type++)
                    ScrambleSlots(player, choices[type], player.GetAllianceCastleTotalCapacity(LogicArmySlotType.GetQueueType(type)),
                        LogicArmySlotType.CLAN_CASTLE, random, castle);
                army.SetSlots(LogicArmySlotType.CLAN_CASTLE, castle);
                level.SetRequiredReinforcementsFromLoadout(army);
                ScrambleAllianceUnits(player, army);
            }
        }

        private static void ScrambleAllianceUnits(LogicClientAvatar player, LogicArmyLoadout army)
        {
            foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL })
            {
                var table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    var data = (LogicCombatItemData) table.GetItemAt(i);
                    for (int upgrade = 0; upgrade < data.GetUpgradeLevelCount(); upgrade++)
                    {
                        int count = player.GetAllianceUnitCount(data, upgrade);
                        if (count < 1)
                            continue;
                        player.SetAllianceUnitCount(data, upgrade, 0);
                        for (; count > 0; count--)
                            player.GetChangeListener().AllianceUnitRemoved(data, upgrade);
                    }
                }
            }

            for (int i = 0; i < army.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                var slot = army.GetClanCastleSlotAt(i);
                int count = slot.GetCount();
                if (slot.GetCombatItemData() == null || count < 1)
                    continue;
                player.SetAllianceUnitCount(slot.GetCombatItemData(), slot.GetLevel(), count);
                for (; count > 0; count--)
                    player.GetChangeListener().AllianceUnitAdded(slot.GetCombatItemData(), slot.GetLevel());
            }
            player.RefreshBattleAllianceUnits();
        }

        private static void ScrambleSlots(LogicClientAvatar player, List<LogicCombatItemData> choices, int capacity,
            int type, LogicRandom random, LogicArrayList<LogicArmySlot> slots)
        {
            if (capacity <= 0)
                return;
            for (int i = choices.Count; i > 1; i--)
            {
                int index = random.Rand(i);
                (choices[index], choices[i - 1]) = (choices[i - 1], choices[index]);
            }

            int initial = slots.Size();
            for (int pass = 0; pass < 2 && slots.Size() == initial; pass++)
            {
                for (int i = 0; i < choices.Count && capacity > 0; i++)
                {
                    if (pass == 0 && random.Rand(2) == 0)
                        continue;
                    var data = choices[i];
                    bool duplicate = false;
                    for (int j = 0; j < slots.Size(); j++)
                        duplicate |= slots[j].GetCombatItemData() == data;
                    if (duplicate)
                        continue;
                    int upgrade = player.GetUnitUpgradeLevel(data);
                    if (type == LogicArmySlotType.CLAN_CASTLE)
                    {
                        int castle = player.GetAllianceCastleLevel();
                        if (!data.CanBeDonated() || data.DisallowDonation(0, castle))
                            continue;
                        upgrade = LogicMath.Clamp(upgrade, 0, LogicMath.Max(0, data.GetMaxDonationLevel(castle)));
                    }
                    int space = type == LogicArmySlotType.CLAN_CASTLE ? data.GetHousingSpace() : LogicGamePlayUtil.GetHousingSpace(data, upgrade);
                    if (space <= 0 || space > capacity)
                        continue;
                    int count = 1 + random.Rand(capacity / space);
                    var slot = LogicArmySlot.TryCreate(type, data, count, upgrade);
                    if (slot != null)
                    {
                        slots.Add(slot);
                        capacity -= count * space;
                    }
                }
            }
        }

        private static void ScrambleBase(LogicLevel level, int target, LogicRandom random, int seed)
        {
            var manager = level.GetGameObjectManagerAt(0);
            var hall = manager.GetTownHall();
            if (hall == null)
                return;
            if ((uint) target >= LogicDataTables.GetTownHallLevelCount())
            {
                level.GetGameListener().HudPrint("Town Hall is out of range", true);
                return;
            }
            if (target < hall.GetUpgradeLevel())
            {
                level.GetGameListener().HudPrint($"Scramble base does not lower the Town Hall (account is TH {hall.GetUpgradeLevel() + 1})", true);
                return;
            }
            if (target > hall.GetUpgradeLevel())
                LogicDebugUtil.SetBuildingUpgradeLevel(level, hall.GetGlobalID(), target, 0);

            var obstacles = manager.GetGameObjects(LogicGameObjectType.OBSTACLE);
            var remove = new List<LogicGameObject>();
            for (int i = 0; i < obstacles.Size(); i++)
                if (!((LogicObstacle) obstacles[i]).IsShoveled())
                    remove.Add(obstacles[i]);
            foreach (var obstacle in remove)
                manager.RemoveGameObject(obstacle);

            int minimumHall = 0;
            if (target > 0 && LogicDataTables.GetGlobals().RequireAllBuildingsPlacedForTownHallUpgrade())
                minimumHall = GetMinimumHeroTavernLevel(target);
            int missed = 0;
            var buildings = manager.GetGameObjects(LogicGameObjectType.BUILDING);
            for (int pass = 0; pass < 2; pass++)
            {
                bool walls = pass != 0;
                missed += ScrambleBuildings(level, target, walls, random);
                for (int i = 0; i < buildings.Size(); i++)
                {
                    var building = (LogicBuilding) buildings[i];
                    var data = building.GetBuildingData();
                    if (data.IsTownHall() || data.IsWall() != walls)
                        continue;
                    ScrambleBuildingLevel(level, building, target, data.IsHeroTavern() ? minimumHall : 0, random);
                }

                if (walls)
                    continue;
                var traps = manager.GetGameObjects(LogicGameObjectType.TRAP);
                for (int i = 0; i < traps.Size(); i++)
                {
                    var trap = (LogicTrap) traps[i];
                    int max = LogicMath.Max(0, trap.GetTrapData().GetMaxUpgradeLevelForTownHallLevel(target));
                    int roll = random.Rand(max == 0 ? 1 : (max + 1) * (8 + max) / 2);
                    int upgrade = 0;
                    while (upgrade < max && (roll -= 4 + upgrade) >= 0)
                        upgrade++;
                    LogicDebugUtil.SetBuildingUpgradeLevel(level, trap.GetGlobalID(), upgrade, 0);
                }
                missed += ScrambleHeroTavern(level, target, random);
            }
            ScrambleEquipment(level, random);
            missed += ScrambleSeasonalDefense(level, target, random);
            ScrambleUpgrades(level, target, random);
            ScrambleApprentices(level, target, random);
            ScrambleResearch(level, random);
            bool reserve = ScrambleWorkers(level, random);
            StartScrambledProgressTrackEvent(level);
            ScrambleResources(level.GetPlayerAvatar(), random);
            if (reserve)
                ScrambleForge(level, random);
            ScrambleApprenticeJob(level, random);
            if (level.GetProgressTrackEventManager()?.GetActiveEvent() != null)
                level.GetProgressTrackEventManager().Tick();
            ScrambleSuperLicences(level, random);
            ScrambleHeroes(level, random);
            ScrambleAllianceGames(level, random);
            ScramblePass(level, random);
            ScrambleBoosters(level, random);
            ScrambleCosmetics(level, random);
            level.GetGuardianManager().Initialize();
            level.GetUpgradeTaskManager().RefreshProgress(null);
            level.GetGameListener().MapChanged();
            level.GetTileMap(0).OnMapChanged();
            string result = $"Scrambled TH {target + 1} seed {seed}";
            if (missed > 0)
                result += $" ({missed} objects did not fit)";
            level.GetGameListener().HudPrint(result, missed > 0);
        }

        private static void StartScrambledProgressTrackEvent(LogicLevel level)
        {
            var manager = level.GetProgressTrackEventManager();
            if (manager == null || manager.GetActiveEvent() != null)
                return;
            var events = new LogicArrayList<LogicCalendarEvent>();
            level.GetCalendar().GetActiveCalendarEventsOfType(LogicCalendarEventProgressTrack.EVENT_TYPE, events);
            for (int i = 0; i < events.Size(); i++)
            {
                var entry = (LogicCalendarEventProgressTrack) events[i];
                if (!manager.CanStartEvent(entry))
                    continue;
                manager.StartEvent(entry, level.GetGameMode().GetCurrentTime());
                break;
            }
        }

        private static void ScrambleAllianceGames(LogicLevel level, LogicRandom random)
        {
            var player = level.GetPlayerAvatar();
            var games = level.GetAllianceGamesManager();
            if (!player.IsInAlliance() || games == null)
                return;
            int status = games.GetParticipationStatus();
            if (status == LogicAllianceGamesManager.STATUS_CAN_PARTICIPATE)
                games.StartParticipatingInCurrentGames();
            else if (status != LogicAllianceGamesManager.STATUS_PARTICIPATING)
                return;
            if (games.GetJoinedAllianceId() == null && player.GetAllianceId() != null)
            {
                games.SetJoinedAllianceId(player.GetAllianceId().Clone());
                if (player.GetAllianceName() != null)
                    games.SetJoinedAllianceName(player.GetAllianceName());
            }

            int max = games.GetPersonalMaxScore();
            if (max < 1)
                return;
            games.SetPersonalScore(max == 1 ? 1 : random.Rand(max - 1) + 1);
            if (!games.CanPlayerStartTask())
                return;

            var all = new List<LogicTaskData>();
            var home = new List<LogicTaskData>();
            var table = LogicDataTables.GetTable(LogicDataType.TASK);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                if (table.GetItemAt(i) is not LogicTaskData task || task.IsDisabled() || task.GetSelectionWeight() < 1)
                    continue;
                all.Add(task);
                if (task.GetVillageType() == 0)
                    home.Add(task);
            }
            var choices = home.Count > 0 ? home : all;
            if (choices.Count == 0)
                return;

            var data = choices[random.Rand(choices.Count)];
            var reserved = new LogicTask();
            reserved.SetData(data);
            reserved.SetInstanceId(1);
            reserved.SetPoints(data.GetScore());
            reserved.SetDuration(data.GetDurationSeconds());
            reserved.SetQuantity(data.GetQuantity());
            reserved.SetQuantity2(data.GetQuantity2());
            reserved.SetDataParam(data.GetData1());
            reserved.SetDataParam2(data.GetData2());
            player.SetAllianceGamesTask(reserved);
            int expiration = level.GetGameMode().GetCurrentTime() + (data.GetDurationSeconds() > 0 ? data.GetDurationSeconds() : 3600);
            player.GetAllianceGamesTaskProgress().SetExpirationTime(expiration);
            player.GetChangeListener().AllianceGamesTaskChanged(player.GetAllianceGamesTask(), 0, expiration);
        }

        private static int ScrambleHeroTavern(LogicLevel level, int target, LogicRandom random)
        {
            var manager = level.GetGameObjectManagerAt(0);
            var hall = manager.GetHeroTavern();
            var tavern = hall?.GetHeroTavernComponent();
            if (tavern == null)
                return 0;

            var player = level.GetPlayerAvatar();
            tavern.AttemptToUnlockNewHeroes();
            var heroes = new List<LogicHeroData>();
            for (int i = 0; i < tavern.GetHeroes56().Size(); i++)
                heroes.Add(tavern.GetHeroes56()[i]);

            foreach (var hero in heroes)
            {
                if (tavern.IsHeroUpgrading(hero))
                    tavern.FinishUpgradingHero(hero);
                int min = 0;
                int last = hero.GetUpgradeLevelCount() - 1;
                if (last >= 0 && hero.GetLevelGrantedByTavernLevel(last) > 0)
                    while (min < last && hero.GetLevelGrantedByTavernLevel(min) < hall.GetUpgradeLevel())
                        min++;
                int max = LogicMath.Min(hero.GetMaxUpgradeLevelForTownHallLevel(target),
                                        hero.GetMaxUpgradeLevelForHeroTavernLevel(hall.GetUpgradeLevel()));
                int previous = tavern.GetAvatarLevelForHero(hero);
                if (previous != min)
                    player.CommodityCountChangeHelper(1, hero, min - previous);
                int span = max - min;
                if (span <= 0)
                    continue;
                int roll = random.Rand((span + 1) * (span + 8) / 2);
                int upgrade = min;
                while (upgrade < max && (roll -= 4 + upgrade - min) >= 0)
                    upgrade++;
                for (int step = 0; step < 200 && tavern.GetAvatarLevelForHero(hero) < upgrade && tavern.CanStartUpgradingHero(hero); step++)
                {
                    int before = tavern.GetAvatarLevelForHero(hero);
                    tavern.StartUpgradingHero(hero);
                    tavern.FinishUpgradingHero(hero);
                    if (before == tavern.GetAvatarLevelForHero(hero))
                        break;
                }
            }
            level.ApplyActiveArmyLoadout(false);

            if (player.GetTownHallLevel() <= 5 && level.GetMatchType() != 2)
                return 0;
            var data = LogicDataTables.GetHeroFlagByName("EmptyHeroFlag", null);
            if (data == null)
                return 0;
            var flags = manager.GetGameObjects(LogicGameObjectType.HERO_FLAG);
            int count = LogicMath.Min(tavern.GetNumHeroSlots(), heroes.Count);
            if (!LogicDataTables.GetGlobals().RequireAllBuildingsPlacedForTownHallUpgrade() && count > flags.Size())
                count = flags.Size() + random.Rand(count - flags.Size() + 1);
            int missed = PlaceScrambledObjects(level, data, LogicMath.Max(0, count - flags.Size()), data.GetWidth(), data.GetHeight(), random);
            for (int i = heroes.Count; i > 1; i--)
            {
                int index = random.Rand(i);
                (heroes[i - 1], heroes[index]) = (heroes[index], heroes[i - 1]);
            }
            for (int i = 0; i < flags.Size() && i < heroes.Count; i++)
            {
                var flag = (LogicHeroFlag) flags[i];
                for (int layout = 0; layout < LogicHeroFlag.DEFENSE_LAYOUT_COUNT; layout++)
                {
                    flag.SetDefendingHero(heroes[i], layout, false);
                    flag.SetDefendingHero(heroes[i], layout, true);
                }
            }
            return missed;
        }

        private static int GetMinimumHeroTavernLevel(int target)
        {
            var tavern = LogicDataTables.GetHeroTavernData();
            if (tavern == null)
                return 0;
            int previous = tavern.GetMaxUpgradeLevelForTownHallLevel(target - 1);
            var heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            int min = 0;
            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                var hero = (LogicHeroData) heroes.GetItemAt(i);
                if (hero.GetVillageType() != 0 || hero.GetUpgradeLevelCount() == 0)
                    continue;
                int required = hero.GetRequiredHeroTavernLevel(0);
                if (required <= previous)
                    min = LogicMath.Max(min, required);
            }
            return min;
        }

        private static void ScrambleBuildingLevel(LogicLevel level, LogicBuilding building, int target, int min, LogicRandom random)
        {
            var data = building.GetBuildingData();
            int max = LogicMath.Max(0, data.GetMaxUpgradeLevelForTownHallLevel(target));
            if (building.GetGearLevel() > 0)
                min = LogicMath.Max(min, data.GetMinUpgradeLevelForGearUp());
            min = LogicMath.Min(min, max);
            if (building.IsLocked())
            {
                if (min == 0 && random.Rand(3) == 0)
                    return;
                if (building.CanUnlock(false))
                    building.StartConstructing(false);
                if (building.IsLocked() && !building.IsConstructing())
                    return;
            }

            int upgrade = min;
            if (max > min)
            {
                int count = max - min + 1;
                int sum = 0;
                for (int j = min; j <= max; j++)
                    sum += 4 + j - min + (j > max - 4 ? count : 0);
                int roll = random.Rand(sum);
                while (upgrade < max && (roll -= 4 + upgrade - min + (upgrade > max - 4 ? count : 0)) >= 0)
                    upgrade++;
            }
            LogicDebugUtil.SetBuildingUpgradeLevel(level, building.GetGlobalID(), upgrade, 0);
            for (int j = 0; j < 8 && building.CanUpgradeMiniLevel() && random.Rand(2) == 1; j++)
                building.SetMiniLevel(building.GetMiniLevel() + 1);
        }

        private static void ScrambleEquipment(LogicLevel level, LogicRandom random)
        {
            var tavern = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();
            if (tavern == null)
                return;
            var player = level.GetPlayerAvatar();
            var heroes = tavern.GetHeroes56();
            var table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            int smith = player.GetBlacksmithLevel();
            for (int i = 0; i < heroes.Size(); i++)
                level.FillCharacterItemsWithDefault(heroes[i]);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var item = (LogicCharacterItemData) table.GetItemAt(i);
                if (!item.IsClaimable())
                    continue;
                bool allowed = false;
                bool isDefault = false;
                for (int j = 0; j < heroes.Size(); j++)
                {
                    if (!LogicHeroArmySlot.IsItemDataAllowedForHero(item, heroes[j]))
                        continue;
                    allowed = true;
                    isDefault |= heroes[j].GetDefaultItems().IndexOf(item) >= 0;
                }
                if (!allowed || isDefault)
                    continue;
                int max = item.GetMaxUpgradeLevelForBlacksmithLevel(smith);
                if (max < 0 || random.Rand(2) == 0)
                {
                    if (player.IsCharacterItemEquipped(item) || player.GetCharacterItemEquippedSlot(item) >= 0)
                        Unequip(item);
                    if (player.IsCharacterItemClaimed(item))
                        player.CommodityCountChangeHelper(0, item, -1);
                    continue;
                }

                if (!player.IsCharacterItemClaimed(item))
                    player.CommodityCountChangeHelper(0, item, 1);
                RollLevel(item, 0, max, false);
                int state = player.GetCharacterItemInteractionState(item);
                if (state != 2)
                    player.CommodityCountChangeHelper(4, item, 2 - state);
            }

            for (int i = 0; i < heroes.Size(); i++)
            {
                var hero = heroes[i];
                var pool = new List<LogicCharacterItemData>();
                for (int j = 0; j < table.GetItemCount(); j++)
                {
                    var item = (LogicCharacterItemData) table.GetItemAt(j);
                    if (LogicDataPair.GetSecond(player.GetCharacterItemEquippedCharacter(), item) == hero)
                        Unequip(item);
                    if (LogicHeroArmySlot.IsItemDataAllowedForHero(item, hero) && !player.IsCharacterItemEquipped(item) &&
                        (hero.GetDefaultItems().IndexOf(item) >= 0 || player.IsCharacterItemUnlocked(item)))
                        pool.Add(item);
                }
                for (int j = pool.Count; j > 1; j--)
                {
                    int index = random.Rand(j);
                    (pool[index], pool[j - 1]) = (pool[j - 1], pool[index]);
                }
                for (int j = 0; j < hero.GetItemSlotCount() && j < pool.Count; j++)
                {
                    var item = pool[j];
                    player.SetCharacterItemEquippedCharacter(item, hero);
                    player.SetCharacterItemEquippedSlot(item, j);
                    player.GetChangeListener().CommodityCountChanged(2, item, hero.GetGlobalID());
                    player.GetChangeListener().CommodityCountChanged(3, item, j);
                    level.GetGameListener().OnCharacterItemEquipped(hero, item, j);
                }
                level.FillCharacterItemsWithDefault(hero);
            }

            for (int i = 0; i < heroes.Size(); i++)
            {
                var hero = heroes[i];
                int min = LogicMath.Max(0, hero.GetMigrationGearLevel(tavern.GetAvatarLevelForHero(hero)));
                for (int j = 0; j < table.GetItemCount(); j++)
                {
                    var item = (LogicCharacterItemData) table.GetItemAt(j);
                    if (hero.GetDefaultItems().IndexOf(item) >= 0)
                        RollLevel(item, min, item.GetMaxUpgradeLevelForBlacksmithLevel(smith), true);
                }
            }

            void Unequip(LogicCharacterItemData item)
            {
                player.SetCharacterItemEquippedSlot(item, -1);
                player.SetCharacterItemEquippedCharacter(item, null);
                player.GetChangeListener().CommodityCountChanged(2, item, 0);
                player.GetChangeListener().CommodityCountChanged(3, item, -1);
            }

            void RollLevel(LogicCharacterItemData item, int min, int max, bool isDefault)
            {
                int upgrade = min;
                int span = max - min;
                if (span > 0 || !isDefault && span == 0)
                {
                    int roll = random.Rand(span == 0 ? 1 : (span + 1) * (span + 8) / 2);
                    while (upgrade < max && (roll -= 4 + upgrade - min) >= 0)
                        upgrade++;
                }
                int diff = upgrade - player.GetCharacterItemUpgradeLevel(item);
                if (diff != 0)
                    player.CommodityCountChangeHelper(1, item, diff);
            }
        }

        private static bool ScrambleWorkers(LogicLevel level, LogicRandom random)
        {
            var workers = level.GetWorkerManagerById(0);
            if (workers == null)
                return false;
            int reserve = random.Rand(8) == 0 ? 1 : 0;
            var buildings = level.GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.BUILDING);
            var pool = new List<LogicBuilding>();
            for (int i = 0; i < buildings.Size(); i++)
            {
                var building = (LogicBuilding) buildings[i];
                if (CanStart(building))
                    pool.Add(building);
            }
            for (int i = pool.Count; i > 1; i--)
            {
                int index = random.Rand(i);
                (pool[index], pool[i - 1]) = (pool[i - 1], pool[index]);
            }
            int next = 0;
            while (next < pool.Count && workers.GetFreeWorkers(1) > reserve)
                Start(pool[next++]);
            if (workers.GetTemporaryWorkersUnlocked() > 0 && random.Rand(2) == 1 && workers.AddTemporaryWorker())
            {
                while (next < pool.Count && workers.HasFreeTemporaryWorker())
                    Start(pool[next++]);
                if (workers.HasFreeTemporaryWorker())
                    workers.RemoveTemporaryWorker();
            }

            return reserve != 0;

            static bool CanStart(LogicBuilding building)
            {
                if (building.IsLocked())
                    return building.CanUnlock(false);
                var data = building.GetBuildingData();
                return !building.IsConstructingAnything() && !data.IsTownHall() && !data.IsTownHallVillage2() && building.CanUpgrade(false);
            }

            static void Start(LogicBuilding building)
            {
                if (!CanStart(building))
                    return;
                if (building.IsLocked())
                    building.StartConstructing(false);
                else
                    building.StartUpgrading(false, false);
            }
        }

        private static void ScrambleForge(LogicLevel level, LogicRandom random)
        {
            var forge = level.GetForge();
            if (forge == null || !forge.IsUnlocked() || !level.GetWorkerManagerById(0).IsWorkerFreeByType(1))
                return;

            var table = LogicDataTables.GetTable(LogicDataType.FORGE);
            var recipes = new List<LogicForgeData>();
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var data = (LogicForgeData) table.GetItemAt(i);
                if (data.IsFreeCraft() || data.GetVillageType() != 0)
                    continue;
                int tier = data.GetTier(level);
                if (tier < 0)
                    continue;
                for (int slot = 1; slot < LogicForge.BATTLE_PASS_SLOT; slot++)
                {
                    if (!forge.CanStartCrafting(slot, data))
                        continue;
                    var resource = data.GetCostResource();
                    if (resource == null || level.GetPlayerAvatar().HasEnoughResources(resource, data.GetCost(tier, level), false, null, false))
                        recipes.Add(data);
                    break;
                }
            }
            if (recipes.Count == 0)
                return;
            for (int i = recipes.Count; i > 1; i--)
            {
                int index = random.Rand(i);
                (recipes[i - 1], recipes[index]) = (recipes[index], recipes[i - 1]);
            }
            for (int slot = 1; slot < LogicForge.BATTLE_PASS_SLOT; slot++)
            {
                if (!forge.CanStartCrafting(slot, recipes[0]))
                    continue;
                forge.StartCrafting(slot, recipes[0]);
                break;
            }
        }

        private static void ScrambleApprentices(LogicLevel level, int target, LogicRandom random)
        {
            var manager = level.GetVillagerApprenticeManager();
            for (int type = LogicVillagerApprenticeData.TYPE_BUILDER; type <= LogicVillagerApprenticeData.TYPE_PROSPECTOR; type++)
            {
                var apprentice = manager.GetApprentice(type);
                var data = apprentice?.GetData();
                if (data == null || data.GetLevelCount() == 0 || data.GetRequiredTownHallLevel(0) > target || random.Rand(2) == 0)
                    continue;
                int max = 0;
                while (max + 1 < data.GetLevelCount() && data.GetRequiredTownHallLevel(max + 1) <= target)
                    max++;
                int roll = random.Rand(max == 0 ? 1 : (max + 1) * (max + 8) / 2);
                int upgrade = 0;
                while (upgrade < max && (roll -= 4 + upgrade) >= 0)
                    upgrade++;
                bool locked = apprentice.GetState() == LogicVillagerApprentice.STATE_LOCKED;
                apprentice.SetState(LogicVillagerApprentice.STATE_READY);
                apprentice.SetLevel(upgrade);
                apprentice.SetSeen(true);
                if (type == LogicVillagerApprenticeData.TYPE_PROSPECTOR)
                    level.GetPlayerAvatar().SetVariableById(167, upgrade + 1);
                if (locked)
                    level.GetGameListener()?.ApprenticeUnlocked(data);
                level.GetGameListener()?.ApprenticeLevelChanged(data);
            }
        }

        private static void ScrambleApprenticeJob(LogicLevel level, LogicRandom random)
        {
            var manager = level.GetVillagerApprenticeManager();
            if (manager.IsOnCooldown())
                return;
            var ready = new List<LogicVillagerApprentice>();
            for (int type = LogicVillagerApprenticeData.TYPE_BUILDER; type <= LogicVillagerApprenticeData.TYPE_PROSPECTOR; type++)
            {
                var apprentice = manager.GetApprentice(type);
                if (apprentice?.GetState() == LogicVillagerApprentice.STATE_READY && apprentice.GetLevel() >= 0)
                    ready.Add(apprentice);
            }
            for (int i = ready.Count; i > 1; i--)
            {
                int index = random.Rand(i);
                (ready[i - 1], ready[index]) = (ready[index], ready[i - 1]);
            }
            foreach (var apprentice in ready)
            {
                if (random.Rand(2) == 0)
                    continue;
                var data = apprentice.GetData();
                int time = data.GetBoostTimeSeconds(apprentice.GetLevel());
                if (time <= 0)
                    continue;
                switch (apprentice)
                {
                    case LogicBuilderApprentice builder:
                        var targets = level.GetWorkerManagerById(0).GetWorkerTargets();
                        int target = 0;
                        int forgeSlot = -1;
                        for (int i = 0; i < targets.Size(); i++)
                        {
                            if (targets[i] == null || LogicGamePlayUtil.GetWorkTimeRemaining(level, targets[i]) <= 0)
                                continue;
                            target = targets[i].GetGlobalID();
                            break;
                        }
                        if (target == 0)
                        {
                            var forge = level.GetForge();
                            for (int slot = 1; slot < LogicForge.BATTLE_PASS_SLOT; slot++)
                            {
                                if (forge.GetCraftTimeRemaining(slot) < 1 || forge.GetData(slot) == null)
                                    continue;
                                target = forge.GetData(slot).GetGlobalID();
                                forgeSlot = slot;
                                break;
                            }
                        }
                        if (target == 0)
                            continue;
                        builder.StartJob(level, time, target, forgeSlot);
                        break;
                    case LogicResearcherApprentice researcher:
                        var unit = level.GetGameObjectManagerAt(0).GetLaboratory()?.GetUnitUpgradeComponent()?.GetUpgradeSlot().GetUnit();
                        if (unit == null || LogicGamePlayUtil.GetWorkTimeRemaining(level, unit) < 1)
                            continue;
                        researcher.StartJob(level, time, unit.GetGlobalID());
                        break;
                    case LogicAlchemistApprentice trader:
                        trader.StartJob(time, level);
                        break;
                    default:
                        continue;
                }
                manager.StartCooldown(LogicDataTables.GetGlobals().GetVillagersCooldownTime());
                level.GetGameListener()?.ApprenticeJobStarted(data);
                break;
            }
        }

        private static void ScramblePass(LogicLevel level, LogicRandom random)
        {
            int now = level.GetGameMode().GetCurrentTime();
            var legacy = level.GetBattlePassManager();
            if (level.GetCalendar().GetFirstActiveCalendarEventOfType(56) is LogicCalendarEventSeasonPass entry && entry.IsActive(now))
            {
                var pass = level.GetSeasonPassManager();
                if (!pass.IsActive() && legacy.GetSeason() == null && level.GetMissionManager().IsTutorialCompleted())
                    pass.StartSeason(entry);
                if (pass.IsActive())
                {
                    if (!pass.HasPass() && random.Rand(2) == 1)
                        pass.SetPremium(true);
                    int max = pass.GetMaximumPoints();
                    if (max > 0)
                        pass.AddPoints(random.Rand(max) + 1, true);
                    return;
                }
            }
            if (legacy.GetSeason() == null)
            {
                var next = LogicBattlePassManager.FindStartableSeason(level);
                if (next?.GetSeasonType() == 0 && legacy.CanStartSeason(next))
                    legacy.StartSeason(next, now);
            }
            var season = legacy.GetSeason();
            if (season?.GetSeasonType() != 0)
                return;
            if (!legacy.HasPremiumSeasonAccess() && random.Rand(2) == 1)
                legacy.GivePremiumSeasonAccess();
            int tiers = season.GetTierScores().Size();
            if (tiers > 0 && season.GetTierScores()[tiers - 1] > 0)
                legacy.AddScore(random.Rand(season.GetTierScores()[tiers - 1]) + 1);
        }

        private static int ScrambleSeasonalDefense(LogicLevel level, int target, LogicRandom random)
        {
            if (level.GetSeasonalDefenseManager().GetEventId() == 0)
                return 0;

            var data = LogicDataTables.GetSeasonalDefenseBuildingData();
            var manager = level.GetGameObjectManagerAt(0);
            int roll = random.Rand(25);
            if (data != null && roll < 2)
            {
                var buildings = manager.GetGameObjects(LogicGameObjectType.BUILDING);
                for (int i = buildings.Size() - 1; i >= 0; i--)
                    if (buildings[i].GetData() == data)
                        manager.RemoveGameObject(buildings[i]);
                for (int i = 0; i < data.GetUpgradeLevelCount(); i++)
                    while (level.UnplacedBuildingConsumed(data, i)) { }
                return 0;
            }

            int missed = 0;
            if (data != null && level.GetPurchasedBuildingCountPerData(data, 0) == 0)
                missed = PlaceScrambledObjects(level, data, 1, data.GetWidth(), data.GetHeight(), random);
            var components = level.GetComponentManagerById(0).GetComponents(LogicComponentType.SEASONAL_DEFENSE);
            for (int i = 0; i < components.Size(); i++)
            {
                var defense = (LogicSeasonalDefenseComponent) components[i];
                if (defense.GetParent() is LogicBuilding building)
                    ScrambleBuildingLevel(level, building, target, 0, random);

                var archetypes = defense.m_archetypes;
                if (archetypes.Size() == 0)
                    continue;
                var selected = roll < 4 ? null : archetypes[(roll - 4) % archetypes.Size()].GetSpecialAbility();
                for (int layout = 0; layout < LogicSeasonalDefenseComponent.DEFENSE_LAYOUT_COUNT; layout++)
                {
                    defense.SetArchetype(selected, layout, false);
                    defense.SetArchetype(selected, layout, true);
                }

                for (int j = 0; j < archetypes.Size(); j++)
                {
                    var modules = archetypes[j].GetModules();
                    for (int k = 0; k < modules.Size(); k++)
                    {
                        var module = modules[k].GetData();
                        int max = LogicMath.Max(module.GetMaxUpgradeLevelForTownHallLevel(target), 0);
                        int weight = random.Rand(max <= 0 ? 1 : (max + 1) * (max + 8) / 2);
                        int upgrade = 0;
                        while (upgrade < max && (weight -= 4 + upgrade) >= 0)
                            upgrade++;
                        defense.DebugSetModuleLevel(module, upgrade);
                    }
                }
            }
            return missed;
        }

        // Even one level consumes a roll.
        private static void ScrambleUpgrades(LogicLevel level, int hall, LogicRandom random)
        {
            var player = level.GetPlayerAvatar();
            var manager = level.GetGameObjectManagerAt(0);
            var lab = manager.GetLaboratory();
            var shop = manager.GetPetShop();
            lab?.GetUnitUpgradeComponent()?.GetUpgradeSlot().StopUpgrading();
            lab?.GetUnitUpgradeComponent()?.GetTemporaryUpgradeSlot()?.StopUpgrading();
            shop?.GetUnitUpgradeComponent()?.GetUpgradeSlot().StopUpgrading();
            player.SetUpgradingPet(null);
            if (lab != null && !lab.IsLocked())
            {
                RollTable(LogicDataType.CHARACTER, lab.GetUpgradeLevel());
                RollTable(LogicDataType.SPELL, lab.GetUpgradeLevel());
            }
            if (shop != null && !shop.IsLocked())
                RollTable(LogicDataType.PET, shop.GetUpgradeLevel());

            void RollTable(LogicDataType type, int buildingLevel)
            {
                var table = LogicDataTables.GetTable(type);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    if (table.GetItemAt(i) is not LogicCombatItemData data || data.GetVillageType() != 0 ||
                        data.GetUpgradeLevelCount() == 0 || data is LogicCharacterData troop && troop.IsSecondaryTroop())
                        continue;
                    if (type == LogicDataType.PET)
                    {
                        if (data.IsDeprecated() || data.IsEnableByCalendar())
                            continue;
                    }
                    else if (data.UseUpgradeLevelByTownHall() || data.IsEnabledBySuperLicence() || !data.IsProductionEnabled() ||
                             data.GetProductionQueueType() is 2 or 4)
                        continue;

                    int max = data.GetMaxUpgradeLevelForLaboratoryLevel(buildingLevel);
                    if (type == LogicDataType.PET)
                        max = LogicMath.Min(max, data.GetMaxUpgradeLevelForTownHallLevel(hall));
                    if (max < 0)
                        continue;
                    int roll = random.Rand(max == 0 ? 1 : (max + 1) * (max + 8) / 2);
                    int upgrade = 0;
                    while (upgrade < max && (roll -= 4 + upgrade) >= 0)
                        upgrade++;
                    ChangeUpgradeLevel(level, player, data, upgrade);
                }
            }
        }

        private static void ScrambleResearch(LogicLevel level, LogicRandom random)
        {
            var manager = level.GetGameObjectManagerAt(0);
            LogicBuilding lab = manager.GetLaboratory();
            if (lab != null && !lab.IsLocked() && lab.GetUnitUpgradeComponent() is LogicUnitUpgradeComponent research)
            {
                LogicCombatItemData first = Roll(research, false, null);
                if (LogicDataTables.GetGlobals().IsTemporaryResearcherAvailable(level) && random.Rand(2) == 1)
                    Roll(research, true, first);
            }

            LogicBuilding shop = manager.GetPetShop();
            if (shop != null && !shop.IsLocked() && shop.GetUnitUpgradeComponent() is LogicUnitUpgradeComponent pets)
                Roll(pets, false, null);

            LogicCombatItemData Roll(LogicUnitUpgradeComponent component, bool temporary, LogicCombatItemData previous)
            {
                var slot = temporary ? component.GetTemporaryUpgradeSlot() : component.GetUpgradeSlot();
                var pool = new List<LogicCombatItemData>();
                foreach (var type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL, LogicDataType.PET })
                {
                    var table = LogicDataTables.GetTable(type);
                    for (int i = 0; i < table.GetItemCount(); i++)
                        if (table.GetItemAt(i) is LogicCombatItemData unit && unit != previous && slot.CanUpgrade(unit))
                            pool.Add(unit);
                }
                if (pool.Count == 0)
                    return null;
                for (int i = pool.Count; i > 1; i--)
                {
                    int index = random.Rand(i);
                    (pool[index], pool[i - 1]) = (pool[i - 1], pool[index]);
                }
                var selected = pool[0];
                if (temporary)
                    component.StartTempUpgrading(selected);
                else
                    component.StartUpgrading(selected);
                if (slot.GetUnit() != selected)
                    return null;

                var player = level.GetPlayerAvatar();
                int next = player.GetUnitUpgradeLevel(selected) + 1;
                level.GetGameListener().UnitUpgradeStarted(selected, next);
                player.GetChangeListener().UpgradeStarted(selected.GetGlobalID(), next);
                return selected;
            }
        }

        private static void ScrambleBoosters(LogicLevel level, LogicRandom random)
        {
            var player = level.GetPlayerAvatar();
            var boosters = LogicDataTables.GetTable(LogicDataType.BOOSTER);
            for (int i = 0; i < boosters.GetItemCount(); i++)
            {
                var booster = (LogicBoosterData) boosters.GetItemAt(i);
                int max = booster.GetMaxItems();
                if (!booster.IsEnabled() || max <= 0)
                    continue;
                int amount = random.Rand(10) switch
                {
                    0 or 1 => 0,
                    2 => max,
                    3 => max + random.Rand(max) + 1,
                    _ => random.Rand(max + 1)
                };
                int old = player.GetBoosterCount(booster);
                if (amount == old)
                    continue;
                player.SetBoosterCount(booster, amount);
                player.GetChangeListener().CommodityCountChanged(0, booster, amount);
                if (amount > old)
                    player.GetChangeListener().BoosterAdded(booster, 3, amount - old, amount, null, 0);
                else
                    player.GetChangeListener().BoosterUsed(booster, 4, 0, 0, old - amount, amount, level.GetVillageType());
            }

            var choices = new List<LogicConsumableData>();
            var table = LogicDataTables.GetTable(LogicDataType.CONSUMABLE);
            for (int i = 0; i < table.GetItemCount(); i++)
                if (table.GetItemAt(i) is LogicConsumableData data && !data.IsTicket())
                    choices.Add(data);
            if (choices.Count == 0)
                return;
            var storage = level.GetIntermediateStorageManager();
            var selected = new LogicConsumableData[4];
            for (int i = 0; i < selected.Length; i++)
            {
                selected[i] = choices[random.Rand(choices.Count)];
                int expiry = level.GetGameMode().GetCurrentTime() + 86400 * (1 + random.Rand(7));
                storage.AddToIntermediateStorage(selected[i], 1, expiry, 3);
            }
            int first = random.Rand(4);
            int second = random.Rand(3);
            storage.UseFromIntermediateStorage(selected[first], 1, true);
            storage.UseFromIntermediateStorage(selected[second < first ? second : second + 1], 1, true);
        }

        private static void ScrambleCosmetics(LogicLevel level, LogicRandom random)
        {
            var player = level.GetPlayerAvatar();
            int Shuffle<T>(List<T> entries, int min, int max)
            {
                for (int i = entries.Count; i > 1; i--)
                {
                    int index = random.Rand(i);
                    (entries[index], entries[i - 1]) = (entries[i - 1], entries[index]);
                }
                return entries.Count <= min ? entries.Count : min + random.Rand(LogicMath.Min(max, entries.Count) - min + 1);
            }

            var emotes = new List<LogicEmoteData>();
            var table = LogicDataTables.GetTable(LogicDataType.EMOTE);
            for (int i = 0; i < table.GetItemCount(); i++)
                if (table.GetItemAt(i) is LogicEmoteData emote && !emote.GetDisabled())
                    emotes.Add(emote);
            int count = Shuffle(emotes, 4, 10);
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                    level.GetEmoteManager().GiveEmote(emotes[i], 7, 0, 0);
                for (int i = 0; i < 6; i++)
                    player.SetEmoteActionSlot(i, random.Rand(3) == 0 ? 0 : emotes[random.Rand(count)].GetGlobalID());
            }

            var heroes = level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent()?.GetHeroes56();
            table = LogicDataTables.GetTable(LogicDataType.SKIN);
            for (int i = 0; i < (heroes?.Size() ?? 0); i++)
            {
                if (random.Rand(2) == 0)
                    continue;
                var hero = heroes[i];
                var skins = new List<LogicSkinData>();
                for (int j = 0; j < table.GetItemCount(); j++)
                    if (table.GetItemAt(j) is LogicSkinData data && !data.IsDefaultSkin() && !data.IsDeprecated() && data.GetCharacter() == hero)
                        skins.Add(data);
                if (skins.Count == 0)
                    continue;
                var skin = skins[random.Rand(skins.Count)];
                if (!level.HasSkin(skin))
                    level.AddSkin(skin);
                if (player.GetSkin(hero) != skin)
                {
                    player.SetSkin(hero, skin);
                    player.GetChangeListener().CommodityCountChanged(111, hero, skin.GetGlobalID());
                    level.GetGameListener()?.SkinGranted(skin);
                }
            }

            var backgrounds = new List<LogicVillageBackgroundData>();
            table = LogicDataTables.GetTable(LogicDataType.VILLAGE_BACKGROUND);
            for (int i = 0; i < table.GetItemCount(); i++)
                if (table.GetItemAt(i) is LogicVillageBackgroundData data && !data.IsDefaultBackground() &&
                    !data.IsEnableByCalendar() && data.GetHomeType() == 0)
                    backgrounds.Add(data);
            count = Shuffle(backgrounds, 2, 5);
            if (count > 0)
            {
                for (int i = 0; i < count; i++)
                    level.AddVillageBackground(backgrounds[i]);
                var background = backgrounds[random.Rand(count)];
                level.SetCurrentVillageBackground(background, 0, 0);
                level.GetGameListener()?.VillageBackgroundGranted(background, 0, 0);
            }
            level.GetOfferManager().RefreshStatus();
        }

        private static void ScrambleResources(LogicClientAvatar player, LogicRandom random)
        {
            var globals = LogicDataTables.GetGlobals();
            Roll(LogicDataTables.GetGoldData());
            Roll(LogicDataTables.GetElixirData());
            Roll(LogicDataTables.GetDarkElixirData());
            Roll(LogicDataTables.GetGold2Data());
            Roll(LogicDataTables.GetElixir2Data());
            Roll(LogicDataTables.GetCommonOreData());
            Roll(LogicDataTables.GetRareOreData());
            Roll(LogicDataTables.GetEpicOreData());
            player.SetDiamonds(random.Rand(5) == 0 ? 0 : random.Rand(5001));
            Roll(LogicDataTables.GetMedalsData(), globals.GetMaxMedals());
            int[] rewardCaps = globals.GetCapitalRewardCaps();
            int rewardCap = rewardCaps.Length > 0
                ? rewardCaps[LogicMath.Clamp(LogicGamePlayUtil.GetCapitalEstateLevel(player), 0, rewardCaps.Length - 1)] : 0;
            Roll(LogicDataTables.GetCapitalRewardData(), rewardCap > 0 ? rewardCap : globals.GetMaxCapitalReward());
            Roll(LogicDataTables.GetEventTokenData(), globals.GetProgressTrackEventTokenMaxAmount());
            Roll(LogicDataTables.GetSourElixirData(), globals.GetProgressTrackEventResourceMaxAmount());

            void Roll(LogicResourceData resource, int? limit = null)
            {
                if (resource == null)
                    return;
                int cap = limit ?? player.GetResourceCap(resource);
                if (cap < 1)
                    return;
                int amount = random.Rand(5) switch
                {
                    0 => 0,
                    1 => cap,
                    _ => random.Rand(cap + 1)
                };
                player.SetResourceCount(resource, amount);
                player.GetChangeListener().CommodityCountChanged(0, resource, player.GetResourceCount(resource));
            }
        }

        private static int ScrambleBuildings(LogicLevel level, int target, bool walls, LogicRandom random)
        {
            var manager = level.GetGameObjectManagerAt(0);
            var current = LogicDataTables.GetTownHallLevel(target);
            var previous = target > 0 && LogicDataTables.GetGlobals().RequireAllBuildingsPlacedForTownHallUpgrade()
                ? LogicDataTables.GetTownHallLevel(target - 1) : null;
            var pending = new List<(LogicGameObjectData data, int count, int width, int height)>();
            for (int pass = 0; pass < (walls ? 1 : 2); pass++)
            {
                var table = LogicDataTables.GetTable(pass == 0 ? LogicDataType.BUILDING : LogicDataType.TRAP);
                for (int i = 0; i < table.GetItemCount(); i++)
                {
                    if (table.GetItemAt(i) is not LogicGameObjectData data || data.IsEnableByCalendar() ||
                        data.GetVillageType() > 0 || data.GetStage() > 0)
                        continue;
                    int max, min, width, height;
                    if (data is LogicBuildingData building)
                    {
                        if (building.IsTownHall() || building.IsTownHallVillage2() || building.IsWall() != walls || building.IsHidden() || building.IsSeasonalDefense() ||
                            building.GetBuildingClass() == null || building.GetBuildingClass().IsNpc() ||
                            !building.GetBuildingClass().CanBuy() &&
                            (building.GetMergeRequirements().Size() == 0 || building.GetMergeRequirements()[0].GetUpgradeLevel() != 0) ||
                            building.GetMaxUpgradeLevelForTownHallLevel(target) < 0)
                            continue;
                        max = current.GetUnlockedBuildingCount(building);
                        min = building.IsWorkerBuilding() ? 0 : previous?.GetUnlockedBuildingCount(building) ?? 0;
                        width = building.GetWidth();
                        height = building.GetHeight();
                    }
                    else if (data is LogicTrapData trap && trap.GetMaxUpgradeLevelForTownHallLevel(target) >= 0)
                    {
                        max = current.GetUnlockedTrapCount(trap);
                        min = previous?.GetUnlockedTrapCount(trap) ?? 0;
                        width = trap.GetWidth();
                        height = trap.GetHeight();
                    }
                    else
                        continue;
                    if (max < 1 || width < 1 || height < 1)
                        continue;
                    int placed = level.GetPurchasedBuildingCountPerData(data, 0);
                    min = LogicMath.Min(max, LogicMath.Max(placed, min));
                    int count = min - placed + (max > min ? random.Rand(max - min + 1) : 0);
                    if (count > 0)
                    {
                        int slot = pending.Count;
                        while (slot > 0 && pending[slot - 1].width * pending[slot - 1].height < width * height)
                            slot--;
                        pending.Insert(slot, (data, count, width, height));
                    }
                }
            }
            int missed = 0;
            foreach (var entry in pending)
                missed += PlaceScrambledObjects(level, entry.data, entry.count, entry.width, entry.height, random);
            return missed;
        }

        private static int PlaceScrambledObjects(LogicLevel level, LogicGameObjectData data, int count, int width, int height, LogicRandom random)
        {
            int columns = level.GetWidthInTiles(0);
            int area = columns * level.GetHeightInTiles(0);
            for (; count > 0 && area > 0; count--)
            {
                int start = random.Rand(area);
                int offset = 0;
                while (offset < area)
                {
                    int cell = (start + offset) % area;
                    int x = cell % columns;
                    int y = cell / columns;
                    if (level.IsValidPlaceForBuilding(x, y, 0, width, height, null))
                    {
                        var obj = LogicGameObjectFactory.CreateGameObject(data, level, 0, 0);
                        obj.SetPositionXY(x << 9, y << 9, 0);
                        if (!level.GetGameObjectManagerAt(0).AddGameObject(obj, -1))
                        {
                            obj.Destruct();
                            return count;
                        }
                        obj.GetListener()?.RefreshState();
                        break;
                    }
                    offset++;
                }
                if (offset == area)
                    break;
            }
            return count;
        }

        private static void SetDefenseStrengthPercent(LogicLevel level, int percent)
        {
            LogicGameObjectManager manager = level.GetGameObjectManagerAt(0);
            int hall = manager.GetTownHall()?.GetUpgradeLevel() ?? 1;
            var objects = new LogicArrayList<LogicGameObject>();
            var maxima = new LogicArrayList<int>();
            var buildings = manager.GetGameObjects(LogicGameObjectType.BUILDING);
            for (int i = 0; i < buildings.Size(); i++)
            {
                var building = (LogicBuilding) buildings[i];
                LogicBuildingData data = building.GetBuildingData();
                if (data.IsTownHall() || data.IsTownHallVillage2() || data.HasUpgradeTasks() || building.IsLocked() || building.GetHeroTavernComponent() != null)
                    continue;
                objects.Add(building);
                maxima.Add(LogicMath.Max(0, data.GetMaxUpgradeLevelForTownHallLevel(hall)));
            }

            var traps = manager.GetGameObjects(LogicGameObjectType.TRAP);
            for (int i = 0; i < traps.Size(); i++)
            {
                var trap = (LogicTrap) traps[i];
                objects.Add(trap);
                maxima.Add(LogicMath.Max(0, trap.GetTrapData().GetMaxUpgradeLevelForTownHallLevel(hall)));
            }
            if (objects.Size() == 0)
                return;

            int Strength(int fraction)
            {
                for (int i = 0; i < objects.Size(); i++)
                    LogicDebugUtil.SetBuildingUpgradeLevel(level, objects[i].GetGlobalID(), maxima[i] * fraction / 1000, 0);
                return manager.GetDefenseStrength();
            }

            int min = Strength(0);
            int target = min + (Strength(1000) - min) * LogicMath.Clamp(percent, 0, 100) / 100;
            int low = 0;
            int high = 1000;
            while (low < high)
            {
                int middle = (high + low + 1) / 2;
                if (Strength(middle) <= target)
                    low = middle;
                else
                    high = middle - 1;
            }

            int baseline = Strength(low);
            int remaining = target - baseline;
            var upgrades = new int[objects.Size()];
            var candidates = new System.Collections.Generic.List<(int Index, int Cost)>();
            for (int i = 0; i < objects.Size(); i++)
            {
                int upgrade = upgrades[i] = maxima[i] * low / 1000;
                if (upgrade >= maxima[i])
                    continue;
                int id = objects[i].GetGlobalID();
                LogicDebugUtil.SetBuildingUpgradeLevel(level, id, upgrade + 1, 0);
                int cost = manager.GetDefenseStrength() - baseline;
                LogicDebugUtil.SetBuildingUpgradeLevel(level, id, upgrade, 0);
                if (cost > 0)
                    candidates.Add((i, cost));
            }

            candidates.Sort((a, b) => a.Cost != b.Cost ? b.Cost.CompareTo(a.Cost) :
                objects[a.Index].GetGlobalID().CompareTo(objects[b.Index].GetGlobalID()));
            foreach (var candidate in candidates)
            {
                if (candidate.Cost <= remaining)
                {
                    remaining -= candidate.Cost;
                    int index = candidate.Index;
                    LogicDebugUtil.SetBuildingUpgradeLevel(level, objects[index].GetGlobalID(), upgrades[index] + 1, 0);
                }
            }

            if (objects[0] is LogicBuilding first)
            {
                int upgrade = first.GetUpgradeLevel();
                LogicBuildingData data = first.GetBuildingData();
                level.GetHomeOwnerAvatar()?.GetChangeListener().BuildingUpgradeLevelChanged(first.GetGlobalID(), data.GetGlobalID(), upgrade, data, upgrade, upgrade);
            }
        }

        private static void PlaceRandomDecorations(LogicLevel level, LogicClientAvatar player)
        {
            if (level.GetVillageType() != 0)
                return;

            LogicGameObjectManager manager = level.GetGameObjectManager();
            int count = manager.GetGameObjects(LogicGameObjectType.DECO).Size();
            if (count >= 50)
                return;

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.DECO);
            LogicArrayList<LogicDecoData> candidates = new LogicArrayList<LogicDecoData>();
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var data = (LogicDecoData) table.GetItemAt(i);
                if (data != null && !data.IsDeprecated() && data.GetMaxCount() > 0 && data.GetVillageType() == 0 &&
                    !data.IsInShop() && !data.IsEnableByCalendar())
                    candidates.Add(data);
            }

            LogicLong id = player.GetAccountId();
            var random = new LogicRandom(level.GetLogicTime().GetTick() + (id?.GetHigherInt() ?? 0) + (id?.GetLowerInt() ?? 0));
            for (int i = candidates.Size(); i > 1; i--)
            {
                int index = random.Rand(i);
                LogicDecoData selected = candidates[index];
                candidates[index] = candidates[i - 1];
                candidates[i - 1] = selected;
            }

            int stage = level.GetStage();
            int limit = LogicMath.Min(50, candidates.Size());
            for (int i = 0; i < candidates.Size() && count < limit; i++)
            {
                LogicDecoData data = candidates[i];
                int maxX = (level.GetWidth() >> 9) - data.GetWidth();
                int maxY = (level.GetHeight() >> 9) - data.GetHeight();
                bool placed = false;
                for (int x = 0; !placed && x <= maxX; x++)
                {
                    for (int y = 0; y <= maxY; y++)
                    {
                        if (!level.IsValidPlaceForDecoration(x, y, stage, data.GetWidth(), data.GetHeight(), null))
                            continue;
                        LogicGameObject deco = LogicGameObjectFactory.CreateGameObject(data, level, 0, stage);
                        deco.SetPositionXY(x << 9, y << 9, stage);
                        deco.GetListener()?.RefreshState();
                        manager.AddGameObject(deco, -1);
                        level.GetGameListener().MapChanged();
                        level.GetTileMap(stage).OnMapChanged();
                        count++;
                        placed = true;
                        break;
                    }
                }
            }
        }

        // The map of the second stage is smaller than the home village.
        private static bool IsValidPlaceForBuilding(LogicLevel level, int x, int y, int stage, int width, int height)
        {
            return level.GetTileMap(stage).GetTile(x + width - 1, y + height - 1) != null && level.IsValidPlaceForBuilding(x, y, stage, width, height, null);
        }

        private static void AddTombstones(LogicLevel level, LogicObstacleData data, int count)
        {
            if (count < 1 || !data.IsTombstone() || level.GetCapitalDistrict() != null || level.GetVillageType() != 0 || data.GetVillageType() != 0)
                return;

            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            int[] tiles = new int[50 * 50];
            for (int i = 0; i < tiles.Length; i++)
                tiles[i] = i;

            for (int i = tiles.Length - 1; i > 0; i--)
            {
                int j = random.Rand(i + 1);
                (tiles[i], tiles[j]) = (tiles[j], tiles[i]);
            }

            foreach (int index in tiles)
            {
                int x = index % 50;
                int y = index / 50;
                LogicTile tile = level.GetTileMap(0).GetTile(x, y);
                if (!LogicCharacter.TileOkForTombstone(tile))
                    continue;

                LogicObstacle obstacle = LogicCharacter.GetTombstoneFromTile(tile);
                if (obstacle != null)
                {
                    obstacle.SetTombstoneCount(obstacle.GetTombstoneCount() + 1);
                    obstacle.GetListener()?.RefreshState();
                }
                else
                {
                    if (!level.CanAddTombstone(false))
                        continue;
                    obstacle = (LogicObstacle) LogicGameObjectFactory.CreateGameObject(data, level, 0);
                    obstacle.SetInitialPosition(x << 9, y << 9);
                    obstacle.SetTombstoneCount(obstacle.GetTombstoneCount() + 1);
                    level.GetGameObjectManager().AddGameObject(obstacle, -1);
                }
                if (--count == 0)
                    break;
            }
        }

        private static void DebugSetWallsLevel(LogicLevel level, int delta)
        {
            LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];
                if (building.IsWall())
                {
                    int target = LogicMath.Clamp(building.GetUpgradeLevel() + delta, 0, building.GetBuildingData().GetUpgradeLevelCount() - 1);
                    LogicDebugUtil.SetBuildingUpgradeLevel(level, building.GetGlobalID(), target, level.GetVillageType());
                }
            }
        }

        private static void MaxUpgradeLevelsForTH(LogicLevel level)
        {
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicArrayList<LogicGameObject> buildings = gameObjectManager.GetGameObjects(LogicGameObjectType.BUILDING);
            LogicArrayList<LogicGameObject> traps = gameObjectManager.GetGameObjects(LogicGameObjectType.TRAP);
            LogicArrayList<LogicGameObject> ruins = gameObjectManager.GetGameObjects(LogicGameObjectType.COMPOUND_BUILDING);

            int townHallLevel = gameObjectManager.GetTownHall()?.GetUpgradeLevel() ?? 1;

            for (int i = 0; i < ruins.Size(); i++)
            {
                LogicCompoundBuilding ruin = (LogicCompoundBuilding) ruins[i];

                if (ruin.GetCompoundBuildingData().GetRequiredHallLevel() <= townHallLevel)
                {
                    ruin.FinishRepair();
                }
            }

            for (int i = 0; i < buildings.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) buildings[i];
                LogicBuildingData data = building.GetBuildingData();

                bool changed = false;
                if (!data.IsTownHall() && (!data.IsTownHallVillage2() || data.IsOutpost()) && !data.HasUpgradeTasks())
                {
                    if (building.IsLocked())
                    {
                        if (!building.CanUnlock(false))
                        {
                            continue;
                        }

                        building.StartConstructing(false);
                    }

                    int maxLevel = LogicMath.Max(data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel), 0);
                    if (level.GetCapitalDistrict()?.GetInstanceID() == 0 && data is LogicCapitalBuildingData capitalBuilding)
                    {
                        maxLevel = 0;
                        while (maxLevel + 1 < data.GetUpgradeLevelCount() && townHallLevel >= capitalBuilding.GetRequiredCapitalHallLevel(maxLevel + 1))
                            maxLevel++;
                    }
                    changed = LogicDebugCommand.MaxBuildingLevel(gameObjectManager, building, maxLevel);
                }

                changed |= LogicDebugCommand.MaxComponentLevels(building);
                if (changed)
                    building.GetListener()?.RefreshState();
            }

            for (int i = 0; i < traps.Size(); i++)
            {
                LogicTrap trap = (LogicTrap) traps[i];

                if (trap.IsConstructing())
                {
                    trap.FinishConstruction(false);
                }

                LogicTrapData data = trap.GetTrapData();
                int maxLevel = LogicMath.Max(data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel), 0);
                if (level.GetCapitalDistrict()?.GetInstanceID() == 0 && data is LogicCapitalTrapData capitalTrap)
                {
                    maxLevel = 0;
                    while (maxLevel + 1 < data.GetUpgradeLevelCount() && townHallLevel >= capitalTrap.GetRequiredCapitalHallLevel(maxLevel + 1))
                        maxLevel++;
                }

                trap.SetUpgradeLevel(maxLevel);
                trap.RepairTrap();
                trap.GetListener()?.RefreshState();
            }

            UpgradeAll(level, level.GetPlayerAvatar());
            if (level.GetVillageType() == 1)
                gameObjectManager.RefreshArmyCampSize();
            LogicDebugCommand.SetAllCharacterItemLevels(level, true);
            LogicDebugCommand.MaxGuardianLevels(level.GetGuardianManager());
            level.GetUpgradeTaskManager().RefreshProgress(null);
        }

        private static void MaxGuardianLevels(LogicGuardianManager guardianManager)
        {
            LogicArrayList<LogicGuardianData> guardians = guardianManager.GetGuardians();
            for (int i = 0; i < guardians.Size(); i++)
            {
                if (guardianManager.IsUpgrading(guardians[i]))
                    guardianManager.FinishUpgrading(guardians[i]);

                while (guardianManager.CanStartUpgrading(guardians[i]))
                {
                    guardianManager.StartUpgrading(guardians[i]);
                    guardianManager.FinishUpgrading(guardians[i]);
                }
            }
        }

        private static void SetAllCharacterItemLevels(LogicLevel level, bool max)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicDataTable itemTable = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);

            for (int i = 0; i < itemTable.GetItemCount(); i++)
            {
                LogicCharacterItemData itemData = (LogicCharacterItemData) itemTable.GetItemAt(i);
                int upgradeLevel = max ? itemData.GetMaxUpgradeLevelForBlacksmithLevel(playerAvatar.GetBlacksmithLevel()) : 0;

                playerAvatar.CommodityCountChangeHelper(1, itemData, upgradeLevel - playerAvatar.GetCharacterItemUpgradeLevel(itemData));
            }
        }

        private static void ChangeAllCharacterItemLevels(LogicLevel level, int delta)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            for (int i = 0; i < table.GetItemCount(); i++)
                level.GetPlayerAvatar().CommodityCountChangeHelper(1, table.GetItemAt(i), delta);
        }

        private static void SetAllCharacterItemInteractionStates(LogicLevel level, int state)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterItemData item = (LogicCharacterItemData) table.GetItemAt(i);
                int current = avatar.GetCharacterItemInteractionState(item);
                if (current != state)
                    avatar.CommodityCountChangeHelper(4, item, state - current);
            }
        }

        private static bool MaxBuildingLevel(LogicGameObjectManager gameObjectManager, LogicBuilding building, int maxLevel)
        {
            if (building.IsConstructing())
            {
                building.FinishConstruction(false, true);
            }

            if (maxLevel > 0 && building.GetBuildingData().GetAmountCanBeUpgraded(maxLevel) != 0)
            {
                building.SetUpgradeLevel(maxLevel - 1);

                if (gameObjectManager.GetAvailableBuildingUpgradeCount(building) < 1)
                {
                    maxLevel -= 1;
                }
            }

            bool changed = maxLevel > building.GetUpgradeLevel();
            if (changed)
            {
                building.SetUpgradeLevel(maxLevel);
            }

            int oldMiniLevel = building.GetMiniLevel();
            while (building.CanUpgradeMiniLevel())
                building.SetMiniLevel(building.GetMiniLevel() + 1);
            if (building.GetMiniLevel() != oldMiniLevel)
            {
                building.SetUpgradeLevel(building.GetUpgradeLevel());
                changed = true;
            }
            return changed;
        }

        private static bool MaxComponentLevels(LogicBuilding building)
        {
            bool changed = false;
            LogicWeaponComponent weaponComponent = building.GetWeaponComponent();
            LogicSeasonalDefenseComponent seasonalDefenseComponent = building.GetSeasonalDefenseComponent();
            LogicHeroTavernComponent heroTavernComponent = building.GetHeroTavernComponent();

            if (weaponComponent != null)
            {
                if (weaponComponent.IsUpgrading())
                    weaponComponent.FinishUpgrade(false, true);

                if (!weaponComponent.IsMaxUpgradeLevel())
                {
                    weaponComponent.SetWeaponLevel(weaponComponent.GetWeaponData().GetUpgradeLevelCount() - 1);
                    building.OnWeaponUpgradeFinished();
                    changed = true;
                }
            }

            if (seasonalDefenseComponent != null)
            {
                changed |= LogicDebugCommand.MaxModuleLevels(seasonalDefenseComponent);
            }

            if (heroTavernComponent != null)
            {
                heroTavernComponent.AttemptToUnlockNewHeroes();
                LogicDebugCommand.MaxHeroLevels(heroTavernComponent);
            }

            LogicHeroBaseComponent heroBaseComponent = building.GetHeroBaseComponent();
            if (heroBaseComponent != null)
            {
                if (heroBaseComponent.IsUpgrading())
                    heroBaseComponent.FinishUpgrading();

                while (heroBaseComponent.CanStartUpgrading(false))
                {
                    heroBaseComponent.StartUpgrading();
                    heroBaseComponent.FinishUpgrading();
                }
            }
            return changed;
        }

        private static bool MaxModuleLevels(LogicSeasonalDefenseComponent seasonalDefenseComponent)
        {
            bool changed = false;
            LogicArrayList<LogicSeasonalDefenseArchetype> archetypes = seasonalDefenseComponent.m_archetypes;
            for (int group = 0; group < archetypes.Size(); group++)
            {
                LogicArrayList<LogicSeasonalDefenseModule> modules = archetypes[group].GetModules();
                for (int i = 0; i < modules.Size(); i++)
                {
                    if (modules[i].IsUpgrading())
                    {
                        seasonalDefenseComponent.FinishUpgrading(modules[i].GetData(), false);
                        changed = true;
                    }
                }

                for (int i = 0; i < modules.Size(); i++)
                {
                    LogicSeasonalDefenseModuleData data = modules[i].GetData();
                    while (seasonalDefenseComponent.CanStartUpgradingModule(data))
                    {
                        seasonalDefenseComponent.StartUpgrading(data);
                        seasonalDefenseComponent.FinishUpgrading(data, false);
                        changed = true;
                    }
                }
            }
            return changed;
        }

        private static void MaxHeroLevels(LogicHeroTavernComponent heroTavernComponent)
        {
            for (int i = 0; i < heroTavernComponent.GetHeroes56().Size(); i++)
            {
                LogicHeroData hero = heroTavernComponent.GetHeroes56()[i];
                if (heroTavernComponent.IsHeroUpgrading(hero))
                    heroTavernComponent.FinishUpgradingHero(hero);

                while (heroTavernComponent.CanStartUpgradingHero(hero))
                {
                    heroTavernComponent.StartUpgradingHero(hero);
                    heroTavernComponent.FinishUpgradingHero(hero);
                }
            }
        }

        private static void UpgradeAll(LogicLevel level, LogicClientAvatar avatar)
        {
            int village = level.GetVillageType();
            LogicGameObjectManager manager = level.GetGameObjectManager();
            LogicUnitUpgradeComponent laboratory = manager.GetLaboratory()?.GetUnitUpgradeComponent();
            LogicUnitUpgradeComponent petShop = manager.GetPetShop()?.GetUnitUpgradeComponent();
            if (laboratory != null)
            {
                if (laboratory.GetCurrentlyUpgradedUnit() != null)
                    laboratory.CancelUpgrade();
                if (laboratory.GetTemporaryUpgradeSlot()?.GetUnit() != null)
                    laboratory.CancelTempUpgrade();

                foreach (LogicDataType type in new[] { LogicDataType.CHARACTER, LogicDataType.SPELL })
                {
                    LogicDataTable table = LogicDataTables.GetTable(type);
                    for (int i = 0; i < table.GetItemCount(); i++)
                    {
                        LogicCombatItemData unit = (LogicCombatItemData) table.GetItemAt(i);
                        if (unit.GetVillageType() != village || unit is LogicCharacterData character && character.IsSecondaryTroop() || unit.UseUpgradeLevelByTownHall())
                            continue;

                        while (laboratory.GetUpgradeSlot().CanUpgrade(unit))
                        {
                            if (avatar.CommodityCountChangeHelper(1, unit, 1) == 0)
                                break;
                        }
                    }
                }
            }

            if (village == 0)
            {
                LogicArrayList<LogicComponent> altars = level.GetComponentManager().GetComponents(LogicComponentType.HERO_BASE);
                for (int i = 0; i < altars.Size(); i++)
                {
                    LogicHeroBaseComponent altar = (LogicHeroBaseComponent) altars[i];
                    if (altar.IsUpgrading())
                        altar.CancelUpgrade();
                    while (altar.CanStartUpgrading(false))
                    {
                        if (avatar.CommodityCountChangeHelper(1, altar.GetHeroData(), 1) == 0)
                            break;
                    }
                }
            }
            else
            {
                LogicArrayList<LogicComponent> taverns = level.GetComponentManager().GetComponents(LogicComponentType.HERO_TAVERN);
                LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
                for (int i = 0; i < taverns.Size(); i++)
                {
                    LogicHeroTavernComponent tavern = (LogicHeroTavernComponent) taverns[i];
                    for (int j = 0; j < heroes.GetItemCount(); j++)
                    {
                        LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(j);
                        if (tavern.IsHeroUpgrading(hero))
                            tavern.CancelHeroUpgrade(hero);
                        while (tavern.CanStartUpgradingHero(hero))
                        {
                            if (avatar.CommodityCountChangeHelper(1, hero, 1) == 0)
                                break;
                        }
                    }
                }
            }

            if (petShop != null)
            {
                if (petShop.GetCurrentlyUpgradedUnit() != null)
                    petShop.CancelUpgrade();

                LogicDataTable pets = LogicDataTables.GetTable(LogicDataType.PET);
                for (int i = 0; i < pets.GetItemCount(); i++)
                {
                    LogicPetData pet = (LogicPetData) pets.GetItemAt(i);
                    if (pet.IsSecondaryTroop() || pet.IsDeprecated() || pet.IsEnableByCalendar() || pet.GetVillageType() != village)
                        continue;

                    while (petShop.GetUpgradeSlot().CanUpgrade(pet))
                    {
                        if (avatar.CommodityCountChangeHelper(1, pet, 1) == 0)
                            break;
                    }
                }
            }
        }
    }
}
