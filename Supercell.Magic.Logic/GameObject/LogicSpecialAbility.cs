namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject.Listener;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicSpecialAbility
    {
        private readonly LogicSpecialAbilityData m_data;
        private readonly LogicGameObject m_parent;
        private readonly LogicCombatComponent m_combatComponent;
        private readonly LogicHitpointComponent m_hitpointComponent;
        private readonly LogicSpecialAbilityComponent m_specialAbilityComponent;
        private readonly LogicRandom m_random;

        private LogicSpecialAbilityCombatData m_combatData;
        private LogicGameObject m_sourceObject;
        private LogicSpell m_auraSpell;
        private LogicGameObject m_activationTarget;
        private LogicGameObjectFilter m_proximityFilter;

        private int m_absorbedDamage;
        private bool m_burstArmed;
        private int m_level;
        private bool m_targetDroppedBeforeActivation;
        private bool m_healedOnActivation;
        private bool m_equipmentHealApplied;
        private bool m_active;
        private bool m_activationPending;
        private bool m_deactivationPending;
        private bool m_placeCommandReceived;
        private bool m_masterDied;
        private bool m_activatedFromGameSystem;
        private bool m_becameTargetable;
        private bool m_processingDeath;
        private bool m_value203;
        private bool m_value204;

        private LogicArrayList<LogicGameObject> m_penetratedTargets;
        private LogicArrayList<LogicCharacter> m_recalledUnits;
        private LogicArrayList<LogicGameObject> m_reflectTargets;
        private LogicArrayList<int> m_reflectTimes;

        private int m_lastInputTime;
        private int m_lastTargetingResetTime;
        private int m_elapsedTime;
        private int m_activationDuration;
        private int m_lastDeactivationTime;
        private int m_lastActivationTime;
        private int m_cooldownStartTime;
        private int m_hitpointsAtActivation;
        private int m_hitsAtActivation;
        private int m_receivedHitsAtActivation;
        private int m_activationCount;
        private int m_activationWaitStartTime;
        private int m_deactivationWaitStartTime;
        private int m_lastSpawnInterval;
        private int m_lastRegenInterval;
        private int m_spawnedTroopCount;
        private int m_damageTaken;
        private int m_deadFriendlyHousingSpace;
        private int m_activationCriteriaMask;
        private int m_deactivationCriteriaMask;
        private int m_proximityState;

        public LogicSpecialAbility(LogicSpecialAbilityData data, LogicSpecialAbilityCombatData combatData, LogicSpecialAbilityComponent specialAbilityComponent, int level)
        {
            this.m_lastInputTime = -1;
            this.m_lastTargetingResetTime = -1;
            this.m_lastActivationTime = -1;
            this.m_lastSpawnInterval = -1;
            this.m_lastRegenInterval = -1;

            this.m_random = new LogicRandom();
            this.m_data = data;
            this.m_combatData = combatData;
            this.m_parent = specialAbilityComponent.GetParent();
            this.m_combatComponent = this.m_parent.GetCombatComponent();
            this.m_hitpointComponent = this.m_parent.GetHitpointComponent();
            this.m_specialAbilityComponent = specialAbilityComponent;
            this.m_level = level;

            this.InitializeActivationCriteria();
            this.InitializeDeactivationCriteria();
            this.m_random.SetIteratedRandomSeed(this.m_parent.GetGlobalID());
        }

        public void InitializeActivationCriteria()
        {
            if (this.m_data.GetActiveAfterTime(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x1;
            }

            if (this.m_data.GetActiveAfterPlayerInput(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x2;
            }

            if (this.m_data.GetActiveAfterTakingDamage(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x4;
            }

            if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x8;
            }

            if (this.m_data.GetActiveAfterNumHits(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x10;
            }

            if (this.m_data.GetActivateAfterNumReceivedHits(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x20;
            }

            if (this.m_data.GetActiveAfterPlaceCommand(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x40;
            }

            if (this.m_data.GetActiveOnDeath(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x80;
            }

            if (this.m_data.GetActiveOnMasterDeath(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x100;
            }

            if (this.m_data.GetActivateFromGameSystem(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x200;
            }

            if (this.m_data.GetActiveOnBattleBegin(this.m_level) || this.m_data.GetActiveAfterBattleBegin(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x400;
            }

            if (this.m_data.GetActiveAfterFriendlyHousingSpaceDied(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x800;
            }

            if (this.m_data.GetActiveAfterTimeTargeting(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x1000;
            }

            if (this.m_data.GetActiveOnBecomingTargetable(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x2000;
            }

            if (this.m_data.GetActiveWhileAlive(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x8000;
            }

            if (this.m_data.GetActiveAfterNumBuildingsDestroyed(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x10000;
            }

            if (this.m_data.GetActivateAfterHomeBuildingDies(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x20000;
            }

            if (this.m_data.GetActiveOnAttackBegin(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x40000;
            }

            if (this.m_data.GetActiveOnUnderground(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x80000;
            }

            if (this.m_data.GetProximityRadius(this.m_level) >= 1 || this.m_data.GetProximityDeactivateRadius(this.m_level) >= 1)
            {
                this.m_activationCriteriaMask |= 0x100000;
            }

            if (this.m_data.GetActivateAfterTownHallDies(this.m_level))
            {
                this.m_activationCriteriaMask |= 0x200000;
            }
        }

        public void InitializeDeactivationCriteria()
        {
            if (this.m_data.GetDeactivateAfterTime(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x1;
            }

            if (this.m_data.GetDeactivateAfterTime(this.m_level) < 0)
            {
                this.m_deactivationCriteriaMask |= 0x20;
            }

            if (this.m_data.GetDeactivateAfterTakingDamage(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x4;
            }

            if (this.m_data.GetDeactivateAfterNumberOfHits(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x2;
            }

            if (this.m_data.GetDeactivateAfterNumReceivedHits(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x10;
            }

            if (this.m_data.GetDeactivateAfterPlayerInput(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x8;
            }

            if (this.m_data.GetDeactivateAfterMasterDies(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x40;
            }

            if (this.m_data.GetDeactivateFromGameSystem(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x100;
            }

            if (this.m_data.GetDeactivateAfterTimeTargeting(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x200;
            }

            if (this.m_data.GetDeactivateAfterTargetingTimeReset(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x400;
            }

            if (this.m_data.GetDeactivateWhenAllSpawnsDone(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x80;
            }

            if (this.m_data.GetDeactivateAfterNumBuildingsDestroyed(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x1000;
            }

            if (this.m_data.GetDeactivateAfterHomeBuildingDies(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x2000;
            }

            if (this.m_data.GetDeactivateFromBecomingTargetable(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x4000;
            }

            if (this.m_data.GetDeactivateOnDeath(this.m_level))
            {
                this.m_deactivationCriteriaMask |= 0x8000;
            }

            if (this.m_data.GetDeactivateAfterHousingSpaceDeployed(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x10000;
            }

            if (this.m_data.GetProximityRadius(this.m_level) >= 1 || this.m_data.GetProximityDeactivateRadius(this.m_level) >= 1)
            {
                this.m_deactivationCriteriaMask |= 0x20000;
            }
        }

        public LogicSpecialAbilityData GetData()
        {
            return this.m_data;
        }

        public LogicSpecialAbilityCombatData GetCombatData()
        {
            return this.m_combatData;
        }

        public int GetLevel()
        {
            return this.m_level;
        }

        public void SetLevel(int level)
        {
            this.m_level = level;
            this.m_combatData = this.m_data.GetCombatData(level);
            this.m_proximityFilter = null;
        }

        public bool HasProximityCriteria()
        {
            return (this.m_activationCriteriaMask & 0x100000) != 0 || (this.m_deactivationCriteriaMask & 0x20000) != 0;
        }

        public int GetProximityRadius()
        {
            return this.m_data.GetMaxProximityRadius(this.m_level, this.m_active);
        }

        public void ResetProximity()
        {
            this.m_proximityState = 0;
        }

        public void UpdateProximity(LogicArrayList<LogicGameObject> characters)
        {
            int radius = this.GetProximityRadius();

            if (radius <= 0)
            {
                this.m_proximityState = 0;
                return;
            }

            this.InitializeProximityFilter();
            this.m_proximityState = 1;

            int x = this.m_parent.GetMidX();
            int y = this.m_parent.GetMidY();
            int group = this.m_data.GetProximityIgnoreSquadMembers(0) && this.m_parent is LogicCharacter parent ? parent.m_deploymentGroup : -1;
            string altitude = this.m_data.GetProximityAltitude(0);

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) characters[i];

                if (group >= 0 && character.m_deploymentGroup == group)
                {
                    continue;
                }

                bool altitudeAllowed = altitude switch
                {
                    "AirAndGround" => true,
                    "Air" => character.IsFlying(),
                    "Ground" => !character.IsFlying(),
                    "SameAsSelf" => character.IsFlying() == this.m_parent.IsFlying(),
                    _ => false
                };

                int distanceX = character.GetX() - x;
                int distanceY = character.GetY() - y;

                if (altitudeAllowed && distanceX * distanceX + distanceY * distanceY < radius * radius && this.m_proximityFilter.TestGameObject(character))
                {
                    this.m_proximityState = 2;
                    return;
                }
            }
        }

        private void InitializeProximityFilter()
        {
            if (this.m_proximityFilter == null)
            {
                this.m_proximityFilter = new LogicGameObjectFilter();
                this.m_proximityFilter.AddGameObjectType(LogicGameObjectType.CHARACTER);
                this.m_proximityFilter.SetValidTargetOnly(true);
                this.m_proximityFilter.SetHitpointComponentOnly(true);
                this.m_proximityFilter.SetExcludeUndergroundAndGarrisonedUnits(!this.m_data.GetProximityDetectsUntargetable(0));
                this.m_proximityFilter.SetExcludeInvisible(!this.m_data.GetProximityDetectsInvisible(0));
                this.m_proximityFilter.SetExcludeMovementOverride(!this.m_data.GetProximityDetectsDashing(0));
                this.m_proximityFilter.SetCanOpenClanCastleOnly(this.m_data.GetProximityRequiresCanOpenCC(0));

                switch (this.m_data.GetProximityTeam(0))
                {
                    case "Ally":
                        this.m_proximityFilter.PassFriendlyOnly(this.m_parent);
                        this.m_proximityFilter.AddIgnoreObject(this.m_parent);
                        this.m_proximityFilter.IgnoreUnitsOfMaster(this.m_parent);
                        this.m_proximityFilter.SetMovementComponentOnly(true);
                        this.m_proximityFilter.SetCombatComponentOnly(true);
                        break;
                    case "Any":
                        break;
                    default:
                        this.m_proximityFilter.PassEnemyOnly(this.m_parent);
                        break;
                }
            }
        }

        public bool IsActive()
        {
            return this.m_active;
        }

        public LogicGameObject GetSourceObject()
        {
            return this.m_sourceObject;
        }

        public void SetSourceObject(LogicGameObject gameObject)
        {
            this.m_sourceObject = gameObject;
        }

        public bool IsHealedOnActivation()
        {
            return this.m_healedOnActivation;
        }

        public bool IsActivationPending()
        {
            return this.m_activationPending;
        }

        public int GetElapsedTime()
        {
            return this.m_elapsedTime;
        }

        public int GetLastActivationTime()
        {
            return this.m_lastActivationTime;
        }

        public int GetCooldownStartTime()
        {
            return this.m_cooldownStartTime;
        }

        public void SetCooldownStartTime(int value)
        {
            this.m_cooldownStartTime = value;
        }

        public int GetActivationCount()
        {
            return this.m_activationCount;
        }

        public void SetActivationCount(int value)
        {
            this.m_activationCount = value;
        }

        internal bool CanBeActivatedByPlayer()
        {
            int max = this.m_data.GetMaxActivations(this.m_level);
            return (max == 0 || this.m_activationCount < max) && this.m_data.GetActiveAfterPlayerInput(0);
        }

        internal bool HealOnAbilityActivation()
        {
            if (this.m_equipmentHealApplied || this.m_data.GetActiveAfterPlayerInput(this.m_level) || !(this.m_parent is LogicCharacter character))
                return false;

            this.m_equipmentHealApplied = true;
            return character.HealOnAbilityActivation(this.m_data);
        }

        public bool ShouldBeActive()
        {
            if (this.m_data.IsPlaceholder())
            {
                return false;
            }

            if (this.m_active)
            {
                bool allCriteriaMet = true;
                bool anyCriteriaMet = false;

                for (int i = 0; i <= 17; i++)
                {
                    if ((this.m_deactivationCriteriaMask & (1 << i)) != 0)
                    {
                        bool criteriaMet = this.IsDeactivationCriteriaMet(i);

                        allCriteriaMet &= criteriaMet;
                        anyCriteriaMet |= criteriaMet;
                    }
                }

                bool hasCriteria = this.m_deactivationCriteriaMask != 0;

                if (this.m_combatData.HasProperty(69))
                {
                    bool stopped = !this.m_combatComponent.IsMovementOverrideActive() || this.m_parent.GetMovementComponent().GetMovementSystem().NotMoving() ||
                                   this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter) this.m_parent).GetRecalled() &&
                                   !((LogicCharacter) this.m_parent).IsRedeploying();

                    allCriteriaMet &= stopped;
                    anyCriteriaMet |= stopped;
                    hasCriteria = true;
                }

                int limit = this.m_data.GetAbsorbChargeMax(this.m_level);
                if (limit > 0)
                {
                    bool full = 100 * this.m_absorbedDamage / limit > 99;
                    allCriteriaMet &= full;
                    anyCriteriaMet |= full;
                }

                if ((hasCriteria || limit > 0) && (this.m_data.GetDeactivateWhenAnyCriteriaMet(this.m_level) ? anyCriteriaMet : allCriteriaMet))
                {
                    return false;
                }
            }
            else if (!this.IsActivationCriteriaMet())
            {
                return false;
            }

            if (this.m_sourceObject != null && !this.m_sourceObject.IsAlive())
            {
                this.m_sourceObject = null;
                return false;
            }

            return true;
        }

        public bool IsActivationCriteriaMet()
        {
            if (this.m_parent.IsHero() && !this.m_parent.IsAlive() && (this.m_activationCriteriaMask & 0x80) == 0)
            {
                return false;
            }

            for (int i = 0; i <= 21; i++)
            {
                if ((this.m_activationCriteriaMask & (1 << i)) != 0 && !this.IsActivationCriteriaMet(i))
                {
                    return false;
                }
            }

            int maxActivations = this.m_data.GetMaxActivations(this.m_level);

            if (this.m_activationCount >= maxActivations && maxActivations != 0)
            {
                return false;
            }

            return this.m_activationCount == 0 || this.m_data.GetActivationCooldown(this.m_level) - this.m_elapsedTime + this.m_cooldownStartTime < 1;
        }

        public bool IsDeactivationCriteriaMet(int criteria)
        {
            switch (criteria)
            {
                case 0:
                    return this.m_elapsedTime - this.m_lastActivationTime >= this.m_data.GetDeactivateAfterTime(this.m_level);
                case 1:
                    return this.m_combatComponent != null &&
                           this.m_combatComponent.GetHitCount() - this.m_hitsAtActivation >= this.m_data.GetDeactivateAfterNumberOfHits(this.m_level);
                case 2:
                    return this.m_hitpointsAtActivation - this.m_hitpointComponent.GetHitpoints() >= this.m_data.GetDeactivateAfterTakingDamage(this.m_level);
                case 3:
                    return this.m_elapsedTime == this.m_lastInputTime;
                case 4:
                    return this.m_hitpointComponent.GetReceivedHitCount() - this.m_receivedHitsAtActivation >= this.m_data.GetDeactivateAfterNumReceivedHits(this.m_level);
                case 5:
                    return true;
                case 6:
                    LogicGameObject master = this.m_parent.GetCombatComponent().GetMaster();
                    return master == null || !master.IsAlive();
                case 7:
                    return this.m_combatData.GetTroopCount() <= this.m_spawnedTroopCount;
                case 8:
                    return !this.m_activatedFromGameSystem;
                case 9:
                    return this.m_combatComponent != null && this.m_combatComponent.GetDamageTime() >= this.m_data.GetDeactivateAfterTimeTargeting(this.m_level);
                case 10:
                    return this.m_elapsedTime == this.m_lastTargetingResetTime;
                case 12:
                    return this.m_parent.GetLevel() != null &&
                           this.m_parent.GetLevel().GetDestroyedBuildingCount() >= this.m_data.GetDeactivateAfterNumBuildingsDestroyed(this.m_level);
                case 13:
                    LogicGameObject homeBuilding = this.m_parent.GetMovementComponent()?.GetBaseBuilding();
                    return homeBuilding != null && !homeBuilding.IsAlive();
                case 14:
                    return this.m_combatComponent.GetUndergroundTime() <= 0 && this.m_combatComponent.GetDefenceUnitProductionBuilding() == null;
                case 15:
                    return this.m_processingDeath || this.m_hitpointComponent != null && this.m_hitpointComponent.GetHitpoints() < 1;
                case 16:
                    LogicBattleLog battleLog = this.m_parent.GetLevel()?.GetBattleLog();
                    return battleLog != null && battleLog.GetDeployedUnitHousingSpace() >= this.m_data.GetDeactivateAfterHousingSpaceDeployed(this.m_level);
                case 17:
                    return this.m_proximityState != (this.m_data.GetProximityActivateOnAbsence(0) ? 1 : 2);
                default:
                    return false;
            }
        }

        public bool IsActivationCriteriaMet(int criteria)
        {
            return this.CheckActivationCriteria(criteria) && (!this.m_data.GetDontActivateWhenDead(this.m_level) || this.m_parent.IsAlive());
        }

        private bool CheckActivationCriteria(int criteria)
        {
            LogicLevel level = this.m_parent.GetLevel();

            switch (criteria)
            {
                case 0:
                    return this.m_elapsedTime - this.m_lastDeactivationTime >= this.m_data.GetActiveAfterTime(this.m_level);
                case 1:
                    return this.m_elapsedTime == this.m_lastInputTime;
                case 2:
                    int damage = this.m_data.GetActiveAfterTakingDamage(this.m_level);
                    return this.m_damageTaken >= damage + damage * this.m_activationCount;
                case 3:
                    return this.m_parent.IsHero() && ((LogicCharacter) this.m_parent).GetAbilityExtraPowerLevel() == this.m_data.GetActiveOnExtraPowerLevel(this.m_level) - 1;
                case 4:
                    return this.m_combatComponent != null &&
                           this.m_combatComponent.GetHitCount() - this.m_hitsAtActivation >= this.m_data.GetActiveAfterNumHits(this.m_level) - 1;
                case 5:
                    return this.m_hitpointComponent.GetReceivedHitCount() - this.m_receivedHitsAtActivation >= this.m_data.GetActivateAfterNumReceivedHits(this.m_level);
                case 6:
                    return this.m_placeCommandReceived;
                case 7:
                    return this.m_processingDeath || this.m_hitpointComponent != null && this.m_hitpointComponent.GetHitpoints() < 1;
                case 8:
                    return this.m_masterDied;
                case 9:
                    return this.m_activatedFromGameSystem;
                case 10:
                    if (level?.GetBattleLog() == null)
                    {
                        return false;
                    }

                    if (this.m_data.GetActiveOnBattleBegin(this.m_level))
                    {
                        return level.GetBattleLog().HasDeployedUnitsOrSpells();
                    }

                    int startTime = level.GetBattleLog().GetBattleStartTime();
                    return startTime != -1 && this.m_elapsedTime - startTime >= this.m_data.GetActiveAfterBattleBegin(this.m_level);
                case 11:
                    return this.m_deadFriendlyHousingSpace >= this.m_data.GetActiveAfterFriendlyHousingSpaceDied(this.m_level);
                case 12:
                    return this.m_combatComponent != null && this.m_combatComponent.GetDamageTime() >= this.m_data.GetActiveAfterTimeTargeting(this.m_level) &&
                           this.m_activationTarget != this.m_combatComponent.GetTarget(0);
                case 13:
                    return this.m_becameTargetable;
                case 15:
                    return this.m_hitpointComponent.GetHitpoints() > 0;
                case 16:
                    return level != null && level.GetDestroyedBuildingCount() >= this.m_data.GetActiveAfterNumBuildingsDestroyed(this.m_level);
                case 17:
                    LogicGameObject homeBuilding = this.m_parent.GetMovementComponent()?.GetBaseBuilding();
                    return homeBuilding != null && !homeBuilding.IsAlive();
                case 18:
                    return level != null && (level.GetState() == 2 || level.GetState() == 3 || level.GetState() == 5);
                case 19:
                    return this.m_combatComponent.IsUnderground();
                case 20:
                    return this.m_proximityState == (this.m_data.GetProximityActivateOnAbsence(0) ? 1 : 2);
                case 21:
                    LogicBuilding townHall = this.m_parent.GetGameObjectManager().GetTownHall();
                    return townHall != null && !townHall.IsAlive() &&
                           (this.m_parent.GetGameObjectType() != LogicGameObjectType.CHARACTER || this.m_parent.GetMovementComponent() != null);
                default:
                    return false;
            }
        }

        public void ActivateAbility()
        {
            this.m_spawnedTroopCount = 0;
            this.m_lastSpawnInterval = -1;

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            LogicArrayList<LogicSpecialAbilityData> extraAbilities = this.m_data.GetExtraAbilities(this.m_level);
            LogicArrayList<int> extraAbilityLevels = this.m_data.GetExtraAbilityLevels(this.m_level);

            if (extraAbilities != null && extraAbilityLevels != null && specialAbilityComponent != null)
            {
                for (int i = 0; i < extraAbilities.Size(); i++)
                {
                    specialAbilityComponent.AddSpecialAbility(extraAbilities[i], extraAbilityLevels[i]);
                }
            }

            if (this.m_data.GetActAsPenetratingProjectile(this.m_level))
            {
                this.m_penetratedTargets = new LogicArrayList<LogicGameObject>(8);
            }

            if (this.m_combatData.HasProperty(23))
            {
                if (this.m_reflectTargets != null)
                {
                    this.m_reflectTargets.Clear();
                    this.m_reflectTimes.Clear();
                }
                else
                {
                    this.m_reflectTargets = new LogicArrayList<LogicGameObject>(16);
                    this.m_reflectTimes = new LogicArrayList<int>(16);
                }
            }

            if (this.m_data.GetAbsorbChargeMax(this.m_level) > 0)
            {
                this.m_absorbedDamage = 0;
                this.m_burstArmed = false;
            }

            if (this.m_combatComponent != null)
            {
                this.m_activationTarget = this.m_combatComponent.GetTarget(0);
            }

            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

            if (movementComponent != null)
            {
                if (this.m_combatData.HasProperty(9))
                {
                    movementComponent.SetSpeed(this.m_combatData.GetSpeed());
                }

                if (this.m_combatData.HasProperty(46))
                {
                    movementComponent.SetAbilitySpeedBoost(LogicMath.Max(this.m_combatData.GetSpeedBoost(), this.m_specialAbilityComponent.GetSpeedBoost()));
                }

                if (this.m_combatData.HasProperty(12) && this.m_combatData.IsJumper())
                {
                    movementComponent.EnableJump(3600000, true);
                }
            }

            if (this.m_combatData.HasProperty(71))
            {
                this.m_combatComponent.GetTarget(0)?.Stun(this.m_data.GetStunTargetOnActivateTime(this.m_level) / 64);
            }

            this.CastAuraSpell();
            this.CastSelfSpell();
            this.CastSpell();
            this.GiveAbilityToCharacter(this.m_combatData.GetGiveAbilityToCharacter(), this.m_combatData.GetGivenAbility(), this.m_combatData.GetGivenAbilityTargetsOwner());

            if (this.m_parent.IsAlive())
            {
                this.GiveAbilityToMaster(this.m_combatData.GetGivenAbility(), this.m_combatData.GetGivenAbilityTargetsOwner());
            }

            this.HealOnActivation();

            if (this.m_data.GetForceRetargetOnActivation(this.m_level) || this.ShouldRetarget())
            {
                this.Retarget();
            }

            LogicGameObjectListener listener = this.m_parent.GetListener();

            if (listener != null)
            {
                LogicEffectData activation = listener.GetAbilityActivationEffect() ?? this.m_combatData.GetActivationEffect();
                LogicEffectData effect = listener.GetAbilityEffect() ?? this.m_combatData.GetAbilityEffect();

                if (activation != null)
                {
                    listener.PlayEffect(activation);
                }

                if (effect != null && this.ShouldBeActive())
                {
                    listener.PlayEffect(effect);
                }

                listener.OnAbilityStart();
            }

            this.StartActivation();

            if (this.m_combatData.HasProperty(53))
            {
                this.m_hitpointComponent.ToggleHealthOverride();
            }

            this.ThrowActivationProjectile();

            if (this.m_combatData.HasProperty(51))
            {
                this.m_combatComponent.SetUntargettable(54000);
            }

            if (this.m_combatData.HasProperty(52))
            {
                LogicCharacter master = (LogicCharacter) this.m_parent.GetCombatComponent().GetMaster();

                if (master != null)
                {
                    master.SetAttachedUnitActive(true);
                }
            }

            this.RecallTroops();
            this.StartMovementOverride();

            this.m_parent.GetListener().OnSpecialAbilityActivated(this.m_data, this.m_level);
        }

        public void CastSelfSpell()
        {
            if (this.m_combatData.HasProperty(25) && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicSpell spell = ((LogicCharacter) this.m_parent).CastSpell(this.m_combatData.GetSelfSpell(), this.m_combatData.GetSelfSpellLevel());

                if (spell != null)
                {
                    if (this.m_data.GetAffectOtherTeam(this.m_level))
                    {
                        int team = this.m_hitpointComponent != null ? this.m_hitpointComponent.GetTeam() : -1;
                        spell.SetTeam(team < 0 ? team : 1 - team);
                    }

                    if (this.m_combatComponent != null && this.m_data.GetSpellsBoostedByParent(this.m_level))
                    {
                        spell.SetTotalDamageBoostPercent(this.m_combatComponent.GetDamageBoostPercentTotal());
                    }

                    spell.Tick();
                    spell.SubTick();
                }
            }
        }

        public void CastSpell()
        {
            LogicSpellData spellData = LogicDataTables.GetSpellByName(this.m_data.GetCastSpell(this.m_level), this.m_data);

            if (spellData != null && !this.m_data.GetCastSpellOnDeactivation(this.m_level) && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicGameObject target = this.GetCastSpellTarget(LogicDataTables.GetBuildingClassByName(this.m_data.GetCastSpellTarget(this.m_level), this.m_data)) ??
                                         this.GetCastSpellTarget(null);

                if (target != null)
                {
                    LogicSpell spell = ((LogicCharacter) this.m_parent).CastSpell(spellData, this.m_data.GetCastSpellLevel(this.m_level), target.GetMidX(), target.GetMidY());

                    if (spell != null)
                    {
                        if (this.m_data.GetAffectOtherTeam(this.m_level))
                        {
                            int team = this.m_hitpointComponent != null ? this.m_hitpointComponent.GetTeam() : -1;
                            spell.SetTeam(team < 0 ? team : 1 - team);
                        }

                        if (this.m_combatComponent != null && this.m_data.GetSpellsBoostedByParent(this.m_level))
                        {
                            spell.SetTotalDamageBoostPercent(this.m_combatComponent.GetDamageBoostPercentTotal());
                        }

                        spell.Tick();
                        spell.SubTick();
                    }
                }
            }
        }

        public LogicGameObject GetCastSpellTarget(LogicData preferredTarget)
        {
            LogicBuildingFilter filter = new LogicBuildingFilter();

            filter.SetPreferredTarget(preferredTarget);
            filter.SetExcludeWalls(preferredTarget == null);
            filter.PassEnemyOnly(this.m_parent);
            filter.SetExcludeUndergroundAndGarrisonedUnits(true);
            filter.SetExcludeInvisible(true);
            filter.SetExcludeHidden(true);

            LogicGameObject target = this.m_parent.GetGameObjectManager().GetClosestGameObject(this.m_parent.GetX(), this.m_parent.GetY(), filter);
            filter.Destruct();

            return target;
        }

        public void GiveAbilityToCharacter(LogicCharacterData characterData, LogicSpecialAbilityData abilityData, bool targetsOwner)
        {
            if (this.m_combatData.HasProperty(29))
            {
                LogicArrayList<LogicGameObject> characters = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

                for (int i = 0; i < characters.Size(); i++)
                {
                    LogicGameObject character = characters[i];

                    if (character != null && character.GetData() == characterData)
                    {
                        LogicSpecialAbilityComponent specialAbilityComponent = character.GetSpecialAbilityComponent();

                        if (specialAbilityComponent == null)
                        {
                            specialAbilityComponent = new LogicSpecialAbilityComponent(character);
                            character.AddComponent(specialAbilityComponent);
                        }

                        int level = this.m_combatData.GetGivenAbilityLevel();

                        LogicSpecialAbility specialAbility = new LogicSpecialAbility(abilityData, abilityData.GetCombatData(level), specialAbilityComponent, level);

                        if (targetsOwner)
                        {
                            specialAbility.m_sourceObject = this.m_parent;
                        }

                        specialAbilityComponent.AddSpecialAbility(specialAbility);
                    }
                }
            }
        }

        public void GiveAbilityToMaster(LogicSpecialAbilityData abilityData, bool targetsOwner)
        {
            if (this.m_combatData.HasProperty(30) && this.m_combatData.GetGiveAbilityToMaster())
            {
                LogicGameObject master = this.m_parent.GetCombatComponent().GetMaster();

                if (master != null)
                {
                    LogicSpecialAbilityComponent specialAbilityComponent = master.GetSpecialAbilityComponent();

                    if (specialAbilityComponent == null)
                    {
                        specialAbilityComponent = new LogicSpecialAbilityComponent(master);
                        master.AddComponent(specialAbilityComponent);
                    }

                    int level = this.m_combatData.GetGivenAbilityLevel();

                    LogicSpecialAbility specialAbility = new LogicSpecialAbility(abilityData, abilityData.GetCombatData(level), specialAbilityComponent, level);

                    if (targetsOwner)
                    {
                        specialAbility.m_sourceObject = this.m_parent;
                    }

                    specialAbilityComponent.AddSpecialAbility(specialAbility);
                }
            }
        }

        public void HealOnActivation()
        {
            if (!this.m_healedOnActivation)
            {
                if (this.m_combatData.HasProperty(35))
                {
                    int heal = 100 * this.m_combatData.GetHealOnActivation();
                    int percentage = this.m_combatComponent?.GetDamagePercentage() ?? 100;
                    if (percentage != 100)
                        heal = percentage * heal / 100;

                    if (!this.m_parent.IsAlive() && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        ((LogicCharacter) this.m_parent).Respawn(100 * heal / this.m_hitpointComponent.GetMaxHitpoints());
                    }
                    else
                    {
                        this.m_hitpointComponent.CauseDamage(-heal, 0, this.m_parent);
                    }
                }

                if (this.m_data.GetActiveAfterPlayerInput(this.m_level) && this.m_parent is LogicCharacter character && character.IsAlive())
                    character.HealOnAbilityActivation(this.m_data);

                this.m_healedOnActivation = true;
            }
        }

        public bool ShouldRetarget()
        {
            return (this.m_combatData.HasProperty(0) ||
                    this.m_combatData.HasProperty(3) ||
                    this.m_combatData.HasProperty(12) ||
                    this.m_combatData.HasProperty(5) ||
                    this.m_combatData.HasProperty(6) ||
                    this.m_combatData.HasProperty(33) ||
                    this.m_combatData.HasProperty(7) ||
                    this.m_combatData.HasProperty(50) ||
                    this.m_combatData.HasProperty(52)) && !this.m_combatData.HasProperty(55);
        }

        public void Retarget()
        {
            if (this.m_combatComponent == null)
            {
                return;
            }

            if (this.m_lastActivationTime == -1 && !this.m_targetDroppedBeforeActivation)
            {
                this.m_combatComponent.SetTotalTargets(0);
                this.m_targetDroppedBeforeActivation = true;
            }

            this.m_combatComponent.ForceNewTarget(1, false);
            this.m_combatComponent.SetAttackCooldownOverride(0, 0);
        }

        public void ThrowActivationProjectile()
        {
            if (!this.m_combatData.HasProperty(36))
            {
                return;
            }

            int range = this.m_combatData.GetPenetratingExtraRange() + this.m_combatData.GetAttackRange();
            int team = this.m_hitpointComponent != null ? this.m_hitpointComponent.GetTeam() : -1;
            int circleOutDistance = this.m_data.GetProjectileOnActivationCircleOutDistance(this.m_level);
            int count = this.m_data.GetProjectileOnActivationCount(this.m_level);

            if (team >= 0 && this.m_data.GetAffectOtherTeam(this.m_level))
            {
                team = 1 - team;
            }

            LogicArrayList<LogicGameObject> targets = new LogicArrayList<LogicGameObject>(count);
            LogicVector2 offset = new LogicVector2(circleOutDistance == 0 ? range : 0, 0);

            offset.Rotate(this.m_combatData.GetProjectileOnActivationDirection() + this.m_parent.GetDirection());

            for (int i = 0; i < count; i++)
            {
                LogicVector2 position = new LogicVector2(this.m_parent.GetMidX() + offset.m_x, this.m_parent.GetMidY() + offset.m_y);
                LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(
                    this.m_combatData.GetProjectileOnActivation(), this.m_parent.GetLevel(), this.m_parent.GetVillageType(), this.m_parent.GetStage());

                this.m_parent.OverrideHitSpell(projectile);

                projectile.SetInitialPosition(this.m_parent, this.m_parent.GetMidX(), this.m_parent.GetMidY());

                if (this.m_combatData.HasProperty(41))
                {
                    projectile.SetPenetratingInfo(this.m_combatData.GetPenetratingRadius(), this.m_combatData.GetPenetratingExtraRange());
                }

                if (this.m_combatData.HasProperty(21))
                {
                    projectile.SetBounceCount(this.m_combatData.GetProjectileBounces());
                }

                projectile.SetDamage(this.m_combatData.GetDamage() > 0 ? this.m_combatData.GetDamage() : this.m_combatData.GetSingleHitDamage());
                projectile.SetDamageRadius(this.m_combatData.GetDamageRadius());
                projectile.SetInitialPosition(this.m_parent, this.m_parent.GetMidX(), this.m_parent.GetMidY());
                projectile.SetMyTeam(team);

                if (this.m_combatData.HasProperty(8))
                {
                    projectile.SetPushback(this.m_combatData.GetPushback(), 0, 0);
                }

                if (this.m_combatData.HasProperty(19))
                {
                    projectile.SetPreferredTargetDamageMod(this.m_combatData.GetPreferedTargetBuildingClass(), this.m_combatData.GetPreferedTargetBuildingClass(),
                                                           this.m_combatData.GetExtraDamagePercentageAgainstTarget() + 100);
                }

                if (this.m_combatData.HasProperty(17))
                {
                    projectile.SetHitEffect(this.m_combatData.GetHitEffect(), null);
                }

                projectile.SetValue644(false);

                if (this.m_combatData.HasProperty(13))
                {
                    projectile.SetFrostOnHit(this.m_combatData.GetFrostOnHitTime() / 64, this.m_combatData.GetFrostOnHitPercent());
                }

                if (this.m_combatData.GetProjectileOnActivationCopyTarget())
                {
                    if (this.m_combatData.GetProjectileBounces() >= 1)
                    {
                        projectile.Retarget(false, targets);
                        projectile.SetBounceCount(this.m_combatData.GetProjectileBounces());
                    }
                    else
                    {
                        LogicGameObject target = this.m_combatComponent?.GetTarget(0);

                        if (target != null)
                        {
                            position.m_x = target.GetMidX() - this.m_parent.GetMidX();
                            position.m_y = target.GetMidY() - this.m_parent.GetMidY();
                            position.Normalize(range);
                            position.m_x += this.m_parent.GetMidX();
                            position.m_y += this.m_parent.GetMidY();
                        }

                        projectile.SetTargetPos(position.m_x, position.m_y, 0, team, false);
                    }
                }
                else if (circleOutDistance >= 1)
                {
                    int angle = LogicGamePlayUtil.GetSpawnAngle(i, count, this.m_parent.GetGlobalID());

                    position.m_x += LogicMath.Sin(angle + 90) * circleOutDistance / 1024;
                    position.m_y += LogicMath.Sin(angle) * circleOutDistance / 1024;
                    projectile.SetTargetPos(position.m_x, position.m_y, 0, team, false);
                }
                else if (this.m_combatData.HasProperty(19))
                {
                    if (!projectile.Retarget(true, targets))
                    {
                        projectile.SetTargetPos(this.m_parent.GetMidX() + 128, this.m_parent.GetMidY() + 128, 0, team, false);
                    }

                    projectile.SetBounceCount(this.m_combatData.GetProjectileBounces());
                }
                else
                {
                    this.m_parent.GetTileMap().GetNearestPassablePosition(position.m_x, position.m_y, position, 1536, null);
                    projectile.SetTargetPos(position.m_x, position.m_y, 0, team, false);
                }

                if (this.m_combatData.HasProperty(49))
                {
                    projectile.SetSecondaryTargetClass(this.m_combatData.GetSecondaryTargetBuildingClass());
                }

                this.m_parent.GetGameObjectManager().AddGameObject(projectile, -1);

                if (this.m_data.GetProjectileOnActivationDifferentTargets(this.m_level) && projectile.GetTarget() != null)
                {
                    targets.Add(projectile.GetTarget());
                }
            }

            if ((this.m_deactivationCriteriaMask & 0x20) != 0)
            {
                this.DeactivateAbility();
            }
        }

        internal void AbsorbDamage(int amount)
        {
            if (amount < 1 || !this.m_active)
                return;

            int limit = this.m_data.GetAbsorbChargeMax(this.m_level);
            if (limit > 0)
                this.m_absorbedDamage = LogicMath.Min(limit, this.m_absorbedDamage + amount);
        }

        private void ReleaseAbsorbedDamage()
        {
            int limit = this.m_data.GetAbsorbChargeMax(this.m_level);
            if (limit <= 0)
                return;

            bool armed = this.m_burstArmed;
            int charge = this.m_absorbedDamage;
            this.m_burstArmed = false;
            this.m_absorbedDamage = 0;
            if (!armed || charge < 1 || !(this.m_parent is LogicCharacter character))
                return;

            LogicSpellData data = LogicDataTables.GetSpellByName(this.m_data.GetCastSpell(this.m_level), this.m_data);
            if (data == null)
                return;

            int level = LogicMath.Clamp(this.m_data.GetCastSpellLevel(this.m_level), 0, data.GetUpgradeLevelCount() - 1);
            LogicSpell spell = character.CastSpell(data, level);
            if (spell == null)
                return;

            if (this.m_data.GetAffectOtherTeam(this.m_level))
            {
                int team = this.m_hitpointComponent?.GetTeam() ?? -1;
                spell.SetTeam(team < 0 ? team : 1 - team);
            }

            int percent = LogicMath.Min(100, 100 * charge / limit);
            int damage = percent;
            if (this.m_combatComponent != null && this.m_data.GetSpellsBoostedByParent(this.m_level))
                damage = (100 + this.m_combatComponent.GetDamageBoostPercentTotal()) * percent / 100;

            spell.SetTotalDamageBoostPercent(damage - 100);
            int min = this.m_data.GetAbsorbBurstRadiusMin(this.m_level);
            spell.SetRadius(min + (data.GetRadius(level) - min) * percent / 100);
            spell.Tick();
            spell.SubTick();
        }

        public void DeactivateAbility()
        {
            this.m_healedOnActivation = false;
            this.m_active = false;

            LogicSpecialAbilityComponent specialAbilityComponent = this.m_parent.GetSpecialAbilityComponent();
            LogicArrayList<LogicSpecialAbilityData> extraAbilities = this.m_data.GetExtraAbilities(this.m_level);

            if (extraAbilities != null && specialAbilityComponent != null)
            {
                for (int i = 0; i < extraAbilities.Size(); i++)
                {
                    specialAbilityComponent.RemoveSpecialAbility(extraAbilities[i]);
                }
            }

            this.ReleaseAbsorbedDamage();

            this.m_penetratedTargets?.Clear();

            if (this.m_reflectTargets != null)
            {
                this.m_reflectTargets.Clear();
                this.m_reflectTimes.Clear();
            }

            LogicCharacter character = this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? (LogicCharacter) this.m_parent : null;

            LogicMovementComponent movementComponent = this.m_parent.GetMovementComponent();

            if (movementComponent != null)
            {
                if (this.m_combatData.HasProperty(9))
                {
                    movementComponent.SetSpeed(character != null ? character.GetCharacterData().GetSpeed() : 0);
                }

                if (this.m_combatData.HasProperty(46))
                {
                    movementComponent.SetAbilitySpeedBoost(this.m_specialAbilityComponent.GetSpeedBoost());
                }

                if (this.m_combatData.HasProperty(12))
                {
                    if (character == null || !character.GetCharacterData().IsJumper() && this.m_hitpointComponent.GetTeam() != 1)
                    {
                        movementComponent.EnableJump(movementComponent.IsInNotPassablePosition() ? 1 : 0, true);
                    }
                }
            }

            if (this.m_combatData.HasProperty(69))
            {
                this.m_parent.GetCombatComponent().SetTargetOverride(null, 1);
            }

            this.FollowRecalledTroops();

            if (this.m_auraSpell != null)
            {
                this.m_parent.RemoveAura(this.m_auraSpell);
                this.m_auraSpell = null;
            }

            if (this.m_data.GetPreDeactivationDelayTime(this.m_level) < 1 || this.m_deactivationPending || !this.m_data.GetTriggerCooldownOnDeactivation(this.m_level))
            {
                this.m_lastDeactivationTime = this.m_elapsedTime;

                if (this.m_data.GetTriggerCooldownOnDeactivation(this.m_level))
                {
                    this.m_cooldownStartTime = this.m_elapsedTime;
                }

                if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                {
                    this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_activationCount, this.m_cooldownStartTime);
                }
            }

            if (this.ShouldRetarget())
            {
                this.Retarget();
            }

            if (this.m_combatData.HasProperty(47))
            {
                this.m_hitpointComponent.ForceKill();
            }

            if (this.m_combatData.HasProperty(51))
            {
                this.m_combatComponent.SetUntargettable(0);
            }

            if (this.m_combatData.HasProperty(52))
            {
                LogicCharacter master = (LogicCharacter) this.m_parent.GetCombatComponent().GetMaster();

                if (master != null)
                {
                    master.SetAttachedUnitActive(false);
                }
            }

            this.DeployPetsAfterMovementOverride();

            LogicGameObjectListener listener = this.m_parent.GetListener();

            if (listener != null)
            {
                listener.GetAbilityActivationEffect();
                LogicEffectData effect = listener.GetAbilityEffect() ?? this.m_combatData.GetAbilityEffect();

                if (effect != null)
                {
                    listener.StopEffects(effect);
                }

                listener.OnAbilityEnd();
            }

            if (this.m_combatData.HasProperty(53))
            {
                this.m_hitpointComponent.ToggleHealthOverride();
            }

            int maxActivations = this.m_data.GetMaxActivations(this.m_level);
            this.m_parent.GetListener().OnSpecialAbilityDeactivated(this.m_data, this.m_level, this.m_activationCount < maxActivations || maxActivations == 0);
        }

        private static bool IsOnField(LogicCharacter character)
        {
            return !character.GetRecalled() || character.IsRedeploying();
        }

        private static bool IsRecalledWithMaster(LogicGameObject gameObject)
        {
            if (!gameObject.IsPet())
            {
                return false;
            }

            LogicSpecialAbilityComponent specialAbilityComponent = gameObject.GetSpecialAbilityComponent();

            return ((LogicPetData) gameObject.GetData()).GetRecallWithMaster() || specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52);
        }

        private void RecallUnit(LogicCharacter character, int index)
        {
            character.Recall(this.m_data.GetRecallHealPercent(this.m_level), this.m_data.GetRecallSpeedBoost(this.m_level), this.m_data.GetRecallSpeedBoostTimeMS(this.m_level));
            this.m_recalledUnits.Add(index, character);
        }

        private void RecallPet(LogicCharacter master)
        {
            LogicArrayList<LogicGameObject> slaves = master.GetSlaves();

            for (int i = 0; slaves != null && i < slaves.Size(); i++)
            {
                if (IsRecalledWithMaster(slaves[i]))
                {
                    if (slaves[i].IsAlive() && IsOnField((LogicCharacter) slaves[i]))
                    {
                        this.RecallUnit((LogicCharacter) slaves[i], this.m_recalledUnits.Size());
                    }

                    break;
                }
            }
        }

        private void RecallTroops()
        {
            int radius = this.m_data.GetRecallTroopsRadius(this.m_level);

            if (radius < 1 || this.m_parent.GetGameObjectType() != LogicGameObjectType.CHARACTER || this.m_hitpointComponent == null)
            {
                return;
            }

            int recallHousing = this.m_data.GetRecallHousing(this.m_level);
            int recalledHousing = 0;

            this.m_recalledUnits = new LogicArrayList<LogicCharacter>();

            LogicArrayList<LogicCharacter> characters =
                this.m_parent.GetLevel().GetBattleGrid().GetCharactersInRadius(this.m_parent.GetMidX(), this.m_parent.GetMidY(), radius, 0);

            if (recallHousing >= 1)
            {
                LogicLevel.SortCharactersByHousingSpace(characters);
            }

            for (int i = 0; i < characters.Size(); i++)
            {
                LogicCharacter character = characters[i];

                if (character == this.m_parent || !character.IsAlive() || !character.IsValidTarget272() || character.IsSiegeMachine() || character.GetCharacterData().IsTotem())
                {
                    continue;
                }

                if (character.IsPet())
                {
                    LogicSpecialAbilityComponent specialAbilityComponent = character.GetSpecialAbilityComponent();

                    if (((LogicPetData) character.GetData()).GetRecallWithMaster() && character.GetCombatComponent().GetMaster() != null ||
                        specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
                    {
                        continue;
                    }
                }

                if (character.GetHitpointComponent() == null || character.GetHitpointComponent().GetTeam() != this.m_hitpointComponent.GetTeam() || !IsOnField(character))
                {
                    continue;
                }

                if (recallHousing >= 1)
                {
                    int housingSpace = LogicLevel.GetHousingSpace(character);

                    if (recalledHousing + housingSpace > recallHousing)
                    {
                        continue;
                    }

                    recalledHousing += housingSpace;
                }

                this.RecallUnit(character, this.m_recalledUnits.Size());

                if (character.IsHero())
                {
                    this.RecallPet(character);
                }
            }

            this.m_parent.GetGameObjectManager().AddRecalledUnits(this.m_recalledUnits, false);
        }

        // The hero leaves with the units, unless they were placed again before.
        private void FollowRecalledTroops()
        {
            if (this.m_recalledUnits == null)
            {
                return;
            }

            if (this.m_parent.GetGameObjectManager().GetRecalledUnitLists(false).IndexOf(this.m_recalledUnits) != -1 && this.m_parent.IsAlive())
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                this.RecallUnit(character, 0);
                this.RecallPet(character);

                LogicArrayList<LogicCharacter> spawnedTroops = character.GetSpawnedTroops();

                for (int i = 0; i < spawnedTroops.Size(); i++)
                {
                    LogicCharacter spawnedTroop = spawnedTroops[i];

                    if (spawnedTroop != null && spawnedTroop.IsAlive() && spawnedTroop.IsValidTarget272() && IsOnField(spawnedTroop))
                    {
                        this.RecallUnit(spawnedTroop, this.m_recalledUnits.Size());
                    }
                }
            }

            this.m_recalledUnits = null;
        }

        private void StartMovementOverride()
        {
            if (!this.m_combatData.HasProperty(69))
            {
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();
            LogicVector2 direction = new LogicVector2();

            int x = this.m_parent.GetMidX();
            int y = this.m_parent.GetMidY();

            switch (this.m_data.GetMovementOverrideTarget(this.m_level))
            {
                case "TownHall":
                    LogicBuilding townHall = this.m_parent.GetGameObjectManager().GetTownHall();

                    if (townHall != null)
                    {
                        direction.Set(townHall.GetMidX() - x, townHall.GetMidY() - y);
                    }

                    break;
                case "MapCenter":
                    direction.Set(12800 - x, 12800 - y);
                    break;
            }

            if (direction.m_x == 0 && direction.m_y == 0)
            {
                direction.Set(512, 0);
                direction.Rotate(this.m_parent.GetDirection());
            }

            int length = direction.GetLength();
            int distance = this.m_data.GetMovementOverrideDistance(this.m_level) << 9;

            if (length >= 1)
            {
                // The dash ends two tiles outside of the map.
                if (direction.m_x != 0)
                {
                    distance = LogicMath.Min(distance, length * (direction.m_x > 0 ? level.GetWidth() - x + 1024 : -1024 - x) / direction.m_x);
                }

                if (direction.m_y != 0)
                {
                    distance = LogicMath.Min(distance, length * (direction.m_y > 0 ? level.GetHeight() - y + 1024 : -1024 - y) / direction.m_y);
                }
            }

            direction.Normalize(distance);

            LogicCombatComponent combatComponent = this.m_parent.GetCombatComponent();
            LogicMovementSystem movementSystem = this.m_parent.GetMovementComponent().GetMovementSystem();

            this.m_parent.ClearEffectTimers();
            movementSystem.SetForce(new LogicVector2(), 0, 0, false);
            movementSystem.ClearPushBack();
            movementSystem.SetDirection(direction.GetAngle());
            combatComponent.SetMovementOverride(direction.m_x + x, direction.m_y + y);
            combatComponent.StopAttack();
            combatComponent.StopAttackEffect();

            LogicArrayList<LogicComponent> components = level.GetComponentManagerById(this.m_parent.GetVillageType()).GetComponents(LogicComponentType.COMBAT);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicCombatComponent component = (LogicCombatComponent) components[i];

                if (component.GetMaster() != this.m_parent && component.GetTarget(0) == this.m_parent)
                {
                    component.RemoveGameObjectReferences(this.m_parent);
                }
            }

            LogicArrayList<LogicGameObject> projectiles = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.PROJECTILE);

            for (int i = 0; i < projectiles.Size(); i++)
            {
                if (((LogicProjectile) projectiles[i]).GetTarget() == this.m_parent)
                {
                    projectiles[i].RemoveGameObjectReferences(this.m_parent);
                }
            }

            LogicArrayList<LogicGameObject> slaves = this.m_parent.GetSlaves();

            for (int i = 0; slaves != null && i < slaves.Size(); i++)
            {
                if (slaves[i].IsPet() && slaves[i].IsAlive())
                {
                    LogicCharacter pet = (LogicCharacter) slaves[i];

                    if (pet.GetSpawnDelay() == 0 && IsOnField(pet))
                    {
                        pet.SetRecalled(true);
                    }
                }
            }
        }

        private void DeployPetsAfterMovementOverride()
        {
            LogicArrayList<LogicGameObject> slaves = this.m_parent.GetSlaves();

            if (!this.m_combatData.HasProperty(69) || slaves == null)
            {
                return;
            }

            LogicVector2 position = new LogicVector2(this.m_parent.GetMidX(), this.m_parent.GetMidY());

            this.m_parent.GetTileMap().GetNearestPassablePosition(position.m_x, position.m_y, position, this.m_data.IsCapitalObject()
                                                                      ? LogicDataTables.GetGlobals().GetMaxSpawnDistanceCapital()
                                                                      : LogicDataTables.GetGlobals().GetMaxSpawnDistance());

            for (int i = 0; i < slaves.Size(); i++)
            {
                if (slaves[i].GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter pet = (LogicCharacter) slaves[i];

                if (IsOnField(pet))
                {
                    continue;
                }

                bool waits = false;

                for (int j = 0; j < 2 && !waits; j++)
                {
                    LogicArrayList<LogicArrayList<LogicCharacter>> recalledUnitLists = this.m_parent.GetLevel().GetGameObjectManager().GetRecalledUnitLists(j == 1);

                    for (int k = 0; k < recalledUnitLists.Size() && !waits; k++)
                    {
                        waits = recalledUnitLists[k].IndexOf(pet) != -1;
                    }
                }

                if (!waits)
                {
                    pet.SetInitialPosition(position.m_x, position.m_y);
                    pet.DeployRecalled(0, true);
                }
            }
        }

        private void DamagePenetratedTargets()
        {
            int radius = this.m_data.GetActAsPenetratingRadius(this.m_level);

            if (!this.m_data.GetActAsPenetratingProjectile(this.m_level) || this.m_penetratedTargets == null || radius < 1)
            {
                return;
            }

            int team = this.m_hitpointComponent != null ? this.m_hitpointComponent.GetTeam() : -1;

            if (team >= 0 && this.m_data.GetAffectOtherTeam(this.m_level))
            {
                team = 1 - team;
            }

            int x = this.m_parent.GetMidX();
            int y = this.m_parent.GetMidY();
            bool airTargets = this.m_data.GetActAsPenetratingAirTargets(this.m_level);
            bool groundTargets = this.m_data.GetActAsPenetratingGroundTargets(this.m_level);

            LogicArrayList<LogicComponent> components = this.m_parent.GetLevel().GetComponentManager().GetComponents(LogicComponentType.HITPOINT);

            // Troops that appear when a target dies are not hit.
            for (int i = 0, size = components.Size(); i < size; i++)
            {
                LogicHitpointComponent hitpointComponent = (LogicHitpointComponent) components[i];
                LogicGameObject target = hitpointComponent.GetParent();
                LogicCombatComponent combatComponent = target.GetCombatComponent();

                if (target.IsHidden() || hitpointComponent.GetTeam() == team || hitpointComponent.GetHitpoints() < 1 ||
                    combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null) || !target.IsValidTarget272())
                {
                    continue;
                }

                if (airTargets != groundTargets && target.IsFlying() != airTargets && !target.IsTargetableByGroundAndAir())
                {
                    continue;
                }

                LogicVector2 distance = new LogicVector2(target.GetMidX(), target.GetMidY());

                if (target.GetMovementComponent() == null)
                {
                    distance.Set(LogicMath.Clamp(x, target.GetX(), target.GetX() + (target.GetWidthInTiles() << 9) - 1),
                                 LogicMath.Clamp(y, target.GetY(), target.GetY() + (target.GetHeightInTiles() << 9) - 1));
                }

                distance.Substract(new LogicVector2(x, y));

                if (LogicMath.Abs(distance.m_x) > radius || LogicMath.Abs(distance.m_y) > radius ||
                    distance.m_x * distance.m_x + distance.m_y * distance.m_y > radius * radius || this.m_penetratedTargets.IndexOf(target) != -1)
                {
                    continue;
                }

                hitpointComponent.CauseDamage(this.m_data.GetActAsPenetratingDamage(this.m_level), this.m_parent.GetGlobalID(), this.m_parent);
                this.m_penetratedTargets.Add(target);

                LogicEffectData hitEffect = LogicDataTables.GetEffectByName(this.m_data.GetActAsPenetratingHitEffect(this.m_level), null);

                if (hitEffect != null && !target.IsWall())
                {
                    target.GetListener()?.PlayEffect(hitEffect);
                }
            }
        }

        private void StartActivation()
        {
            if (!this.m_active)
            {
                this.m_active = true;
                this.m_activationCount++;
                this.m_lastActivationTime = this.m_elapsedTime;
                this.m_cooldownStartTime = this.m_elapsedTime;
                this.m_activationDuration = 0;

                if (this.m_combatComponent != null)
                {
                    this.m_hitpointsAtActivation = this.m_hitpointComponent.GetHitpoints();
                    this.m_hitsAtActivation = this.m_combatComponent.GetHitCount();
                    this.m_receivedHitsAtActivation = this.m_hitpointComponent.GetReceivedHitCount();

                    if (this.m_combatData.HasProperty(74))
                    {
                        this.m_combatComponent.LoadAmmo();
                    }
                }

                if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                {
                    this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_activationCount, this.m_cooldownStartTime);
                }

                if (this.m_parent.IsHero())
                {
                    ((LogicCharacter) this.m_parent).ResetHeroAbilityExtraPower();
                }
            }
        }

        public bool IsPausedByRecall()
        {
            return this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER && ((LogicCharacter) this.m_parent).GetRecalled() &&
                   !((LogicCharacter) this.m_parent).IsRedeploying() && !this.m_data.GetNotPausedWhileRecalled(this.m_level);
        }

        public void RestartActivationTime()
        {
            if (this.m_active && this.m_lastActivationTime >= 0)
            {
                this.m_lastActivationTime = this.m_elapsedTime;
            }
        }

        public void ProcessRecall()
        {
            if (this.IsPausedByRecall() && this.m_auraSpell != null)
            {
                this.m_parent.RemoveAura(this.m_auraSpell);
                this.m_auraSpell = null;
            }

            if (this.m_active && (this.m_combatData.HasProperty(69) || this.m_data.GetAbsorbChargeMax(this.m_level) >= 1))
            {
                this.DeactivateAbility();
            }
        }

        public bool GetValue203()
        {
            return this.m_value203;
        }

        public void SetValue203(bool value)
        {
            this.m_value203 = value;
        }

        public bool GetValue204()
        {
            return this.m_value204;
        }

        public void CopyLongerActivation(LogicSpecialAbility specialAbility)
        {
            if (this.m_active && this.m_value203 && (specialAbility.m_active || specialAbility.m_value204) && this.m_lastActivationTime >= 0 &&
                specialAbility.m_lastActivationTime >= 0 &&
                specialAbility.m_elapsedTime - specialAbility.m_lastActivationTime < this.m_elapsedTime - this.m_lastActivationTime)
            {
                this.m_elapsedTime = specialAbility.m_elapsedTime;
                this.m_lastActivationTime = specialAbility.m_lastActivationTime;
                this.m_cooldownStartTime = specialAbility.m_cooldownStartTime;
            }
        }

        public void CopyState(LogicSpecialAbility specialAbility)
        {
            this.m_value203 = specialAbility.m_value203;
            this.m_active = specialAbility.m_active || specialAbility.m_value204;
            this.m_elapsedTime = specialAbility.m_elapsedTime;
            this.m_activationCount = specialAbility.m_activationCount;
            this.m_lastActivationTime = specialAbility.m_lastActivationTime;
            this.m_cooldownStartTime = specialAbility.m_cooldownStartTime;
            this.m_proximityState = specialAbility.m_proximityState;

            if (this.m_active && (this.m_data.GetForceRetargetOnActivation(this.m_level) || this.ShouldRetarget()))
            {
                this.Retarget();
            }
        }

        public void SubTick()
        {
            this.m_elapsedTime += 16;

            if (this.m_active)
            {
                this.m_activationDuration += 16;
            }

            this.ProcessAbility();
        }

        public void ProcessAbility()
        {
            if (this.m_data.GetPreActivationDelayTime(this.m_level) >= 1)
            {
                if (this.ProcessPreActivationDelay())
                {
                    return;
                }
            }

            if (this.m_data.GetPreDeactivationDelayTime(this.m_level) >= 1)
            {
                this.ProcessPreDeactivationDelay();

                if (this.m_deactivationPending)
                {
                    return;
                }
            }

            if (this.m_active)
            {
                if (!this.ShouldBeActive())
                {
                    this.DeactivateAbility();
                }
            }
            else if (this.ShouldBeActive())
            {
                this.ActivateAbility();
            }

            if (!this.m_active)
            {
                return;
            }

            if (!this.m_combatData.HasProperty(42) && this.m_combatData.HasProperty(37))
            {
                int spawnInterval = this.m_activationDuration / LogicMath.Max(this.m_combatData.GetSpawnDelayBetweenHitsMS(), 1);

                if (this.m_parent.IsBuilding() && !this.m_parent.IsAlive() && this.m_data.GetDontActivateWhenDead(this.m_level))
                {
                    this.m_spawnedTroopCount = this.m_combatData.GetTroopCount();
                }
                else if (spawnInterval != this.m_lastSpawnInterval)
                {
                    int troopCount = this.m_combatData.GetTroopCount();

                    if (this.m_spawnedTroopCount < troopCount)
                    {
                        this.m_lastSpawnInterval = spawnInterval;

                        if (this.m_combatData.HasProperty(43))
                        {
                            troopCount = this.m_damageTaken / (100 * this.m_combatData.GetSpawnnedTroopsPerDamage());
                        }

                        int troopsLeft = troopCount - this.m_spawnedTroopCount;

                        this.SpawnTroops(troopsLeft > 0 ? LogicMath.Min(troopsLeft, this.m_combatData.GetSpawnnedTroopsPerHit()) : 0);
                    }
                }
            }

            if (this.m_active && this.m_combatData.HasProperty(44) && !this.m_hitpointComponent.IsDeathPending() && this.m_hitpointComponent.GetImmortality() <= 0)
            {
                int regenerationInterval = this.m_activationDuration / this.m_combatData.GetRegenerationTimeBetweenHitsMS();

                if (regenerationInterval != this.m_lastRegenInterval)
                {
                    this.m_lastRegenInterval = regenerationInterval;

                    if (this.m_hitpointComponent.GetMaxHitpoints() > this.m_hitpointComponent.GetHitpoints())
                    {
                        this.m_hitpointComponent.CauseDamage(-this.m_combatData.GetRegeneration(), -1, this.m_parent);
                    }
                }
            }

            int attackSpeedBoost = this.m_data.GetBoostAttackSpeedPercentage(this.m_level);

            if (this.m_active && (this.m_combatData.HasProperty(38) || attackSpeedBoost != 0) && this.m_combatComponent != null)
            {
                this.m_combatComponent.Boost(this.m_combatData.GetBoostDamagePercentage(), attackSpeedBoost,
                                             this.m_parent.GetLevel().GetLogicTime().IsFullTick() ? 2 : 1, 2);
            }

            if (this.m_combatData.HasProperty(65))
            {
                this.m_hitpointComponent.ScaleMaxHealth(10 * this.m_combatData.GetPercentHealthIncrease(), 0, 0, 65);
            }

            this.CastAuraSpell();

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                if (this.m_combatData.HasProperty(24))
                {
                    character.SetNoClipping(2);
                }
            }

            this.DamagePenetratedTargets();

            if (this.m_combatData.HasProperty(52))
            {
                this.UpdateAttachToMaster();
            }
        }

        private void CastAuraSpell()
        {
            if (!this.m_combatData.HasProperty(11) || !this.m_parent.IsAlive() || this.m_parent.GetLevel().GetState() == 1)
            {
                return;
            }

            if (this.m_auraSpell == null)
            {
                this.m_auraSpell = this.m_parent.CastAura(this.m_combatData.GetAuraSpell(), this.m_combatData.GetAuraSpellLevel());

                if (this.m_auraSpell == null)
                {
                    return;
                }

                if (this.m_data.GetAffectOtherTeam(this.m_level))
                {
                    int team = this.m_hitpointComponent != null ? this.m_hitpointComponent.GetTeam() : -1;
                    this.m_auraSpell.SetTeam(team >= 0 ? 1 - team : team);
                }
            }

            if (this.m_data.GetSpellsBoostedByParent(this.m_level))
            {
                this.m_auraSpell.SetTotalDamageBoostPercent(this.m_combatComponent.GetDamageBoostPercentTotal());
            }
        }

        public bool ProcessPreActivationDelay()
        {
            if (!this.m_active && this.ShouldBeActive())
            {
                if (this.m_combatData.GetPreActivationDelayEffect() != null)
                {
                    this.m_parent.GetListener()?.PlayEffect(this.m_combatData.GetPreActivationDelayEffect());
                }

                this.m_activationPending = true;
                this.m_activationWaitStartTime = this.m_elapsedTime;

                if (!this.m_combatData.GetDontHealDuringPreactivateDelay())
                {
                    this.HealOnActivation();
                    this.m_combatComponent.SetRefreshTargetDelay(0, this.m_data.GetPreActivationDelayTime(this.m_level));
                }

                this.StartActivation();

                this.m_parent.GetListener()?.OnSpecialAbilityPreActivated(this.m_data, this.m_level);
            }
            else if (this.m_activationPending && this.m_elapsedTime - this.m_activationWaitStartTime > this.m_data.GetPreActivationDelayTime(this.m_level))
            {
                this.m_activationPending = false;
                this.ActivateAbility();

                return true;
            }

            return this.m_activationPending;
        }

        public void ProcessPreDeactivationDelay()
        {
            if (this.m_active && !this.ShouldBeActive() && !this.m_deactivationPending)
            {
                if (this.m_combatData.GetPreDeactivationDelayEffect() != null)
                {
                    this.m_parent.GetListener().PlayEffect(this.m_combatData.GetPreDeactivationDelayEffect());
                }

                this.m_deactivationPending = true;
                this.m_deactivationWaitStartTime = this.m_elapsedTime;
                if (this.m_data.GetAbsorbChargeMax(this.m_level) > 0)
                    this.m_burstArmed = true;

                if (this.m_data.GetTriggerCooldownOnDeactivation(this.m_level))
                {
                    this.m_lastDeactivationTime = this.m_elapsedTime;
                    this.m_cooldownStartTime = this.m_elapsedTime;

                    if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                    {
                        this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_activationCount, this.m_elapsedTime);
                    }
                }

                this.m_combatComponent.SetWaitIdleTime(this.m_data.GetPreDeactivationDelayTime(this.m_level));
                this.m_parent.GetListener().OnSpecialAbilityPreDeactivated(this.m_data, this.m_level);
            }
            else if (this.m_deactivationPending && this.m_elapsedTime - this.m_deactivationWaitStartTime > this.m_data.GetPreDeactivationDelayTime(this.m_level))
            {
                this.m_deactivationPending = false;
                this.DeactivateAbility();
            }
        }

        public void UpdateAttachToMaster()
        {
            LogicGameObject master = this.m_parent.GetCombatComponent().GetMaster();

            if (master != null && master.IsAlive())
            {
                int angle = new LogicVector2(master.GetX() - this.m_parent.GetX(), master.GetY() - this.m_parent.GetY()).GetAngle();
                int direction = master.GetDirection();

                if (LogicMath.Abs(direction - angle) >= 181)
                {
                    if (direction <= angle)
                    {
                        direction += 360;
                    }
                    else
                    {
                        angle += 360;
                    }
                }

                angle = (LogicMath.Clamp(direction - angle, -2, 2) + angle) % 360;

                this.m_parent.GetMovementComponent().GetMovementSystem().SetPosition(master.GetX() - 384 * LogicMath.Sin(angle + 90) / 1024,
                                                                                     master.GetY() - 384 * LogicMath.Sin(angle) / 1024);
            }
        }

        public void ReceivedPlaceCommand()
        {
            this.m_placeCommandReceived = true;

            if (this.m_data.GetActivationCanOverrideActiveAbility(this.m_level) && this.IsActivationCriteriaMet() && this.m_active)
            {
                this.DeactivateAbility();
            }

            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_activationCriteriaMask & 0x40) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
        }

        public void ProcessBecomingTargetable()
        {
            if (this.m_data.GetActiveOnBecomingTargetable(this.m_level))
            {
                this.m_becameTargetable = true;
                this.ProcessAbility();
                this.m_becameTargetable = false;
            }
        }

        public void ReceivedPlayerInput()
        {
            this.m_lastInputTime = this.m_elapsedTime;

            if (this.m_data.GetActivationCanOverrideActiveAbility(this.m_level) && this.IsActivationCriteriaMet() && this.m_active)
            {
                this.DeactivateAbility();
            }

            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_activationCriteriaMask & 0x2) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
        }

        public void SetActivatedFromGameSystem(bool activated)
        {
            this.m_activatedFromGameSystem = activated;
            this.ProcessAbility();
        }

        public void TargetingTimerReset()
        {
            this.m_activationTarget = null;
            this.m_lastTargetingResetTime = this.m_elapsedTime;
            this.ProcessAbility();
        }

        public void ProcessDeathEvent()
        {
            if (this.m_value203 && this.m_active)
            {
                this.m_value204 = true;
            }

            this.m_processingDeath = true;
            this.ProcessAbility();
            this.m_processingDeath = false;

            if (this.m_activationPending && (this.m_deactivationCriteriaMask & 0x8000) != 0)
            {
                this.DeactivateAfterDeath();
            }

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_activationCriteriaMask & 0x80) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }

            if (this.m_data.GetSpawnRemainingTroopsOnDeath(this.m_level))
            {
                int troopCount = this.m_combatData.GetTroopCount();

                this.SpawnTroops(LogicMath.Clamp(troopCount - this.m_spawnedTroopCount, 0, troopCount));
            }
        }

        public void DeactivateAfterDeath()
        {
            if (!this.m_active || (this.m_activationCriteriaMask & 0x80) != 0)
            {
                return;
            }

            bool absorbs = this.m_data.GetAbsorbChargeMax(this.m_level) > 0;
            bool overridesMovement = this.m_combatData.HasProperty(69);

            if (this.m_deactivationCriteriaMask == 2 && !absorbs && !overridesMovement &&
                this.m_parent.GetLevel().GetLiveGlobalManager().IsDynamicFeatureFlagOn("PreserveHeroAttacksOnDeath"))
            {
                return;
            }

            if (this.m_activationPending)
            {
                this.m_activationPending = false;

                if (this.m_combatData.GetPreActivationDelayEffect() != null)
                {
                    this.m_parent.GetListener()?.StopEffects(this.m_combatData.GetPreActivationDelayEffect());
                }
            }
            else if (this.m_deactivationCriteriaMask == 0 && !absorbs && !overridesMovement)
            {
                return;
            }

            this.m_deactivationPending = false;
            this.DeactivateAbility();
        }

        public void SpawnTroops(int count)
        {
            if (count >= 1)
            {
                LogicCharacter character = this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? (LogicCharacter) this.m_parent : null;
                LogicCharacterData troopData = this.m_combatData.GetSpawnedTroop();
                int upgLevel = this.m_combatData.GetTroopLevel();

                if (this.m_combatData.GetCopySpawnnedTroopLevelFromAvatar())
                {
                    LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();
                    LogicAvatar visitorAvatar = this.m_parent.GetLevel().GetVisitorAvatar();
                    LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(homeOwnerAvatar);

                    if (this.m_hitpointComponent != null && this.m_hitpointComponent.GetTeam() == 1)
                    {
                        if (homeOwnerAvatar != null && !homeOwnerAvatar.IsNpcAvatar())
                        {
                            upgLevel = homeOwnerAvatar.GetUnitUpgradeLevelWithBooster(troopData);
                        }
                    }
                    else if (trainerAvatar != null && character != null && character.IsHero())
                    {
                        upgLevel = trainerAvatar.GetHeroSummonTroopLevel((LogicHeroData) character.GetCharacterData(), troopData);
                    }
                    else if (visitorAvatar != null)
                    {
                        upgLevel = visitorAvatar.GetUnitUpgradeLevel(troopData);
                    }
                }

                LogicSpecialAbilityData abilityData = this.m_combatData.GetGiveAbilityToSpawnedTroop() ? this.m_combatData.GetGivenAbility() : null;
                bool isCloned = abilityData != null && character != null && character.GetCharacterData() == troopData;

                if (isCloned)
                {
                    character.SetIsClonedUnit(true, abilityData.GetDeactivateAfterTime(this.m_combatData.GetGivenAbilityLevel()) / 64 + 1);
                }

                SpawnEventParams spawnEventParams = new SpawnEventParams(troopData, count, upgLevel);

                spawnEventParams.SetPosition(this.m_parent.GetMidX(), this.m_parent.GetMidY());
                spawnEventParams.SetSpecialAbility(abilityData, this.m_combatData.GetGivenAbilityLevel());
                spawnEventParams.SetSpawnPattern(this.m_combatData.GetSpawnPattern());
                spawnEventParams.SetDistance(this.m_data.GetSpawnDist(this.m_level));

                this.m_parent.SpawnEvent(spawnEventParams);

                if (isCloned)
                {
                    character.SetIsClonedUnit(false, 0);
                }

                this.m_spawnedTroopCount += count;
            }
        }

        public void ProcessOtherCharDeathEvent(LogicCharacter character)
        {
            this.m_deadFriendlyHousingSpace += character.GetCharacterData().GetDarkCrownHousing();
            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_activationCriteriaMask & 0x800) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
        }

        public void ProcessMasterDeath()
        {
            this.m_masterDied = true;

            if (this.m_data.GetActivationCanOverrideActiveAbility(this.m_level) && this.IsActivationCriteriaMet() && this.m_active)
            {
                this.DeactivateAbility();
            }

            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_activationCriteriaMask & 0x100) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
        }

        internal bool HasHealOrShieldInActivation()
        {
            return this.HasProperty(35) || this.HasProperty(26) ||
                   this.m_parent is LogicCharacter character && character.GetHealOnAbilityActivation(this.m_data) > 0;
        }

        public bool ProcessSimulatePlayerInputOnDeathEvent()
        {
            if (!this.m_data.GetSimulatePlayerInputOnDeath(this.m_level) || !this.m_parent.IsAlive())
            {
                return false;
            }

            if (this.m_parent.IsHero())
            {
                ((LogicCharacter) this.m_parent).UpdateExtraPower(60 * this.m_data.GetActivationCooldown(this.m_level) / 4000);
            }

            this.m_lastInputTime = this.m_elapsedTime;

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_activationCriteriaMask & 0x2) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }

            if ((this.m_active || !this.ShouldBeActive()) && !this.m_activationPending)
            {
                return false;
            }

            if (!this.m_activationPending && this.m_data.GetPreActivationDelayTime(this.m_level) > 0 &&
                (this.m_combatData.GetPreActivationDelayEffect() != null || this.HasProperty(36)))
            {
                this.ProcessPreActivationDelay();
                return true;
            }

            this.m_activationPending = false;
            this.ActivateAbility();

            this.StartActivation();

            if ((this.m_deactivationCriteriaMask & 0x20) != 0)
            {
                this.DeactivateAbility();
            }

            return true;
        }

        public bool ReflectsMovableCharacterDamage()
        {
            return this.m_data.GetReflectBehavior(this.m_level) == "MovableCharacterDamageOverrides";
        }

        public void ReflectDamage(LogicGameObject attacker, int damage)
        {
            if (damage < 1 || !this.HasPropertyActive(23) || !this.m_combatData.GetReflectsDamage() || this.m_reflectTargets == null)
            {
                return;
            }

            int cooldown = this.m_data.GetReflectCooldownMS(this.m_level);
            int slot = this.m_reflectTargets.IndexOf(attacker);

            if (cooldown >= 1)
            {
                if (slot == -1)
                {
                    for (int i = 0; i < this.m_reflectTargets.Size() && slot == -1; i++)
                    {
                        if (this.m_reflectTargets[i] == null || !this.m_reflectTargets[i].IsAlive())
                        {
                            slot = i;
                        }
                    }

                    if (slot == -1 && this.m_reflectTargets.Size() >= 16)
                    {
                        return;
                    }
                }
                else if (this.m_elapsedTime - this.m_reflectTimes[slot] < cooldown)
                {
                    return;
                }
            }

            int range = this.m_data.GetReflectedRange(this.m_level);

            if (range != 0)
            {
                int distanceX = this.m_parent.GetMidX() - attacker.GetMidX();
                int distanceY = this.m_parent.GetMidY() - attacker.GetMidY();

                if (distanceX * distanceX + distanceY * distanceY > range * range)
                {
                    return;
                }
            }

            if (this.m_data.GetHealOnReflect(this.m_level) != 0)
            {
                this.m_hitpointComponent?.CauseDamage(-this.m_data.GetHealOnReflect(this.m_level), 0, this.m_parent);
            }

            if (this.m_data.GetReflectedDamage(this.m_level) >= 1)
            {
                this.ThrowReflectProjectile(attacker);
            }

            if (cooldown >= 1)
            {
                if (slot == -1)
                {
                    this.m_reflectTargets.Add(attacker);
                    this.m_reflectTimes.Add(this.m_elapsedTime);
                }
                else
                {
                    this.m_reflectTargets[slot] = attacker;
                    this.m_reflectTimes[slot] = this.m_elapsedTime;
                }
            }
        }

        private void ThrowReflectProjectile(LogicGameObject attacker)
        {
            LogicProjectileData projectileData = LogicDataTables.GetProjectileByName(this.m_data.GetReflectProjectile(this.m_level), this.m_data);

            if (projectileData == null)
            {
                return;
            }

            bool flying = attacker.IsFlying();
            int height = projectileData.GetProjectileEffectOffset() + (flying ? 2 * attacker.GetTargetedEffectOffset() : 0);

            LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(projectileData, this.m_parent.GetLevel(), this.m_parent.GetVillageType(),
                                                                                                  this.m_parent.GetStage());

            projectile.SetInitialPosition(this.m_parent, this.m_parent.GetMidX(), this.m_parent.GetMidY());
            projectile.SetTargetPos(attacker.GetMidX(), attacker.GetMidY(), height, this.m_hitpointComponent != null ? this.m_hitpointComponent.GetTeam() : -1, flying);
            projectile.SetDamage(this.m_data.GetReflectedDamage(this.m_level));

            if (projectileData.GetTrackTarget())
            {
                projectile.SetTarget(this.m_parent.GetMidX(), this.m_parent.GetMidY(), 0, attacker, projectileData.GetRandomHitPositionOnCharacters());
            }

            this.m_parent.GetGameObjectManager().AddGameObject(projectile, -1);
        }

        public void ApplyPoisonOnHit(LogicGameObject target)
        {
            LogicSpellData spellData = this.m_active ? LogicDataTables.GetSpellByName(this.m_data.GetPoisonOnHitSpell(this.m_level), this.m_data) : null;

            if (spellData == null || (spellData.GetImmunityMask() & target.GetData().GetImmunityType()) != 0)
            {
                return;
            }

            int spellLevel = this.m_data.GetPoisonOnHitSpellLevel(this.m_level);
            int poisonDamage = spellData.GetPoisonDamage(spellLevel);

            if (poisonDamage != 0)
            {
                if (target.IsHero())
                {
                    poisonDamage = spellData.GetHeroDamageMultiplier() * poisonDamage / 100;
                }

                target.GetHitpointComponent().ApplyPoison(poisonDamage, spellData.GetPoisonIncreaseSlowly());
            }

            if (spellData.GetSpeedBoost(spellLevel) != 0 || spellData.GetAttackSpeedBoost(spellLevel) != 0)
            {
                this.m_parent.GetLevel().BoostCharacter(target, spellData.GetSpeedBoost(spellLevel), spellData.GetSpeedBoost2(spellLevel),
                                                        spellData.GetDamageBoostPercent(spellLevel), spellData.GetAttackSpeedBoost(spellLevel),
                                                        this.m_data.GetPoisonOnHitDuration(this.m_level) / 16, true, 3, -1);
            }
        }

        public void ApplyRageOnHit(LogicGameObject target)
        {
            LogicSpellData spellData = this.m_active ? LogicDataTables.GetSpellByName(this.m_data.GetRageOnHitSpell(this.m_level), this.m_data) : null;

            if (spellData == null || (spellData.GetImmunityMask() & target.GetData().GetImmunityType()) != 0)
            {
                return;
            }

            int spellLevel = this.m_data.GetRageOnHitSpellLevel(this.m_level);

            if (spellData.GetSpeedBoost(spellLevel) != 0 || spellData.GetAttackSpeedBoost(spellLevel) != 0 || spellData.GetDamageBoostPercent(spellLevel) != 0)
            {
                this.m_parent.GetLevel().BoostCharacter(target, spellData.GetSpeedBoost(spellLevel), spellData.GetSpeedBoost2(spellLevel),
                                                        spellData.GetDamageBoostPercent(spellLevel), spellData.GetAttackSpeedBoost(spellLevel),
                                                        spellData.GetBoostTimeMS(spellLevel) / 16, false, 2, 2);
            }
        }

        public void ProcessDamageTaken(int damage)
        {
            if (this.m_combatData.HasProperty(42))
            {
                if (this.m_random.Rand(100) < this.m_combatData.GetSpawnnedTroopsChancePercentage() && this.m_active && this.m_combatData.HasProperty(37))
                {
                    int spawnInterval = this.m_activationDuration / LogicMath.Max(this.m_combatData.GetSpawnDelayBetweenHitsMS(), 1);

                    if (spawnInterval != this.m_lastSpawnInterval)
                    {
                        int troopCount = this.m_combatData.GetTroopCount();

                        if (this.m_spawnedTroopCount < troopCount)
                        {
                            this.m_lastSpawnInterval = spawnInterval;

                            if (this.m_combatData.HasProperty(43))
                            {
                                int damagePerTroop = 100 * this.m_combatData.GetSpawnnedTroopsPerDamage();
                                troopCount = (this.m_damageTaken - damagePerTroop * this.m_spawnedTroopCount) / damagePerTroop;
                            }

                            int troopsLeft = troopCount - this.m_spawnedTroopCount;

                            this.SpawnTroops(troopsLeft > 0 ? LogicMath.Min(troopsLeft, this.m_combatData.GetSpawnnedTroopsPerHit()) : 0);
                        }
                    }
                }
            }

            this.m_damageTaken += damage;

            if (this.m_combatData.HasProperty(43))
            {
                this.ProcessAbility();
            }

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_activationCriteriaMask & 0x4) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
        }

        public void HandleRecallActivationEffect(bool activate)
        {
            LogicGameObjectListener listener = this.m_parent.GetListener();

            if (listener == null)
            {
                return;
            }

            listener.GetAbilityActivationEffect();
            LogicEffectData effect = listener.GetAbilityEffect() ?? this.m_combatData.GetAbilityEffect();

            if (activate)
            {
                if (effect != null && this.ShouldBeActive())
                {
                    listener.PlayEffect(effect);
                }

                listener.OnAbilityStart();
            }
            else
            {
                if (effect != null)
                {
                    listener.StopEffects(effect);
                }

                listener.OnAbilityEnd();
            }
        }

        public void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            if (this.m_auraSpell == gameObject)
            {
                this.m_auraSpell = null;
            }

            int index = this.m_penetratedTargets != null ? this.m_penetratedTargets.IndexOf(gameObject) : -1;

            if (index != -1)
            {
                this.m_penetratedTargets.Remove(index);
            }

            index = this.m_reflectTargets != null ? this.m_reflectTargets.IndexOf(gameObject) : -1;

            if (index != -1)
            {
                this.m_reflectTargets[index] = null;
            }
        }

        public bool HasPropertyActive(int property)
        {
            return this.m_active && this.m_combatData.HasProperty(property);
        }

        public bool HasProperty(int property)
        {
            return this.m_combatData.HasProperty(property);
        }

        public bool IsConsideredAttackingAbility()
        {
            return this.m_data.IsConsideredAttackingAbility(this.m_level);
        }

        public bool HasTroopsLeftToSpawn()
        {
            int troopsLeft = this.m_combatData.GetTroopCount() - this.m_spawnedTroopCount;

            return troopsLeft > 0 && LogicMath.Min(troopsLeft, this.m_combatData.GetSpawnnedTroopsPerHit()) > 0 && this.m_combatData.HasProperty(37);
        }

        public LogicSpecialAbilityCombatData GetCombatDataForStatGetType(int statGetType)
        {
            switch (statGetType)
            {
                case 1:
                case 4:
                    return this.m_data.GetCombatData(this.m_level >= 0 ? LogicMath.Min(this.m_level + 1, this.m_data.GetLevelCount() - 1) : 0);
                case 2:
                    return this.m_data.GetCombatData(this.m_data.GetLevelCount() - 1);
                default:
                    return this.m_data.GetCombatData(this.m_level);
            }
        }
    }
}
