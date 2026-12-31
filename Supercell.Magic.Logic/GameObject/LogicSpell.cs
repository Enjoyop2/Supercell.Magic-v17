namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject.Listener;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSpell : LogicGameObject
    {
        private int m_upgradeLevel;
        private int m_radiusOverride;
        private int m_deployEffect2Cooldown;
        private int m_playEffectOffsetX;
        private int m_playEffectOffsetY;
        private int m_deployTime;
        private int m_chargingTime;
        private int m_hitTime;
        private int m_chargingCount;
        private int m_hitCount;
        private int m_team;
        private int m_duplicateHousingSpace;
        private int m_duplicateCharacterOffset;
        private int m_duplicateCharacterPositionOffset;
        private int m_duplicateCharacterUpgradeLevel;
        private int m_cloneStealthTime;

        private readonly LogicVector2 m_randomOffset;
        private LogicCharacterData m_duplicateCharacterData;
        private LogicArrayList<LogicCharacter> m_duplicateCharacters;
        private LogicArrayList<LogicCharacter> m_duplicableCharacters;
        private LogicArrayList<LogicCharacter> m_recalledUnits;

        private LogicGameObject m_caster;
        private LogicGameObject m_target;
        private LogicCharacterData m_spawnUnit;

        private int m_duplicateLifeTime;
        private int m_targetGameObjectId = -1;
        private int m_coneDirection;
        private int m_targetType;
        private int m_hitOffset;
        private int m_hitHeight;
        private int m_attacksSinceCast;
        private int m_totalDamageBoostPercent;
        private int m_deadGroundHousingPercent;
        private int m_usedGroundHousingPercent;
        private int m_deadAirHousingPercent;
        private int m_usedAirHousingPercent;
        private int m_spawnLevel;
        private int m_spawnCount;

        private bool m_hitsCompleted;
        private bool m_deployed;
        private bool m_preDeployEffectPlayed;
        private bool m_allowDestruction;
        private bool m_defensiveBuildingAreaEffect;
        private bool m_defensiveAreaEffectEnded;
        private bool m_previousAttackSpell;
        private bool m_firstHitDone;
        private bool m_allianceSpell;
        private bool m_chainedSpellPending;

        public LogicSpell(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.m_allowDestruction = true;
            this.m_randomOffset = new LogicVector2();
            this.m_playEffectOffsetX = 100;
            this.m_playEffectOffsetY = 100;
            this.m_duplicateHousingSpace = -1;
            this.m_duplicateLifeTime = -1;
            this.m_targetType = 2;
            this.m_spawnLevel = -1;
            this.m_chainedSpellPending = this.GetSpellData().GetChainSpell() != null;
        }

        public void SetDefensiveAreaEffectEnded(bool value)
        {
            this.m_defensiveAreaEffectEnded = value;
        }

        public int GetTargetGameObjectId() => this.m_targetGameObjectId;
        public void SetTargetGameObjectId(int value) => this.m_targetGameObjectId = value;

        public void SetAllianceSpell(bool value)
        {
            this.m_allianceSpell = value;
        }

        public void SetDuplicateLifeTime(int value)
        {
            this.m_duplicateLifeTime = value;
        }

        // 0 air, 1 ground, 2 both.
        public void SetTargetType(int value)
        {
            this.m_targetType = value;
        }

        internal void SetHitHeight(int height)
        {
            this.m_hitHeight = height;
        }

        public void SetHitOffset(int value)
        {
            this.m_hitOffset = value;
        }

        public void SetCaster(LogicGameObject gameObject)
        {
            if (this.GetSpellData().GetDoesNotAffectOwner())
            {
                this.m_caster = gameObject;
            }
        }

        public LogicGameObject GetTarget()
        {
            return this.m_target;
        }

        public void SetSpawnUnit(LogicCombatItemData data, int upgLevel, int count)
        {
            this.m_spawnUnit = (LogicCharacterData) data;
            this.m_spawnLevel = upgLevel;
            this.m_spawnCount = count;
        }

        public LogicSpellData GetSpellData()
        {
            return (LogicSpellData) this.m_data;
        }

        public override LogicGameObjectType GetGameObjectType()
        {
            return LogicGameObjectType.SPELL;
        }

        public void InitAsDefensiveAoe()
        {
            this.m_defensiveBuildingAreaEffect = true;
            this.m_defensiveAreaEffectEnded = false;
        }

        public int GetUpgradeLevel()
        {
            return this.m_upgradeLevel;
        }

        internal void SetRadius(int radius)
        {
            this.m_radiusOverride = radius;
            LogicSpellData data = this.GetSpellData();
            if (data.GetScaleDeployEffects())
                this.m_playEffectOffsetX = 100 * (radius > 0 ? radius : data.GetRadius(this.m_upgradeLevel)) / 512;
        }

        public void SetUpgradeLevel(int upgLevel)
        {
            this.m_upgradeLevel = upgLevel;

            LogicSpellData data = this.GetSpellData();

            if (data.GetScaleDeployEffects())
            {
                int numberOfHits = data.GetNumberOfHits(upgLevel);

                this.m_playEffectOffsetX = 100 * data.GetRadius(upgLevel) / 512;
                this.m_playEffectOffsetY = numberOfHits > 0 ? (data.GetHitTimeMS() + data.GetTimeBetweenHitsMS(upgLevel) * numberOfHits) / 10 : 100;
            }

            this.m_recalledUnits = data.GetRecallHousing(upgLevel) >= 1 ? new LogicArrayList<LogicCharacter>() : null;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_duplicableCharacters = null;
            this.m_duplicateCharacters = null;
            this.m_recalledUnits = null;
            this.m_duplicateCharacterData = null;
            this.m_caster = null;
            this.m_target = null;
            this.m_spawnUnit = null;
        }

        public override void Tick()
        {
            base.Tick();

            if (this.m_deployEffect2Cooldown > 0)
            {
                this.m_deployEffect2Cooldown -= 64;

                if (this.m_deployEffect2Cooldown <= 0)
                {
                    this.GetListener().PlayAttachedEffect(this.GetSpellData().GetDeployEffect2(this.m_upgradeLevel), this.m_playEffectOffsetX, this.m_playEffectOffsetY, 0);
                    this.m_deployEffect2Cooldown = 0;
                }
            }
        }

        public override void SubTick()
        {
            base.SubTick();

            LogicSpellData data = this.GetSpellData();

            if (this.m_previousAttackSpell)
            {
                this.m_previousAttackSpell = false;
                this.m_attacksSinceCast += 1;
            }

            if (!this.m_preDeployEffectPlayed)
            {
                int targetingRadius = data.GetTargetingRadius();

                if (targetingRadius >= 1)
                {
                    bool searchDead = data.GetResurrectHitpointPercentage(this.m_upgradeLevel) >= 1;
                    int ignoredTeam = data.GetBoostDefenders() ? 0 : 1;
                    int minDistance = targetingRadius * targetingRadius;

                    LogicGameObject closestTarget = searchDead ? this.GetSelectedTarget(ignoredTeam, targetingRadius) : null;
                    bool targetSelected = closestTarget != null;
                    LogicVector2 position = new LogicVector2();
                    LogicArrayList<LogicGameObject> gameObjects =
                        this.m_level.GetBattleGrid().GetCombatObjectsInRadius(this.GetX(), this.GetY(), targetingRadius, data.GetBoostDefenders(), true);

                    for (int i = 0; i < gameObjects.Size() && !targetSelected; i++)
                    {
                        LogicGameObject gameObject = gameObjects[i];
                        bool building = gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING;

                        if (!gameObject.IsHero() && !building)
                        {
                            continue;
                        }

                        LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                        if (hitpointComponent == null || hitpointComponent.GetTeam() == ignoredTeam || gameObject.IsAlive() == searchDead || !gameObject.IsValidTarget272())
                        {
                            continue;
                        }

                        LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

                        if (combatComponent == null || combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null || building && gameObject.IsHidden())
                        {
                            continue;
                        }

                        LogicGamePlayUtil.GetClosestPointInObject(this.GetX(), this.GetY(), gameObject, position);

                        int distanceX = position.m_x - this.GetX();
                        int distanceY = position.m_y - this.GetY();

                        int distance = distanceX * distanceX + distanceY * distanceY;

                        if (distance < minDistance)
                        {
                            minDistance = distance;
                            closestTarget = gameObject;
                        }
                    }

                    if (closestTarget != null)
                    {
                        this.m_target = closestTarget;

                        if (data.GetTargetedProjectile() != null)
                        {
                            LogicProjectile projectile =
                                (LogicProjectile) LogicGameObjectFactory.CreateGameObject(data.GetTargetedProjectile(), this.m_level, this.m_villageType, this.m_stage);

                            projectile.SetInitialPosition(this, this.GetX(), this.GetY());
                            projectile.SetTarget(closestTarget.GetMidX(), closestTarget.GetMidY(), 0, closestTarget, false);

                            this.m_level.GetGameObjectManager().AddGameObject(projectile, -1);
                        }

                        if (searchDead && closestTarget.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                        {
                            ((LogicCharacter) closestTarget).SetTargetedWhileDead(true);
                        }
                    }
                }

                this.GetListener().PlayAttachedEffect(data.GetPreDeployEffect(this.m_upgradeLevel), 0);
                this.m_preDeployEffectPlayed = true;
            }

            if (this.m_chainedSpellPending)
            {
                LogicSpellData chainSpell = data.GetChainSpell();

                if (chainSpell != null)
                {
                    LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(chainSpell, this.m_level, this.m_villageType, this.m_stage);

                    spell.SetInitialPosition(this.GetX(), this.GetY());
                    spell.SetTeam(this.m_team);
                    spell.SetUpgradeLevel(data.GetChainSpellLevel(this.m_upgradeLevel));

                    this.GetGameObjectManager().AddGameObject(spell, -1);
                    this.m_chainedSpellPending = false;
                }
            }

            if (++this.m_deployTime < data.GetDeployTimeMS() * 60 / 1000)
            {
                return;
            }

            if (!this.m_deployed)
            {
                if (this.m_target != null || data.GetTargetingRadius() < 1)
                {
                    LogicEffectData deployEffect = data.GetDeployEffect(this.m_upgradeLevel);

                    if (this.m_target != null)
                    {
                        this.SetPositionXY(this.m_target.GetMidX(), this.m_target.GetMidY(), this.m_stage);

                        if (data.GetTargetedAgainEffect() != null)
                        {
                            LogicCombatComponent combatComponent = this.m_target.GetCombatComponent();
                            int count = combatComponent.GetTargetedDeploymentCount();
                            combatComponent.SetTargetedDeploymentCount(count + 1);

                            if (count >= 1)
                            {
                                deployEffect = data.GetTargetedAgainEffect();
                            }
                        }
                    }
                    else if (this.m_team == 1 && data.GetEnemyDeployEffect(this.m_upgradeLevel) != null)
                    {
                        deployEffect = data.GetEnemyDeployEffect(this.m_upgradeLevel);
                    }

                    LogicGameObjectListener listener = (this.m_target ?? this).GetListener();
                    listener.PlayAttachedEffect(deployEffect, this.m_playEffectOffsetX, this.m_playEffectOffsetY, 0);
                    this.m_deployEffect2Cooldown = data.GetDeployEffect2Delay();

                    if (this.m_deployEffect2Cooldown <= 0)
                    {
                        listener.PlayAttachedEffect(data.GetDeployEffect2(this.m_upgradeLevel), this.m_playEffectOffsetX, this.m_playEffectOffsetY, 0);
                        this.m_deployEffect2Cooldown = 0;
                    }
                }

                this.m_deployed = true;
            }

            int numberOfHits = data.GetNumberOfHits(this.m_upgradeLevel);
            int timeBetweenHits = data.GetTimeBetweenHitsMS(this.m_upgradeLevel) * 60 / 1000;

            if (data.GetChargingEffect(this.m_upgradeLevel) != null)
            {
                if (++this.m_chargingTime >= data.GetChargingTimeMS() * 60 / 1000 + timeBetweenHits * this.m_chargingCount &&
                    (this.m_chargingCount < numberOfHits || numberOfHits <= 0))
                {
                    this.CalculateRandomOffset(this.m_chargingCount);
                    this.GetListener().PlayTargetedEffect(data.GetChargingEffect(this.m_upgradeLevel), this, this.m_randomOffset);

                    if (++this.m_chargingCount > 1024 && numberOfHits <= 0)
                    {
                        this.m_chargingTime -= timeBetweenHits * this.m_chargingCount;
                        this.m_chargingCount = 0;
                    }
                }
            }

            if (this.m_team == 1 && this.m_level.GetGameMode().GetNextStageDelayMillis() >= 0)
            {
                this.GetListener()?.FadeOutAllEffects(1000);

                if (!this.m_hitsCompleted)
                {
                    this.m_hitCount = numberOfHits;
                    this.m_hitsCompleted = true;
                    this.AddTombstones();
                }

                return;
            }

            if (++this.m_hitTime < data.GetHitTimeMS() * 60 / 1000 + timeBetweenHits * this.m_hitCount || this.m_hitCount >= numberOfHits && numberOfHits > 0)
            {
                return;
            }

            this.CalculateRandomOffset(this.m_hitCount);
            if (this.m_hitHeight != 0)
            {
                this.GetListener()?.PlayEffect(data.GetHitEffect(this.m_upgradeLevel), (this.m_randomOffset.m_x, this.m_randomOffset.m_y, this.m_hitHeight), 0);
            }
            else
            {
                LogicVector2 hitOffset = this.m_hitOffset != 0 ? new LogicVector2(this.m_hitOffset, this.m_hitOffset) : this.m_randomOffset;
                this.GetListener()?.PlayEffect(data.GetHitEffect(this.m_upgradeLevel), hitOffset, 0);
            }

            int offsetX = 0;
            int offsetY = 0;

            if (!data.GetRandomRadiusAffectsOnlyGfx())
            {
                offsetX = this.m_randomOffset.m_x;
                offsetY = this.m_randomOffset.m_y;
            }

            int hitX = this.GetX() + offsetX;
            int hitY = this.GetY() + offsetY;
            int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : data.GetRadius(this.m_upgradeLevel);
            bool capitalScout = this.m_level.IsCapitalScout();

            if (!capitalScout)
            {
                int damage = data.GetDamage(this.m_upgradeLevel);

                if (data.IsScaleByTownHall() && damage != 0)
                {
                    LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar());
                    int townHallLevel = trainerAvatar != null ? trainerAvatar.GetTownHallLevel() : this.m_level.GetPlayerAvatar().GetTownHallLevel();

                    damage = LogicMath.Max((700 * townHallLevel / (LogicDataTables.GetTownHallLevelCount() - 1) / 10 + 30) * damage / 100, 1);
                }

                damage += this.m_totalDamageBoostPercent * damage / 100;

                if ((data.GetBuildingDamagePermil(this.m_upgradeLevel) != 0 || data.GetTroopDamagePermil(this.m_upgradeLevel) != 0) && radius >= 1)
                {
                    this.m_targetType = 1;
                    this.ApplyEarthquake(hitX, hitY, null, this.m_team, null, 1, data.GetImmunityMask(), data.GetTroopDamagePermil(this.m_upgradeLevel) < 0);
                }

                LogicBattleModifierData battleModifierData = this.m_level.GetGameMode().GetBattleModifierData();

                if (battleModifierData != null)
                {
                    damage = battleModifierData.ApplyDamage(this, damage);
                }

                if (damage != 0 && radius >= 1)
                {
                    int minDamage = data.GetMinDamage(this.m_upgradeLevel);

                    minDamage += this.m_totalDamageBoostPercent * minDamage / 100;

                    if (data.GetDebrisProjectileCenter() != null || data.GetDebrisProjectileFindNewTarget() != null || data.GetDebrisProjectileCenterNearestBuilding() != null)
                    {
                        this.LaunchDebris(damage, radius);
                    }
                    else if (minDamage != 0 && minDamage != damage && data.GetMinRadius() < radius)
                    {
                        this.m_level.AreaDamageFalloff(0, hitX, hitY, radius, damage, minDamage, data.GetMinRadius(), radius, data.GetPreferredTarget(),
                                                       100 * data.GetPreferredTargetDamageMod(), null, this.m_team, null, this.m_targetType, data.GetImmunityMask(), 0, 0, 0, damage < 0,
                                                       data.GetHeroDamageMultiplier(), data.GetMaxUnitsHit(this.m_upgradeLevel), this, data.GetConeAngle(), this.m_coneDirection,
                                                       data.GetHideImmunityVFX(), data.GetFalloffDamageNotAppliedInsideMinRadius() ? data.GetMinRadius() : 0);
                    }
                    else
                    {
                        this.m_level.AreaDamage(0, hitX, hitY, radius, damage, data.GetPreferredTarget(), 100 * data.GetPreferredTargetDamageMod(), null, this.m_team, null,
                                                this.m_targetType, data.GetImmunityMask(), 0, 0, 0, damage < 0, data.GetHeroDamageMultiplier(),
                                                data.GetMaxUnitsHit(this.m_upgradeLevel), this, data.GetDamageTHPercent(), data.GetPauseCombatComponentMs(), data.GetConeAngle(),
                                                this.m_coneDirection, data.GetHideImmunityVFX());
                    }
                }

                if (data.GetDuplicateHousing(this.m_upgradeLevel) != 0 && radius >= 1)
                {
                    this.FindUnitsToClone();
                    this.CloneUnits();
                }

                int poisonDamage = data.GetPoisonDamage(this.m_upgradeLevel);

                if (poisonDamage != 0 && radius >= 1)
                {
                    this.m_level.AreaPoison(hitX, hitY, radius, poisonDamage, null, 0, null, this.m_team, null, data.GetPoisonAffectAir() ? 2 : 1, data.GetImmunityMask(),
                                            poisonDamage < 0, data.GetHeroDamageMultiplier(), data.GetGuardianDamageMultiplier(), data.GetPoisonIncreaseSlowly(),
                                            data.GetAffectsSiegeMachines());
                }

                int speedBoost = data.GetSpeedBoost(this.m_upgradeLevel);
                int attackSpeedBoost = data.GetAttackSpeedBoost(this.m_upgradeLevel);
                int damageBoostPercent = data.GetDamageBoostPercent(this.m_upgradeLevel);

                if (speedBoost != 0 || attackSpeedBoost != 0 || damageBoostPercent != 0)
                {
                    bool linkedToPoison = data.GetBoostLinkedToPoison();
                    int boostTeam = data.GetBoostDefenders() ? this.m_team != 1 ? 1 : 0 : this.m_team;
                    int speedBoostType = linkedToPoison ? 3 : damageBoostPercent == 0 ? 1 : 0;

                    this.m_level.AreaBoost(this, hitX, hitY, radius, speedBoost, data.GetSpeedBoost2(this.m_upgradeLevel), damageBoostPercent, attackSpeedBoost,
                                           data.GetBoostTimeMS(this.m_upgradeLevel) / 16, boostTeam, linkedToPoison, speedBoostType,
                                           linkedToPoison ? -1 : 0, this.m_caster, data.GetImmunityMask(), data.GetHousingLimit(this.m_upgradeLevel));
                }

                if (data.GetJumpBoostMS(this.m_upgradeLevel) != 0 && this.m_team == 0)
                {
                    this.m_level.AreaJump(this, hitX, hitY, radius, data.GetJumpBoostMS(this.m_upgradeLevel), data.GetJumpHousingLimit(this.m_upgradeLevel), 0);
                }

                if (data.GetShrinkReduceSpeedRatio() != 0 || data.GetShrinkHitpointsRatio() != 0)
                {
                    this.m_level.AreaDoShrink(hitX, hitY, radius, data.GetShrinkReduceSpeedRatio(), data.GetShrinkHitpointsRatio(),
                                              1000 * LogicDataTables.GetGlobals().GetShrinkSpellDurationSeconds() / 64, this.m_team, data.GetAffectsSiegeMachines(),
                                              data.GetImmunityMask());
                }

                if (data.GetBuildingDamageBoostPercent(this.m_upgradeLevel) != 0)
                {
                    this.m_level.AreaBoostBuildings(hitX, hitY, radius, data.GetBuildingDamageBoostPercent(this.m_upgradeLevel), 0,
                                                    data.GetBoostTimeMS(this.m_upgradeLevel) * 60 / 1000,
                                                    data.GetBoostDefenders() ? this.m_team != 1 ? 1 : 0 : this.m_team, 0);
                }

                if (data.GetSummonTroopCount(this.m_upgradeLevel) != 0 && this.m_duplicateLifeTime != 0)
                {
                    this.SpawnUnit(hitX, hitY);
                }

                if (this.m_spawnUnit != null && this.m_spawnCount >= 1)
                {
                    LogicCharacter character = this.SpawnSingleUnit(this.m_spawnUnit, hitX, hitY, this.m_spawnLevel);

                    if (character != null)
                    {
                        character.SetSpawnedFromAllianceCastle();
                        this.m_spawnCount -= 1;
                    }
                }

                if (data.GetSpawnObstacle() != null)
                {
                    this.SpawnObstacle(hitX, hitY, 5);
                }

                if (data.GetExtraHealthPermil(this.m_upgradeLevel) != 0)
                {
                    int time = data.GetBoostTimeMS(this.m_upgradeLevel) != 0 ? data.GetBoostTimeMS(this.m_upgradeLevel) : data.GetHitTimeMS() + 64;

                    this.ApplyGrowth(hitX, hitY, radius, this.m_team, data.GetExtraHealthPermil(this.m_upgradeLevel), data.GetExtraHealthMin(this.m_upgradeLevel),
                                     data.GetExtraHealthMax(this.m_upgradeLevel), time, this.m_targetType, data.GetHousingLimit(this.m_upgradeLevel));
                }

                int effectTeam = data.GetBoostDefenders() ? 1 - this.m_team : this.m_team;

                if (data.GetShieldTime(this.m_upgradeLevel) != 0)
                {
                    this.m_level.AreaEffect(this, offsetX, offsetY, data.GetShieldTime(this.m_upgradeLevel), effectTeam, 0);
                }

                if (data.GetImmortalTime(this.m_upgradeLevel) != 0)
                {
                    this.m_level.AreaEffect(this, offsetX, offsetY, data.GetImmortalTime(this.m_upgradeLevel), effectTeam, 1);
                }

                if (data.GetNoClipping())
                {
                    this.m_level.AreaEffect(this, offsetX, offsetY, data.GetBoostTimeMS(this.m_upgradeLevel), effectTeam, 3);
                }

                if (data.GetTornadoForce(0, 0, false) >= 1)
                {
                    this.ApplyTornado(hitX, hitY, radius, data.GetTimeBetweenHitsMS(this.m_upgradeLevel));
                }

                if (radius >= 1 && data.GetDestroyWalls())
                {
                    LogicArrayList<LogicGameObject> buildings =
                        this.m_level.GetBattleGrid().GetStaticObjectsInRadius(LogicGameObjectType.BUILDING, this.GetX(), this.GetY(), radius, false);

                    for (int i = 0; i < buildings.Size(); i++)
                    {
                        LogicGameObject building = buildings[i];

                        if (building.IsWall() && building.IsAlive() && building.GetHitpointComponent().GetTeam() != this.m_team)
                        {
                            building.GetHitpointComponent().CauseDamage(building.GetHitpointComponent().GetHitpoints(), 0, this);
                        }
                    }
                }

                if (data.GetRecallHousing(this.m_upgradeLevel) != 0 && this.m_hitCount == 0 && radius >= 1)
                {
                    this.RecallUnits();
                }

                if (data.GetMasterAura())
                {
                    this.EnslaveUnits(null);
                }

                if (data.HasGraveyardCapability(this.m_upgradeLevel))
                {
                    int unitHousing = 100 * data.GetGraveyardUnitHousing();

                    if (this.m_usedGroundHousingPercent + this.m_usedAirHousingPercent + unitHousing <= 100 * data.GetGraveyardHousing(this.m_upgradeLevel))
                    {
                        if (this.m_usedGroundHousingPercent + unitHousing <= this.m_deadGroundHousingPercent)
                        {
                            this.SpawnSingleUnit(data.GetGraveyardGroundUnit(), hitX, hitY, -1);
                            this.m_usedGroundHousingPercent += unitHousing;
                        }

                        if (this.m_usedAirHousingPercent + unitHousing <= this.m_deadAirHousingPercent)
                        {
                            this.SpawnSingleUnit(data.GetGraveyardAirUnit() ?? data.GetGraveyardGroundUnit(), hitX, hitY, -1);
                            this.m_usedAirHousingPercent += unitHousing;
                        }
                    }
                }
            }

            if (!this.m_firstHitDone && data.GetJumpBoostMS(this.m_upgradeLevel) != 0 && this.m_team == 0 && LogicDataTables.GetGlobals().UseWallWeightsForJumpSpell())
            {
                int spellTime = numberOfHits < 1 ? 0x40000000 : data.GetTimeBetweenHitsMS(this.m_upgradeLevel) * numberOfHits;

                spellTime -= LogicDataTables.GetGlobals().GetForgetTargetTime();

                LogicBattleGrid battleGrid = this.m_level.GetBattleGrid();
                LogicArrayList<LogicGameObject> buildings = battleGrid.GetStaticObjectsInRadius(LogicGameObjectType.BUILDING, this.GetX(), this.GetY(), radius, false);

                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicGameObject building = buildings[i];

                    if (building.IsWall() && building.IsAlive())
                    {
                        building.StartSpellTimer(spellTime);
                    }
                }

                LogicArrayList<LogicGameObject> obstacles = battleGrid.GetStaticObjectsInRadius(LogicGameObjectType.OBSTACLE, this.GetX(), this.GetY(), radius, false);

                for (int i = 0; i < obstacles.Size(); i++)
                {
                    LogicGameObject obstacle = obstacles[i];

                    if (obstacle.IsJumpable())
                    {
                        obstacle.StartSpellTimer(spellTime);
                    }
                }

                this.GetTileMap().GetPathFinder().InvalidateCache();

                LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

                for (int i = 0; i < components.Size(); i++)
                {
                    LogicMovementComponent movementComponent = (LogicMovementComponent) components[i];
                    LogicCombatComponent combatComponent = movementComponent.GetParent().GetCombatComponent();

                    if (combatComponent != null && combatComponent.GetTarget(0) != null && combatComponent.GetTarget(0).IsWall() && movementComponent.CanJump())
                    {
                        combatComponent.ForceNewTarget(-1, false);
                    }
                }
            }

            int freezeTime = data.GetFreezeTimeMS(this.m_upgradeLevel);

            if (freezeTime != 0)
            {
                int freezeOuterTime = data.GetFreezeOuterTimeMS(this.m_upgradeLevel);
                int outerTimeReduction = freezeOuterTime > 0 && freezeTime >= freezeOuterTime ? freezeTime - freezeOuterTime : freezeTime / 4;
                int freezeTeam = data.GetBoostDefenders() && data.GetInvisibilityTime(this.m_upgradeLevel) < 1 ? this.m_team : 1 - this.m_team;

                this.m_level.AreaFreeze(this, offsetX, offsetY, freezeTime / 64, outerTimeReduction / 64, freezeTeam, data.GetFreezePercent(this.m_upgradeLevel),
                                        data.GetDamage(this.m_upgradeLevel) > 0);
            }

            if (data.GetInvisibilityTime(this.m_upgradeLevel) != 0)
            {
                this.m_level.AreaInvisibility(this, offsetX, offsetY, data.GetInvisibilityTime(this.m_upgradeLevel) / 64);
            }

            if (data.GetResurrectHitpointPercentage(this.m_upgradeLevel) >= 1 && this.m_target != null &&
                this.m_target.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                ((LogicCharacter) this.m_target).Respawn(data.GetResurrectHitpointPercentage(this.m_upgradeLevel));
            }

            if (data.GetChangeTeamTime(this.m_upgradeLevel) != 0)
            {
                this.m_level.AreaEffect(this, offsetX, offsetY, data.GetChangeTeamTime(this.m_upgradeLevel), 1 - this.m_team, 2);
            }

            if (data.GetStunTimeMS(this.m_upgradeLevel) != 0)
            {
                this.m_level.AreaStun(hitX, hitY, radius, 15 * data.GetStunTimeMS(this.m_upgradeLevel) / 1000, this.m_team, this.m_targetType,
                                      data.GetAffectsSiegeMachines(), data.GetImmunityMask());
            }

            if (data.GetGiveSpecialAbility() != null)
            {
                this.m_level.AreaGrantSpecialAbility(this, hitX, hitY, radius, data.GetGiveSpecialAbility(), data.GetGivenSpecialAbilityLevel(this.m_upgradeLevel), this.m_team,
                                                     data.GetAffectsSiegeMachines(), data.GetImmunityMask());
            }

            if (!this.m_firstHitDone && data.GetCapitalAttackCount() >= 1 && !capitalScout)
            {
                this.m_level.UpdateBattleStatus();
            }

            this.m_firstHitDone = true;
            this.m_hitCount += 1;

            if (numberOfHits <= 0)
            {
                if (this.m_hitCount > 1024)
                {
                    this.m_hitTime -= timeBetweenHits * this.m_hitCount;
                    this.m_hitCount = 0;
                }
            }
            else if (this.m_hitCount >= numberOfHits)
            {
                this.GetListener().PlayAttachedEffect(data.GetEndEffect(this.m_upgradeLevel), this.m_playEffectOffsetX, this.m_playEffectOffsetY, 0);
                this.m_hitsCompleted = true;
                this.AddTombstones();

                bool unitsRecalled = false;

                if (this.m_recalledUnits != null)
                {
                    unitsRecalled = this.m_recalledUnits.Size() != 0;

                    this.m_level.GetGameObjectManager().AddRecalledUnits(this.m_recalledUnits, this.m_allianceSpell);
                    this.m_recalledUnits = null;
                }

                if (!unitsRecalled)
                {
                    this.m_level.UpdateBattleStatus();
                }
            }
        }

        public void CalculateRandomOffset(int randCount)
        {
            this.m_randomOffset.m_x = 0;
            this.m_randomOffset.m_y = 0;

            int randomRadius = this.GetSpellData().GetRandomRadius(this.m_upgradeLevel);

            if (randomRadius > 0)
            {
                for (int i = 0; i < randCount; i++)
                {
                    int prevX = this.m_randomOffset.m_x;
                    int prevY = this.m_randomOffset.m_y;

                    int yPosSeed = 7 * randCount + 9;
                    int xEnableSeed = 5 * randCount + 3;
                    int yEnableSeed = 11 * randCount + 32;

                    for (int j = 0; j < 100; j++)
                    {
                        this.m_randomOffset.m_x = (this.Rand(randCount + j) % randomRadius) * (2 * (this.Rand(xEnableSeed) & 1) - 1);
                        this.m_randomOffset.m_y = (this.Rand(yPosSeed) % randomRadius) * (2 * (this.Rand(yEnableSeed) & 1) - 1);

                        if (LogicMath.Abs(prevY - prevX + this.m_randomOffset.m_x - this.m_randomOffset.m_y) > (int) (randomRadius / 3u))
                        {
                            break;
                        }

                        yPosSeed += 7;
                        xEnableSeed += 4;
                        yEnableSeed += 15;
                    }
                }
            }
        }

        // The fallen hero that the player has tapped, if it is in the area.
        private LogicGameObject GetSelectedTarget(int ignoredTeam, int targetingRadius)
        {
            LogicGameObject target = this.m_targetGameObjectId != -1 ? this.GetGameObjectManager().GetGameObjectByID(this.m_targetGameObjectId) : null;

            if (target == null || !target.IsHero() || !target.IsValidTarget272() || target.IsAlive() || target.GetHitpointComponent() == null ||
                target.GetHitpointComponent().GetTeam() == ignoredTeam)
            {
                return null;
            }

            LogicCombatComponent combatComponent = target.GetCombatComponent();

            if (combatComponent == null || combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null)
            {
                return null;
            }

            LogicVector2 position = new LogicVector2();
            LogicGamePlayUtil.GetClosestPointInObject(this.GetX(), this.GetY(), target, position);

            return position.GetDistanceSquaredTo(this.GetX(), this.GetY()) < targetingRadius * targetingRadius ? target : null;
        }

        // Throws the closest ruins at the buildings that still stand. Ruins are used only once.
        private void LaunchDebris(int damage, int radius)
        {
            LogicSpellData data = this.GetSpellData();
            LogicProjectileData findNewTarget = data.GetDebrisProjectileFindNewTarget();
            LogicProjectileData centerNearestBuilding = data.GetDebrisProjectileCenterNearestBuilding();
            LogicProjectileData center = data.GetDebrisProjectileCenter();

            LogicBuildingFilter debrisFilter = new LogicBuildingFilter();

            debrisFilter.SetAliveOnly(false);
            debrisFilter.SetDeadOnly(true);
            debrisFilter.SetExcludeWalls(true);
            debrisFilter.SetExcludeConsumedDebris(true);

            LogicBuildingFilter targetFilter = new LogicBuildingFilter();

            targetFilter.SetExcludeWalls(true);

            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManager();
            LogicArrayList<LogicGameObject> debris = new LogicArrayList<LogicGameObject>();

            gameObjectManager.GetClosestGameObjects(debris, this.GetX(), this.GetY(), data.GetDebrisCountLimit(this.m_upgradeLevel), debrisFilter);

            LogicGameObject nearestBuilding = centerNearestBuilding != null ? gameObjectManager.GetClosestGameObject(this.GetX(), this.GetY(), targetFilter) : null;

            for (int i = 0, count = 0; i < debris.Size(); i++)
            {
                LogicBuilding building = (LogicBuilding) debris[i];

                if (building.GetEdgeDistanceSquaredTo(this.GetX(), this.GetY()) >= radius * radius)
                {
                    continue;
                }

                building.ConsumeDebris();

                int midX = building.GetMidX();
                int midY = building.GetMidY();

                if (findNewTarget != null)
                {
                    LogicGameObject target = gameObjectManager.GetClosestGameObject(midX, midY, targetFilter);

                    if (target != null)
                    {
                        this.LaunchDebrisProjectile(findNewTarget, midX, midY, count++, target, damage);
                    }
                }

                if (nearestBuilding != null)
                {
                    this.LaunchDebrisProjectile(centerNearestBuilding, midX, midY, count++, nearestBuilding, damage);
                }

                if (center != null)
                {
                    LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(center, this.m_level, this.m_villageType, this.m_stage);

                    projectile.SetTargetPos(this.GetX(), this.GetY(), 0, 0, false);
                    projectile.SetPenetratingInfo(256, 0);
                    projectile.SetInitialPosition(this, midX, midY);
                    projectile.SetDamage(damage);

                    this.GetGameObjectManager().AddGameObject(projectile, -1);
                    count += 1;
                }
            }

            debrisFilter.Destruct();
            targetFilter.Destruct();
        }

        private void LaunchDebrisProjectile(LogicProjectileData data, int x, int y, int index, LogicGameObject target, int damage)
        {
            LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType, this.m_stage);

            projectile.SetTarget(x, y, index, target, data.GetRandomHitPositionOnCharacters());
            projectile.SetInitialPosition(this, x, y);
            projectile.SetDamage(damage);

            this.GetGameObjectManager().AddGameObject(projectile, -1);
        }

        public void ApplyEarthquake(int x, int y, LogicEffectData hitEffect, int team, LogicVector2 direction, int targetType, int immunityMask, bool healing)
        {
            LogicSpellData data = this.GetSpellData();
            LogicData preferredTarget = data.GetPreferredTarget();

            int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : data.GetRadius(this.m_upgradeLevel);
            int troopDamagePermil = data.GetTroopDamagePermil(this.m_upgradeLevel);
            int buildingDamagePermil = data.GetBuildingDamagePermil(this.m_upgradeLevel);
            int executeHealthPermil = data.GetExecuteHealthPermil(this.m_upgradeLevel);
            int damageDirection = troopDamagePermil + 2 * buildingDamagePermil;

            LogicArrayList<LogicGameObject> targets =
                this.m_level.GetBattleGrid().GetCombatObjectsInRadius(x, y, radius, !(team == 1 && damageDirection > 0 || team == 0 && damageDirection < 0), true);
            LogicArrayList<LogicGameObject> squadMembers = new LogicArrayList<LogicGameObject>();
            LogicArrayList<int> squadMemberDistances = new LogicArrayList<int>();
            LogicArrayList<int> squads = new LogicArrayList<int>();
            LogicArrayList<int> squadHits = new LogicArrayList<int>();

            for (int i = 0, size = targets.Size(); i < size + squadMembers.Size(); i++)
            {
                LogicGameObject gameObject = i < size ? targets[i] : squadMembers[i - size];

                if (i < size && LogicLevel.AddSquadMember(gameObject, x, y, troopDamagePermil, team, squadMembers, squadMemberDistances))
                {
                    continue;
                }

                LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                if (hitpointComponent == null || gameObject.IsHidden() || !gameObject.IsValidTarget272() || hitpointComponent.GetHitpoints() == 0)
                {
                    continue;
                }

                if (hitpointComponent.GetTeam() == team)
                {
                    if (damageDirection > 0 || damageDirection < 0 && hitpointComponent.IsImmuneToHealing())
                    {
                        continue;
                    }
                }
                else if (damageDirection < 0)
                {
                    continue;
                }

                LogicGameObjectType gameObjectType = gameObject.GetGameObjectType();
                bool immune = (gameObject.GetData().GetImmunityType() & immunityMask) != 0;

                if (immune && (gameObjectType != LogicGameObjectType.BUILDING || ((LogicBuilding) gameObject).GetBuildingData().IsWall()))
                {
                    continue;
                }

                if ((gameObject.GetMovementComponent() != null || gameObject.IsFlying()) && (gameObject.IsFlying() ? targetType == 1 : targetType == 0) &&
                    !gameObject.IsTargetableByGroundAndAir())
                {
                    continue;
                }

                if (immune)
                {
                    hitpointComponent.SetImmunityEffectTicks(10);
                    continue;
                }

                int damagePermil;

                if (gameObjectType == LogicGameObjectType.CHARACTER)
                {
                    damagePermil = troopDamagePermil;
                }
                else if (gameObjectType == LogicGameObjectType.BUILDING)
                {
                    damagePermil = buildingDamagePermil;
                }
                else
                {
                    continue;
                }

                if (damagePermil == 0 || i >= size && !LogicLevel.CanHitSquadMember(gameObject, squads, squadHits))
                {
                    continue;
                }

                int maxHitpoints = hitpointComponent.GetMaxHitpoints();
                int numberOfHits = data.GetNumberOfHits(this.m_upgradeLevel);
                int earthquakeCount = hitpointComponent.GetDamagePermilCount() / numberOfHits;
                int damage = 10 * damagePermil * maxHitpoints / 10000;
                int minDamage;

                if (LogicCombatComponent.IsPreferredTarget(preferredTarget, gameObject))
                {
                    damage = damage / (earthquakeCount + 1) +
                             earthquakeCount * earthquakeCount * (maxHitpoints * data.GetPreferredTargetDamageMod() / (100 * numberOfHits));
                    minDamage = maxHitpoints * data.GetPreferredDamagePermilMin(this.m_upgradeLevel) / 10000;
                }
                else
                {
                    damage /= 2 * earthquakeCount + 1;
                    minDamage = maxHitpoints * data.GetDamagePermilMin(this.m_upgradeLevel) / 10000;
                }

                damage = LogicMath.Max(damage, minDamage);

                if (executeHealthPermil >= 1 && 1000 * (hitpointComponent.GetHitpoints() - damage) / maxHitpoints <= executeHealthPermil)
                {
                    damage = hitpointComponent.GetHitpoints();
                }

                hitpointComponent.CauseEarthquakeDamage(damage);
            }
        }

        public override int GetMidX()
        {
            return this.GetX();
        }

        public override int GetMidY()
        {
            return this.GetY();
        }

        public void FindUnitsToClone()
        {
            if (this.m_duplicableCharacters == null)
            {
                this.m_duplicableCharacters = new LogicArrayList<LogicCharacter>(20);
            }

            if (this.m_duplicateCharacters == null)
            {
                this.m_duplicateCharacters = new LogicArrayList<LogicCharacter>(20);
            }

            int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : this.GetSpellData().GetRadius(this.m_upgradeLevel);
            LogicArrayList<LogicCharacter> characters = this.m_level.GetBattleGrid().GetCharactersInRadius(this.GetX(), this.GetY(), radius, 0);

            LogicLevel.SortCharactersByGlobalID(characters);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent == null || this.m_team != 1 && hitpointComponent.GetTeam() != 0 || hitpointComponent.GetHitpoints() == 0 || character.GetMovementComponent() == null ||
                    character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                {
                    continue;
                }

                LogicCharacterData characterData = character.GetCharacterData();

                if (characterData.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ||
                    (characterData.GetImmunityType() & this.GetSpellData().GetImmunityMask()) != 0)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (combatComponent != null && combatComponent.GetDefenceUnitProductionBuilding() != null || LogicGamePlayUtil.GetHousingSpace(characterData, character.GetUpgradeLevel()) > this.m_duplicateHousingSpace ||
                    this.m_duplicableCharacters.IndexOf(character) != -1)
                {
                    continue;
                }

                this.m_duplicateCharacterData = characterData;
                this.m_duplicateCharacterUpgradeLevel = character.GetUpgradeLevel();
                this.m_cloneStealthTime = character.GetStealthTime();
                this.m_duplicableCharacters.Add(character);

                character.GetListener().PlayEffect(LogicDataTables.GetEffectByName("Clone_Unit_For_Cloning_Selected", null));
            }
        }

        public bool CloneUnits()
        {
            if (this.m_duplicateHousingSpace < 0)
            {
                this.m_duplicateHousingSpace = this.GetSpellData().GetDuplicateHousing(this.m_upgradeLevel);
            }

            if (this.m_duplicableCharacters.Size() == 0)
            {
                return this.m_duplicateCharacterData != null &&
                       this.CloneACharacter(this.m_duplicateCharacterData, this.m_duplicateCharacterUpgradeLevel, this.m_cloneStealthTime);
            }

            for (int i = 0; i < this.m_duplicableCharacters.Size(); i++)
            {
                LogicCharacter character = this.m_duplicableCharacters[(i + this.m_duplicateCharacterOffset) % this.m_duplicableCharacters.Size()];

                if (this.CloneACharacter(character.GetCharacterData(), character.GetUpgradeLevel(), character.GetStealthTime()))
                {
                    return true;
                }
            }

            return false;
        }

        public void SpawnUnit(int x, int y)
        {
            LogicSpellData data = this.GetSpellData();

            int startAngle = y + 7 * x;

            for (int i = 0; i < data.GetSummonTroopCount(this.m_upgradeLevel); i++)
            {
                LogicCharacterData characterData = data.GetSummonTroop(this.m_upgradeLevel, i);

                int unitsToSpawn = data.GetUnitsToSpawn(this.m_upgradeLevel, i);
                int upgLevel = LogicMath.Clamp(data.GetSpawnUpgradeLevel(this.m_upgradeLevel, i), 0, characterData.GetUpgradeLevelCount() - 1);

                if (unitsToSpawn < 1)
                {
                    continue;
                }

                int spawnDuration = data.GetSpawnDuration(this.m_upgradeLevel, i);
                int firstGroupSize = data.GetSpawnFirstGroupSize(this.m_upgradeLevel, i);
                int spreadUnits = LogicMath.Max(unitsToSpawn - firstGroupSize, 1);
                int totalSpawnDuration = spawnDuration - firstGroupSize * spawnDuration;

                for (int j = 0, angle = startAngle; j < unitsToSpawn; j++, angle += 150, totalSpawnDuration += spawnDuration)
                {
                    LogicVector2 position = new LogicVector2();

                    if (characterData.IsFlying())
                    {
                        position.Set(x + LogicMath.GetRotatedX(characterData.GetSecondarySpawnOffset(), 0, angle),
                                     y + LogicMath.GetRotatedY(characterData.GetSecondarySpawnOffset(), 0, angle));
                    }
                    else if (!this.GetTileMap().GetNearestPassablePosition(this.GetX(), this.GetY(), position,
                                                                                    this.m_level.GetCapitalDistrict() != null
                                                                                        ? LogicDataTables.GetGlobals().GetMaxSpawnDistanceCapital()
                                                                                        : LogicDataTables.GetGlobals().GetMaxSpawnDistance()))
                    {
                        continue;
                    }

                    LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(characterData, this.m_level, this.m_villageType, this.m_stage);

                    character.SetUpgradeLevel(upgLevel);
                    character.GetHitpointComponent().SetTeam(this.m_team);
                    character.SetInitialPosition(position.m_x, position.m_y);

                    LogicRandom random = new LogicRandom(7 * j + this.m_globalId);

                    int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : data.GetRadius(this.m_upgradeLevel);
                    int distance = radius / 3 + random.Rand(2 * radius / 3);

                    position.Set(LogicMath.Cos(angle) * distance / 1024, LogicMath.Sin(angle) * distance / 1024);

                    int pushBackTime = 2 * distance / (3 * LogicMath.Max(character.GetCharacterData().GetPushbackSpeed(), 1));
                    int spawnDelay = totalSpawnDuration / spreadUnits + (data.GetUseNoPushbackSpawnDelay() ? 0 : pushBackTime);

                    if (firstGroupSize >= 1)
                    {
                        spawnDelay = LogicMath.Max(spawnDelay, data.GetUseNoSpawnDelay() ? 0 : 200);
                    }

                    character.SetSpawnDelay(spawnDelay);
                    character.ActivateSpecialAbility(false, false);
                    character.GetMovementComponent().GetMovementSystem().ManualPushBack(position, pushBackTime, this.m_globalId, false, false);

                    if (character.GetCharacterData().IsJumper() || this.m_team == 1)
                    {
                        character.GetMovementComponent().EnableJump(3600000);
                        character.GetCombatComponent().RefreshTarget(true);
                    }

                    if (this.m_duplicateLifeTime >= 1)
                    {
                        character.SetIsClonedUnit(true, this.m_duplicateLifeTime);
                    }

                    if (this.m_team == 1 && character.IsCapitalObject())
                    {
                        this.GetGameObjectManager().AddPersistedUnit(character);
                    }

                    this.GetGameObjectManager().AddGameObject(character, -1);
                }
            }
        }

        public LogicCharacter SpawnSingleUnit(LogicCharacterData characterData, int x, int y, int upgLevel)
        {
            LogicVector2 position = new LogicVector2();

            if (characterData.IsFlying())
            {
                position.Set(x, y);
            }
            else if (!this.GetTileMap().GetNearestPassablePosition(x, y, position,
                                                                            this.m_level.GetCapitalDistrict() != null
                                                                                ? LogicDataTables.GetGlobals().GetMaxSpawnDistanceCapital()
                                                                                : LogicDataTables.GetGlobals().GetMaxSpawnDistance()))
            {
                return null;
            }

            LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(characterData, this.m_level, this.m_villageType, this.m_stage);

            character.GetHitpointComponent().SetTeam(this.m_team);
            character.SetInitialPosition(position.m_x, position.m_y);
            character.SetSpawnDelay(500);

            if (upgLevel >= 0)
            {
                character.SetUpgradeLevel(upgLevel);
            }

            if (character.GetCharacterData().IsJumper() || this.m_team == 1)
            {
                character.GetMovementComponent().EnableJump(3600000);
                character.GetCombatComponent().RefreshTarget(true);
            }

            this.GetGameObjectManager().AddGameObject(character, -1);

            return character;
        }

        public void SpawnObstacle(int x, int y, int radius)
        {
            int tileX = x >> 9;
            int tileY = y >> 9;

            if (!this.TileOkForSpawn(this.GetTileMap().GetTile(tileX, tileY)))
            {
                int minDistance = 0;
                int minTileX = -1;
                int minTileY = -1;

                for (int i = tileX - radius; i <= tileX + radius; i++)
                {
                    for (int j = tileY - radius; j <= tileY + radius; j++)
                    {
                        if (this.TileOkForSpawn(this.GetTileMap().GetTile(i, j)))
                        {
                            int distanceX = this.GetX() - (i << 9) - 256;
                            int distanceY = this.GetY() - (j << 9) - 256;
                            int distance = distanceX * distanceX + distanceY * distanceY;

                            if (minDistance == 0 || distance < minDistance)
                            {
                                minDistance = distance;
                                minTileX = i;
                                minTileY = j;
                            }
                        }
                    }
                }

                if (minDistance == 0)
                {
                    return;
                }

                tileX = minTileX;
                tileY = minTileY;
            }

            LogicObstacleData data = this.GetSpellData().GetSpawnObstacle();

            if (data != null)
            {
                LogicGameObject gameObject = LogicGameObjectFactory.CreateGameObject(data, this.m_level, this.m_villageType, this.m_stage);
                gameObject.SetInitialPosition(tileX << 9, tileY << 9);
                this.GetGameObjectManager().AddGameObject(gameObject, -1);
            }
        }

        public bool TileOkForSpawn(LogicTile tile)
        {
            if (tile != null && !tile.IsFullyNotPassable())
            {
                for (int i = 0; i < tile.GetGameObjectCount(); i++)
                {
                    LogicGameObjectType gameObjectType = tile.GetGameObject(i).GetGameObjectType();

                    if (gameObjectType == LogicGameObjectType.BUILDING || gameObjectType == LogicGameObjectType.OBSTACLE ||
                        gameObjectType == LogicGameObjectType.TRAP || gameObjectType == LogicGameObjectType.DECO || gameObjectType == LogicGameObjectType.HERO_FLAG)
                    {
                        return false;
                    }
                }

                return true;
            }

            return false;
        }

        public void ApplyGrowth(int x, int y, int radius, int team, int permil, int minHitpoints, int maxHitpoints, int time, int targetType, int housingLimit)
        {
            LogicSpellData data = this.GetSpellData();
            LogicArrayList<LogicCharacter> characters = this.m_level.GetBattleGrid().GetCharactersInRadius(x, y, radius, targetType == 0 ? 1 : targetType == 1 ? 2 : 0);

            if (housingLimit >= 1)
            {
                LogicLevel.SortCharactersByHousingSpace(characters);
            }

            int housingSpace = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() != team || this.m_caster == character ||
                    (character.GetData().GetImmunityType() & data.GetImmunityMask()) != 0)
                {
                    continue;
                }

                if (housingLimit >= 1)
                {
                    int characterHousingSpace = LogicLevel.GetHousingSpace(character);

                    if (housingSpace + characterHousingSpace > housingLimit)
                    {
                        continue;
                    }

                    housingSpace += characterHousingSpace;
                }

                hitpointComponent.ScaleMaxHealth(permil, 100 * minHitpoints, 100 * maxHitpoints, time);
            }
        }

        public void ApplyTornado(int x, int y, int radius, int time)
        {
            LogicSpellData data = this.GetSpellData();

            int innerRadius = (data.GetTornadoInnerRadius(this.m_upgradeLevel) << 9) / 100;
            int innerForcePercent = data.GetTornadoInnerForcePercent(this.m_upgradeLevel);
            int outerForcePercent = data.GetTornadoOuterForcePercent(this.m_upgradeLevel);
            int rotation = data.GetTornadoRotationSpeed(this.m_upgradeLevel) * time / 1000;
            int approach = (data.GetTornadoSpeedTowardsCenter(this.m_upgradeLevel) << 9) / 100 * time / 1000;
            int maxUnitsHit = data.GetMaxUnitsHit(this.m_upgradeLevel);
            int hits = 0;

            LogicVector2 force = new LogicVector2();
            LogicArrayList<LogicCharacter> characters = this.m_level.GetBattleGrid().GetCharactersInRadius(x, y, radius, 0);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];
                LogicCharacterData characterData = character.GetCharacterData();
                LogicMovementComponent movementComponent = character.GetMovementComponent();
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (movementComponent == null || character.IsHidden() || characterData.IsTotem() || movementComponent.IsUnderground() ||
                    movementComponent.GetMovementSystem().IsPushed() || hitpointComponent == null ||
                    hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() == this.m_team)
                {
                    continue;
                }

                int distanceX = x - character.GetX();
                int distanceY = y - character.GetY();

                force.Set(distanceX, distanceY);

                int distance = force.GetLength();
                int forcePercent = innerForcePercent;
                int forceTier = characterData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE
                    ? LogicDataTables.GetGlobals().GetTornadoSiegeForceTier()
                    : (LogicGamePlayUtil.GetHousingSpace(characterData, character.GetUpgradeLevel()) - 1) / 3;

                if (distance > innerRadius)
                {
                    forcePercent = (100 - 100 * (distance - innerRadius) / (radius - innerRadius)) * (innerForcePercent - outerForcePercent) / 100 + outerForcePercent;
                    force.Normalize(LogicMath.Max(distance - approach, 16));
                }

                force.Rotate(rotation);
                force.Set(distanceX - force.m_x, distanceY - force.m_y);
                force.Normalize((data.GetTornadoForce(forceTier, this.m_upgradeLevel, characterData.IsFlying()) << 9) / 100 * forcePercent / 100);

                movementComponent.GetMovementSystem().SetForce(force, time, 20, hitpointComponent.GetTeam() == 1);

                if (maxUnitsHit != 0 && maxUnitsHit < hits)
                {
                    return;
                }

                hits += 1;
            }
        }

        public void RecallUnits()
        {
            LogicSpellData data = this.GetSpellData();

            int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : data.GetRadius(this.m_upgradeLevel);
            int recallHousing = data.GetRecallHousing(this.m_upgradeLevel);
            int recalledHousing = 0;

            LogicArrayList<LogicCharacter> characters = this.m_level.GetBattleGrid().GetCharactersInRadius(this.GetX(), this.GetY(), radius, 0);
            LogicLevel.SortCharactersByHousingSpace(characters);

            for (int i = 0; i < characters.Size() && recalledHousing < recallHousing; i++)
            {
                LogicCharacter character = characters[i];
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() != this.m_team || !character.IsValidTarget272() ||
                    (character.GetData().GetImmunityType() & data.GetImmunityMask()) != 0 || character.IsImmuneToFriendlySpells())
                {
                    continue;
                }

                if (character.IsPet())
                {
                    LogicSpecialAbilityComponent specialAbilityComponent = character.GetSpecialAbilityComponent();

                    if (((LogicPetData) character.GetCharacterData()).GetRecallWithMaster() && character.GetCombatComponent().GetMaster() != null ||
                        specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
                    {
                        continue;
                    }
                }

                int housingSpace = LogicLevel.GetHousingSpace(character);

                if (recalledHousing + housingSpace > recallHousing)
                {
                    continue;
                }

                character.GetListener().PlayEffect(LogicEffectData.GetRecall(), (0, 0, LogicMath.Max(character.GetTargetedEffectOffset(), 0)), 0);
                character.Recall(0, 0, 0);
                this.m_recalledUnits.Add(character);

                LogicArrayList<LogicGameObject> slaves = character.GetSlaves();

                for (int j = 0; slaves != null && j < slaves.Size(); j++)
                {
                    if (slaves[j].IsPet())
                    {
                        LogicCharacter pet = (LogicCharacter) slaves[j];
                        LogicSpecialAbilityComponent specialAbilityComponent = pet.GetSpecialAbilityComponent();

                        if (((LogicPetData) pet.GetCharacterData()).GetRecallWithMaster() || specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
                        {
                            pet.GetListener().PlayEffect(LogicEffectData.GetRecall(), (0, 0, LogicMath.Max(pet.GetTargetedEffectOffset(), 0)), 0);
                            pet.Recall(0, 0, 0);
                            this.m_recalledUnits.Add(pet);
                            break;
                        }
                    }
                }

                recalledHousing += housingSpace;
            }
        }

        public void EnslaveUnits(LogicCharacter character)
        {
            int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : this.GetSpellData().GetRadius(this.m_upgradeLevel);
            LogicArrayList<LogicCharacter> characters;

            if (character != null)
            {
                int distanceX = character.GetX() - this.GetX();
                int distanceY = character.GetY() - this.GetY();

                if (LogicMath.Abs(distanceX) >= radius || LogicMath.Abs(distanceY) >= radius || distanceX * distanceX + distanceY * distanceY >= radius * radius)
                {
                    return;
                }

                characters = new LogicArrayList<LogicCharacter>();
                characters.Add(character);
            }
            else
            {
                characters = this.m_level.GetBattleGrid().GetCharactersInRadius(this.GetX(), this.GetY(), radius, 0);
            }

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter unit = characters[i];
                LogicHitpointComponent hitpointComponent = unit.GetHitpointComponent();
                LogicCombatComponent combatComponent = unit.GetCombatComponent();

                if (hitpointComponent == null || unit.GetMovementComponent() == null || this.m_team != 1 && hitpointComponent.GetTeam() != 0 || !unit.IsAlive() || combatComponent == null ||
                    unit.GetCharacterData().GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE || combatComponent.GetDefenceUnitProductionBuilding() != null ||
                    unit.GetSpawnDelay() > 0 || unit.GetSpawnIdleTime() > 0 || combatComponent.GetMaster() != null || unit.GetCombatComponentData().GetDamage(0) < 0 ||
                    combatComponent.GetFightWithGroups() || unit.IsPet())
                {
                    continue;
                }

                if (combatComponent.GetPreferredTarget() is LogicBuildingClassData buildingClassData && buildingClassData.IsWall())
                {
                    continue;
                }

                if (unit != this.m_caster)
                {
                    combatComponent.SetMaster(this.m_caster, 0, true);
                }
            }
        }

        public int GetRemainingTimeEstimate()
        {
            LogicSpellData data = this.GetSpellData();
            int remaining = data.GetHitTimeMS() + data.GetNumberOfHits(this.m_upgradeLevel) * data.GetTimeBetweenHitsMS(this.m_upgradeLevel)
                            - 1000 * this.m_hitTime / 60;
            return remaining > 0 ? remaining + LogicMath.Max(data.GetDeployTimeMS() - 1000 * this.m_deployTime / 60, 0) : 0;
        }

        public void SetDirection(int x, int y)
        {
            if (this.GetSpellData().GetConeAngle() >= 1)
            {
                LogicVector2 direction = new LogicVector2(x, y);
                direction.Normalize(512);
                this.m_coneDirection = direction.GetAngle();
            }
        }

        public void SetDirection(int angle)
        {
            this.m_coneDirection = angle;
        }

        public override bool ShouldDestruct()
        {
            if (!this.m_allowDestruction)
            {
                return false;
            }

            if (this.m_defensiveBuildingAreaEffect)
            {
                return this.m_defensiveAreaEffectEnded;
            }

            if (this.m_duplicateHousingSpace == 0 || !this.m_level.IsInCombatState() && !this.m_level.IsCapitalScout())
            {
                return true;
            }

            int numberOfHits = this.GetSpellData().GetNumberOfHits(this.m_upgradeLevel);

            return numberOfHits >= 1 && this.m_hitCount >= numberOfHits;
        }

        public bool CanPersist()
        {
            return this.m_attacksSinceCast < this.GetSpellData().GetCapitalAttackCount() && this.GetSpellData().GetNumberOfHits(this.m_upgradeLevel) <= 0 && !this.m_hitsCompleted &&
                   !this.m_defensiveBuildingAreaEffect && this.m_allowDestruction;
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            base.SaveToSnapshot(jsonObject, layoutId, saveState);

            if (!saveState)
            {
                return;
            }

            jsonObject.Put("x", new LogicJSONNumber(this.GetX()));
            jsonObject.Put("y", new LogicJSONNumber(this.GetY()));
            jsonObject.Put("lvl", new LogicJSONNumber(this.m_upgradeLevel));
            jsonObject.Put("team", new LogicJSONNumber(this.m_team));

            LogicSpell.SaveState(jsonObject, "hitt", this.m_hitTime);
            LogicSpell.SaveState(jsonObject, "hits", this.m_hitCount);
            LogicSpell.SaveState(jsonObject, "dept", this.m_deployTime);
            LogicSpell.SaveState(jsonObject, "chat", this.m_chargingTime);
            LogicSpell.SaveState(jsonObject, "cha", this.m_chargingCount);
            LogicSpell.SaveState(jsonObject, "deped", this.m_deployEffect2Cooldown);

            if (this.m_coneDirection != 0)
            {
                jsonObject.Put("dir", new LogicJSONNumber(this.m_coneDirection));
            }

            LogicSpell.SaveState(jsonObject, "aff", this.m_targetType);

            if (this.m_hitOffset != 0)
            {
                jsonObject.Put("hito", new LogicJSONNumber(this.m_hitOffset));
            }

            if (this.m_hitHeight != 0)
            {
                jsonObject.Put("hith", new LogicJSONNumber(this.m_hitHeight));
            }

            LogicSpell.SaveState(jsonObject, "acnt", this.m_attacksSinceCast);
        }

        private static void SaveState(LogicJSONObject jsonObject, string key, int value)
        {
            if (value >= 1)
            {
                jsonObject.Put(key, new LogicJSONNumber(value));
            }
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            base.LoadFromSnapshot(jsonObject, loadState);

            this.SetInitialPosition(LogicJSONHelper.GetInt(jsonObject, "x"), LogicJSONHelper.GetInt(jsonObject, "y"));
            this.m_team = LogicJSONHelper.GetInt(jsonObject, "team");
            this.SetUpgradeLevel(LogicJSONHelper.GetInt(jsonObject, "lvl"));

            this.m_hitTime = LogicJSONHelper.GetInt(jsonObject, "hitt", 0);
            this.m_hitCount = LogicJSONHelper.GetInt(jsonObject, "hits", 0);
            this.m_deployTime = LogicJSONHelper.GetInt(jsonObject, "dept", 0);
            this.m_chargingTime = LogicJSONHelper.GetInt(jsonObject, "chat", 0);
            this.m_chargingCount = LogicJSONHelper.GetInt(jsonObject, "cha", 0);
            this.m_deployEffect2Cooldown = LogicJSONHelper.GetInt(jsonObject, "deped", 0);
            this.m_coneDirection = LogicJSONHelper.GetInt(jsonObject, "dir", 0);
            this.m_targetType = LogicJSONHelper.GetInt(jsonObject, "aff", 0);
            this.m_hitOffset = LogicJSONHelper.GetInt(jsonObject, "hito", 0);
            this.m_hitHeight = LogicJSONHelper.GetInt(jsonObject, "hith", 0);
            this.m_attacksSinceCast = LogicJSONHelper.GetInt(jsonObject, "acnt", 0);

            this.m_deployed = this.m_deployTime >= this.GetSpellData().GetDeployTimeMS() * 60 / 1000;
            this.m_preDeployEffectPlayed = true;
            this.m_previousAttackSpell = true;
        }

        public override void LoadingFinished()
        {
            base.LoadingFinished();

            if (this.m_previousAttackSpell && this.m_deployed)
            {
                LogicSpellData data = this.GetSpellData();
                LogicEffectData enemyDeployEffect = this.m_team != 0 ? data.GetEnemyDeployEffect(this.m_upgradeLevel) : null;

                this.GetListener().PlayEffect(enemyDeployEffect ?? data.GetDeployEffect(this.m_upgradeLevel), this.m_playEffectOffsetX, this.m_playEffectOffsetY);

                if (this.m_deployEffect2Cooldown <= 0)
                {
                    this.GetListener().PlayEffect(data.GetDeployEffect2(this.m_upgradeLevel), this.m_playEffectOffsetX, this.m_playEffectOffsetY);
                }
            }
        }

        public void AllowDestruction(bool allow)
        {
            this.m_allowDestruction = allow;
        }

        public bool CloneACharacter(LogicCharacterData characterData, int upgLevel, int stealthTime)
        {
            if (characterData == null)
            {
                return false;
            }

            int tick = this.m_level.GetLogicTime().GetTick();
            int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : this.GetSpellData().GetRadius(this.m_upgradeLevel);
            int distance = 75 * radius / 100 * (tick % 100) / 100;
            int angle = 21 * tick + 7 * this.m_duplicateCharacterPositionOffset;

            int x = this.GetX() + ((LogicMath.Sin(angle) * distance) >> 10);
            int y = this.GetY() + ((LogicMath.Cos(angle) * distance) >> 10);

            if (!characterData.IsFlying())
            {
                if (!LogicGamePlayUtil.FindGoodDuplicatePosAround(this.m_level, x, y, out x, out y, 10))
                {
                    return false;
                }
            }

            int housingSpace = LogicGamePlayUtil.GetHousingSpace(characterData, upgLevel);

            if (this.m_duplicateHousingSpace < housingSpace)
            {
                return false;
            }

            this.m_duplicateHousingSpace -= housingSpace;
            this.m_duplicateCharacters.Add(this.AddSpawnedUnit(characterData, upgLevel, stealthTime, x, y));

            this.m_duplicateCharacterOffset += 1;
            this.m_duplicateCharacterPositionOffset += 1;

            return true;
        }

        public LogicCharacter AddSpawnedUnit(LogicCharacterData characterData, int upgLevel, int stealthTime, int x, int y)
        {
            LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(characterData, this.m_level, this.m_villageType, this.m_stage);

            character.SetUpgradeLevel(upgLevel);
            character.SetIsClonedUnit(true, this.GetSpellData().GetDuplicateLifetime(this.m_upgradeLevel) / 64 + 1);
            character.SetInitialPosition(x, y);
            character.GetHitpointComponent().SetTeam(this.m_team);

            if (characterData.IsJumper() || this.m_team == 1)
            {
                character.GetMovementComponent().EnableJump(3600000);
                character.GetCombatComponent().RefreshTarget(true);
            }

            if (characterData.IsUnderground())
            {
                character.GetCombatComponent().SetUntargettable(3600000);
                character.GetCombatComponent().SetUnderground(true);
                character.GetCombatComponent().RefreshTarget(true);
            }

            this.GetGameObjectManager().AddGameObject(character, -1);
            character.GetListener().PlayEffect(LogicDataTables.GetEffectByName("Clone_Unit_New_Cloned_Unit_Appear", null));

            return character;
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            base.RemoveGameObjectReferences(gameObject);

            if (this.m_duplicableCharacters != null)
            {
                for (int i = 0; i < this.m_duplicableCharacters.Size(); i++)
                {
                    if (this.m_duplicableCharacters[i] == gameObject)
                    {
                        this.m_duplicableCharacters.Remove(i);
                        break;
                    }
                }
            }

            if (this.m_recalledUnits != null)
            {
                for (int i = 0; i < this.m_recalledUnits.Size(); i++)
                {
                    if (this.m_recalledUnits[i] == gameObject)
                    {
                        this.m_recalledUnits.Remove(i);
                        break;
                    }
                }
            }

            if (this.m_caster == gameObject)
            {
                this.m_caster = null;
            }

            if (this.m_target == gameObject)
            {
                this.m_target = null;
            }
        }

        public void ApplyIfActive(LogicCharacter character)
        {
            if (this.m_hitsCompleted || !this.m_deployed)
            {
                return;
            }

            LogicSpellData data = this.GetSpellData();

            if (data.GetMasterAura())
            {
                this.EnslaveUnits(character);
            }

            if ((data.GetImmunityMask() & character.GetCharacterData().GetImmunityType()) != 0 || data.GetInvisibilityTime(this.m_upgradeLevel) == 0)
            {
                return;
            }

            int timeBetweenHits = 60 * data.GetTimeBetweenHitsMS(this.m_upgradeLevel) / 1000;
            int remainingTime = data.GetHitTimeMS() * 60 / 1000 - this.m_hitTime + timeBetweenHits + timeBetweenHits * this.m_hitCount;

            if (remainingTime < 1)
            {
                return;
            }

            int stealthTime = (remainingTime + 3) >> 2;

            if (character.GetStealthTime() >= stealthTime)
            {
                return;
            }

            int distanceX = character.GetMidX() - this.GetX();
            int distanceY = character.GetMidY() - this.GetY();

            if (!data.GetRandomRadiusAffectsOnlyGfx())
            {
                distanceX -= this.m_randomOffset.m_x;
                distanceY -= this.m_randomOffset.m_y;
            }

            int radius = this.m_radiusOverride > 0 ? this.m_radiusOverride : data.GetRadius(this.m_upgradeLevel);

            if (distanceX * distanceX + distanceY * distanceY < radius * radius)
            {
                character.SetStealthTime(stealthTime);
                character.SetOvergrowth(false);
            }
        }

        public static void ApplyActiveSpells(LogicCharacter character)
        {
            if (LogicDataTables.GetGlobals().ApplyActiveSpellsForDeployedTroops())
            {
                LogicArrayList<LogicGameObject> spells = character.GetLevel().GetGameObjectManager().GetGameObjects(LogicGameObjectType.SPELL);

                for (int i = 0; i < spells.Size(); i++)
                {
                    ((LogicSpell) spells[i]).ApplyIfActive(character);
                }
            }
        }

        public void SetTotalDamageBoostPercent(int percent)
        {
            this.m_totalDamageBoostPercent = percent;
        }

        public void CharacterDeathEvent(LogicCharacterData characterData)
        {
            int defenseBonus = characterData.GetDefenseBonus(0);

            if (defenseBonus >= 1 && this.GetSpellData().GetGraveyardHousing(this.m_upgradeLevel) != 0)
            {
                if (characterData.IsFlying())
                {
                    this.m_deadAirHousingPercent += defenseBonus;
                }
                else
                {
                    this.m_deadGroundHousingPercent += defenseBonus;
                }
            }
        }

        public void AddTombstones()
        {
            LogicSpellData data = this.GetSpellData();
            LogicObstacleData tombstoneData = data.GetTombStone();

            if (tombstoneData == null)
            {
                return;
            }

            LogicRandom random = new LogicRandom(7 * this.m_globalId);

            int tombstoneCount = data.GetNumTombStones();
            int radius = data.GetRadius(this.m_upgradeLevel);

            for (int i = 0, added = 0; added < tombstoneCount && i < 4 * tombstoneCount; i++)
            {
                int distance = random.Rand(radius);
                int angle = random.Rand(360);
                int x = this.GetX() + LogicMath.Sin(angle) * distance / 1024 - 256;
                int y = this.GetY() + LogicMath.Cos(angle) * distance / 1024 - 256;

                LogicTile tile = this.GetTileMap().GetTile(x >> 9, y >> 9);

                if (tile == null || tile.IsFullyNotPassable())
                {
                    continue;
                }

                bool occupied = false;

                for (int j = 0; j < tile.GetGameObjectCount() && !occupied; j++)
                {
                    LogicGameObject gameObject = tile.GetGameObject(j);

                    switch (gameObject.GetGameObjectType())
                    {
                        case LogicGameObjectType.OBSTACLE:
                            occupied = ((LogicObstacle) gameObject).HasMaxTombstones();
                            break;
                        case LogicGameObjectType.BUILDING:
                        case LogicGameObjectType.TRAP:
                        case LogicGameObjectType.DECO:
                        case LogicGameObjectType.HERO_FLAG:
                            occupied = true;
                            break;
                    }
                }

                if (occupied)
                {
                    continue;
                }

                if (!this.m_level.CanAddTombstone(true))
                {
                    return;
                }

                LogicObstacle tombstone = (LogicObstacle) LogicGameObjectFactory.CreateGameObject(tombstoneData, this.m_level, this.m_villageType, this.m_stage);

                tombstone.SetInitialPosition(x & ~511, y & ~511);
                tombstone.SetTombstoneCount((distance <= radius / 2 ? random.Rand(8) : random.Rand(4) + 8) + 1);

                this.GetGameObjectManager().AddGameObject(tombstone, -1);
                added += 1;
            }
        }

        public bool IsConsideredAttackingSpell()
        {
            LogicSpellData data = this.GetSpellData();

            if (this.m_team != 0)
            {
                return false;
            }

            if (data.IsConsideredAttackingSpell(this.m_upgradeLevel, false))
            {
                return true;
            }

            if (!data.HasGraveyardCapability(this.m_upgradeLevel))
            {
                return false;
            }

            int unitHousing = 100 * data.GetGraveyardUnitHousing();

            return (this.m_usedGroundHousingPercent + unitHousing <= this.m_deadGroundHousingPercent || this.m_usedAirHousingPercent + unitHousing <= this.m_deadAirHousingPercent) &&
                   this.m_usedGroundHousingPercent + unitHousing + this.m_usedAirHousingPercent <= 100 * data.GetGraveyardHousing(this.m_upgradeLevel);
        }

        public bool GetHitsCompleted()
        {
            return this.m_hitsCompleted;
        }

        public bool IsDeployed()
        {
            return this.m_deployed;
        }

        public int GetTeam()
        {
            return this.m_team;
        }

        public void SetTeam(int team)
        {
            this.m_team = team;
        }

        public override bool IsStaticObject()
        {
            return false;
        }
    }
}
