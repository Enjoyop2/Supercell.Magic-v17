namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicSpecialAbilityComponent : LogicComponent
    {
        private readonly LogicArrayList<LogicSpecialAbility> m_specialAbilities;

        private int m_value40;
        private int m_value44;
        private bool m_value48;

        public LogicSpecialAbilityComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_specialAbilities = new LogicArrayList<LogicSpecialAbility>();
            this.m_value40 = -1;
            this.m_value44 = -1;
            this.m_value48 = true;
        }

        public LogicSpecialAbilityComponent(LogicGameObject gameObject, LogicArrayList<LogicSpecialAbilityData> abilities, LogicArrayList<int> levels) : this(gameObject)
        {
            for (int i = 0, size = abilities.Size(); i < size; i++)
            {
                this.AddSpecialAbility(abilities[i], levels[i] - 1);
            }
        }

        public LogicArrayList<LogicSpecialAbility> GetSpecialAbilities()
        {
            return this.m_specialAbilities;
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.SPECIAL_ABILITY;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.ClearSpecialAbilities();
        }

        public void ClearSpecialAbilities()
        {
            this.m_value44 = -1;
            this.m_specialAbilities.Clear();
        }

        public void AddSpecialAbility(LogicSpecialAbilityData data, int level)
        {
            this.AddSpecialAbility(new LogicSpecialAbility(data, data.GetCombatData(level), this, level));
        }

        public void AddSpecialAbility(LogicSpecialAbility specialAbility)
        {
            int priority = specialAbility.GetData().GetPriority();
            int index = 0;

            while (index < this.m_specialAbilities.Size() && this.m_specialAbilities[index].GetData().GetPriority() >= priority)
            {
                index += 1;
            }

            this.m_value44 = -1;
            this.m_specialAbilities.Add(index, specialAbility);
        }

        public void SetData(LogicArrayList<LogicSpecialAbilityData> abilities, LogicArrayList<int> levels)
        {
            this.ClearSpecialAbilities();

            for (int i = 0, size = abilities.Size(); i < size; i++)
            {
                this.AddSpecialAbility(abilities[i], levels[i] - 1);
            }
        }

        public override void RemoveGameObjectReferences(LogicGameObject gameObject)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].RemoveGameObjectReferences(gameObject);
            }
        }

        public void RemoveSpecialAbility(LogicSpecialAbilityData data)
        {
            for (int i = 0; i < this.m_specialAbilities.Size(); i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.GetData() == data)
                {
                    this.m_value44 = -1;
                    this.m_specialAbilities.Remove(i);

                    if (specialAbility.IsActive())
                    {
                        specialAbility.DeactivateAbility();
                    }

                    break;
                }
            }
        }

        public void CopyGivenAbilities(LogicSpecialAbilityComponent component)
        {
            if (component == null || component == this)
            {
                return;
            }

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (!specialAbility.GetValue203() || !specialAbility.IsActive() && !specialAbility.GetValue204())
                {
                    continue;
                }

                LogicSpecialAbility copy = component.GetSpecialAbility(specialAbility.GetData(), specialAbility.GetLevel());

                if (copy != null)
                {
                    copy.CopyLongerActivation(specialAbility);
                }
                else
                {
                    copy = new LogicSpecialAbility(specialAbility.GetData(), specialAbility.GetCombatData(), component, specialAbility.GetLevel());
                    copy.CopyState(specialAbility);
                    component.AddSpecialAbility(copy);
                }
            }
        }

        public LogicSpecialAbility GetSpecialAbility(LogicSpecialAbilityData data, int level)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].GetData() == data && this.m_specialAbilities[i].GetLevel() == level)
                {
                    return this.m_specialAbilities[i];
                }
            }

            return null;
        }

        public LogicSpecialAbility GetSpecialAbility(LogicSpecialAbilityData data)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].GetData() == data)
                {
                    return this.m_specialAbilities[i];
                }
            }

            return null;
        }

        public override void Tick()
        {
            if (this.m_value44 == -1)
            {
                this.m_value44 = 0;

                for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
                {
                    if (this.m_specialAbilities[i].HasProximityCriteria())
                    {
                        this.m_value44 += 1;
                    }
                }
            }

            if (this.m_value44 < 1)
            {
                return;
            }

            LogicLevel level = this.m_parent.GetLevel();

            if (level == null || !level.IsInCombatState() || level.GetGameMode().GetNextStageDelayMillis() >= 0 || this.m_parent.GetVillageType() != level.GetVillageType())
            {
                this.ResetProximity();
                return;
            }

            int modulo = LogicDataTables.GetGlobals().GetProximityTickModulo();

            if (modulo >= 1)
            {
                if (this.m_value40 == -1)
                {
                    if (this.m_parent.GetGlobalID() == 0)
                    {
                        return;
                    }

                    this.m_value40 = this.m_parent.GetGlobalID() % modulo;
                }

                this.m_value40 += 1;

                if (this.m_value40 % modulo != 0)
                {
                    return;
                }

                this.m_value40 = 0;
            }

            int maxRadius = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasProximityCriteria())
                {
                    maxRadius = LogicMath.Max(maxRadius, this.m_specialAbilities[i].GetProximityRadius());
                }
            }

            if (maxRadius < 1)
            {
                this.ResetProximity();
                return;
            }

            LogicArrayList<LogicGameObject> characters = this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasProximityCriteria())
                {
                    this.m_specialAbilities[i].UpdateProximity(characters);
                    this.m_value48 = false;
                }
            }
        }

        private void ResetProximity()
        {
            if (!this.m_value48)
            {
                this.m_value48 = true;

                for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
                {
                    this.m_specialAbilities[i].ResetProximity();
                }
            }
        }

        public override void SubTick()
        {
            for (int i = 0; i < this.m_specialAbilities.Size(); i++)
            {
                if (!this.m_specialAbilities[i].IsPausedByRecall())
                {
                    this.m_specialAbilities[i].SubTick();
                }
            }
        }

        public void RestartActivationTime()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].RestartActivationTime();
            }
        }

        public void ProcessRecall()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessRecall();
            }
        }

        public void PlaceCommand()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ReceivedPlaceCommand();
            }
        }

        internal bool DeactivateAfterPlayerInput()
        {
            bool processed = false;
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility ability = this.m_specialAbilities[i];
                if (ability.IsActive() && ability.GetData().GetDeactivateAfterPlayerInput(ability.GetLevel()) &&
                    (ability.GetActivationCount() == 0 || ability.GetData().GetActivationCooldown(ability.GetLevel()) - ability.GetElapsedTime() + ability.GetCooldownStartTime() <= 0))
                {
                    ability.ReceivedPlayerInput();
                    processed = true;
                }
            }

            return processed;
        }

        public void PlayerActiveInput()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ReceivedPlayerInput();
            }
        }

        public void TargetingTimerReset()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].TargetingTimerReset();
            }
        }

        public void ProcessOtherCharDeathEvent(LogicCharacter character)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessOtherCharDeathEvent(character);
            }
        }

        public void ProcessHeroDeath()
        {
            for (int i = this.m_specialAbilities.Size() - 1; i >= 0; i--)
            {
                if (i < this.m_specialAbilities.Size() && this.m_specialAbilities[i].GetData().GetActiveAfterPlayerInput(this.m_specialAbilities[i].GetLevel()))
                {
                    this.m_specialAbilities[i].DeactivateAfterDeath();
                }
            }
        }

        public void ProcessDeathEvent()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessDeathEvent();
            }
        }

        public void ProcessBecomingTargetable()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessBecomingTargetable();
            }
        }

        public void ProcessMasterDeath()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessMasterDeath();
            }
        }

        public bool HealOnAbilityActivation()
        {
            bool healed = false;
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
                healed |= this.m_specialAbilities[i].HealOnAbilityActivation();
            return healed;
        }

        public bool ProcessSimulatePlayerInputOnDeathEvent()
        {
            bool processed = false;
            int size = this.m_specialAbilities.Size();

            for (int i = 0; i < size; i++)
            {
                LogicSpecialAbility ability = this.m_specialAbilities[i];
                if (ability.HasHealOrShieldInActivation())
                {
                    bool canSave = !ability.IsHealedOnActivation() || ability.HasProperty(26);
                    processed |= ability.ProcessSimulatePlayerInputOnDeathEvent() && canSave;
                }
            }

            bool pendingOnly = !processed && this.m_parent.IsHero();
            for (int i = 0; i < size; i++)
            {
                LogicSpecialAbility ability = this.m_specialAbilities[i];
                if (!ability.HasHealOrShieldInActivation() && (!pendingOnly || ability.IsActivationPending()))
                    ability.ProcessSimulatePlayerInputOnDeathEvent();
            }

            if (processed)
                this.HealOnAbilityActivation();

            return processed;
        }

        public void ApplyPoisonOnHit(LogicGameObject target)
        {
            if (target.GetGameObjectType() == LogicGameObjectType.CHARACTER && target.IsAlive())
            {
                for (int i = 0; i < this.m_specialAbilities.Size(); i++)
                {
                    this.m_specialAbilities[i].ApplyPoisonOnHit(target);
                }
            }
        }

        public void ApplyRageOnHit(LogicGameObject target)
        {
            for (int i = 0; i < this.m_specialAbilities.Size(); i++)
            {
                this.m_specialAbilities[i].ApplyRageOnHit(target);
            }
        }

        public void ProcessDamageTaken(int damage)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessDamageTaken(damage);
            }
        }

        public void DeactivateAbilities()
        {
            for (int i = 0; i < this.m_specialAbilities.Size(); i++)
            {
                if (this.m_specialAbilities[i].IsActive())
                {
                    this.m_specialAbilities[i].DeactivateAbility();
                }
            }
        }

        public void HandleRecallActivationEffect(bool activate)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].HandleRecallActivationEffect(activate);
            }
        }

        public void ResetCooldowns()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                specialAbility.SetCooldownStartTime(specialAbility.GetElapsedTime() - specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel()));
            }
        }

        public void SyncExtraLevelAbilities(int activationCount, int cooldownStartTime)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.GetData().GetActiveOnExtraPowerLevel(specialAbility.GetLevel()) != 0)
                {
                    specialAbility.SetActivationCount(activationCount);
                    specialAbility.SetCooldownStartTime(cooldownStartTime);
                }
            }
        }

        public int GetSpeedBoost()
        {
            int speedBoost = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(46))
                {
                    speedBoost = LogicMath.Max(speedBoost, specialAbility.GetCombatData().GetSpeedBoost());
                }
            }

            return speedBoost;
        }

        public bool CanTargetInvisibleEnemies()
        {
            bool canTargetInvisibleEnemies = false;

            for (int i = 0, size = this.GetHighestPrioritySize(73); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasPropertyActive(73))
                {
                    canTargetInvisibleEnemies |= this.m_specialAbilities[i].GetCombatData().GetCanTargetInvisibleEnemies();
                }
            }

            return canTargetInvisibleEnemies;
        }

        // The active abilities with the highest priority decide.
        private int GetHighestPrioritySize(int property)
        {
            int priority = int.MinValue;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasPropertyActive(property))
                {
                    if (this.m_specialAbilities[i].GetData().GetPriority() < priority)
                    {
                        return i;
                    }

                    priority = this.m_specialAbilities[i].GetData().GetPriority();
                }
            }

            return this.m_specialAbilities.Size();
        }

        public int GetHealthOverride(int statGetType)
        {
            int healthOverride = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(53); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(53))
                {
                    healthOverride = LogicMath.Max(healthOverride, specialAbility.GetCombatDataForStatGetType(statGetType).GetHealthOverride());
                }
            }

            return healthOverride;
        }

        public int GetDamage(int statGetType)
        {
            int damage = -10000;

            for (int i = 0, size = this.GetHighestPrioritySize(4); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(4))
                {
                    LogicSpecialAbilityCombatData combatData = specialAbility.GetCombatDataForStatGetType(statGetType);

                    damage = LogicMath.Max(damage, combatData.GetDamage() > 0 ? combatData.GetDamage() : combatData.GetSingleHitDamage());
                }
            }

            return damage;
        }

        public int GetDamageRadius(int statGetType)
        {
            int damageRadius = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(18); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(18))
                {
                    damageRadius = LogicMath.Max(damageRadius, specialAbility.GetCombatDataForStatGetType(statGetType).GetDamageRadius());
                }
            }

            return damageRadius;
        }

        public int GetExtraDamageFlat()
        {
            int extraDamageFlat = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(40))
                {
                    extraDamageFlat += specialAbility.GetCombatData().GetExtraDamageFlat();
                }
            }

            return extraDamageFlat;
        }

        public int GetExtraDamagePercentageAgainstTarget()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(39))
                {
                    return specialAbility.GetCombatData().GetExtraDamagePercentageAgainstTarget();
                }
            }

            return 0;
        }

        public LogicData GetExtraDamageTarget()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(39))
                {
                    return specialAbility.GetCombatData().GetExtraDamageTarget();
                }
            }

            return null;
        }

        public int GetExtraDamageTaken()
        {
            int extraDamageTaken = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(45))
                {
                    extraDamageTaken += specialAbility.GetCombatData().GetExtraDamageTaken();
                }
            }

            return extraDamageTaken;
        }

        public int GetLootIncreasePercentage()
        {
            int lootIncreasePercentage = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(66); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(66))
                {
                    lootIncreasePercentage = LogicMath.Max(lootIncreasePercentage, specialAbility.GetCombatData().GetLootIncreasePercentage());
                }
            }

            return lootIncreasePercentage;
        }

        public int GetAttackRange()
        {
            int attackRange = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(0); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(0))
                {
                    attackRange = LogicMath.Max(attackRange, specialAbility.GetCombatData().GetAttackRange());
                }
            }

            return attackRange;
        }

        public int GetMinAttackRange()
        {
            int minAttackRange = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(1); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(1))
                {
                    minAttackRange = LogicMath.Max(minAttackRange, specialAbility.GetCombatData().GetMinAttackRange());
                }
            }

            return minAttackRange;
        }

        public int GetAttackSpeed(int statGetType)
        {
            int attackSpeed = int.MaxValue;

            for (int i = 0, size = this.GetHighestPrioritySize(3); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(3))
                {
                    attackSpeed = LogicMath.Min(attackSpeed, specialAbility.GetCombatDataForStatGetType(statGetType).GetAttackSpeed());
                }
            }

            return attackSpeed;
        }

        public int GetCooldownSpeed()
        {
            int cooldownSpeed = int.MaxValue;

            for (int i = 0, size = this.GetHighestPrioritySize(2); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(2))
                {
                    cooldownSpeed = LogicMath.Min(cooldownSpeed, specialAbility.GetCombatData().GetCoolDownOverride());
                }
            }

            return cooldownSpeed;
        }

        public int GetTargetKilledCooldownTimer()
        {
            int cooldown = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(72); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(72))
                {
                    cooldown = LogicMath.Max(cooldown, specialAbility.GetData().GetTargetKilledCooldownTimer(specialAbility.GetLevel()));
                }
            }

            return cooldown;
        }

        public int GetFiringSpeed()
        {
            return (this.HasOverrideActive(3) ? this.GetAttackSpeed(0) : 0) - (this.HasOverrideActive(2) ? this.GetCooldownSpeed() : 0);
        }

        public bool HasOverrideActive(int property)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasPropertyActive(property))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsJumper()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasPropertyActive(12))
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetTriggersTraps(bool triggersTraps)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(70))
                {
                    return specialAbility.GetCombatData().GetTriggersTraps();
                }
            }

            return triggersTraps;
        }

        public bool GetIncreasingDamage()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(20); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(20) && specialAbility.GetCombatData().GetIncreasingDamage())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetProjectileBounces()
        {
            int projectileBounces = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(21); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(21))
                {
                    projectileBounces = LogicMath.Max(projectileBounces, specialAbility.GetCombatData().GetProjectileBounces());
                }
            }

            return projectileBounces;
        }

        public int GetChainShootingDistance()
        {
            int chainShootingDistance = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(21); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(21))
                {
                    chainShootingDistance = LogicMath.Max(chainShootingDistance, specialAbility.GetCombatData().GetChainShootingDistance());
                }
            }

            return chainShootingDistance;
        }

        public int GetChainAttackDistance()
        {
            int chainAttackDistance = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31))
                {
                    chainAttackDistance = LogicMath.Max(chainAttackDistance, specialAbility.GetCombatData().GetChainAttackDistance());
                }
            }

            return chainAttackDistance;
        }

        public int GetChainAttackDepth()
        {
            int chainAttackDepth = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31))
                {
                    chainAttackDepth = LogicMath.Max(chainAttackDepth, specialAbility.GetCombatData().GetChainAttackDepth());
                }
            }

            return chainAttackDepth;
        }

        public int GetChainAttackFactor()
        {
            int chainAttackFactor = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31))
                {
                    chainAttackFactor = LogicMath.Max(chainAttackFactor, specialAbility.GetCombatData().GetChainAttackFactor());
                }
            }

            return chainAttackFactor;
        }

        public int GetChainAttackDelay()
        {
            int chainAttackDelay = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31))
                {
                    chainAttackDelay = LogicMath.Max(chainAttackDelay, specialAbility.GetCombatData().GetChainAttackDelay());
                }
            }

            return chainAttackDelay;
        }

        public bool IsChainAttackFrostOrStunEnabled()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31) && specialAbility.GetCombatData().IsChainAttackFrostOrStunEnabled())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetChainAttackDamageReductionPercent()
        {
            int chainAttackDamageReductionPercent = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31))
                {
                    chainAttackDamageReductionPercent = LogicMath.Max(chainAttackDamageReductionPercent, specialAbility.GetCombatData().GetChainAttackDamageReductionPercent());
                }
            }

            return chainAttackDamageReductionPercent;
        }

        public bool IsChainAttackKeepOriginalDamageForInitialHit()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31) && specialAbility.GetData().GetChainAttackKeepOriginalDamageForInitialHit(specialAbility.GetLevel()))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsChainAttackAllowMultipleChains()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(31); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31) && specialAbility.GetData().GetChainAttackAllowMultipleChains(specialAbility.GetLevel()))
                {
                    return true;
                }
            }

            return false;
        }

        public LogicEffectData GetChainAttackEffect()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31))
                {
                    return specialAbility.GetCombatData().GetChainAttackEffect();
                }
            }

            return null;
        }

        public LogicEffectData GetPreAttackEffect()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(32))
                {
                    return specialAbility.GetCombatData().GetPreAttackEffect();
                }
            }

            return null;
        }

        public LogicEffectData GetAttackEffect()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(14))
                {
                    return specialAbility.GetCombatData().GetAttackEffect();
                }
            }

            return null;
        }

        public int GetFrostOnHitTime()
        {
            int frostOnHitTime = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(13); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(13))
                {
                    frostOnHitTime = LogicMath.Max(frostOnHitTime, specialAbility.GetCombatData().GetFrostOnHitTime());
                }
            }

            return frostOnHitTime;
        }

        public int GetFrostOnHitPercent()
        {
            int frostOnHitPercent = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(13); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(13))
                {
                    frostOnHitPercent = LogicMath.Max(frostOnHitPercent, specialAbility.GetCombatData().GetFrostOnHitPercent());
                }
            }

            return frostOnHitPercent;
        }

        public int GetStunOnHitTime(int statGetType)
        {
            int stunOnHitTime = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(54); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(54))
                {
                    stunOnHitTime = LogicMath.Max(stunOnHitTime, specialAbility.GetCombatDataForStatGetType(statGetType).GetStunOnHitTime());
                }
            }

            return stunOnHitTime;
        }

        public bool GetSmoothJump()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(15); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(15) && specialAbility.GetCombatData().GetSmoothJump())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetJumpHeightPercent()
        {
            int jumpHeightPercent = 100;

            for (int i = 0, size = this.GetHighestPrioritySize(16); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(16))
                {
                    jumpHeightPercent = LogicMath.Min(jumpHeightPercent, specialAbility.GetCombatData().GetJumpHeightPercentage());
                }
            }

            return jumpHeightPercent;
        }

        public LogicProjectileData GetProjectile(LogicGameObject target = null)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(10))
                {
                    return specialAbility.GetCombatData().GetProjectile(target);
                }
            }

            return null;
        }

        public LogicProjectileData GetActivationProjectile()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.GetCombatData().GetProjectileOnActivation() != null && specialAbility.HasPropertyActive(10))
                {
                    return specialAbility.GetCombatData().GetProjectileOnActivation();
                }
            }

            return null;
        }

        public LogicEffectData GetHitEffect()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(17))
                {
                    return specialAbility.GetCombatData().GetHitEffect();
                }
            }

            return null;
        }

        public bool HasOverrideUnused(int property)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasProperty(property) && specialAbility.GetActivationCount() < specialAbility.GetData().GetMaxActivations(specialAbility.GetLevel()))
                {
                    return true;
                }
            }

            return false;
        }

        public LogicSpecialAbility GetSpecialAbilitiesWithHigherCooldownRemaining(bool playerInputOnly = false)
        {
            LogicSpecialAbility result = null;
            int highestCooldown = -1;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];
                if (playerInputOnly && !specialAbility.CanBeActivatedByPlayer())
                    continue;

                if (specialAbility.GetActivationCount() != 0)
                {
                    int cooldown = specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel()) - specialAbility.GetElapsedTime() + specialAbility.GetCooldownStartTime();

                    if (cooldown > 0 && cooldown > highestCooldown)
                    {
                        highestCooldown = cooldown;
                        result = specialAbility;
                    }
                }
            }

            return result;
        }

        public LogicSpecialAbility GetSpecialAbilitiesWithHigherCooldown(bool playerInputOnly = false)
        {
            LogicSpecialAbility result = null;
            int highestCooldown = -1;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];
                if (playerInputOnly && !specialAbility.CanBeActivatedByPlayer())
                    continue;

                int cooldown = specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel());

                if (cooldown > highestCooldown)
                {
                    highestCooldown = specialAbility.GetActivationCount() != 0
                        ? LogicMath.Max(cooldown - specialAbility.GetElapsedTime() + specialAbility.GetCooldownStartTime(), 0)
                        : 0;
                    result = specialAbility;
                }
            }

            return result;
        }

        public bool AreAllSpecialAbilitiesInCooldown()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.GetActivationCount() == 0 ||
                    specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel()) - specialAbility.GetElapsedTime() + specialAbility.GetCooldownStartTime() <= 0)
                {
                    return false;
                }
            }

            return true;
        }

        public bool HealOnActivationPending()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasPropertyActive(35) && !this.m_specialAbilities[i].IsHealedOnActivation())
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetReflectsDamage()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(23); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(23) && specialAbility.GetCombatData().GetReflectsDamage())
                {
                    return true;
                }
            }

            return false;
        }

        public bool ReflectsMovableCharacterDamage()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].IsActive() && this.m_specialAbilities[i].ReflectsMovableCharacterDamage())
                {
                    return true;
                }
            }

            return false;
        }

        public void ReflectDamage(LogicGameObject attacker, int damage)
        {
            for (int i = 0; i < this.m_specialAbilities.Size(); i++)
            {
                this.m_specialAbilities[i].ReflectDamage(attacker, damage);
            }
        }

        public int GetDieDamage()
        {
            int dieDamage = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(28); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(28))
                {
                    dieDamage = LogicMath.Max(dieDamage, specialAbility.GetCombatData().GetDieDamage());
                }
            }

            return dieDamage;
        }

        public int GetDieDamageRadius()
        {
            int dieDamageRadius = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(86); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(86))
                {
                    dieDamageRadius = LogicMath.Max(dieDamageRadius, specialAbility.GetCombatData().GetDieDamageRadius());
                }
            }

            return dieDamageRadius;
        }

        public LogicGameObject GetCustomTarget()
        {
            LogicGameObject customTarget = null;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.IsActive() && specialAbility.GetSourceObject() != null)
                {
                    customTarget = specialAbility.GetSourceObject();
                }
            }

            return customTarget;
        }

        internal bool HasAbsorbShield()
        {
            for (int i = 0; i < this.m_specialAbilities.Size(); i++)
            {
                LogicSpecialAbility ability = this.m_specialAbilities[i];
                if (ability.IsActive() && ability.GetData().GetAbsorbChargeMax(ability.GetLevel()) > 0)
                    return true;
            }
            return false;
        }

        public int GetShieldPercent(bool includeAbsorb = true)
        {
            int shieldPercent = 0;
            int priority = int.MinValue;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(26) && (includeAbsorb || specialAbility.GetData().GetAbsorbChargeMax(specialAbility.GetLevel()) <= 0))
                {
                    if (specialAbility.GetData().GetPriority() < priority)
                    {
                        break;
                    }

                    priority = specialAbility.GetData().GetPriority();
                    shieldPercent = LogicMath.Max(shieldPercent, specialAbility.GetCombatData().GetShieldProtectionPercent());
                }
            }

            return shieldPercent;
        }

        public int GetTrapShieldPercent()
        {
            int trapShieldPercent = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(27); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(27))
                {
                    trapShieldPercent = LogicMath.Max(trapShieldPercent, specialAbility.GetCombatData().GetTrapShieldProtectionPercent());
                }
            }

            return trapShieldPercent;
        }

        public bool GetIsInvisible()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(34) && specialAbility.GetCombatData().IsInvisible())
                {
                    return true;
                }
            }

            return false;
        }

        public LogicData GetPreferredTarget()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(19))
                {
                    return specialAbility.GetCombatData().GetPreferedTargetBuildingClass();
                }
            }

            return null;
        }

        public bool IsSpecialAbilityDataInCooldown(LogicSpecialAbilityData data)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.GetData() == data &&
                    specialAbility.GetActivationCount() != 0 &&
                    data.GetActivationCooldown(specialAbility.GetLevel()) - specialAbility.GetElapsedTime() + specialAbility.GetCooldownStartTime() > 0)
                {
                    return true;
                }
            }

            return false;
        }

        public bool CanBeActivatedByPlayer()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];
                if (specialAbility.CanBeActivatedByPlayer())
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasUnusedOrActiveAttackingAbility()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];
                int maxActivations = specialAbility.GetData().GetMaxActivations(specialAbility.GetLevel());

                if ((specialAbility.GetActivationCount() < maxActivations || maxActivations == 0 || specialAbility.IsActive()) && specialAbility.IsConsideredAttackingAbility())
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsWaitingToSpawnUnits()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].IsActivationPending() && this.m_specialAbilities[i].HasTroopsLeftToSpawn())
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetFightWithGroups()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(33); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(33) && specialAbility.GetCombatData().GetFightWithGroups())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetSelfDamagePerHit()
        {
            int selfDamagePerHit = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.IsActive())
                {
                    selfDamagePerHit += specialAbility.GetCombatData().GetSelfDamagePerHit();
                }
            }

            return selfDamagePerHit;
        }

        public int GetPenetratingExtraRange()
        {
            int penetratingExtraRange = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(41); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(41))
                {
                    penetratingExtraRange = LogicMath.Max(penetratingExtraRange, specialAbility.GetCombatData().GetPenetratingExtraRange());
                }
            }

            return penetratingExtraRange;
        }

        public int GetPenetratingRadius()
        {
            int penetratingRadius = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(41); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(41))
                {
                    penetratingRadius = LogicMath.Max(penetratingRadius, specialAbility.GetCombatData().GetPenetratingRadius());
                }
            }

            return penetratingRadius;
        }

        public int GetDeactivationTime(int property)
        {
            int deactivationTime = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(property); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(property))
                {
                    deactivationTime = LogicMath.Max(deactivationTime, specialAbility.GetData().GetDeactivateAfterTime(specialAbility.GetLevel()));
                }
            }

            return deactivationTime;
        }

        public int GetPreactivationDelay(int property)
        {
            int preactivationDelay = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(property); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(property))
                {
                    preactivationDelay = LogicMath.Max(preactivationDelay, specialAbility.GetData().GetPreActivationDelayTime(specialAbility.GetLevel()));
                }
            }

            return preactivationDelay;
        }

        public int GetActivationTimer(int property)
        {
            int activationTimer = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(property); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(property))
                {
                    activationTimer = LogicMath.Max(activationTimer, specialAbility.GetElapsedTime() - specialAbility.GetLastActivationTime());
                }
            }

            return activationTimer;
        }

        public int GetDeactivationTimeOfCurrentlyActiveAbility(bool remaining)
        {
            int deactivationTime = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.IsActive())
                {
                    int time = specialAbility.GetData().GetDeactivateAfterTime(specialAbility.GetLevel());

                    if (remaining)
                    {
                        time += specialAbility.GetLastActivationTime() - specialAbility.GetElapsedTime();
                    }

                    deactivationTime = LogicMath.Max(deactivationTime, time);
                }
            }

            return deactivationTime;
        }

        public string GetOverrideExportName()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(59))
                {
                    return specialAbility.GetCombatData().GetOverrideExportName();
                }
            }

            return string.Empty;
        }

        public string GetOverrideExportNameBase()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(60))
                {
                    return specialAbility.GetCombatData().GetOverrideExportNameBase();
                }
            }

            return string.Empty;
        }

        public string GetOverrideTID()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(61))
                {
                    return specialAbility.GetCombatData().GetOverrideTID();
                }
            }

            return string.Empty;
        }

        public string GetOverrideInfoTID()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(62))
                {
                    return specialAbility.GetCombatData().GetOverrideInfoTID();
                }
            }

            return string.Empty;
        }

        public LogicArrayList<int> GetOverrideStatBars()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(63))
                {
                    return specialAbility.GetCombatData().GetOverrideStatBars();
                }
            }

            return null;
        }

        public LogicData GetOverridePreviewScenario()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(64))
                {
                    return specialAbility.GetCombatData().GetOverridePreviewScenario();
                }
            }

            return null;
        }

        public bool GetRetargetAfterHit()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(56); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(56) && specialAbility.GetCombatData().GetRetargetAfterHit())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetBurstCount(int statGetType)
        {
            int burstCount = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(57); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(57))
                {
                    burstCount = LogicMath.Max(burstCount, specialAbility.GetCombatDataForStatGetType(statGetType).GetBurstCount());
                }
            }

            return burstCount;
        }

        public int GetBurstDelay()
        {
            int burstDelay = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(58); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(58))
                {
                    burstDelay = LogicMath.Max(burstDelay, specialAbility.GetCombatData().GetBurstDelay());
                }
            }

            return burstDelay;
        }

        public int GetAmmoCount()
        {
            int ammoCount = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(74); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(74))
                {
                    ammoCount = LogicMath.Max(ammoCount, specialAbility.GetData().GetAmmoCount(specialAbility.GetLevel()));
                }
            }

            return ammoCount;
        }

        public bool GetMultiTargets()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(75); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(75) && specialAbility.GetCombatData().GetMultiTargets())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetNumMultiTargets()
        {
            int numMultiTargets = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(76); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(76))
                {
                    numMultiTargets = LogicMath.Max(numMultiTargets, specialAbility.GetCombatData().GetNumMultiTargets());
                }
            }

            return numMultiTargets;
        }

        public bool GetMultiHitsTarget()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(77); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(77) && specialAbility.GetData().GetMultiHitsTarget(specialAbility.GetLevel()))
                {
                    return true;
                }
            }

            return false;
        }

        public LogicSpellData GetHitSpellOverride()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(78))
                {
                    return LogicDataTables.GetSpellByName(specialAbility.GetData().GetHitSpellOverride(specialAbility.GetLevel()), specialAbility.GetData());
                }
            }

            return null;
        }

        public int GetHitSpellLevelOverride()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(79))
                {
                    return specialAbility.GetData().GetHitSpellLevelOverride(specialAbility.GetLevel());
                }
            }

            return 0;
        }

        public bool GetPreferHeroes()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(80) && specialAbility.GetData().GetPreferHeroes(specialAbility.GetLevel()))
                {
                    return true;
                }
            }

            return false;
        }

        public int GetHeroDamageMultiplier()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(81))
                {
                    return specialAbility.GetData().GetHeroDamageMultiplier(specialAbility.GetLevel());
                }
            }

            return 0;
        }

        public int GetDamagePermilHp()
        {
            int damagePermilHp = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(82); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(82))
                {
                    damagePermilHp = LogicMath.Max(damagePermilHp, specialAbility.GetData().GetDamagePermilHp(specialAbility.GetLevel()));
                }
            }

            return damagePermilHp;
        }

        public int GetSquadSplashDamageCap()
        {
            int squadSplashDamageCap = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(84); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(84))
                {
                    int cap = specialAbility.GetData().GetSquadSplashDamageCap(specialAbility.GetLevel());

                    if (cap >= 1)
                    {
                        squadSplashDamageCap = squadSplashDamageCap == 0 ? cap : LogicMath.Min(cap, squadSplashDamageCap);
                    }
                }
            }

            return squadSplashDamageCap;
        }

        public bool GetUseRemainingAmmoOnDeath()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(83) && specialAbility.GetData().GetUseRemainingAmmoOnDeath(specialAbility.GetLevel()))
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetTargetsGround()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(6); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(6) && specialAbility.GetCombatData().GetGroundTargets())
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetTargetsAir()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(5); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(5) && specialAbility.GetCombatData().GetAirTargets())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetTurnSpeed()
        {
            int turnSpeed = 0;

            for (int i = 0, size = this.GetHighestPrioritySize(67); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(67))
                {
                    turnSpeed = LogicMath.Max(turnSpeed, specialAbility.GetCombatData().GetTurnSpeed());
                }
            }

            return turnSpeed;
        }

        public bool HasFixedTargeting()
        {
            for (int i = 0, size = this.GetHighestPrioritySize(68); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(68) && specialAbility.GetCombatData().GetFixedTargeting())
                {
                    return true;
                }
            }

            return false;
        }
    }
}
