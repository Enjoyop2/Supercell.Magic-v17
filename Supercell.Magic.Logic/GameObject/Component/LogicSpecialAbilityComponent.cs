namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>
    ///     The abilities of a game object and what the active ones of them override. The properties are those of
    ///     <see cref="LogicSpecialAbilityCombatData" />. The abilities come from the data of the object or from its other components, so
    ///     the component has nothing of its own in the home JSON.
    /// </summary>
    public class LogicSpecialAbilityComponent : LogicComponent
    {
        private readonly LogicArrayList<LogicSpecialAbility> m_specialAbilities;

        public LogicSpecialAbilityComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_specialAbilities = new LogicArrayList<LogicSpecialAbility>();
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
            this.m_specialAbilities.Clear();
        }

        public void AddSpecialAbility(LogicSpecialAbilityData data, int level)
        {
            this.m_specialAbilities.Add(new LogicSpecialAbility(data, data.GetCombatData(level), this, level));
        }

        public void AddSpecialAbility(LogicSpecialAbility specialAbility)
        {
            this.m_specialAbilities.Add(specialAbility);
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
                    if (specialAbility.IsActive())
                    {
                        specialAbility.DeactivateAbility();
                    }

                    this.m_specialAbilities.Remove(i);
                }
            }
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

        public override void SubTick()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].SubTick();
            }
        }

        public void PlaceCommand()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ReceivedPlaceCommand();
            }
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

        public void ProcessDeathEvent()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessDeathEvent();
            }
        }

        public void ProcessMasterDeath()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].ProcessMasterDeath();
            }
        }

        public bool ProcessSimulatePlayerInputOnDeathEvent()
        {
            bool processed = false;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                processed |= this.m_specialAbilities[i].ProcessSimulatePlayerInputOnDeathEvent();
            }

            return processed;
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
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                this.m_specialAbilities[i].DeactivateAbility();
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

                specialAbility.SetValue212(specialAbility.GetValue192() - specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel()));
            }
        }

        /// <summary>The abilities of the levels of the extra power share one cooldown.</summary>
        public void SyncExtraLevelAbilities(int activationCount, int cooldownStartTime)
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.GetData().GetActiveOnExtraPowerLevel(specialAbility.GetLevel()) != 0)
                {
                    specialAbility.SetValue228(activationCount);
                    specialAbility.SetValue212(cooldownStartTime);
                }
            }
        }

        public int GetHealthOverride(int statGetType)
        {
            int healthOverride = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(2))
                {
                    cooldownSpeed = LogicMath.Min(cooldownSpeed, specialAbility.GetCombatData().GetCoolDownOverride());
                }
            }

            return cooldownSpeed;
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

        public bool GetIncreasingDamage()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(31))
                {
                    chainAttackDamageReductionPercent = LogicMath.Max(chainAttackDamageReductionPercent, specialAbility.GetCombatData().GetChainAttackDamageReductionPercent());
                }
            }

            return chainAttackDamageReductionPercent;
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(16))
                {
                    jumpHeightPercent = LogicMath.Min(jumpHeightPercent, specialAbility.GetCombatData().GetJumpHeightPercentage());
                }
            }

            return jumpHeightPercent;
        }

        public LogicProjectileData GetProjectile()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(10))
                {
                    return specialAbility.GetCombatData().GetProjectile();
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

                if (specialAbility.HasProperty(property) && specialAbility.GetValue228() < specialAbility.GetData().GetMaxActivations(specialAbility.GetLevel()))
                {
                    return true;
                }
            }

            return false;
        }

        public LogicSpecialAbility GetSpecialAbilitiesWithHigherCooldownRemaining()
        {
            LogicSpecialAbility result = null;
            int highestCooldown = -1;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.GetValue228() != 0)
                {
                    int cooldown = specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel()) - specialAbility.GetValue192() + specialAbility.GetValue212();

                    if (cooldown > 0 && cooldown > highestCooldown)
                    {
                        highestCooldown = cooldown;
                        result = specialAbility;
                    }
                }
            }

            return result;
        }

        public LogicSpecialAbility GetSpecialAbilitiesWithHigherCooldown()
        {
            LogicSpecialAbility result = null;
            int highestCooldown = -1;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];
                int cooldown = specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel());

                if (cooldown > highestCooldown)
                {
                    highestCooldown = specialAbility.GetValue228() != 0
                        ? LogicMath.Max(cooldown - specialAbility.GetValue192() + specialAbility.GetValue212(), 0)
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

                if (specialAbility.GetValue228() == 0 ||
                    specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel()) - specialAbility.GetValue192() + specialAbility.GetValue212() <= 0)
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
                if (this.m_specialAbilities[i].HasPropertyActive(35) && !this.m_specialAbilities[i].GetValue176())
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetReflectsDamage()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(23) && specialAbility.GetCombatData().GetReflectsDamage())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetDieDamage()
        {
            int dieDamage = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(28))
                {
                    dieDamage = LogicMath.Max(dieDamage, specialAbility.GetCombatData().GetDieDamage());
                }
            }

            return dieDamage;
        }

        public LogicGameObject GetCustomTarget()
        {
            LogicGameObject customTarget = null;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.IsActive() && specialAbility.GetValue16() != null)
                {
                    customTarget = specialAbility.GetValue16();
                }
            }

            return customTarget;
        }

        public int GetShieldPercent()
        {
            int shieldPercent = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(26))
                {
                    shieldPercent = LogicMath.Max(shieldPercent, specialAbility.GetCombatData().GetShieldProtectionPercent());
                }
            }

            return shieldPercent;
        }

        public int GetTrapShieldPercent()
        {
            int trapShieldPercent = 0;

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

        public bool HasHealOrShieldInActivation()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                if (this.m_specialAbilities[i].HasProperty(35) || this.m_specialAbilities[i].HasProperty(26))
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
                    specialAbility.GetValue228() != 0 &&
                    data.GetActivationCooldown(specialAbility.GetLevel()) - specialAbility.GetValue192() + specialAbility.GetValue212() > 0)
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
                int maxActivations = specialAbility.GetData().GetMaxActivations(specialAbility.GetLevel());

                if ((specialAbility.GetValue228() < maxActivations || maxActivations == 0) && specialAbility.GetData().GetActiveAfterPlayerInput(0))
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

                if ((specialAbility.GetValue228() < maxActivations || maxActivations == 0 || specialAbility.IsActive()) && specialAbility.IsConsideredAttackingAbility())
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
                if (this.m_specialAbilities[i].GetValue178() && this.m_specialAbilities[i].HasTroopsLeftToSpawn())
                {
                    return true;
                }
            }

            return false;
        }

        public bool GetFightWithGroups()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(property))
                {
                    activationTimer = LogicMath.Max(activationTimer, specialAbility.GetValue192() - specialAbility.GetValue208());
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
                        time += specialAbility.GetValue208() - specialAbility.GetValue192();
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
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
            {
                LogicSpecialAbility specialAbility = this.m_specialAbilities[i];

                if (specialAbility.HasPropertyActive(58))
                {
                    burstDelay = LogicMath.Max(burstDelay, specialAbility.GetCombatData().GetBurstDelay());
                }
            }

            return burstDelay;
        }

        public bool GetTargetsGround()
        {
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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

            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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
            for (int i = 0, size = this.m_specialAbilities.Size(); i < size; i++)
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
