namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Listener;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicHitpointComponent : LogicComponent
    {
        private int m_team;
        private int m_originalHp;
        private int m_maxHp;
        private int m_hp;
        private int m_maxRegenerationTime;
        private int m_regenTime;
        private int m_lastDamageTime;

        private bool m_regenerationEnabled;
        private bool m_value49;

        private int m_extraHpTime; // 52
        private int m_value56;
        private int m_value60;
        private int m_value64;
        private int m_value68;

        private LogicEffectData m_dieEffect;
        private LogicEffectData m_dieEffect2;

        private int m_damagePermilCount; // 88
        private int m_poisonTime; // 92
        private int m_poisonInitTime; // 96
        private int m_poisonDamage; // 100

        private readonly LogicStatusEffectTimer m_shield; // 104

        private int m_immortality; // 152

        private readonly int[] m_healingTime; // 156
        private readonly int[] m_healingId; // 188
        private readonly int[] m_healingAmount; // 220

        private int m_value252;
        private int m_value256;
        private int m_value260;
        private int m_value264;
        private int m_value268;
        private int m_value272;
        private int m_value276;
        private int m_value280;
        private int m_value284;

        private LogicArrayList<LogicCombatComponent> m_hitByCharacterListeners; // 288

        public LogicHitpointComponent(LogicGameObject gameObject, int hp, int team) : base(gameObject)
        {
            this.m_shield = new LogicStatusEffectTimer();

            this.m_healingTime = new int[8];
            this.m_healingId = new int[8];
            this.m_healingAmount = new int[8];

            this.m_lastDamageTime = 60;
            this.m_value260 = -1;

            this.m_maxHp = 100 * hp;
            this.m_hp = 100 * hp;
            this.m_team = team;
            this.m_originalHp = 100 * hp;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_hitByCharacterListeners = null;
            this.m_regenerationEnabled = false;
            this.m_team = 0;
            this.m_originalHp = 0;
            this.m_maxHp = 0;
            this.m_hp = 0;
            this.m_maxRegenerationTime = 0;
            this.m_regenTime = 0;
            this.m_lastDamageTime = 60;
            this.m_dieEffect = null;
            this.m_dieEffect2 = null;
            this.m_extraHpTime = 0;
            this.m_value56 = 0;
            this.m_value60 = 0;
            this.m_value64 = 0;
            this.m_value68 = 0;
            this.m_damagePermilCount = 0;
            this.m_poisonTime = 0;
            this.m_poisonInitTime = 0;
            this.m_poisonDamage = 0;
            this.m_immortality = 0;
            this.m_value49 = false;

            for (int i = 0; i < 8; i++)
            {
                this.m_healingTime[i] = 0;
                this.m_healingId[i] = 0;
                this.m_healingAmount[i] = 0;
            }

            this.m_value252 = 0;
            this.m_value256 = 0;
            this.m_value260 = -1;
            this.m_value264 = 0;
            this.m_value268 = 0;
            this.m_value272 = 0;
            this.m_value276 = 0;
            this.m_value280 = 0;
            this.m_value284 = 0;
        }

        public bool GetValue49()
        {
            return this.m_value49;
        }

        public int GetImmortality()
        {
            return this.m_immortality;
        }

        /// <summary>All the hitpoints that the object has lost.</summary>
        public int GetValue252()
        {
            return this.m_value252;
        }

        /// <summary>The units that came out of the object because of the damage it took.</summary>
        public int GetValue256()
        {
            return this.m_value256;
        }

        /// <summary>The hits that the object has received.</summary>
        public int GetValue268()
        {
            return this.m_value268;
        }

        public int GetValue272()
        {
            return this.m_value272;
        }

        /// <summary>For so many ticks nothing heals the object.</summary>
        public void SetValue276(int value)
        {
            this.m_value276 = value;
        }

        public int GetValue280()
        {
            return this.m_value280;
        }

        /// <summary>For so many ticks the object has just been hit by something that it is immune to.</summary>
        public void SetValue280(int value)
        {
            this.m_value280 = value;
        }

        public void SetMaxRegenerationTime(int time)
        {
            this.m_maxRegenerationTime = time;
        }

        public void EnableRegeneration(bool state)
        {
            this.m_regenerationEnabled = state;
        }

        public void StartDegeneration(int ms)
        {
            this.m_value272 = this.m_hp / LogicMath.Max(ms / 64, 1);
        }

        public int GetShieldTime()
        {
            return this.m_shield.GetTotalDuration();
        }

        public void SetShield(int ms, int percent)
        {
            this.m_shield.Add(percent, ms / 64, 0);
        }

        public void ForceKill()
        {
            this.m_shield.Clear();

            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();

            if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
            {
                combatComponent.SetUntargettable(0);
            }

            this.CauseDamage(this.m_maxHp, 0, null);
        }

        public void CauseDamage(int damage, int gameObjectId, LogicGameObject gameObject)
        {
            LogicLevel level = this.m_parent.GetLevel();

            if (!level.IsInCombatState() || damage < 0 && this.m_hp == 0)
            {
                return;
            }

            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();

            if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
            {
                damage = LogicMath.Min(damage, 0);
            }

            if (level.GetValue923())
            {
                damage = 0;
            }

            if (damage > 0 && this.HasShield() && this.GetShieldPercent() > 99)
            {
                return;
            }

            if (this.m_value49)
            {
                return;
            }

            LogicCharacter character = null;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                character = (LogicCharacter) this.m_parent;

                if (character.GetSpawnDelay() > 0)
                {
                    return;
                }
            }

            if (gameObjectId > 0 && damage < 0)
            {
                int healerIdx = -1;
                int freeIdx = -1;
                int weakerIdx = -1;

                for (int i = 0; i < 8; i++)
                {
                    if (this.m_healingId[i] == gameObjectId)
                    {
                        this.m_healingAmount[i] = damage;
                        healerIdx = i;
                    }
                    else if (freeIdx == -1 && this.m_healingTime[i] == 0)
                    {
                        freeIdx = i;
                    }
                    else if (weakerIdx == -1 && this.m_healingAmount[i] > damage)
                    {
                        weakerIdx = i;
                    }
                }

                if (healerIdx != -1)
                {
                    freeIdx = -1;

                    if (healerIdx < weakerIdx)
                    {
                        weakerIdx = -1;
                    }
                }
                else if (freeIdx != -1 && freeIdx < weakerIdx)
                {
                    weakerIdx = -1;
                }

                int stackIdx;

                if (weakerIdx != -1)
                {
                    for (int i = healerIdx != -1 ? healerIdx : 7; i > weakerIdx; i--)
                    {
                        this.m_healingTime[i] = this.m_healingTime[i - 1];
                        this.m_healingId[i] = this.m_healingId[i - 1];
                        this.m_healingAmount[i] = this.m_healingAmount[i - 1];
                    }

                    stackIdx = weakerIdx;
                }
                else
                {
                    stackIdx = healerIdx != -1 ? healerIdx : freeIdx;
                }

                if (stackIdx != -1)
                {
                    this.m_healingTime[stackIdx] = 1500;
                    this.m_healingId[stackIdx] = gameObjectId;
                    this.m_healingAmount[stackIdx] = damage;
                }
                else
                {
                    stackIdx = 8;
                }

                damage = LogicDataTables.GetGlobals().GetHealStackPercent(stackIdx) * damage / 100;
            }
            else
            {
                if (damage > 0 && this.HasShield())
                {
                    damage = (100 - LogicMath.Clamp(this.GetShieldPercent(), 0, 100)) * damage / 100;
                }

                if (gameObject != null && gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
                {
                    int trapShieldPercent = this.GetTrapShieldPercent();

                    if (trapShieldPercent >= 1)
                    {
                        damage = LogicMath.Max(100 - trapShieldPercent, 0) * damage / 100;
                    }
                }
            }

            if (character != null)
            {
                LogicSpecialAbilityComponent specialAbilityComponent = character.GetSpecialAbilityComponent();

                if (specialAbilityComponent != null)
                {
                    if (damage >= 1 && specialAbilityComponent.HasOverrideActive(45))
                    {
                        damage = LogicMath.Max(specialAbilityComponent.GetExtraDamageTaken() + damage, 0);
                    }

                    if (damage >= this.m_hp)
                    {
                        LogicAvatar visitorAvatar = level.GetVisitorAvatar();

                        if (visitorAvatar != null &&
                            (visitorAvatar.IsTriggerHeroAbilityOnDeathEnabled() || !character.IsHero() && level.GetVillageType() != 1) &&
                            this.m_team == 0 &&
                            specialAbilityComponent.ProcessSimulatePlayerInputOnDeathEvent() &&
                            (character.HealOnAbilityActivation() || specialAbilityComponent.HasHealOrShieldInActivation()))
                        {
                            damage = LogicMath.Min(damage, this.m_hp - 1);
                        }
                    }

                    if (damage >= 1 && this.m_team == 0)
                    {
                        specialAbilityComponent.ProcessDamageTaken(damage);
                    }
                }
            }

            int maxHp = this.m_maxHp;
            int prevAccurateHp = this.m_hp;
            int prevHp = (prevAccurateHp + 99) / 100;

            this.m_hp = LogicMath.Clamp(prevAccurateHp - damage, 0, maxHp);

            int hp = (this.m_hp + 99) / 100;

            if (prevHp > hp)
            {
                if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    ((LogicCharacter) this.m_parent).ResourcesStolen(prevHp - hp, prevHp);
                }
                else if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    if (!((LogicBuilding) this.m_parent).GetBuildingData().IsLootOnDestruction() || prevAccurateHp >= 1 && this.m_hp == 0)
                    {
                        LogicResourceStorageComponent resourceStorageComponent =
                            (LogicResourceStorageComponent) this.m_parent.GetComponent(LogicComponentType.RESOURCE_STORAGE);
                        LogicResourceProductionComponent resourceProductionComponent = this.m_parent.GetResourceProductionComponent();
                        LogicWarResourceStorageComponent warResourceStorageComponent =
                            (LogicWarResourceStorageComponent) this.m_parent.GetComponent(LogicComponentType.WAR_RESOURCE_STORAGE);
                        LogicSpecialAbilityComponent attackerSpecialAbilityComponent = gameObject?.GetSpecialAbilityComponent();

                        int lootIncreasePercentage = attackerSpecialAbilityComponent != null ? attackerSpecialAbilityComponent.GetLootIncreasePercentage() : 0;

                        if (resourceStorageComponent != null)
                        {
                            resourceStorageComponent.ResourcesStolen(prevHp - hp, prevHp, lootIncreasePercentage);
                        }

                        if (resourceProductionComponent != null)
                        {
                            resourceProductionComponent.ResourcesStolen(prevHp - hp, prevHp, lootIncreasePercentage);
                        }

                        if (warResourceStorageComponent != null)
                        {
                            warResourceStorageComponent.ResourcesStolen(prevHp - hp, prevHp, lootIncreasePercentage);
                        }

                        LogicProgressTrackEventUtil.StealLoot(this.m_parent, this.m_hp, maxHp);
                    }
                }

                this.m_lastDamageTime = 0;
            }

            this.UpdateHeroHealthToAvatar(hp);

            if (damage >= 1)
            {
                LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

                if (movementComponent != null)
                {
                    movementComponent.TookDamage();
                }

                LogicGameObjectListener listener = this.m_parent.GetListener();

                if (listener != null)
                {
                    listener.Damaged();
                }

                this.m_value252 += damage;
                this.m_value268 += 1;

                this.CheckSpawnsFromDamage();

                if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
                {
                    LogicWeaponComponent weaponComponent = this.m_parent.GetWeaponComponent();

                    if (weaponComponent != null)
                    {
                        LogicWeaponComponentData weaponComponentData = weaponComponent.GetWeaponComponentData();
                        int damageToTriggerSpell = weaponComponentData.GetDamageToTriggerSpell();

                        if (damageToTriggerSpell >= 1 && this.m_value252 - this.m_value284 * damageToTriggerSpell >= damageToTriggerSpell &&
                            this.m_value284 < weaponComponentData.GetSpellOnDamageCount())
                        {
                            ((LogicBuilding) this.m_parent).CastSpellOnDamageEvent();
                            this.m_value284 += 1;
                        }
                    }
                }

                if (gameObject != null && this.m_hitByCharacterListeners != null && gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    for (int i = 0, size = this.m_hitByCharacterListeners.Size(); i < size; i++)
                    {
                        this.m_hitByCharacterListeners[i].HitTrigger(gameObject);
                    }
                }
            }

            if (prevAccurateHp >= 1 && this.m_hp == 0)
            {
                if (this.m_immortality < 1)
                {
                    this.ProcessDeath();
                }
                else
                {
                    this.m_hp = 1;
                    this.m_value49 = true;
                }
            }

            if (gameObject != null)
            {
                gameObject.OnCausedDamage(this.m_parent, damage);
            }
        }

        public bool HasShield()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(26) && specialAbilityComponent.GetShieldPercent() > 0)
            {
                return true;
            }

            return this.m_shield.GetStrength() > 0;
        }

        public int GetShieldPercent()
        {
            int percent = this.m_shield.GetStrength();

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(26))
            {
                return LogicMath.Max(percent, specialAbilityComponent.GetShieldPercent());
            }

            return percent;
        }

        public int GetTrapShieldPercent()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(27))
            {
                return specialAbilityComponent.GetTrapShieldPercent();
            }

            return 0;
        }

        public void UpdateHeroHealthToAvatar(int hitpoint)
        {
            LogicAvatar avatar;

            if (this.m_team == 1)
            {
                if (LogicDataTables.GetGlobals().HeroDefenceAutoHeal())
                {
                    return;
                }

                avatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
            }
            else
            {
                avatar = this.m_parent.GetLevel().GetVisitorAvatar();
            }

            LogicHeroData data;
            int upgLevel;

            if (this.m_parent.IsHero())
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                if (LogicNpcAvatar.GetTrainerAvatar(this.m_parent.GetLevel().GetHomeOwnerAvatar()) != null || character.GetIsClonedUnit())
                {
                    return;
                }

                data = (LogicHeroData) character.GetCharacterData();
                upgLevel = character.GetUpgradeLevel();
            }
            else
            {
                if (this.m_parent.GetGameObjectType() != LogicGameObjectType.BUILDING)
                {
                    return;
                }

                LogicBuilding building = (LogicBuilding) this.m_parent;
                LogicHeroBaseComponent heroBaseComponent = building.GetHeroBaseComponent();

                if (heroBaseComponent == null || !building.GetBuildingData().GetShareHeroCombatData())
                {
                    return;
                }

                LogicCombatComponent combatComponent = building.GetCombatComponent();

                if (combatComponent == null || !combatComponent.IsEnabled())
                {
                    return;
                }

                data = heroBaseComponent.GetHeroData();
                upgLevel = avatar.GetUnitUpgradeLevel(data);
            }

            if (data == null)
            {
                return;
            }

            LogicLevel level = avatar.GetLevel();

            if (hitpoint < 1 || level.GetVillageType() != 1)
            {
                bool armyLoadoutsEnabled = level.GetVillageType() != 1 && level.GetLiveGlobalManager().IsArmyLoadoutsEnabled();
                int secs = LogicMath.Max(LogicMath.Min(data.GetSecondsToFullHealth(hitpoint, upgLevel, armyLoadoutsEnabled),
                                                       data.GetFullRegenerationTimeSec(upgLevel)), 0);

                avatar.SetHeroRegenerationSecondsLeft(data, secs, true);
                avatar.GetChangeListener().CommodityCountChanged(0, data, secs);
            }
        }

        public void CheckSpawnsFromDamage()
        {
            if (this.m_parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
            {
                return;
            }

            LogicCharacter character = (LogicCharacter) this.m_parent;
            LogicCharacterData data = character.GetCharacterData();

            int spawnWhenDamaged = data.GetSpawnWhenDamaged();
            int spawnCount = data.GetValue1028();

            if (spawnWhenDamaged >= 1 && spawnCount >= 1)
            {
                int spawnedDamage = this.m_value256 / spawnCount * spawnWhenDamaged;

                if (this.m_value252 - spawnedDamage >= spawnWhenDamaged &&
                    this.m_value256 + spawnCount <= data.GetSecondaryTroopCount(character.GetUpgradeLevel()))
                {
                    int count = (this.m_value252 - spawnedDamage) / spawnWhenDamaged * spawnCount;

                    SpawnEventParams spawnEventParams = new SpawnEventParams(null, count, 0);
                    spawnEventParams.SetPosition(character.GetMidX(), character.GetMidY());
                    character.SpawnEvent(spawnEventParams);

                    this.m_value256 += count;

                    if (this.m_parent.GetListener() != null && data.GetSpawnWhenDamagedEffect() != null)
                    {
                        this.m_parent.GetListener().PlayEffect(data.GetSpawnWhenDamagedEffect());
                    }
                }
            }
        }

        public void ProcessDeath()
        {
            this.m_parent.DeathEvent();
            this.m_parent.GetLevel().UpdateBattleStatus();

            this.m_parent.GetListener().PlayEffect(this.m_dieEffect);
            this.m_parent.GetListener().PlayEffect(this.m_dieEffect2);

            if (this.m_parent.IsWall())
            {
                this.WallRemoved();
            }
        }

        public void WallRemoved()
        {
            LogicArrayList<LogicComponent> components = this.m_parent.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicCombatComponent combatComponent = components[i].GetParent().GetCombatComponent();

                if (combatComponent == null)
                {
                    continue;
                }

                LogicGameObject target = combatComponent.GetTarget(0);

                if (target == null || !target.IsWall())
                {
                    continue;
                }

                if (target.IsAlive())
                {
                    combatComponent.ForceNewTarget(-1, (combatComponent.GetAttackFinished() || combatComponent.GetAttackCooldownOverride(0) >= 1) &&
                                                       combatComponent.GetWaitIdleTime() < 1);
                }
                else if (LogicDataTables.GetGlobals().RetargetAfterDestroyingWall() || combatComponent.GetValue706())
                {
                    combatComponent.ForceNewTarget(-1, false);
                }
            }
        }

        public void CauseEarthquakeDamage(int damage)
        {
            this.CauseDamage(damage, 0, null);
            this.m_damagePermilCount += 1;
        }

        public int GetDamagePermilCount()
        {
            return this.m_damagePermilCount;
        }

        public void SetMaxHitpoints(int hp)
        {
            this.m_maxHp = 100 * hp;

            LogicBattleModifierData battleModifierData = this.m_parent.GetLevel().GetGameMode().GetBattleModifierData();

            if (battleModifierData != null)
            {
                this.m_maxHp = battleModifierData.ApplyHitPoints(this.m_parent, this.m_maxHp);
            }

            this.m_originalHp = this.m_maxHp;
            this.m_hp = LogicMath.Clamp(this.m_hp, 0, this.m_maxHp);

            if (this.m_hp >= 1)
            {
                int originalHp = this.GetOriginalMaxHitpoints();
                int extraHp = LogicMath.Max(this.m_value56 * originalHp / 1000, this.m_value68);

                if (this.m_value64 != 0)
                {
                    extraHp = LogicMath.Clamp(this.m_value56 * originalHp / 1000, this.m_value68, this.m_value64);
                }

                this.m_hp = LogicMath.Max((int) (1000L * this.m_hp / this.m_maxHp * (extraHp + originalHp)) / 1000, 1);
                this.m_maxHp = extraHp + originalHp;
                this.m_value60 = extraHp;
            }
        }

        public void SetHitpoints(int hp)
        {
            LogicBattleModifierData battleModifierData = this.m_parent.GetLevel().GetGameMode().GetBattleModifierData();

            if (battleModifierData != null)
            {
                hp = battleModifierData.ApplyHitPoints(this.m_parent, hp);
            }

            this.m_hp = LogicMath.Clamp(100 * hp, 0, this.m_maxHp);
        }

        public void AddHitpoints(int hp)
        {
            this.m_hp = LogicMath.Clamp(this.m_hp + 100 * hp, 0, this.m_maxHp);
        }

        public bool IsEnemy(LogicGameObject gameObject)
        {
            LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

            if (hitpointComponent != null && hitpointComponent.GetTeam() != this.m_team)
            {
                return this.m_hp > 0;
            }

            return false;
        }

        public bool IsEnemyForTeam(int team)
        {
            return this.m_team != team && this.m_hp > 0;
        }

        public override void Tick()
        {
            if (this.m_value276 > 0)
            {
                this.m_value276 -= 1;
            }

            if (this.m_value280 > 0)
            {
                this.m_value280 -= 1;
            }

            if (this.m_regenerationEnabled && this.m_hp < this.m_maxHp)
            {
                int rebuildEffectHp = this.m_maxHp / 5;
                int prevHp = this.m_hp;

                LogicGameObjectListener listener = this.m_parent.GetListener();

                if (this.m_maxRegenerationTime <= 0)
                {
                    this.m_hp = this.m_maxHp;
                    this.m_regenTime = 0;
                }
                else
                {
                    int regenTime = this.m_regenTime + 64;
                    int hitpointTime = LogicMath.Max(1000 * this.m_maxRegenerationTime / (this.m_maxHp / 100), 1);

                    this.m_hp += 100 * (regenTime / hitpointTime);

                    if (this.m_hp >= this.m_maxHp)
                    {
                        this.m_hp = this.m_maxHp;
                        this.m_regenTime = 0;

                        if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
                        {
                            ((LogicBuilding) this.m_parent).FinishedRegenerating();
                        }

                        if (listener != null)
                        {
                            listener.RefreshState();
                        }
                    }
                    else
                    {
                        this.m_regenTime = regenTime % hitpointTime;
                    }
                }

                if (prevHp < rebuildEffectHp && this.m_hp >= rebuildEffectHp && listener != null)
                {
                    listener.RefreshState();
                    listener.RandomizeStartingFrame();
                }
            }

            if (this.m_extraHpTime >= 1)
            {
                this.m_extraHpTime -= 64;

                if (this.m_extraHpTime <= 0)
                {
                    this.m_extraHpTime = 0;

                    if (this.m_hp >= 1)
                    {
                        int originalHp = this.GetOriginalMaxHitpoints();

                        this.m_hp = LogicMath.Max((int) (1000L * this.m_hp / this.m_maxHp * originalHp) / 1000, 1);
                        this.m_maxHp = originalHp;
                        this.m_value56 = 0;
                        this.m_value60 = 0;
                        this.m_value64 = 0;
                        this.m_value68 = 0;
                    }
                }
            }

            if (this.m_poisonInitTime > 0)
            {
                this.m_poisonInitTime = LogicMath.Max(this.m_poisonInitTime, 64) - 64;
            }
            else if (this.m_poisonTime >= 1)
            {
                this.m_poisonTime -= 10;

                if (this.m_poisonTime <= 0)
                {
                    this.ClearPoison();
                }
            }

            if (this.m_poisonTime >= 1)
            {
                this.CauseDamage(64 * (int) ((long) this.m_poisonDamage * this.m_poisonTime / 1000) / 1000, 0, null);
            }

            this.m_shield.Tick();

            LogicCharacter character = this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? (LogicCharacter) this.m_parent : null;

            if (this.m_immortality >= 1 && (character == null || !character.GetRecalled() || character.GetValue394()))
            {
                this.m_immortality -= 64;

                if (this.m_immortality <= 0 && this.m_value49)
                {
                    this.m_hp = 0;
                    this.ProcessDeath();
                    this.m_value49 = false;
                }
            }

            for (int i = 0; i < 8; i++)
            {
                if (this.m_healingTime[i] >= 1)
                {
                    this.m_healingTime[i] -= 64;

                    if (this.m_healingTime[i] <= 0)
                    {
                        for (int j = i; j < 7; j++)
                        {
                            this.m_healingTime[j] = this.m_healingTime[j + 1];
                            this.m_healingId[j] = this.m_healingId[j + 1];
                            this.m_healingAmount[j] = this.m_healingAmount[j + 1];
                        }

                        this.m_healingTime[7] = 0;
                        this.m_healingId[7] = 0;
                        this.m_healingAmount[7] = 0;
                    }
                }
            }

            this.m_lastDamageTime += 1;

            if (this.m_value264 >= 1)
            {
                this.m_value264 -= 64;

                if (this.m_value264 <= 0)
                {
                    this.m_value264 = 0;

                    if (this.m_value260 != -1 && this.m_value260 != this.m_team)
                    {
                        this.SetTeam(this.m_value260);
                        this.m_value260 = -1;
                    }
                }
            }

            if (this.m_value272 >= 1 && (character == null || !character.GetRecalled() || character.GetValue394()))
            {
                if (this.m_hp >= 1)
                {
                    int damage = LogicMath.Min(this.m_value272, this.m_hp);

                    this.m_hp -= damage;
                    this.m_value252 += damage;

                    this.CheckSpawnsFromDamage();

                    if (this.m_hp != 0)
                    {
                        return;
                    }

                    this.ProcessDeath();
                }

                this.m_value272 = 0;
            }
        }

        public int GetTeam()
        {
            return this.m_team;
        }

        public void SetTeam(int team)
        {
            this.m_team = team;

            if (team != 0 && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;
                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (combatComponent != null && character.GetCharacterData().IsUnderground())
                {
                    combatComponent.SetUntargettable(0);

                    LogicMovementComponent movementComponent = character.GetMovementComponent();

                    if (movementComponent != null)
                    {
                        movementComponent.SetUnderground(false);
                    }
                }

                LogicBunkerComponent bunkerComponent = character.GetBunkerComponent();

                if (bunkerComponent != null)
                {
                    bunkerComponent.SetTeam(team);
                }
            }
        }

        /// <summary>The object fights for another team until the time is over.</summary>
        public void ChangeTeam(int team, int ms)
        {
            this.m_value264 = ms;

            if (this.m_team != team)
            {
                if (this.m_value260 == -1)
                {
                    this.m_value260 = this.m_team;
                }

                this.SetTeam(team);
            }
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            if (this.m_hp < this.m_maxHp)
            {
                jsonObject.Put("hp", new LogicJSONNumber(this.m_hp));
                jsonObject.Put("reg", new LogicJSONBoolean(this.m_regenerationEnabled));
            }
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            if (saveState && this.m_hp < this.m_maxHp)
            {
                jsonObject.Put("hp", new LogicJSONNumber(this.m_hp));
            }
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.m_hp = loadState ? LogicMath.Clamp(LogicJSONHelper.GetInt(jsonObject, "hp", this.m_maxHp), 0, this.m_maxHp) : this.m_maxHp;
            this.m_regenerationEnabled = false;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONNumber hpNumber = jsonObject.GetJSONNumber("hp");
            int state = this.m_parent.GetLevel().GetState();

            this.m_hp = hpNumber != null && state != 2 ? LogicMath.Clamp(hpNumber.GetIntValue(), 0, this.m_maxHp) : this.m_maxHp;

            LogicJSONBoolean regenBoolean = jsonObject.GetJSONBoolean("reg");

            this.m_regenerationEnabled = regenBoolean != null && state != 2 && regenBoolean.IsTrue();
        }

        public override void FastForwardTime(int time)
        {
            if (this.m_regenerationEnabled)
            {
                this.m_regenTime += 64;

                if (this.m_maxRegenerationTime <= time)
                {
                    this.m_hp = this.m_maxHp;
                }
                else
                {
                    this.m_hp = LogicMath.Min(this.m_hp + this.m_maxHp * time / this.m_maxRegenerationTime, this.m_maxHp);
                }
            }
        }

        public void SetDieEffect(LogicEffectData dieEffect, LogicEffectData dieEffect2)
        {
            this.m_dieEffect = dieEffect;
            this.m_dieEffect2 = dieEffect2;
        }

        public bool IsDamagedRecently(int ticks)
        {
            return this.m_lastDamageTime < ticks;
        }

        public int GetOriginalMaxHitpoints()
        {
            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();

            if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(53))
            {
                return specialAbilityComponent.GetHealthOverride(0);
            }

            return this.m_originalHp;
        }

        /// <summary>Raises the maximum by a part of the original one, within the limits. The object keeps the share of hitpoints that it has.</summary>
        public void ScaleMaxHealth(int permil, int minHp, int maxHp, int ms)
        {
            if (this.m_hp >= 1)
            {
                int originalHp = this.GetOriginalMaxHitpoints();
                int extraHp = LogicMath.Max(originalHp * permil / 1000, minHp);

                if (maxHp != 0)
                {
                    extraHp = LogicMath.Clamp(originalHp * permil / 1000, minHp, maxHp);
                }

                if (extraHp == this.m_value60)
                {
                    this.m_extraHpTime = LogicMath.Max(ms, this.m_extraHpTime);
                }
                else if (extraHp > this.m_value60)
                {
                    this.m_hp = LogicMath.Max((int) (1000L * this.m_hp / this.m_maxHp * (extraHp + originalHp)) / 1000, 1);
                    this.m_maxHp = extraHp + originalHp;
                    this.m_extraHpTime = ms;
                    this.m_value56 = permil;
                    this.m_value60 = extraHp;
                    this.m_value64 = maxHp;
                    this.m_value68 = minHp;
                }
            }
        }

        /// <summary>An ability that brings its own hitpoints went on or off. The object keeps the share of hitpoints that it has.</summary>
        public void ToggleHealthOverride()
        {
            if (this.m_hp >= 1)
            {
                int originalHp = this.GetOriginalMaxHitpoints();
                int prevExtraHp = this.m_value60;
                int extraHp = prevExtraHp != 0 ? prevExtraHp : LogicMath.Max(this.m_value56 * originalHp / 1000, 0);

                this.m_hp = LogicMath.Max((int) (1000L * this.m_hp / this.m_maxHp * (extraHp + originalHp)) / 1000, 1);
                this.m_maxHp = extraHp + originalHp;
                this.m_value60 = extraHp;
                this.m_value64 = prevExtraHp;
                this.m_value68 = prevExtraHp;
            }
        }

        /// <summary>For so long the object does not die: it stays at its last hitpoint and dies when the time is over.</summary>
        public void SetImmortality(int ms)
        {
            if (!this.m_value49)
            {
                this.m_immortality = ms;
            }
        }

        public void ApplyPoison(int damage, bool increaseSlowly)
        {
            int time = 8;

            if (this.m_poisonTime >= 1000)
            {
                time = 0;
            }
            else if (this.m_poisonTime >= 320)
            {
                time = 136;
            }
            else if (this.m_poisonTime >= 80)
            {
                time = 24;
            }

            int poisonTime = this.m_poisonTime;

            if (this.m_poisonDamage == 0)
            {
                this.m_poisonDamage = damage;
            }
            else if (this.m_poisonDamage < damage)
            {
                poisonTime = this.m_poisonDamage * poisonTime / damage;
                this.m_poisonDamage = damage;
            }
            else if (this.m_poisonDamage > damage)
            {
                time = time * damage / this.m_poisonDamage;
            }

            this.m_poisonTime = increaseSlowly ? LogicMath.Min(poisonTime + time, 1000) : 1000;
            this.m_poisonInitTime = 640;
        }

        public int GetPoisonTimeRemaining()
        {
            return (this.m_poisonTime << 6) / 10 + this.m_poisonInitTime;
        }

        public void ClearPoison()
        {
            this.m_poisonTime = 0;
            this.m_poisonDamage = 0;
        }

        public bool IsImmuneToHealing()
        {
            if (this.m_value276 > 0)
            {
                return true;
            }

            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();

            return combatComponent != null && combatComponent.GetAttackerItemData() != null && combatComponent.GetAttackerItemData().GetImmuneToHealing();
        }

        public void SetHitByCharacterListener(LogicCombatComponent combatComponent)
        {
            if (this.m_hitByCharacterListeners == null)
            {
                this.m_hitByCharacterListeners = new LogicArrayList<LogicCombatComponent>();
            }

            this.m_hitByCharacterListeners.Add(combatComponent);
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.HITPOINT;
        }

        public int GetHitpoints()
        {
            return this.m_hp;
        }

        public int GetMaxHitpoints()
        {
            return this.m_maxHp;
        }
    }
}
