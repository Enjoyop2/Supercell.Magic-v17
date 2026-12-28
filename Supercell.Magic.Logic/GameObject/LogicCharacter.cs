namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCharacter : LogicGameObject
    {
        private int m_dieTime; // 280
        private int m_value284;
        private int m_value288;
        private int m_value292;
        private int m_upgradeLevel; // 296
        private int m_spawnDelay; // 300
        private int m_spawnTimer; // 304
        private int m_noClipping; // 308
        private int m_abilityTriggerTime; // 336
        private int m_abilityTime; // 340
        private int m_value344;
        private int m_abilityCooldown; // 348
        private int m_summonSpawnCount; // 352
        private int m_abilityAttackCount; // 356
        private int m_value360;
        private int m_value364;
        private int m_autoMergeSize; // 368
        private int m_autoMergeTime; // 372
        private int m_value396;
        private int m_duplicateLifeTime; // 440
        private int m_rageAloneTime; // 444
        private int m_activationTimeState; // 448
        private int m_activationTime; // 452
        private int m_loseHpTime; // 456
        private int m_value460;
        private int m_value516;
        private int m_value520;

        private bool m_ejected; // 384
        private bool m_hasSpawnDelay; // 385
        private bool m_retributionSpellCreated; // 387
        private bool m_isClonedUnit; // 388
        private bool m_flying; // 389
        private bool m_spawnedFromAllianceCastle; // 390
        private bool m_value391;
        private bool m_value392;
        private bool m_recalled; // 393
        private bool m_value394;
        private bool m_value395;
        private bool m_value512;
        private bool m_value536;

        private LogicSpell m_auraSpell; // 400
        private LogicSpell m_abilitySpell; // 424
        private LogicSpell m_retributionSpell; // 432

        private LogicCharacterData m_summoner; // 328
        private LogicCharacterData m_value464;
        private LogicCharacter m_value472;
        private LogicResourceData m_value528;
        private readonly LogicVector2 m_ejectPosition; // 376
        private readonly LogicArrayList<LogicCharacter> m_spawnedTroops; // 312
        private readonly LogicArrayList<LogicSpell> m_value408;
        private readonly LogicArrayList<LogicCharacterItemData> m_value480;
        private readonly LogicArrayList<int> m_value496;

        public LogicCharacter(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.m_ejectPosition = new LogicVector2();
            this.m_spawnedTroops = new LogicArrayList<LogicCharacter>();
            this.m_value408 = new LogicArrayList<LogicSpell>();
            this.m_value480 = new LogicArrayList<LogicCharacterItemData>();
            this.m_value496 = new LogicArrayList<int>();

            LogicCharacterData characterData = (LogicCharacterData) data;

            this.m_flying = characterData.IsFlying();

            this.AddComponent(new LogicHitpointComponent(this, characterData.GetHitpoints(0), 0));

            LogicCombatComponent combatComponent = new LogicCombatComponent(this);

            combatComponent.SetData(characterData.GetAttackerItemData(0), 100);

            this.AddComponent(combatComponent);

            this.AddComponent(new LogicMovementComponent(this, characterData.GetSpeed(), this.m_flying, characterData.IsUnderground(),
                                                         characterData.GetAvoidNoiseInAttackPositionSelection()));
            this.SetUpgradeLevel(0);

            if (characterData.IsUnderground())
            {
                combatComponent.SetUntargettable(3600000);
            }

            if (characterData.GetBunkerUnitTypeCount() > 0)
            {
                LogicBunkerComponent bunkerComponent = new LogicBunkerComponent(this, 0);

                bunkerComponent.SetTeam(0);
                bunkerComponent.SetMode(0);
                bunkerComponent.SetValue185(false);
                bunkerComponent.SetValue120(characterData.GetBunkerSpawnDist());
                bunkerComponent.SetBunkerSearchTime(LogicDataTables.GetGlobals().GetBunkerSearchTime() + characterData.GetSpawnIdle());

                this.AddComponent(bunkerComponent);
            }

            if (characterData.GetProjetileConsumesBunkerTroops())
            {
                LogicBunkerComponent bunkerComponent = new LogicBunkerComponent(this, 0);

                bunkerComponent.SetTeam(0);
                bunkerComponent.SetMode(0);
                bunkerComponent.SetValue185(true);
                bunkerComponent.SetValue120(characterData.GetBunkerSpawnDist());
                bunkerComponent.SetBunkerSearchTime(LogicDataTables.GetGlobals().GetBunkerSearchTime() + characterData.GetSpawnIdle());

                this.AddComponent(bunkerComponent);

                LogicAvatar playerAvatar = level.GetPlayerAvatar();

                if (playerAvatar.GetAllianceCastleUsedCapacity() >= 1)
                {
                    bunkerComponent.SetMaxCapacity(playerAvatar.GetAllianceCastleTotalCapacity());

                    LogicArrayList<LogicUnitSlot> units = new LogicArrayList<LogicUnitSlot>();

                    units.AddAll(playerAvatar.GetBattleAllianceUnits());
                    LogicUnitSlot.SortArray(units);

                    for (int i = 0; i < units.Size(); i++)
                    {
                        LogicUnitSlot slot = units[i];
                        LogicCombatItemData unitData = (LogicCombatItemData) slot.GetData();

                        if (unitData != null && unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                        {
                            for (int j = slot.GetCount(); j > 0; j--)
                            {
                                if (bunkerComponent.GetUnusedCapacity() >= unitData.GetHousingSpace())
                                {
                                    bunkerComponent.AddUnitImpl(unitData, slot.GetLevel());
                                }
                            }
                        }
                    }

                    bunkerComponent.SetValue187(true);
                    bunkerComponent.InitUnloadSpeed();
                }
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_auraSpell = null;
            this.m_abilitySpell = null;
            this.m_retributionSpell = null;
            this.m_summoner = null;
            this.m_value464 = null;
            this.m_value472 = null;
            this.m_value528 = null;
            this.m_value520 = 0;
            this.m_value536 = false;
            this.m_spawnedTroops.Clear();
            this.m_value408.Clear();
        }

        public LogicCharacterData GetCharacterData()
        {
            return (LogicCharacterData) this.m_data;
        }

        public LogicAttackerItemData GetAttackerItemData()
        {
            return this.GetCombatComponentData();
        }

        public LogicAttackerItemData GetCombatComponentData()
        {
            return this.GetCharacterData().GetAttackerItemData(this.m_upgradeLevel);
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.CHARACTER;
        }

        public override bool IsHero()
        {
            return this.GetCharacterData().GetDataType() == LogicDataType.HERO;
        }

        public override bool IsFlying()
        {
            return this.m_flying;
        }

        public override bool IsSiegeMachine()
        {
            return this.GetCharacterData().GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
        }

        public override bool IsValidTarget272()
        {
            return this.m_spawnDelay <= 0 && this.m_spawnTimer < 1;
        }

        public int GetUpgradeLevel()
        {
            return this.m_upgradeLevel;
        }

        public int GetSpawnDelay()
        {
            return this.m_spawnDelay;
        }

        public void SetSpawnDelay(int ms)
        {
            this.m_spawnDelay = ms;

            if (ms >= 1)
            {
                this.m_hasSpawnDelay = true;
            }
        }

        public int GetSpawnIdleTime()
        {
            return this.m_spawnTimer;
        }

        public void SetSpawnTimer(int ms)
        {
            this.m_spawnTimer = ms;
        }

        public int GetSummonTroopCount()
        {
            return this.m_spawnedTroops.Size();
        }

        public LogicCharacterData GetSummoner()
        {
            return this.m_summoner;
        }

        public int GetAbilityTime()
        {
            return this.m_abilityTime;
        }

        /// <summary>The level of the extra power with which the hero uses its ability.</summary>
        public int GetValue344()
        {
            return this.m_value344;
        }

        public bool GetIsClonedUnit()
        {
            return this.m_isClonedUnit;
        }

        public void SetIsClonedUnit(bool clonedUnit, int lifeTime)
        {
            this.m_isClonedUnit = clonedUnit;
            this.m_duplicateLifeTime = lifeTime;

            LogicMovementComponent movementComponent = this.GetMovementComponent();

            if (movementComponent != null)
            {
                movementComponent.SetAvoidNoise(!clonedUnit && this.GetCharacterData().GetAvoidNoiseInAttackPositionSelection());
            }
        }

        public int GetDuplicateLifeTime()
        {
            return this.m_duplicateLifeTime;
        }

        public void SetValue464(LogicCharacterData value)
        {
            this.m_value464 = value;
        }

        /// <summary>The unit that spawned this one.</summary>
        public LogicCharacter GetValue472()
        {
            return this.m_value472;
        }

        /// <summary>The hitpoints in percent that the unit had when it killed itself.</summary>
        public int GetValue516()
        {
            return this.m_value516;
        }

        public void SetSpawnedFromAllianceCastle()
        {
            this.m_spawnedFromAllianceCastle = true;
        }

        public int GetMaxHitpoints()
        {
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();
            return hitpointComponent != null ? hitpointComponent.GetMaxHitpoints() : 0;
        }

        public bool GetValue391()
        {
            return this.m_value391;
        }

        public bool GetRecalled()
        {
            return this.m_recalled;
        }

        /// <summary>Whether the recalled unit has been deployed again.</summary>
        public bool GetValue394()
        {
            return this.m_value394;
        }

        public bool GetValue395()
        {
            return this.m_value395;
        }

        public void SetValue395(bool value)
        {
            this.m_value395 = value;
        }

        public bool GetValue512()
        {
            return this.m_value512;
        }

        /// <summary>Whether another unit is attached to this one.</summary>
        public void SetValue512(bool value)
        {
            this.m_value512 = value;
        }

        /// <summary>The equipment of the hero.</summary>
        public LogicArrayList<LogicCharacterItemData> GetValue480()
        {
            return this.m_value480;
        }

        /// <summary>The upgrade levels of GetValue480.</summary>
        public LogicArrayList<int> GetValue496()
        {
            return this.m_value496;
        }

        public void SetUpgradeLevel(int upgLevel)
        {
            LogicCharacterData data = this.GetCharacterData();

            this.m_upgradeLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);

            LogicCombatComponent combatComponent = this.GetCombatComponent();
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();
            LogicMovementComponent movementComponent = this.GetMovementComponent();
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            int team = hitpointComponent.GetTeam();

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar());
            LogicAvatar avatar = trainerAvatar ?? (team == 0 ? this.m_level.GetVisitorAvatar() : this.m_level.GetHomeOwnerAvatar());

            this.m_value480.Clear();
            this.m_value496.Clear();

            if (team == 0)
            {
                for (int i = 0; i < data.GetItemSlotCount(); i++)
                {
                    LogicCharacterItemData itemData = avatar.GetEquippedCharacterItemInSlot(data, i);

                    if (itemData != null)
                    {
                        this.m_value480.Add(itemData);
                        this.m_value496.Add(avatar.GetBoostedCharacterItemUpgradeLevel(itemData));
                    }
                }
            }

            int hitpoints = data.GetHitpoints(this.m_upgradeLevel);
            int damagePercentage = 100;

            if (data.GetScaleByTH())
            {
                int scale = 700 * avatar.GetTownHallLevel() / (LogicDataTables.GetTownHallLevelCount() - 1);
                int percentage = scale / 10 + 30;

                hitpoints = percentage * hitpoints < 200 ? 1 : percentage * hitpoints / 100;
                damagePercentage = scale < -289 ? 1 : percentage;
            }

            for (int i = 0; i < this.m_value480.Size(); i++)
            {
                hitpoints += this.m_value480[i].GetHitPoints(this.m_value496[i]);
            }

            hitpointComponent.SetMaxHitpoints(hitpoints);
            hitpointComponent.SetHitpoints(hitpoints);
            hitpointComponent.SetDieEffect(data.GetDieEffect(this.m_upgradeLevel), data.GetDieEffect2(this.m_upgradeLevel));

            if (combatComponent != null)
            {
                combatComponent.SetData(data.GetAttackerItemData(this.m_upgradeLevel), damagePercentage);
            }

            if (data.HasSpecialAbilities(this.m_upgradeLevel))
            {
                bool create = specialAbilityComponent == null;

                if (create)
                {
                    specialAbilityComponent = new LogicSpecialAbilityComponent(this);
                }

                specialAbilityComponent.SetData(data.GetSpecialAbilities(this.m_upgradeLevel), data.GetSpecialAbilitiesLevel(this.m_upgradeLevel));

                if (create)
                {
                    this.AddComponent(specialAbilityComponent);
                }
            }

            if (this.IsHero())
            {
                LogicHeroData heroData = (LogicHeroData) data;
                LogicAvatar heroModeAvatar = trainerAvatar != null ? this.m_level.GetVisitorAvatar() : avatar;

                bool flying = heroData.IsFlying(heroModeAvatar.GetHeroMode(heroData));

                if (flying && team != 0)
                {
                    flying = heroData.IsFlying();
                }

                this.m_flying = flying;

                if (movementComponent != null)
                {
                    movementComponent.SetFlying(flying);
                }

                if (team != 0)
                {
                    if (specialAbilityComponent != null)
                    {
                        specialAbilityComponent.SetData(new LogicArrayList<LogicSpecialAbilityData>(), new LogicArrayList<int>());
                    }
                }
                else
                {
                    LogicArrayList<LogicSpecialAbilityData> itemAbilities = new LogicArrayList<LogicSpecialAbilityData>();
                    LogicArrayList<int> itemAbilityLevels = new LogicArrayList<int>();

                    bool hasItemAbilities = false;

                    for (int i = 0; i < this.m_value480.Size(); i++)
                    {
                        LogicCharacterItemData itemData = this.m_value480[i];
                        int itemLevel = this.m_value496[i];

                        LogicArrayList<LogicSpecialAbilityData> mainAbilities = itemData.GetMainAbilities(itemLevel);
                        LogicArrayList<LogicSpecialAbilityData> extraAbilities = itemData.GetExtraAbilities(itemLevel);

                        if (mainAbilities != null)
                        {
                            itemAbilities.AddAll(mainAbilities);
                            itemAbilityLevels.AddAll(itemData.GetMainAbilityLevels(itemLevel));
                            hasItemAbilities = true;
                        }

                        if (extraAbilities != null)
                        {
                            itemAbilities.AddAll(extraAbilities);
                            itemAbilityLevels.AddAll(itemData.GetExtraAbilityLevels(itemLevel));
                            hasItemAbilities = true;
                        }
                    }

                    if (hasItemAbilities)
                    {
                        if (specialAbilityComponent != null)
                        {
                            if (!data.HasSpecialAbilities(this.m_upgradeLevel))
                            {
                                specialAbilityComponent.SetData(new LogicArrayList<LogicSpecialAbilityData>(), new LogicArrayList<int>());
                            }
                        }
                        else
                        {
                            specialAbilityComponent = new LogicSpecialAbilityComponent(this);
                            specialAbilityComponent.SetData(new LogicArrayList<LogicSpecialAbilityData>(), new LogicArrayList<int>());

                            this.AddComponent(specialAbilityComponent);
                        }

                        for (int i = 0; i < itemAbilities.Size(); i++)
                        {
                            specialAbilityComponent.AddSpecialAbility(itemAbilities[i], itemAbilityLevels[i]);
                        }
                    }
                }
            }

            if (data.GetAutoMergeDistance() >= 1)
            {
                this.m_autoMergeTime = 2000;
            }

            if (movementComponent != null)
            {
                int speed = data.GetSpeed();

                for (int i = 0; i < this.m_value480.Size(); i++)
                {
                    speed += this.m_value480[i].GetSpeed(this.m_value496[i]);
                }

                movementComponent.SetSpeed(speed);

                if (team == 0)
                {
                    movementComponent.SetPreferredMovementTarget(data.GetPreferredMovementTarget());
                }
            }

            if (data.GetBunkerUnitTypeCount() > 0)
            {
                LogicBunkerComponent bunkerComponent = this.GetBunkerComponent();

                if (bunkerComponent != null)
                {
                    LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
                    int totalCount = 0;

                    bunkerComponent.RemoveAllUnits();
                    bunkerComponent.SetMaxCapacity(500);

                    for (int i = 0; i < data.GetBunkerUnitTypeCount(); i++)
                    {
                        LogicCharacterData unitData = data.GetBunkerTroopType(i);

                        int unitCount = data.GetBunkerTroopCount(i, this.m_upgradeLevel);
                        int unitLevel;

                        if (unitData.IsSecondaryTroop())
                        {
                            unitLevel = LogicMath.Min(this.m_upgradeLevel, unitData.GetUpgradeLevelCount() - 1);
                        }
                        else if (trainerAvatar != null)
                        {
                            unitLevel = trainerAvatar.GetDefaultUnitLevel(unitData);
                        }
                        else
                        {
                            unitLevel = playerAvatar.GetUnitUpgradeLevel(unitData);
                        }

                        for (int j = 0; j < unitCount; j++)
                        {
                            bunkerComponent.AddUnitImpl(unitData, unitLevel);
                        }

                        totalCount += unitCount;
                    }

                    bunkerComponent.SetValue92(data.GetBunkerDegenerationTime() / (totalCount + 1));
                    bunkerComponent.SetValue187(true);
                }
            }
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            base.RemoveGameObjectReferences(gameObject);

            if (this.m_value472 == gameObject)
            {
                this.m_value472 = null;
            }

            for (int i = 0; i < this.m_spawnedTroops.Size(); i++)
            {
                if (this.m_spawnedTroops[i] == gameObject)
                {
                    this.m_spawnedTroops.Remove(i);
                    break;
                }
            }
        }

        public override void DeathEvent()
        {
            LogicCharacterData data = this.GetCharacterData();
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();
            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar());

            if (hitpointComponent != null && hitpointComponent.GetTeam() == 1)
            {
                if (this.IsHero())
                {
                    this.m_level.GetBattleLog().IncrementDefendingHeroKilled((LogicHeroData) data, this.m_upgradeLevel);
                }
                else if (!data.IsSecondaryTroop() && this.m_level.GetVillageType() == 0 && this.m_spawnedFromAllianceCastle)
                {
                    LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

                    LogicCharacterData allianceUnitData = this.m_value464 ?? data;

                    homeOwnerAvatar.RemoveAllianceUnit(allianceUnitData, this.m_upgradeLevel);
                    homeOwnerAvatar.GetChangeListener().AllianceUnitRemoved(allianceUnitData, this.m_upgradeLevel);
                }
            }

            LogicCharacterData secondaryTroop = data.GetSecondaryTroop();

            if (secondaryTroop != null && !(this.m_ejected && data.GetDontSpawnSecondaryWhenEjected()))
            {
                if (data.GetEvolveToCharacter(this.m_upgradeLevel) != null)
                {
                    this.Evolve();
                }
                else if (!secondaryTroop.IsMeteoriteGolemSmall() || this.m_value516 >= 1)
                {
                    SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);

                    spawnEventParams.SetPosition(this.GetX(), this.GetY());

                    LogicCharacter spawnedCharacter = this.CheckSpawning(spawnEventParams);

                    if (spawnedCharacter != null && spawnedCharacter.GetCharacterData().IsMeteoriteGolemSmall())
                    {
                        LogicHitpointComponent spawnedHitpointComponent = spawnedCharacter.GetHitpointComponent();

                        spawnedHitpointComponent.SetHitpoints(LogicMath.Max(spawnedHitpointComponent.GetMaxHitpoints() * this.m_value516 / 10000, 1));
                    }
                }
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null)
            {
                specialAbilityComponent.ProcessDeathEvent();
            }

            if (this.IsPet() && this.GetCombatComponent() != null && ((LogicPetData) data).GetCarriesMaster())
            {
                LogicCharacter master = (LogicCharacter) this.GetCombatComponent().GetMaster();

                if (master != null && !master.IsValidTarget272() && (!master.m_recalled || master.m_value394))
                {
                    LogicVector2 position = new LogicVector2();

                    if (this.GetTileMap().GetNearestPassablePosition(this.GetX(), this.GetY(), position, 1536))
                    {
                        master.SetInitialPosition(position.m_x, position.m_y);
                    }

                    master.m_spawnDelay = 0;
                }
            }

            if (data.GetDefenseBonus(this.m_upgradeLevel) >= 1 && this.GetHitpointComponent().GetTeam() == 0)
            {
                this.m_level.GetBattleLog().IncrementDefenseBonus(data.GetDefenseBonus(this.m_upgradeLevel));
            }

            this.AddTombstoneIfNeeded();

            if (this.IsSiegeMachine() && hitpointComponent != null && this.m_villageType == 0 && hitpointComponent.GetTeam() == 0 && this.m_level.IsInCombatState())
            {
                LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

                if (trainerAvatar != null ? trainerAvatar.GetFixedArmyHasAllianceTroops() : playerAvatar.GetAllianceCastleUsedCapacity() >= 1)
                {
                    LogicVector2 position = new LogicVector2();

                    if (this.GetTileMap().GetNearestPassablePosition(this.GetX(), this.GetY(), position, 1536))
                    {
                        LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(this.m_villageType);
                        LogicAlliancePortalData alliancePortalData = LogicDataTables.GetAlliancePortalData("Portal", null);

                        if (alliancePortalData != null && gameObjectManager.GetGameObjectCountByData(alliancePortalData, -1) == 0)
                        {
                            LogicGameObject alliancePortal =
                                LogicGameObjectFactory.CreateGameObject(alliancePortalData, this.m_level, this.m_villageType, this.m_stage);

                            alliancePortal.SetInitialPosition(position.m_x, position.m_y);

                            LogicBunkerComponent bunkerComponent = alliancePortal.GetBunkerComponent();
                            LogicArrayList<LogicUnitSlot> allianceUnits;

                            if (trainerAvatar != null)
                            {
                                bunkerComponent.SetMaxCapacity(50);
                                bunkerComponent.SetValue186(true);
                                allianceUnits = trainerAvatar.GetFixedArmyAllianceUnits();
                            }
                            else
                            {
                                bunkerComponent.SetMaxCapacity(playerAvatar.GetAllianceCastleTotalCapacity());
                                bunkerComponent.SetValue186(true);
                                allianceUnits = playerAvatar.GetBattleAllianceUnits();
                            }

                            LogicArrayList<LogicUnitSlot> units = new LogicArrayList<LogicUnitSlot>();

                            units.AddAll(allianceUnits);
                            LogicUnitSlot.SortArray(units);

                            for (int i = 0; i < units.Size(); i++)
                            {
                                LogicUnitSlot slot = units[i];
                                LogicCombatItemData unitData = (LogicCombatItemData) slot.GetData();

                                if (unitData != null && unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                                {
                                    for (int j = slot.GetCount(); j > 0; j--)
                                    {
                                        if (bunkerComponent.GetUnusedCapacity() >= unitData.GetHousingSpace())
                                        {
                                            bunkerComponent.AddUnitImpl(unitData, slot.GetLevel());
                                        }
                                    }
                                }
                            }

                            bunkerComponent.SetValue187(true);
                            bunkerComponent.InitUnloadSpeed();

                            gameObjectManager.AddGameObject(alliancePortal, -1);
                        }
                        else if (data.GetProjetileConsumesBunkerTroops())
                        {
                            this.GetBunkerComponent().ReleaseRemainingUnits();
                        }
                    }
                }
            }

            if (data.GetValue889() && this.m_level.GetNpcData() != null && this.m_level.GetNpcData().GetNpcType() == 0)
            {
                this.m_level.GetActionsTracker().BossKilled(data);
            }

            this.m_level.CharacterDeathEvent(this);

            if (this.m_villageType == 1)
            {
                (LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar()) ?? this.m_level.GetVisitorAvatar()).RemoveUnitFromBuilderBaseUnitSlot(this);
            }

            if (this.IsHero())
            {
                if (this.m_isClonedUnit)
                {
                    this.SetShouldDestruct();
                }
                else if (this.m_level.GetLiveGlobalManager().GetAutoRespawnHeroesSeconds() >= 1 && this.GetHitpointComponent().GetTeam() == 0)
                {
                    LogicArrayList<LogicGameObject> slaves = this.GetSlaves();
                    bool respawn = true;

                    if (slaves != null)
                    {
                        for (int i = 0; i < slaves.Size(); i++)
                        {
                            LogicGameObject slave = slaves[i];

                            if (slave.IsPet() && slave.IsAlive() && ((LogicCharacterData) slave.GetData()).GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG)
                            {
                                respawn = false;
                                break;
                            }
                        }
                    }

                    if (respawn)
                    {
                        this.m_value292 = (int) (1000L * this.m_level.GetLiveGlobalManager().GetAutoRespawnHeroesSeconds() / 64);
                    }
                }
            }

            base.DeathEvent();
        }

        public LogicCharacter CheckSpawning(SpawnEventParams spawnEventParams)
        {
            LogicCharacterData data = this.GetCharacterData();
            LogicCharacterData spawnData = spawnEventParams.GetData() ?? data.GetSecondaryTroop() ?? this.GetCombatComponentData().GetSummonTroop();

            if (spawnData == null)
            {
                return null;
            }

            if (!spawnData.IsSecondaryTroop() && !this.IsHero() && !this.GetCombatComponent().GetAttackerItemData().IsMeteoriteGolemSmall())
            {
                Debugger.Warning("checkSpawning: trying to spawn normal troops!");
                return null;
            }

            int count;
            int upgLevel = LogicMath.Min(this.m_upgradeLevel, spawnData.GetUpgradeLevelCount() - 1);

            if (this.IsHero() || this.GetCombatComponent().GetAttackerItemData().IsMeteoriteGolemSmall())
            {
                count = spawnEventParams.GetCount();
                upgLevel = spawnEventParams.GetUpgradeLevel();
            }
            else
            {
                count = data.GetSecondaryTroopCount(this.m_upgradeLevel);

                if (data.GetSpawnWhenDamaged() < 1)
                {
                    if (count == 0)
                    {
                        count = spawnEventParams.GetCount();

                        if (count == 0)
                        {
                            LogicAttackerItemData attackerItemData = this.GetCombatComponentData();

                            int summonCount = attackerItemData.GetSummonTroopCount();
                            int summonLimit = attackerItemData.GetSummonLimit();

                            count = this.m_spawnedTroops.Size() + summonCount <= summonLimit ? summonCount : summonLimit - this.m_spawnedTroops.Size();
                        }
                    }
                }
                else if (spawnEventParams.GetCount() > 0)
                {
                    count = spawnEventParams.GetCount();
                }
                else
                {
                    count -= this.GetHitpointComponent().GetValue256();
                }
            }

            if (count < 1)
            {
                return null;
            }

            int team = this.GetHitpointComponent().GetTeam();

            LogicVector2 position = new LogicVector2();
            LogicRandom random = new LogicRandom(this.m_globalId);
            LogicBuilderBaseUnitSlot builderBaseUnitSlot = null;

            if (this.m_villageType == 1 && spawnData.GetCarryOverToNextStage())
            {
                LogicAvatar avatar = LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar()) ?? this.m_level.GetVisitorAvatar();
                builderBaseUnitSlot = avatar.GetBuilderBaseUnitSlotByUnit(this);
            }

            LogicCharacter spawnedCharacter = null;

            int halfCount = count == 1 ? 1 : count >> 1;
            int angleStep = 36000 / (100 * count);

            for (int i = 0; i < count; i++)
            {
                int angle = this.IsHero() ? 360 / LogicMath.Max((i + this.m_summonSpawnCount + 1) % 12, 1) : 360 * i / count;

                switch (spawnEventParams.GetValue44())
                {
                    case 1:
                        angle = (this.GetDirection() + angleStep + angleStep * i + 180) % 360;
                        break;
                    case 2:
                    case 3:
                        int offset = 90 * (100 * (halfCount - (i >> 1)) / halfCount) / 100;

                        if ((i & 1) != 0)
                        {
                            offset = -offset;
                        }

                        angle = this.GetDirection() + (spawnEventParams.GetValue44() == 2 ? 180 : 0) + offset;
                        break;
                    case 4:
                        angle = (angleStep + angleStep * i) % 30 + this.GetDirection();
                        break;
                    default:
                        angle += 59 * this.m_globalId % 360;
                        break;
                }

                if (spawnData.IsFlying())
                {
                    int offset = data.GetSecondarySpawnOffset();

                    position.m_x = spawnEventParams.GetX() + LogicMath.Cos(angle) * offset / 1024;
                    position.m_y = spawnEventParams.GetY() + LogicMath.Sin(angle) * offset / 1024;
                }
                else if (spawnData.GetSpeed() == 0)
                {
                    position.m_x = spawnEventParams.GetX();
                    position.m_y = spawnEventParams.GetY();
                }
                else if (!this.GetTileMap().GetNearestPassablePosition(spawnEventParams.GetX(), spawnEventParams.GetY(), position,
                                                                       this.m_level.GetValue1296() != null
                                                                           ? LogicDataTables.GetGlobals().GetMaxSpawnDistanceCapital()
                                                                           : LogicDataTables.GetGlobals().GetMaxSpawnDistance()))
                {
                    continue;
                }

                spawnedCharacter = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(spawnData, this.m_level, this.m_villageType, this.m_stage);

                if (this.GetCombatComponentData().GetSummonTroop() != null || this.IsHero())
                {
                    this.m_spawnedTroops.Add(spawnedCharacter);
                }

                spawnedCharacter.m_value472 = this;
                spawnedCharacter.GetHitpointComponent().SetTeam(team);
                spawnedCharacter.SetUpgradeLevel(upgLevel);
                spawnedCharacter.SetInitialPosition(position.m_x, position.m_y);

                LogicSpecialAbilityData specialAbilityData = spawnEventParams.GetSpecialAbilityData();

                if (specialAbilityData != null)
                {
                    LogicSpecialAbilityComponent specialAbilityComponent = spawnedCharacter.GetSpecialAbilityComponent();

                    if (specialAbilityData.GetCombatData(0).HasProperty(50))
                    {
                        spawnedCharacter.m_value480.Clear();
                        spawnedCharacter.m_value496.Clear();

                        if (specialAbilityComponent != null)
                        {
                            specialAbilityComponent.ClearSpecialAbilities();
                        }
                    }

                    if (specialAbilityComponent == null)
                    {
                        specialAbilityComponent = new LogicSpecialAbilityComponent(spawnedCharacter);
                        specialAbilityComponent.SetData(new LogicArrayList<LogicSpecialAbilityData>(), new LogicArrayList<int>());

                        spawnedCharacter.AddComponent(specialAbilityComponent);
                    }

                    specialAbilityComponent.AddSpecialAbility(specialAbilityData, spawnEventParams.GetSpecialAbilityLevel());
                }

                if (this.m_isClonedUnit)
                {
                    spawnedCharacter.m_isClonedUnit = true;
                    spawnedCharacter.m_duplicateLifeTime = this.m_duplicateLifeTime;

                    LogicMovementComponent movementComponent = spawnedCharacter.GetMovementComponent();

                    if (movementComponent != null)
                    {
                        movementComponent.SetAvoidNoise(false);
                    }
                }

                spawnedCharacter.m_summoner = data;

                if (spawnEventParams.GetShieldTime() >= 1)
                {
                    spawnedCharacter.GetHitpointComponent().SetShield(spawnEventParams.GetShieldTime(), 100);
                }

                int distance = spawnedCharacter.IsHero() ? 1536 : this.IsHero() ? 768 : data.GetSecondarySpawnDistance();

                if (distance >= 1)
                {
                    if (data.GetRandomizeSecSpawnDist())
                    {
                        distance = random.Rand(distance) + (distance >> 1);
                    }

                    position.m_x = LogicMath.Cos(angle) * distance / 1024;
                    position.m_y = LogicMath.Sin(angle) * distance / 1024;

                    int time = 2 * distance / (3 * LogicMath.Max(spawnedCharacter.GetCharacterData().GetPushbackSpeed(), 1));

                    if (this.GetHitpointComponent().GetHitpoints() >= 1)
                    {
                        if (this.GetCombatComponentData().GetSummonTroop() != null)
                        {
                            spawnedCharacter.SetSpawnDelay(time);
                        }
                        else if (this.IsHero())
                        {
                            spawnedCharacter.SetSpawnDelay((100 * i) | 1);
                        }
                    }

                    LogicMovementSystem movementSystem = spawnedCharacter.GetMovementComponent().GetMovementSystem();

                    movementSystem.ManualPushBack(position, time, 0, false, false);

                    if (time >= 1 && !spawnedCharacter.GetCombatComponent().ShouldTargetFriendlyUnits())
                    {
                        movementSystem.SetDirection((movementSystem.GetDirection() + 180) % 360);
                    }
                }

                int summonDelay = this.GetCombatComponent().GetAttackerItemData().GetSummonDelay();

                if (summonDelay != 0)
                {
                    spawnedCharacter.SetSpawnDelay(summonDelay);
                }

                this.SetupSpawnedCharacter(spawnedCharacter, team);
                this.GetGameObjectManager().AddGameObject(spawnedCharacter, -1);

                if (!this.m_isClonedUnit)
                {
                    spawnedCharacter.ActivateSpecialAbility(false, false);
                }

                LogicSpell.ApplyActiveSpells(spawnedCharacter);

                if (builderBaseUnitSlot != null)
                {
                    builderBaseUnitSlot.AddUnit(spawnedCharacter);
                }

                if (this.IsHero())
                {
                    this.m_summonSpawnCount += 1;
                }
            }

            return spawnedCharacter;
        }

        public override LogicCharacter SpawnEvent(SpawnEventParams spawnEventParams)
        {
            return this.CheckSpawning(spawnEventParams);
        }

        public void SetupSpawnedCharacter(LogicCharacter character, int team)
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent();

            if (team == 1 || character.GetCharacterData().IsJumper())
            {
                character.GetMovementComponent().EnableJump(3600000);
                character.GetCombatComponent().RefreshTarget(true);

                if (team == 1 && LogicDataTables.GetGlobals().AllianceTroopsPatrol())
                {
                    character.GetCombatComponent().SetSearchRadius(LogicDataTables.GetGlobals().GetClanCastleRadius() >> 9);

                    if (this.GetMovementComponent().GetBaseBuilding() != null)
                    {
                        character.GetMovementComponent().SetBaseBuilding(this.GetMovementComponent().GetBaseBuilding());
                    }
                }
            }

            if (combatComponent != null && combatComponent.GetAttackerItemData().GetSummonsInheritMaster() && combatComponent.GetMaster() != null)
            {
                character.GetCombatComponent().SetMaster(combatComponent.GetMaster(), combatComponent.GetValue840(), false);
            }
        }

        public void Evolve()
        {
            if (!this.m_value392)
            {
                LogicCharacterData data = this.GetCharacterData();
                LogicCharacterData evolveToCharacter = data.GetEvolveToCharacter(this.m_upgradeLevel);

                this.GetTileMap().RemoveGameObject(this);

                SpawnEventParams spawnEventParams =
                    new SpawnEventParams(evolveToCharacter, 0, LogicMath.Min(this.m_upgradeLevel, evolveToCharacter.GetUpgradeLevelCount() - 1));

                spawnEventParams.SetPosition(this.GetX(), this.GetY());

                LogicCharacter evolvedCharacter = this.CheckSpawning(spawnEventParams);

                if (this.m_listener != null)
                {
                    this.m_listener.PlayEffect(data.GetEvolveEffect(this.m_upgradeLevel));
                }

                this.m_value392 = true;

                if (evolvedCharacter != null)
                {
                    evolvedCharacter.GetMovementComponent().GetMovementSystem().SetDirection(this.GetMovementComponent().GetMovementSystem().GetDirection());
                }
            }
        }

        public override void SetInitialPosition(int x, int y)
        {
            base.SetInitialPosition(x, y);

            LogicMovementComponent movementComponent = this.GetMovementComponent();

            if (movementComponent != null)
            {
                LogicMovementSystem movementSystem = movementComponent.GetMovementSystem();

                movementSystem.Reset(x, y, 0);

                if (this.GetCharacterData().GetSpeed() == 0)
                {
                    int direction = LogicMath.GetAngle(((this.m_level.GetWidth() >> 1) & ~0xFF) - x, ((this.m_level.GetHeight() >> 1) & ~0xFF) - y);

                    if (this.GetHitpointComponent().GetTeam() == 1)
                    {
                        direction = (direction + 180) % 360;
                    }

                    movementSystem.SetDirection(direction);
                }
            }
        }

        public void AddTombstoneIfNeeded()
        {
            LogicObstacleData tombstoneData = this.GetCharacterData().GetTombstone();

            if (!this.m_ejected && tombstoneData != null)
            {
                LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                if (specialAbilityComponent != null && specialAbilityComponent.HealOnActivationPending())
                {
                    return;
                }

                int tileX = this.GetTileX();
                int tileY = this.GetTileY();

                if (!LogicCharacter.TileOkForTombstone(this.GetTileMap().GetTile(tileX, tileY)))
                {
                    int closestDistance = 0;
                    int closestTileX = -1;
                    int closestTileY = -1;

                    for (int i = -1; i < 2; i++)
                    {
                        for (int j = -1; j < 2; j++)
                        {
                            if (LogicCharacter.TileOkForTombstone(this.GetTileMap().GetTile(tileX + j, tileY + i)))
                            {
                                int distanceX = this.GetX() - ((tileX + j) << 9) - 256;
                                int distanceY = this.GetY() - ((tileY + i) << 9) - 256;
                                int distance = distanceX * distanceX + distanceY * distanceY;

                                if (closestDistance == 0 || distance < closestDistance)
                                {
                                    closestDistance = distance;
                                    closestTileX = tileX + j;
                                    closestTileY = tileY + i;
                                }
                            }
                        }
                    }

                    if (closestDistance == 0)
                    {
                        return;
                    }

                    tileX = closestTileX;
                    tileY = closestTileY;
                }

                LogicObstacle tombstone = LogicCharacter.GetTombstoneFromTile(this.GetTileMap().GetTile(tileX, tileY));

                if (tombstone != null)
                {
                    tombstone.SetValue312(tombstone.GetValue312() + 1);
                    tombstone.GetListener().RefreshState();
                }
                else if (this.m_level.CanAddTombstone(false))
                {
                    tombstone = (LogicObstacle) LogicGameObjectFactory.CreateGameObject(tombstoneData, this.m_level, this.m_villageType, this.m_stage);

                    tombstone.SetInitialPosition(tileX << 9, tileY << 9);
                    tombstone.SetValue312(tombstone.GetValue312() + 1);

                    this.GetGameObjectManager().AddGameObject(tombstone, -1);
                }
            }
        }

        public static bool TileOkForTombstone(LogicTile tile)
        {
            if (tile == null || tile.IsFullyNotPassable())
            {
                return false;
            }

            for (int i = 0; i < tile.GetGameObjectCount(); i++)
            {
                LogicGameObject gameObject = tile.GetGameObject(i);

                switch (gameObject.GetGameObjectType())
                {
                    case LogicGameObjectType.BUILDING:
                    case LogicGameObjectType.TRAP:
                    case LogicGameObjectType.DECO:
                    case LogicGameObjectType.HERO_FLAG:
                        return false;
                    case LogicGameObjectType.OBSTACLE:
                        if (((LogicObstacle) gameObject).HasMaxTombstones())
                        {
                            return false;
                        }

                        break;
                }
            }

            return true;
        }

        public static LogicObstacle GetTombstoneFromTile(LogicTile tile)
        {
            for (int i = 0; i < tile.GetGameObjectCount(); i++)
            {
                LogicGameObject gameObject = tile.GetGameObject(i);

                if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE && !((LogicObstacle) gameObject).HasMaxTombstones())
                {
                    return (LogicObstacle) gameObject;
                }
            }

            return null;
        }

        public void SetShouldDestruct()
        {
            this.GetHitpointComponent().SetHitpoints(0);
            this.m_dieTime = this.GetCharacterData().GetDeathShowTimeMS() + 1;
        }

        public void OtherCharacterDied(LogicCharacter character)
        {
            if (!this.m_recalled || this.m_value394)
            {
                this.GetSpecialAbilityComponent()?.ProcessOtherCharDeathEvent(character);
            }
        }

        public override int GetDirection()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
            {
                LogicCombatComponent combatComponent = this.GetCombatComponent();

                if (combatComponent == null || combatComponent.GetMaster() == null)
                {
                    return 0;
                }

                LogicGameObject target = combatComponent.GetMaster();

                if ((combatComponent.GetAttackFinished() || combatComponent.GetAttackCooldownOverride(0) >= 1) && combatComponent.GetWaitIdleTime() <= 0 &&
                    combatComponent.GetTarget(0) != null)
                {
                    target = combatComponent.GetTarget(0);
                }

                return LogicMath.GetAngle(target.GetX() - this.GetX(), target.GetY() - this.GetY());
            }

            LogicMovementComponent movementComponent = this.GetMovementComponent();

            return movementComponent != null ? movementComponent.GetMovementSystem().GetDirection() : 0;
        }

        public override int GetWidthInTiles()
        {
            return 1;
        }

        public override int GetHeightInTiles()
        {
            return 1;
        }

        public override int GetMidX()
        {
            return this.GetX();
        }

        public override int GetMidY()
        {
            return this.GetY();
        }

        public override bool IsStaticObject()
        {
            return false;
        }

        public override void Tick()
        {
            base.Tick();

            LogicCharacterData data = this.GetCharacterData();

            if (!this.IsAlive())
            {
                bool updateBattleStatus = false;

                if (!this.IsHero() && !this.IsPet())
                {
                    int prevDieTime = this.m_dieTime;

                    this.m_dieTime += 64;

                    bool noDieDamage = data.GetNoDieDamageForSuicide() &&
                                       data.GetAttackCount(this.m_upgradeLevel) <= this.GetCombatComponent().GetHitCount();

                    if (data.GetDieDamageDelay() >= prevDieTime && data.GetDieDamageDelay() < this.m_dieTime && !noDieDamage &&
                        (!this.m_isClonedUnit || this.m_duplicateLifeTime >= 0))
                    {
                        this.CheckDieDamage(data.GetDieDamage(this.m_upgradeLevel), data.GetDieDamageRadius());
                        updateBattleStatus = true;
                    }
                }

                this.m_spawnDelay = 0;
                this.m_spawnTimer = 0;

                if (this.m_auraSpell != null)
                {
                    if (this.m_auraSpell.GetSpellData().GetDamage(this.m_auraSpell.GetUpgradeLevel()) > 0)
                    {
                        updateBattleStatus = true;
                    }

                    this.GetGameObjectManager().RemoveGameObject(this.m_auraSpell);
                    this.m_auraSpell = null;
                }

                LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                for (int i = this.m_value408.Size() - 1; i >= 0; i--)
                {
                    LogicSpell spell = this.m_value408[i];

                    if (spell.GetSpellData().GetDamage(spell.GetUpgradeLevel()) > 0)
                    {
                        updateBattleStatus = true;
                    }

                    if (specialAbilityComponent != null)
                    {
                        specialAbilityComponent.RemoveGameObjectReferences(spell);
                    }

                    this.GetGameObjectManager().RemoveGameObject(spell);
                    this.m_value408.Remove(i);
                }

                if (this.m_abilitySpell != null)
                {
                    this.GetGameObjectManager().RemoveGameObject(this.m_abilitySpell);
                    this.m_abilitySpell = null;
                }

                if (this.m_retributionSpell != null && this.m_retributionSpell.GetHitsCompleted())
                {
                    this.GetGameObjectManager().RemoveGameObject(this.m_retributionSpell);
                    this.m_retributionSpell = null;
                }

                if (this.m_value292 >= 1 && --this.m_value292 == 0 && this.Respawn(100))
                {
                    updateBattleStatus = false;
                }

                if (updateBattleStatus)
                {
                    this.m_level.UpdateBattleStatus();
                }
            }
            else
            {
                this.m_value284 += 64;

                LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

                if (data.GetLoseHpPerTick() >= 1)
                {
                    if (hitpointComponent != null && hitpointComponent.GetValue272() <= 0)
                    {
                        hitpointComponent.StartDegeneration(1000 * hitpointComponent.GetMaxHitpoints() /
                                                            (100000 * data.GetLoseHpPerTick() / data.GetLoseHpInterval()));
                    }

                    if (data.GetLoseHpEffect() != null && this.m_listener != null)
                    {
                        this.m_loseHpTime += 64;

                        if (this.m_loseHpTime > data.GetLoseHpInterval())
                        {
                            this.m_listener.PlayEffect(data.GetLoseHpEffect());
                            this.m_loseHpTime = 0;
                        }
                    }
                }

                if (data.GetAttackCount(this.m_upgradeLevel) >= 1 && this.GetCombatComponent() != null && hitpointComponent != null &&
                    this.GetCombatComponent().GetHitCount() >= data.GetAttackCount(this.m_upgradeLevel))
                {
                    this.m_value516 = 100 * hitpointComponent.GetHitpoints() / hitpointComponent.GetMaxHitpoints();
                    hitpointComponent.ForceKill();
                }

                this.m_spawnDelay = LogicMath.Max(this.m_spawnDelay - 64, 0);
                this.m_spawnTimer = LogicMath.Max(this.m_spawnTimer - 64, 0);

                if (this.m_spawnDelay == 0 && this.m_hasSpawnDelay)
                {
                    if (!this.m_recalled)
                    {
                        this.m_spawnTimer = LogicMath.Max(data.GetSpawnIdle(), 10);
                    }

                    this.m_recalled = false;
                    this.m_value394 = false;
                    this.m_hasSpawnDelay = false;
                    this.m_listener?.OnDeploy();
                }

                if (data.GetBoostedIfAlone() || data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_RAGE_ALONE && this.GetIsOldSpecialAbilityActive())
                {
                    if (++this.m_rageAloneTime >= 5)
                    {
                        this.m_level.CheckIfAloneAndBoost(this, 6);
                        this.m_rageAloneTime = 0;
                    }
                }

                if (this.IsHero())
                {
                    LogicHeroData heroData = (LogicHeroData) data;
                    LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                    if (!this.m_recalled && !(specialAbilityComponent != null && specialAbilityComponent.AreAllSpecialAbilitiesInCooldown()) &&
                        heroData.GetAbilityExtraPowerMaxLevel(this.m_upgradeLevel) >= 1)
                    {
                        this.m_value364 += 1;
                    }

                    if (this.m_abilityTime >= 1)
                    {
                        if (data.GetAbilityAttackCount(this.m_upgradeLevel) >= 1 && this.GetCombatComponent().GetHitCount() >= this.m_abilityAttackCount)
                        {
                            this.m_activationTime = 0;
                            this.m_abilityTriggerTime = 0;
                            this.m_abilityTime = 0;
                            this.m_value344 = 0;
                        }
                        else if (++this.m_abilityTriggerTime >= 5)
                        {
                            this.m_abilityTriggerTime = 0;
                            this.m_abilityTime -= 1;
                            this.m_level.AreaAbility(this, 5);

                            if (this.m_abilityTime == 0)
                            {
                                this.m_value344 = 0;
                            }
                        }

                        if (this.m_value391)
                        {
                            if (heroData.GetAbilityProjectileCount() >= 1 && this.GetCombatComponent().GetHitCount() >= this.m_value360)
                            {
                                this.m_value391 = false;

                                if (heroData.GetRefreshTargetAfterAbilityProjectile())
                                {
                                    this.GetCombatComponent().SetRefreshTargetDelay(0, 0);
                                }
                            }
                            else if (this.m_abilityTime == 0)
                            {
                                this.m_abilityTime = 1;
                            }
                        }
                    }

                    if (this.m_abilityCooldown >= 1)
                    {
                        this.m_abilityCooldown -= 1;
                    }

                    if (this.m_abilitySpell != null && this.m_abilitySpell.GetHitsCompleted())
                    {
                        this.GetGameObjectManager().RemoveGameObject(this.m_abilitySpell);
                        this.m_abilitySpell = null;
                    }
                }
                else if (data.GetSpecialAbilityType() != -1 && this.m_abilityCooldown >= 1)
                {
                    this.m_abilityCooldown -= 1;
                }

                bool spawned = this.m_spawnDelay <= 0 && this.m_spawnTimer < 1;

                if (this.m_auraSpell != null && (this.m_auraSpell.GetHitsCompleted() || !spawned))
                {
                    this.GetGameObjectManager().RemoveGameObject(this.m_auraSpell);
                    this.m_auraSpell = null;
                }

                if (this.m_auraSpell == null && data.GetAuraSpell(this.m_upgradeLevel) != null && this.GetHitpointComponent() != null && spawned)
                {
                    this.m_auraSpell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(data.GetAuraSpell(this.m_upgradeLevel), this.m_level, this.m_villageType, this.m_stage);
                    this.m_auraSpell.SetUpgradeLevel(data.GetAuraSpellLevel(this.m_upgradeLevel));
                    this.m_auraSpell.SetInitialPosition(this.GetX(), this.GetY());
                    this.m_auraSpell.AllowDestruction(false);
                    this.m_auraSpell.SetTeam(this.GetHitpointComponent().GetTeam());
                    this.m_auraSpell.SetValue440(this);

                    this.GetGameObjectManager().AddGameObject(this.m_auraSpell, -1);
                }

                if (!this.m_retributionSpellCreated && data.GetRetributionSpell(this.m_upgradeLevel) != null)
                {
                    int triggerHitpoints = data.GetRetributionSpellTriggerHealth(this.m_upgradeLevel) * this.GetHitpointComponent().GetMaxHitpoints() / 100;

                    if (this.GetHitpointComponent().GetHitpoints() <= triggerHitpoints)
                    {
                        this.m_retributionSpellCreated = true;
                        this.m_retributionSpell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(data.GetRetributionSpell(this.m_upgradeLevel), this.m_level, this.m_villageType,
                                                                                                       this.m_stage);
                        this.m_retributionSpell.SetUpgradeLevel(data.GetRetributionSpellLevel(this.m_upgradeLevel));
                        this.m_retributionSpell.SetInitialPosition(this.GetX(), this.GetY());
                        this.m_retributionSpell.AllowDestruction(false);
                        this.m_retributionSpell.SetTeam(this.GetHitpointComponent().GetTeam());

                        this.GetGameObjectManager().AddGameObject(this.m_retributionSpell, -1);
                    }
                }

                if (this.m_activationTimeState == 2)
                {
                    this.m_activationTime -= 64;

                    if (this.m_activationTime < 0)
                    {
                        this.m_activationTimeState = 0;
                        this.m_activationTime = 0;
                    }
                }
                else if (this.m_activationTimeState == 1)
                {
                    this.m_activationTime -= 64;

                    if (this.m_activationTime < 0)
                    {
                        this.m_activationTimeState = 2;
                        this.m_activationTime = ((LogicHeroData) data).GetActiveDuration();
                    }
                }
            }

            this.CleanupSpawnedTroops();

            if (this.IsAlive())
            {
                if (data.GetAutoMergeDistance() >= 1)
                {
                    this.m_autoMergeTime = LogicMath.Max(this.m_autoMergeTime - 64, 0);
                }

                if (data.GetInvisibilityRadius() >= 1)
                {
                    this.m_level.AreaMakeUntargetable(this.GetX(), this.GetY(), data.GetInvisibilityRadius(), 4, this.GetHitpointComponent().GetTeam());
                }

                if (data.GetHealthReductionPerSecond() >= 1)
                {
                    this.GetHitpointComponent().CauseDamage(100 * data.GetHealthReductionPerSecond() / 15, 0, this);
                }

                if (data.GetBunkerUnitTypeCount() > 0 && data.GetBunkerDegenerationTime() >= 1 && this.m_spawnDelay <= 0 && this.m_spawnTimer <= 0 &&
                    this.GetHitpointComponent() != null && this.GetHitpointComponent().GetValue272() <= 0)
                {
                    this.GetHitpointComponent().StartDegeneration(data.GetBunkerDegenerationTime());
                }

                if (!this.m_recalled && data.GetEvolveToCharacter(this.m_upgradeLevel) != null)
                {
                    this.m_value288 += 64;

                    int evolveOnDamageDealt = data.GetEvolveOnDamageDealt(this.m_upgradeLevel);
                    int evolveTime = data.GetEvolveTime(this.m_upgradeLevel);

                    if (evolveOnDamageDealt > 0 ? this.m_value460 >= evolveOnDamageDealt : evolveTime >= 1 && this.m_value288 >= evolveTime)
                    {
                        this.Evolve();
                    }
                }

                if (this.m_value396 >= 1)
                {
                    this.m_value396 -= 64;

                    if (this.m_value396 <= 0)
                    {
                        this.m_value396 = 0;

                        LogicMovementComponent movementComponent = this.GetMovementComponent();

                        if (movementComponent != null)
                        {
                            LogicArrayList<LogicVillageObject> stageGates = this.m_level.GetGameObjectManagerAt(this.m_level.GetVillageType()).GetValue576();
                            LogicVillageObject stageGate = this.m_stage < stageGates.Size() ? stageGates[this.m_stage] : null;

                            if (stageGate != null)
                            {
                                int x = stageGate.GetX();
                                int y = stageGate.GetY();

                                if (this.m_flying)
                                {
                                    x += 1536;
                                }
                                else
                                {
                                    x = LogicMath.Clamp(x, 0, this.m_level.GetWidth() - 1);
                                    y = LogicMath.Clamp(y, 0, this.m_level.GetHeight() - 1);
                                }

                                movementComponent.MoveTo(x, y, true);
                            }
                        }
                    }
                }
            }

            if (this.m_isClonedUnit && (!this.m_recalled || this.m_value394))
            {
                if (this.m_duplicateLifeTime-- <= 0 && this.GetHitpointComponent() != null)
                {
                    this.SetShouldDestruct();
                    this.m_level.UpdateBattleStatus();
                }
            }

            if (this.m_noClipping >= 1)
            {
                this.m_noClipping -= 1;

                if (this.m_noClipping == 0)
                {
                    if (this.GetTileMap().IsPassablePathFinder(this.GetX() >> 8, this.GetY() >> 8))
                    {
                        this.GetMovementComponent().SetValue410(false);

                        LogicCombatComponent combatComponent = this.GetCombatComponent();

                        if (!combatComponent.GetAttackFinished() && combatComponent.GetAttackCooldownOverride(0) < 1 || combatComponent.GetWaitIdleTime() >= 1)
                        {
                            combatComponent.ForceNewTarget(-1, false);
                        }
                    }
                    else
                    {
                        this.m_noClipping += 1;
                    }
                }
            }
        }

        public override void SubTick()
        {
            base.SubTick();

            LogicCombatComponent combatComponent = this.GetCombatComponent();

            if (combatComponent != null)
            {
                combatComponent.SubTick();
            }

            LogicMovementComponent movementComponent = this.GetMovementComponent();

            if (movementComponent != null)
            {
                movementComponent.SubTick();

                LogicVector2 position = movementComponent.GetMovementSystem().GetPosition();

                this.SetPositionXY(position.m_x, position.m_y, this.m_stage);
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && !this.m_recalled)
            {
                specialAbilityComponent.SubTick();
            }

            int x = this.GetX() + 256;
            int y = this.GetY() + 256;

            if (this.m_auraSpell != null)
            {
                this.m_auraSpell.SetPositionXY(x, y, this.m_auraSpell.GetStage());
            }

            for (int i = this.m_value408.Size() - 1; i >= 0; i--)
            {
                this.m_value408[i].SetPositionXY(x, y, this.m_value408[i].GetStage());
            }

            if (this.m_abilitySpell != null)
            {
                this.m_abilitySpell.SetPositionXY(x, y, this.m_abilitySpell.GetStage());
            }

            if (this.m_retributionSpell != null)
            {
                this.m_retributionSpell.SetPositionXY(x, y, this.m_retributionSpell.GetStage());
            }
        }

        public void CheckDieDamage(int damage, int radius)
        {
            LogicCharacterData data = this.GetCharacterData();

            if (data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SHOOT_PROJECTILES_ON_DEATH && data.GetSpecialAbilityLevel(this.m_upgradeLevel) >= 1)
            {
                int projectileCount = data.GetSpecialAbilityAttribute(this.m_upgradeLevel);
                int projectileDistance = data.GetSecondarySpawnDistance();
                int projectileDamage = data.GetSpecialAbilityAttribute2(this.m_upgradeLevel);
                int projectileDamageRadius = data.GetSpecialAbilityAttribute3(this.m_upgradeLevel);

                LogicAttackerItemData combatComponentData = this.GetCombatComponentData();

                if (combatComponentData == null)
                {
                    return;
                }

                LogicProjectileData projectileData = combatComponentData.GetProjectile(true, 0);

                if (projectileCount < 1 || projectileDistance < 1 || projectileDamage < 1 || projectileDamageRadius < 1 || projectileData == null ||
                    this.GetHitpointComponent() == null)
                {
                    return;
                }

                for (int i = 0; i < projectileCount; i++)
                {
                    int angle = 59 * this.m_globalId % 360 + 360 * i / projectileCount;
                    int targetX = this.GetX() + LogicMath.Cos(angle) * projectileDistance / 1024;
                    int targetY = this.GetY() + LogicMath.Sin(angle) * projectileDistance / 1024;

                    LogicProjectile projectile =
                        (LogicProjectile) LogicGameObjectFactory.CreateGameObject(projectileData, this.m_level, this.m_villageType, this.m_stage);

                    projectile.SetInitialPosition(this, this.GetX(), this.GetY());
                    projectile.SetTargetPos(targetX, targetY, 0, this.GetHitpointComponent().GetTeam(), false);
                    projectile.SetDamage(100 * projectileDamage);
                    projectile.SetDamageRadius((projectileDamageRadius << 9) / 100);

                    this.GetGameObjectManager().AddGameObject(projectile, -1);
                }
            }

            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(28))
            {
                damage = specialAbilityComponent.GetDieDamage();
            }

            if (radius >= 1 && damage >= 1 && this.GetHitpointComponent() != null)
            {
                LogicAttackerItemData combatComponentData = this.GetCombatComponentData();
                LogicData preferredTarget = null;
                int preferredTargetDamageMod = 0;

                if (combatComponentData != null && combatComponentData.GetPreferredTargetData() != null && combatComponentData.GetPreferredTargetDamageMod() > 1)
                {
                    preferredTarget = combatComponentData.GetPreferredTargetData();
                    preferredTargetDamageMod = 100 * combatComponentData.GetPreferredTargetDamageMod();
                }

                this.m_level.AreaDamage(0, this.GetX(), this.GetY(), radius, damage, preferredTarget, preferredTargetDamageMod, null,
                                        this.GetHitpointComponent().GetTeam(), null, 1, 0, 0, 0, 0, false, 100, 0, this, 100, 0, 0, 0, false);

                if (this.m_listener != null)
                {
                    this.m_listener.PlayEffect(data.GetDieDamageEffect(this.m_upgradeLevel));
                }
            }
        }

        public bool Respawn(int hitpointPercentage)
        {
            if (this.IsAlive())
            {
                return false;
            }

            LogicVector2 position = new LogicVector2();

            if (!this.GetTileMap().GetNearestPassablePosition(this.GetX(), this.GetY(), position, LogicDataTables.GetGlobals().GetMaxSpawnDistance()))
            {
                return false;
            }

            this.SetPositionXY(position.m_x, position.m_y, this.m_stage);

            LogicMovementComponent movementComponent = this.GetMovementComponent();

            if (movementComponent != null)
            {
                movementComponent.GetMovementSystem().Reset(position.m_x, position.m_y, 0);
                movementComponent.GetMovementSystem().ClearPushBack();
            }

            int hitpoints = this.GetHitpointComponent().GetMaxHitpoints() * hitpointPercentage / 10000;
            int maxHitpoints = LogicDataTables.GetGlobals().GetReviveMaxHitpoints();

            if (maxHitpoints > 0)
            {
                hitpoints = LogicMath.Min(hitpoints, maxHitpoints);
            }

            this.GetHitpointComponent().SetHitpoints(hitpoints);
            this.GetHitpointComponent().ClearPoison();
            this.m_value512 = false;
            this.GetCombatComponent().SetTargetOverride(null, 1);
            this.m_listener?.OnDeploy();
            this.m_value395 = false;
            this.m_dieTime = 0;

            return true;
        }

        public bool GetIsOldSpecialAbilityUnlocked()
        {
            return this.GetCharacterData().GetSpecialAbilityLevel(this.m_upgradeLevel) > 0;
        }

        public bool GetIsOldSpecialAbilityActive()
        {
            LogicCharacterData data = this.GetCharacterData();

            return data.GetSpecialAbilityLevel(this.m_upgradeLevel) >= 1 && this.GetCombatComponent() != null &&
                   (data.GetSpecialAbilityType() != LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE ||
                    this.GetCombatComponent().GetHitCount() < data.GetSpecialAbilityAttribute(this.m_upgradeLevel));
        }

        public void CleanupSpawnedTroops()
        {
            int idx = 0;

            while (idx < this.m_spawnedTroops.Size())
            {
                LogicCharacter spawnedTroop = this.m_spawnedTroops[idx];

                if (spawnedTroop == null || !spawnedTroop.IsAlive())
                {
                    this.m_spawnedTroops.Remove(idx);
                }
                else if (spawnedTroop.m_spawnDelay >= 500 && !this.IsAlive() && !spawnedTroop.m_recalled && !spawnedTroop.m_value394)
                {
                    this.m_spawnedTroops.Remove(idx);
                    this.m_hasSpawnDelay = false;

                    if (spawnedTroop.GetHitpointComponent() != null)
                    {
                        spawnedTroop.GetHitpointComponent().SetHitpoints(0);
                    }

                    this.m_level.UpdateBattleStatus();
                }
                else
                {
                    idx += 1;
                }
            }
        }

        public override bool ShouldDestruct()
        {
            if (this.m_value392 || !this.m_level.IsInCombatState())
            {
                return true;
            }

            if (this.m_isClonedUnit && this.m_duplicateLifeTime < 0)
            {
                return this.m_dieTime > 1;
            }

            if (this.GetWaitingForHeal())
            {
                return false;
            }

            return this.m_dieTime > this.GetCharacterData().GetDeathShowTimeMS();
        }

        public bool GetWaitingForHeal()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();
            return specialAbilityComponent != null && specialAbilityComponent.HealOnActivationPending();
        }

        public bool GetWaitingForDieDamage()
        {
            return this.GetCharacterData().GetDieDamageDelay() > this.m_dieTime;
        }

        public void Eject(LogicVector2 position)
        {
            if (!this.m_flying && !this.IsSiegeMachine())
            {
                if (position != null)
                {
                    this.m_ejectPosition.Set(position.m_x, position.m_y);
                }
                else
                {
                    this.m_ejectPosition.Set(0, 0);
                }

                this.m_ejected = true;
                this.GetHitpointComponent().ForceKill();
            }
        }

        public int GetEjectTime()
        {
            return this.m_ejected ? this.m_dieTime + 1 : 0;
        }

        public void ResourcesStolen(int damage, int hp)
        {
            if (damage >= 1 && hp >= 1 && this.m_value520 >= 1 && this.m_value528 != null && (damage >= hp || !this.m_value536))
            {
                int resourceCount = this.m_value520 * damage;

                if (resourceCount >= hp)
                {
                    resourceCount = LogicMath.Min(resourceCount / hp, this.m_value520);

                    this.m_level.GetBattleLog().IncreaseStolenResourceCount(this.m_value528, resourceCount, 0);

                    if (this.m_listener != null)
                    {
                        this.m_listener.ResourcesCollected(this.m_value528, resourceCount, true);
                    }

                    LogicAvatar visitorAvatar = this.m_level.GetVisitorAvatar();

                    visitorAvatar.CommodityCountChangeHelper(0, this.m_value528, resourceCount);
                    this.m_value520 -= resourceCount;

                    if (visitorAvatar.IsClientAvatar() && !this.m_level.GetHomeOwnerAvatar().IsNpcAvatar())
                    {
                        LogicClanProgressEventUtil.ResourcesCollected(this.m_level, (LogicClientAvatar) visitorAvatar, this.m_value528, resourceCount, 2, null);
                    }
                }
            }
        }

        public bool HealOnAbilityActivation()
        {
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

            if (hitpointComponent != null)
            {
                int heal = 0;

                for (int i = 0; i < this.m_value480.Size(); i++)
                {
                    heal += this.m_value480[i].GetHealOnActivation(this.m_value496[i]);
                }

                if (heal >= 1)
                {
                    hitpointComponent.CauseDamage(-100 * heal, 0, this);
                    return true;
                }
            }

            return false;
        }

        public bool EnableHeroSpecialAbility()
        {
            if (this.IsHero())
            {
                LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                if (specialAbilityComponent != null)
                {
                    LogicSpecialAbility specialAbility = specialAbilityComponent.GetSpecialAbilitiesWithHigherCooldownRemaining() ??
                                                         specialAbilityComponent.GetSpecialAbilitiesWithHigherCooldown();

                    if (specialAbility != null)
                    {
                        LogicCombatComponent combatComponent = this.GetCombatComponent();

                        if (specialAbilityComponent.HasOverrideUnused(36) && (combatComponent == null || combatComponent.GetTarget(0) == null) && this.m_value284 < 128)
                        {
                            return false;
                        }

                        int cooldown = specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel());

                        if (specialAbilityComponent.CanBeActivatedByPlayer() &&
                            (specialAbility.GetValue228() == 0 || cooldown - specialAbility.GetValue192() + specialAbility.GetValue212() < 67))
                        {
                            this.UpdateExtraPower(60 * cooldown / 4000);
                            specialAbilityComponent.PlayerActiveInput();
                            this.ResetHeroAbilityExtraPower();
                            this.HealOnAbilityActivation();
                            this.m_listener?.OnAbilityTrigger();

                            return true;
                        }
                    }
                }
            }

            return false;
        }

        public void UpdateExtraPower(int interval)
        {
            if (this.IsHero())
            {
                int maxLevel = ((LogicHeroData) this.m_data).GetAbilityExtraPowerMaxLevel(this.m_upgradeLevel);

                if (maxLevel != 0)
                {
                    // An integer division by zero is 0 on the client's CPU.
                    this.m_value344 = LogicMath.Min(interval != 0 ? this.m_value364 / interval : 0, maxLevel);
                }
            }
        }

        public void ResetHeroAbilityExtraPower()
        {
            this.m_value344 = 0;
            this.m_value364 = 0;
        }

        public override int GetTargetedEffectOffset()
        {
            return this.IsHero() && this.m_flying ? LogicDataTables.GetGlobals().GetAirWardenTargetedEffectOffset() : this.GetCharacterData().GetTargetedEffectOffset();
        }

        public override int GetHitEffectOffset()
        {
            return this.IsHero() && this.m_flying ? -1414 * LogicDataTables.GetGlobals().GetAirWardenTargetedEffectOffset() / 1000 : this.GetCharacterData().GetHitEffectOffset();
        }

        public void DoAutoMergeForAttacker()
        {
            LogicCharacterData data = this.GetCharacterData();

            if (this.m_autoMergeTime >= 1 && data.GetAutoMergeGroupSize() >= 1)
            {
                LogicArrayList<LogicGameObject> characters = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
                LogicCharacter mergeCharacter = null;

                int maxDistance = data.GetAutoMergeDistance() * data.GetAutoMergeDistance();

                for (int i = 0; i < characters.Size(); i++)
                {
                    LogicCharacter character = (LogicCharacter) characters[i];

                    if (character != this && character.GetData() == data && this.m_autoMergeSize == 0 && character.m_autoMergeSize < data.GetAutoMergeGroupSize() &&
                        character.GetHitpointComponent().GetTeam() == this.GetHitpointComponent().GetTeam() && character.IsAlive() && character.m_autoMergeTime >= 1 &&
                        this.m_position.GetDistanceSquared(character.GetPosition()) <= maxDistance)
                    {
                        mergeCharacter = character;
                    }
                }

                if (mergeCharacter != null)
                {
                    mergeCharacter.m_autoMergeSize += 1;
                    mergeCharacter.GetCombatComponent(false).SetDamageBoostPercentage(90 * mergeCharacter.m_autoMergeSize);

                    int hitpoints = data.GetHitpoints(this.m_upgradeLevel) * (1 + mergeCharacter.m_autoMergeSize);

                    mergeCharacter.GetHitpointComponent().SetMaxHitpoints(hitpoints);
                    mergeCharacter.GetHitpointComponent().SetHitpoints(hitpoints);

                    this.GetGameObjectManager().RemoveGameObject(this);
                }
            }
        }

        public bool HasUnitAbility()
        {
            LogicCharacterData data = this.GetCharacterData();

            bool hasSpecialAbilities = data.GetUnitOfType() == 3 && data.HasSpecialAbilities(this.m_upgradeLevel);

            return hasSpecialAbilities || (uint) data.GetUnitOfType() <= 1 && data.GetSpecialAbilityType() != -1;
        }

        public void ActivateSpecialAbility(bool playerInput, bool placeCommand)
        {
            LogicCharacterData data = this.GetCharacterData();
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (this.HasUnitAbility() && data.GetSpecialAbilityLevel(this.m_upgradeLevel) >= 1 && this.m_abilityCooldown == 0 &&
                data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG)
            {
                this.GetCombatComponent().SetUntargettable(54000);
            }

            if (specialAbilityComponent != null)
            {
                if (playerInput)
                {
                    specialAbilityComponent.PlayerActiveInput();
                }

                if (placeCommand)
                {
                    specialAbilityComponent.PlaceCommand();
                }
            }
        }

        public override void OnCausedDamage(LogicGameObject gameObject, int damage)
        {
            if (gameObject != this && damage >= 1)
            {
                this.m_value460 += damage;
            }
        }

        public void SetNoClipping(int time)
        {
            LogicCombatComponent combatComponent = this.GetCombatComponent();

            if (this.m_noClipping == 0 && combatComponent != null && combatComponent.GetTarget(0) != null)
            {
                if (!combatComponent.GetAttackFinished() && combatComponent.GetAttackCooldownOverride(0) < 1 || combatComponent.GetWaitIdleTime() > 0 ||
                    combatComponent.GetTarget(0).IsWall())
                {
                    combatComponent.ForceNewTarget(LogicDataTables.GetGlobals().GetForceNewTargetJumpMaxNoise(), false);
                }
            }

            this.m_noClipping = LogicMath.Max(this.m_noClipping, time);

            if (time >= 1)
            {
                this.GetMovementComponent().SetValue410(true);
            }
        }

        public LogicSpell CastSpell(LogicSpellData spellData, int upgLevel)
        {
            if (spellData == null)
            {
                Debugger.Warning("Trying to cast spell on character, but no spell was specified!");
                return null;
            }

            LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(spellData, this.m_level, this.m_villageType, this.m_stage);

            spell.SetUpgradeLevel(LogicMath.Clamp(upgLevel, 0, spellData.GetUpgradeLevelCount() - 1));
            spell.SetInitialPosition(this.GetX(), this.GetY());
            spell.SetDirection(this.GetDirection());
            spell.SetTeam(this.GetHitpointComponent().GetTeam());

            if (this.m_isClonedUnit)
            {
                spell.SetValue396(LogicMath.Max(this.m_duplicateLifeTime, 0));
            }

            this.GetGameObjectManager().AddGameObject(spell, -1);

            return spell;
        }

        public LogicSpell CastAura(LogicSpellData spellData, int upgLevel)
        {
            if (spellData == null)
            {
                Debugger.Warning("Trying to cast aura spell on character, but no aura spell was specified!");
                return null;
            }

            LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(spellData, this.m_level, this.m_villageType, this.m_stage);

            spell.SetUpgradeLevel(upgLevel);
            spell.SetInitialPosition(this.GetX(), this.GetY());
            spell.AllowDestruction(false);
            spell.SetTeam(this.GetHitpointComponent().GetTeam());
            spell.SetValue440(this);

            this.GetGameObjectManager().AddGameObject(spell, -1);
            this.m_value408.Add(spell);

            return spell;
        }

        public void RemoveAura(LogicSpell spell)
        {
            int idx = this.m_value408.IndexOf(spell);

            if (idx != -1)
            {
                this.GetGameObjectManager().RemoveGameObject(spell);
                this.m_value408.Remove(idx);
            }
        }

        public bool CarriesOverToNextStage()
        {
            LogicHitpointComponent hitpointComponent = this.GetHitpointComponent();

            return !this.m_isClonedUnit && this.GetCharacterData().GetCarryOverToNextStage() && hitpointComponent != null && hitpointComponent.GetHitpoints() >= 1 &&
                   hitpointComponent.GetTeam() == 0;
        }

        public void SetRecalled()
        {
            LogicMovementComponent movementComponent = this.GetMovementComponent();

            if (movementComponent != null)
            {
                movementComponent.Stop();
                movementComponent.GetMovementSystem().ClearPushBack();
            }

            LogicCombatComponent combatComponent = this.GetCombatComponent();

            combatComponent.StopAttackEffect();
            combatComponent.SetUntargettable(54000);
            combatComponent.SetTotalTargets(0);

            this.m_spawnDelay = 3600000;
            this.m_hasSpawnDelay = true;
            this.m_recalled = true;

            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null)
            {
                specialAbilityComponent.SubTick();
            }
        }

        public void DeployRecalled(int spawnDelay)
        {
            LogicCharacterData data = this.GetCharacterData();
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            specialAbilityComponent?.HandleRecallActivationEffect(true);
            this.m_listener.OnRecallDeploy();

            int untargettableTime = 0;

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(51) || data.IsUnderground() ||
                data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG)
            {
                untargettableTime = 3600000;
            }

            this.GetCombatComponent().SetValue836(0);
            this.GetCombatComponent().SetUntargettable(untargettableTime);

            this.SetSpawnDelay(spawnDelay);
            this.m_value394 = true;
            this.m_value396 = 0;
        }

        public void OnStageCompleted()
        {
            if (this.IsHero())
            {
                LogicTriggerHeroAbility.TryUseHeroAbility(this, this.m_level);
            }

            if (!this.m_recalled || this.m_value394)
            {
                if (this.CarriesOverToNextStage())
                {
                    LogicMovementComponent movementComponent = this.GetMovementComponent();
                    LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

                    if (movementComponent != null && movementComponent.GetMovementSystem().GetValue136() <= 0 && specialAbilityComponent != null &&
                        !specialAbilityComponent.AreAllSpecialAbilitiesInCooldown())
                    {
                        this.ActivateSpecialAbility(true, false);
                        this.m_value396 = 1000;
                    }
                    else
                    {
                        this.m_value396 = 200 * (this.m_globalId % 4) + 200;
                    }

                    LogicCombatComponent combatComponent = this.GetCombatComponent();

                    combatComponent.StopAttack();
                    combatComponent.ClearTarget();
                    combatComponent.SetWaitIdleTime(100000);
                }
                else if (this.IsAlive() && this.GetHitpointComponent().GetTeam() == 1)
                {
                    this.GetHitpointComponent().ForceKill();
                }
            }
        }

        public bool IsWaitingToSpawnUnits()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();
            return specialAbilityComponent != null && specialAbilityComponent.IsWaitingToSpawnUnits();
        }

        public bool IsConsideredAttackingUnit()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.GetSpecialAbilityComponent();

            bool consideredAttackingUnit = false;

            if (this.IsSiegeMachine())
            {
                LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar());

                consideredAttackingUnit = trainerAvatar != null
                    ? trainerAvatar.GetFixedArmyHasAllianceTroops()
                    : this.m_level.GetPlayerAvatar().GetAllianceCastleUsedCapacity() > 0;
            }

            if (this.GetCharacterData().IsConsideredAttackingUnit(this.m_upgradeLevel, false))
            {
                consideredAttackingUnit = true;
            }

            return consideredAttackingUnit || specialAbilityComponent != null && specialAbilityComponent.HasUnusedOrActiveAttackingAbility();
        }

        public bool GetWaitDieDamage()
        {
            return this.GetWaitingForDieDamage();
        }
    }
}
