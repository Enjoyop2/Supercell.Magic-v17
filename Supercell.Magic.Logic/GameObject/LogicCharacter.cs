using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Command.Battle;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public sealed class LogicCharacter : LogicGameObject
	{
		private int i_dieTime; // 280
		private int i_value284;
		private int i_value288;
		private int i_value292;
		private int i_upgradeLevel; // 296
		private int i_spawnDelay; // 300
		private int i_spawnTimer; // 304
		private int i_noClipping; // 308
		private int i_abilityTriggerTime; // 336
		private int i_abilityTime; // 340
		private int i_value344;
		private int i_abilityCooldown; // 348
		private int i_summonSpawnCount; // 352
		private int i_abilityAttackCount; // 356
		private int i_value360;
		private int i_value364;
		private int i_autoMergeSize; // 368
		private int i_autoMergeTime; // 372
		private int i_value396;
		private int i_duplicateLifeTime; // 440
		private int i_rageAloneTime; // 444
		private int i_activationTimeState; // 448
		private int i_activationTime; // 452
		private int i_loseHpTime; // 456
		private int i_value460;
		private int i_value516;
		private int i_value520;

		private bool b_ejected; // 384
		private bool b_hasSpawnDelay; // 385
		private bool b_retributionSpellCreated; // 387
		private bool b_isClonedUnit; // 388
		private bool b_flying; // 389
		private bool b_spawnedFromAllianceCastle; // 390
		private bool b_value391;
		private bool b_value392;
		private bool b_recalled; // 393
		private bool b_value394;
		private bool b_value395;
		private bool b_value512;
		private bool b_value536;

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
			m_ejectPosition = new LogicVector2();
			m_spawnedTroops = new LogicArrayList<LogicCharacter>();
			m_value408 = new LogicArrayList<LogicSpell>();
			m_value480 = new LogicArrayList<LogicCharacterItemData>();
			m_value496 = new LogicArrayList<int>();

			LogicCharacterData characterData = (LogicCharacterData)data;

			b_flying = characterData.IsFlying();

			AddComponent(new LogicHitpointComponent(this, characterData.GetHitpoints(0), 0));

			LogicCombatComponent combatComponent = new LogicCombatComponent(this);

			combatComponent.SetData(characterData.GetAttackerItemData(0), 100);

			AddComponent(combatComponent);

			AddComponent(new LogicMovementComponent(this, characterData.GetSpeed(), b_flying, characterData.IsUnderground(),
														 characterData.GetAvoidNoiseInAttackPositionSelection()));
			SetUpgradeLevel(0);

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

				AddComponent(bunkerComponent);
			}

			if (characterData.GetProjetileConsumesBunkerTroops())
			{
				LogicBunkerComponent bunkerComponent = new LogicBunkerComponent(this, 0);

				bunkerComponent.SetTeam(0);
				bunkerComponent.SetMode(0);
				bunkerComponent.SetValue185(true);
				bunkerComponent.SetValue120(characterData.GetBunkerSpawnDist());
				bunkerComponent.SetBunkerSearchTime(LogicDataTables.GetGlobals().GetBunkerSearchTime() + characterData.GetSpawnIdle());

				AddComponent(bunkerComponent);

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
						LogicCombatItemData unitData = (LogicCombatItemData)slot.GetData();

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

			m_auraSpell = null;
			m_abilitySpell = null;
			m_retributionSpell = null;
			m_summoner = null;
			m_value464 = null;
			m_value472 = null;
			m_value528 = null;
			i_value520 = 0;
			b_value536 = false;
			m_spawnedTroops.Clear();
			m_value408.Clear();
		}

		public LogicCharacterData GetCharacterData()
		{
			return (LogicCharacterData)m_data;
		}

		public LogicAttackerItemData GetAttackerItemData()
		{
			return GetCombatComponentData();
		}

		public LogicAttackerItemData GetCombatComponentData()
		{
			return GetCharacterData().GetAttackerItemData(i_upgradeLevel);
		}

		public override LogicGameObjectType GetGameObjectType()
		{
			return LogicGameObjectType.CHARACTER;
		}

		public override bool IsHero()
		{
			return GetCharacterData().GetDataType() == LogicDataType.HERO;
		}

		public override bool IsFlying()
		{
			return b_flying;
		}

		public override bool IsSiegeMachine()
		{
			return GetCharacterData().GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
		}

		public override bool IsValidTarget272()
		{
			return i_spawnDelay <= 0 && i_spawnTimer < 1;
		}

		public int GetUpgradeLevel()
		{
			return i_upgradeLevel;
		}

		public int GetSpawnDelay()
		{
			return i_spawnDelay;
		}

		public void SetSpawnDelay(int ms)
		{
			i_spawnDelay = ms;

			if (ms >= 1)
			{
				b_hasSpawnDelay = true;
			}
		}

		public int GetSpawnIdleTime()
		{
			return i_spawnTimer;
		}

		public void SetSpawnTimer(int ms)
		{
			i_spawnTimer = ms;
		}

		public int GetSummonTroopCount()
		{
			return m_spawnedTroops.Size();
		}

		public LogicCharacterData GetSummoner()
		{
			return m_summoner;
		}

		public int GetAbilityTime()
		{
			return i_abilityTime;
		}

		/// <summary>The level of the extra power with which the hero uses its ability.</summary>
		public int GetValue344()
		{
			return i_value344;
		}

		public bool GetIsClonedUnit()
		{
			return b_isClonedUnit;
		}

		public void SetIsClonedUnit(bool clonedUnit, int lifeTime)
		{
			b_isClonedUnit = clonedUnit;
			i_duplicateLifeTime = lifeTime;

			LogicMovementComponent movementComponent = GetMovementComponent();

			if (movementComponent != null)
			{
				movementComponent.SetAvoidNoise(!clonedUnit && GetCharacterData().GetAvoidNoiseInAttackPositionSelection());
			}
		}

		public int GetDuplicateLifeTime()
		{
			return i_duplicateLifeTime;
		}

		public void SetValue464(LogicCharacterData value)
		{
			m_value464 = value;
		}

		/// <summary>The unit that spawned this one.</summary>
		public LogicCharacter GetValue472()
		{
			return m_value472;
		}

		/// <summary>The hitpoints in percent that the unit had when it killed itself.</summary>
		public int GetValue516()
		{
			return i_value516;
		}

		public void SetSpawnedFromAllianceCastle()
		{
			b_spawnedFromAllianceCastle = true;
		}

		public int GetMaxHitpoints()
		{
			LogicHitpointComponent hitpointComponent = GetHitpointComponent();
			return hitpointComponent != null ? hitpointComponent.GetMaxHitpoints() : 0;
		}

		public bool GetValue391()
		{
			return b_value391;
		}

		public bool GetRecalled()
		{
			return b_recalled;
		}

		/// <summary>Whether the recalled unit has been deployed again.</summary>
		public bool GetValue394()
		{
			return b_value394;
		}

		public bool GetValue395()
		{
			return b_value395;
		}

		public void SetValue395(bool value)
		{
			b_value395 = value;
		}

		public bool GetValue512()
		{
			return b_value512;
		}

		/// <summary>Whether another unit is attached to this one.</summary>
		public void SetValue512(bool value)
		{
			b_value512 = value;
		}

		/// <summary>The equipment of the hero.</summary>
		public LogicArrayList<LogicCharacterItemData> GetValue480()
		{
			return m_value480;
		}

		/// <summary>The upgrade levels of GetValue480.</summary>
		public LogicArrayList<int> GetValue496()
		{
			return m_value496;
		}

		public void SetUpgradeLevel(int upgLevel)
		{
			LogicCharacterData data = GetCharacterData();

			i_upgradeLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);

			LogicCombatComponent combatComponent = GetCombatComponent();
			LogicHitpointComponent hitpointComponent = GetHitpointComponent();
			LogicMovementComponent movementComponent = GetMovementComponent();
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			int team = hitpointComponent.GetTeam();

			LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar());
			LogicAvatar avatar = trainerAvatar ?? (team == 0 ? m_level.GetVisitorAvatar() : m_level.GetHomeOwnerAvatar());

			m_value480.Clear();
			m_value496.Clear();

			if (team == 0)
			{
				for (int i = 0; i < data.GetItemSlotCount(); i++)
				{
					LogicCharacterItemData itemData = avatar.GetEquippedCharacterItemInSlot(data, i);

					if (itemData != null)
					{
						m_value480.Add(itemData);
						m_value496.Add(avatar.GetBoostedCharacterItemUpgradeLevel(itemData));
					}
				}
			}

			int hitpoints = data.GetHitpoints(i_upgradeLevel);
			int damagePercentage = 100;

			if (data.GetScaleByTH())
			{
				int scale = 700 * avatar.GetTownHallLevel() / (LogicDataTables.GetTownHallLevelCount() - 1);
				int percentage = scale / 10 + 30;

				hitpoints = percentage * hitpoints < 200 ? 1 : percentage * hitpoints / 100;
				damagePercentage = scale < -289 ? 1 : percentage;
			}

			for (int i = 0; i < m_value480.Size(); i++)
			{
				hitpoints += m_value480[i].GetHitPoints(m_value496[i]);
			}

			hitpointComponent.SetMaxHitpoints(hitpoints);
			hitpointComponent.SetHitpoints(hitpoints);
			hitpointComponent.SetDieEffect(data.GetDieEffect(i_upgradeLevel), data.GetDieEffect2(i_upgradeLevel));

			if (combatComponent != null)
			{
				combatComponent.SetData(data.GetAttackerItemData(i_upgradeLevel), damagePercentage);
			}

			if (data.HasSpecialAbilities(i_upgradeLevel))
			{
				bool create = specialAbilityComponent == null;

				if (create)
				{
					specialAbilityComponent = new LogicSpecialAbilityComponent(this);
				}

				specialAbilityComponent.SetData(data.GetSpecialAbilities(i_upgradeLevel), data.GetSpecialAbilitiesLevel(i_upgradeLevel));

				if (create)
				{
					AddComponent(specialAbilityComponent);
				}
			}

			if (IsHero())
			{
				LogicHeroData heroData = (LogicHeroData)data;
				LogicAvatar heroModeAvatar = trainerAvatar != null ? m_level.GetVisitorAvatar() : avatar;

				bool flying = heroData.IsFlying(heroModeAvatar.GetHeroMode(heroData));

				if (flying && team != 0)
				{
					flying = heroData.IsFlying();
				}

				b_flying = flying;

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

					for (int i = 0; i < m_value480.Size(); i++)
					{
						LogicCharacterItemData itemData = m_value480[i];
						int itemLevel = m_value496[i];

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
							if (!data.HasSpecialAbilities(i_upgradeLevel))
							{
								specialAbilityComponent.SetData(new LogicArrayList<LogicSpecialAbilityData>(), new LogicArrayList<int>());
							}
						}
						else
						{
							specialAbilityComponent = new LogicSpecialAbilityComponent(this);
							specialAbilityComponent.SetData(new LogicArrayList<LogicSpecialAbilityData>(), new LogicArrayList<int>());

							AddComponent(specialAbilityComponent);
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
				i_autoMergeTime = 2000;
			}

			if (movementComponent != null)
			{
				int speed = data.GetSpeed();

				for (int i = 0; i < m_value480.Size(); i++)
				{
					speed += m_value480[i].GetSpeed(m_value496[i]);
				}

				movementComponent.SetSpeed(speed);

				if (team == 0)
				{
					movementComponent.SetPreferredMovementTarget(data.GetPreferredMovementTarget());
				}
			}

			if (data.GetBunkerUnitTypeCount() > 0)
			{
				LogicBunkerComponent bunkerComponent = GetBunkerComponent();

				if (bunkerComponent != null)
				{
					LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
					int totalCount = 0;

					bunkerComponent.RemoveAllUnits();
					bunkerComponent.SetMaxCapacity(500);

					for (int i = 0; i < data.GetBunkerUnitTypeCount(); i++)
					{
						LogicCharacterData unitData = data.GetBunkerTroopType(i);

						int unitCount = data.GetBunkerTroopCount(i, i_upgradeLevel);
						int unitLevel;

						if (unitData.IsSecondaryTroop())
						{
							unitLevel = LogicMath.Min(i_upgradeLevel, unitData.GetUpgradeLevelCount() - 1);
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

			if (m_value472 == gameObject)
			{
				m_value472 = null;
			}

			for (int i = 0; i < m_spawnedTroops.Size(); i++)
			{
				if (m_spawnedTroops[i] == gameObject)
				{
					m_spawnedTroops.Remove(i);
					break;
				}
			}
		}

		public override void DeathEvent()
		{
			LogicCharacterData data = GetCharacterData();
			LogicHitpointComponent hitpointComponent = GetHitpointComponent();
			LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar());

			if (hitpointComponent != null && hitpointComponent.GetTeam() == 1)
			{
				if (IsHero())
				{
					m_level.GetBattleLog().IncrementDefendingHeroKilled((LogicHeroData)data, i_upgradeLevel);
				}
				else if (!data.IsSecondaryTroop() && m_level.GetVillageType() == 0 && b_spawnedFromAllianceCastle)
				{
					LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

					LogicCharacterData allianceUnitData = m_value464 ?? data;

					homeOwnerAvatar.RemoveAllianceUnit(allianceUnitData, i_upgradeLevel);
					homeOwnerAvatar.GetChangeListener().AllianceUnitRemoved(allianceUnitData, i_upgradeLevel);
				}
			}

			LogicCharacterData secondaryTroop = data.GetSecondaryTroop();

			if (secondaryTroop != null && !(b_ejected && data.GetDontSpawnSecondaryWhenEjected()))
			{
				if (data.GetEvolveToCharacter(i_upgradeLevel) != null)
				{
					Evolve();
				}
				else if (!secondaryTroop.IsMeteoriteGolemSmall() || i_value516 >= 1)
				{
					SpawnEventParams spawnEventParams = new SpawnEventParams(null, 0, 0);

					spawnEventParams.SetPosition(GetX(), GetY());

					LogicCharacter spawnedCharacter = CheckSpawning(spawnEventParams);

					if (spawnedCharacter != null && spawnedCharacter.GetCharacterData().IsMeteoriteGolemSmall())
					{
						LogicHitpointComponent spawnedHitpointComponent = spawnedCharacter.GetHitpointComponent();

						spawnedHitpointComponent.SetHitpoints(LogicMath.Max(spawnedHitpointComponent.GetMaxHitpoints() * i_value516 / 10000, 1));
					}
				}
			}

			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (specialAbilityComponent != null)
			{
				specialAbilityComponent.ProcessDeathEvent();
			}

			if (IsPet() && GetCombatComponent() != null && ((LogicPetData)data).GetCarriesMaster())
			{
				LogicCharacter master = (LogicCharacter)GetCombatComponent().GetMaster();

				if (master != null && !master.IsValidTarget272() && (!master.b_recalled || master.b_value394))
				{
					LogicVector2 position = new LogicVector2();

					if (GetTileMap().GetNearestPassablePosition(GetX(), GetY(), position, 1536))
					{
						master.SetInitialPosition(position.m_x, position.m_y);
					}

					master.i_spawnDelay = 0;
				}
			}

			if (data.GetDefenseBonus(i_upgradeLevel) >= 1 && GetHitpointComponent().GetTeam() == 0)
			{
				m_level.GetBattleLog().IncrementDefenseBonus(data.GetDefenseBonus(i_upgradeLevel));
			}

			AddTombstoneIfNeeded();

			if (IsSiegeMachine() && hitpointComponent != null && m_villageType == 0 && hitpointComponent.GetTeam() == 0 && m_level.IsInCombatState())
			{
				LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();

				if (trainerAvatar != null ? trainerAvatar.GetFixedArmyHasAllianceTroops() : playerAvatar.GetAllianceCastleUsedCapacity() >= 1)
				{
					LogicVector2 position = new LogicVector2();

					if (GetTileMap().GetNearestPassablePosition(GetX(), GetY(), position, 1536))
					{
						LogicGameObjectManager gameObjectManager = m_level.GetGameObjectManagerAt(m_villageType);
						LogicAlliancePortalData alliancePortalData = LogicDataTables.GetAlliancePortalData("Portal", null);

						if (alliancePortalData != null && gameObjectManager.GetGameObjectCountByData(alliancePortalData, -1) == 0)
						{
							LogicGameObject alliancePortal =
								LogicGameObjectFactory.CreateGameObject(alliancePortalData, m_level, m_villageType, m_stage);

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
								LogicCombatItemData unitData = (LogicCombatItemData)slot.GetData();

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
							GetBunkerComponent().ReleaseRemainingUnits();
						}
					}
				}
			}

			if (data.GetValue889() && m_level.GetNpcData() != null && m_level.GetNpcData().GetNpcType() == 0)
			{
				m_level.GetActionsTracker().BossKilled(data);
			}

			m_level.CharacterDeathEvent(this);

			if (m_villageType == 1)
			{
				(LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar()) ?? m_level.GetVisitorAvatar()).RemoveUnitFromBuilderBaseUnitSlot(this);
			}

			if (IsHero())
			{
				if (b_isClonedUnit)
				{
					SetShouldDestruct();
				}
				else if (m_level.GetLiveGlobalManager().GetAutoRespawnHeroesSeconds() >= 1 && GetHitpointComponent().GetTeam() == 0)
				{
					LogicArrayList<LogicGameObject> slaves = GetSlaves();
					bool respawn = true;

					if (slaves != null)
					{
						for (int i = 0; i < slaves.Size(); i++)
						{
							LogicGameObject slave = slaves[i];

							if (slave.IsPet() && slave.IsAlive() && ((LogicCharacterData)slave.GetData()).GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG)
							{
								respawn = false;
								break;
							}
						}
					}

					if (respawn)
					{
						i_value292 = (int)(1000L * m_level.GetLiveGlobalManager().GetAutoRespawnHeroesSeconds() / 64);
					}
				}
			}

			base.DeathEvent();
		}

		public LogicCharacter CheckSpawning(SpawnEventParams spawnEventParams)
		{
			LogicCharacterData data = GetCharacterData();
			LogicCharacterData spawnData = spawnEventParams.GetData() ?? data.GetSecondaryTroop() ?? GetCombatComponentData().GetSummonTroop();

			if (spawnData == null)
			{
				return null;
			}

			if (!spawnData.IsSecondaryTroop() && !IsHero() && !GetCombatComponent().GetAttackerItemData().IsMeteoriteGolemSmall())
			{
				Debugger.Warning("checkSpawning: trying to spawn normal troops!");
				return null;
			}

			int count;
			int upgLevel = LogicMath.Min(i_upgradeLevel, spawnData.GetUpgradeLevelCount() - 1);

			if (IsHero() || GetCombatComponent().GetAttackerItemData().IsMeteoriteGolemSmall())
			{
				count = spawnEventParams.GetCount();
				upgLevel = spawnEventParams.GetUpgradeLevel();
			}
			else
			{
				count = data.GetSecondaryTroopCount(i_upgradeLevel);

				if (data.GetSpawnWhenDamaged() < 1)
				{
					if (count == 0)
					{
						count = spawnEventParams.GetCount();

						if (count == 0)
						{
							LogicAttackerItemData attackerItemData = GetCombatComponentData();

							int summonCount = attackerItemData.GetSummonTroopCount();
							int summonLimit = attackerItemData.GetSummonLimit();

							count = m_spawnedTroops.Size() + summonCount <= summonLimit ? summonCount : summonLimit - m_spawnedTroops.Size();
						}
					}
				}
				else if (spawnEventParams.GetCount() > 0)
				{
					count = spawnEventParams.GetCount();
				}
				else
				{
					count -= GetHitpointComponent().GetValue256();
				}
			}

			if (count < 1)
			{
				return null;
			}

			int team = GetHitpointComponent().GetTeam();

			LogicVector2 position = new LogicVector2();
			LogicRandom random = new LogicRandom(m_globalId);
			LogicBuilderBaseUnitSlot builderBaseUnitSlot = null;

			if (m_villageType == 1 && spawnData.GetCarryOverToNextStage())
			{
				LogicAvatar avatar = LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar()) ?? m_level.GetVisitorAvatar();
				builderBaseUnitSlot = avatar.GetBuilderBaseUnitSlotByUnit(this);
			}

			LogicCharacter spawnedCharacter = null;

			int halfCount = count == 1 ? 1 : count >> 1;
			int angleStep = 36000 / (100 * count);

			for (int i = 0; i < count; i++)
			{
				int angle = IsHero() ? 360 / LogicMath.Max((i + i_summonSpawnCount + 1) % 12, 1) : 360 * i / count;

				switch (spawnEventParams.GetValue44())
				{
					case 1:
						angle = (GetDirection() + angleStep + angleStep * i + 180) % 360;
						break;
					case 2:
					case 3:
						int offset = 90 * (100 * (halfCount - (i >> 1)) / halfCount) / 100;

						if ((i & 1) != 0)
						{
							offset = -offset;
						}

						angle = GetDirection() + (spawnEventParams.GetValue44() == 2 ? 180 : 0) + offset;
						break;
					case 4:
						angle = (angleStep + angleStep * i) % 30 + GetDirection();
						break;
					default:
						angle += 59 * m_globalId % 360;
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
				else if (!GetTileMap().GetNearestPassablePosition(spawnEventParams.GetX(), spawnEventParams.GetY(), position,
																	   m_level.GetValue1296() != null
																		   ? LogicDataTables.GetGlobals().GetMaxSpawnDistanceCapital()
																		   : LogicDataTables.GetGlobals().GetMaxSpawnDistance()))
				{
					continue;
				}

				spawnedCharacter = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(spawnData, m_level, m_villageType, m_stage);

				if (GetCombatComponentData().GetSummonTroop() != null || IsHero())
				{
					m_spawnedTroops.Add(spawnedCharacter);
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

				if (b_isClonedUnit)
				{
					spawnedCharacter.b_isClonedUnit = true;
					spawnedCharacter.i_duplicateLifeTime = i_duplicateLifeTime;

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

				int distance = spawnedCharacter.IsHero() ? 1536 : IsHero() ? 768 : data.GetSecondarySpawnDistance();

				if (distance >= 1)
				{
					if (data.GetRandomizeSecSpawnDist())
					{
						distance = random.Rand(distance) + (distance >> 1);
					}

					position.m_x = LogicMath.Cos(angle) * distance / 1024;
					position.m_y = LogicMath.Sin(angle) * distance / 1024;

					int time = 2 * distance / (3 * LogicMath.Max(spawnedCharacter.GetCharacterData().GetPushbackSpeed(), 1));

					if (GetHitpointComponent().GetHitpoints() >= 1)
					{
						if (GetCombatComponentData().GetSummonTroop() != null)
						{
							spawnedCharacter.SetSpawnDelay(time);
						}
						else if (IsHero())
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

				int summonDelay = GetCombatComponent().GetAttackerItemData().GetSummonDelay();

				if (summonDelay != 0)
				{
					spawnedCharacter.SetSpawnDelay(summonDelay);
				}

				SetupSpawnedCharacter(spawnedCharacter, team);
				GetGameObjectManager().AddGameObject(spawnedCharacter, -1);

				if (!b_isClonedUnit)
				{
					spawnedCharacter.ActivateSpecialAbility(false, false);
				}

				LogicSpell.ApplyActiveSpells(spawnedCharacter);

				if (builderBaseUnitSlot != null)
				{
					builderBaseUnitSlot.AddUnit(spawnedCharacter);
				}

				if (IsHero())
				{
					i_summonSpawnCount += 1;
				}
			}

			return spawnedCharacter;
		}

		public override LogicCharacter SpawnEvent(SpawnEventParams spawnEventParams)
		{
			return CheckSpawning(spawnEventParams);
		}

		public void SetupSpawnedCharacter(LogicCharacter character, int team)
		{
			LogicCombatComponent combatComponent = GetCombatComponent();

			if (team == 1 || character.GetCharacterData().IsJumper())
			{
				character.GetMovementComponent().EnableJump(3600000);
				character.GetCombatComponent().RefreshTarget(true);

				if (team == 1 && LogicDataTables.GetGlobals().AllianceTroopsPatrol())
				{
					character.GetCombatComponent().SetSearchRadius(LogicDataTables.GetGlobals().GetClanCastleRadius() >> 9);

					if (GetMovementComponent().GetBaseBuilding() != null)
					{
						character.GetMovementComponent().SetBaseBuilding(GetMovementComponent().GetBaseBuilding());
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
			if (!b_value392)
			{
				LogicCharacterData data = GetCharacterData();
				LogicCharacterData evolveToCharacter = data.GetEvolveToCharacter(i_upgradeLevel);

				GetTileMap().RemoveGameObject(this);

				SpawnEventParams spawnEventParams =
					new SpawnEventParams(evolveToCharacter, 0, LogicMath.Min(i_upgradeLevel, evolveToCharacter.GetUpgradeLevelCount() - 1));

				spawnEventParams.SetPosition(GetX(), GetY());

				LogicCharacter evolvedCharacter = CheckSpawning(spawnEventParams);

				if (m_listener != null)
				{
					m_listener.PlayEffect(data.GetEvolveEffect(i_upgradeLevel));
				}

				b_value392 = true;

				if (evolvedCharacter != null)
				{
					evolvedCharacter.GetMovementComponent().GetMovementSystem().SetDirection(GetMovementComponent().GetMovementSystem().GetDirection());
				}
			}
		}

		public override void SetInitialPosition(int x, int y)
		{
			base.SetInitialPosition(x, y);

			LogicMovementComponent movementComponent = GetMovementComponent();

			if (movementComponent != null)
			{
				LogicMovementSystem movementSystem = movementComponent.GetMovementSystem();

				movementSystem.Reset(x, y, 0);

				if (GetCharacterData().GetSpeed() == 0)
				{
					int direction = LogicMath.GetAngle(((m_level.GetWidth() >> 1) & ~0xFF) - x, ((m_level.GetHeight() >> 1) & ~0xFF) - y);

					if (GetHitpointComponent().GetTeam() == 1)
					{
						direction = (direction + 180) % 360;
					}

					movementSystem.SetDirection(direction);
				}
			}
		}

		public void AddTombstoneIfNeeded()
		{
			LogicObstacleData tombstoneData = GetCharacterData().GetTombstone();

			if (!b_ejected && tombstoneData != null)
			{
				LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

				if (specialAbilityComponent != null && specialAbilityComponent.HealOnActivationPending())
				{
					return;
				}

				int tileX = GetTileX();
				int tileY = GetTileY();

				if (!LogicCharacter.TileOkForTombstone(GetTileMap().GetTile(tileX, tileY)))
				{
					int closestDistance = 0;
					int closestTileX = -1;
					int closestTileY = -1;

					for (int i = -1; i < 2; i++)
					{
						for (int j = -1; j < 2; j++)
						{
							if (LogicCharacter.TileOkForTombstone(GetTileMap().GetTile(tileX + j, tileY + i)))
							{
								int distanceX = GetX() - ((tileX + j) << 9) - 256;
								int distanceY = GetY() - ((tileY + i) << 9) - 256;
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

				LogicObstacle tombstone = LogicCharacter.GetTombstoneFromTile(GetTileMap().GetTile(tileX, tileY));

				if (tombstone != null)
				{
					tombstone.SetValue312(tombstone.GetValue312() + 1);
					tombstone.GetListener().RefreshState();
				}
				else if (m_level.CanAddTombstone(false))
				{
					tombstone = (LogicObstacle)LogicGameObjectFactory.CreateGameObject(tombstoneData, m_level, m_villageType, m_stage);

					tombstone.SetInitialPosition(tileX << 9, tileY << 9);
					tombstone.SetValue312(tombstone.GetValue312() + 1);

					GetGameObjectManager().AddGameObject(tombstone, -1);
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
						if (((LogicObstacle)gameObject).HasMaxTombstones())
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

				if (gameObject.GetGameObjectType() == LogicGameObjectType.OBSTACLE && !((LogicObstacle)gameObject).HasMaxTombstones())
				{
					return (LogicObstacle)gameObject;
				}
			}

			return null;
		}

		public void SetShouldDestruct()
		{
			GetHitpointComponent().SetHitpoints(0);
			i_dieTime = GetCharacterData().GetDeathShowTimeMS() + 1;
		}

		public void OtherCharacterDied(LogicCharacter character)
		{
			if (!b_recalled || b_value394)
			{
				GetSpecialAbilityComponent()?.ProcessOtherCharDeathEvent(character);
			}
		}

		public override int GetDirection()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(52))
			{
				LogicCombatComponent combatComponent = GetCombatComponent();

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

				return LogicMath.GetAngle(target.GetX() - GetX(), target.GetY() - GetY());
			}

			LogicMovementComponent movementComponent = GetMovementComponent();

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
			return GetX();
		}

		public override int GetMidY()
		{
			return GetY();
		}

		public override bool IsStaticObject()
		{
			return false;
		}

		public override void Tick()
		{
			base.Tick();

			LogicCharacterData data = GetCharacterData();

			if (!IsAlive())
			{
				bool updateBattleStatus = false;

				if (!IsHero() && !IsPet())
				{
					int prevDieTime = i_dieTime;

					i_dieTime += 64;

					bool noDieDamage = data.GetNoDieDamageForSuicide() &&
									   data.GetAttackCount(i_upgradeLevel) <= GetCombatComponent().GetHitCount();

					if (data.GetDieDamageDelay() >= prevDieTime && data.GetDieDamageDelay() < i_dieTime && !noDieDamage &&
						(!b_isClonedUnit || i_duplicateLifeTime >= 0))
					{
						CheckDieDamage(data.GetDieDamage(i_upgradeLevel), data.GetDieDamageRadius());
						updateBattleStatus = true;
					}
				}

				i_spawnDelay = 0;
				i_spawnTimer = 0;

				if (m_auraSpell != null)
				{
					if (m_auraSpell.GetSpellData().GetDamage(m_auraSpell.GetUpgradeLevel()) > 0)
					{
						updateBattleStatus = true;
					}

					GetGameObjectManager().RemoveGameObject(m_auraSpell);
					m_auraSpell = null;
				}

				LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

				for (int i = m_value408.Size() - 1; i >= 0; i--)
				{
					LogicSpell spell = m_value408[i];

					if (spell.GetSpellData().GetDamage(spell.GetUpgradeLevel()) > 0)
					{
						updateBattleStatus = true;
					}

					if (specialAbilityComponent != null)
					{
						specialAbilityComponent.RemoveGameObjectReferences(spell);
					}

					GetGameObjectManager().RemoveGameObject(spell);
					m_value408.Remove(i);
				}

				if (m_abilitySpell != null)
				{
					GetGameObjectManager().RemoveGameObject(m_abilitySpell);
					m_abilitySpell = null;
				}

				if (m_retributionSpell != null && m_retributionSpell.GetHitsCompleted())
				{
					GetGameObjectManager().RemoveGameObject(m_retributionSpell);
					m_retributionSpell = null;
				}

				if (i_value292 >= 1 && --i_value292 == 0 && Respawn(100))
				{
					updateBattleStatus = false;
				}

				if (updateBattleStatus)
				{
					m_level.UpdateBattleStatus();
				}
			}
			else
			{
				i_value284 += 64;

				LogicHitpointComponent hitpointComponent = GetHitpointComponent();

				if (data.GetLoseHpPerTick() >= 1)
				{
					if (hitpointComponent != null && hitpointComponent.GetValue272() <= 0)
					{
						hitpointComponent.StartDegeneration(1000 * hitpointComponent.GetMaxHitpoints() /
															(100000 * data.GetLoseHpPerTick() / data.GetLoseHpInterval()));
					}

					if (data.GetLoseHpEffect() != null && m_listener != null)
					{
						i_loseHpTime += 64;

						if (i_loseHpTime > data.GetLoseHpInterval())
						{
							m_listener.PlayEffect(data.GetLoseHpEffect());
							i_loseHpTime = 0;
						}
					}
				}

				if (data.GetAttackCount(i_upgradeLevel) >= 1 && GetCombatComponent() != null && hitpointComponent != null &&
					GetCombatComponent().GetHitCount() >= data.GetAttackCount(i_upgradeLevel))
				{
					i_value516 = 100 * hitpointComponent.GetHitpoints() / hitpointComponent.GetMaxHitpoints();
					hitpointComponent.ForceKill();
				}

				i_spawnDelay = LogicMath.Max(i_spawnDelay - 64, 0);
				i_spawnTimer = LogicMath.Max(i_spawnTimer - 64, 0);

				if (i_spawnDelay == 0 && b_hasSpawnDelay)
				{
					if (!b_recalled)
					{
						i_spawnTimer = LogicMath.Max(data.GetSpawnIdle(), 10);
					}

					b_recalled = false;
					b_value394 = false;
					b_hasSpawnDelay = false;
					m_listener?.OnDeploy();
				}

				if (data.GetBoostedIfAlone() || data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_RAGE_ALONE && GetIsOldSpecialAbilityActive())
				{
					if (++i_rageAloneTime >= 5)
					{
						m_level.CheckIfAloneAndBoost(this, 6);
						i_rageAloneTime = 0;
					}
				}

				if (IsHero())
				{
					LogicHeroData heroData = (LogicHeroData)data;
					LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

					if (!b_recalled && !(specialAbilityComponent != null && specialAbilityComponent.AreAllSpecialAbilitiesInCooldown()) &&
						heroData.GetAbilityExtraPowerMaxLevel(i_upgradeLevel) >= 1)
					{
						i_value364 += 1;
					}

					if (i_abilityTime >= 1)
					{
						if (data.GetAbilityAttackCount(i_upgradeLevel) >= 1 && GetCombatComponent().GetHitCount() >= i_abilityAttackCount)
						{
							i_activationTime = 0;
							i_abilityTriggerTime = 0;
							i_abilityTime = 0;
							i_value344 = 0;
						}
						else if (++i_abilityTriggerTime >= 5)
						{
							i_abilityTriggerTime = 0;
							i_abilityTime -= 1;
							m_level.AreaAbility(this, 5);

							if (i_abilityTime == 0)
							{
								i_value344 = 0;
							}
						}

						if (b_value391)
						{
							if (heroData.GetAbilityProjectileCount() >= 1 && GetCombatComponent().GetHitCount() >= i_value360)
							{
								b_value391 = false;

								if (heroData.GetRefreshTargetAfterAbilityProjectile())
								{
									GetCombatComponent().SetRefreshTargetDelay(0, 0);
								}
							}
							else if (i_abilityTime == 0)
							{
								i_abilityTime = 1;
							}
						}
					}

					if (i_abilityCooldown >= 1)
					{
						i_abilityCooldown -= 1;
					}

					if (m_abilitySpell != null && m_abilitySpell.GetHitsCompleted())
					{
						GetGameObjectManager().RemoveGameObject(m_abilitySpell);
						m_abilitySpell = null;
					}
				}
				else if (data.GetSpecialAbilityType() != -1 && i_abilityCooldown >= 1)
				{
					i_abilityCooldown -= 1;
				}

				bool spawned = i_spawnDelay <= 0 && i_spawnTimer < 1;

				if (m_auraSpell != null && (m_auraSpell.GetHitsCompleted() || !spawned))
				{
					GetGameObjectManager().RemoveGameObject(m_auraSpell);
					m_auraSpell = null;
				}

				if (m_auraSpell == null && data.GetAuraSpell(i_upgradeLevel) != null && GetHitpointComponent() != null && spawned)
				{
					m_auraSpell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(data.GetAuraSpell(i_upgradeLevel), m_level, m_villageType, m_stage);
					m_auraSpell.SetUpgradeLevel(data.GetAuraSpellLevel(i_upgradeLevel));
					m_auraSpell.SetInitialPosition(GetX(), GetY());
					m_auraSpell.AllowDestruction(false);
					m_auraSpell.SetTeam(GetHitpointComponent().GetTeam());
					m_auraSpell.SetValue440(this);

					GetGameObjectManager().AddGameObject(m_auraSpell, -1);
				}

				if (!b_retributionSpellCreated && data.GetRetributionSpell(i_upgradeLevel) != null)
				{
					int triggerHitpoints = data.GetRetributionSpellTriggerHealth(i_upgradeLevel) * GetHitpointComponent().GetMaxHitpoints() / 100;

					if (GetHitpointComponent().GetHitpoints() <= triggerHitpoints)
					{
						b_retributionSpellCreated = true;
						m_retributionSpell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(data.GetRetributionSpell(i_upgradeLevel), m_level, m_villageType,
																									   m_stage);
						m_retributionSpell.SetUpgradeLevel(data.GetRetributionSpellLevel(i_upgradeLevel));
						m_retributionSpell.SetInitialPosition(GetX(), GetY());
						m_retributionSpell.AllowDestruction(false);
						m_retributionSpell.SetTeam(GetHitpointComponent().GetTeam());

						GetGameObjectManager().AddGameObject(m_retributionSpell, -1);
					}
				}

				if (i_activationTimeState == 2)
				{
					i_activationTime -= 64;

					if (i_activationTime < 0)
					{
						i_activationTimeState = 0;
						i_activationTime = 0;
					}
				}
				else if (i_activationTimeState == 1)
				{
					i_activationTime -= 64;

					if (i_activationTime < 0)
					{
						i_activationTimeState = 2;
						i_activationTime = ((LogicHeroData)data).GetActiveDuration();
					}
				}
			}

			CleanupSpawnedTroops();

			if (IsAlive())
			{
				if (data.GetAutoMergeDistance() >= 1)
				{
					i_autoMergeTime = LogicMath.Max(i_autoMergeTime - 64, 0);
				}

				if (data.GetInvisibilityRadius() >= 1)
				{
					m_level.AreaMakeUntargetable(GetX(), GetY(), data.GetInvisibilityRadius(), 4, GetHitpointComponent().GetTeam());
				}

				if (data.GetHealthReductionPerSecond() >= 1)
				{
					GetHitpointComponent().CauseDamage(100 * data.GetHealthReductionPerSecond() / 15, 0, this);
				}

				if (data.GetBunkerUnitTypeCount() > 0 && data.GetBunkerDegenerationTime() >= 1 && i_spawnDelay <= 0 && i_spawnTimer <= 0 &&
					GetHitpointComponent() != null && GetHitpointComponent().GetValue272() <= 0)
				{
					GetHitpointComponent().StartDegeneration(data.GetBunkerDegenerationTime());
				}

				if (!b_recalled && data.GetEvolveToCharacter(i_upgradeLevel) != null)
				{
					i_value288 += 64;

					int evolveOnDamageDealt = data.GetEvolveOnDamageDealt(i_upgradeLevel);
					int evolveTime = data.GetEvolveTime(i_upgradeLevel);

					if (evolveOnDamageDealt > 0 ? i_value460 >= evolveOnDamageDealt : evolveTime >= 1 && i_value288 >= evolveTime)
					{
						Evolve();
					}
				}

				if (i_value396 >= 1)
				{
					i_value396 -= 64;

					if (i_value396 <= 0)
					{
						i_value396 = 0;

						LogicMovementComponent movementComponent = GetMovementComponent();

						if (movementComponent != null)
						{
							LogicArrayList<LogicVillageObject> stageGates = m_level.GetGameObjectManagerAt(m_level.GetVillageType()).GetValue576();
							LogicVillageObject stageGate = m_stage < stageGates.Size() ? stageGates[m_stage] : null;

							if (stageGate != null)
							{
								int x = stageGate.GetX();
								int y = stageGate.GetY();

								if (b_flying)
								{
									x += 1536;
								}
								else
								{
									x = LogicMath.Clamp(x, 0, m_level.GetWidth() - 1);
									y = LogicMath.Clamp(y, 0, m_level.GetHeight() - 1);
								}

								movementComponent.MoveTo(x, y, true);
							}
						}
					}
				}
			}

			if (b_isClonedUnit && (!b_recalled || b_value394))
			{
				if (i_duplicateLifeTime-- <= 0 && GetHitpointComponent() != null)
				{
					SetShouldDestruct();
					m_level.UpdateBattleStatus();
				}
			}

			if (i_noClipping >= 1)
			{
				i_noClipping -= 1;

				if (i_noClipping == 0)
				{
					if (GetTileMap().IsPassablePathFinder(GetX() >> 8, GetY() >> 8))
					{
						GetMovementComponent().SetValue410(false);

						LogicCombatComponent combatComponent = GetCombatComponent();

						if (!combatComponent.GetAttackFinished() && combatComponent.GetAttackCooldownOverride(0) < 1 || combatComponent.GetWaitIdleTime() >= 1)
						{
							combatComponent.ForceNewTarget(-1, false);
						}
					}
					else
					{
						i_noClipping += 1;
					}
				}
			}
		}

		public override void SubTick()
		{
			base.SubTick();

			LogicCombatComponent combatComponent = GetCombatComponent();

			if (combatComponent != null)
			{
				combatComponent.SubTick();
			}

			LogicMovementComponent movementComponent = GetMovementComponent();

			if (movementComponent != null)
			{
				movementComponent.SubTick();

				LogicVector2 position = movementComponent.GetMovementSystem().GetPosition();

				SetPositionXY(position.m_x, position.m_y, m_stage);
			}

			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && !b_recalled)
			{
				specialAbilityComponent.SubTick();
			}

			int x = GetX() + 256;
			int y = GetY() + 256;

			if (m_auraSpell != null)
			{
				m_auraSpell.SetPositionXY(x, y, m_auraSpell.GetStage());
			}

			for (int i = m_value408.Size() - 1; i >= 0; i--)
			{
				m_value408[i].SetPositionXY(x, y, m_value408[i].GetStage());
			}

			if (m_abilitySpell != null)
			{
				m_abilitySpell.SetPositionXY(x, y, m_abilitySpell.GetStage());
			}

			if (m_retributionSpell != null)
			{
				m_retributionSpell.SetPositionXY(x, y, m_retributionSpell.GetStage());
			}
		}

		public void CheckDieDamage(int damage, int radius)
		{
			LogicCharacterData data = GetCharacterData();

			if (data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_SHOOT_PROJECTILES_ON_DEATH && data.GetSpecialAbilityLevel(i_upgradeLevel) >= 1)
			{
				int projectileCount = data.GetSpecialAbilityAttribute(i_upgradeLevel);
				int projectileDistance = data.GetSecondarySpawnDistance();
				int projectileDamage = data.GetSpecialAbilityAttribute2(i_upgradeLevel);
				int projectileDamageRadius = data.GetSpecialAbilityAttribute3(i_upgradeLevel);

				LogicAttackerItemData combatComponentData = GetCombatComponentData();

				if (combatComponentData == null)
				{
					return;
				}

				LogicProjectileData projectileData = combatComponentData.GetProjectile(true, 0);

				if (projectileCount < 1 || projectileDistance < 1 || projectileDamage < 1 || projectileDamageRadius < 1 || projectileData == null ||
					GetHitpointComponent() == null)
				{
					return;
				}

				for (int i = 0; i < projectileCount; i++)
				{
					int angle = 59 * m_globalId % 360 + 360 * i / projectileCount;
					int targetX = GetX() + LogicMath.Cos(angle) * projectileDistance / 1024;
					int targetY = GetY() + LogicMath.Sin(angle) * projectileDistance / 1024;

					LogicProjectile projectile =
						(LogicProjectile)LogicGameObjectFactory.CreateGameObject(projectileData, m_level, m_villageType, m_stage);

					projectile.SetInitialPosition(this, GetX(), GetY());
					projectile.SetTargetPos(targetX, targetY, 0, GetHitpointComponent().GetTeam(), false);
					projectile.SetDamage(100 * projectileDamage);
					projectile.SetDamageRadius((projectileDamageRadius << 9) / 100);

					GetGameObjectManager().AddGameObject(projectile, -1);
				}
			}

			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(28))
			{
				damage = specialAbilityComponent.GetDieDamage();
			}

			if (radius >= 1 && damage >= 1 && GetHitpointComponent() != null)
			{
				LogicAttackerItemData combatComponentData = GetCombatComponentData();
				LogicData preferredTarget = null;
				int preferredTargetDamageMod = 0;

				if (combatComponentData != null && combatComponentData.GetPreferredTargetData() != null && combatComponentData.GetPreferredTargetDamageMod() > 1)
				{
					preferredTarget = combatComponentData.GetPreferredTargetData();
					preferredTargetDamageMod = 100 * combatComponentData.GetPreferredTargetDamageMod();
				}

				m_level.AreaDamage(0, GetX(), GetY(), radius, damage, preferredTarget, preferredTargetDamageMod, null,
										GetHitpointComponent().GetTeam(), null, 1, 0, 0, 0, 0, false, 100, 0, this, 100, 0, 0, 0, false);

				if (m_listener != null)
				{
					m_listener.PlayEffect(data.GetDieDamageEffect(i_upgradeLevel));
				}
			}
		}

		public bool Respawn(int hitpointPercentage)
		{
			if (IsAlive())
			{
				return false;
			}

			LogicVector2 position = new LogicVector2();

			if (!GetTileMap().GetNearestPassablePosition(GetX(), GetY(), position, LogicDataTables.GetGlobals().GetMaxSpawnDistance()))
			{
				return false;
			}

			SetPositionXY(position.m_x, position.m_y, m_stage);

			LogicMovementComponent movementComponent = GetMovementComponent();

			if (movementComponent != null)
			{
				movementComponent.GetMovementSystem().Reset(position.m_x, position.m_y, 0);
				movementComponent.GetMovementSystem().ClearPushBack();
			}

			int hitpoints = GetHitpointComponent().GetMaxHitpoints() * hitpointPercentage / 10000;
			int maxHitpoints = LogicDataTables.GetGlobals().GetReviveMaxHitpoints();

			if (maxHitpoints > 0)
			{
				hitpoints = LogicMath.Min(hitpoints, maxHitpoints);
			}

			GetHitpointComponent().SetHitpoints(hitpoints);
			GetHitpointComponent().ClearPoison();
			b_value512 = false;
			GetCombatComponent().SetTargetOverride(null, 1);
			m_listener?.OnDeploy();
			b_value395 = false;
			i_dieTime = 0;

			return true;
		}

		public bool GetIsOldSpecialAbilityUnlocked()
		{
			return GetCharacterData().GetSpecialAbilityLevel(i_upgradeLevel) > 0;
		}

		public bool GetIsOldSpecialAbilityActive()
		{
			LogicCharacterData data = GetCharacterData();

			return data.GetSpecialAbilityLevel(i_upgradeLevel) >= 1 && GetCombatComponent() != null &&
				   (data.GetSpecialAbilityType() != LogicCharacterData.SPECIAL_ABILITY_TYPE_SPECIAL_PROJECTILE ||
					GetCombatComponent().GetHitCount() < data.GetSpecialAbilityAttribute(i_upgradeLevel));
		}

		public void CleanupSpawnedTroops()
		{
			int idx = 0;

			while (idx < m_spawnedTroops.Size())
			{
				LogicCharacter spawnedTroop = m_spawnedTroops[idx];

				if (spawnedTroop == null || !spawnedTroop.IsAlive())
				{
					m_spawnedTroops.Remove(idx);
				}
				else if (spawnedTroop.i_spawnDelay >= 500 && !IsAlive() && !spawnedTroop.b_recalled && !spawnedTroop.b_value394)
				{
					m_spawnedTroops.Remove(idx);
					b_hasSpawnDelay = false;

					if (spawnedTroop.GetHitpointComponent() != null)
					{
						spawnedTroop.GetHitpointComponent().SetHitpoints(0);
					}

					m_level.UpdateBattleStatus();
				}
				else
				{
					idx += 1;
				}
			}
		}

		public override bool ShouldDestruct()
		{
			if (b_value392 || !m_level.IsInCombatState())
			{
				return true;
			}

			if (b_isClonedUnit && i_duplicateLifeTime < 0)
			{
				return i_dieTime > 1;
			}

			if (GetWaitingForHeal())
			{
				return false;
			}

			return i_dieTime > GetCharacterData().GetDeathShowTimeMS();
		}

		public bool GetWaitingForHeal()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();
			return specialAbilityComponent != null && specialAbilityComponent.HealOnActivationPending();
		}

		public bool GetWaitingForDieDamage()
		{
			return GetCharacterData().GetDieDamageDelay() > i_dieTime;
		}

		public void Eject(LogicVector2 position)
		{
			if (!b_flying && !IsSiegeMachine())
			{
				if (position != null)
				{
					m_ejectPosition.Set(position.m_x, position.m_y);
				}
				else
				{
					m_ejectPosition.Set(0, 0);
				}

				b_ejected = true;
				GetHitpointComponent().ForceKill();
			}
		}

		public int GetEjectTime()
		{
			return b_ejected ? i_dieTime + 1 : 0;
		}

		public void ResourcesStolen(int damage, int hp)
		{
			if (damage >= 1 && hp >= 1 && i_value520 >= 1 && m_value528 != null && (damage >= hp || !b_value536))
			{
				int resourceCount = i_value520 * damage;

				if (resourceCount >= hp)
				{
					resourceCount = LogicMath.Min(resourceCount / hp, i_value520);

					m_level.GetBattleLog().IncreaseStolenResourceCount(m_value528, resourceCount, 0);

					if (m_listener != null)
					{
						m_listener.ResourcesCollected(m_value528, resourceCount, true);
					}

					LogicAvatar visitorAvatar = m_level.GetVisitorAvatar();

					visitorAvatar.CommodityCountChangeHelper(0, m_value528, resourceCount);
					i_value520 -= resourceCount;

					if (visitorAvatar.IsClientAvatar() && !m_level.GetHomeOwnerAvatar().IsNpcAvatar())
					{
						LogicClanProgressEventUtil.ResourcesCollected(m_level, (LogicClientAvatar)visitorAvatar, m_value528, resourceCount, 2, null);
					}
				}
			}
		}

		public bool HealOnAbilityActivation()
		{
			LogicHitpointComponent hitpointComponent = GetHitpointComponent();

			if (hitpointComponent != null)
			{
				int heal = 0;

				for (int i = 0; i < m_value480.Size(); i++)
				{
					heal += m_value480[i].GetHealOnActivation(m_value496[i]);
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
			if (IsHero())
			{
				LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

				if (specialAbilityComponent != null)
				{
					LogicSpecialAbility specialAbility = specialAbilityComponent.GetSpecialAbilitiesWithHigherCooldownRemaining() ??
														 specialAbilityComponent.GetSpecialAbilitiesWithHigherCooldown();

					if (specialAbility != null)
					{
						LogicCombatComponent combatComponent = GetCombatComponent();

						if (specialAbilityComponent.HasOverrideUnused(36) && (combatComponent == null || combatComponent.GetTarget(0) == null) && i_value284 < 128)
						{
							return false;
						}

						int cooldown = specialAbility.GetData().GetActivationCooldown(specialAbility.GetLevel());

						if (specialAbilityComponent.CanBeActivatedByPlayer() &&
							(specialAbility.GetValue228() == 0 || cooldown - specialAbility.GetValue192() + specialAbility.GetValue212() < 67))
						{
							UpdateExtraPower(60 * cooldown / 4000);
							specialAbilityComponent.PlayerActiveInput();
							ResetHeroAbilityExtraPower();
							HealOnAbilityActivation();
							m_listener?.OnAbilityTrigger();

							return true;
						}
					}
				}
			}

			return false;
		}

		public void UpdateExtraPower(int interval)
		{
			if (IsHero())
			{
				int maxLevel = ((LogicHeroData)m_data).GetAbilityExtraPowerMaxLevel(i_upgradeLevel);

				if (maxLevel != 0)
				{
					// An integer division by zero is 0 on the client's CPU.
					i_value344 = LogicMath.Min(interval != 0 ? i_value364 / interval : 0, maxLevel);
				}
			}
		}

		public void ResetHeroAbilityExtraPower()
		{
			i_value344 = 0;
			i_value364 = 0;
		}

		public override int GetTargetedEffectOffset()
		{
			return IsHero() && b_flying ? LogicDataTables.GetGlobals().GetAirWardenTargetedEffectOffset() : GetCharacterData().GetTargetedEffectOffset();
		}

		public override int GetHitEffectOffset()
		{
			return IsHero() && b_flying ? -1414 * LogicDataTables.GetGlobals().GetAirWardenTargetedEffectOffset() / 1000 : GetCharacterData().GetHitEffectOffset();
		}

		public void DoAutoMergeForAttacker()
		{
			LogicCharacterData data = GetCharacterData();

			if (i_autoMergeTime >= 1 && data.GetAutoMergeGroupSize() >= 1)
			{
				LogicArrayList<LogicGameObject> characters = GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
				LogicCharacter mergeCharacter = null;

				int maxDistance = data.GetAutoMergeDistance() * data.GetAutoMergeDistance();

				for (int i = 0; i < characters.Size(); i++)
				{
					LogicCharacter character = (LogicCharacter)characters[i];

					if (character != this && character.GetData() == data && i_autoMergeSize == 0 && character.i_autoMergeSize < data.GetAutoMergeGroupSize() &&
						character.GetHitpointComponent().GetTeam() == GetHitpointComponent().GetTeam() && character.IsAlive() && character.i_autoMergeTime >= 1 &&
						m_position.GetDistanceSquared(character.GetPosition()) <= maxDistance)
					{
						mergeCharacter = character;
					}
				}

				if (mergeCharacter != null)
				{
					mergeCharacter.i_autoMergeSize += 1;
					mergeCharacter.GetCombatComponent(false).SetDamageBoostPercentage(90 * mergeCharacter.i_autoMergeSize);

					int hitpoints = data.GetHitpoints(i_upgradeLevel) * (1 + mergeCharacter.i_autoMergeSize);

					mergeCharacter.GetHitpointComponent().SetMaxHitpoints(hitpoints);
					mergeCharacter.GetHitpointComponent().SetHitpoints(hitpoints);

					GetGameObjectManager().RemoveGameObject(this);
				}
			}
		}

		public bool HasUnitAbility()
		{
			LogicCharacterData data = GetCharacterData();

			bool hasSpecialAbilities = data.GetUnitOfType() == 3 && data.HasSpecialAbilities(i_upgradeLevel);

			return hasSpecialAbilities || (uint)data.GetUnitOfType() <= 1 && data.GetSpecialAbilityType() != -1;
		}

		public void ActivateSpecialAbility(bool playerInput, bool placeCommand)
		{
			LogicCharacterData data = GetCharacterData();
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (HasUnitAbility() && data.GetSpecialAbilityLevel(i_upgradeLevel) >= 1 && i_abilityCooldown == 0 &&
				data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG)
			{
				GetCombatComponent().SetUntargettable(54000);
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
				i_value460 += damage;
			}
		}

		public void SetNoClipping(int time)
		{
			LogicCombatComponent combatComponent = GetCombatComponent();

			if (i_noClipping == 0 && combatComponent != null && combatComponent.GetTarget(0) != null)
			{
				if (!combatComponent.GetAttackFinished() && combatComponent.GetAttackCooldownOverride(0) < 1 || combatComponent.GetWaitIdleTime() > 0 ||
					combatComponent.GetTarget(0).IsWall())
				{
					combatComponent.ForceNewTarget(LogicDataTables.GetGlobals().GetForceNewTargetJumpMaxNoise(), false);
				}
			}

			i_noClipping = LogicMath.Max(i_noClipping, time);

			if (time >= 1)
			{
				GetMovementComponent().SetValue410(true);
			}
		}

		public LogicSpell CastSpell(LogicSpellData spellData, int upgLevel)
		{
			if (spellData == null)
			{
				Debugger.Warning("Trying to cast spell on character, but no spell was specified!");
				return null;
			}

			LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(spellData, m_level, m_villageType, m_stage);

			spell.SetUpgradeLevel(LogicMath.Clamp(upgLevel, 0, spellData.GetUpgradeLevelCount() - 1));
			spell.SetInitialPosition(GetX(), GetY());
			spell.SetDirection(GetDirection());
			spell.SetTeam(GetHitpointComponent().GetTeam());

			if (b_isClonedUnit)
			{
				spell.SetValue396(LogicMath.Max(i_duplicateLifeTime, 0));
			}

			GetGameObjectManager().AddGameObject(spell, -1);

			return spell;
		}

		public LogicSpell CastAura(LogicSpellData spellData, int upgLevel)
		{
			if (spellData == null)
			{
				Debugger.Warning("Trying to cast aura spell on character, but no aura spell was specified!");
				return null;
			}

			LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(spellData, m_level, m_villageType, m_stage);

			spell.SetUpgradeLevel(upgLevel);
			spell.SetInitialPosition(GetX(), GetY());
			spell.AllowDestruction(false);
			spell.SetTeam(GetHitpointComponent().GetTeam());
			spell.SetValue440(this);

			GetGameObjectManager().AddGameObject(spell, -1);
			m_value408.Add(spell);

			return spell;
		}

		public void RemoveAura(LogicSpell spell)
		{
			int idx = m_value408.IndexOf(spell);

			if (idx != -1)
			{
				GetGameObjectManager().RemoveGameObject(spell);
				m_value408.Remove(idx);
			}
		}

		public bool CarriesOverToNextStage()
		{
			LogicHitpointComponent hitpointComponent = GetHitpointComponent();

			return !b_isClonedUnit && GetCharacterData().GetCarryOverToNextStage() && hitpointComponent != null && hitpointComponent.GetHitpoints() >= 1 &&
				   hitpointComponent.GetTeam() == 0;
		}

		public void SetRecalled()
		{
			LogicMovementComponent movementComponent = GetMovementComponent();

			if (movementComponent != null)
			{
				movementComponent.Stop();
				movementComponent.GetMovementSystem().ClearPushBack();
			}

			LogicCombatComponent combatComponent = GetCombatComponent();

			combatComponent.StopAttackEffect();
			combatComponent.SetUntargettable(54000);
			combatComponent.SetTotalTargets(0);

			i_spawnDelay = 3600000;
			b_hasSpawnDelay = true;
			b_recalled = true;

			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (specialAbilityComponent != null)
			{
				specialAbilityComponent.SubTick();
			}
		}

		public void DeployRecalled(int spawnDelay)
		{
			LogicCharacterData data = GetCharacterData();
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			specialAbilityComponent?.HandleRecallActivationEffect(true);
			m_listener.OnRecallDeploy();

			int untargettableTime = 0;

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(51) || data.IsUnderground() ||
				data.GetSpecialAbilityType() == LogicCharacterData.SPECIAL_ABILITY_TYPE_PHOENIX_EGG)
			{
				untargettableTime = 3600000;
			}

			GetCombatComponent().SetValue836(0);
			GetCombatComponent().SetUntargettable(untargettableTime);

			SetSpawnDelay(spawnDelay);
			b_value394 = true;
			i_value396 = 0;
		}

		public void OnStageCompleted()
		{
			if (IsHero())
			{
				LogicTriggerHeroAbility.TryUseHeroAbility(this, m_level);
			}

			if (!b_recalled || b_value394)
			{
				if (CarriesOverToNextStage())
				{
					LogicMovementComponent movementComponent = GetMovementComponent();
					LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

					if (movementComponent != null && movementComponent.GetMovementSystem().GetValue136() <= 0 && specialAbilityComponent != null &&
						!specialAbilityComponent.AreAllSpecialAbilitiesInCooldown())
					{
						ActivateSpecialAbility(true, false);
						i_value396 = 1000;
					}
					else
					{
						i_value396 = 200 * (m_globalId % 4) + 200;
					}

					LogicCombatComponent combatComponent = GetCombatComponent();

					combatComponent.StopAttack();
					combatComponent.ClearTarget();
					combatComponent.SetWaitIdleTime(100000);
				}
				else if (IsAlive() && GetHitpointComponent().GetTeam() == 1)
				{
					GetHitpointComponent().ForceKill();
				}
			}
		}

		public bool IsWaitingToSpawnUnits()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();
			return specialAbilityComponent != null && specialAbilityComponent.IsWaitingToSpawnUnits();
		}

		public bool IsConsideredAttackingUnit()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			bool consideredAttackingUnit = false;

			if (IsSiegeMachine())
			{
				LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar());

				consideredAttackingUnit = trainerAvatar != null
					? trainerAvatar.GetFixedArmyHasAllianceTroops()
					: m_level.GetPlayerAvatar().GetAllianceCastleUsedCapacity() > 0;
			}

			if (GetCharacterData().IsConsideredAttackingUnit(i_upgradeLevel, false))
			{
				consideredAttackingUnit = true;
			}

			return consideredAttackingUnit || specialAbilityComponent != null && specialAbilityComponent.HasUnusedOrActiveAttackingAbility();
		}

		public bool GetWaitDieDamage()
		{
			return GetWaitingForDieDamage();
		}
	}
}