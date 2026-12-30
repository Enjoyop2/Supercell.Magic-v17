using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.GameObject.Listener;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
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
			m_value184 = -1;
			m_value188 = -1;
			m_value208 = -1;
			m_value240 = -1;
			m_value244 = -1;

			m_random = new LogicRandom();
			m_data = data;
			m_combatData = combatData;
			m_parent = specialAbilityComponent.GetParent();
			m_combatComponent = m_parent.GetCombatComponent();
			m_movementComponent = m_parent.GetMovementComponent();
			m_hitpointComponent = m_parent.GetHitpointComponent();
			m_specialAbilityComponent = specialAbilityComponent;
			m_level = level;

			InitializeActivationCriteria();
			InitializeDeactivationCriteria();
			m_random.SetIteratedRandomSeed(m_parent.GetGlobalID());
		}

		public void InitializeActivationCriteria()
		{
			if (m_data.GetActiveAfterTime(m_level) >= 1)
			{
				m_value260 |= 0x1;
			}

			if (m_data.GetActiveAfterPlayerInput(m_level))
			{
				m_value260 |= 0x2;
			}

			if (m_data.GetActiveAfterTakingDamage(m_level) >= 1)
			{
				m_value260 |= 0x4;
			}

			if (m_data.GetActiveOnExtraPowerLevel(m_level) >= 1)
			{
				m_value260 |= 0x8;
			}

			if (m_data.GetActiveAfterNumHits(m_level) >= 1)
			{
				m_value260 |= 0x10;
			}

			if (m_data.GetActivateAfterNumReceivedHits(m_level) >= 1)
			{
				m_value260 |= 0x20;
			}

			if (m_data.GetActiveAfterPlaceCommand(m_level))
			{
				m_value260 |= 0x40;
			}

			if (m_data.GetActiveOnDeath(m_level))
			{
				m_value260 |= 0x80;
			}

			if (m_data.GetActiveOnMasterDeath(m_level))
			{
				m_value260 |= 0x100;
			}

			if (m_data.GetActivateFromGameSystem(m_level))
			{
				m_value260 |= 0x200;
			}

			if (m_data.GetActiveOnBattleBegin(m_level))
			{
				m_value260 |= 0x400;
			}

			if (m_data.GetActiveAfterFriendlyHousingSpaceDied(m_level) >= 1)
			{
				m_value260 |= 0x800;
			}

			if (m_data.GetActiveAfterTimeTargeting(m_level) >= 1)
			{
				m_value260 |= 0x1000;
			}
		}

		public void InitializeDeactivationCriteria()
		{
			if (m_data.GetDeactivateAfterTime(m_level) >= 1)
			{
				m_value264 |= 0x1;
			}

			if (m_data.GetDeactivateAfterTime(m_level) < 0)
			{
				m_value264 |= 0x20;
			}

			if (m_data.GetDeactivateAfterTakingDamage(m_level) >= 1)
			{
				m_value264 |= 0x4;
			}

			if (m_data.GetDeactivateAfterNumberOfHits(m_level) >= 1)
			{
				m_value264 |= 0x2;
			}

			if (m_data.GetDeactivateAfterNumReceivedHits(m_level) >= 1)
			{
				m_value264 |= 0x10;
			}

			if (m_data.GetDeactivateAfterPlayerInput(m_level))
			{
				m_value264 |= 0x8;
			}

			if (m_data.GetDeactivateAfterMasterDies(m_level))
			{
				m_value264 |= 0x40;
			}

			if (m_data.GetDeactivateFromGameSystem(m_level))
			{
				m_value264 |= 0x100;
			}

			if (m_data.GetDeactivateAfterTimeTargeting(m_level) >= 1)
			{
				m_value264 |= 0x200;
			}

			if (m_data.GetDeactivateAfterTargetingTimeReset(m_level))
			{
				m_value264 |= 0x400;
			}

			if (m_data.GetDeactivateWhenAllSpawnsDone(m_level))
			{
				m_value264 |= 0x80;
			}
		}

		public LogicSpecialAbilityData GetData()
		{
			return m_data;
		}

		public LogicSpecialAbilityCombatData GetCombatData()
		{
			return m_combatData;
		}

		public int GetLevel()
		{
			return m_level;
		}

		public void SetLevel(int level)
		{
			m_level = level;
			m_combatData = m_data.GetCombatData(level);
		}

		public bool IsActive()
		{
			return m_active;
		}

		public LogicGameObject GetValue16()
		{
			return m_value16;
		}

		public void SetValue16(LogicGameObject gameObject)
		{
			m_value16 = gameObject;
		}

		public bool GetValue176()
		{
			return m_value176;
		}

		public bool GetValue178()
		{
			return m_value178;
		}

		public int GetValue192()
		{
			return m_value192;
		}

		public int GetValue208()
		{
			return m_value208;
		}

		public int GetValue212()
		{
			return m_value212;
		}

		public void SetValue212(int value)
		{
			m_value212 = value;
		}

		public int GetValue228()
		{
			return m_value228;
		}

		public void SetValue228(int value)
		{
			m_value228 = value;
		}

		public bool ShouldBeActive()
		{
			if (m_active)
			{
				bool allCriteriaMet = true;
				bool anyCriteriaMet = false;

				for (int i = 0; i <= 10; i++)
				{
					if ((m_value264 & (1 << i)) != 0)
					{
						bool criteriaMet = IsDeactivationCriteriaMet(i);

						allCriteriaMet &= criteriaMet;
						anyCriteriaMet |= criteriaMet;
					}
				}

				if (m_value264 != 0 && (m_data.GetDeactivateWhenAnyCriteriaMet(m_level) ? anyCriteriaMet : allCriteriaMet))
				{
					return false;
				}
			}
			else if (!IsActivationCriteriaMet())
			{
				return false;
			}

			if (m_value16 != null && !m_value16.IsAlive())
			{
				m_value16 = null;
				return false;
			}

			return true;
		}

		public bool IsActivationCriteriaMet()
		{
			for (int i = 0; i <= 12; i++)
			{
				if ((m_value260 & (1 << i)) != 0 && !IsActivationCriteriaMet(i))
				{
					return false;
				}
			}

			int maxActivations = m_data.GetMaxActivations(m_level);

			if (m_value228 >= maxActivations && maxActivations != 0)
			{
				return false;
			}

			return m_value228 == 0 || m_data.GetActivationCooldown(m_level) - m_value192 + m_value212 < 1;
		}

		public bool IsDeactivationCriteriaMet(int criteria)
		{
			switch (criteria)
			{
				case 0:
					return m_value192 - m_value208 >= m_data.GetDeactivateAfterTime(m_level);
				case 1:
					return m_combatComponent.GetHitCount() - m_value220 >= m_data.GetDeactivateAfterNumberOfHits(m_level);
				case 2:
					return m_value216 - m_hitpointComponent.GetHitpoints() >= m_data.GetDeactivateAfterTakingDamage(m_level);
				case 3:
					return m_value192 == m_value184;
				case 4:
					return m_hitpointComponent.GetValue268() - m_value224 >= m_data.GetDeactivateAfterNumReceivedHits(m_level);
				case 5:
					return true;
				case 6:
					LogicGameObject master = m_parent.GetCombatComponent().GetMaster();
					return master == null || !master.IsAlive();
				case 7:
					return m_combatData.GetTroopCount() <= m_value248;
				case 8:
					return !m_activatedFromGameSystem;
				case 9:
					return m_combatComponent.GetDamageTime() >= m_data.GetDeactivateAfterTimeTargeting(m_level);
				case 10:
					return m_value192 == m_value188;
				default:
					return false;
			}
		}

		public bool IsActivationCriteriaMet(int criteria)
		{
			switch (criteria)
			{
				case 0:
					return m_value192 - m_value200 >= m_data.GetActiveAfterTime(m_level);
				case 1:
					return m_value192 == m_value184;
				case 2:
					int damage = m_data.GetActiveAfterTakingDamage(m_level);
					return m_value252 >= damage + damage * m_value228;
				case 3:
					return m_parent.IsHero() && ((LogicCharacter)m_parent).GetValue344() == m_data.GetActiveOnExtraPowerLevel(m_level) - 1;
				case 4:
					return m_combatComponent.GetHitCount() - m_value220 >= m_data.GetActiveAfterNumHits(m_level) - 1;
				case 5:
					return m_hitpointComponent.GetValue268() - m_value224 >= m_data.GetActivateAfterNumReceivedHits(m_level);
				case 6:
					return m_value180;
				case 7:
					return m_hitpointComponent.GetHitpoints() < 1;
				case 8:
					return m_value181;
				case 9:
					return m_activatedFromGameSystem;
				case 10:
					LogicLevel level = m_parent.GetLevel();
					return level != null && level.GetBattleLog() != null && level.GetBattleLog().HasDeployedUnitsOrSpells();
				case 11:
					return m_value256 >= m_data.GetActiveAfterFriendlyHousingSpaceDied(m_level);
				case 12:
					return m_combatComponent.GetDamageTime() >= m_data.GetActiveAfterTimeTargeting(m_level) &&
						   m_value32 != m_combatComponent.GetTarget(0);
				default:
					return false;
			}
		}

		public void ActivateAbility()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			LogicArrayList<LogicSpecialAbilityData> extraAbilities = m_data.GetExtraAbilities(m_level);
			LogicArrayList<int> extraAbilityLevels = m_data.GetExtraAbilityLevels(m_level);

			if (extraAbilities != null && extraAbilityLevels != null && specialAbilityComponent != null)
			{
				for (int i = 0; i < extraAbilities.Size(); i++)
				{
					specialAbilityComponent.AddSpecialAbility(extraAbilities[i], extraAbilityLevels[i]);
				}
			}

			m_value32 = m_combatComponent.GetTarget(0);

			if (m_combatData.HasProperty(9))
			{
				m_movementComponent.SetSpeed(m_combatData.GetSpeed());
			}

			if (m_combatData.HasProperty(46))
			{
				m_movementComponent.SetAbilitySpeedBoost(m_combatData.GetSpeedBoost());
			}

			if (m_combatData.HasProperty(12) && m_combatData.IsJumper())
			{
				m_movementComponent.EnableJump(3600000);
			}

			CastSelfSpell();
			GiveAbilityToCharacter(m_combatData.GetGiveAbilityToCharacter(), m_combatData.GetGivenAbility(), m_combatData.GetGivenAbilityTargetsOwner());

			if (m_parent.IsAlive())
			{
				GiveAbilityToMaster(m_combatData.GetGivenAbility(), m_combatData.GetGivenAbilityTargetsOwner());
			}

			HealOnActivation();

			if (ShouldRetarget())
			{
				Retarget();
			}

			LogicGameObjectListener listener = m_parent.GetListener();

			if (listener != null)
			{
				LogicEffectData activation = listener.GetAbilityActivationEffect() ?? m_combatData.GetActivationEffect();
				LogicEffectData effect = listener.GetAbilityEffect() ?? m_combatData.GetAbilityEffect();

				if (activation != null)
				{
					listener.PlayEffect(activation);
				}

				if (effect != null && ShouldBeActive())
				{
					listener.PlayEffect(effect);
				}

				listener.OnAbilityStart();
			}

			if (!m_active)
			{
				m_active = true;
				m_value228++;
				m_value208 = m_value192;
				m_value212 = m_value192;
				m_value196 = 0;
				m_value216 = m_hitpointComponent.GetHitpoints();
				m_value220 = m_combatComponent.GetHitCount();
				m_value224 = m_hitpointComponent.GetValue268();

				if (m_data.GetActiveOnExtraPowerLevel(m_level) >= 1)
				{
					m_specialAbilityComponent.SyncExtraLevelAbilities(m_value228, m_value212);
				}

				if (m_parent.IsHero())
				{
					((LogicCharacter)m_parent).ResetHeroAbilityExtraPower();
				}
			}

			if (m_combatData.HasProperty(53))
			{
				m_hitpointComponent.ToggleHealthOverride();
			}

			ThrowActivationProjectile();

			if (m_combatData.HasProperty(51))
			{
				m_combatComponent.SetUntargettable(54000);
			}

			if (m_combatData.HasProperty(52))
			{
				LogicCharacter master = (LogicCharacter)m_parent.GetCombatComponent().GetMaster();

				if (master != null)
				{
					master.SetValue512(true);
				}
			}

			m_parent.GetListener().OnSpecialAbilityActivated(m_data, m_level);
		}

		public void CastSelfSpell()
		{
			if (m_combatData.HasProperty(25) && m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicSpell spell = ((LogicCharacter)m_parent).CastSpell(m_combatData.GetSelfSpell(), m_combatData.GetSelfSpellLevel());

				if (spell != null && m_combatComponent != null)
				{
					spell.SetTotalDamageBoostPercent(m_combatComponent.GetDamageBoostPercentTotal());
					spell.Tick();
					spell.SubTick();
				}
			}
		}

		public void GiveAbilityToCharacter(LogicCharacterData characterData, LogicSpecialAbilityData abilityData, bool targetsOwner)
		{
			if (m_combatData.HasProperty(29))
			{
				LogicArrayList<LogicGameObject> characters = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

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

						int level = m_combatData.GetGivenAbilityLevel();

						LogicSpecialAbility specialAbility = new LogicSpecialAbility(abilityData, abilityData.GetCombatData(level), specialAbilityComponent, level);

						if (targetsOwner)
						{
							specialAbility.m_value16 = m_parent;
						}

						specialAbilityComponent.AddSpecialAbility(specialAbility);
					}
				}
			}
		}

		public void GiveAbilityToMaster(LogicSpecialAbilityData abilityData, bool targetsOwner)
		{
			if (m_combatData.HasProperty(30) && m_combatData.GetGiveAbilityToMaster())
			{
				LogicGameObject master = m_parent.GetCombatComponent().GetMaster();

				if (master != null)
				{
					LogicSpecialAbilityComponent specialAbilityComponent = master.GetSpecialAbilityComponent();

					if (specialAbilityComponent == null)
					{
						specialAbilityComponent = new LogicSpecialAbilityComponent(master);
						master.AddComponent(specialAbilityComponent);
					}

					int level = m_combatData.GetGivenAbilityLevel();

					LogicSpecialAbility specialAbility = new LogicSpecialAbility(abilityData, abilityData.GetCombatData(level), specialAbilityComponent, level);

					if (targetsOwner)
					{
						specialAbility.m_value16 = m_parent;
					}

					specialAbilityComponent.AddSpecialAbility(specialAbility);
				}
			}
		}

		public void HealOnActivation()
		{
			if (!m_value176)
			{
				if (m_combatData.HasProperty(35))
				{
					int heal = m_combatData.GetHealOnActivation();

					if (!m_parent.IsAlive() && m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
					{
						((LogicCharacter)m_parent).Respawn(10000 * heal / m_hitpointComponent.GetMaxHitpoints());
					}
					else
					{
						m_hitpointComponent.CauseDamage(-100 * heal, 0, m_parent);
					}
				}

				m_value176 = true;
			}
		}

		public bool ShouldRetarget()
		{
			return (m_combatData.HasProperty(0) ||
					m_combatData.HasProperty(3) ||
					m_combatData.HasProperty(12) ||
					m_combatData.HasProperty(5) ||
					m_combatData.HasProperty(6) ||
					m_combatData.HasProperty(33) ||
					m_combatData.HasProperty(7) ||
					m_combatData.HasProperty(50) ||
					m_combatData.HasProperty(52)) && !m_combatData.HasProperty(55);
		}

		public void Retarget()
		{
			if (m_value208 == -1 && !m_value84)
			{
				m_combatComponent.SetTotalTargets(0);
				m_value84 = true;
			}

			m_combatComponent.ForceNewTarget(1, false);
			m_combatComponent.SetAttackCooldownOverride(0, 0);
		}

		public void ThrowActivationProjectile()
		{
			if (!m_combatData.HasProperty(36))
			{
				return;
			}

			int range = m_combatData.GetPenetratingExtraRange() + m_combatData.GetAttackRange();
			int team = m_hitpointComponent.GetTeam();

			LogicVector2 position = new LogicVector2(range, 0);

			position.Rotate(m_combatData.GetProjectileOnActivationDirection() + m_parent.GetDirection());
			position.m_x += m_parent.GetMidX();
			position.m_y += m_parent.GetMidY();

			LogicProjectile projectile = (LogicProjectile)LogicGameObjectFactory.CreateGameObject(
				m_combatData.GetProjectileOnActivation(), m_parent.GetLevel(), m_parent.GetVillageType(), m_parent.GetStage());

			projectile.SetInitialPosition(m_parent, m_parent.GetMidX(), m_parent.GetMidY());

			if (m_combatData.HasProperty(41))
			{
				projectile.SetPenetratingInfo(m_combatData.GetPenetratingRadius(), m_combatData.GetPenetratingExtraRange());
			}

			if (m_combatData.HasProperty(21))
			{
				projectile.SetBounceCount(m_combatData.GetProjectileBounces());
			}

			projectile.SetDamage(m_combatData.GetDamage() > 0 ? m_combatData.GetDamage() : m_combatData.GetSingleHitDamage());
			projectile.SetDamageRadius(m_combatData.GetDamageRadius());
			projectile.SetInitialPosition(m_parent, m_parent.GetMidX(), m_parent.GetMidY());
			projectile.SetMyTeam(team);

			if (m_combatData.HasProperty(19))
			{
				projectile.SetPreferredTargetDamageMod(m_combatData.GetPreferedTargetBuildingClass(), m_combatData.GetPreferedTargetBuildingClass(),
													   m_combatData.GetExtraDamagePercentageAgainstTarget() + 100);
			}

			if (m_combatData.HasProperty(17))
			{
				projectile.SetHitEffect(m_combatData.GetHitEffect(), null);
			}

			if (m_combatData.HasProperty(13))
			{
				projectile.SetFrostOnHit(m_combatData.GetFrostOnHitTime() / 64, m_combatData.GetFrostOnHitPercent());
			}

			if (m_combatData.GetProjectileOnActivationCopyTarget())
			{
				if (m_combatData.GetProjectileBounces() >= 1)
				{
					projectile.Retarget(false);
					projectile.SetBounceCount(m_combatData.GetProjectileBounces());
				}
				else
				{
					LogicGameObject target = m_combatComponent.GetTarget(0);

					if (target != null)
					{
						position.m_x = target.GetMidX() - m_parent.GetMidX();
						position.m_y = target.GetMidY() - m_parent.GetMidY();
						position.Normalize(range);
						position.m_x += m_parent.GetMidX();
						position.m_y += m_parent.GetMidY();
					}

					projectile.SetTargetPos(position.m_x, position.m_y, 0, team, false);
				}
			}
			else if (m_combatData.HasProperty(19))
			{
				if (!projectile.Retarget(true))
				{
					projectile.SetTargetPos(m_parent.GetMidX() + 128, m_parent.GetMidY() + 128, 0, team, false);
				}

				projectile.SetBounceCount(m_combatData.GetProjectileBounces());
			}
			else
			{
				m_parent.GetTileMap().GetNearestPassablePosition(position.m_x, position.m_y, position, 1536, null);
				projectile.SetTargetPos(position.m_x, position.m_y, 0, team, false);
			}

			if (m_combatData.HasProperty(49))
			{
				projectile.SetSecondaryTargetClass(m_combatData.GetSecondaryTargetBuildingClass());
			}

			m_parent.GetGameObjectManager().AddGameObject(projectile, -1);

			if ((m_value264 & 0x20) != 0)
			{
				DeactivateAbility();
			}
		}

		public void DeactivateAbility()
		{
			m_value176 = false;
			m_active = false;

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();
			LogicArrayList<LogicSpecialAbilityData> extraAbilities = m_data.GetExtraAbilities(m_level);

			if (extraAbilities != null && specialAbilityComponent != null)
			{
				for (int i = 0; i < extraAbilities.Size(); i++)
				{
					specialAbilityComponent.RemoveSpecialAbility(extraAbilities[i]);
				}
			}

			LogicCharacter character = m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? (LogicCharacter)m_parent : null;

			if (m_combatData.HasProperty(9))
			{
				m_movementComponent.SetSpeed(character != null ? character.GetCharacterData().GetSpeed() : 0);
			}

			if (m_combatData.HasProperty(46) && character != null)
			{
				m_movementComponent.SetAbilitySpeedBoost(0);
			}

			if (m_combatData.HasProperty(12))
			{
				if (character == null || !character.GetCharacterData().IsJumper() && m_hitpointComponent.GetTeam() != 1)
				{
					m_movementComponent.EnableJump(m_movementComponent.IsInNotPassablePosition() ? 1 : 0);
				}
			}

			if (m_value24 != null && character != null)
			{
				character.RemoveAura(m_value24);
				m_value24 = null;
			}

			if (m_data.GetPreDeactivationDelayTime(m_level) < 1 || m_value179 || !m_data.GetTriggerCooldownOnDeactivation(m_level))
			{
				m_value200 = m_value192;

				if (m_data.GetTriggerCooldownOnDeactivation(m_level))
				{
					m_value212 = m_value192;
				}

				if (m_data.GetActiveOnExtraPowerLevel(m_level) >= 1)
				{
					m_specialAbilityComponent.SyncExtraLevelAbilities(m_value228, m_value212);
				}
			}

			if (ShouldRetarget())
			{
				Retarget();
			}

			if (m_combatData.HasProperty(47))
			{
				m_hitpointComponent.ForceKill();
			}

			if (m_combatData.HasProperty(51))
			{
				m_combatComponent.SetUntargettable(0);
			}

			if (m_combatData.HasProperty(52))
			{
				LogicCharacter master = (LogicCharacter)m_parent.GetCombatComponent().GetMaster();

				if (master != null)
				{
					master.SetValue512(false);
				}
			}

			LogicGameObjectListener listener = m_parent.GetListener();

			if (listener != null)
			{
				listener.GetAbilityActivationEffect();
				LogicEffectData effect = listener.GetAbilityEffect() ?? m_combatData.GetAbilityEffect();

				if (effect != null)
				{
					listener.StopEffects(effect);
				}

				listener.OnAbilityEnd();
			}

			if (m_combatData.HasProperty(53))
			{
				m_hitpointComponent.ToggleHealthOverride();
			}

			int maxActivations = m_data.GetMaxActivations(m_level);
			m_parent.GetListener().OnSpecialAbilityDeactivated(m_data, m_level, m_value228 < maxActivations || maxActivations == 0);
		}

		public void SubTick()
		{
			m_value192 += 16;

			if (m_active)
			{
				m_value196 += 16;
			}

			ProcessAbility();
		}

		public void ProcessAbility()
		{
			if (m_data.GetPreActivationDelayTime(m_level) >= 1)
			{
				ProcessPreActivationDelay();

				if (m_value178)
				{
					return;
				}
			}

			if (m_data.GetPreDeactivationDelayTime(m_level) >= 1)
			{
				ProcessPreDeactivationDelay();

				if (m_value179)
				{
					return;
				}
			}

			if (m_active)
			{
				if (!ShouldBeActive())
				{
					DeactivateAbility();
				}
			}
			else if (ShouldBeActive())
			{
				ActivateAbility();
			}

			if (!m_active)
			{
				return;
			}

			if (!m_combatData.HasProperty(42) && m_combatData.HasProperty(37))
			{
				int spawnInterval = m_value196 / LogicMath.Max(m_combatData.GetSpawnDelayBetweenHitsMS(), 1);

				if (spawnInterval != m_value240)
				{
					int troopCount = m_combatData.GetTroopCount();

					if (m_value248 < troopCount)
					{
						m_value240 = spawnInterval;

						if (m_combatData.HasProperty(43))
						{
							int damagePerTroop = 100 * m_combatData.GetSpawnnedTroopsPerDamage();
							troopCount = (m_value252 - damagePerTroop * m_value248) / damagePerTroop;
						}

						int troopsLeft = troopCount - m_value248;

						SpawnTroops(troopsLeft > 0 ? LogicMath.Min(troopsLeft, m_combatData.GetSpawnnedTroopsPerHit()) : 0);
					}
				}
			}

			if (m_active && m_combatData.HasProperty(44) && !m_hitpointComponent.GetValue49() && m_hitpointComponent.GetImmortality() <= 0)
			{
				int regenerationInterval = m_value196 / m_combatData.GetRegenerationTimeBetweenHitsMS();

				if (regenerationInterval != m_value244)
				{
					m_value244 = regenerationInterval;

					if (m_hitpointComponent.GetMaxHitpoints() > m_hitpointComponent.GetHitpoints())
					{
						m_hitpointComponent.CauseDamage(-m_combatData.GetRegeneration(), -1, m_parent);
					}
				}
			}

			if (m_active && m_combatData.HasProperty(38))
			{
				m_combatComponent.Boost(m_combatData.GetBoostDamagePercentage(), 0, m_parent.GetLevel().GetLogicTime().IsFullTick() ? 2 : 1, 2);
			}

			if (m_combatData.HasProperty(65))
			{
				m_hitpointComponent.ScaleMaxHealth(10 * m_combatData.GetPercentHealthIncrease(), 0, 0, 65);
			}

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)m_parent;

				if (m_combatData.HasProperty(11) && character.IsAlive() && m_value24 == null)
				{
					m_value24 = character.CastAura(m_combatData.GetAuraSpell(), m_combatData.GetAuraSpellLevel());
				}

				if (m_combatData.HasProperty(24))
				{
					character.SetNoClipping(2);
				}

				if (character.GetRecalled() && !character.GetValue394() && m_value24 != null)
				{
					character.RemoveAura(m_value24);
					m_value24 = null;
				}
			}

			if (m_combatData.HasProperty(52))
			{
				UpdateAttachToMaster();
			}
		}

		public void ProcessPreActivationDelay()
		{
			if (!m_active && ShouldBeActive())
			{
				if (m_combatData.GetPreActivationDelayEffect() != null)
				{
					m_parent.GetListener().PlayEffect(m_combatData.GetPreActivationDelayEffect());
				}

				m_value178 = true;
				m_value232 = m_value192;

				if (!m_combatData.GetDontHealDuringPreactivateDelay())
				{
					HealOnActivation();
					m_combatComponent.SetRefreshTargetDelay(0, m_data.GetPreActivationDelayTime(m_level));
				}

				if (!m_active)
				{
					m_active = true;
					m_value228++;
					m_value208 = m_value192;
					m_value212 = m_value192;
					m_value196 = 0;
					m_value216 = m_hitpointComponent.GetHitpoints();
					m_value220 = m_combatComponent.GetHitCount();
					m_value224 = m_hitpointComponent.GetValue268();

					if (m_data.GetActiveOnExtraPowerLevel(m_level) >= 1)
					{
						m_specialAbilityComponent.SyncExtraLevelAbilities(m_value228, m_value212);
					}

					if (m_parent.IsHero())
					{
						((LogicCharacter)m_parent).ResetHeroAbilityExtraPower();
					}
				}

				m_parent.GetListener().OnSpecialAbilityPreActivated(m_data, m_level);
			}
			else if (m_value178 && m_value192 - m_value232 > m_data.GetPreActivationDelayTime(m_level))
			{
				m_value178 = false;
				ActivateAbility();
			}
		}

		public void ProcessPreDeactivationDelay()
		{
			if (m_active && !ShouldBeActive() && !m_value179)
			{
				if (m_combatData.GetPreDeactivationDelayEffect() != null)
				{
					m_parent.GetListener().PlayEffect(m_combatData.GetPreDeactivationDelayEffect());
				}

				m_value179 = true;
				m_value236 = m_value192;

				if (m_data.GetTriggerCooldownOnDeactivation(m_level))
				{
					m_value200 = m_value192;
					m_value212 = m_value192;

					if (m_data.GetActiveOnExtraPowerLevel(m_level) >= 1)
					{
						m_specialAbilityComponent.SyncExtraLevelAbilities(m_value228, m_value192);
					}
				}

				m_combatComponent.SetWaitIdleTime(m_data.GetPreDeactivationDelayTime(m_level));
				m_parent.GetListener().OnSpecialAbilityPreDeactivated(m_data, m_level);
			}
			else if (m_value179 && m_value192 - m_value236 > m_data.GetPreDeactivationDelayTime(m_level))
			{
				m_value179 = false;
				DeactivateAbility();
			}
		}

		/// <summary>Follows the master at a distance of 384 and turns around it by at most 2 degrees at a time.</summary>
		public void UpdateAttachToMaster()
		{
			LogicGameObject master = m_parent.GetCombatComponent().GetMaster();

			if (master != null && master.IsAlive())
			{
				int angle = new LogicVector2(master.GetX() - m_parent.GetX(), master.GetY() - m_parent.GetY()).GetAngle();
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

				m_movementComponent.GetMovementSystem().SetPosition(master.GetX() - 384 * LogicMath.Sin(angle + 90) / 1024,
																		 master.GetY() - 384 * LogicMath.Sin(angle) / 1024);
			}
		}

		public void ReceivedPlaceCommand()
		{
			m_value180 = true;

			if (m_data.GetActivationCanOverrideActiveAbility(m_level) && IsActivationCriteriaMet() && m_active)
			{
				DeactivateAbility();
			}

			ProcessAbility();

			LogicEffectData progressEffect = m_combatData.GetActivationCriteriaProgressEffect();

			if (progressEffect != null && (m_value260 & 0x40) != 0 && !m_active)
			{
				m_parent.GetListener().PlayEffect(progressEffect);
			}
		}

		public void ReceivedPlayerInput()
		{
			m_value184 = m_value192;

			if (m_data.GetActivationCanOverrideActiveAbility(m_level) && IsActivationCriteriaMet() && m_active)
			{
				DeactivateAbility();
			}

			ProcessAbility();

			LogicEffectData progressEffect = m_combatData.GetActivationCriteriaProgressEffect();

			if (progressEffect != null && (m_value260 & 0x2) != 0 && !m_active)
			{
				m_parent.GetListener().PlayEffect(progressEffect);
			}
		}

		public void SetActivatedFromGameSystem(bool activated)
		{
			m_activatedFromGameSystem = activated;
			ProcessAbility();
		}

		public void TargetingTimerReset()
		{
			m_value32 = null;
			m_value188 = m_value192;
			ProcessAbility();
		}

		public void ProcessDeathEvent()
		{
			ProcessAbility();

			LogicEffectData progressEffect = m_combatData.GetActivationCriteriaProgressEffect();

			if (progressEffect != null && (m_value260 & 0x80) != 0 && !m_active)
			{
				m_parent.GetListener().PlayEffect(progressEffect);
			}

			if (m_data.GetSpawnRemainingTroopsOnDeath(m_level))
			{
				int troopCount = m_combatData.GetTroopCount();

				SpawnTroops(LogicMath.Clamp(troopCount - m_value248, 0, troopCount));
			}
		}

		public void SpawnTroops(int count)
		{
			if (count >= 1)
			{
				LogicCharacter character = m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? (LogicCharacter)m_parent : null;
				LogicCharacterData troopData = m_combatData.GetSpawnedTroop();
				int upgLevel = m_combatData.GetTroopLevel();

				if (m_combatData.GetCopySpawnnedTroopLevelFromAvatar())
				{
					upgLevel = m_parent.GetLevel().GetVisitorAvatar().GetUnitUpgradeLevel(troopData);

					LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(m_parent.GetLevel().GetHomeOwnerAvatar());

					if (trainerAvatar != null && character != null && character.IsHero())
					{
						upgLevel = trainerAvatar.GetHeroSummonTroopLevel((LogicHeroData)character.GetCharacterData(), troopData);
					}
				}

				LogicSpecialAbilityData abilityData = m_combatData.GetGiveAbilityToSpawnedTroop() ? m_combatData.GetGivenAbility() : null;
				bool isCloned = abilityData != null && character != null && character.GetCharacterData() == troopData;

				if (isCloned)
				{
					character.SetIsClonedUnit(true, abilityData.GetDeactivateAfterTime(m_combatData.GetGivenAbilityLevel()) / 64 + 1);
				}

				SpawnEventParams spawnEventParams = new SpawnEventParams(troopData, count, upgLevel);

				spawnEventParams.SetPosition(m_parent.GetMidX(), m_parent.GetMidY());
				spawnEventParams.SetSpecialAbility(abilityData, m_combatData.GetGivenAbilityLevel());
				spawnEventParams.SetValue44(m_combatData.GetSpawnPattern());

				m_parent.SpawnEvent(spawnEventParams);

				if (isCloned)
				{
					character.SetIsClonedUnit(false, 0);
				}

				m_value248 += count;
			}
		}

		public void ProcessOtherCharDeathEvent(LogicCharacter character)
		{
			m_value256 += character.GetCharacterData().GetDarkCrownHousing();
			ProcessAbility();

			LogicEffectData progressEffect = m_combatData.GetActivationCriteriaProgressEffect();

			if (progressEffect != null && (m_value260 & 0x800) != 0 && !m_active)
			{
				m_parent.GetListener().PlayEffect(progressEffect);
			}
		}

		public void ProcessMasterDeath()
		{
			m_value181 = true;

			if (m_data.GetActivationCanOverrideActiveAbility(m_level) && IsActivationCriteriaMet() && m_active)
			{
				DeactivateAbility();
			}

			ProcessAbility();

			LogicEffectData progressEffect = m_combatData.GetActivationCriteriaProgressEffect();

			if (progressEffect != null && (m_value260 & 0x100) != 0 && !m_active)
			{
				m_parent.GetListener().PlayEffect(progressEffect);
			}
		}

		public bool ProcessSimulatePlayerInputOnDeathEvent()
		{
			if (!m_data.GetSimulatePlayerInputOnDeath(m_level) || !m_parent.IsAlive())
			{
				return false;
			}

			if (m_parent.IsHero())
			{
				((LogicCharacter)m_parent).UpdateExtraPower(60 * m_data.GetActivationCooldown(m_level) / 4000);
			}

			m_value184 = m_value192;

			LogicEffectData progressEffect = m_combatData.GetActivationCriteriaProgressEffect();

			if (progressEffect != null && (m_value260 & 0x2) != 0 && !m_active)
			{
				m_parent.GetListener().PlayEffect(progressEffect);
			}

			if ((m_active || !ShouldBeActive()) && !m_value178)
			{
				return false;
			}

			m_value178 = false;
			ActivateAbility();

			if (!m_active)
			{
				m_active = true;
				m_value228++;
				m_value208 = m_value192;
				m_value212 = m_value192;
				m_value196 = 0;
				m_value216 = m_hitpointComponent.GetHitpoints();
				m_value220 = m_combatComponent.GetHitCount();
				m_value224 = m_hitpointComponent.GetValue268();

				if (m_data.GetActiveOnExtraPowerLevel(m_level) >= 1)
				{
					m_specialAbilityComponent.SyncExtraLevelAbilities(m_value228, m_value212);
				}

				if (m_parent.IsHero())
				{
					((LogicCharacter)m_parent).ResetHeroAbilityExtraPower();
				}
			}

			if ((m_value264 & 0x20) != 0)
			{
				DeactivateAbility();
			}

			return true;
		}

		public void ProcessDamageTaken(int damage)
		{
			if (m_combatData.HasProperty(42))
			{
				if (m_random.Rand(100) < m_combatData.GetSpawnnedTroopsChancePercentage() && m_active && m_combatData.HasProperty(37))
				{
					int spawnInterval = m_value196 / LogicMath.Max(m_combatData.GetSpawnDelayBetweenHitsMS(), 1);

					if (spawnInterval != m_value240)
					{
						int troopCount = m_combatData.GetTroopCount();

						if (m_value248 < troopCount)
						{
							m_value240 = spawnInterval;

							if (m_combatData.HasProperty(43))
							{
								int damagePerTroop = 100 * m_combatData.GetSpawnnedTroopsPerDamage();
								troopCount = (m_value252 - damagePerTroop * m_value248) / damagePerTroop;
							}

							int troopsLeft = troopCount - m_value248;

							SpawnTroops(troopsLeft > 0 ? LogicMath.Min(troopsLeft, m_combatData.GetSpawnnedTroopsPerHit()) : 0);
						}
					}
				}
			}

			m_value252 += damage;

			if (m_combatData.HasProperty(43))
			{
				ProcessAbility();
			}

			LogicEffectData progressEffect = m_combatData.GetActivationCriteriaProgressEffect();

			if (progressEffect != null && (m_value260 & 0x4) != 0 && !m_active)
			{
				m_parent.GetListener().PlayEffect(progressEffect);
			}
		}

		public void HandleRecallActivationEffect(bool activate)
		{
			LogicGameObjectListener listener = m_parent.GetListener();

			if (listener == null)
			{
				return;
			}

			listener.GetAbilityActivationEffect();
			LogicEffectData effect = listener.GetAbilityEffect() ?? m_combatData.GetAbilityEffect();

			if (activate)
			{
				if (effect != null && ShouldBeActive())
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
			if (m_value24 == gameObject)
			{
				m_value24 = null;
			}
		}

		public bool HasPropertyActive(int property)
		{
			return m_active && m_combatData.HasProperty(property);
		}

		public bool HasProperty(int property)
		{
			return m_combatData.HasProperty(property);
		}

		public bool IsConsideredAttackingAbility()
		{
			return m_data.IsConsideredAttackingAbility(m_level);
		}

		public bool HasTroopsLeftToSpawn()
		{
			int troopsLeft = m_combatData.GetTroopCount() - m_value248;

			return troopsLeft > 0 && LogicMath.Min(troopsLeft, m_combatData.GetSpawnnedTroopsPerHit()) > 0 && m_combatData.HasProperty(37);
		}

		/// <summary>The values of the current level (0), of the next level (1 and 4) or of the last level (2).</summary>
		public LogicSpecialAbilityCombatData GetCombatDataForStatGetType(int statGetType)
		{
			switch (statGetType)
			{
				case 1:
				case 4:
					return m_data.GetCombatData(m_level >= 0 ? LogicMath.Min(m_level + 1, m_data.GetLevelCount() - 1) : 0);
				case 2:
					return m_data.GetCombatData(m_data.GetLevelCount() - 1);
				default:
					return m_data.GetCombatData(m_level);
			}
		}
	}
}