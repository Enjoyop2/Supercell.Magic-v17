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
        private int m_value380; // The stealth time that the last unit found for cloning had.

        private readonly LogicVector2 m_randomOffset;
        private LogicCharacterData m_duplicateCharacterData;
        private LogicArrayList<LogicCharacter> m_duplicateCharacters;
        private LogicArrayList<LogicCharacter> m_duplicableCharacters;
        private LogicArrayList<LogicCharacter> m_value352; // The units that a recall spell has taken back.

        private LogicCharacter m_value440;
        private LogicGameObject m_value448;
        private LogicCharacterData m_value456;

        private int m_value396;
        private int m_value400;
        private int m_value404;
        private int m_value408;
        private int m_value412; // The number of attacks on a district that the spell has seen after the one it was cast in.
        private int m_value416; // The housing space that a recall spell can still take back.
        private int m_totalDamageBoostPercent;
        private int m_value424; // Housing of the dead ground units, in percent.
        private int m_value428; // Housing of the dead ground units that has been used up by the units of the graveyard, in percent.
        private int m_value432; // The same as m_value424 for air units.
        private int m_value436; // The same as m_value428 for air units.
        private int m_value464;
        private int m_value468;

        private bool m_hitsCompleted;
        private bool m_deployed;
        private bool m_preDeployEffectPlayed;
        private bool m_allowDestruction;
        private bool m_value323; // The spell is the area effect of a defensive building.
        private bool m_value324;
        private bool m_value326; // The spell comes from an earlier attack and has not been counted for this one.
        private bool m_value327; // The first hit is done.
        private bool m_value328;
        private bool m_value329; // The chained spell has not been cast yet.

        public LogicSpell(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
        {
            this.m_allowDestruction = true;
            this.m_randomOffset = new LogicVector2();
            this.m_playEffectOffsetX = 100;
            this.m_playEffectOffsetY = 100;
            this.m_duplicateHousingSpace = -1;
            this.m_value396 = -1;
            this.m_value404 = 2;
            this.m_value416 = -1;
            this.m_value464 = -1;
            this.m_value329 = this.GetSpellData().GetChainSpell() != null;
        }

        public void SetValue324(bool value)
        {
            this.m_value324 = value;
        }

        /// <summary>Whether the spell comes from the clan castle.</summary>
        public void SetValue328(bool value)
        {
            this.m_value328 = value;
        }

        /// <summary>The life time that the units of the spell inherit from the clone that cast it, -1 when no clone cast it.</summary>
        public void SetValue396(int value)
        {
            this.m_value396 = value;
        }

        /// <summary>What the spell affects: 0 air units, 1 ground units, 2 both.</summary>
        public void SetValue404(int value)
        {
            this.m_value404 = value;
        }

        /// <summary>How far above the ground the hits are shown.</summary>
        public void SetValue408(int value)
        {
            this.m_value408 = value;
        }

        public void SetValue440(LogicCharacter character)
        {
            this.m_value440 = character;
        }

        /// <summary>The only object that this spell affects, null when it affects everything in its radius.</summary>
        public LogicGameObject GetValue448()
        {
            return this.m_value448;
        }

        /// <summary>The clan castle troop that the spell brings.</summary>
        public void SetValue456(LogicCombatItemData data, int upgLevel, int count)
        {
            this.m_value456 = (LogicCharacterData) data;
            this.m_value464 = upgLevel;
            this.m_value468 = count;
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
            this.m_value323 = true;
            this.m_value324 = false;
        }

        public int GetUpgradeLevel()
        {
            return this.m_upgradeLevel;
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

            this.m_value352 = data.GetRecallHousing(upgLevel) >= 1 ? new LogicArrayList<LogicCharacter>() : null;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_duplicableCharacters = null;
            this.m_duplicateCharacters = null;
            this.m_value352 = null;
            this.m_duplicateCharacterData = null;
            this.m_value440 = null;
            this.m_value448 = null;
            this.m_value456 = null;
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

            if (this.m_value326)
            {
                this.m_value326 = false;
                this.m_value412 += 1;
            }

            if (!this.m_preDeployEffectPlayed)
            {
                int targetingRadius = data.GetTargetingRadius();

                if (targetingRadius >= 1)
                {
                    bool searchDead = data.GetResurrectHitpointPercentage(this.m_upgradeLevel) >= 1;
                    int ignoredTeam = data.GetBoostDefenders() ? 0 : 1;
                    int minDistance = 0x7FFFFFFF;

                    LogicGameObject closestTarget = null;
                    LogicVector2 position = new LogicVector2();
                    LogicArrayList<LogicGameObject> gameObjects = new LogicArrayList<LogicGameObject>();
                    LogicGameObjectFilter filter = new LogicGameObjectFilter();

                    filter.AddGameObjectType(LogicGameObjectType.BUILDING);
                    filter.AddGameObjectType(LogicGameObjectType.CHARACTER);

                    this.m_level.GetGameObjectManager().GetGameObjects(gameObjects, filter);

                    filter.Destruct();

                    for (int i = 0; i < gameObjects.Size(); i++)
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

                        if (combatComponent == null || combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null || building && gameObject.IsHidden())
                        {
                            continue;
                        }

                        LogicGamePlayUtil.GetClosestPointInObject(this.GetX(), this.GetY(), gameObject, position);

                        int distanceX = position.m_x - this.GetX();
                        int distanceY = position.m_y - this.GetY();

                        if (LogicMath.Abs(distanceX) < targetingRadius && LogicMath.Abs(distanceY) < targetingRadius)
                        {
                            int distance = distanceX * distanceX + distanceY * distanceY;

                            if (distance < targetingRadius * targetingRadius && distance < minDistance)
                            {
                                minDistance = distance;
                                closestTarget = gameObject;
                            }
                        }
                    }

                    if (closestTarget != null)
                    {
                        this.m_value448 = closestTarget;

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
                            ((LogicCharacter) closestTarget).SetValue395(true);
                        }
                    }
                }

                this.GetListener().PlayAttachedEffect(data.GetPreDeployEffect(this.m_upgradeLevel), 0);
                this.m_preDeployEffectPlayed = true;
            }

            if (this.m_value329)
            {
                LogicSpellData chainSpell = data.GetChainSpell();

                if (chainSpell != null)
                {
                    LogicSpell spell = (LogicSpell) LogicGameObjectFactory.CreateGameObject(chainSpell, this.m_level, this.m_villageType, this.m_stage);

                    spell.SetInitialPosition(this.GetX(), this.GetY());
                    spell.SetTeam(this.m_team);
                    spell.SetUpgradeLevel(LogicMath.Min(this.m_upgradeLevel, chainSpell.GetUpgradeLevelCount() - 1));

                    this.GetGameObjectManager().AddGameObject(spell, -1);
                    this.m_value329 = false;
                }
            }

            if (++this.m_deployTime < data.GetDeployTimeMS() * 60 / 1000)
            {
                return;
            }

            if (!this.m_deployed)
            {
                if (this.m_value448 != null || data.GetTargetingRadius() < 1)
                {
                    LogicEffectData deployEffect = data.GetDeployEffect(this.m_upgradeLevel);

                    if (this.m_value448 != null)
                    {
                        this.SetPositionXY(this.m_value448.GetMidX(), this.m_value448.GetMidY(), this.m_stage);

                        if (data.GetTargetedAgainEffect() != null)
                        {
                            LogicCombatComponent combatComponent = this.m_value448.GetCombatComponent();
                            int count = combatComponent.GetValue1272();
                            combatComponent.SetValue1272(count + 1);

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

                    // LogicSpell::subTick (0x100B29A30) plays both immediate layers on the selected target.
                    LogicGameObjectListener listener = (this.m_value448 ?? this).GetListener();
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

            if (this.m_team == 1 && this.m_level.GetGameMode().GetValue84() >= 0)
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
            // 0x100B2A214. A projectile can override both coordinates of the hit effect only.
            LogicVector2 hitOffset = this.m_value408 != 0 ? new LogicVector2(this.m_value408, this.m_value408) : this.m_randomOffset;
            this.GetListener()?.PlayEffect(data.GetHitEffect(this.m_upgradeLevel), hitOffset, 0);

            int offsetX = 0;
            int offsetY = 0;

            if (!data.GetRandomRadiusAffectsOnlyGfx())
            {
                offsetX = this.m_randomOffset.m_x;
                offsetY = this.m_randomOffset.m_y;
            }

            int hitX = this.GetX() + offsetX;
            int hitY = this.GetY() + offsetY;
            int radius = data.GetRadius(this.m_upgradeLevel);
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

                if ((data.GetBuildingDamagePermil(this.m_upgradeLevel) != 0 || data.GetTroopDamagePermil(this.m_upgradeLevel) != 0) && data.GetRadius(this.m_upgradeLevel) >= 1)
                {
                    this.m_value404 = 1;
                    this.ApplyEarthquake(hitX, hitY, null, this.m_team, null, 1, data.GetValue1012(), data.GetTroopDamagePermil(this.m_upgradeLevel) < 0);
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

                    if (minDamage != 0 && minDamage != damage && data.GetMinRadius() < radius)
                    {
                        this.m_level.AreaDamageFalloff(0, hitX, hitY, radius, damage, minDamage, data.GetMinRadius(), radius, data.GetPreferredTarget(),
                                                       100 * data.GetPreferredTargetDamageMod(), null, this.m_team, null, this.m_value404, data.GetValue1012(), 0, 0, 0, damage < 0,
                                                       data.GetHeroDamageMultiplier(), data.GetMaxUnitsHit(this.m_upgradeLevel), this, data.GetConeAngle(), this.m_value400,
                                                       data.GetHideImmunityVFX(), data.GetMinRadius());
                    }
                    else
                    {
                        this.m_level.AreaDamage(0, hitX, hitY, radius, damage, data.GetPreferredTarget(), 100 * data.GetPreferredTargetDamageMod(), null, this.m_team, null,
                                                this.m_value404, data.GetValue1012(), 0, 0, 0, damage < 0, data.GetHeroDamageMultiplier(),
                                                data.GetMaxUnitsHit(this.m_upgradeLevel), this, data.GetDamageTHPercent(), data.GetPauseCombatComponentMs(), data.GetConeAngle(),
                                                this.m_value400, data.GetHideImmunityVFX());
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
                    this.m_level.AreaPoison(hitX, hitY, radius, poisonDamage, null, 0, null, this.m_team, null, data.GetPoisonAffectAir() ? 2 : 1, data.GetValue1012(),
                                            poisonDamage < 0, data.GetHeroDamageMultiplier(), data.GetPoisonIncreaseSlowly(), data.GetAffectsSiegeMachines());
                }

                int speedBoost = data.GetSpeedBoost(this.m_upgradeLevel);
                int attackSpeedBoost = data.GetAttackSpeedBoost(this.m_upgradeLevel);
                int damageBoostPercent = data.GetDamageBoostPercent(this.m_upgradeLevel);

                if (speedBoost != 0 || attackSpeedBoost != 0 || damageBoostPercent != 0)
                {
                    bool linkedToPoison = data.GetBoostLinkedToPoison();
                    int boostTeam = data.GetBoostDefenders() ? this.m_team != 1 ? 1 : 0 : this.m_team;
                    int speedBoostType = linkedToPoison ? 3 : damageBoostPercent == 0 ? 1 : 0;

                    this.m_level.AreaBoost(hitX, hitY, radius, speedBoost, data.GetSpeedBoost2(this.m_upgradeLevel), damageBoostPercent, attackSpeedBoost,
                                           data.GetBoostTimeMS(this.m_upgradeLevel) / 16, boostTeam, linkedToPoison, data.GetAffectsSiegeMachines(), speedBoostType,
                                           linkedToPoison ? -1 : 0, this.m_value440);
                }

                if (data.GetJumpBoostMS(this.m_upgradeLevel) != 0 && this.m_team == 0)
                {
                    this.m_level.AreaJump(hitX, hitY, radius, data.GetJumpBoostMS(this.m_upgradeLevel), data.GetJumpHousingLimit(this.m_upgradeLevel), 0);
                }

                if (data.GetShrinkReduceSpeedRatio() != 0 || data.GetShrinkHitpointsRatio() != 0)
                {
                    this.m_level.AreaDoShrink(hitX, hitY, radius, data.GetShrinkReduceSpeedRatio(), data.GetShrinkHitpointsRatio(),
                                              1000 * LogicDataTables.GetGlobals().GetShrinkSpellDurationSeconds() / 64, this.m_team, data.GetAffectsSiegeMachines());
                }

                if (data.GetBuildingDamageBoostPercent(this.m_upgradeLevel) != 0)
                {
                    this.m_level.AreaBoostBuildings(hitX, hitY, radius, data.GetBuildingDamageBoostPercent(this.m_upgradeLevel), 0,
                                                    data.GetBoostTimeMS(this.m_upgradeLevel) * 60 / 1000, this.m_team != 1 ? 1 : 0, 0);
                }

                if (data.GetSummonTroopCount(this.m_upgradeLevel) != 0 && this.m_value396 != 0)
                {
                    this.SpawnUnit(hitX, hitY);
                }

                if (this.m_value456 != null && this.m_value468 >= 1)
                {
                    LogicCharacter character = this.SpawnSingleUnit(this.m_value456, hitX, hitY, this.m_value464);

                    if (character != null)
                    {
                        character.SetSpawnedFromAllianceCastle();
                        this.m_value468 -= 1;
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
                                     data.GetExtraHealthMax(this.m_upgradeLevel), time, this.m_value404);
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
                    LogicArrayList<LogicGameObject> buildings = this.m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

                    for (int i = 0, size = buildings.Size(); i < size; i++)
                    {
                        LogicGameObject building = buildings[i];

                        if (building.IsWall() && building.IsAlive() && building.GetHitpointComponent().GetTeam() != this.m_team)
                        {
                            int distanceX = building.GetMidX() - this.GetX();
                            int distanceY = building.GetMidY() - this.GetY();

                            if (distanceX * distanceX + distanceY * distanceY <= radius * radius)
                            {
                                building.GetHitpointComponent().CauseDamage(building.GetHitpointComponent().GetHitpoints(), 0, this);
                            }
                        }
                    }
                }

                if (data.GetRecallHousing(this.m_upgradeLevel) != 0 && radius >= 1)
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

                    if (this.m_value428 + this.m_value436 + unitHousing <= 100 * data.GetGraveyardHousing(this.m_upgradeLevel))
                    {
                        if (this.m_value428 + unitHousing <= this.m_value424)
                        {
                            this.SpawnSingleUnit(data.GetGraveyardGroundUnit(), hitX, hitY, -1);
                            this.m_value428 += unitHousing;
                        }

                        if (this.m_value436 + unitHousing <= this.m_value432)
                        {
                            this.SpawnSingleUnit(data.GetGraveyardAirUnit() ?? data.GetGraveyardGroundUnit(), hitX, hitY, -1);
                            this.m_value436 += unitHousing;
                        }
                    }
                }
            }

            if (!this.m_value327 && data.GetJumpBoostMS(this.m_upgradeLevel) != 0 && this.m_team == 0 && LogicDataTables.GetGlobals().UseWallWeightsForJumpSpell())
            {
                int spellTime = numberOfHits < 1 ? 0x40000000 : data.GetTimeBetweenHitsMS(this.m_upgradeLevel) * numberOfHits;

                spellTime -= LogicDataTables.GetGlobals().GetForgetTargetTime();

                LogicArrayList<LogicGameObject> buildings = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.BUILDING);

                for (int i = 0; i < buildings.Size(); i++)
                {
                    LogicGameObject building = buildings[i];

                    if (building.IsWall() && building.IsAlive())
                    {
                        int distanceX = this.GetX() - building.GetMidX();
                        int distanceY = this.GetY() - building.GetMidY();

                        if (LogicMath.Abs(distanceX) < radius && LogicMath.Abs(distanceY) < radius &&
                            distanceX * distanceX + distanceY * distanceY < radius * radius)
                        {
                            building.StartSpellTimer(spellTime);
                        }
                    }
                }

                LogicArrayList<LogicGameObject> obstacles = this.GetGameObjectManager().GetGameObjects(LogicGameObjectType.OBSTACLE);

                for (int i = 0; i < obstacles.Size(); i++)
                {
                    LogicGameObject obstacle = obstacles[i];

                    if (obstacle.IsJumpable())
                    {
                        int distanceX = this.GetX() - obstacle.GetMidX();
                        int distanceY = this.GetY() - obstacle.GetMidY();

                        if (LogicMath.Abs(distanceX) < radius && LogicMath.Abs(distanceY) < radius &&
                            distanceX * distanceX + distanceY * distanceY < radius * radius)
                        {
                            obstacle.StartSpellTimer(spellTime);
                        }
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

                this.m_level.AreaFreeze(this, offsetX, offsetY, freezeTime / 64, outerTimeReduction / 64, freezeTeam, data.GetFreezePercent(),
                                        data.GetDamage(this.m_upgradeLevel) > 0);
            }

            if (data.GetInvisibilityTime(this.m_upgradeLevel) != 0)
            {
                this.m_level.AreaInvisibility(this, offsetX, offsetY, data.GetInvisibilityTime(this.m_upgradeLevel) / 64);
            }

            if (data.GetResurrectHitpointPercentage(this.m_upgradeLevel) >= 1 && this.m_value448 != null &&
                this.m_value448.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                ((LogicCharacter) this.m_value448).Respawn(data.GetResurrectHitpointPercentage(this.m_upgradeLevel));
            }

            if (data.GetChangeTeamTime(this.m_upgradeLevel) != 0)
            {
                this.m_level.AreaEffect(this, offsetX, offsetY, data.GetChangeTeamTime(this.m_upgradeLevel), 1 - this.m_team, 2);
            }

            if (data.GetStunTimeMS(this.m_upgradeLevel) != 0)
            {
                this.m_level.AreaStun(hitX, hitY, radius, 15 * data.GetStunTimeMS(this.m_upgradeLevel) / 1000, this.m_team, this.m_value404,
                                      data.GetAffectsSiegeMachines(), data.GetValue1012());
            }

            if (data.GetGiveSpecialAbility() != null)
            {
                this.m_level.AreaGrantSpecialAbility(hitX, hitY, radius, data.GetGiveSpecialAbility(), data.GetGivenSpecialAbilityLevel(this.m_upgradeLevel), this.m_team,
                                                     data.GetAffectsSiegeMachines(), data.GetValue1012());
            }

            if (!this.m_value327 && data.GetCapitalAttackCount() >= 1 && !capitalScout)
            {
                this.m_level.UpdateBattleStatus();
            }

            this.m_value327 = true;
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

                if (this.m_value352 != null)
                {
                    unitsRecalled = this.m_value352.Size() != 0;

                    this.m_level.GetGameObjectManager().AddRecalledUnits(this.m_value352, this.m_value328);
                    this.m_value352 = null;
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

        public void ApplyEarthquake(int x, int y, LogicEffectData hitEffect, int team, LogicVector2 direction, int targetType, int immunityMask, bool healing)
        {
            LogicSpellData data = this.GetSpellData();
            LogicData preferredTarget = data.GetPreferredTarget();

            int radius = data.GetRadius(this.m_upgradeLevel);
            int troopDamagePermil = data.GetTroopDamagePermil(this.m_upgradeLevel);
            int buildingDamagePermil = data.GetBuildingDamagePermil(this.m_upgradeLevel);
            int executeHealthPermil = data.GetExecuteHealthPermil(this.m_upgradeLevel);
            int maxUnitsHit = data.GetMaxUnitsHit(this.m_upgradeLevel);
            int damageDirection = troopDamagePermil + 2 * buildingDamagePermil;
            int hits = 0;

            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.HITPOINT);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject gameObject = hitpointComponent.GetParent();

                if (gameObject.IsHidden() || hitpointComponent.GetHitpoints() == 0)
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

                int targetX;
                int targetY;

                if (gameObject.GetMovementComponent() != null || gameObject.IsFlying())
                {
                    if (gameObject.IsFlying() ? targetType == 1 : targetType == 0)
                    {
                        continue;
                    }

                    targetX = gameObject.GetMidX();
                    targetY = gameObject.GetMidY();
                }
                else
                {
                    targetX = LogicMath.Clamp(x, gameObject.GetX(), gameObject.GetX() + (gameObject.GetWidthInTiles() << 9) - 1);
                    targetY = LogicMath.Clamp(y, gameObject.GetY(), gameObject.GetY() + (gameObject.GetHeightInTiles() << 9) - 1);
                }

                int distanceX = x - targetX;
                int distanceY = y - targetY;

                if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius || distanceX * distanceX + distanceY * distanceY >= radius * radius)
                {
                    continue;
                }

                if (immune)
                {
                    hitpointComponent.SetValue280(10);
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

                if (damagePermil == 0)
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

                if (maxUnitsHit != 0 && maxUnitsHit < hits)
                {
                    return;
                }

                hits += 1;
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

            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            int radius = this.GetSpellData().GetRadius(this.m_upgradeLevel);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject gameObject = components[i].GetParent();

                if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) gameObject;
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                if (hitpointComponent == null || this.m_team != 1 && hitpointComponent.GetTeam() != 0 || !character.IsAlive() || character.IsHero() ||
                    character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                {
                    continue;
                }

                LogicCharacterData characterData = character.GetCharacterData();

                if (characterData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE ||
                    characterData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
                {
                    continue;
                }

                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (combatComponent != null && combatComponent.GetValue1288() != null || characterData.GetHousingSpace() > this.m_duplicateHousingSpace ||
                    this.m_duplicableCharacters.IndexOf(character) != -1)
                {
                    continue;
                }

                int distanceX = character.GetX() - this.GetX();
                int distanceY = character.GetY() - this.GetY();

                if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && distanceX * distanceX + distanceY * distanceY < radius * radius)
                {
                    this.m_duplicateCharacterData = characterData;
                    this.m_duplicateCharacterUpgradeLevel = character.GetUpgradeLevel();
                    this.m_value380 = character.GetStealthTime();
                    this.m_duplicableCharacters.Add(character);

                    character.GetListener().PlayEffect(LogicDataTables.GetEffectByName("Clone_Unit_For_Cloning_Selected", null));
                }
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
                       this.CloneACharacter(this.m_duplicateCharacterData, this.m_duplicateCharacterUpgradeLevel, this.m_value380);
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
                int totalSpawnDuration = -(firstGroupSize * spawnDuration);

                for (int j = 0, angle = startAngle; j < unitsToSpawn; j++, angle += 150, totalSpawnDuration += spawnDuration)
                {
                    LogicVector2 position = new LogicVector2();

                    if (characterData.IsFlying())
                    {
                        position.Set(x + LogicMath.GetRotatedX(characterData.GetSecondarySpawnOffset(), 0, angle),
                                     y + LogicMath.GetRotatedY(characterData.GetSecondarySpawnOffset(), 0, angle));
                    }
                    else if (!this.GetTileMap().GetNearestPassablePosition(this.GetX(), this.GetY(), position,
                                                                                    this.m_level.GetValue1296() != null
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

                    int radius = data.GetRadius(this.m_upgradeLevel);
                    int distance = radius / 3 + random.Rand(2 * radius / 3);

                    position.Set(LogicMath.Cos(angle) * distance / 1024, LogicMath.Sin(angle) * distance / 1024);

                    int pushBackTime = 2 * distance / (3 * LogicMath.Max(character.GetCharacterData().GetPushbackSpeed(), 1));
                    int spawnDelay = totalSpawnDuration / unitsToSpawn + pushBackTime;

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

                    if (this.m_value396 >= 1)
                    {
                        character.SetIsClonedUnit(true, this.m_value396);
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
                                                                            this.m_level.GetValue1296() != null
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

        public void ApplyGrowth(int x, int y, int radius, int team, int permil, int minHitpoints, int maxHitpoints, int time, int targetType)
        {
            int maxUnitsHit = this.GetSpellData().GetMaxUnitsHit(this.m_upgradeLevel);
            int hits = 0;

            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.HITPOINT);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject gameObject = hitpointComponent.GetParent();

                if (gameObject.IsHidden() || hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() != team || gameObject.GetMovementComponent() == null ||
                    this.m_value440 == gameObject || (gameObject.IsFlying() ? targetType == 1 : targetType == 0))
                {
                    continue;
                }

                int distanceX = x - gameObject.GetMidX();
                int distanceY = y - gameObject.GetMidY();

                if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius || distanceX * distanceX + distanceY * distanceY >= radius * radius)
                {
                    continue;
                }

                hitpointComponent.ScaleMaxHealth(permil, 100 * minHitpoints, 100 * maxHitpoints, time);

                if (maxUnitsHit != 0 && maxUnitsHit < hits)
                {
                    return;
                }

                hits += 1;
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
            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicMovementComponent movementComponent = (LogicMovementComponent) components[i];
                LogicGameObject gameObject = movementComponent.GetParent();
                LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                if (gameObject.IsHidden() || movementComponent.IsUnderground() || movementComponent.GetMovementSystem().IsPushed() || hitpointComponent == null ||
                    hitpointComponent.GetHitpoints() == 0 || hitpointComponent.GetTeam() == this.m_team)
                {
                    continue;
                }

                int distanceX = x - gameObject.GetMidX();
                int distanceY = y - gameObject.GetMidY();

                if (distanceX * distanceX + distanceY * distanceY >= radius * radius)
                {
                    continue;
                }

                force.Set(distanceX, distanceY);

                int distance = force.GetLength();
                int forcePercent = innerForcePercent;
                int forceTier = 1;
                bool air = false;

                if (gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacterData characterData = ((LogicCharacter) gameObject).GetCharacterData();

                    forceTier = characterData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE
                        ? LogicDataTables.GetGlobals().GetTornadoSiegeForceTier()
                        : (characterData.GetHousingSpace() - 1) / 3;
                    air = characterData.IsFlying();
                }

                if (distance > innerRadius)
                {
                    forcePercent = (100 - 100 * (distance - innerRadius) / (radius - innerRadius)) * (innerForcePercent - outerForcePercent) / 100 + outerForcePercent;
                    force.Normalize(LogicMath.Max(distance - approach, 16));
                }

                force.Rotate(rotation);
                force.Set(distanceX - force.m_x, distanceY - force.m_y);
                force.Normalize((data.GetTornadoForce(forceTier, this.m_upgradeLevel, air) << 9) / 100 * forcePercent / 100);

                movementComponent.GetMovementSystem().SetForce(force, time, 20);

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

            if (this.m_value416 < 0)
            {
                this.m_value416 = data.GetRecallHousing(this.m_upgradeLevel);
            }

            int radius = data.GetRadius(this.m_upgradeLevel);

            LogicArrayList<LogicCharacter> characters = new LogicArrayList<LogicCharacter>();
            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            for (int i = 0, size = components.Size(); i < size; i++)
            {
                LogicGameObject gameObject = components[i].GetParent();

                if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) gameObject;
                LogicCharacterData characterData = character.GetCharacterData();
                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (hitpointComponent == null || this.m_team != 1 && hitpointComponent.GetTeam() != 0 || !character.IsAlive() || combatComponent == null ||
                    characterData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE || combatComponent.GetValue1288() != null ||
                    character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
                {
                    continue;
                }

                if (character.IsPet())
                {
                    LogicSpecialAbilityComponent specialAbilityComponent = character.GetSpecialAbilityComponent();

                    if (((LogicPetData) characterData).GetRecallWithMaster() && combatComponent.GetMaster() != null ||
                        specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
                    {
                        continue;
                    }
                }

                if (characterData.GetHousingSpace() > this.m_value416)
                {
                    continue;
                }

                int distanceX = character.GetX() - this.GetX();
                int distanceY = character.GetY() - this.GetY();

                if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && distanceX * distanceX + distanceY * distanceY < radius * radius)
                {
                    int index = characters.Size();

                    for (; index > 0; index--)
                    {
                        LogicCharacter previous = characters[index - 1];

                        if (previous.GetCharacterData().GetHousingSpace() > characterData.GetHousingSpace() ||
                            previous.GetCharacterData().GetHousingSpace() == characterData.GetHousingSpace() && previous.GetGlobalID() <= character.GetGlobalID())
                        {
                            break;
                        }
                    }

                    characters.Add(index, character);
                }
            }

            if (characters.Size() < 1)
            {
                return;
            }

            int numberOfHits = data.GetNumberOfHits(this.m_upgradeLevel);
            int housingPerHit = (numberOfHits + data.GetRecallHousing(this.m_upgradeLevel) - 1) / numberOfHits;
            int recalledHousing = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];

                int housingSpace = character.GetCharacterData().GetHousingSpace();

                if (housingSpace > this.m_value416)
                {
                    continue;
                }

                this.m_value416 -= housingSpace;

                // LogicSpell::recallUnits (0x100B2C8E4).
                character.GetListener().PlayEffect(LogicEffectData.GetRecall(), (0, 0, LogicMath.Max(character.GetTargetedEffectOffset(), 0)), 0);
                character.SetRecalled();
                this.m_value352.Add(character);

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
                            pet.SetRecalled();
                            this.m_value352.Add(pet);
                            break;
                        }
                    }
                }

                character.GetSpecialAbilityComponent()?.HandleRecallActivationEffect(false);
                recalledHousing += housingSpace;
                character.GetListener().OnRecalled();

                if (recalledHousing >= housingPerHit || this.m_value416 < characters[characters.Size() - 1].GetCharacterData().GetHousingSpace())
                {
                    break;
                }
            }
        }

        public void EnslaveUnits(LogicCharacter character)
        {
            LogicArrayList<LogicComponent> components = this.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            int radius = this.GetSpellData().GetRadius(this.m_upgradeLevel);

            for (int i = 0, size = character != null ? 1 : components.Size(); i < size; i++)
            {
                LogicGameObject gameObject = character ?? components[i].GetParent();

                if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter unit = (LogicCharacter) gameObject;
                LogicHitpointComponent hitpointComponent = unit.GetHitpointComponent();
                LogicCombatComponent combatComponent = unit.GetCombatComponent();

                if (hitpointComponent == null || this.m_team != 1 && hitpointComponent.GetTeam() != 0 || !unit.IsAlive() || combatComponent == null ||
                    unit.GetCharacterData().GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE || combatComponent.GetValue1288() != null ||
                    unit.GetSpawnDelay() > 0 || unit.GetSpawnIdleTime() > 0 || combatComponent.GetMaster() != null || unit.GetCombatComponentData().GetDamage(0) < 0 ||
                    combatComponent.GetFightWithGroups() || unit.IsPet())
                {
                    continue;
                }

                if (combatComponent.GetPreferredTarget() is LogicBuildingClassData buildingClassData && buildingClassData.IsWall())
                {
                    continue;
                }

                int distanceX = unit.GetX() - this.GetX();
                int distanceY = unit.GetY() - this.GetY();

                if (LogicMath.Abs(distanceX) <= radius && LogicMath.Abs(distanceY) <= radius && unit != this.m_value440 &&
                    distanceX * distanceX + distanceY * distanceY < radius * radius)
                {
                    combatComponent.SetMaster(this.m_value440, 0, true);
                }
            }
        }

        // LogicSpell::getRemainingTimeEstimate (0x100B2D1D0). Both clocks count sub-ticks.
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
                this.m_value400 = direction.GetAngle();
            }
        }

        public void SetDirection(int angle)
        {
            this.m_value400 = angle;
        }

        public override bool ShouldDestruct()
        {
            if (!this.m_allowDestruction)
            {
                return false;
            }

            if (this.m_value323)
            {
                return this.m_value324;
            }

            if (this.m_duplicateHousingSpace == 0 || !this.m_level.IsInCombatState() && !this.m_level.IsCapitalScout())
            {
                return true;
            }

            int numberOfHits = this.GetSpellData().GetNumberOfHits(this.m_upgradeLevel);

            return numberOfHits >= 1 && this.m_hitCount >= numberOfHits;
        }

        /// <summary>v17.360.13 LogicSpell::canPersist (0x100B2D154): whether the spell stays on the district for the next attack.</summary>
        public bool CanPersist()
        {
            return this.m_value412 < this.GetSpellData().GetCapitalAttackCount() && this.GetSpellData().GetNumberOfHits(this.m_upgradeLevel) <= 0 && !this.m_hitsCompleted &&
                   !this.m_value323 && this.m_allowDestruction;
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            // v17.360.13 LogicSpell::saveSnapShot (0x100B2D378)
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

            if (this.m_value400 != 0)
            {
                jsonObject.Put("dir", new LogicJSONNumber(this.m_value400));
            }

            LogicSpell.SaveState(jsonObject, "aff", this.m_value404);

            if (this.m_value408 != 0)
            {
                jsonObject.Put("hito", new LogicJSONNumber(this.m_value408));
            }

            LogicSpell.SaveState(jsonObject, "acnt", this.m_value412);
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
            // v17.360.13 LogicSpell::loadSnapShot (0x100B2D658)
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
            this.m_value400 = LogicJSONHelper.GetInt(jsonObject, "dir", 0);
            this.m_value404 = LogicJSONHelper.GetInt(jsonObject, "aff", 0);
            this.m_value408 = LogicJSONHelper.GetInt(jsonObject, "hito", 0);
            this.m_value412 = LogicJSONHelper.GetInt(jsonObject, "acnt", 0);

            this.m_deployed = this.m_deployTime >= this.GetSpellData().GetDeployTimeMS() * 60 / 1000;
            this.m_preDeployEffectPlayed = true;
            this.m_value326 = true;
        }

        public override void LoadingFinished()
        {
            // v17.360.13 LogicSpell::loadingFinished (0x100B2D9F8)
            base.LoadingFinished();

            if (this.m_value326 && this.m_deployed)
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
            int distance = 75 * this.GetSpellData().GetRadius(this.m_upgradeLevel) / 100 * (tick % 100) / 100;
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

            if (this.m_duplicateHousingSpace < characterData.GetHousingSpace())
            {
                return false;
            }

            this.m_duplicateHousingSpace -= characterData.GetHousingSpace();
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

            if (this.m_value352 != null)
            {
                for (int i = 0; i < this.m_value352.Size(); i++)
                {
                    if (this.m_value352[i] == gameObject)
                    {
                        this.m_value352.Remove(i);
                        break;
                    }
                }
            }

            if (this.m_value440 == gameObject)
            {
                this.m_value440 = null;
            }

            if (this.m_value448 == gameObject)
            {
                this.m_value448 = null;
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

            if ((data.GetValue1012() & character.GetCharacterData().GetImmunityType()) != 0 || data.GetInvisibilityTime(this.m_upgradeLevel) == 0)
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

            int radius = data.GetRadius(this.m_upgradeLevel);

            if (distanceX * distanceX + distanceY * distanceY < radius * radius)
            {
                character.SetStealthTime(stealthTime);
                character.SetValue269(false);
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
                    this.m_value432 += defenseBonus;
                }
                else
                {
                    this.m_value424 += defenseBonus;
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
                tombstone.SetValue312((distance <= radius / 2 ? random.Rand(8) : random.Rand(4) + 8) + 1);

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

            return (this.m_value428 + unitHousing <= this.m_value424 || this.m_value436 + unitHousing <= this.m_value432) &&
                   this.m_value428 + unitHousing + this.m_value436 <= 100 * data.GetGraveyardHousing(this.m_upgradeLevel);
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
