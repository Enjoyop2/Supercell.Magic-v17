namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject.Listener;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>One ability of a game object: decides when it starts and ends and does what happens once. Times are in milliseconds.</summary>
    public class LogicSpecialAbility
    {
        private readonly LogicSpecialAbilityData m_data;
        private readonly LogicGameObject m_parent; // 40
        private readonly LogicCombatComponent m_combatComponent; // 48
        private readonly LogicMovementComponent m_movementComponent; // 56
        private readonly LogicHitpointComponent m_hitpointComponent; // 64
        private readonly LogicSpecialAbilityComponent m_specialAbilityComponent; // 72
        private readonly LogicRandom m_random; // 268

        private LogicSpecialAbilityCombatData m_combatData; // 8
        private LogicGameObject m_value16; // The object that gave the ability. It is the target and the ability ends with it.
        private LogicSpell m_value24; // The aura.
        private LogicGameObject m_value32; // The target at the activation.

        private int m_level; // 80
        private bool m_value84; // The target was dropped before the first activation.
        private bool m_value176; // Healed by this activation.
        private bool m_active; // 177
        private bool m_value178; // Waits for the activation.
        private bool m_value179; // Waits for the deactivation.
        private bool m_value180; // Got the place command.
        private bool m_value181; // The master died.
        private bool m_activatedFromGameSystem; // 182

        private int m_value184; // Time of the last player input.
        private int m_value188; // Time of the last reset of the targeting time.
        private int m_value192; // Time since the ability exists.
        private int m_value196; // Time that the current activation lasts.
        private int m_value200; // Time of the last deactivation.
        private int m_value208; // Time of the last activation.
        private int m_value212; // Time when the cooldown started.
        private int m_value216; // Hitpoints at the activation.
        private int m_value220; // Hits at the activation.
        private int m_value224; // Received hits at the activation.
        private int m_value228; // Number of activations.
        private int m_value232; // Time when the wait for the activation started.
        private int m_value236; // Time when the wait for the deactivation started.
        private int m_value240; // Last interval that spawned troops.
        private int m_value244; // Last interval that regenerated.
        private int m_value248; // Spawned troops.
        private int m_value252; // Damage taken.
        private int m_value256; // Housing space of the friendly troops that died.
        private int m_value260; // Bit mask of the activation criteria.
        private int m_value264; // Bit mask of the deactivation criteria.

        public LogicSpecialAbility(LogicSpecialAbilityData data, LogicSpecialAbilityCombatData combatData, LogicSpecialAbilityComponent specialAbilityComponent, int level)
        {
            this.m_value184 = -1;
            this.m_value188 = -1;
            this.m_value208 = -1;
            this.m_value240 = -1;
            this.m_value244 = -1;

            this.m_random = new LogicRandom();
            this.m_data = data;
            this.m_combatData = combatData;
            this.m_parent = specialAbilityComponent.GetParent();
            this.m_combatComponent = this.m_parent.GetCombatComponent();
            this.m_movementComponent = this.m_parent.GetMovementComponent();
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
                this.m_value260 |= 0x1;
            }

            if (this.m_data.GetActiveAfterPlayerInput(this.m_level))
            {
                this.m_value260 |= 0x2;
            }

            if (this.m_data.GetActiveAfterTakingDamage(this.m_level) >= 1)
            {
                this.m_value260 |= 0x4;
            }

            if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
            {
                this.m_value260 |= 0x8;
            }

            if (this.m_data.GetActiveAfterNumHits(this.m_level) >= 1)
            {
                this.m_value260 |= 0x10;
            }

            if (this.m_data.GetActivateAfterNumReceivedHits(this.m_level) >= 1)
            {
                this.m_value260 |= 0x20;
            }

            if (this.m_data.GetActiveAfterPlaceCommand(this.m_level))
            {
                this.m_value260 |= 0x40;
            }

            if (this.m_data.GetActiveOnDeath(this.m_level))
            {
                this.m_value260 |= 0x80;
            }

            if (this.m_data.GetActiveOnMasterDeath(this.m_level))
            {
                this.m_value260 |= 0x100;
            }

            if (this.m_data.GetActivateFromGameSystem(this.m_level))
            {
                this.m_value260 |= 0x200;
            }

            if (this.m_data.GetActiveOnBattleBegin(this.m_level))
            {
                this.m_value260 |= 0x400;
            }

            if (this.m_data.GetActiveAfterFriendlyHousingSpaceDied(this.m_level) >= 1)
            {
                this.m_value260 |= 0x800;
            }

            if (this.m_data.GetActiveAfterTimeTargeting(this.m_level) >= 1)
            {
                this.m_value260 |= 0x1000;
            }
        }

        public void InitializeDeactivationCriteria()
        {
            if (this.m_data.GetDeactivateAfterTime(this.m_level) >= 1)
            {
                this.m_value264 |= 0x1;
            }

            if (this.m_data.GetDeactivateAfterTime(this.m_level) < 0)
            {
                this.m_value264 |= 0x20;
            }

            if (this.m_data.GetDeactivateAfterTakingDamage(this.m_level) >= 1)
            {
                this.m_value264 |= 0x4;
            }

            if (this.m_data.GetDeactivateAfterNumberOfHits(this.m_level) >= 1)
            {
                this.m_value264 |= 0x2;
            }

            if (this.m_data.GetDeactivateAfterNumReceivedHits(this.m_level) >= 1)
            {
                this.m_value264 |= 0x10;
            }

            if (this.m_data.GetDeactivateAfterPlayerInput(this.m_level))
            {
                this.m_value264 |= 0x8;
            }

            if (this.m_data.GetDeactivateAfterMasterDies(this.m_level))
            {
                this.m_value264 |= 0x40;
            }

            if (this.m_data.GetDeactivateFromGameSystem(this.m_level))
            {
                this.m_value264 |= 0x100;
            }

            if (this.m_data.GetDeactivateAfterTimeTargeting(this.m_level) >= 1)
            {
                this.m_value264 |= 0x200;
            }

            if (this.m_data.GetDeactivateAfterTargetingTimeReset(this.m_level))
            {
                this.m_value264 |= 0x400;
            }

            if (this.m_data.GetDeactivateWhenAllSpawnsDone(this.m_level))
            {
                this.m_value264 |= 0x80;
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
        }

        public bool IsActive()
        {
            return this.m_active;
        }

        public LogicGameObject GetValue16()
        {
            return this.m_value16;
        }

        public void SetValue16(LogicGameObject gameObject)
        {
            this.m_value16 = gameObject;
        }

        public bool GetValue176()
        {
            return this.m_value176;
        }

        public bool GetValue178()
        {
            return this.m_value178;
        }

        public int GetValue192()
        {
            return this.m_value192;
        }

        public int GetValue208()
        {
            return this.m_value208;
        }

        public int GetValue212()
        {
            return this.m_value212;
        }

        public void SetValue212(int value)
        {
            this.m_value212 = value;
        }

        public int GetValue228()
        {
            return this.m_value228;
        }

        public void SetValue228(int value)
        {
            this.m_value228 = value;
        }

        public bool ShouldBeActive()
        {
            if (this.m_active)
            {
                bool allCriteriaMet = true;
                bool anyCriteriaMet = false;

                for (int i = 0; i <= 10; i++)
                {
                    if ((this.m_value264 & (1 << i)) != 0)
                    {
                        bool criteriaMet = this.IsDeactivationCriteriaMet(i);

                        allCriteriaMet &= criteriaMet;
                        anyCriteriaMet |= criteriaMet;
                    }
                }

                if (this.m_value264 != 0 && (this.m_data.GetDeactivateWhenAnyCriteriaMet(this.m_level) ? anyCriteriaMet : allCriteriaMet))
                {
                    return false;
                }
            }
            else if (!this.IsActivationCriteriaMet())
            {
                return false;
            }

            if (this.m_value16 != null && !this.m_value16.IsAlive())
            {
                this.m_value16 = null;
                return false;
            }

            return true;
        }

        public bool IsActivationCriteriaMet()
        {
            for (int i = 0; i <= 12; i++)
            {
                if ((this.m_value260 & (1 << i)) != 0 && !this.IsActivationCriteriaMet(i))
                {
                    return false;
                }
            }

            int maxActivations = this.m_data.GetMaxActivations(this.m_level);

            if (this.m_value228 >= maxActivations && maxActivations != 0)
            {
                return false;
            }

            return this.m_value228 == 0 || this.m_data.GetActivationCooldown(this.m_level) - this.m_value192 + this.m_value212 < 1;
        }

        public bool IsDeactivationCriteriaMet(int criteria)
        {
            switch (criteria)
            {
                case 0:
                    return this.m_value192 - this.m_value208 >= this.m_data.GetDeactivateAfterTime(this.m_level);
                case 1:
                    return this.m_combatComponent.GetHitCount() - this.m_value220 >= this.m_data.GetDeactivateAfterNumberOfHits(this.m_level);
                case 2:
                    return this.m_value216 - this.m_hitpointComponent.GetHitpoints() >= this.m_data.GetDeactivateAfterTakingDamage(this.m_level);
                case 3:
                    return this.m_value192 == this.m_value184;
                case 4:
                    return this.m_hitpointComponent.GetValue268() - this.m_value224 >= this.m_data.GetDeactivateAfterNumReceivedHits(this.m_level);
                case 5:
                    return true;
                case 6:
                    LogicGameObject master = this.m_parent.GetCombatComponent().GetMaster();
                    return master == null || !master.IsAlive();
                case 7:
                    return this.m_combatData.GetTroopCount() <= this.m_value248;
                case 8:
                    return !this.m_activatedFromGameSystem;
                case 9:
                    return this.m_combatComponent.GetDamageTime() >= this.m_data.GetDeactivateAfterTimeTargeting(this.m_level);
                case 10:
                    return this.m_value192 == this.m_value188;
                default:
                    return false;
            }
        }

        public bool IsActivationCriteriaMet(int criteria)
        {
            switch (criteria)
            {
                case 0:
                    return this.m_value192 - this.m_value200 >= this.m_data.GetActiveAfterTime(this.m_level);
                case 1:
                    return this.m_value192 == this.m_value184;
                case 2:
                    int damage = this.m_data.GetActiveAfterTakingDamage(this.m_level);
                    return this.m_value252 >= damage + damage * this.m_value228;
                case 3:
                    return this.m_parent.IsHero() && ((LogicCharacter) this.m_parent).GetValue344() == this.m_data.GetActiveOnExtraPowerLevel(this.m_level) - 1;
                case 4:
                    return this.m_combatComponent.GetHitCount() - this.m_value220 >= this.m_data.GetActiveAfterNumHits(this.m_level) - 1;
                case 5:
                    return this.m_hitpointComponent.GetValue268() - this.m_value224 >= this.m_data.GetActivateAfterNumReceivedHits(this.m_level);
                case 6:
                    return this.m_value180;
                case 7:
                    return this.m_hitpointComponent.GetHitpoints() < 1;
                case 8:
                    return this.m_value181;
                case 9:
                    return this.m_activatedFromGameSystem;
                case 10:
                    LogicLevel level = this.m_parent.GetLevel();
                    return level != null && level.GetBattleLog() != null && level.GetBattleLog().HasDeployedUnitsOrSpells();
                case 11:
                    return this.m_value256 >= this.m_data.GetActiveAfterFriendlyHousingSpaceDied(this.m_level);
                case 12:
                    return this.m_combatComponent.GetDamageTime() >= this.m_data.GetActiveAfterTimeTargeting(this.m_level) &&
                           this.m_value32 != this.m_combatComponent.GetTarget(0);
                default:
                    return false;
            }
        }

        public void ActivateAbility()
        {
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

            this.m_value32 = this.m_combatComponent.GetTarget(0);

            if (this.m_combatData.HasProperty(9))
            {
                this.m_movementComponent.SetSpeed(this.m_combatData.GetSpeed());
            }

            if (this.m_combatData.HasProperty(46))
            {
                this.m_movementComponent.SetAbilitySpeedBoost(this.m_combatData.GetSpeedBoost());
            }

            if (this.m_combatData.HasProperty(12) && this.m_combatData.IsJumper())
            {
                this.m_movementComponent.EnableJump(3600000);
            }

            this.CastSelfSpell();
            this.GiveAbilityToCharacter(this.m_combatData.GetGiveAbilityToCharacter(), this.m_combatData.GetGivenAbility(), this.m_combatData.GetGivenAbilityTargetsOwner());

            if (this.m_parent.IsAlive())
            {
                this.GiveAbilityToMaster(this.m_combatData.GetGivenAbility(), this.m_combatData.GetGivenAbilityTargetsOwner());
            }

            this.HealOnActivation();

            if (this.ShouldRetarget())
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

            if (!this.m_active)
            {
                this.m_active = true;
                this.m_value228++;
                this.m_value208 = this.m_value192;
                this.m_value212 = this.m_value192;
                this.m_value196 = 0;
                this.m_value216 = this.m_hitpointComponent.GetHitpoints();
                this.m_value220 = this.m_combatComponent.GetHitCount();
                this.m_value224 = this.m_hitpointComponent.GetValue268();

                if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                {
                    this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_value228, this.m_value212);
                }

                if (this.m_parent.IsHero())
                {
                    ((LogicCharacter) this.m_parent).ResetHeroAbilityExtraPower();
                }
            }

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
                    master.SetValue512(true);
                }
            }

            this.m_parent.GetListener().OnSpecialAbilityActivated(this.m_data, this.m_level);
        }

        public void CastSelfSpell()
        {
            if (this.m_combatData.HasProperty(25) && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicSpell spell = ((LogicCharacter) this.m_parent).CastSpell(this.m_combatData.GetSelfSpell(), this.m_combatData.GetSelfSpellLevel());

                if (spell != null && this.m_combatComponent != null)
                {
                    spell.SetTotalDamageBoostPercent(this.m_combatComponent.GetDamageBoostPercentTotal());
                    spell.Tick();
                    spell.SubTick();
                }
            }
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
                            specialAbility.m_value16 = this.m_parent;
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
                        specialAbility.m_value16 = this.m_parent;
                    }

                    specialAbilityComponent.AddSpecialAbility(specialAbility);
                }
            }
        }

        public void HealOnActivation()
        {
            if (!this.m_value176)
            {
                if (this.m_combatData.HasProperty(35))
                {
                    int heal = this.m_combatData.GetHealOnActivation();

                    if (!this.m_parent.IsAlive() && this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                    {
                        ((LogicCharacter) this.m_parent).Respawn(10000 * heal / this.m_hitpointComponent.GetMaxHitpoints());
                    }
                    else
                    {
                        this.m_hitpointComponent.CauseDamage(-100 * heal, 0, this.m_parent);
                    }
                }

                this.m_value176 = true;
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
            if (this.m_value208 == -1 && !this.m_value84)
            {
                this.m_combatComponent.SetTotalTargets(0);
                this.m_value84 = true;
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
            int team = this.m_hitpointComponent.GetTeam();

            LogicVector2 position = new LogicVector2(range, 0);

            position.Rotate(this.m_combatData.GetProjectileOnActivationDirection() + this.m_parent.GetDirection());
            position.m_x += this.m_parent.GetMidX();
            position.m_y += this.m_parent.GetMidY();

            LogicProjectile projectile = (LogicProjectile) LogicGameObjectFactory.CreateGameObject(
                this.m_combatData.GetProjectileOnActivation(), this.m_parent.GetLevel(), this.m_parent.GetVillageType(), this.m_parent.GetStage());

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

            if (this.m_combatData.HasProperty(19))
            {
                projectile.SetPreferredTargetDamageMod(this.m_combatData.GetPreferedTargetBuildingClass(), this.m_combatData.GetPreferedTargetBuildingClass(),
                                                       this.m_combatData.GetExtraDamagePercentageAgainstTarget() + 100);
            }

            if (this.m_combatData.HasProperty(17))
            {
                projectile.SetHitEffect(this.m_combatData.GetHitEffect(), null);
            }

            if (this.m_combatData.HasProperty(13))
            {
                projectile.SetFrostOnHit(this.m_combatData.GetFrostOnHitTime() / 64, this.m_combatData.GetFrostOnHitPercent());
            }

            if (this.m_combatData.GetProjectileOnActivationCopyTarget())
            {
                if (this.m_combatData.GetProjectileBounces() >= 1)
                {
                    projectile.Retarget(false);
                    projectile.SetBounceCount(this.m_combatData.GetProjectileBounces());
                }
                else
                {
                    LogicGameObject target = this.m_combatComponent.GetTarget(0);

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
            else if (this.m_combatData.HasProperty(19))
            {
                if (!projectile.Retarget(true))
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

            if ((this.m_value264 & 0x20) != 0)
            {
                this.DeactivateAbility();
            }
        }

        public void DeactivateAbility()
        {
            this.m_value176 = false;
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

            LogicCharacter character = this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? (LogicCharacter) this.m_parent : null;

            if (this.m_combatData.HasProperty(9))
            {
                this.m_movementComponent.SetSpeed(character != null ? character.GetCharacterData().GetSpeed() : 0);
            }

            if (this.m_combatData.HasProperty(46) && character != null)
            {
                this.m_movementComponent.SetAbilitySpeedBoost(0);
            }

            if (this.m_combatData.HasProperty(12))
            {
                if (character == null || !character.GetCharacterData().IsJumper() && this.m_hitpointComponent.GetTeam() != 1)
                {
                    this.m_movementComponent.EnableJump(this.m_movementComponent.IsInNotPassablePosition() ? 1 : 0);
                }
            }

            if (this.m_value24 != null && character != null)
            {
                character.RemoveAura(this.m_value24);
                this.m_value24 = null;
            }

            if (this.m_data.GetPreDeactivationDelayTime(this.m_level) < 1 || this.m_value179 || !this.m_data.GetTriggerCooldownOnDeactivation(this.m_level))
            {
                this.m_value200 = this.m_value192;

                if (this.m_data.GetTriggerCooldownOnDeactivation(this.m_level))
                {
                    this.m_value212 = this.m_value192;
                }

                if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                {
                    this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_value228, this.m_value212);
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
                    master.SetValue512(false);
                }
            }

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
            this.m_parent.GetListener().OnSpecialAbilityDeactivated(this.m_data, this.m_level, this.m_value228 < maxActivations || maxActivations == 0);
        }

        public void SubTick()
        {
            this.m_value192 += 16;

            if (this.m_active)
            {
                this.m_value196 += 16;
            }

            this.ProcessAbility();
        }

        public void ProcessAbility()
        {
            if (this.m_data.GetPreActivationDelayTime(this.m_level) >= 1)
            {
                this.ProcessPreActivationDelay();

                if (this.m_value178)
                {
                    return;
                }
            }

            if (this.m_data.GetPreDeactivationDelayTime(this.m_level) >= 1)
            {
                this.ProcessPreDeactivationDelay();

                if (this.m_value179)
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
                int spawnInterval = this.m_value196 / LogicMath.Max(this.m_combatData.GetSpawnDelayBetweenHitsMS(), 1);

                if (spawnInterval != this.m_value240)
                {
                    int troopCount = this.m_combatData.GetTroopCount();

                    if (this.m_value248 < troopCount)
                    {
                        this.m_value240 = spawnInterval;

                        if (this.m_combatData.HasProperty(43))
                        {
                            int damagePerTroop = 100 * this.m_combatData.GetSpawnnedTroopsPerDamage();
                            troopCount = (this.m_value252 - damagePerTroop * this.m_value248) / damagePerTroop;
                        }

                        int troopsLeft = troopCount - this.m_value248;

                        this.SpawnTroops(troopsLeft > 0 ? LogicMath.Min(troopsLeft, this.m_combatData.GetSpawnnedTroopsPerHit()) : 0);
                    }
                }
            }

            if (this.m_active && this.m_combatData.HasProperty(44) && !this.m_hitpointComponent.GetValue49() && this.m_hitpointComponent.GetImmortality() <= 0)
            {
                int regenerationInterval = this.m_value196 / this.m_combatData.GetRegenerationTimeBetweenHitsMS();

                if (regenerationInterval != this.m_value244)
                {
                    this.m_value244 = regenerationInterval;

                    if (this.m_hitpointComponent.GetMaxHitpoints() > this.m_hitpointComponent.GetHitpoints())
                    {
                        this.m_hitpointComponent.CauseDamage(-this.m_combatData.GetRegeneration(), -1, this.m_parent);
                    }
                }
            }

            if (this.m_active && this.m_combatData.HasProperty(38))
            {
                this.m_combatComponent.Boost(this.m_combatData.GetBoostDamagePercentage(), 0, this.m_parent.GetLevel().GetLogicTime().IsFullTick() ? 2 : 1, 2);
            }

            if (this.m_combatData.HasProperty(65))
            {
                this.m_hitpointComponent.ScaleMaxHealth(10 * this.m_combatData.GetPercentHealthIncrease(), 0, 0, 65);
            }

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter character = (LogicCharacter) this.m_parent;

                if (this.m_combatData.HasProperty(11) && character.IsAlive() && this.m_value24 == null)
                {
                    this.m_value24 = character.CastAura(this.m_combatData.GetAuraSpell(), this.m_combatData.GetAuraSpellLevel());
                }

                if (this.m_combatData.HasProperty(24))
                {
                    character.SetNoClipping(2);
                }

                if (character.GetRecalled() && !character.GetValue394() && this.m_value24 != null)
                {
                    character.RemoveAura(this.m_value24);
                    this.m_value24 = null;
                }
            }

            if (this.m_combatData.HasProperty(52))
            {
                this.UpdateAttachToMaster();
            }
        }

        public void ProcessPreActivationDelay()
        {
            if (!this.m_active && this.ShouldBeActive())
            {
                if (this.m_combatData.GetPreActivationDelayEffect() != null)
                {
                    this.m_parent.GetListener().PlayEffect(this.m_combatData.GetPreActivationDelayEffect());
                }

                this.m_value178 = true;
                this.m_value232 = this.m_value192;

                if (!this.m_combatData.GetDontHealDuringPreactivateDelay())
                {
                    this.HealOnActivation();
                    this.m_combatComponent.SetRefreshTargetDelay(0, this.m_data.GetPreActivationDelayTime(this.m_level));
                }

                if (!this.m_active)
                {
                    this.m_active = true;
                    this.m_value228++;
                    this.m_value208 = this.m_value192;
                    this.m_value212 = this.m_value192;
                    this.m_value196 = 0;
                    this.m_value216 = this.m_hitpointComponent.GetHitpoints();
                    this.m_value220 = this.m_combatComponent.GetHitCount();
                    this.m_value224 = this.m_hitpointComponent.GetValue268();

                    if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                    {
                        this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_value228, this.m_value212);
                    }

                    if (this.m_parent.IsHero())
                    {
                        ((LogicCharacter) this.m_parent).ResetHeroAbilityExtraPower();
                    }
                }

                this.m_parent.GetListener().OnSpecialAbilityPreActivated(this.m_data, this.m_level);
            }
            else if (this.m_value178 && this.m_value192 - this.m_value232 > this.m_data.GetPreActivationDelayTime(this.m_level))
            {
                this.m_value178 = false;
                this.ActivateAbility();
            }
        }

        public void ProcessPreDeactivationDelay()
        {
            if (this.m_active && !this.ShouldBeActive() && !this.m_value179)
            {
                if (this.m_combatData.GetPreDeactivationDelayEffect() != null)
                {
                    this.m_parent.GetListener().PlayEffect(this.m_combatData.GetPreDeactivationDelayEffect());
                }

                this.m_value179 = true;
                this.m_value236 = this.m_value192;

                if (this.m_data.GetTriggerCooldownOnDeactivation(this.m_level))
                {
                    this.m_value200 = this.m_value192;
                    this.m_value212 = this.m_value192;

                    if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                    {
                        this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_value228, this.m_value192);
                    }
                }

                this.m_combatComponent.SetWaitIdleTime(this.m_data.GetPreDeactivationDelayTime(this.m_level));
                this.m_parent.GetListener().OnSpecialAbilityPreDeactivated(this.m_data, this.m_level);
            }
            else if (this.m_value179 && this.m_value192 - this.m_value236 > this.m_data.GetPreDeactivationDelayTime(this.m_level))
            {
                this.m_value179 = false;
                this.DeactivateAbility();
            }
        }

        /// <summary>Follows the master at a distance of 384 and turns around it by at most 2 degrees at a time.</summary>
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

                this.m_movementComponent.GetMovementSystem().SetPosition(master.GetX() - 384 * LogicMath.Sin(angle + 90) / 1024,
                                                                         master.GetY() - 384 * LogicMath.Sin(angle) / 1024);
            }
        }

        public void ReceivedPlaceCommand()
        {
            this.m_value180 = true;

            if (this.m_data.GetActivationCanOverrideActiveAbility(this.m_level) && this.IsActivationCriteriaMet() && this.m_active)
            {
                this.DeactivateAbility();
            }

            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_value260 & 0x40) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
        }

        public void ReceivedPlayerInput()
        {
            this.m_value184 = this.m_value192;

            if (this.m_data.GetActivationCanOverrideActiveAbility(this.m_level) && this.IsActivationCriteriaMet() && this.m_active)
            {
                this.DeactivateAbility();
            }

            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_value260 & 0x2) != 0 && !this.m_active)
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
            this.m_value32 = null;
            this.m_value188 = this.m_value192;
            this.ProcessAbility();
        }

        public void ProcessDeathEvent()
        {
            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_value260 & 0x80) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }

            if (this.m_data.GetSpawnRemainingTroopsOnDeath(this.m_level))
            {
                int troopCount = this.m_combatData.GetTroopCount();

                this.SpawnTroops(LogicMath.Clamp(troopCount - this.m_value248, 0, troopCount));
            }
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
                    upgLevel = this.m_parent.GetLevel().GetVisitorAvatar().GetUnitUpgradeLevel(troopData);

                    LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(this.m_parent.GetLevel().GetHomeOwnerAvatar());

                    if (trainerAvatar != null && character != null && character.IsHero())
                    {
                        upgLevel = trainerAvatar.GetHeroSummonTroopLevel((LogicHeroData) character.GetCharacterData(), troopData);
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
                spawnEventParams.SetValue44(this.m_combatData.GetSpawnPattern());

                this.m_parent.SpawnEvent(spawnEventParams);

                if (isCloned)
                {
                    character.SetIsClonedUnit(false, 0);
                }

                this.m_value248 += count;
            }
        }

        public void ProcessOtherCharDeathEvent(LogicCharacter character)
        {
            this.m_value256 += character.GetCharacterData().GetDarkCrownHousing();
            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_value260 & 0x800) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
        }

        public void ProcessMasterDeath()
        {
            this.m_value181 = true;

            if (this.m_data.GetActivationCanOverrideActiveAbility(this.m_level) && this.IsActivationCriteriaMet() && this.m_active)
            {
                this.DeactivateAbility();
            }

            this.ProcessAbility();

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_value260 & 0x100) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }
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

            this.m_value184 = this.m_value192;

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_value260 & 0x2) != 0 && !this.m_active)
            {
                this.m_parent.GetListener().PlayEffect(progressEffect);
            }

            if ((this.m_active || !this.ShouldBeActive()) && !this.m_value178)
            {
                return false;
            }

            this.m_value178 = false;
            this.ActivateAbility();

            if (!this.m_active)
            {
                this.m_active = true;
                this.m_value228++;
                this.m_value208 = this.m_value192;
                this.m_value212 = this.m_value192;
                this.m_value196 = 0;
                this.m_value216 = this.m_hitpointComponent.GetHitpoints();
                this.m_value220 = this.m_combatComponent.GetHitCount();
                this.m_value224 = this.m_hitpointComponent.GetValue268();

                if (this.m_data.GetActiveOnExtraPowerLevel(this.m_level) >= 1)
                {
                    this.m_specialAbilityComponent.SyncExtraLevelAbilities(this.m_value228, this.m_value212);
                }

                if (this.m_parent.IsHero())
                {
                    ((LogicCharacter) this.m_parent).ResetHeroAbilityExtraPower();
                }
            }

            if ((this.m_value264 & 0x20) != 0)
            {
                this.DeactivateAbility();
            }

            return true;
        }

        public void ProcessDamageTaken(int damage)
        {
            if (this.m_combatData.HasProperty(42))
            {
                if (this.m_random.Rand(100) < this.m_combatData.GetSpawnnedTroopsChancePercentage() && this.m_active && this.m_combatData.HasProperty(37))
                {
                    int spawnInterval = this.m_value196 / LogicMath.Max(this.m_combatData.GetSpawnDelayBetweenHitsMS(), 1);

                    if (spawnInterval != this.m_value240)
                    {
                        int troopCount = this.m_combatData.GetTroopCount();

                        if (this.m_value248 < troopCount)
                        {
                            this.m_value240 = spawnInterval;

                            if (this.m_combatData.HasProperty(43))
                            {
                                int damagePerTroop = 100 * this.m_combatData.GetSpawnnedTroopsPerDamage();
                                troopCount = (this.m_value252 - damagePerTroop * this.m_value248) / damagePerTroop;
                            }

                            int troopsLeft = troopCount - this.m_value248;

                            this.SpawnTroops(troopsLeft > 0 ? LogicMath.Min(troopsLeft, this.m_combatData.GetSpawnnedTroopsPerHit()) : 0);
                        }
                    }
                }
            }

            this.m_value252 += damage;

            if (this.m_combatData.HasProperty(43))
            {
                this.ProcessAbility();
            }

            LogicEffectData progressEffect = this.m_combatData.GetActivationCriteriaProgressEffect();

            if (progressEffect != null && (this.m_value260 & 0x4) != 0 && !this.m_active)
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
            if (this.m_value24 == gameObject)
            {
                this.m_value24 = null;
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
            int troopsLeft = this.m_combatData.GetTroopCount() - this.m_value248;

            return troopsLeft > 0 && LogicMath.Min(troopsLeft, this.m_combatData.GetSpawnnedTroopsPerHit()) > 0 && this.m_combatData.HasProperty(37);
        }

        /// <summary>The values of the current level (0), of the next level (1 and 4) or of the last level (2).</summary>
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
