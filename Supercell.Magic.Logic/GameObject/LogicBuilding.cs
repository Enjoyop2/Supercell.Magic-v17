namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Logic.Avatar.Change;

    public sealed class LogicBuilding : LogicGameObject
    {
        private int m_gear;
        private int m_upgLevel;
        private int m_direction;
        private int m_selectedWallTime;
        private int m_dieTime;
        private int m_currentMiniLevel = -1;
        private int m_eventResourceAmount;
        private int m_remainingEventResourceAmount;
        private int m_nearbyDamageSpellCooldown;
        private int m_hiddenTreasureType;
        private int m_secondaryTroopSpawnTime;
        private int m_remainingSecondaryTroops;

        private bool m_pullProjectileInFlight;
        private bool m_pullingTarget;
        private bool m_updateCombatTarget = true;
        private bool m_locked;
        private bool m_hidden;
        private bool m_hasAreaOfEffectSpell;
        private bool m_gearing;
        private int m_capitalUpgradeResources;
        private int m_capitalGoldLoot;
        private bool m_upgrading;
        internal bool m_upgradingMiniLevel;
        private bool m_mergeCompleted;
        private int m_mergeGameObjectId1;
        private int m_mergeGameObjectId2;
        private int m_gate; // One bit per layout.
        private int m_gateDraft;
        private bool m_boostPause;
        private bool m_seasonPassStampGrantedForUpgrade;
        private bool m_initialRotationComplete;
        private bool m_spellOnNearbyDamageEnabled;
        private bool m_nearbyDamageSpellPending;
        private bool m_value577; // A Ruin Witch has used the ruins.

        private readonly int[] m_weaponMode = new int[LogicLevel.LAYOUT_COUNT];
        private readonly int[] m_draftWeaponMode = new int[LogicLevel.LAYOUT_COUNT];

        private readonly LogicArrayList<LogicSpell> m_attachedSpells = new LogicArrayList<LogicSpell>();

        private LogicTimer m_constructionTimer;
        private LogicTimer m_boostCooldownTimer;
        private LogicTimer m_boostTimer;
        private LogicAttackerItemData m_shareHeroCombatData;
        private LogicSpell m_auraSpell;
        private LogicSpell m_areaOfEffectSpell;
        private LogicGameObjectFilter m_filter;
        private LogicUnitSlot m_reinforcement;

        public LogicBuilding(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            LogicBuildingData buildingData = this.GetBuildingData();

            this.m_locked = buildingData.IsLocked();
            this.m_initialRotationComplete = true;

            if (buildingData.GetHitpoints(0) > 0)
            {
                LogicHitpointComponent hitpointComponent = new LogicHitpointComponent(this, buildingData.GetHitpoints(0), 1);
                hitpointComponent.SetMaxRegenerationTime(buildingData.GetRegenerationTime(0));
                this.AddComponent(hitpointComponent);
            }

            if (buildingData.GetPartsLayout() != null)
            {
                this.AddComponent(new LogicBuildingCustomizeComponent(this));
            }

            if (buildingData == LogicDataTables.GetCapitalHouse())
            {
                this.AddComponent(new LogicAllianceMemberHomeComponent(this));
            }

            LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(0);

            if (buildingData.IsHeroTavern())
            {
                this.AddComponent(new LogicHeroTavernComponent(this));
            }

            if (buildingData.GetHeroData() != null && buildingData.IsHeroBarrack())
            {
                LogicHeroBaseComponent heroBaseComponent = new LogicHeroBaseComponent(this, buildingData.GetHeroData());

                this.AddComponent(heroBaseComponent);

                if (buildingData.GetShareHeroCombatData())
                {
                    attackerItemData = this.GetSharedHeroCombatData(0);
                    heroBaseComponent.SetSharedHeroCombatData(true);
                }
            }

            if (buildingData.IsLaboratory() || buildingData.IsPetShop())
            {
                LogicUnitUpgradeComponent unitUpgradeComponent = new LogicUnitUpgradeComponent(this);
                unitUpgradeComponent.SetEnabled(false);
                this.AddComponent(unitUpgradeComponent);
            }

            if (buildingData.GetArmySlotType() != LogicBuilderBaseArmySlotType.NONE)
            {
                LogicVillage2UnitComponent village2UnitComponent = new LogicVillage2UnitComponent(this);
                village2UnitComponent.SetEnabled(false);
                this.AddComponent(village2UnitComponent);
            }

            if (buildingData.GetUnitProduction(0) > 0)
            {
                LogicUnitProductionComponent unitProductionComponent = new LogicUnitProductionComponent(this);
                unitProductionComponent.SetEnabled(false);
                this.AddComponent(unitProductionComponent);
            }

            if (buildingData.HasCombatStorageCapacity(0))
            {
                if (buildingData.IsAllianceCastle())
                {
                    this.AddComponent(new LogicBunkerComponent(this, 0));
                }
                else
                {
                    this.AddComponent(new LogicUnitStorageComponent(this, 0));
                }
            }

            if (attackerItemData.GetDamage(0) > 0 ||
                attackerItemData.GetDamage2() > 0 ||
                buildingData.GetAreaOfEffectSpell() != null ||
                attackerItemData.GetShockwavePushStrength() > 0 ||
                attackerItemData.GetHitSpell() != null ||
                buildingData.GetSpellOnNearbyDamage() != null ||
                attackerItemData.GetReflectsDamage() ||
                buildingData.IsSeasonalDefense())
            {
                LogicCombatComponent combatComponent = new LogicCombatComponent(this);

                combatComponent.SetData(attackerItemData, 100);
                combatComponent.SetEnabled(buildingData.IsSeasonalDefense() ||
                                           attackerItemData.GetReflectsDamage() &&
                                           !this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("ReflectBuildingConstructionFix"));

                this.AddComponent(combatComponent);
            }

            if (buildingData.GetProduceResource() != null)
            {
                LogicResourceProductionComponent resourceProductionComponent = new LogicResourceProductionComponent(this, buildingData.GetProduceResource());
                resourceProductionComponent.SetEnabled(false);
                this.AddComponent(resourceProductionComponent);
            }

            if (buildingData.StoresResources())
            {
                if (buildingData.IsAllianceCastle())
                {
                    this.AddComponent(new LogicWarResourceStorageComponent(this));
                }
                else
                {
                    this.AddComponent(new LogicResourceStorageComponent(this));
                }
            }

            this.AddComponent(new LogicLayoutComponent(this));

            if (buildingData.IsSeasonalDefense())
            {
                this.AddComponent(new LogicSpecialAbilityComponent(this));
                this.AddComponent(new LogicSeasonalDefenseComponent(this));
            }

            this.InitHidden(buildingData);

            if (buildingData.GetAreaOfEffectSpell() != null && this.m_level.IsInCombatState())
            {
                this.m_hasAreaOfEffectSpell = true;

                if (this.m_filter == null)
                {
                    this.m_filter = new LogicGameObjectFilter();
                    this.m_filter.AddGameObjectType(LogicGameObjectType.CHARACTER);
                    this.m_filter.PassEnemyOnly(this);
                    this.m_filter.SetExcludeUndergroundAndGarrisonedUnits(true);
                }
            }

            if (buildingData.GetSpellOnNearbyDamage() != null && this.m_level.IsInCombatState())
            {
                this.m_spellOnNearbyDamageEnabled = true;
                this.m_nearbyDamageSpellCooldown = this.GetCombatComponentData().GetAttackSpeed();
            }

            this.RefreshWeapon(false);
        }

        public void SetPullProjectileInFlight(bool value)
        {
            this.m_pullProjectileInFlight = value;
        }

        public void SetPullingTarget(bool value)
        {
            this.m_pullingTarget = value;
        }

        public void SetUpdateCombatTarget(bool value)
        {
            this.m_updateCombatTarget = value;
        }

        public int GetEventResourceAmount()
        {
            return this.m_eventResourceAmount;
        }

        public void SetEventResourceAmount(int value)
        {
            this.m_eventResourceAmount = value;
        }

        public void SetHiddenTreasureType(int value)
        {
            this.m_hiddenTreasureType = value;
        }

        public int GetRemainingEventResourceAmount()
        {
            return this.m_remainingEventResourceAmount;
        }

        public void SetRemainingEventResourceAmount(int value)
        {
            this.m_remainingEventResourceAmount = value;
        }

        public void SetDirection(int value)
        {
            this.m_direction = value;
        }

        public LogicBuildingVariantComponent GetBuildingVariantComponent()
        {
            return (LogicBuildingVariantComponent) this.GetComponent(LogicComponentType.BUILDING_VARIANT);
        }

        public LogicBuildingVariantComponent GetOrCreateBuildingVariantComponent()
        {
            var component = this.GetBuildingVariantComponent();
            if (component == null)
            {
                component = new LogicBuildingVariantComponent(this);
                this.AddComponent(component);
            }
            return component;
        }

        public LogicBuildingData GetBuildingData()
        {
            return (LogicBuildingData) this.m_data;
        }

        public void RefreshWeapon(bool refreshCombat)
        {
            LogicBuildingData buildingData = this.GetBuildingData();
            LogicWeaponData weaponData;
            int layoutId = this.m_level.GetLayoutIndex();

            if (this.m_weaponMode[layoutId] != 0)
            {
                weaponData = (LogicWeaponData) LogicDataTables.GetDataById(this.m_weaponMode[layoutId], LogicDataType.WEAPON);
            }
            else if (buildingData.GetDefaultWeaponMode() != null)
            {
                weaponData = buildingData.GetDefaultWeaponMode();
                this.m_weaponMode[layoutId] = weaponData.GetGlobalID();
                this.m_draftWeaponMode[layoutId] = weaponData.GetGlobalID();
            }
            else
            {
                weaponData = buildingData.GetWeaponData(this.m_upgLevel);

                if (weaponData == null)
                {
                    this.RemoveComponent(LogicComponentType.WEAPON);
                    return;
                }
            }

            if (weaponData == null)
            {
                this.RemoveComponent(LogicComponentType.WEAPON);
            }
            else if (this.GetWeaponComponent()?.GetWeaponData() != weaponData)
            {
                this.RemoveComponent(LogicComponentType.WEAPON);
                this.AddComponent(new LogicWeaponComponent(this, weaponData));
            }

            LogicCombatComponent combatComponent = this.GetCombatComponent(false);

            if (refreshCombat && combatComponent != null)
            {
                combatComponent.SetEnabled(!this.IsConstructing());

                LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(this.m_upgLevel);
                LogicHeroData heroData = this.GetHeroBaseComponent()?.GetHeroData();

                if (heroData != null && buildingData.GetShareHeroCombatData())
                {
                    attackerItemData = this.GetSharedHeroCombatData(this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(heroData));
                }

                combatComponent.SetData(this.ApplyWeaponToCombatData(attackerItemData), 100);
            }
        }

        public string GetExportWeaponModeName(int layoutId, bool draftMode)
        {
            int mode = this.GetWeaponMode(layoutId, draftMode);
            LogicWeaponComponentData data = mode != 0
                ? ((LogicWeaponData) LogicDataTables.GetDataById(mode)).GetComponentData(this.m_upgLevel)
                : this.GetWeaponComponent().GetWeaponComponentData();

            return data.GetExportName();
        }

        public int GetWeaponMode(int layoutId, bool draftMode)
        {
            return draftMode ? this.m_draftWeaponMode[layoutId] : this.m_weaponMode[layoutId];
        }

        public void SetWeaponMode(int index, int layoutId, bool draftMode)
        {
            if (index >= 0 && index <= this.m_upgLevel)
            {
                int id = this.GetBuildingData().GetUnlockedWeaponMode(index).GetGlobalID();

                if (draftMode)
                {
                    this.m_draftWeaponMode[layoutId] = id;
                }
                else
                {
                    this.m_weaponMode[layoutId] = id;
                }

                this.RefreshWeapon(true);
            }
        }

        public void SetWeaponModeWithID(int id, int layoutId, bool draftMode)
        {
            if (draftMode)
            {
                this.m_draftWeaponMode[layoutId] = id;
            }
            else
            {
                this.m_weaponMode[layoutId] = id;
            }

            this.RefreshWeapon(false);
        }

        public override void OnWeaponUpgradeStarted()
        {
            this.GetCombatComponent(false)?.SetEnabled(false);
        }

        public override void OnWeaponUpgradeFinished()
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent(false);

            if (combatComponent != null)
            {
                LogicBuildingData buildingData = this.GetBuildingData();

                combatComponent.SetEnabled(!this.IsConstructing());

                LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(this.m_upgLevel);
                LogicHeroData heroData = this.GetHeroBaseComponent()?.GetHeroData();

                if (heroData != null && buildingData.GetShareHeroCombatData())
                {
                    attackerItemData = this.GetSharedHeroCombatData(this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(heroData));
                }

                combatComponent.SetData(this.ApplyWeaponToCombatData(attackerItemData), 100);
            }
        }

        private void SaveWeaponModes(LogicJSONObject jsonObject, int[] weaponMode, bool draftMode)
        {
            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                if (weaponMode[i] != 0 && !this.m_level.IsLayoutLocked(i))
                {
                    jsonObject.Put(LogicWeaponComponent.GetModeVariableName(i, draftMode), new LogicJSONNumber(weaponMode[i]));
                }
            }
        }

        private void LoadWeaponModes(LogicJSONObject jsonObject)
        {
            LogicWeaponData defaultWeaponMode = this.GetBuildingData().GetDefaultWeaponMode();

            for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
            {
                int weaponMode = this.LoadUnlockedWeaponMode(jsonObject, i, false);
                int draftWeaponMode = this.LoadUnlockedWeaponMode(jsonObject, i, true);

                if (weaponMode != 0)
                {
                    this.m_weaponMode[i] = weaponMode;
                }
                else if (this.m_weaponMode[i] == 0 && defaultWeaponMode != null)
                {
                    this.m_weaponMode[i] = defaultWeaponMode.GetGlobalID();
                }

                if (draftWeaponMode != 0)
                {
                    this.m_draftWeaponMode[i] = draftWeaponMode;
                }
                else if (this.m_draftWeaponMode[i] == 0 && defaultWeaponMode != null)
                {
                    this.m_draftWeaponMode[i] = this.m_weaponMode[i];
                }
            }
        }

        private int LoadUnlockedWeaponMode(LogicJSONObject jsonObject, int layoutId, bool draftMode)
        {
            int weaponMode = jsonObject.GetJSONNumber(LogicWeaponComponent.GetModeVariableName(layoutId, draftMode))?.GetIntValue() ?? 0;
            LogicData data = LogicDataTables.GetDataById(weaponMode, LogicDataType.WEAPON);

            for (int i = 0; data != null && i <= this.m_upgLevel; i++)
            {
                if (this.GetBuildingData().GetUnlockedWeaponMode(i) == data)
                {
                    return weaponMode;
                }
            }

            return 0;
        }

        public void InitHidden(LogicBuildingData data)
        {
            if (data.IsHidden())
            {
                if (this.m_level.IsInCombatState() || this.m_level.IsCapitalScout())
                {
                    this.m_hidden = true;

                    if (this.m_filter == null)
                    {
                        this.m_filter = new LogicGameObjectFilter();
                        this.m_filter.AddGameObjectType(LogicGameObjectType.CHARACTER);
                        this.m_filter.PassEnemyOnly(this);
                        this.m_filter.SetExcludeUndergroundAndGarrisonedUnits(true);
                    }
                }
            }
        }

        public LogicUnitProductionComponent GetUnitProductionComponent()
        {
            return (LogicUnitProductionComponent) this.GetComponent(LogicComponentType.UNIT_PRODUCTION);
        }

        public LogicUnitStorageComponent GetUnitStorageComponent()
        {
            return (LogicUnitStorageComponent) this.GetComponent(LogicComponentType.UNIT_STORAGE);
        }

        public LogicResourceStorageComponent GetResourceStorageComponentComponent()
        {
            return (LogicResourceStorageComponent) this.GetComponent(LogicComponentType.RESOURCE_STORAGE);
        }

        public LogicHeroTavernComponent GetHeroTavernComponent()
        {
            return (LogicHeroTavernComponent) this.GetComponent(LogicComponentType.HERO_TAVERN);
        }

        public LogicUnitUpgradeComponent GetUnitUpgradeComponent()
        {
            return (LogicUnitUpgradeComponent) this.GetComponent(LogicComponentType.UNIT_UPGRADE);
        }

        public LogicWarResourceStorageComponent GetWarResourceStorageComponent()
        {
            return (LogicWarResourceStorageComponent) this.GetComponent(LogicComponentType.WAR_RESOURCE_STORAGE);
        }

        public LogicVillage2UnitComponent GetVillage2UnitComponent(bool enabledOnly)
        {
            return (LogicVillage2UnitComponent) this.GetComponent(LogicComponentType.VILLAGE2_UNIT, enabledOnly);
        }

        public LogicVillage2UnitComponent GetVillage2UnitComponent()
        {
            return (LogicVillage2UnitComponent) this.GetComponent(LogicComponentType.VILLAGE2_UNIT);
        }

        public LogicTimer GetConstructionTimer()
        {
            return this.m_constructionTimer;
        }

        public int GetRemainingConstructionTime()
        {
            if (this.m_constructionTimer != null)
            {
                return this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetRemainingConstructionTimeMS()
        {
            if (this.m_constructionTimer != null)
            {
                return this.m_constructionTimer.GetRemainingMS(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetRemainingBoostCooldownTime()
        {
            if (this.m_boostCooldownTimer != null)
            {
                return this.m_boostCooldownTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public int GetGearLevel()
        {
            return this.m_gear;
        }

        public void SetGearLevel(int value)
        {
            this.m_gear = value;
        }

        public LogicAttackerItemData GetAttackerItemData()
        {
            return this.GetBuildingData().GetAttackerItemData(this.m_upgLevel);
        }

        public override int GetRemainingBoostTime()
        {
            if (this.m_boostTimer != null)
            {
                return this.m_boostTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
            }

            return 0;
        }

        public override int GetMaxFastForwardTime()
        {
            if (this.m_constructionTimer != null && !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
            {
                return LogicMath.Max(this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime()), 1);
            }

            int boostTime = this.m_boostPause ? 0 : this.GetRemainingBoostTime();

            if (this.GetBuildingData().IsClockTower() && boostTime >= 1)
            {
                return boostTime;
            }

            return -1;
        }

        public int GetMaxBoostTime()
        {
            if (this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
            {
                return LogicDataTables.GetGlobals().GetResourceProductionBoostSecs();
            }

            if (this.GetComponent(LogicComponentType.UNIT_PRODUCTION) != null)
            {
                if (this.GetUnitProductionComponent().GetProductionType() == 0)
                {
                    return LogicDataTables.GetGlobals().GetBarracksBoostSecs();
                }

                return LogicDataTables.GetGlobals().GetSpellFactoryBoostSecs();
            }

            if (this.GetComponent(LogicComponentType.HERO_BASE) != null)
            {
                LogicHeroBaseComponent heroBaseComponent = (LogicHeroBaseComponent) this.GetComponent(LogicComponentType.HERO_BASE);

                if (!heroBaseComponent.IsUpgrading() || this.m_level.CanHeroBeUsedWhileUpgrading(heroBaseComponent.GetHeroData()))
                {
                    return LogicDataTables.GetGlobals().GetHeroRestBoostSecs();
                }
            }

            if (this.GetBuildingData().IsClockTower())
            {
                return LogicDataTables.GetGlobals().GetClockTowerBoostSecs(this.m_upgLevel);
            }

            if (this.GetBuildingData().IsWorkerBuilding())
            {
                return LogicDataTables.GetGlobals().GetBuildersBoosterSecs();
            }

            if (this.GetBuildingData().IsLaboratory())
            {
                return LogicDataTables.GetGlobals().GetLaboratoryBoosterSecs();
            }

            if (this.GetBuildingData().IsPetShop())
            {
                return LogicDataTables.GetGlobals().GetPetShopBoosterSecs();
            }

            if (this.GetBuildingData().IsHeroTavern())
            {
                return LogicDataTables.GetGlobals().GetHeroRestBoostSecs();
            }

            return 0;
        }

        public int GetResourcePer100Hours()
        {
            LogicBuildingData buildingData = this.GetBuildingData();
            int resourcePer100Hours = buildingData.GetResourcePer100Hours(this.m_upgLevel);

            if (this.m_currentMiniLevel >= 0 && buildingData.GetMiniLevelData() != null)
            {
                resourcePer100Hours += buildingData.GetMiniLevelData().GetResourcePer100Hours(this.m_currentMiniLevel);
            }

            return LogicResourceFestEventUtil.ApplyResourceFestBonus(this, resourcePer100Hours);
        }

        public int GetResourceMax()
        {
            LogicBuildingData buildingData = this.GetBuildingData();
            int resourceMax = buildingData.GetResourceMax(this.m_upgLevel);

            if (this.m_currentMiniLevel >= 0 && buildingData.GetMiniLevelData() != null)
            {
                resourceMax += buildingData.GetMiniLevelData().GetResourceMax(this.m_currentMiniLevel);
            }

            return LogicResourceFestEventUtil.ApplyResourceFestBonus(this, resourceMax);
        }

        public override void DeathEvent()
        {
            base.DeathEvent();

            LogicBuildingData data = this.GetBuildingData();
            LogicAvatar visitorAvatar = this.m_level.GetVisitorAvatar();

            if (this.IsCapitalObject() && this.m_capitalGoldLoot >= 1 && (this.m_level.GetMatchType() == 12 || this.m_level.GetMatchType() == 13))
            {
                LogicResourceData capitalResourceData = LogicDataTables.GetCapitalResourceData();

                this.m_level.GetBattleLog().IncreaseStolenResourceCount(capitalResourceData, this.m_capitalGoldLoot, 0);
                this.m_listener?.ResourcesCollected(capitalResourceData, this.m_capitalGoldLoot, true);

                if (visitorAvatar.IsClientAvatar())
                {
                    int freeSpace = visitorAvatar.GetUnusedResourceCap(capitalResourceData);

                    if (freeSpace >= 1)
                    {
                        ((LogicClientAvatar) visitorAvatar).AddCapitalResource(LogicMath.Min(freeSpace, this.m_capitalGoldLoot));
                    }
                }

                LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

                if (homeOwnerAvatar != null && homeOwnerAvatar.IsNpcAvatar())
                {
                    visitorAvatar.CommodityCountChangeHelper(1, ((LogicNpcAvatar) homeOwnerAvatar).GetNpcData(), this.m_capitalGoldLoot);
                }
            }

            this.m_level.GetBattleLog().IncrementDestroyedBuildingCount(this, this.m_upgLevel);
            this.GetTileMap().OnGameObjectDestroyed(this);

            if (LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar()) == null)
            {
                int destructionXP = data.GetDestructionXP(this.m_upgLevel);

                visitorAvatar.XpGainHelper(destructionXP);
                this.m_listener?.XpGained(destructionXP);
            }

            this.SpawnUnitsFromBuilding(this.m_level.GetCalendar().GetSpawnUnitFromBuildingConf(this));

            LogicCombatComponent combatComponent = this.GetCombatComponent();
            LogicCombatItemData reinforcementData = this.m_reinforcement != null ? (LogicCombatItemData) this.m_reinforcement.GetData() : null;

            bool spellReinforcement = reinforcementData != null && reinforcementData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL;
            int troopCount = this.m_remainingSecondaryTroops;
            int shieldTime = 0;

            if (combatComponent != null && combatComponent.UsesAmmo() && combatComponent.GetSpawnOnAttack() &&
                combatComponent.GetAttackerItemData().GetSummonTroopCount() >= 1)
            {
                troopCount += combatComponent.GetAttackerItemData().GetSummonTroopCount() *
                              (combatComponent.GetAmmoCount() - combatComponent.GetAttackerItemData().GetAmmoCount());
                shieldTime = 500;
            }

            if (troopCount > 0 || reinforcementData != null && !spellReinforcement && !data.GetDefenceTroopDynamic())
            {
                if (reinforcementData != null && !spellReinforcement)
                {
                    this.SpawnUnitsFromBuilding(new LogicSpawnUnitFromBuildingConf(data, (LogicCharacterData) reinforcementData, this.m_reinforcement.GetCount(),
                                                                                   this.m_reinforcement.GetLevel(), shieldTime, false, 0));
                }
                else
                {
                    this.SpawnUnitsFromBuilding(new LogicSpawnUnitFromBuildingConf(data, data.GetSecondaryTroop(), troopCount, data.GetSecondaryTroopLvl(this.m_upgLevel) - 1,
                                                                                   shieldTime, false, 0));
                }
            }

            this.SpawnUnitsFromRemainingAmmo();

            if (this.m_hiddenTreasureType == 1)
            {
                visitorAvatar.SetVariableById(145, visitorAvatar.GetVariableById(145) + 1);
                visitorAvatar.SetVariableById(150, visitorAvatar.GetVariableById(150) + 1);
            }

            if (spellReinforcement)
            {
                LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(reinforcementData, this.m_level, this.m_villageType, this.m_stage);

                spell.SetUpgradeLevel(LogicMath.Clamp(this.m_reinforcement.GetLevel(), 0, reinforcementData.GetUpgradeLevelCount() - 1));
                spell.SetInitialPosition(this.GetMidX(), this.GetMidY());
                spell.SetDirection(this.m_direction / 1000);
                spell.SetTeam(0);

                this.GetGameObjectManager().AddGameObject(spell, -1);
            }

            this.m_listener?.RefreshState();
        }

        // The shots that are left turn into the units of their hit spell.
        private void SpawnUnitsFromRemainingAmmo()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();
            int ammo = this.GetCombatComponent() != null ? this.GetCombatComponent().GetAmmoCount() : 0;

            if (ammo < 1 || specialAbilityComponent == null || !specialAbilityComponent.GetUseRemainingAmmoOnDeath() ||
                !specialAbilityComponent.HasOverrideActive(78) || !specialAbilityComponent.HasOverrideActive(79))
            {
                return;
            }

            LogicSpellData spellData = specialAbilityComponent.GetHitSpellOverride();
            int level = specialAbilityComponent.GetHitSpellLevelOverride();

            if (spellData == null || level < 0 || level >= spellData.GetUpgradeLevelCount())
            {
                return;
            }

            for (int i = 0, size = spellData.GetSummonTroopCount(level); i < size; i++)
            {
                LogicCharacterData troop = spellData.GetSummonTroop(level, i);
                int count = LogicMath.Max(spellData.GetNumberOfHits(level), 1) * ammo * spellData.GetUnitsToSpawn(level, i);

                if (troop != null && count >= 1)
                {
                    this.SpawnUnitsFromBuilding(new LogicSpawnUnitFromBuildingConf(this.GetBuildingData(), troop, count,
                                                                                   LogicMath.Clamp(spellData.GetSpawnUpgradeLevel(level, i), 0, troop.GetUpgradeLevelCount() - 1),
                                                                                   500, false, 0));
                }
            }
        }

        public int GetMiniLevel()
        {
            return this.m_currentMiniLevel;
        }

        public void SetMiniLevel(int level)
        {
            this.m_currentMiniLevel = level;
        }

        public int GetCapitalGoldLoot()
        {
            return this.m_capitalGoldLoot;
        }

        public void SetCapitalGoldLoot(int count)
        {
            this.m_capitalGoldLoot = count;
        }

        public bool IsConstructing()
        {
            return this.m_constructionTimer != null || this.m_capitalUpgradeResources > 0;
        }

        public bool IsUpgrading()
        {
            return this.IsConstructing() && (this.m_upgrading || this.m_upgradingMiniLevel);
        }

        public bool IsGearing()
        {
            return this.m_constructionTimer != null && this.m_gearing;
        }

        public bool IsUpgradingAnything()
        {
            LogicWeaponComponent weaponComponent = this.GetWeaponComponent();

            return this.IsUpgrading() || weaponComponent != null && weaponComponent.IsUpgrading();
        }

        public bool IsLocked()
        {
            return this.m_locked;
        }

        public bool IsDebrisConsumed()
        {
            return this.m_value577;
        }

        public void ConsumeDebris()
        {
            this.m_value577 = true;
        }

        public void SetLocked(bool locked)
        {
            this.m_locked = locked;
        }

        public void Lock()
        {
            this.m_locked = true;
            this.SetUpgradeLevel(0);
        }

        public override bool IsBuilding()
        {
            return true;
        }

        public override bool IsBoostPaused()
        {
            return this.m_boostPause;
        }

        public void SetBoostPause(bool state)
        {
            this.m_boostPause = state;
        }

        public int GetUpgradeLevel()
        {
            return this.m_upgLevel;
        }

        public override bool IsWall()
        {
            return this.GetBuildingData().IsWall();
        }

        public override bool IsPassable()
        {
            if (!LogicDataTables.GetGlobals().RemoveUntriggeredTesla() || !this.GetBuildingData().IsHidden())
            {
                int state = this.m_level.GetState();

                if (state != 1 && state != 4)
                {
                    LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

                    if (hitpointComponent != null && hitpointComponent.GetHitpoints() <= 0)
                    {
                        return true;
                    }
                }

                return false;
            }

            return true;
        }

        public bool IsConnectedWall()
        {
            if (this.IsWall())
            {
                int connectedCount = 0;
                int tileX = this.GetTileX();
                int tileY = this.GetTileY();

                for (int i = -1; i < 2; i++)
                {
                    for (int j = -1; j < 2; j++)
                    {
                        if ((i | j) != 0)
                        {
                            LogicTile tile = this.GetTileMap().GetTile(tileX + i, tileY + j);

                            if (tile != null)
                            {
                                if (tile.IsFullyNotPassable())
                                {
                                    connectedCount += 1;
                                }
                                else
                                {
                                    for (int k = 0; k < tile.GetGameObjectCount(); k++)
                                    {
                                        if (tile.GetGameObject(k).IsWall())
                                        {
                                            connectedCount += 1;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                return connectedCount >= 2 && connectedCount <= 7;
            }

            return false;
        }

        public override int GetWidthInTiles()
        {
            return this.GetBuildingData().GetWidth();
        }

        public override int GetHeightInTiles()
        {
            return this.GetBuildingData().GetHeight();
        }

        public override int PassableSubtilesAtEdge()
        {
            if (!this.IsWall())
            {
                return LogicMath.Max(1, this.GetBuildingData().GetWidth() - this.GetBuildingData().GetBuildingW());
            }

            return 0;
        }

        public override int PathFinderCost()
        {
            if (this.IsWall() && this.IsAlive())
            {
                LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

                if (hitpointComponent != null)
                {
                    if (this.GetSpellTimer() <= 0)
                    {
                        int hp = hitpointComponent.GetHitpoints() / 100;
                        int maxHp = hitpointComponent.GetMaxHitpoints() / 100;
                        int wallCostBase = LogicDataTables.GetGlobals().GetWallCostBase();
                        int hpMultiplier = 4000 - wallCostBase;

                        if (this.m_selectedWallTime > 0)
                        {
                            hpMultiplier = (3 * hpMultiplier) >> 2;
                        }

                        return wallCostBase + this.Rand(0) % 256 + hp * hpMultiplier / maxHp;
                    }

                    return 100;
                }
            }

            return 0;
        }

        public override void Destruct()
        {
            base.Destruct();

            if (this.m_areaOfEffectSpell != null)
            {
                this.m_areaOfEffectSpell.SetDefensiveAreaEffectEnded(true);
                this.m_areaOfEffectSpell = null;
            }

            this.m_shareHeroCombatData = null;
            this.m_auraSpell = null;
            this.m_attachedSpells.Clear();
            this.m_reinforcement = null;

            if (this.m_filter != null)
            {
                this.m_filter.Destruct();
                this.m_filter = null;
            }

            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            if (this.m_boostCooldownTimer != null)
            {
                this.m_boostCooldownTimer.Destruct();
                this.m_boostCooldownTimer = null;
            }

            if (this.m_boostTimer != null)
            {
                this.m_boostTimer.Destruct();
                this.m_boostTimer = null;
            }
        }

        public override void Tick()
        {
            base.Tick();

            if (this.m_selectedWallTime > 0)
            {
                this.m_selectedWallTime = LogicMath.Max(this.m_selectedWallTime - 64, 0);

                if (this.m_selectedWallTime == 0)
                {
                    this.RefreshPassable();
                }
            }

            if (this.m_constructionTimer != null)
            {
                LogicGamePlayUtil.ApplyClockTowerBoostToTimer(this.m_constructionTimer, this.m_level, this.m_villageType);
                LogicGamePlayUtil.ApplyBuilderBoostToTimer(this.m_constructionTimer, this.m_level, this.m_villageType);
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(this.m_constructionTimer, this.m_level, this.m_globalId, this.m_villageType, -1);

                if (this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) <= 0)
                {
                    this.FinishConstruction(false, true);
                }
            }

            if (this.m_boostTimer != null)
            {
                if (this.m_boostTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) <= 0)
                {
                    this.m_boostTimer.Destruct();
                    this.m_boostTimer = null;

                    if (this.m_listener != null)
                    {
                        this.m_listener.RefreshState();
                    }
                }
            }

            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

            if (hitpointComponent != null)
            {
                if (this.m_level.GetState() == 1)
                {
                    hitpointComponent.EnableRegeneration(true);
                }
                else if (this.m_level.GetState() == 4 && !this.m_level.IsCapitalScout() && hitpointComponent.GetHitpoints() < hitpointComponent.GetMaxHitpoints())
                {
                    hitpointComponent.SetHitpoints(hitpointComponent.GetMaxHitpoints());
                    this.m_listener?.RefreshState();
                }
            }

            if (this.m_level.IsInCombatState())
            {
                if (this.m_hidden)
                {
                    this.UpdateHidden();
                }

                if (this.m_hasAreaOfEffectSpell)
                {
                    this.UpdateAoe();
                }

                if (this.m_spellOnNearbyDamageEnabled)
                {
                    this.UpdateSpellOnNearbyDamage();
                }

                LogicBuildingData data = this.GetBuildingData();

                if (this.IsAlive())
                {
                    if (data.GetSpawnTimer() >= 1 && this.m_remainingSecondaryTroops >= 1)
                    {
                        int unitTypes = LogicBunkerComponent.HasUnitsInsideRadius(7680, this.GetMidX(), this.GetMidY(),
                                                                                  this.m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER));
                        int troopLevel = data.GetSecondaryTroopLvl(this.m_upgLevel) - 1;

                        LogicAttackerItemData troopAttackerItemData = data.GetSecondaryTroop().GetAttackerItemData(troopLevel);

                        if (troopAttackerItemData.GetTrackAirTargets(false) && (unitTypes & 2) != 0 ||
                            troopAttackerItemData.GetTrackGroundTargets(false) && (unitTypes & 1) != 0)
                        {
                            this.m_secondaryTroopSpawnTime += this.ScaleValueWithFreeze(64);

                            if (this.m_secondaryTroopSpawnTime > data.GetSpawnTimer())
                            {
                                LogicCombatComponent combatComponent = this.GetCombatComponent();

                                int troopCount = LogicMath.Min(this.m_remainingSecondaryTroops,
                                                               combatComponent != null ? LogicMath.Max(combatComponent.GetAttackerItemData().GetSummonTroopCount(), 1) : 1);

                                this.m_secondaryTroopSpawnTime = 0;
                                this.m_remainingSecondaryTroops -= troopCount;
                                this.SpawnUnitsFromBuilding(new LogicSpawnUnitFromBuildingConf(data, data.GetSecondaryTroop(), troopCount, troopLevel, 1000, false, 0));
                            }
                        }
                    }
                }
                else
                {
                    LogicWeaponComponent weaponComponent = this.GetWeaponComponent();
                    LogicWeaponComponentData weaponComponentData = weaponComponent?.GetWeaponComponentData();

                    bool functional = !this.IsConstructing() && (weaponComponent == null || !weaponComponent.IsUpgrading());
                    int prevDieTime = this.m_dieTime;

                    if (prevDieTime == 0 && hitpointComponent != null && functional && weaponComponentData != null && weaponComponentData.GetAttackCenterOnDeath())
                    {
                        this.GetCombatComponent()?.ForceHitSelf();
                    }

                    this.m_dieTime += 64;

                    if (hitpointComponent != null && functional)
                    {
                        int dieDamageDelay = weaponComponentData != null ? weaponComponentData.GetDieDamageDelay() : data.GetDieDamageDelay();

                        if (dieDamageDelay >= prevDieTime && dieDamageDelay < this.m_dieTime)
                        {
                            int dieDamage = weaponComponentData != null ? weaponComponentData.GetDieDamage() : data.GetDieDamage(this.m_upgLevel);
                            int dieDamageRadius = weaponComponentData != null ? weaponComponentData.GetDieDamageRadius() : data.GetDieDamageRadius();
                            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                            if (specialAbilityComponent != null)
                            {
                                if (specialAbilityComponent.HasOverrideActive(28))
                                {
                                    dieDamage = specialAbilityComponent.GetDieDamage();
                                }

                                if (specialAbilityComponent.HasOverrideActive(86))
                                {
                                    dieDamageRadius = specialAbilityComponent.GetDieDamageRadius();
                                }
                            }

                            if (dieDamage >= 1 && dieDamageRadius >= 1)
                            {
                                LogicAttackerItemData attackerItemData = this.GetCombatComponent()?.GetAttackerItemData();

                                int targetType = 2;

                                if (attackerItemData != null)
                                {
                                    if (!attackerItemData.GetTrackAirTargets(false))
                                    {
                                        targetType = 1;
                                    }
                                    else if (!attackerItemData.GetTrackGroundTargets(false))
                                    {
                                        targetType = 0;
                                    }
                                }

                                this.m_level.AreaDamage(0, this.GetMidX(), this.GetMidY(), dieDamageRadius, dieDamage, null, 0, null, hitpointComponent.GetTeam(), null, targetType,
                                                        0, 0, 0, 0, false, 100, 0, this, 100, 0, 0, 0, false);

                                this.m_listener?.PlayEffect(weaponComponentData != null ? weaponComponentData.GetDieDamageEffect() : data.GetDieDamageEffect(this.m_upgLevel));

                                if (weaponComponentData != null && weaponComponentData.GetDieDamageSpell() != null)
                                {
                                    LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(weaponComponentData.GetDieDamageSpell(), this.m_level, this.m_villageType,
                                                                                                            this.m_stage);

                                    spell.SetUpgradeLevel(weaponComponent.GetWeaponLevel());
                                    spell.SetInitialPosition(this.GetMidX(), this.GetMidY());
                                    spell.SetTeam(hitpointComponent.GetTeam());

                                    this.GetGameObjectManager().AddGameObject(spell, -1);
                                }
                            }
                        }
                    }
                }

                this.UpdateAura();
            }
        }

        public override void SubTick()
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent();

            combatComponent?.SubTick();
            this.GetSpecialAbilityComponent()?.SubTick();

            if (combatComponent != null && this.m_updateCombatTarget)
            {
                if (combatComponent.GetTarget(0) != null)
                {
                    this.m_initialRotationComplete = true;

                    int angleToTarget = this.GetAngleToTarget();

                    if (angleToTarget > 0)
                    {
                        this.m_direction += 16 * this.GetTurnSpeed();
                    }
                    else if (angleToTarget < 0)
                    {
                        this.m_direction -= 16 * this.GetTurnSpeed();
                    }

                    if (angleToTarget * this.GetAngleToTarget() < 0)
                    {
                        this.m_direction = 1000 * (this.GetDirection() + this.GetAngleToTarget());
                    }

                    if (this.m_direction >= 360000)
                    {
                        this.m_direction -= 360000;
                    }
                    else if (this.m_direction < 0)
                    {
                        this.m_direction += 360000;
                    }

                    int targetingConeAngle = combatComponent.GetAttackerItemData().GetTargetingConeAngle();

                    if (targetingConeAngle > 0)
                    {
                        int aimAngle = 1000 * combatComponent.GetAimAngle(this.m_level.GetActiveLayout(this.m_villageType), false);
                        int aimOffset = this.m_direction - aimAngle;

                        if (aimOffset >= 180000)
                        {
                            aimOffset -= 360000;
                        }
                        else if (aimOffset < -180000)
                        {
                            aimOffset += 360000;
                        }

                        this.m_direction = aimAngle + LogicMath.Clamp(aimOffset, -500 * targetingConeAngle, 500 * targetingConeAngle);

                        if (this.m_direction >= 360000)
                        {
                            this.m_direction -= 360000;
                        }
                        else if (this.m_direction < 0)
                        {
                            this.m_direction += 360000;
                        }
                    }
                }
                else if (!this.m_initialRotationComplete && combatComponent.GetWakeUpTime() == 0)
                {
                    LogicBuilding townHall = this.GetGameObjectManager().GetTownHall(this.m_stage);

                    int angle = townHall != null
                        ? 1000 * LogicMath.GetAngle(this.GetMidX() - townHall.GetMidX(), this.GetMidY() - townHall.GetMidY()) - this.m_direction
                        : 0;

                    if (angle == 0)
                    {
                        this.m_initialRotationComplete = true;
                    }
                    else
                    {
                        if (angle > 180000)
                        {
                            angle -= 360000;
                        }
                        else if (angle < -179999)
                        {
                            angle += 360000;
                        }

                        int turnAngle = LogicMath.Min(LogicMath.Abs(angle), 16 * this.GetTurnSpeed());

                        this.m_direction += angle > 0 ? turnAngle : -turnAngle;

                        if (this.m_direction >= 360000)
                        {
                            this.m_direction -= 360000;
                        }
                        else if (this.m_direction < 0)
                        {
                            this.m_direction += 360000;
                        }
                    }
                }
            }

            for (int i = this.m_attachedSpells.Size() - 1; i >= 0; i--)
            {
                this.m_attachedSpells[i].SetPositionXY(this.GetMidX(), this.GetMidY(), this.m_attachedSpells[i].GetStage());
            }

            if (this.m_boostTimer != null && this.m_boostPause)
            {
                this.m_boostTimer.StartTimer(this.m_boostTimer.GetRemainingSeconds(this.m_level.GetLogicTime()), this.m_level.GetLogicTime(), false, -1);
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            if (this.m_upgLevel != 0 || this.m_constructionTimer == null || this.IsUpgrading())
            {
                jsonObject.Put("lvl", new LogicJSONNumber(this.m_upgLevel));
            }
            else
            {
                jsonObject.Put("lvl", new LogicJSONNumber(-1));
            }

            if (this.m_gearing)
            {
                jsonObject.Put("gearing", new LogicJSONBoolean(true));
            }

            if (this.m_mergeCompleted)
            {
                jsonObject.Put("mergeCompleted", new LogicJSONBoolean(true));
            }

            if (this.m_constructionTimer != null)
            {
                jsonObject.Put("const_t", new LogicJSONNumber(this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime())));

                if (this.m_constructionTimer.GetEndTimestamp() != -1)
                {
                    jsonObject.Put("const_t_end", new LogicJSONNumber(this.m_constructionTimer.GetEndTimestamp()));
                }

                if (this.m_constructionTimer.GetFastForward() > 0)
                {
                    jsonObject.Put("con_ff", new LogicJSONNumber(this.m_constructionTimer.GetFastForward()));
                }
            }

            if (this.m_capitalUpgradeResources >= 1)
            {
                jsonObject.Put("ccc", new LogicJSONNumber(this.m_capitalUpgradeResources));
            }

            if (this.m_locked)
            {
                jsonObject.Put("locked", new LogicJSONBoolean(true));
            }

            this.SaveWeaponModes(jsonObject, this.m_weaponMode, false);
            this.SaveWeaponModes(jsonObject, this.m_draftWeaponMode, true);

            if (this.m_boostTimer?.GetRemainingSeconds(this.m_level.GetLogicTime()) > 0)
            {
                this.m_boostTimer.Save(jsonObject, this.m_level.GetLogicTime(), "boost_t", "boost_t_end", "boost_t_ff");
            }

            if (this.m_boostPause)
            {
                jsonObject.Put("boost_pause", new LogicJSONBoolean(true));
            }

            if (this.m_boostCooldownTimer?.GetRemainingSeconds(this.m_level.GetLogicTime()) > 0)
            {
                this.m_boostCooldownTimer.Save(jsonObject, this.m_level.GetLogicTime(), "bcd", "bcd_end", "bcd_ff");
            }

            if (this.m_gear > 0)
            {
                jsonObject.Put("gear", new LogicJSONNumber(this.m_gear));
            }

            if (this.IsWall() && this.m_level.GetCapitalDistrict() != null && this.GetLayoutComponent() != null)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    if (this.IsGate(i, false))
                    {
                        jsonObject.Put(LogicLayoutComponent.GetGateVariableName(i, false), new LogicJSONBoolean(true));
                    }

                    if (this.IsGate(i, true))
                    {
                        jsonObject.Put(LogicLayoutComponent.GetGateVariableName(i, true), new LogicJSONBoolean(true));
                    }
                }
            }

            this.SaveReinforcement(jsonObject);

            if (this.m_currentMiniLevel >= 0)
            {
                jsonObject.Put("minilvl", new LogicJSONNumber(this.m_currentMiniLevel));
            }

            if (this.m_upgradingMiniLevel)
            {
                jsonObject.Put("upgmini", new LogicJSONBoolean(true));
            }

            if (this.m_seasonPassStampGrantedForUpgrade)
            {
                jsonObject.Put("sp_stmp_upg", new LogicJSONBoolean(true));
            }

            base.Save(jsonObject, villageType);
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (this.m_upgLevel != 0 || this.m_constructionTimer == null || this.IsUpgrading())
            {
                jsonObject.Put("lvl", new LogicJSONNumber(this.m_upgLevel));
            }
            else
            {
                jsonObject.Put("lvl", new LogicJSONNumber(-1));
            }

            if (this.m_constructionTimer != null)
            {
                jsonObject.Put("const_t", new LogicJSONNumber(this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime())));
            }

            if (this.m_capitalUpgradeResources >= 1)
            {
                jsonObject.Put("ccc", new LogicJSONNumber(this.m_capitalUpgradeResources));
            }

            if (this.m_locked)
            {
                jsonObject.Put("locked", new LogicJSONBoolean(true));
            }

            if (this.m_gear > 0)
            {
                jsonObject.Put("gear", new LogicJSONNumber(this.m_gear));
            }

            if (this.IsWall() && this.m_level.GetCapitalDistrict() != null && this.IsGate(layoutId, false))
            {
                jsonObject.Put(LogicLayoutComponent.GetGateVariableName(0, false), new LogicJSONBoolean(true));
            }

            this.SaveReinforcement(jsonObject);

            if (this.m_currentMiniLevel >= 0)
            {
                jsonObject.Put("minilvl", new LogicJSONNumber(this.m_currentMiniLevel));
            }

            if (saveState && this.GetBuildingData().IsHidden() && this.m_level.GetState() == 2)
            {
                jsonObject.Put("hidden", new LogicJSONBoolean(this.m_hidden));
            }

            if (this.m_weaponMode[layoutId] != 0)
            {
                jsonObject.Put(LogicWeaponComponent.GetModeVariableName(0, false), new LogicJSONNumber(this.m_weaponMode[layoutId]));
            }

            base.SaveToSnapshot(jsonObject, layoutId, saveState);
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            this.LoadUpgradeLevel(jsonObject);

            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            this.m_capitalUpgradeResources = 0;
            this.m_upgrading = false;
            this.m_gearing = false;
            this.m_upgradingMiniLevel = false;
            this.m_mergeCompleted = false;

            if (this.IsCapitalObject())
            {
                this.m_capitalUpgradeResources = LogicJSONHelper.GetInt(jsonObject, "ccc", 0);
                this.m_upgrading = this.m_upgLevel >= 0 && this.m_capitalUpgradeResources > 0;
            }
            else
            {
                this.LoadConstruction(jsonObject);
            }

            this.m_boostTimer?.Destruct();
            this.m_boostTimer = LogicTimer.Load(jsonObject, this.m_level.GetLogicTime(), "boost_t", "boost_t_end", "boost_t_ff");
            this.m_boostCooldownTimer?.Destruct();
            this.m_boostCooldownTimer = this.GetBuildingData().IsClockTower()
                ? LogicTimer.Load(jsonObject, this.m_level.GetLogicTime(), "bcd", "bcd_end", "bcd_ff")
                : null;

            LogicJSONBoolean boostPauseObject = jsonObject.GetJSONBoolean("boost_pause");

            if (boostPauseObject != null)
            {
                this.m_boostPause = boostPauseObject.IsTrue();
            }

            if (this.m_boostTimer == null)
            {
                if (LogicDataTables.GetGlobals().StopBoostPauseWhenBoostTimeZeroOnLoad())
                {
                    this.m_boostPause = false;
                }
            }

            if (this.IsWall() && this.m_level.GetCapitalDistrict() != null && this.GetLayoutComponent() != null)
            {
                for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
                {
                    if (LogicJSONHelper.GetBool(jsonObject, LogicLayoutComponent.GetGateVariableName(i, false)))
                    {
                        this.SetGate(i, false, true);
                    }

                    if (LogicJSONHelper.GetBool(jsonObject, LogicLayoutComponent.GetGateVariableName(i, true)))
                    {
                        this.SetGate(i, true, true);
                    }
                }
            }

            if (LogicDataTables.GetGlobals().FixMergeOldBarrackBoostPausing())
            {
                if (this.GetBuildingData().GetUnitProduction(0) > 0)
                {
                    if (this.m_boostTimer != null)
                    {
                        this.m_boostPause = false;
                        this.m_boostTimer.Destruct();
                        this.m_boostTimer = null;

                        if (this.m_boostCooldownTimer != null)
                        {
                            this.m_boostCooldownTimer.Destruct();
                            this.m_boostCooldownTimer = null;
                        }
                    }
                }
            }

            this.SetUpgradeLevel(LogicMath.Clamp(this.m_upgLevel, 0, this.GetBuildingData().GetUpgradeLevelCount() - 1));
            if (jsonObject.GetJSONObject("building_variant") != null)
                this.GetOrCreateBuildingVariantComponent();
            this.m_seasonPassStampGrantedForUpgrade = jsonObject.GetJSONBoolean("sp_stmp_upg")?.IsTrue() ?? this.m_seasonPassStampGrantedForUpgrade;
            base.Load(jsonObject);
        }

        private void LoadConstruction(LogicJSONObject jsonObject)
        {
            this.m_mergeCompleted = jsonObject.GetJSONBoolean("mergeCompleted")?.IsTrue() ?? false;

            LogicJSONBoolean gearingObject = jsonObject.GetJSONBoolean("gearing");

            if (gearingObject != null)
            {
                this.m_gearing = gearingObject.IsTrue();
            }

            LogicJSONNumber constTimeObject = jsonObject.GetJSONNumber("const_t");
            LogicJSONNumber constTimeEndObject = jsonObject.GetJSONNumber("const_t_end");
            LogicJSONNumber conFFObject = jsonObject.GetJSONNumber("con_ff");

            this.m_upgradingMiniLevel = LogicJSONHelper.GetBool(jsonObject, "upgmini");

            if (constTimeObject == null)
            {
                constTimeObject = jsonObject.GetJSONNumber("m_pUpgradeTimerRemainingSeconds");
                constTimeEndObject = jsonObject.GetJSONNumber("m_pUpgradeTimerEnd");
                conFFObject = jsonObject.GetJSONNumber("m_pUpgradeTimerFastForward");

                this.m_upgradingMiniLevel = constTimeObject != null;
            }

            if (this.m_upgradingMiniLevel)
            {
                if (!this.IsMiniLevelAvailable())
                {
                    this.m_level.GetMiniLevelManager().MiniLevelsRemoved(this);
                    this.m_upgradingMiniLevel = false;
                    this.m_currentMiniLevel = -1;
                    constTimeObject = null;
                }
                else if (this.m_currentMiniLevel >= this.GetBuildingData().GetMiniLevelData().GetLevelCount() - 1)
                {
                    constTimeObject = null;
                }
            }

            if (constTimeObject != null)
            {
                int secs = constTimeObject.GetIntValue();
                this.m_constructionTimer = new LogicTimer();
                this.m_constructionTimer.StartTimer(secs, this.m_level.GetLogicTime(), false, -1);

                if (constTimeEndObject != null)
                {
                    this.m_constructionTimer.SetEndTimestamp(constTimeEndObject.GetIntValue());
                }

                if (conFFObject != null)
                {
                    this.m_constructionTimer.SetFastForward(conFFObject.GetIntValue());
                }

                this.m_workerId = LogicJSONHelper.GetInt(jsonObject, "worker_id", 0);
                this.m_tempWorker = LogicJSONHelper.GetBool(jsonObject, "temp_worker");

                if (this.m_gearing)
                {
                    this.m_level.AllocateGearUpWorker(this);
                }
                else
                {
                    this.m_level.GetWorkerManagerById(this.m_villageType).AllocateWorker(this);
                    this.m_upgrading = this.m_upgLevel != -1 && !this.m_upgradingMiniLevel;
                }
            }
        }

        public void LoadUpgradeLevel(LogicJSONObject jsonObject)
        {
            LogicJSONNumber lvlObject = jsonObject.GetJSONNumber("lvl");

            if (lvlObject != null)
            {
                this.m_upgLevel = lvlObject.GetIntValue();
                int maxUpgLevel = this.GetBuildingData().GetUpgradeLevelCount();

                if (this.m_upgLevel >= maxUpgLevel)
                {
                    Debugger.Warning(string.Format("LogicBuilding::load() - Loaded upgrade level {0} is over max! (max = {1}) id {2} data id {3}", this.m_upgLevel, maxUpgLevel,
                                                   this.m_globalId, this.m_data.GetGlobalID()));
                    this.m_upgLevel = maxUpgLevel - 1;
                }
                else
                {
                    if (this.m_upgLevel < -1)
                    {
                        Debugger.Error("LogicBuilding::load() - Loaded an illegal upgrade level!");
                    }
                }
            }
            else
            {
                Debugger.Error("LogicBuilding::load - Upgrade level was not found!");
                this.m_upgLevel = 0;
            }

            this.m_level.DeallocateGearUpWorker(this);
            this.m_level.GetWorkerManagerById(this.m_villageType).DeallocateWorker(this);

            LogicJSONNumber gearObject = jsonObject.GetJSONNumber("gear");

            if (gearObject != null)
            {
                this.m_gear = gearObject.GetIntValue();
            }

            this.LoadWeaponModes(jsonObject);

            LogicJSONBoolean lockedObject = jsonObject.GetJSONBoolean("locked");

            if (lockedObject != null)
            {
                this.m_locked = lockedObject.IsTrue();
            }
            else
            {
                this.m_locked = false;
            }

            LogicBuildingData data = this.GetBuildingData();

            if (data.GetSecondaryTroopAttacker() > 0 || data.GetDieSpellAttacker() || data.GetDefenceTroopDynamic())
            {
                LogicJSONObject reinforcementObject = jsonObject.GetJSONObject("reinforcement");

                if (reinforcementObject != null)
                {
                    if (this.m_reinforcement == null)
                    {
                        this.m_reinforcement = new LogicUnitSlot(null, 0, 0);
                    }

                    this.m_reinforcement.ReadFromJSON(reinforcementObject);
                }
            }

            this.LoadMiniLevel(jsonObject);
        }

        private void LoadMiniLevel(LogicJSONObject jsonObject)
        {
            LogicJSONNumber miniLevelObject = jsonObject.GetJSONNumber("minilvl") ?? jsonObject.GetJSONNumber("m_currentMiniLevel");

            this.m_currentMiniLevel = miniLevelObject != null ? miniLevelObject.GetIntValue() : -1;

            if (this.m_currentMiniLevel >= 0)
            {
                this.m_level.GetMiniLevelManager().AddLoadedMiniLevels(this.m_currentMiniLevel + 1);

                if (this.IsMiniLevelAvailable())
                {
                    this.m_currentMiniLevel = LogicMath.Min(this.m_currentMiniLevel, this.GetBuildingData().GetMiniLevelData().GetLevelCount() - 1);
                }
                else
                {
                    this.m_currentMiniLevel = -1;
                    this.m_level.GetMiniLevelManager().MiniLevelsRemoved(this);
                }
            }
        }

        // Mini levels follow the last regular level.
        private bool IsMiniLevelAvailable()
        {
            return this.GetBuildingData().GetMiniLevelData() != null && this.m_upgLevel >= this.GetBuildingData().GetUpgradeLevelCount() - 1;
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            if (this.m_data.GetVillageType() == 1)
            {
                this.Load(jsonObject);
                return;
            }

            this.LoadUpgradeLevel(jsonObject);

            if (this.IsWall() && this.m_level.GetCapitalDistrict() != null && this.GetLayoutComponent() != null &&
                LogicJSONHelper.GetBool(jsonObject, LogicLayoutComponent.GetGateVariableName(0, false)))
            {
                this.m_gate = 0x3FFF;
            }

            if (loadState)
            {
                LogicJSONBoolean hiddenObject = jsonObject.GetJSONBoolean("hidden");

                if (hiddenObject != null)
                {
                    this.m_hidden = hiddenObject.IsTrue();
                }
            }

            this.SetUpgradeLevel(LogicMath.Clamp(this.m_upgLevel, 0, this.GetBuildingData().GetUpgradeLevelCount() - 1));
            if (jsonObject.GetJSONObject("building_variant") != null)
                this.GetOrCreateBuildingVariantComponent();
            base.LoadFromSnapshot(jsonObject, loadState);

            if (loadState && !this.IsAlive())
            {
                LogicWeaponComponent weaponComponent = this.GetWeaponComponent();
                int dieDamageDelay = weaponComponent != null ? weaponComponent.GetWeaponComponentData().GetDieDamageDelay() : this.GetBuildingData().GetDieDamageDelay();

                if (dieDamageDelay >= 1)
                {
                    this.m_dieTime = dieDamageDelay + 64;
                }
            }
        }

        private void SaveReinforcement(LogicJSONObject jsonObject)
        {
            LogicBuildingData data = this.GetBuildingData();

            if ((data.GetSecondaryTroopAttacker() > 0 || data.GetDieSpellAttacker() || data.GetDefenceTroopDynamic()) && this.m_reinforcement != null)
            {
                LogicJSONObject reinforcementObject = new LogicJSONObject();
                this.m_reinforcement.WriteToJSON(reinforcementObject);
                jsonObject.Put("reinforcement", reinforcementObject);
            }
        }

        public override void StopBoost()
        {
            if (this.m_boostTimer != null && this.CanStopBoost() && !this.m_boostPause)
            {
                this.m_boostPause = true;
            }
        }

        public override void FastForwardTime(int secs)
        {
            if (this.m_constructionTimer != null)
            {
                if (!this.m_constructionTimer.IsUsingEndTimestamp(this.m_level))
                {
                    int remainingTime = this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime());

                    if (remainingTime > secs)
                    {
                        base.FastForwardTime(secs);
                        this.m_constructionTimer.StartTimer(remainingTime - secs, this.m_level.GetLogicTime(), false, -1);
                    }
                    else
                    {
                        if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
                        {
                            base.FastForwardTime(secs);
                            this.m_constructionTimer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
                        }
                        else
                        {
                            base.FastForwardTime(remainingTime);
                            this.FinishConstruction(true, true);
                            base.FastForwardTime(secs - remainingTime);
                        }

                        return;
                    }
                }
                else
                {
                    this.m_constructionTimer.AdjustEndSubtick(this.m_level);

                    if (this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) == 0)
                    {
                        if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
                        {
                            base.FastForwardTime(secs);
                            this.m_constructionTimer.StartTimer(0, this.m_level.GetLogicTime(), false, -1);
                        }
                        else
                        {
                            base.FastForwardTime(0);
                            this.FinishConstruction(true, true);
                            base.FastForwardTime(secs);
                        }

                        return;
                    }

                    base.FastForwardTime(secs);
                }

                LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(this.m_constructionTimer, secs, this.m_level, this.m_data.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(this.m_constructionTimer, secs, this.m_level, this.m_data.GetVillageType());
                LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(this.m_constructionTimer, secs, this.m_level, this.m_globalId, this.m_data.GetVillageType(), -1);
            }
            else
            {
                base.FastForwardTime(secs);
            }
        }

        public override void FastForwardBoost(int secs)
        {
            base.FastForwardBoost(secs);

            if (this.GetBuildingData().IsClockTower())
            {
                if (this.m_boostCooldownTimer != null)
                {
                    int remainingSecs = this.m_boostCooldownTimer.GetRemainingSeconds(this.m_level.GetLogicTime());

                    if (remainingSecs <= secs)
                    {
                        this.m_boostCooldownTimer.Destruct();
                        this.m_boostCooldownTimer = null;

                        if (this.m_listener != null)
                        {
                            this.m_listener.RefreshState();
                        }
                    }
                    else
                    {
                        this.m_boostCooldownTimer.StartTimer(remainingSecs - secs, this.m_level.GetLogicTime(), false, -1);
                    }
                }
            }

            if (this.m_boostTimer != null)
            {
                if (!this.m_boostPause)
                {
                    int remainingSecs = this.m_boostTimer.GetRemainingSeconds(this.m_level.GetLogicTime());

                    if (remainingSecs <= secs)
                    {
                        this.m_boostTimer.Destruct();
                        this.m_boostTimer = null;

                        if (this.m_listener != null)
                        {
                            this.m_listener.RefreshState();
                        }
                    }
                    else
                    {
                        this.m_boostTimer.StartTimer(remainingSecs - secs, this.m_level.GetLogicTime(), false, -1);
                    }
                }
            }
        }

        public override int GetStrengthWeight()
        {
            LogicWeaponComponent weaponComponent = this.GetWeaponComponent();

            if (weaponComponent != null)
            {
                return weaponComponent.GetWeaponComponentData().GetStrengthWeight();
            }

            LogicSeasonalDefenseComponent seasonalDefenseComponent = this.GetSeasonalDefenseComponent();

            if (seasonalDefenseComponent != null)
            {
                return seasonalDefenseComponent.GetStrengthWeight();
            }

            int strengthWeight = this.GetBuildingData().GetStrengthWeight(this.m_upgLevel);

            return this.m_currentMiniLevel >= 0 ? strengthWeight + this.GetBuildingData().GetMiniLevelData().GetStrengthWeight(this.m_currentMiniLevel) : strengthWeight;
        }

        public bool IsFacingTowards(LogicGameObject gameObject)
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent();

            if (combatComponent != null && combatComponent.GetAttackerItemData().GetTargetingConeAngle() != 0)
            {
                return LogicMath.Abs(this.GetAngleToTarget(gameObject)) <= combatComponent.GetAttackerItemData().GetTargetingConeAngle() / 2;
            }

            if (this.GetBuildingData().IsNeedsAim())
            {
                return LogicMath.Abs(this.GetAngleToTarget(gameObject)) < 5;
            }

            return true;
        }

        public int GetAngleToTarget()
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent();

            if (combatComponent == null || combatComponent.GetTarget(0) == null)
            {
                return 0;
            }

            return this.GetAngleToTarget(combatComponent.GetTarget(0));
        }

        public int GetAngleToTarget(LogicGameObject gameObject)
        {
            int x = gameObject.GetMidX() - this.GetMidX();
            int y = gameObject.GetMidY() - this.GetMidY();

            if (x != 0 || y != 0)
            {
                return LogicMath.NormalizeAngle180(LogicMath.GetAngle(x, y) - this.GetDirection());
            }

            return 0;
        }

        public void FinishedRegenerating()
        {
            this.m_listener?.RefreshState();
        }

        public void UpdateHidden()
        {
            if (((this.m_level.GetLogicTime().GetTick() / 4) & 7) == 0 && !this.IsOvergrowthActive())
            {
                if (this.IsFullyFrozen() && !this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn("FrozenTeslasBecomeVisible"))
                {
                    return;
                }

                LogicWeaponComponent weaponComponent = this.GetWeaponComponent();

                if (this.IsConstructing() || weaponComponent != null && weaponComponent.IsUpgrading())
                {
                    this.m_hidden = false;
                }

                int triggerRadius = this.GetBuildingData().GetTriggerRadius();

                bool isInArea = this.GetGameObjectManager().IsCharacterInRange(this.GetMidX(), this.GetMidY(), triggerRadius, this.m_filter);

                if (isInArea || this.m_level.GetBattleLog().GetDestructionPercentage() > LogicDataTables.GetGlobals().GetHiddenBuildingAppearDestructionPercentage())
                {
                    if (this.m_hidden)
                    {
                        this.GetTileMap().GetDeployArea()?.OnBuildingMadeVisible(this);
                    }

                    this.m_hidden = false;
                    this.GetCombatComponent()?.RefreshCharacterTargets();
                }
            }
        }

        public bool IsMaxUpgradeLevel()
        {
            return this.m_upgLevel >= this.GetBuildingData().GetUpgradeLevelCount() - 1;
        }

        public int GetRequiredTownHallLevelForUpgrade()
        {
            int nextLevel = LogicMath.Min(this.m_upgLevel + 1, this.GetBuildingData().GetUpgradeLevelCount() - 1);

            if (this.m_data == LogicDataTables.GetDistrictHallData())
            {
                return this.m_level.GetCapitalDistrict().GetRequiredCapitalHallLevel(nextLevel);
            }

            if (this.IsCapitalObject() && this.m_level.GetCapitalDistrict().GetInstanceID() == 0)
            {
                return ((LogicCapitalBuildingData) this.m_data).GetRequiredCapitalHallLevel(nextLevel);
            }

            return this.GetBuildingData().GetRequiredTownHallLevel(nextLevel);
        }

        public int GetBoostMultiplier()
        {
            if (this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
            {
                return LogicDataTables.GetGlobals().GetResourceProductionBoostMultiplier();
            }

            if (this.GetComponent(LogicComponentType.UNIT_PRODUCTION) == null)
            {
                if (this.GetComponent(LogicComponentType.HERO_BASE) != null)
                {
                    return LogicDataTables.GetGlobals().GetHeroRestBoostMultiplier();
                }

                if (this.GetBuildingData().IsClockTower())
                {
                    return LogicDataTables.GetGlobals().GetClockTowerBoostMultiplier();
                }

                if (this.GetBuildingData().IsWorkerBuilding())
                {
                    return LogicDataTables.GetGlobals().GetBuildersBoosterSpeedUp();
                }

                if (this.GetBuildingData().IsLaboratory())
                {
                    return LogicDataTables.GetGlobals().GetLaboratoryBoosterSpeedUp();
                }

                if (this.GetBuildingData().IsPetShop())
                {
                    return LogicDataTables.GetGlobals().GetPetShopBoosterSpeedUp();
                }
            }
            else
            {
                LogicUnitProductionComponent unitProductionComponent = (LogicUnitProductionComponent) this.GetComponent(LogicComponentType.UNIT_PRODUCTION);

                if (unitProductionComponent.GetProductionType() == 1)
                {
                    return LogicDataTables.GetGlobals().GetSpellFactoryBoostNewMultiplier();
                }

                if (unitProductionComponent.GetProductionType() == 0)
                {
                    return LogicDataTables.GetGlobals().GetBarracksBoostNewMultiplier();
                }
            }

            return 1;
        }

        public bool CanUnlock(bool canCallListener)
        {
            if (this.IsConstructing() || this.m_upgLevel != 0 || !this.m_locked)
            {
                return false;
            }

            bool canUnlock = this.m_level.GetTownHallLevel(this.m_level.GetVillageType()) >= this.GetBuildingData().GetRequiredTownHallLevel(0);

            if (!canUnlock)
            {
                this.m_level.GetGameListener().TownHallLevelTooLow(this.GetRequiredTownHallLevelForUpgrade());
            }

            return canUnlock;
        }

        public bool CanUpgrade(bool canCallListener)
        {
            if (this.GetBuildingData().IsHeroTavern() && (this.GetHeroTavernComponent()?.HasPendingUnlocks() ?? true))
            {
                return false;
            }

            LogicWeaponComponent weaponComponent = this.GetWeaponComponent();

            if (weaponComponent != null && (weaponComponent.IsUpgrading() || weaponComponent.CanUpgrade()))
            {
                return false;
            }

            if (!this.IsConstructing() && !this.IsMaxUpgradeLevel() && !this.GetBuildingData().HasUpgradeTasks())
            {
                if (this.m_data == LogicDataTables.GetCapitalHallData())
                {
                    return this.GetRequiredTownHallLevelForUpgrade() < this.m_level.GetCapitalInfo().GetNumCapitalUpgrades();
                }

                if (this.m_data == LogicDataTables.GetDistrictHallData())
                {
                    return this.GetRequiredTownHallLevelForUpgrade() <= this.m_level.GetCapitalInfo().GetCapitalHallLevel();
                }

                if (this.m_level.GetTownHallLevel(this.m_villageType) >= this.GetRequiredTownHallLevelForUpgrade())
                {
                    return true;
                }

                if (canCallListener)
                {
                    this.m_level.GetGameListener().TownHallLevelTooLow(this.GetRequiredTownHallLevelForUpgrade());
                }
            }

            return false;
        }

        public bool CanUpgradeMiniLevel()
        {
            LogicMiniLevelData miniLevelData = this.GetBuildingData().GetMiniLevelData();
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            LogicWeaponComponent weaponComponent = this.GetWeaponComponent();

            if (weaponComponent != null && weaponComponent.IsUpgrading() || this.IsCapitalObject() || this.m_villageType != 0)
            {
                return false;
            }

            return miniLevelData != null && this.IsMaxUpgradeLevel() && !this.IsConstructing() && this.m_currentMiniLevel < miniLevelData.GetLevelCount() - 1 &&
                   homeOwnerAvatar != null && homeOwnerAvatar.GetTownHallLevel() >= miniLevelData.GetRequiredTownHallLevel();
        }

        public bool CanBeBoosted()
        {
            if (this.m_boostCooldownTimer != null && this.m_boostCooldownTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) > 0)
            {
                return false;
            }

            if (this.m_data.GetVillageType() == 1 && this.GetBuildingData().IsLaboratory())
            {
                return true;
            }

            if (this.m_boostTimer != null || this.GetMaxBoostTime() < 1)
            {
                return false;
            }

            return this.m_level.GetGameMode().GetCalendar().GetBuildingBoostCost(this.GetBuildingData(), this.m_upgLevel) > 0 || this.GetBuildingData().IsFreeBoost();
        }

        public bool AllowBoostPausing()
        {
            return this.GetComponent(LogicComponentType.UNIT_PRODUCTION) != null || this.GetComponent(LogicComponentType.HERO_BASE) != null ||
                   this.GetComponent(LogicComponentType.HERO_TAVERN) != null;
        }

        public bool CanStopBoost()
        {
            return this.GetComponent(LogicComponentType.UNIT_PRODUCTION) != null || this.GetComponent(LogicComponentType.HERO_BASE) != null ||
                   this.GetComponent(LogicComponentType.HERO_TAVERN) != null;
        }

        public int GetBoostCost()
        {
            return this.m_level.GetGameMode().GetCalendar().GetBuildingBoostCost(this.GetBuildingData(), this.m_upgLevel);
        }

        public bool SpeedUpConstruction(int costType)
        {
            if (!this.IsConstructing())
            {
                return false;
            }

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (costType == 1)
            {
                LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(this.m_data, playerAvatar, 1);

                if (boosterData == null)
                {
                    return false;
                }

                playerAvatar.CommodityCountChangeHelper(0, boosterData, -1);
            }
            else
            {
                int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(this.GetRemainingConstructionTime(), 0, this.m_villageType, this.m_level);

                if (!playerAvatar.HasEnoughDiamonds(speedUpCost, true, this.m_level))
                {
                    return false;
                }

                playerAvatar.UseDiamonds(speedUpCost);

                LogicData upgradeData = this.m_upgradingMiniLevel ? this.GetBuildingData().GetMiniLevelData() : this.m_data;
                int upgradeLevel = this.m_upgradingMiniLevel ? this.m_currentMiniLevel : this.m_upgLevel;
                playerAvatar.GetChangeListener().DiamondPurchaseMade(0, upgradeData.GetGlobalID(), upgradeLevel + (this.IsUpgrading() ? 2 : 1), speedUpCost, this.m_level.GetVillageType());
            }

            this.FinishConstruction(false, true);
            return true;
        }

        public bool SpeedUpBoostCooldown()
        {
            if (this.m_boostCooldownTimer != null)
            {
                int cooldownSecs = this.m_boostCooldownTimer.GetRemainingSeconds(this.m_level.GetLogicTime());

                if (cooldownSecs > 0)
                {
                    LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
                    int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(cooldownSecs, this.GetBuildingData().IsClockTower() ? 6 : 5, this.m_villageType, this.m_level);

                    if (playerAvatar.HasEnoughDiamonds(speedUpCost, true, this.m_level))
                    {
                        playerAvatar.UseDiamonds(speedUpCost);
                        playerAvatar.GetChangeListener().DiamondPurchaseMade(17, this.m_data.GetGlobalID(), this.m_upgLevel, speedUpCost, this.m_level.GetVillageType());

                        this.m_boostCooldownTimer.Destruct();
                        this.m_boostCooldownTimer = null;

                        this.Boost(this.GetMaxBoostTime(), false);

                        return true;
                    }
                }
            }

            return false;
        }

        public void StartConstructing(bool updateListener)
        {
            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            if (this.IsCapitalObject())
            {
                this.m_capitalUpgradeResources = 0;
                return;
            }

            int constructionTime = this.GetBuildingData().GetConstructionTime(this.m_upgLevel, this.m_level, 1);

            if (constructionTime <= 0)
            {
                this.FinishConstruction(updateListener, updateListener);
            }
            else
            {
                this.m_constructionTimer = new LogicTimer();
                this.m_constructionTimer.StartTimer(constructionTime, this.m_level.GetLogicTime(), true, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());

                this.m_level.GetWorkerManagerById(this.GetBuildingData().GetVillageType()).AllocateWorker(this);
            }

            if (this.m_villageType == 1 && this.m_locked)
            {
            }

            this.m_level.GetOfferManager().RefreshStatus();
            if (!this.m_seasonPassStampGrantedForUpgrade && !this.IsWall())
            {
                this.m_level.GetSeasonPassManager().AddStamp(36);
                this.m_seasonPassStampGrantedForUpgrade = true;
            }
        }

        public void DestructBoost()
        {
            if (this.m_boostTimer != null)
            {
                this.m_boostTimer.Destruct();
                this.m_boostTimer = null;
            }
        }

        public void SetMergeParameters(int gameObjectId1, int gameObjectId2)
        {
            this.m_mergeGameObjectId1 = gameObjectId1;
            this.m_mergeGameObjectId2 = gameObjectId2;
        }

        public void StartMerging(bool updateListener)
        {
            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManager();
            LogicBuilding building1 = (LogicBuilding) gameObjectManager.GetGameObjectByID(this.m_mergeGameObjectId1);
            LogicBuilding building2 = (LogicBuilding) gameObjectManager.GetGameObjectByID(this.m_mergeGameObjectId2);

            building1.m_mergeCompleted = true;
            building2.m_mergeCompleted = true;

            LogicAvatarChangeListener changeListener = this.m_level.GetHomeOwnerAvatar().GetChangeListener();
            changeListener.BuildingMerged(building1.m_globalId, building1.m_data.GetGlobalID(), building1.m_upgLevel);
            changeListener.BuildingMerged(building2.m_globalId, building2.m_data.GetGlobalID(), building2.m_upgLevel);

            this.m_mergeGameObjectId1 = 0;
            this.m_mergeGameObjectId2 = 0;
            this.StartConstructing(updateListener);
        }

        public bool HasVisibleMiniLevelUpgrades()
        {
            LogicMiniLevelData miniLevelData = this.GetBuildingData().GetMiniLevelData();

            return miniLevelData != null && this.m_upgLevel >= this.GetBuildingData().GetUpgradeLevelCount() - 1 && this.m_level.GetHomeOwnerAvatar() != null &&
                   this.m_level.GetHomeOwnerAvatar().GetTownHallLevel() >= miniLevelData.GetRequiredTownHallLevel();
        }

        public int GetTotalConstructionTime(bool next)
        {
            LogicBuildingData buildingData = this.GetBuildingData();

            if (this.IsConstructing() && this.m_upgradingMiniLevel || next && this.HasVisibleMiniLevelUpgrades())
            {
                LogicMiniLevelData miniLevelData = buildingData.GetMiniLevelData();
                return miniLevelData.GetUpgradeTime(LogicMath.Min(this.m_currentMiniLevel + 1, miniLevelData.GetLevelCount() - 1), this.m_level);
            }

            bool upgrade = this.IsConstructing() && this.m_upgrading || next && this.m_upgLevel < buildingData.GetUpgradeLevelCount() - 1;
            return buildingData.GetConstructionTime(upgrade ? this.m_upgLevel + 1 : this.m_upgLevel, this.m_level, upgrade ? 0 : 1);
        }

        public bool IsConstructingAnything()
        {
            return this.IsConstructing() || (this.GetWeaponComponent()?.IsUpgrading() ?? false);
        }

        public void SetGate(int layoutId, bool draft, bool gate)
        {
            if (draft)
            {
                this.m_gateDraft = gate ? this.m_gateDraft | 1 << layoutId : this.m_gateDraft & ~(1 << layoutId);
            }
            else
            {
                this.m_gate = gate ? this.m_gate | 1 << layoutId : this.m_gate & ~(1 << layoutId);
            }
        }

        public bool IsGate(int layoutId, bool draft)
        {
            return ((draft ? this.m_gateDraft : this.m_gate) >> layoutId & 1) != 0;
        }

        public override bool ShouldDestruct()
        {
            return this.m_mergeCompleted;
        }

        public void StartUpgrading(bool updateListener, bool gearup, bool miniLevel = false)
        {
            if (this.m_constructionTimer != null)
            {
                this.m_constructionTimer.Destruct();
                this.m_constructionTimer = null;
            }

            int constructionTime;

            if (this.IsCapitalObject())
            {
                this.m_capitalUpgradeResources = 0;
                this.m_upgrading = true;
                this.m_level.GetActionsTracker().StartedUpgrade(this.m_data, !this.m_seasonPassStampGrantedForUpgrade);
                this.m_seasonPassStampGrantedForUpgrade = true;
                return;
            }

            if (gearup)
            {
                constructionTime = this.GetBuildingData().GetGearUpTime(this.m_upgLevel, this.m_level);
                this.m_gearing = true;
            }
            else if (miniLevel)
            {
                constructionTime = this.GetBuildingData().GetMiniLevelData().GetUpgradeTime(this.m_currentMiniLevel + 1, this.m_level);
                this.m_upgradingMiniLevel = true;
            }
            else
            {
                constructionTime = this.GetBuildingData().GetConstructionTime(this.m_upgLevel + 1, this.m_level, 0);
                this.m_upgrading = true;
            }

            if (constructionTime <= 0)
            {
                this.FinishConstruction(false, updateListener);
            }
            else
            {
                this.m_level.GetWorkerManagerById(this.m_gearing ? 1 : this.GetBuildingData().GetVillageType()).AllocateWorker(this, this.m_gearing);

                if (this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
                {
                    this.GetResourceProductionComponent().CollectResources(false);
                    this.GetResourceProductionComponent().SetProduction(0, 0, true);
                }

                this.EnableComponent(LogicComponentType.RESOURCE_PRODUCTION, false);

                this.m_constructionTimer = new LogicTimer();
                this.m_constructionTimer.StartTimer(constructionTime, this.m_level.GetLogicTime(), true, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());

                if (this.m_upgradingMiniLevel)
                {
                    LogicMiniLevelData miniLevelData = this.GetBuildingData().GetMiniLevelData();
                    this.m_level.GetMiniLevelManager().UpgradeStarted(this, miniLevelData.GetBuildResource(),
                                                                      miniLevelData.GetUpgradeCost(this.m_currentMiniLevel + 1, this.m_level));
                }
            }

            if (this.m_mergeGameObjectId1 != 0)
            {
                ((LogicBuilding) this.GetGameObjectManager().GetGameObjectByID(this.m_mergeGameObjectId1)).m_mergeCompleted = true;
            }

            this.m_level.GetActionsTracker().StartedUpgrade(miniLevel ? (LogicData) this.GetBuildingData().GetMiniLevelData() : this.m_data,
                !this.m_seasonPassStampGrantedForUpgrade);
            this.m_seasonPassStampGrantedForUpgrade = true;
        }

        public void FinishConstruction(bool ignoreState, bool updateListener, bool refreshOffersOnNextTick = false)
        {
            bool inHomeState = this.m_level.IsInHomeState();

            if (inHomeState || !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome() && ignoreState)
            {
                if (this.m_level.GetHomeOwnerAvatar() != null)
                {
                    if (this.m_level.GetHomeOwnerAvatar().IsClientAvatar())
                    {
                        LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar) this.m_level.GetHomeOwnerAvatar();

                        if (this.m_constructionTimer != null)
                        {
                            this.m_constructionTimer.Destruct();
                            this.m_constructionTimer = null;
                        }

                        this.m_capitalUpgradeResources = 0;

                        if (!this.IsCapitalObject())
                        {
                            this.m_level.GetWorkerManagerById(this.m_gearing ? 1 : this.GetBuildingData().GetVillageType()).DeallocateWorker(this);
                        }

                        this.m_locked = false;

                        bool firstConstruction = false;

                        if (this.m_gearing)
                        {
                            this.m_gear += 1;

                            LogicCombatComponent combatComponent = this.GetCombatComponent(false);

                            if (combatComponent != null)
                            {
                                combatComponent.ToggleAttackMode(this.m_level.GetLayoutIndex(), false);
                            }

                            this.m_level.UpgradeCompleted(this.m_data, this.m_upgLevel, false);
                        }
                        else if (this.m_upgradingMiniLevel)
                        {
                            LogicMiniLevelData miniLevelData = this.GetBuildingData().GetMiniLevelData();

                            this.m_currentMiniLevel = LogicMath.Min(this.m_currentMiniLevel + 1, miniLevelData.GetLevelCount() - 1);
                            this.m_level.GetMiniLevelManager().UpgradeCompleted(this);
                            this.m_level.GetMiniLevelManager().MiniLevelAdded();
                            this.SetUpgradeLevel(this.m_upgLevel);
                            this.m_level.UpgradeCompleted(miniLevelData, this.m_currentMiniLevel, false);
                            this.XpGainHelper(LogicGamePlayUtil.TimeToExp(miniLevelData.GetUpgradeTime(this.m_currentMiniLevel, this.m_level)), homeOwnerAvatar, ignoreState);
                        }
                        else
                        {
                            if (this.m_upgLevel != 0 || this.m_upgrading)
                            {
                                int newUpgLevel = this.m_upgLevel + 1;

                                if (this.m_upgLevel >= this.GetBuildingData().GetUpgradeLevelCount() - 1)
                                {
                                    Debugger.Warning("LogicBuilding - Trying to upgrade to level that doesn't exist! - " + this.GetBuildingData().GetName());
                                    newUpgLevel = this.GetBuildingData().GetUpgradeLevelCount() - 1;
                                }

                                int constructionTime = this.GetBuildingData().GetConstructionTime(newUpgLevel, this.m_level, 0);
                                int xpGain = LogicGamePlayUtil.TimeToExp(constructionTime);
                                this.SetUpgradeLevel(newUpgLevel);

                                if (!this.IsCapitalObject())
                                {
                                    this.XpGainHelper(xpGain, homeOwnerAvatar, ignoreState);
                                }

                                if (this.m_data.GetGlobalID() == 1000065 && this.IsMaxUpgradeLevel())
                                {
                                    LogicBuildingData hutData = (LogicBuildingData) LogicDataTables.GetDataById(1000064);

                                    if (this.m_level.GetUnplacedBuildingCountPerData(hutData) == 0 &&
                                        this.m_level.GetGameObjectManagerAt(hutData.GetVillageType()).GetGameObjectCountByData(hutData) == 0)
                                    {
                                        this.m_level.AddUnplacedBuilding(new LogicDataSlot(hutData, 0));
                                    }
                                }

                                this.m_level.UpgradeCompleted(this.GetHeroBaseComponent()?.GetHeroData() ?? this.m_data, this.m_upgLevel, false);
                            }
                            else
                            {
                                firstConstruction = true;

                                int constructionTime = this.GetBuildingData().GetConstructionTime(0, this.m_level, 0);
                                int xpGain = LogicGamePlayUtil.TimeToExp(constructionTime);
                                this.SetUpgradeLevel(this.m_upgLevel);
                                this.m_level.UpgradeCompleted(this.m_data, 0, false);

                                if (!this.IsCapitalObject())
                                {
                                    this.XpGainHelper(xpGain, homeOwnerAvatar, ignoreState);
                                }

                                LogicCombatComponent combatComponent = this.GetCombatComponent();

                                if (combatComponent != null)
                                {
                                    if (combatComponent.UseAmmo())
                                    {
                                        combatComponent.LoadAmmo();
                                    }
                                }

                                if (this.GetComponent(LogicComponentType.HERO_BASE) != null)
                                {
                                    LogicHeroData heroData = this.GetBuildingData().GetHeroData();

                                    if (heroData != null)
                                    {
                                        int heroState = heroData.HasNoDefence() ? 2 : 3;

                                        homeOwnerAvatar.SetHeroState(heroData, heroState);
                                        homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, heroData, heroState);
                                    }
                                    else
                                    {
                                        Debugger.Warning("No hero data in herobase/altar building");
                                    }
                                }
                            }
                        }

                        if (this.m_gearing)
                        {
                            this.m_level.GetActionsTracker().FinishedGearUp(this.m_data);
                        }
                        else if (!this.IsCapitalObject())
                        {
                            this.m_level.GetActionsTracker().FinishedUpgrade(this.m_data, this.m_upgLevel);
                        }

                        if (this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
                        {
                            ((LogicResourceProductionComponent) this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION)).RestartTimer();
                        }

                        this.m_seasonPassStampGrantedForUpgrade = false;
                        this.m_upgrading = false;
                        this.m_upgradingMiniLevel = false;
                        this.m_gearing = false;
                        this.m_mergeGameObjectId1 = 0;
                        this.m_mergeGameObjectId2 = 0;

                        if (this.m_listener != null)
                        {
                            this.m_listener.RefreshState();
                        }

                        if (inHomeState)
                        {
                            this.m_level.GetActionsTracker().RefreshStatus();

                            if (refreshOffersOnNextTick)
                            {
                                this.m_level.GetOfferManager().SetValue33(true);
                            }
                            else
                            {
                                this.m_level.GetOfferManager().RefreshStatus();
                            }
                        }

                        LogicBuildingClassData buildingClassData = this.GetBuildingData().GetBuildingClass();

                        if (buildingClassData.IsTownHall() || buildingClassData.IsTownHall2())
                        {
                            this.m_level.TownhallUpgraded(this.m_data.GetVillageType());
                            this.m_level.GetOfferManager().RefreshStatus();
                        }

                        if (buildingClassData.IsTownHall2() && this.m_upgLevel >= 1)
                        {
                            this.m_level.GetGameObjectManagerAt(1).Village2TownHallFixed();
                        }
                        else if (this.GetBuildingData().IsLaboratory() && this.m_data.GetVillageType() == 1 && homeOwnerAvatar.GetMaxedOutArmy())
                        {
                            this.m_level.GetGameObjectManagerAt(1).RefreshArmyCampSize();
                        }

                        this.m_level.GetMissionManager().OnBuildingCompleted(this.GetBuildingData(), this.m_upgLevel);

                        if (firstConstruction && inHomeState && this.GetBuildingData().HasUpgradeTasks())
                        {
                            this.m_level.GetUpgradeTaskManager().RefreshProgress(this);
                        }

                        if (inHomeState && this.GetBuildingData().IsAllianceCastle())
                        {
                            this.m_level.RefreshFriendlyArmyClanCastleUnits();
                        }

                        return;
                    }
                }

                Debugger.Warning("LogicBuilding::finishCostruction failed - Avatar is null or not client avatar");
            }
        }

        public void CancelConstruction()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
            {
                if (this.IsConstructing())
                {
                    this.m_constructionTimer?.Destruct();
                    this.m_constructionTimer = null;
                    this.m_capitalUpgradeResources = 0;

                    bool upgrading = this.m_upgrading;
                    bool gearing = this.m_gearing;

                    this.m_upgrading = false;
                    this.m_gearing = false;

                    if (this.m_upgradingMiniLevel)
                    {
                        this.m_upgradingMiniLevel = false;
                        this.SetUpgradeLevel(this.m_upgLevel);
                        this.m_level.GetMiniLevelManager().UpgradeCanceled(this, LogicDataTables.GetGlobals().GetBuildCancelMultiplier());
                        this.m_level.GetWorkerManagerById(this.m_data.GetVillageType()).DeallocateWorker(this);

                        if (this.m_listener != null)
                        {
                            this.m_listener.RefreshState();
                        }

                        return;
                    }

                    int upgLevel = this.m_upgLevel;

                    if (upgrading)
                    {
                        this.SetUpgradeLevel(this.m_upgLevel);
                        upgLevel += 1;
                    }

                    if (this.IsCapitalObject())
                    {
                        if (upgLevel == 0)
                        {
                            this.GetGameObjectManager().RemoveGameObject(this);
                        }
                        else
                        {
                            this.m_listener?.RefreshState();
                        }

                        return;
                    }

                    LogicBuildingData data = this.GetBuildingData();
                    LogicResourceData buildResourceData = data.GetBuildResource(upgLevel);

                    int buildCost = data.GetBuildCost(upgLevel, this.m_level);

                    if (gearing)
                    {
                        buildResourceData = data.GetGearUpResource();
                        buildCost = data.GetGearUpCost(this.m_upgLevel, this.m_level);
                    }

                    homeOwnerAvatar.CommodityCountChangeHelper(0, buildResourceData, LogicMath.Max(LogicDataTables.GetGlobals().GetBuildCancelMultiplier() * buildCost / 100, 0));

                    if (gearing)
                    {
                        this.m_level.DeallocateGearUpWorker(this);
                    }
                    else
                    {
                        this.m_level.GetWorkerManagerById(this.m_data.GetVillageType()).DeallocateWorker(this);

                        if (upgLevel == 0)
                        {
                            this.GetGameObjectManager().RemoveGameObject(this);
                            return;
                        }
                    }

                    if (this.m_listener != null)
                    {
                        this.m_listener.RefreshState();
                    }
                }
            }
        }

        public void Boost(int boostSecs, bool booster)
        {
            int remainingSecs = 0;

            if (this.m_boostTimer != null)
            {
                if (booster)
                {
                    remainingSecs = this.m_boostTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
                }

                this.m_boostTimer.Destruct();
                this.m_boostTimer = null;
            }

            if (!booster && this.GetBuildingData().IsClockTower())
            {
                this.m_boostCooldownTimer = new LogicTimer();
                this.m_boostCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetClockTowerBoostCooldownSecs() + boostSecs, this.m_level.GetLogicTime(), false, -1);
            }

            this.m_boostTimer = new LogicTimer();
            this.m_boostTimer.StartTimer(remainingSecs + boostSecs, this.m_level.GetLogicTime(), false, -1);
        }

        public void SetUpgradeLevel(int level)
        {
            LogicBuildingData buildingData = (LogicBuildingData) this.m_data;

            this.m_upgLevel = LogicMath.Clamp(level, 0, buildingData.GetUpgradeLevelCount() - 1);

            if (LogicDataTables.GetTable(LogicDataType.GUARDIAN) != null)
            {
                bool housesGuardians = buildingData.GetHousesGuardians(this.m_upgLevel) &&
                                       (!this.IsConstructing() || this.m_upgrading || this.m_upgradingMiniLevel);
                bool attached = this.GetComponent(LogicComponentType.GUARDIAN) != null;
                if (housesGuardians && !attached)
                    this.AddComponent(new LogicGuardianComponent(this));
                else if (!housesGuardians && attached)
                    this.RemoveComponent(LogicComponentType.GUARDIAN);
                if (housesGuardians || attached)
                    this.m_level.GetGuardianManager().Initialize();
                if (housesGuardians != attached)
                    this.m_level.GetGameListener()?.GuardianHousingChanged();
            }

            if ((buildingData.GetDefenceTroopCharacter(this.m_upgLevel) != null || buildingData.GetDefenceTroopDynamic()) && this.GetDefenceUnitProduction() == null)
            {
                this.AddComponent(new LogicDefenceUnitProductionComponent(this));
            }

            if (this.m_level.GetHomeOwnerAvatar() != null)
            {
                this.m_level.GetHomeOwnerAvatar().RefreshOffersOnNextTick();

                if (buildingData.IsAllianceCastle() && !this.m_locked)
                {
                    this.m_level.GetHomeOwnerAvatar().GetChangeListener().SetAllianceCastleLevel(this.m_upgLevel);
                    this.m_level.GetHomeOwnerAvatar().SetAllianceCastleLevel(this.m_upgLevel);

                    LogicBuilding building = this.m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

                    if (building != null)
                    {
                        building.SetTreasurySize();
                    }
                }
                else if (buildingData.IsTownHall())
                {
                    if (this.m_level.GetHomeOwnerAvatar().GetTownHallLevel() != this.m_upgLevel)
                    {
                        this.m_level.GetHomeOwnerAvatar().GetChangeListener().SetTownHallLevel(this.m_upgLevel);
                        this.m_level.GetHomeOwnerAvatar().SetTownHallLevel(this.m_upgLevel);

                        LogicBuilding building = this.m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

                        if (building != null)
                        {
                            building.SetTreasurySize();
                        }
                    }
                }
                else if (buildingData.IsTownHallVillage2())
                {
                    if (this.m_level.GetHomeOwnerAvatar().GetVillage2TownHallLevel() != this.m_upgLevel)
                    {
                        this.m_level.GetHomeOwnerAvatar().GetChangeListener().SetVillage2TownHallLevel(this.m_upgLevel);
                        this.m_level.GetHomeOwnerAvatar().SetVillage2TownHallLevel(this.m_upgLevel);
                        this.m_level.GetGameObjectManagerAt(1).GetLootCart()?.RefreshResourceStorageCapacity();
                    }
                }
                else if (buildingData.IsLaboratory())
                {
                    if (buildingData.GetVillageType() == 1)
                    {
                        this.m_level.GetHomeOwnerAvatar().SetLaboratoryLevelVillage2(this.m_upgLevel);
                    }
                    else
                    {
                        this.m_level.GetHomeOwnerAvatar().SetLaboratoryLevel(this.m_upgLevel);
                    }
                }
                else if (!this.IsConstructing() || this.m_upgrading)
                {
                    if (buildingData.IsPetShop())
                    {
                        this.m_level.GetHomeOwnerAvatar().SetPetShopLevel(this.m_upgLevel);
                    }
                    else if (buildingData == LogicDataTables.GetRecoveryBuildingData())
                    {
                        this.m_level.GetHomeOwnerAvatar().SetRecoveryBuildingLevel(this.m_upgLevel);
                    }
                    else if (buildingData.IsBlacksmith())
                    {
                        this.m_level.GetHomeOwnerAvatar().SetBlacksmithLevel(this.m_upgLevel);
                    }
                    else if (buildingData.IsHeroTavern())
                    {
                        this.m_level.GetHomeOwnerAvatar().SetHeroTavernLevel(this.m_upgLevel);
                    }
                }

                if (buildingData.GetUnitProduction(this.m_upgLevel) >= 1)
                {
                    this.m_level.GetHomeOwnerAvatar().SetProductionBuildingLevel(this);
                }
            }

            if (this.m_upgLevel != 0 || this.m_upgrading || !this.IsConstructing())
            {
                bool enable = !this.IsConstructing();

                this.EnableComponent(LogicComponentType.UNIT_PRODUCTION, enable || this.m_upgrading || this.m_upgradingMiniLevel);
                this.EnableComponent(LogicComponentType.UNIT_UPGRADE, !this.m_locked);
                this.EnableComponent(LogicComponentType.COMBAT, enable);
                this.EnableComponent(LogicComponentType.VILLAGE2_UNIT, enable);
                this.EnableComponent(LogicComponentType.RESOURCE_PRODUCTION, enable);

                LogicUnitStorageComponent unitStorageComponent = this.GetUnitStorageComponent();

                if (unitStorageComponent != null)
                {
                    unitStorageComponent.SetMaxCapacity(buildingData.GetCombatStorageCapacity(this.m_upgLevel, unitStorageComponent.GetStorageType()));
                }

                LogicBunkerComponent bunkerComponent = this.GetBunkerComponent();

                if (bunkerComponent != null)
                {
                    bunkerComponent.SetMaxCapacity(buildingData.GetUnitStorageCapacity(this.m_upgLevel));
                }

                LogicDefenceUnitProductionComponent defenceUnitProductionComponent = this.GetDefenceUnitProduction();

                if (defenceUnitProductionComponent != null && buildingData.GetDefenceTroopDynamic())
                {
                    if (this.m_reinforcement != null && this.m_reinforcement.GetCount() >= 1 && this.m_reinforcement.GetData() != null &&
                        ((LogicCombatItemData) this.m_reinforcement.GetData()).GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    {
                        defenceUnitProductionComponent.SetDefenceTroops((LogicCharacterData) this.m_reinforcement.GetData(), null, this.m_reinforcement.GetCount(),
                                                                        this.m_reinforcement.GetLevel(), 1);
                    }
                    else
                    {
                        defenceUnitProductionComponent.SetDefenceTroops(null, null, 0, 0, 1);
                    }
                }
                else if (defenceUnitProductionComponent != null)
                {
                    defenceUnitProductionComponent.SetDefenceTroops(buildingData.GetDefenceTroopCharacter(this.m_upgLevel), buildingData.GetDefenceTroopCharacter2(this.m_upgLevel),
                                                     buildingData.GetDefenceTroopCount(this.m_upgLevel), buildingData.GetDefenceTroopLevel(this.m_upgLevel), 1);
                }

                LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

                if (hitpointComponent != null)
                {
                    if (this.m_locked)
                    {
                        hitpointComponent.SetMaxHitpoints(0);
                        hitpointComponent.SetHitpoints(0);
                        hitpointComponent.SetMaxRegenerationTime(100);
                    }
                    else
                    {
                        int hitpoints = this.GetHitpoints(0);

                        hitpointComponent.SetMaxHitpoints(hitpoints);
                        hitpointComponent.SetHitpoints(hitpointComponent.GetMaxHitpoints());
                        hitpointComponent.SetMaxRegenerationTime(buildingData.GetRegenerationTime(this.m_upgLevel));
                    }
                }

                LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(this.m_upgLevel);

                if (this.GetHeroBaseComponent()?.GetHeroData() != null && buildingData.GetShareHeroCombatData())
                {
                    attackerItemData = this.GetSharedHeroCombatData(0);
                }

                this.RefreshWeapon(false);

                LogicCombatComponent combatComponent = this.GetCombatComponent(false);

                if (attackerItemData.GetDamage(0) > 0 ||
                    attackerItemData.GetDamage2() > 0 ||
                    buildingData.GetAreaOfEffectSpell() != null ||
                    attackerItemData.GetShockwavePushStrength() > 0 ||
                    attackerItemData.GetHitSpell() != null ||
                    this.GetComponent(LogicComponentType.WEAPON, false) != null ||
                    buildingData.GetSpellOnNearbyDamage() != null ||
                    attackerItemData.GetReflectsDamage() ||
                    buildingData.IsSeasonalDefense())
                {
                    if (combatComponent == null)
                    {
                        combatComponent = new LogicCombatComponent(this);
                        combatComponent.SetEnabled(enable);
                        this.AddComponent(combatComponent);
                    }

                    combatComponent.SetData(this.ApplyWeaponToCombatData(attackerItemData), 100);
                }
                else if (combatComponent != null)
                {
                    this.RemoveComponent(LogicComponentType.COMBAT);
                    this.m_shareHeroCombatData = null;
                }

                LogicResourceProductionComponent resourceProductionComponent = this.GetResourceProductionComponent();

                if (resourceProductionComponent != null)
                {
                    resourceProductionComponent.SetProduction(this.GetResourcePer100Hours(), this.GetResourceMax(), true);
                }

                LogicResourceStorageComponent resourceStorageComponent = this.GetResourceStorageComponentComponent();

                if (resourceStorageComponent != null)
                {
                    LogicArrayList<int> maxStoredResourceCounts = buildingData.GetMaxStoredResourceCounts(this.m_upgLevel);

                    if (this.m_currentMiniLevel >= 0 && buildingData.GetMiniLevelData() != null)
                    {
                        LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
                        LogicArrayList<int> buffedResourceCounts = new LogicArrayList<int>(resourceTable.GetItemCount());

                        for (int i = 0; i < resourceTable.GetItemCount(); i++)
                        {
                            buffedResourceCounts.Add(maxStoredResourceCounts[i] +
                                                     buildingData.GetMiniLevelData().GetMaxStoredResourceBuff(this.m_currentMiniLevel, (LogicResourceData) resourceTable.GetItemAt(i)));
                        }

                        maxStoredResourceCounts = buffedResourceCounts;
                    }

                    resourceStorageComponent.SetMaxArray(maxStoredResourceCounts);
                    resourceStorageComponent.SetMaxPercentageArray(buildingData.GetMaxPercentageStoredResourceCounts(this.m_upgLevel));
                }

                this.SetTreasurySize();
                this.m_remainingSecondaryTroops = buildingData.GetSecondaryTroopCnt(this.m_upgLevel);

                if (this.m_reinforcement == null)
                {
                    if (buildingData.GetDieSpellAttacker())
                    {
                        this.m_reinforcement = new LogicUnitSlot(LogicDataTables.GetLightningData(), 0, 1);
                    }
                    else if (buildingData.GetSecondaryTroopAttacker() == 1 || buildingData.GetDefenceTroopDynamic())
                    {
                        this.m_reinforcement = new LogicUnitSlot(LogicDataTables.GetBarbarianData(), 0, 1);
                    }
                    else if (buildingData.GetSecondaryTroopAttacker() == 2)
                    {
                        this.m_reinforcement = new LogicUnitSlot(LogicDataTables.GetTable(LogicDataType.PET).GetItemAt(0), 0, 1);
                    }
                }

                if (buildingData.HasSpecialAbilities(this.m_upgLevel))
                {
                    LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                    if (specialAbilityComponent == null)
                    {
                        specialAbilityComponent = new LogicSpecialAbilityComponent(this);
                        this.AddComponent(specialAbilityComponent);
                    }

                    LogicArrayList<LogicSpecialAbilityData> specialAbilities = buildingData.GetSpecialAbilities(this.m_upgLevel);
                    LogicArrayList<int> specialAbilitiesLevel = buildingData.GetSpecialAbilitiesLevel(this.m_upgLevel);
                    LogicMiniLevelData miniLevelData = buildingData.GetMiniLevelData();

                    if (miniLevelData != null && miniLevelData.HasSpecialAbilityLevelBuff(this.m_currentMiniLevel))
                    {
                        LogicArrayList<int> buffedLevels = new LogicArrayList<int>(specialAbilities.Size());

                        for (int i = 0; i < specialAbilities.Size(); i++)
                        {
                            buffedLevels.Add(LogicMath.Min(specialAbilitiesLevel[i] + miniLevelData.GetSpecialAbilityLevelBuff(this.m_currentMiniLevel, i),
                                                           specialAbilities[i].GetLevelCount()));
                        }

                        specialAbilitiesLevel = buffedLevels;
                    }

                    specialAbilityComponent.SetData(specialAbilities, specialAbilitiesLevel);
                }

                this.GetBuildingVariantComponent()?.RefreshState(this.m_level.GetLayoutIndex(this.m_villageType), false);
            }
        }

        private void RemoveMiniLevelsAboveTownHall(int townHallLevel)
        {
            if (this.m_currentMiniLevel < 0 && !this.m_upgradingMiniLevel ||
                this.IsMiniLevelAvailable() && townHallLevel >= this.GetBuildingData().GetMiniLevelData().GetRequiredTownHallLevel())
            {
                return;
            }

            this.m_currentMiniLevel = -1;

            if (this.m_upgradingMiniLevel)
            {
                this.m_upgradingMiniLevel = false;

                if (this.m_constructionTimer != null)
                {
                    this.m_constructionTimer.Destruct();
                    this.m_constructionTimer = null;
                }

                this.m_level.GetWorkerManagerById(this.m_villageType).DeallocateWorker(this);
            }

            this.m_level.GetMiniLevelManager().MiniLevelsRemoved(this);
            this.SetUpgradeLevel(this.m_upgLevel);
        }

        public void SetTreasurySize()
        {
            LogicBuildingData data = this.GetBuildingData();
            LogicWarResourceStorageComponent component = this.GetWarResourceStorageComponent();

            if (data.IsAllianceCastle() && LogicDataTables.GetGlobals().TreasurySizeBasedOnTownHall())
            {
                LogicTownhallLevelData townhallLevelData = LogicDataTables.GetTownHallLevel(this.m_level.GetTownHallLevel(0));

                if (townhallLevelData != null)
                {
                    component.SetMaxArray(townhallLevelData.GetTreasuryCaps());
                    return;
                }
            }

            if (component != null)
            {
                component.SetMaxArray(data.GetMaxStoredResourceCounts(this.m_upgLevel));
            }
        }

        public override void LoadingFinished()
        {
            base.LoadingFinished();

            if (this.IsCapitalObject())
            {
                if (this.m_capitalUpgradeResources >= 1)
                {
                    if (this.IsMaxUpgradeLevel())
                    {
                        this.CancelConstruction();
                    }
                    else if (this.m_capitalUpgradeResources >= this.GetBuildingData().GetBuildCost(this.m_upgLevel + 1, this.m_level))
                    {
                        this.FinishConstruction(false, false);
                    }
                }
            }
            else if (this.m_constructionTimer != null)
            {
                LogicBuildingData buildingData = this.GetBuildingData();

                int remainingSecs = this.m_constructionTimer.GetRemainingSeconds(this.m_level.GetLogicTime());
                int totalSecs = 0;

                if (this.m_gearing)
                {
                    totalSecs = buildingData.GetGearUpTime(this.m_upgLevel, this.m_level);
                }
                else if (this.m_upgradingMiniLevel)
                {
                    totalSecs = buildingData.GetMiniLevelData().GetUpgradeTime(this.m_currentMiniLevel + 1, this.m_level);
                }
                else
                {
                    int upgLevel = this.m_upgrading ? this.m_upgLevel : -1;

                    if (upgLevel < buildingData.GetUpgradeLevelCount() - 1)
                    {
                        totalSecs = buildingData.GetConstructionTime(upgLevel + 1, this.m_level, 0);
                    }
                }

                if (remainingSecs > totalSecs)
                {
                    this.m_constructionTimer.StartTimer(totalSecs, this.m_level.GetLogicTime(), true, this.m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
                }
            }

            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null)
            {
                LogicBuildingData buildingData = this.GetBuildingData();

                if (buildingData.IsAllianceCastle() && !this.m_locked)
                {
                    if (homeOwnerAvatar.GetAllianceCastleLevel() != this.m_upgLevel)
                    {
                        this.m_level.GetHomeOwnerAvatar().GetChangeListener().SetAllianceCastleLevel(this.m_upgLevel);
                        this.m_level.GetHomeOwnerAvatar().SetAllianceCastleLevel(this.m_upgLevel);

                        LogicBuilding building = this.m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

                        if (building != null)
                        {
                            building.SetTreasurySize();
                        }
                    }
                }
                else if (buildingData.IsTownHall())
                {
                    if (homeOwnerAvatar.GetTownHallLevel() != this.m_upgLevel)
                    {
                        this.m_level.GetHomeOwnerAvatar().GetChangeListener().SetTownHallLevel(this.m_upgLevel);
                        this.m_level.GetHomeOwnerAvatar().SetTownHallLevel(this.m_upgLevel);

                        LogicBuilding building = this.m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

                        if (building != null)
                        {
                            building.SetTreasurySize();
                        }
                    }
                }
                else if (buildingData.IsTownHallVillage2())
                {
                    if (homeOwnerAvatar.GetVillage2TownHallLevel() != this.m_upgLevel)
                    {
                        this.m_level.GetHomeOwnerAvatar().GetChangeListener().SetVillage2TownHallLevel(this.m_upgLevel);
                        this.m_level.GetHomeOwnerAvatar().SetVillage2TownHallLevel(this.m_upgLevel);
                        this.m_level.GetGameObjectManagerAt(1).GetLootCart()?.RefreshResourceStorageCapacity();
                    }
                }
                else if (buildingData.IsLaboratory())
                {
                    if (buildingData.GetVillageType() == 1)
                    {
                        homeOwnerAvatar.SetLaboratoryLevelVillage2(this.m_upgLevel);
                    }
                    else
                    {
                        homeOwnerAvatar.SetLaboratoryLevel(this.m_upgLevel);
                    }
                }
                else if (!this.IsConstructing() || this.m_upgrading)
                {
                    if (buildingData.IsPetShop())
                    {
                        homeOwnerAvatar.SetPetShopLevel(this.m_upgLevel);
                    }
                    else if (buildingData == LogicDataTables.GetRecoveryBuildingData())
                    {
                        homeOwnerAvatar.SetRecoveryBuildingLevel(this.m_upgLevel);
                    }
                    else if (buildingData.IsBlacksmith())
                    {
                        homeOwnerAvatar.SetBlacksmithLevel(this.m_upgLevel);
                    }
                    else if (buildingData.IsHeroTavern())
                    {
                        homeOwnerAvatar.SetHeroTavernLevel(this.m_upgLevel);
                    }
                }

                if (buildingData.GetUnitProduction(this.m_upgLevel) >= 1)
                {
                    homeOwnerAvatar.SetProductionBuildingLevel(this);
                }

                this.RemoveMiniLevelsAboveTownHall(homeOwnerAvatar.GetTownHallLevel());
            }

            LogicBuildingData data = this.GetBuildingData();
            LogicAttackerItemData attackerItemData = data.GetAttackerItemData(this.m_upgLevel);
            LogicCombatComponent combatComponent = this.GetCombatComponent();

            if (combatComponent != null)
            {
                if (combatComponent.GetAttackerItemData().GetTargetingConeAngle() >= 1)
                {
                    this.m_direction = 1000 * combatComponent.GetAimAngle(this.m_level.GetActiveLayout(this.m_villageType), false);
                }
                else if (data.IsWorkerBuilding())
                {
                    this.m_initialRotationComplete = false;
                }
                else
                {
                    LogicBuilding townHall = this.GetGameObjectManager().GetTownHall(this.m_stage);

                    if (townHall != null)
                    {
                        this.m_direction = 1000 * LogicMath.GetAngle(this.GetMidX() - townHall.GetMidX(), this.GetMidY() - townHall.GetMidY());
                    }
                }

                LogicHeroData heroData = this.GetHeroBaseComponent()?.GetHeroData();

                if (heroData != null && data.GetShareHeroCombatData())
                {
                    int heroUpgLevel = homeOwnerAvatar.GetUnitUpgradeLevel(heroData);

                    attackerItemData = this.GetSharedHeroCombatData(heroUpgLevel);

                    if (homeOwnerAvatar.IsHeroAvailableForDefense(heroData))
                    {
                        LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

                        if (hitpointComponent != null && !this.m_locked && this.m_level.IsInCombatState())
                        {
                            hitpointComponent.SetMaxHitpoints(heroData.GetHitpoints(heroUpgLevel));
                            hitpointComponent.SetHitpoints(hitpointComponent.GetMaxHitpoints());
                            hitpointComponent.SetMaxRegenerationTime(data.GetRegenerationTime(this.m_upgLevel));
                        }
                    }
                    else
                    {
                        combatComponent.SetEnabled(false);
                    }
                }
            }

            this.GetCombatComponent(false)?.SetData(this.ApplyWeaponToCombatData(attackerItemData), 100);
        }

        public override void GetChecksum(ChecksumHelper checksum, bool includeGameObjects)
        {
            checksum.StartObject("LogicBuilding");

            base.GetChecksum(checksum, includeGameObjects);

            if (this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
            {
                this.GetComponent(LogicComponentType.RESOURCE_PRODUCTION).GetChecksum(checksum);
            }

            checksum.EndObject();
        }

        public override int GetDirection()
        {
            return this.m_direction / 1000;
        }

        public override bool IsHidden()
        {
            return this.m_hidden;
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.BUILDING;
        }

        public LogicAttackerItemData GetSharedHeroCombatData(int heroUpgLevel)
        {
            this.m_shareHeroCombatData = this.GetHeroBaseComponent().GetHeroData().GetAttackerItemData(heroUpgLevel).Clone();
            this.m_shareHeroCombatData.AddAttackRange(72704 * this.GetBuildingData().GetWidth() / 200);

            return this.m_shareHeroCombatData;
        }

        // 0 current, 1 next, 2 last, 4 next mini level.
        public int GetHitpoints(int statGetType)
        {
            LogicBuildingData buildingData = this.GetBuildingData();
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();
            LogicMiniLevelData miniLevelData = buildingData.GetMiniLevelData();

            int upgLevel = this.m_upgLevel;

            if (statGetType == 2)
            {
                upgLevel = buildingData.GetUpgradeLevelCount() - 1;
            }
            else if (statGetType == 1)
            {
                upgLevel = upgLevel < 0 ? 0 : LogicMath.Min(upgLevel + 1, buildingData.GetUpgradeLevelCount() - 1);
            }

            int hitpoints = buildingData.GetHitpoints(upgLevel);

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(53))
            {
                hitpoints = specialAbilityComponent.GetHealthOverride(statGetType) / 100;
            }

            if (statGetType == 1 || miniLevelData == null)
            {
                return hitpoints;
            }

            int miniLevel = this.m_currentMiniLevel;

            if (statGetType == 4)
            {
                miniLevel = miniLevel < 0 ? 0 : LogicMath.Min(miniLevel + 1, miniLevelData.GetLevelCount() - 1);
            }
            else if (statGetType == 2)
            {
                miniLevel = miniLevelData.GetLevelCount() - 1;
            }

            return miniLevel >= 0 ? hitpoints + miniLevelData.GetHitpoints(miniLevel) : hitpoints;
        }

        public LogicAttackerItemData ApplyWeaponToCombatData(LogicAttackerItemData attackerItemData)
        {
            if (this.m_shareHeroCombatData != attackerItemData)
            {
                this.m_shareHeroCombatData = null;

                LogicWeaponComponent weaponComponent = (LogicWeaponComponent) this.GetComponent(LogicComponentType.WEAPON, false);

                if (weaponComponent != null)
                {
                    this.m_shareHeroCombatData = attackerItemData.Clone();
                    this.m_shareHeroCombatData.ApplyWeaponData(weaponComponent.GetWeaponComponentData());

                    return this.m_shareHeroCombatData;
                }
            }

            return attackerItemData;
        }

        public void UpdateAoe()
        {
            if (this.IsAlive())
            {
                bool altAttackMode = this.GetCombatComponent(false).UseAltAttackMode(this.m_level.GetActiveLayout(this.m_villageType), false);

                int attackRange = this.GetCombatComponentData().GetAttackRange(altAttackMode);

                if (this.GetGameObjectManager().IsCharacterInRange(this.GetMidX(), this.GetMidY(), attackRange, this.m_filter))
                {
                    if (this.m_areaOfEffectSpell == null)
                    {
                        LogicSpellData spellData = altAttackMode ? this.GetBuildingData().GetAltAreaOfEffectSpell() : this.GetBuildingData().GetAreaOfEffectSpell();

                        this.m_areaOfEffectSpell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(spellData, this.m_level, this.m_villageType, this.m_stage);
                        this.m_areaOfEffectSpell.InitAsDefensiveAoe();
                        this.m_areaOfEffectSpell.SetUpgradeLevel(this.m_upgLevel);
                        this.m_areaOfEffectSpell.SetInitialPosition(this.GetMidX(), this.GetMidY());

                        this.GetGameObjectManager().AddGameObject(this.m_areaOfEffectSpell, -1);
                    }

                    return;
                }
            }

            if (this.m_areaOfEffectSpell != null)
            {
                this.m_areaOfEffectSpell.SetDefensiveAreaEffectEnded(true);
                this.m_areaOfEffectSpell = null;
            }
        }

        public void UpdateSpellOnNearbyDamage()
        {
            if (!this.IsAlive())
            {
                return;
            }

            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.HITPOINT);

            int attackRange = this.GetCombatComponentData().GetAttackRange(false);
            bool damagedNearby = false;

            for (int i = 0; i < components.Size() && !damagedNearby; i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject parent = hitpointComponent.GetParent();

                if (parent.IsValidTarget272() && !parent.IsHidden() && hitpointComponent.GetHitpoints() != 0 &&
                    hitpointComponent.GetTeam() == this.GetHitpointComponent().GetTeam())
                {
                    int distanceX = this.GetMidX() - parent.GetMidX();
                    int distanceY = this.GetMidY() - parent.GetMidY();

                    if (LogicMath.Abs(distanceX) <= attackRange && LogicMath.Abs(distanceY) <= attackRange &&
                        distanceX * distanceX + distanceY * distanceY < attackRange * attackRange)
                    {
                        damagedNearby = hitpointComponent.GetHitpoints() < hitpointComponent.GetMaxHitpoints();
                    }
                }
            }

            int remainingTime = this.m_nearbyDamageSpellCooldown - this.GetCombatComponent().GetTickLength();

            this.m_nearbyDamageSpellCooldown = LogicMath.Max(remainingTime, 0);

            if (damagedNearby)
            {
                if (remainingTime <= 0)
                {
                    this.m_nearbyDamageSpellPending = true;
                }
            }
            else
            {
                this.m_nearbyDamageSpellCooldown = LogicMath.Max(this.m_nearbyDamageSpellCooldown, this.GetCombatComponentData().GetAttackSpeed());
            }

            if (this.m_nearbyDamageSpellPending && this.m_level.GetBattleLog().GetBattleStarted())
            {
                LogicCombatComponent combatComponent = this.GetCombatComponent();

                if (combatComponent.GetDeployedHousingSpace() >= combatComponent.GetAttackerItemData().GetWakeUpSpace() && combatComponent.GetWakeUpTime() == 0)
                {
                    this.m_nearbyDamageSpellPending = false;
                    this.m_nearbyDamageSpellCooldown = this.GetCombatComponentData().GetAttackCooldownOverride() + this.GetCombatComponentData().GetAttackSpeed();

                    LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(this.GetBuildingData().GetSpellOnNearbyDamage(), this.m_level, this.m_villageType,
                                                                                            this.m_stage);

                    spell.SetUpgradeLevel(0);
                    spell.SetInitialPosition(this.GetMidX(), this.GetMidY());
                    spell.AllowDestruction(true);
                    spell.SetTeam(this.GetHitpointComponent().GetTeam());

                    this.GetGameObjectManager().AddGameObject(spell, -1);
                }
            }
        }

        public void SpawnUnitsFromBuilding(LogicSpawnUnitFromBuildingConf conf)
        {
            if (conf != null && conf.GetBuilding() == this.m_data && conf.GetTroop() != null)
            {
                LogicCharacterData troopData = conf.GetTroop();

                int upgLevel = troopData.UseUpgradeLevelByTownHall() ? this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(troopData) : conf.GetTroopLevel();

                SpawnEventParams spawnEventParams = new SpawnEventParams(troopData, conf.GetTroopCount(), upgLevel);

                spawnEventParams.SetPosition(this.GetMidX(), this.GetMidY());
                spawnEventParams.SetShieldTime(conf.GetInvulnerableTime());
                spawnEventParams.SetAssignPetToClosestHero(true);
                spawnEventParams.SetForceAttackerTeam(conf.GetForcedSide() != 0 ? conf.GetForcedSide() == 1 : conf.GetBuilding().GetSecondaryTroopAttacker() > 0);

                this.SpawnEvent(spawnEventParams);
            }
        }

        public override LogicCharacter SpawnEvent(SpawnEventParams spawnEventParams)
        {
            LogicCharacterData data = spawnEventParams.GetData();

            int upgLevel = spawnEventParams.GetUpgradeLevel();

            if (data == null)
            {
                data = this.GetBuildingData().GetSecondaryTroop();

                if (data == null)
                {
                    return null;
                }

                upgLevel = this.GetBuildingData().GetSecondaryTroopLvl(this.m_upgLevel) - 1;
            }

            upgLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);

            int count = spawnEventParams.GetCount();
            int radius = 700;

            if (count == 0)
            {
                LogicCombatComponent combatComponent = this.GetCombatComponent();

                if (combatComponent != null && combatComponent.GetAttackerItemData().GetSummonTroopCount() >= 1)
                {
                    count = combatComponent.GetAttackerItemData().GetSummonTroopCount();
                    radius = combatComponent.GetDamageRadius();
                }
            }

            int team = spawnEventParams.IsForceAttackerTeam() ? 0 : this.GetHitpointComponent().GetTeam();

            LogicVector2 position = new LogicVector2();
            LogicCharacter character = null;

            int x = spawnEventParams.GetX();
            int y = spawnEventParams.GetY();
            int spawnPattern = spawnEventParams.GetSpawnPattern();

            if (spawnPattern != 0)
            {
                int offset = this.GetBuildingData().GetWidth() << 8;

                x += LogicMath.Sin(this.GetDirection() + 90) * offset / 1024;
                y += LogicMath.Sin(this.GetDirection()) * offset / 1024;
            }

            for (int i = 0; i < count; i++)
            {
                int angle = LogicGamePlayUtil.GetSpawnPatternAngle(spawnPattern, i, count, this.GetDirection(),
                                                                   LogicGamePlayUtil.GetSpawnAngle(i, count, this.m_globalId));

                if (data.IsFlying())
                {
                    position.Set(x + LogicMath.Sin(angle + 90) / 2, y + LogicMath.Sin(angle) / 2);

                    if (count == 1)
                    {
                        radius = 0;
                        position.Set(x, y);
                    }
                }
                else if (data.GetSpeed() == 0)
                {
                    position.Set(x, y);
                }
                else if (!this.GetTileMap().GetNearestPassablePosition(x, y, position,
                                                                       this.m_level.GetCapitalDistrict() != null
                                                                           ? LogicDataTables.GetGlobals().GetMaxSpawnDistanceCapital()
                                                                           : LogicDataTables.GetGlobals().GetMaxSpawnDistance(), null))
                {
                    if (this.m_level.GetCapitalDistrict() != null && team == 0 && data.GetDefenseBonus(upgLevel) >= 1)
                    {
                        this.m_level.GetBattleLog().IncrementDefenseBonus(data.GetDefenseBonus(upgLevel));
                    }

                    continue;
                }

                character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType, this.m_stage);
                character.SetInitialPosition(position.m_x, position.m_y);

                if (upgLevel >= 1)
                {
                    character.SetUpgradeLevel(upgLevel);
                }

                character.GetHitpointComponent()?.SetTeam(team);

                if (spawnEventParams.IsAssignPetToClosestHero() && character.IsPet())
                {
                    LogicCharacter hero = this.GetGameObjectManager().GetClosestAttackingHero(character.GetPosition());

                    if (hero != null)
                    {
                        character.GetCombatComponent().SetMaster(hero, ((LogicPetData) data).GetLeashLength(), false);
                    }
                }

                if (radius >= 1 && spawnEventParams.GetDistance() != -1)
                {
                    radius = spawnEventParams.GetDistance();
                }

                if (radius >= 1)
                {
                    position.Set(LogicMath.Sin(angle + 90) * radius / 1024, LogicMath.Sin(angle) * radius / 1024);

                    int pushbackSpeed = LogicMath.Max(character.GetCharacterData().GetPushbackSpeed(), 1);

                    character.GetMovementComponent().GetMovementSystem().ManualPushBack(position, 2 * radius / (3 * pushbackSpeed), this.m_globalId, false, false);
                }

                if (data.IsJumper() || team == 1 && LogicDataTables.GetGlobals().EnableDefendingAllianceTroopJump())
                {
                    character.GetMovementComponent().EnableJump(3600000);
                    character.GetCombatComponent().RefreshTarget(true);
                }

                if (this.m_level.GetCapitalDistrict() != null)
                {
                    this.GetGameObjectManager().AddPersistedUnit(character);
                }

                if (spawnEventParams.GetShieldTime() >= 1)
                {
                    character.GetHitpointComponent().SetShield(spawnEventParams.GetShieldTime(), 100);
                }

                this.GetGameObjectManager().AddGameObject(character, -1);
            }

            return character;
        }

        public void UpdateAura()
        {
            if (this.IsAlive())
            {
                LogicBuildingData data = this.GetBuildingData();

                if (data.GetShareHeroCombatData())
                {
                    LogicHeroBaseComponent heroBaseComponent = this.GetHeroBaseComponent();

                    if (heroBaseComponent != null)
                    {
                        LogicHeroData heroData = heroBaseComponent.GetHeroData();
                        LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

                        if (homeOwnerAvatar.IsHeroAvailableForDefense(heroData))
                        {
                            int heroUpgLevel = homeOwnerAvatar.GetUnitUpgradeLevel(heroData);

                            LogicSpellData auraSpell = heroData.GetAuraSpell(heroUpgLevel);

                            if (auraSpell != null)
                            {
                                if (this.m_auraSpell != null)
                                {
                                    if (!this.m_auraSpell.GetHitsCompleted())
                                    {
                                        return;
                                    }

                                    this.GetGameObjectManager().RemoveGameObject(this.m_auraSpell);
                                    this.m_auraSpell = null;
                                }

                                if (this.m_level.GetBattleLog().GetBattleStarted())
                                {
                                    LogicCombatComponent combatComponent = this.GetCombatComponent();

                                    if (combatComponent != null && combatComponent.GetDeployedHousingSpace() >= combatComponent.GetAttackerItemData().GetWakeUpSpace() &&
                                        combatComponent.GetWakeUpTime() == 0)
                                    {
                                        this.m_auraSpell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(auraSpell, this.m_level, this.m_villageType, this.m_stage);
                                        this.m_auraSpell.SetUpgradeLevel(heroData.GetAuraSpellLevel(heroUpgLevel));
                                        this.m_auraSpell.SetInitialPosition(this.GetMidX(), this.GetMidY());
                                        this.m_auraSpell.AllowDestruction(false);
                                        this.m_auraSpell.SetTeam(this.GetHitpointComponent().GetTeam());

                                        this.GetGameObjectManager().AddGameObject(this.m_auraSpell, -1);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                if (this.m_auraSpell != null)
                {
                    this.GetGameObjectManager().RemoveGameObject(this.m_auraSpell);
                    this.m_auraSpell = null;
                }

                LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                for (int i = this.m_attachedSpells.Size() - 1; i >= 0; i--)
                {
                    LogicSpell spell = this.m_attachedSpells[i];

                    specialAbilityComponent?.RemoveGameObjectReferences(spell);
                    this.GetGameObjectManager().RemoveGameObject(spell);
                    this.m_attachedSpells.Remove(i);
                }
            }
        }

        public override LogicSpell CastAura(LogicSpellData spellData, int upgLevel)
        {
            if (spellData == null)
            {
                Debugger.Warning("Trying to cast aura spell on building, but no aura spell was specified!");
                return null;
            }

            LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(spellData, this.m_level, this.m_villageType, this.m_stage);

            spell.SetUpgradeLevel(upgLevel);
            spell.SetInitialPosition(this.GetMidX(), this.GetMidY());
            spell.AllowDestruction(false);
            spell.SetTeam(this.GetHitpointComponent().GetTeam());
            spell.SetCaster(this);

            this.GetGameObjectManager().AddGameObject(spell, -1);
            this.m_attachedSpells.Add(spell);

            if (spellData.GetShieldTime(upgLevel) >= 1)
            {
                this.GetHitpointComponent().SetShield(64, spellData.GetShieldProtectionPercent(upgLevel));
            }

            return spell;
        }

        public override void OnCausedDamage(LogicGameObject gameObject, int damage)
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent();
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

            if (gameObject != this && combatComponent != null && hitpointComponent != null && damage < 0 &&
                combatComponent.GetAttackerItemData().GetUseHealthToHeal())
            {
                hitpointComponent.CauseDamage(-(damage * combatComponent.GetAttackerItemData().GetUseHealthToHealPercentModifier()) / 100, this.m_globalId, this);
            }
        }

        public override void RemoveAura(LogicSpell spell)
        {
            int idx = this.m_attachedSpells.IndexOf(spell);

            if (idx != -1)
            {
                this.GetGameObjectManager().RemoveGameObject(spell);
                this.m_attachedSpells.Remove(idx);
            }
        }

        public int GetTurnSpeed()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(67))
            {
                return specialAbilityComponent.GetTurnSpeed();
            }

            return this.GetBuildingData().GetTurnSpeed();
        }

        public bool IsBroken()
        {
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();
            return hitpointComponent != null && hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints();
        }

        public int GetStealableResourceCount()
        {
            LogicResourceStorageComponent resourceStorageComponent = this.GetResourceStorageComponentComponent();
            LogicResourceData storedResource = resourceStorageComponent?.GetStoredResource();

            if (storedResource != null)
            {
                return resourceStorageComponent.GetStealableResourceCount(storedResource.GetInstanceID());
            }

            LogicResourceProductionComponent resourceProductionComponent = this.GetResourceProductionComponent();

            return resourceProductionComponent != null && resourceProductionComponent.GetResourceData() != null ? resourceProductionComponent.GetStealableResourceCount() : 0;
        }

        public LogicResourceData GetStealableResourceType()
        {
            LogicResourceStorageComponent resourceStorageComponent = this.GetResourceStorageComponentComponent();

            return resourceStorageComponent != null ? resourceStorageComponent.GetStoredResource() : this.GetResourceProductionComponent()?.GetResourceData();
        }

        public LogicAttackerItemData GetCombatComponentData()
        {
            return this.m_shareHeroCombatData ?? this.GetBuildingData().GetAttackerItemData(this.m_upgLevel);
        }

        public void AttachAttacker()
        {
            int selectedWallTime = LogicDataTables.GetGlobals().GetSelectedWallTime();

            if (selectedWallTime > 0 && this.IsWall())
            {
                if (this.m_selectedWallTime == 0)
                {
                    this.m_selectedWallTime = selectedWallTime;
                    this.RefreshPassable();
                    this.GetTileMap().GetPathFinder().InvalidateCache();
                }

                this.m_selectedWallTime = selectedWallTime;
            }
        }

        public bool IsShootyTownHall()
        {
            return this.GetBuildingData().IsTownHall() && this.GetCombatComponentData().GetDamage(0) > 0;
        }

        public bool IsSpawingTroopsAfterDeath()
        {
            return this.GetBuildingData().GetSecondaryTroop() != null;
        }

        public void CastSpellOnDamageEvent()
        {
            LogicWeaponComponent weaponComponent = this.GetWeaponComponent();
            LogicSpellData spellData = weaponComponent?.GetWeaponComponentData()?.GetSpellOnDamage();

            if (spellData != null)
            {
                LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(spellData, this.m_level, this.m_villageType, this.m_stage);

                spell.SetUpgradeLevel(LogicMath.Clamp(weaponComponent.GetWeaponLevel(), 0, spellData.GetUpgradeLevelCount() - 1));
                spell.SetInitialPosition(this.GetMidX(), this.GetMidY());
                spell.SetTeam(this.GetHitpointComponent().GetTeam());

                this.GetGameObjectManager().AddGameObject(spell, -1);
            }
        }

        public void SetReinforcements(LogicCombatItemData data, int upgLevel, int count)
        {
            LogicBuildingData buildingData = this.GetBuildingData();

            if (buildingData.GetSecondaryTroopAttacker() > 0 ||
                data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL && buildingData.GetDieSpellAttacker() ||
                buildingData.GetDefenceTroopDynamic())
            {
                this.m_reinforcement = new LogicUnitSlot(data, upgLevel, count);
            }
        }

        public int GetTotalCapitalConstructionCost()
        {
            return this.GetBuildingData().GetBuildCost(this.m_upgLevel + 1, this.m_level);
        }

        public int GetRemainingCapitalDonationProgress()
        {
            return this.m_capitalUpgradeResources < 1 ? 0 : LogicMath.Max(this.GetTotalCapitalConstructionCost() - this.m_capitalUpgradeResources, 0);
        }

        public override bool HasOngoingCapitalUpgrade()
        {
            return this.m_capitalUpgradeResources > 0;
        }

        public override bool CanHaveCapitalUpgrade()
        {
            return this.CanUpgrade(false);
        }

        public override AllianceCapitalUpgradeEntry GetCapitalUpgradeEntry()
        {
            if (this.m_capitalUpgradeResources <= 0 && !this.CanUpgrade(false))
            {
                return null;
            }

            LogicWeaponComponent weaponComponent = this.GetWeaponComponent();

            if (weaponComponent != null && !weaponComponent.IsMaxUpgradeLevel())
            {
                return new AllianceCapitalUpgradeEntry(this, true, weaponComponent.GetWeaponLevel(), weaponComponent.GetCapitalUpgradeResources(), weaponComponent.GetTotalCapitalUpgradeCost());
            }

            return new AllianceCapitalUpgradeEntry(this, false, this.m_upgLevel, this.m_capitalUpgradeResources, this.GetTotalCapitalConstructionCost());
        }

        public override LogicGameObject ApplyCapitalUpgradeEntry(AllianceCapitalUpgradeEntry entry)
        {
            if (entry.GetUpgradeLevel() != this.m_upgLevel)
            {
                Debugger.Print("Level mismatch in LogicBuilding::applyCapitalUpgradeEntry");
                return this;
            }

            if (entry.IsWeaponUpgrade())
            {
                LogicWeaponComponent weaponComponent = this.GetWeaponComponent();

                if (!weaponComponent.IsUpgrading())
                {
                    weaponComponent.StartUpgrade(true);
                }
            }
            else if (!this.IsConstructing())
            {
                if (this.m_upgLevel != 0 || !this.m_locked)
                {
                    this.StartUpgrading(true, false, false);
                }
                else
                {
                    this.StartConstructing(true);
                }
            }

            int previousProgress = this.m_capitalUpgradeResources;

            this.m_capitalUpgradeResources = LogicMath.Min(entry.GetPaidResources(), this.GetTotalCapitalConstructionCost());

            if (this.m_capitalUpgradeResources >= this.GetTotalCapitalConstructionCost())
            {
                this.FinishConstruction(false, true);
            }
            else if (previousProgress <= 0)
            {
                this.m_listener?.RefreshState();
            }

            return this;
        }

        public bool IsClanHouse(LogicLong avatarId)
        {
            if (this.m_data == LogicDataTables.GetCapitalHouse())
            {
                LogicAllianceMemberHomeComponent homeComponent = this.GetAllianceMemberHomeComponent();
                return homeComponent != null && homeComponent.IsOccupied() && homeComponent.GetAvatarId().Equals(avatarId);
            }

            return false;
        }

        public LogicMiniLevelData GetMiniLevelData()
        {
            return this.GetBuildingData().GetMiniLevelData();
        }

        public bool HasMiniLevelUpgrades()
        {
            return this.IsMiniLevelAvailable() && this.m_currentMiniLevel < this.GetBuildingData().GetMiniLevelData().GetLevelCount() - 1;
        }
    }
}