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

namespace Supercell.Magic.Logic.GameObject.Component
{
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
			m_shield = new LogicStatusEffectTimer();

			m_healingTime = new int[8];
			m_healingId = new int[8];
			m_healingAmount = new int[8];

			m_lastDamageTime = 60;
			m_value260 = -1;

			m_maxHp = 100 * hp;
			m_hp = 100 * hp;
			m_team = team;
			m_originalHp = 100 * hp;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_hitByCharacterListeners = null;
			m_regenerationEnabled = false;
			m_team = 0;
			m_originalHp = 0;
			m_maxHp = 0;
			m_hp = 0;
			m_maxRegenerationTime = 0;
			m_regenTime = 0;
			m_lastDamageTime = 60;
			m_dieEffect = null;
			m_dieEffect2 = null;
			m_extraHpTime = 0;
			m_value56 = 0;
			m_value60 = 0;
			m_value64 = 0;
			m_value68 = 0;
			m_damagePermilCount = 0;
			m_poisonTime = 0;
			m_poisonInitTime = 0;
			m_poisonDamage = 0;
			m_immortality = 0;
			m_value49 = false;

			for (int i = 0; i < 8; i++)
			{
				m_healingTime[i] = 0;
				m_healingId[i] = 0;
				m_healingAmount[i] = 0;
			}

			m_value252 = 0;
			m_value256 = 0;
			m_value260 = -1;
			m_value264 = 0;
			m_value268 = 0;
			m_value272 = 0;
			m_value276 = 0;
			m_value280 = 0;
			m_value284 = 0;
		}

		public bool GetValue49()
		{
			return m_value49;
		}

		public int GetImmortality()
		{
			return m_immortality;
		}

		/// <summary>All the hitpoints that the object has lost.</summary>
		public int GetValue252()
		{
			return m_value252;
		}

		/// <summary>The units that came out of the object because of the damage it took.</summary>
		public int GetValue256()
		{
			return m_value256;
		}

		/// <summary>The hits that the object has received.</summary>
		public int GetValue268()
		{
			return m_value268;
		}

		public int GetValue272()
		{
			return m_value272;
		}

		/// <summary>For so many ticks nothing heals the object.</summary>
		public void SetValue276(int value)
		{
			m_value276 = value;
		}

		public int GetValue280()
		{
			return m_value280;
		}

		/// <summary>For so many ticks the object has just been hit by something that it is immune to.</summary>
		public void SetValue280(int value)
		{
			m_value280 = value;
		}

		public void SetMaxRegenerationTime(int time)
		{
			m_maxRegenerationTime = time;
		}

		public void EnableRegeneration(bool state)
		{
			m_regenerationEnabled = state;
		}

		public void StartDegeneration(int ms)
		{
			m_value272 = m_hp / LogicMath.Max(ms / 64, 1);
		}

		public int GetShieldTime()
		{
			return m_shield.GetTotalDuration();
		}

		public void SetShield(int ms, int percent)
		{
			m_shield.Add(percent, ms / 64, 0);
		}

		public void ForceKill()
		{
			m_shield.Clear();

			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();

			if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
			{
				combatComponent.SetUntargettable(0);
			}

			CauseDamage(m_maxHp, 0, null);
		}

		public void CauseDamage(int damage, int gameObjectId, LogicGameObject gameObject)
		{
			LogicLevel level = m_parent.GetLevel();

			if (!level.IsInCombatState() || damage < 0 && m_hp == 0)
			{
				return;
			}

			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();

			if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
			{
				damage = LogicMath.Min(damage, 0);
			}

			if (level.GetValue923())
			{
				damage = 0;
			}

			if (damage > 0 && HasShield() && GetShieldPercent() > 99)
			{
				return;
			}

			if (m_value49)
			{
				return;
			}

			LogicCharacter character = null;

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				character = (LogicCharacter)m_parent;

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
					if (m_healingId[i] == gameObjectId)
					{
						m_healingAmount[i] = damage;
						healerIdx = i;
					}
					else if (freeIdx == -1 && m_healingTime[i] == 0)
					{
						freeIdx = i;
					}
					else if (weakerIdx == -1 && m_healingAmount[i] > damage)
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
						m_healingTime[i] = m_healingTime[i - 1];
						m_healingId[i] = m_healingId[i - 1];
						m_healingAmount[i] = m_healingAmount[i - 1];
					}

					stackIdx = weakerIdx;
				}
				else
				{
					stackIdx = healerIdx != -1 ? healerIdx : freeIdx;
				}

				if (stackIdx != -1)
				{
					m_healingTime[stackIdx] = 1500;
					m_healingId[stackIdx] = gameObjectId;
					m_healingAmount[stackIdx] = damage;
				}
				else
				{
					stackIdx = 8;
				}

				damage = LogicDataTables.GetGlobals().GetHealStackPercent(stackIdx) * damage / 100;
			}
			else
			{
				if (damage > 0 && HasShield())
				{
					damage = (100 - LogicMath.Clamp(GetShieldPercent(), 0, 100)) * damage / 100;
				}

				if (gameObject != null && gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
				{
					int trapShieldPercent = GetTrapShieldPercent();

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

					if (damage >= m_hp)
					{
						LogicAvatar visitorAvatar = level.GetVisitorAvatar();

						if (visitorAvatar != null &&
							(visitorAvatar.IsTriggerHeroAbilityOnDeathEnabled() || !character.IsHero() && level.GetVillageType() != 1) &&
							m_team == 0 &&
							specialAbilityComponent.ProcessSimulatePlayerInputOnDeathEvent() &&
							(character.HealOnAbilityActivation() || specialAbilityComponent.HasHealOrShieldInActivation()))
						{
							damage = LogicMath.Min(damage, m_hp - 1);
						}
					}

					if (damage >= 1 && m_team == 0)
					{
						specialAbilityComponent.ProcessDamageTaken(damage);
					}
				}
			}

			int maxHp = m_maxHp;
			int prevAccurateHp = m_hp;
			int prevHp = (prevAccurateHp + 99) / 100;

			m_hp = LogicMath.Clamp(prevAccurateHp - damage, 0, maxHp);

			int hp = (m_hp + 99) / 100;

			if (prevHp > hp)
			{
				if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					((LogicCharacter)m_parent).ResourcesStolen(prevHp - hp, prevHp);
				}
				else if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
				{
					if (!((LogicBuilding)m_parent).GetBuildingData().IsLootOnDestruction() || prevAccurateHp >= 1 && m_hp == 0)
					{
						LogicResourceStorageComponent resourceStorageComponent =
							(LogicResourceStorageComponent)m_parent.GetComponent(LogicComponentType.RESOURCE_STORAGE);
						LogicResourceProductionComponent resourceProductionComponent = m_parent.GetResourceProductionComponent();
						LogicWarResourceStorageComponent warResourceStorageComponent =
							(LogicWarResourceStorageComponent)m_parent.GetComponent(LogicComponentType.WAR_RESOURCE_STORAGE);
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

						LogicProgressTrackEventUtil.StealLoot(m_parent, m_hp, maxHp);
					}
				}

				m_lastDamageTime = 0;
			}

			UpdateHeroHealthToAvatar(hp);

			if (damage >= 1)
			{
				LogicMovementComponent movementComponent = m_parent.GetMovementComponent();

				if (movementComponent != null)
				{
					movementComponent.TookDamage();
				}

				LogicGameObjectListener listener = m_parent.GetListener();

				if (listener != null)
				{
					listener.Damaged();
				}

				m_value252 += damage;
				m_value268 += 1;

				CheckSpawnsFromDamage();

				if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
				{
					LogicWeaponComponent weaponComponent = m_parent.GetWeaponComponent();

					if (weaponComponent != null)
					{
						LogicWeaponComponentData weaponComponentData = weaponComponent.GetWeaponComponentData();
						int damageToTriggerSpell = weaponComponentData.GetDamageToTriggerSpell();

						if (damageToTriggerSpell >= 1 && m_value252 - m_value284 * damageToTriggerSpell >= damageToTriggerSpell &&
							m_value284 < weaponComponentData.GetSpellOnDamageCount())
						{
							((LogicBuilding)m_parent).CastSpellOnDamageEvent();
							m_value284 += 1;
						}
					}
				}

				if (gameObject != null && m_hitByCharacterListeners != null && gameObject.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					for (int i = 0, size = m_hitByCharacterListeners.Size(); i < size; i++)
					{
						m_hitByCharacterListeners[i].HitTrigger(gameObject);
					}
				}
			}

			if (prevAccurateHp >= 1 && m_hp == 0)
			{
				if (m_immortality < 1)
				{
					ProcessDeath();
				}
				else
				{
					m_hp = 1;
					m_value49 = true;
				}
			}

			if (gameObject != null)
			{
				gameObject.OnCausedDamage(m_parent, damage);
			}
		}

		public bool HasShield()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(26) && specialAbilityComponent.GetShieldPercent() > 0)
			{
				return true;
			}

			return m_shield.GetStrength() > 0;
		}

		public int GetShieldPercent()
		{
			int percent = m_shield.GetStrength();

			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(26))
			{
				return LogicMath.Max(percent, specialAbilityComponent.GetShieldPercent());
			}

			return percent;
		}

		public int GetTrapShieldPercent()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(27))
			{
				return specialAbilityComponent.GetTrapShieldPercent();
			}

			return 0;
		}

		public void UpdateHeroHealthToAvatar(int hitpoint)
		{
			LogicAvatar avatar;

			if (m_team == 1)
			{
				if (LogicDataTables.GetGlobals().HeroDefenceAutoHeal())
				{
					return;
				}

				avatar = m_parent.GetLevel().GetHomeOwnerAvatar();
			}
			else
			{
				avatar = m_parent.GetLevel().GetVisitorAvatar();
			}

			LogicHeroData data;
			int upgLevel;

			if (m_parent.IsHero())
			{
				LogicCharacter character = (LogicCharacter)m_parent;

				if (LogicNpcAvatar.GetTrainerAvatar(m_parent.GetLevel().GetHomeOwnerAvatar()) != null || character.GetIsClonedUnit())
				{
					return;
				}

				data = (LogicHeroData)character.GetCharacterData();
				upgLevel = character.GetUpgradeLevel();
			}
			else
			{
				if (m_parent.GetGameObjectType() != LogicGameObjectType.BUILDING)
				{
					return;
				}

				LogicBuilding building = (LogicBuilding)m_parent;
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
			if (m_parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
			{
				return;
			}

			LogicCharacter character = (LogicCharacter)m_parent;
			LogicCharacterData data = character.GetCharacterData();

			int spawnWhenDamaged = data.GetSpawnWhenDamaged();
			int spawnCount = data.GetValue1028();

			if (spawnWhenDamaged >= 1 && spawnCount >= 1)
			{
				int spawnedDamage = m_value256 / spawnCount * spawnWhenDamaged;

				if (m_value252 - spawnedDamage >= spawnWhenDamaged &&
					m_value256 + spawnCount <= data.GetSecondaryTroopCount(character.GetUpgradeLevel()))
				{
					int count = (m_value252 - spawnedDamage) / spawnWhenDamaged * spawnCount;

					SpawnEventParams spawnEventParams = new SpawnEventParams(null, count, 0);
					spawnEventParams.SetPosition(character.GetMidX(), character.GetMidY());
					character.SpawnEvent(spawnEventParams);

					m_value256 += count;

					if (m_parent.GetListener() != null && data.GetSpawnWhenDamagedEffect() != null)
					{
						m_parent.GetListener().PlayEffect(data.GetSpawnWhenDamagedEffect());
					}
				}
			}
		}

		public void ProcessDeath()
		{
			m_parent.DeathEvent();
			m_parent.GetLevel().UpdateBattleStatus();

			m_parent.GetListener().PlayEffect(m_dieEffect);
			m_parent.GetListener().PlayEffect(m_dieEffect2);

			if (m_parent.IsWall())
			{
				WallRemoved();
			}
		}

		public void WallRemoved()
		{
			LogicArrayList<LogicComponent> components = m_parent.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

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
			CauseDamage(damage, 0, null);
			m_damagePermilCount += 1;
		}

		public int GetDamagePermilCount()
		{
			return m_damagePermilCount;
		}

		public void SetMaxHitpoints(int hp)
		{
			m_maxHp = 100 * hp;

			LogicBattleModifierData battleModifierData = m_parent.GetLevel().GetGameMode().GetBattleModifierData();

			if (battleModifierData != null)
			{
				m_maxHp = battleModifierData.ApplyHitPoints(m_parent, m_maxHp);
			}

			m_originalHp = m_maxHp;
			m_hp = LogicMath.Clamp(m_hp, 0, m_maxHp);

			if (m_hp >= 1)
			{
				int originalHp = GetOriginalMaxHitpoints();
				int extraHp = LogicMath.Max(m_value56 * originalHp / 1000, m_value68);

				if (m_value64 != 0)
				{
					extraHp = LogicMath.Clamp(m_value56 * originalHp / 1000, m_value68, m_value64);
				}

				m_hp = LogicMath.Max((int)(1000L * m_hp / m_maxHp * (extraHp + originalHp)) / 1000, 1);
				m_maxHp = extraHp + originalHp;
				m_value60 = extraHp;
			}
		}

		public void SetHitpoints(int hp)
		{
			LogicBattleModifierData battleModifierData = m_parent.GetLevel().GetGameMode().GetBattleModifierData();

			if (battleModifierData != null)
			{
				hp = battleModifierData.ApplyHitPoints(m_parent, hp);
			}

			m_hp = LogicMath.Clamp(100 * hp, 0, m_maxHp);
		}

		public void AddHitpoints(int hp)
		{
			m_hp = LogicMath.Clamp(m_hp + 100 * hp, 0, m_maxHp);
		}

		public bool IsEnemy(LogicGameObject gameObject)
		{
			LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

			if (hitpointComponent != null && hitpointComponent.GetTeam() != m_team)
			{
				return m_hp > 0;
			}

			return false;
		}

		public bool IsEnemyForTeam(int team)
		{
			return m_team != team && m_hp > 0;
		}

		public override void Tick()
		{
			if (m_value276 > 0)
			{
				m_value276 -= 1;
			}

			if (m_value280 > 0)
			{
				m_value280 -= 1;
			}

			if (m_regenerationEnabled && m_hp < m_maxHp)
			{
				int rebuildEffectHp = m_maxHp / 5;
				int prevHp = m_hp;

				LogicGameObjectListener listener = m_parent.GetListener();

				if (m_maxRegenerationTime <= 0)
				{
					m_hp = m_maxHp;
					m_regenTime = 0;
				}
				else
				{
					int regenTime = m_regenTime + 64;
					int hitpointTime = LogicMath.Max(1000 * m_maxRegenerationTime / (m_maxHp / 100), 1);

					m_hp += 100 * (regenTime / hitpointTime);

					if (m_hp >= m_maxHp)
					{
						m_hp = m_maxHp;
						m_regenTime = 0;

						if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
						{
							((LogicBuilding)m_parent).FinishedRegenerating();
						}

						if (listener != null)
						{
							listener.RefreshState();
						}
					}
					else
					{
						m_regenTime = regenTime % hitpointTime;
					}
				}

				if (prevHp < rebuildEffectHp && m_hp >= rebuildEffectHp && listener != null)
				{
					listener.RefreshState();
					listener.RandomizeStartingFrame();
				}
			}

			if (m_extraHpTime >= 1)
			{
				m_extraHpTime -= 64;

				if (m_extraHpTime <= 0)
				{
					m_extraHpTime = 0;

					if (m_hp >= 1)
					{
						int originalHp = GetOriginalMaxHitpoints();

						m_hp = LogicMath.Max((int)(1000L * m_hp / m_maxHp * originalHp) / 1000, 1);
						m_maxHp = originalHp;
						m_value56 = 0;
						m_value60 = 0;
						m_value64 = 0;
						m_value68 = 0;
					}
				}
			}

			if (m_poisonInitTime > 0)
			{
				m_poisonInitTime = LogicMath.Max(m_poisonInitTime, 64) - 64;
			}
			else if (m_poisonTime >= 1)
			{
				m_poisonTime -= 10;

				if (m_poisonTime <= 0)
				{
					ClearPoison();
				}
			}

			if (m_poisonTime >= 1)
			{
				CauseDamage(64 * (int)((long)m_poisonDamage * m_poisonTime / 1000) / 1000, 0, null);
			}

			m_shield.Tick();

			LogicCharacter character = m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? (LogicCharacter)m_parent : null;

			if (m_immortality >= 1 && (character == null || !character.GetRecalled() || character.GetValue394()))
			{
				m_immortality -= 64;

				if (m_immortality <= 0 && m_value49)
				{
					m_hp = 0;
					ProcessDeath();
					m_value49 = false;
				}
			}

			for (int i = 0; i < 8; i++)
			{
				if (m_healingTime[i] >= 1)
				{
					m_healingTime[i] -= 64;

					if (m_healingTime[i] <= 0)
					{
						for (int j = i; j < 7; j++)
						{
							m_healingTime[j] = m_healingTime[j + 1];
							m_healingId[j] = m_healingId[j + 1];
							m_healingAmount[j] = m_healingAmount[j + 1];
						}

						m_healingTime[7] = 0;
						m_healingId[7] = 0;
						m_healingAmount[7] = 0;
					}
				}
			}

			m_lastDamageTime += 1;

			if (m_value264 >= 1)
			{
				m_value264 -= 64;

				if (m_value264 <= 0)
				{
					m_value264 = 0;

					if (m_value260 != -1 && m_value260 != m_team)
					{
						SetTeam(m_value260);
						m_value260 = -1;
					}
				}
			}

			if (m_value272 >= 1 && (character == null || !character.GetRecalled() || character.GetValue394()))
			{
				if (m_hp >= 1)
				{
					int damage = LogicMath.Min(m_value272, m_hp);

					m_hp -= damage;
					m_value252 += damage;

					CheckSpawnsFromDamage();

					if (m_hp != 0)
					{
						return;
					}

					ProcessDeath();
				}

				m_value272 = 0;
			}
		}

		public int GetTeam()
		{
			return m_team;
		}

		public void SetTeam(int team)
		{
			m_team = team;

			if (team != 0 && m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter character = (LogicCharacter)m_parent;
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
			m_value264 = ms;

			if (m_team != team)
			{
				if (m_value260 == -1)
				{
					m_value260 = m_team;
				}

				SetTeam(team);
			}
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			if (m_hp < m_maxHp)
			{
				jsonObject.Put("hp", new LogicJSONNumber(m_hp));
				jsonObject.Put("reg", new LogicJSONBoolean(m_regenerationEnabled));
			}
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			if (saveState && m_hp < m_maxHp)
			{
				jsonObject.Put("hp", new LogicJSONNumber(m_hp));
			}
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			m_hp = loadState ? LogicMath.Clamp(LogicJSONHelper.GetInt(jsonObject, "hp", m_maxHp), 0, m_maxHp) : m_maxHp;
			m_regenerationEnabled = false;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONNumber hpNumber = jsonObject.GetJSONNumber("hp");
			int state = m_parent.GetLevel().GetState();

			m_hp = hpNumber != null && state != 2 ? LogicMath.Clamp(hpNumber.GetIntValue(), 0, m_maxHp) : m_maxHp;

			LogicJSONBoolean regenBoolean = jsonObject.GetJSONBoolean("reg");

			m_regenerationEnabled = regenBoolean != null && state != 2 && regenBoolean.IsTrue();
		}

		public override void FastForwardTime(int time)
		{
			if (m_regenerationEnabled)
			{
				m_regenTime += 64;

				if (m_maxRegenerationTime <= time)
				{
					m_hp = m_maxHp;
				}
				else
				{
					m_hp = LogicMath.Min(m_hp + m_maxHp * time / m_maxRegenerationTime, m_maxHp);
				}
			}
		}

		public void SetDieEffect(LogicEffectData dieEffect, LogicEffectData dieEffect2)
		{
			m_dieEffect = dieEffect;
			m_dieEffect2 = dieEffect2;
		}

		public bool IsDamagedRecently(int ticks)
		{
			return m_lastDamageTime < ticks;
		}

		public int GetOriginalMaxHitpoints()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = m_parent.GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(53))
			{
				return specialAbilityComponent.GetHealthOverride(0);
			}

			return m_originalHp;
		}

		/// <summary>Raises the maximum by a part of the original one, within the limits. The object keeps the share of hitpoints that it has.</summary>
		public void ScaleMaxHealth(int permil, int minHp, int maxHp, int ms)
		{
			if (m_hp >= 1)
			{
				int originalHp = GetOriginalMaxHitpoints();
				int extraHp = LogicMath.Max(originalHp * permil / 1000, minHp);

				if (maxHp != 0)
				{
					extraHp = LogicMath.Clamp(originalHp * permil / 1000, minHp, maxHp);
				}

				if (extraHp == m_value60)
				{
					m_extraHpTime = LogicMath.Max(ms, m_extraHpTime);
				}
				else if (extraHp > m_value60)
				{
					m_hp = LogicMath.Max((int)(1000L * m_hp / m_maxHp * (extraHp + originalHp)) / 1000, 1);
					m_maxHp = extraHp + originalHp;
					m_extraHpTime = ms;
					m_value56 = permil;
					m_value60 = extraHp;
					m_value64 = maxHp;
					m_value68 = minHp;
				}
			}
		}

		/// <summary>An ability that brings its own hitpoints went on or off. The object keeps the share of hitpoints that it has.</summary>
		public void ToggleHealthOverride()
		{
			if (m_hp >= 1)
			{
				int originalHp = GetOriginalMaxHitpoints();
				int prevExtraHp = m_value60;
				int extraHp = prevExtraHp != 0 ? prevExtraHp : LogicMath.Max(m_value56 * originalHp / 1000, 0);

				m_hp = LogicMath.Max((int)(1000L * m_hp / m_maxHp * (extraHp + originalHp)) / 1000, 1);
				m_maxHp = extraHp + originalHp;
				m_value60 = extraHp;
				m_value64 = prevExtraHp;
				m_value68 = prevExtraHp;
			}
		}

		/// <summary>For so long the object does not die: it stays at its last hitpoint and dies when the time is over.</summary>
		public void SetImmortality(int ms)
		{
			if (!m_value49)
			{
				m_immortality = ms;
			}
		}

		public void ApplyPoison(int damage, bool increaseSlowly)
		{
			int time = 8;

			if (m_poisonTime >= 1000)
			{
				time = 0;
			}
			else if (m_poisonTime >= 320)
			{
				time = 136;
			}
			else if (m_poisonTime >= 80)
			{
				time = 24;
			}

			int poisonTime = m_poisonTime;

			if (m_poisonDamage == 0)
			{
				m_poisonDamage = damage;
			}
			else if (m_poisonDamage < damage)
			{
				poisonTime = m_poisonDamage * poisonTime / damage;
				m_poisonDamage = damage;
			}
			else if (m_poisonDamage > damage)
			{
				time = time * damage / m_poisonDamage;
			}

			m_poisonTime = increaseSlowly ? LogicMath.Min(poisonTime + time, 1000) : 1000;
			m_poisonInitTime = 640;
		}

		public int GetPoisonTimeRemaining()
		{
			return (m_poisonTime << 6) / 10 + m_poisonInitTime;
		}

		public void ClearPoison()
		{
			m_poisonTime = 0;
			m_poisonDamage = 0;
		}

		public bool IsImmuneToHealing()
		{
			if (m_value276 > 0)
			{
				return true;
			}

			LogicCombatComponent combatComponent = m_parent.GetCombatComponent();

			return combatComponent != null && combatComponent.GetAttackerItemData() != null && combatComponent.GetAttackerItemData().GetImmuneToHealing();
		}

		public void SetHitByCharacterListener(LogicCombatComponent combatComponent)
		{
			if (m_hitByCharacterListeners == null)
			{
				m_hitByCharacterListeners = new LogicArrayList<LogicCombatComponent>();
			}

			m_hitByCharacterListeners.Add(combatComponent);
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.HITPOINT;
		}

		public int GetHitpoints()
		{
			return m_hp;
		}

		public int GetMaxHitpoints()
		{
			return m_maxHp;
		}
	}
}