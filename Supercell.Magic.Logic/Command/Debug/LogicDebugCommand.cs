namespace Supercell.Magic.Logic.Command.Debug
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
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

    public sealed partial class LogicDebugCommand : LogicCommand
    {
        private LogicDebugActionType m_debugAction;
        private int m_globalId;
        private int m_debugInt;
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

        /// <summary>Game.i64 0x100963d08. Dispatch on the raw action number, including the troop cases before the jump table.</summary>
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
                            data == LogicDataTables.GetSourElixirData() || data == LogicDataTables.GetEventTokenData() ||
                            data == LogicDataTables.GetCommonOreData() || data == LogicDataTables.GetRareOreData() || data == LogicDataTables.GetEpicOreData())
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
                        // Game.i64 reads the points back after resetting them, then negates them for slot 248.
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
                    if (level.GetState() != 1)
                        break;

                    LogicGameMode mode = level.GetGameMode();
                    int shield = mode.GetShieldRemainingSeconds();
                    int guard = mode.GetVillageGuardRemainingSeconds();
                    bool setHour = this.m_debugAction == LogicDebugActionType.SET_ONE_HOUR_SHIELD;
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
                    if (level.GetState() != 1 || level.GetValue1296() != null || !playerAvatar.HasAllianceCastle())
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
                case LogicDebugActionType.HEAL_HEROES:
                case LogicDebugActionType.ZERO_HERO_HEALTH:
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
                                playerAvatar.CommodityCountChangeHelper(1, hero, 1);
                                break;
                            case LogicDebugActionType.RESET_HERO_LEVELS:
                                playerAvatar.CommodityCountChangeHelper(1, hero, -99);
                                break;
                            case LogicDebugActionType.SET_MAX_HERO_LEVELS:
                                playerAvatar.CommodityCountChangeHelper(1, hero, 99);
                                break;
                            case LogicDebugActionType.HEAL_HEROES:
                                playerAvatar.SetHeroToFullHealth(hero, true);
                                break;
                            case LogicDebugActionType.ZERO_HERO_HEALTH:
                                playerAvatar.SetHeroToZeroHealth(hero, true);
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
                    // The native prologue handles these four before the 252-entry switch.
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
                    // Not in Game.i64. The load test assumes an attacker. LogicCharacter::setUpgradeLevel
                    // (0x100af028c) reads the visitor's equipment for team zero, but homes have no visitor.
                    if (level.GetVisitorAvatar() == null)
                        break;
                    if (level.GetValue1296() != null)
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
                    goto case LogicDebugActionType.SHIELD_TO_HALF;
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

                        LogicLeagueData prevLeagueData = playerAvatar.GetLeagueTypeData();
                        LogicGamePlayUtil.UpdateLeagueRank(playerAvatar, score, false);

                        playerAvatar.GetChangeListener()
                                    .ScoreChanged(playerAvatar.GetAllianceId(), score - prevScore, 0, true, playerAvatar.GetLeagueTypeData(), prevLeagueData, 0);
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
                    LogicDebugUtil.AddDebugTroops(level, playerAvatar.GetTownHallLevel(), playerAvatar, this.m_debugAction == LogicDebugActionType.ADD_RANDOM_UNITS ? 0 : 2);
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
                        // Native setResourceCount ignores capital gold, but its random draw and callback still occur.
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
                    // LogicMission::DEBUGComplete is empty (0x100df92d0), even for an open mission.
                    break;
                case LogicDebugActionType.ADD_1000_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, 1000);
                    break;
                case LogicDebugActionType.REMOVE_1000_TROPHIES:
                    ChangeTrophyScore(level, playerAvatar, -1000);
                    break;
                case LogicDebugActionType.UNUSED_53:
                case LogicDebugActionType.UNUSED_99:
                case LogicDebugActionType.UNUSED_235:
                    // Direct branches to the success return at 0x100963e6c.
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
                    level.SetValue923(!level.GetValue923());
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
                    LogicGameObjectManager home = level.GetGameObjectManagerAt(0);
                    for (int type = 0; type <= 4; type++)
                    {
                        LogicUnitProduction production = home.GetUnitProduction(type);
                        if (production?.GetRemainingBoostTimeSecs() > 0)
                            production.SetBoostPause(true);
                    }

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
                            listener.Slot864(booster, 4, 0, 0, previous, 0, level.GetVillageType());
                        else
                            listener.Slot856(booster, 3, next - previous, max, null, 0);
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
                        int target = task.Quantity;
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
                    if (level.GetState() != 1 || level.GetValue1296() != null || !playerAvatar.HasAllianceCastle())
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
                    level.GetGameListener()?.Slot1344();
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
                case LogicDebugActionType.GIVE_PREMIUM_PASS:
                {
                    LogicBattlePassManager pass = level.GetBattlePassManager();
                    if (pass.GetSeason() != null && !pass.HasPremiumSeasonAccess())
                    {
                        pass.GivePremiumSeasonAccess();
                        level.GetOfferManager().RefreshStatus();
                    }

                    break;
                }
                case LogicDebugActionType.SET_PREMIUM_ENDED_100_DAYS_AGO:
                case LogicDebugActionType.SET_PREMIUM_ENDED_365_DAYS_AGO:
                {
                    int days = this.m_debugAction == LogicDebugActionType.SET_PREMIUM_ENDED_100_DAYS_AGO ? 100 : 365;
                    level.GetBattlePassManager().SetLastPremiumEndedForActiveSeason(level.GetGameMode().GetCurrentTime() - days * 86400);
                    level.GetGameListener()?.ReloadGame();
                    break;
                }
                case LogicDebugActionType.ADD_CHALLENGE_POINTS:
                    if (level.GetBattlePassManager().GetSeason() != null)
                        level.GetBattlePassManager().AddScore(100);
                    break;
                case LogicDebugActionType.RESET_SEASON_CHALLENGES:
                {
                    LogicBattlePassManager pass = level.GetBattlePassManager();
                    pass.EndSeason();
                    if (pass.GetSeason() != null)
                        pass.StartSeason(pass.GetSeason(), level.GetGameMode().GetCurrentTime());
                    break;
                }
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
                    LogicArrayList<int> tiers = pass.GetSeason()?.TierScores;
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
                case LogicDebugActionType.REACH_LEGEND_LEAGUE:
                {
                    LogicLeagueData league = LogicDataTables.GetLeagueDataById(22);
                    if (league != null)
                        ChangeTrophyScore(level, playerAvatar, LogicMath.Max(league.GetPlacementLimitLow() - playerAvatar.GetScore(), 0));
                    break;
                }
                case LogicDebugActionType.SPAWN_LEGACY_LOOT_CART:
                {
                    LogicGameObjectManager home = level.GetGameObjectManagerAt(0);
                    // A home obstacle violates addGameObject's capital-only check in a district.
                    if (level.GetValue1296() != null)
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
                        if (!scenery.IsDefaultBackground() && scenery.GetHomeType() != LogicVillageBackgroundData.HOME_TYPE_NPC)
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
                    break;
                case LogicDebugActionType.START_REENGAGEMENT_90_DAYS:
                case LogicDebugActionType.START_REENGAGEMENT_365_DAYS:
                    level.GetReengagementManager().ForceActivateFlow(this.m_debugAction == LogicDebugActionType.START_REENGAGEMENT_365_DAYS);
                    break;
                case LogicDebugActionType.DESTROY_ALL_BUILDINGS:
                    if (level.IsInCombatState())
                    {
                        LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);
                        for (int i = 0; i < buildings.Size(); i++)
                        {
                            LogicHitpointComponent hp = buildings[i].GetHitpointComponent();
                            hp?.CauseDamage(hp.GetHitpoints(), -1, null);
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

                    home.GetUnitProduction(0)?.CancelBoost();
                    home.GetUnitProduction(1)?.CancelBoost();
                    home.GetUnitProduction(3)?.CancelBoost();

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
                    // Game.i64 0x10163FBB0. Each preset includes one extra hour.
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
                    level.GetGameListener()?.Slot2088(level.GetLastPlayed(), absence);

                    LogicBattlePassManager pass = level.GetBattlePassManager();
                    if (pass.GetSeason() != null && pass.GetSeason().Type != LogicBattlePassSeason.TYPE_STARTER_PASS)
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
                    level.GetGameListener()?.Slot2088(0, -1);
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
                    playerAvatar.GetChangeListener().Slot1048(timestamp);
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

                        // The point actions are incremental even when the last increment exceeds the target.
                        progress.SetProgress(complete ? task.Quantity : progress.GetProgress() + points);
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
                        playerAvatar.GetChangeListener().Slot1056(5);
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
                    if ((uint) stage >= LogicLevel.STAGE_COUNT || level.GetTileMap(stage) == null ||
                        (uint) x >= level.GetTileMap(stage).GetSizeX() || (uint) y >= level.GetTileMap(stage).GetSizeY())
                        return -8;

                    bool valid;
                    switch (data)
                    {
                        case LogicBuildingData buildingData:
                            if ((buildingData.IsTownHall() || buildingData.IsTownHallVillage2() || buildingData.IsOutpost()) && manager.GetTownHall(stage) != null ||
                                buildingData.IsAllianceCastle() && manager.GetAllianceCastle() != null || buildingData.IsLaboratory() && manager.GetLaboratory() != null)
                                return -7;
                            valid = level.IsValidPlaceForBuilding(x, y, stage, buildingData.GetWidth(), buildingData.GetHeight(), null);
                            break;
                        case LogicTrapData trapData:
                            valid = level.IsValidPlaceForBuilding(x, y, stage, trapData.GetWidth(), trapData.GetHeight(), null);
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
                            valid = level.IsValidPlaceForBuilding(x, y, stage, flagData.GetWidth(), flagData.GetHeight(), null);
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

                    if ((gameObject is LogicBuilding || gameObject is LogicTrap) && (level.GetVillageType() == 1 || level.GetValue1296() != null))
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
                    if (store && level.GetValue1296() != null)
                        return -20;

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
                            if (gameObject.IsWall() && level.GetValue1296() != null)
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

                            LogicHeroData hero = gameObject.GetHeroBaseComponent()?.GetHeroData();
                            if (hero != null && playerAvatar.GetHeroState(hero) != 0)
                            {
                                if (playerAvatar.GetPet(hero, true) != null)
                                {
                                    playerAvatar.SetPet(hero, 0);
                                    playerAvatar.GetChangeListener().CommodityCountChanged(112, hero, 0);
                                }
                                int upgrade = playerAvatar.GetUnitUpgradeLevel(hero);
                                if (upgrade != 0)
                                    playerAvatar.CommodityCountChangeHelper(1, hero, -upgrade);
                                playerAvatar.SetHeroState(hero, 0);
                                playerAvatar.GetChangeListener().CommodityCountChanged(2, hero, 0);
                                if (hero == playerAvatar.GetSelectedBuilderBaseHero())
                                    playerAvatar.SetSelectedBuilderBaseHero(null);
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

                    level.GetGameListener().MapChanged();
                    level.GetTileMap(0).OnMapChanged();
                    break;
                }
                case LogicDebugActionType.SET_BUILDING_LEVEL:
                {
                    LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_globalId);
                    if (gameObject == null)
                        return -13;

                    LogicAvatar owner = level.GetHomeOwnerAvatar();
                    LogicHeroData hero;
                    int current;
                    if (gameObject is LogicBuilding building)
                    {
                        LogicHeroBaseComponent altar = building.GetHeroBaseComponent();
                        if (altar == null)
                            return -14;

                        hero = altar.GetHeroData();
                        current = altar.GetUpgradeLevel();
                        if ((uint) this.m_debugInt >= hero.GetUpgradeLevelCount() || this.m_debugInt == current)
                            break;
                        if (building.IsConstructing())
                            building.CancelConstruction();
                        if (altar.IsUpgrading())
                            altar.CancelUpgrade();
                    }
                    else if (gameObject is LogicHeroFlag flag)
                    {
                        hero = flag.GetDefendingHero(level.GetActiveLayout(0), false);
                        if (hero == null)
                            return -16;
                        current = owner.GetUnitUpgradeLevel(hero);
                        if ((uint) this.m_debugInt >= hero.GetUpgradeLevelCount() || this.m_debugInt == current)
                            break;
                    }
                    else
                        return -15;

                    owner.CommodityCountChangeHelper(1, hero, this.m_debugInt - current);
                    gameObject.GetListener()?.RefreshState();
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
                    LogicSafeResourceStorageComponent cart = level.GetGameObjectManagerAt(1).GetLootCart()?.GetSafeResourceStorageComponent();
                    if (cart == null)
                        break;
                    LogicResourceData elixir = LogicDataTables.GetElixir2Data();
                    LogicBuilderBaseDefenseLootAwardedCommand command = new LogicBuilderBaseDefenseLootAwardedCommand(null, cart.GetMax(elixir) - cart.GetCount(elixir));
                    int result = command.Execute(level);
                    command.Destruct();
                    return result;
                }
                case LogicDebugActionType.CREATE_DEBUG_EVENT:
                {
                    LogicDailyLoginManager login = level.GetDailyLoginManager();
                    if (!login.m_value64)
                        login.CreateDebugEvent();
                    level.GetGameListener()?.DebugOpenDailyLoginPopup();
                    break;
                }
                case LogicDebugActionType.REMOVE_ONGOING_EVENT:
                    level.GetDailyLoginManager().RemoveOngoingEvent(0);
                    break;
                case LogicDebugActionType.ENABLE_ALL_CALENDAR_DATA:
                    level.GetCalendar().m_value89 = true;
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
                                playerAvatar.GetChangeListener().Slot1168(hero, item, slot);
                                level.GetGameListener().Slot2120(hero, item, slot);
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
                    SetAllCharacterItemInteractionStates(level, (int) this.m_debugAction - 192);
                    break;
                case LogicDebugActionType.RELOAD_OFFERS:
                    level.GetOfferManager().ReloadOffers(level.GetHomeOwnerStoreGroup());
                    break;
                case LogicDebugActionType.ADD_TOMBSTONES:
                    if (int.TryParse(this.m_debugString, out int id) && LogicDataTables.GetDataById(id, LogicDataType.OBSTACLE) is LogicObstacleData tombstone)
                        AddTombstones(level, tombstone, 10);
                    break;
                case LogicDebugActionType.AVATAR_NOTIFICATION_208:
                    playerAvatar.GetChangeListener().Slot208();
                    break;
                case LogicDebugActionType.AVATAR_NOTIFICATION_216:
                    playerAvatar.GetChangeListener().Slot216(60000);
                    break;
                case LogicDebugActionType.ADVANCE_STREAK:
                    if (level.GetStreakEventManager().GetEvent() != null)
                        level.GetStreakEventManager().DebugAdvanceStreak();
                    break;
                case LogicDebugActionType.RESET_STREAK:
                    // The streak manager receives its avatar only when loading a home.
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
                    playerAvatar.GetChangeListener().Slot752();
                    break;
                case LogicDebugActionType.RESET_NPC_TASKS:
                case LogicDebugActionType.CLEAR_ANNIVERSARY_REWARDS:
                case LogicDebugActionType.RESET_EVENT_NPC_STARS:
                {
                    if (this.m_debugAction == LogicDebugActionType.CLEAR_ANNIVERSARY_REWARDS)
                        level.ClearClaimedAnniversaryRewards();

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
                    // LogicRewardBoxManager::printAllRewardChances("CommonPool") only prints diagnostics.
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
                    level.GetMissionManager().DebugResetTutorials(11);
                    break;
                case LogicDebugActionType.GENERATE_ARMY_LOADOUTS:
                    LogicDebugCommand.GenerateArmyLoadouts(level);
                    break;
                case LogicDebugActionType.RANDOMIZE_ARMY_LOADOUT:
                    LogicDebugCommand.RandomizeActiveArmyLoadout(level);
                    break;
                case LogicDebugActionType.PRINT_ARMY_LOADOUTS:
                    // LogicDebugCommand::printArmyLoadouts only emits client diagnostics.
                    break;
                case LogicDebugActionType.SET_DEFENDING_HERO:
                {
                    if (!(level.GetGameObjectManager().GetGameObjectByID(this.m_globalId) is LogicHeroFlag flag))
                        return -1;
                    if (this.m_intArrayArg2.Size() != 3)
                        return -2;
                    int layout = this.m_intArrayArg2[0];
                    if ((uint) layout > 12)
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

                        level.GetHomeOwnerAvatarChangeListener().Slot704(progress.GetId(), count);
                    }

                    break;
                }
                case LogicDebugActionType.CLAIM_NEXT_CLAN_EVENT_REWARD:
                    if (level.GetState() == 1 && level.GetValue1296() == null && playerAvatar?.GetAllianceId() != null)
                    {
                        LogicCalendarEventClanProgress progress = LogicClanProgressEventUtil.GetPlayerActiveEvent(level, playerAvatar, level.GetGameMode().GetCurrentTime());
                        LogicEventRewardTrack track = progress == null ? null : level.GetEventRewardTrackManager()?.GetTrack(progress.GetId(), 0);
                        if (track != null)
                        {
                            for (int i = 0; i < track.GetTiers().Size(); i++)
                            {
                                if (track.GetClaimed().IndexOf(i) == -1)
                                {
                                    level.GetHomeOwnerAvatarChangeListener().Slot712(playerAvatar.GetAllianceId(), progress.GetId(), i, track.GetTiers()[i].GetProgress());
                                    break;
                                }
                            }
                        }
                    }
                    break;
                case LogicDebugActionType.SET_ANTI_SPAM_COOLDOWN:
                    if (level.GetState() == 1)
                        LogicDebugCommand.ChangeAntiSpamCooldown(level, level.GetVillageType() == 0 ? 161 : 162, 60);
                    break;
                case LogicDebugActionType.RESET_ANTI_SPAM_COOLDOWNS:
                    playerAvatar.SetVariableById(161, 0);
                    playerAvatar.SetVariableById(162, 0);
                    break;
                case LogicDebugActionType.INCREMENT_BUILDER_ATTACKS:
                    playerAvatar.SetBuilderBaseAttackCount(playerAvatar.GetBuilderBaseAttackCount() + 1);
                    playerAvatar.GetChangeListener().Slot664();
                    break;
                case LogicDebugActionType.INCREMENT_BUILDER_DEFENSES:
                    playerAvatar.SetBuilderBaseDefenseCount(playerAvatar.GetBuilderBaseDefenseCount() + 1);
                    playerAvatar.GetChangeListener().Slot672();
                    break;
                case LogicDebugActionType.SET_DEFENCE_UNIT_PRODUCTION:
                {
                    if (!level.GetGameMode().IsInAttackPreparationMode() || level.GetVillageType() != 0 || level.GetValue1296() != null)
                        return -1;
                    LogicBuilding hall = level.GetGameObjectManager().GetTownHall();
                    if (hall != null && hall.GetDefenceUnitProduction() == null)
                    {
                        LogicDefenceUnitProductionComponent defence = new LogicDefenceUnitProductionComponent(hall);
                        defence.SetConfiguration(LogicDataTables.GetCharacterByName("Guardian Inferno Artillery", null), null, 2, 1, 0);
                        defence.m_value108 = 4;
                        hall.AddComponent(defence);
                    }
                    break;
                }
            }

            return 0;
        }

        // Game.i64 decode 0x10096ecdc and encode 0x10096eb64. Both list lengths are fixed-width ints.
        public override void Decode(ByteStream stream)
        {
            this.m_debugAction = (LogicDebugActionType) stream.ReadInt();
            this.m_debugString = stream.ReadStringReference(900000);
            this.m_globalId = stream.ReadInt();
            this.m_debugInt = stream.ReadInt();
            this.m_globalIds = LogicDebugCommand.DecodeIntArray(stream);
            this.m_intArrayArg2 = LogicDebugCommand.DecodeIntArray(stream);

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteInt((int) this.m_debugAction);
            encoder.WriteStringReference(this.m_debugString);
            encoder.WriteInt(this.m_globalId);
            encoder.WriteInt(this.m_debugInt);
            LogicDebugCommand.EncodeIntArray(encoder, this.m_globalIds);
            LogicDebugCommand.EncodeIntArray(encoder, this.m_intArrayArg2);

            base.Encode(encoder);
        }

        private static LogicArrayList<int> DecodeIntArray(ByteStream stream)
        {
            LogicArrayList<int> values = new LogicArrayList<int>();

            // Not in Game.i64: the announced count reserves no memory, as it can be any number.
            for (int i = 0, count = stream.ReadInt(); i < count; i++)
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

        // 0x10096f094 writes just the base and the three scalar arguments.
        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());
            jsonObject.Put("dA", new LogicJSONNumber((int) this.m_debugAction));
            jsonObject.Put("gi", new LogicJSONNumber(this.m_globalId));
            jsonObject.Put("int", new LogicJSONNumber(this.m_debugInt));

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
        }

        /// <summary>The clock moves first, as the upgrades compare it with their end dates. A dated star bonus skips time only when the jump reaches its end.</summary>
        private static void FastForward(LogicLevel level, LogicClientAvatar playerAvatar, int secs)
        {
            playerAvatar.SetVariableById(15, 0);
            level.GetGameMode().SetDebugFastForwardSecs(level.GetGameMode().GetDebugFastForwardSecs() + secs);
            level.FastForwardTime(secs);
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
                LogicLeagueData previousLeague = playerAvatar.GetLeagueTypeData();
                LogicGamePlayUtil.UpdateLeagueRank(playerAvatar, score, false);
                playerAvatar.GetChangeListener().ScoreChanged(playerAvatar.GetAllianceId(), score - previous, 0, true,
                                                              playerAvatar.GetLeagueTypeData(), previousLeague, 0);
            }
        }
    }
}
