using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Avatar.Change;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Logic.Mode;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public sealed class LogicBuilding : LogicGameObject
	{
		private int i_gear;
		private int i_upgLevel;
		private int i_direction;
		private int i_selectedWallTime;
		private int i_dieTime;
		private int m_currentMiniLevel = -1;
		private int i_value512;
		private int i_value516;
		private int i_value416;
		private int i_value520;
		private int i_value524;
		private int i_value528;

		private bool b_value348;
		private bool b_value349;
		private bool m_value350 = true;
		private bool b_locked;
		private bool b_hidden;
		private bool b_hasAreaOfEffectSpell;
		private bool b_gearing;
		private int i_value400; // what the clan has paid for the next level of a Clan Capital building
		private int i_value404; // the Capital Gold that the attacker gets for this building
		private bool b_upgrading;
		internal bool m_upgradingMiniLevel;
		private bool b_mergeCompleted;
		private int i_mergeGameObjectId1;
		private int i_mergeGameObjectId2;
		private int i_gate; // one bit for each layout in which this wall of the Clan Capital is a gate
		private int i_gateDraft;
		private bool b_boostPause;
		private bool b_value351;
		private bool b_value352;
		private bool b_value353;

		private readonly int[] m_weaponMode = new int[LogicLevel.LAYOUT_COUNT];
		private readonly int[] m_draftWeaponMode = new int[LogicLevel.LAYOUT_COUNT];

		private LogicTimer m_constructionTimer;
		private LogicTimer m_boostCooldownTimer;
		private LogicTimer m_boostTimer;
		private LogicAttackerItemData m_shareHeroCombatData;
		private LogicSpell m_auraSpell; // 188
		private LogicSpell m_areaOfEffectSpell; // 160
		private LogicGameObjectFilter m_filter;
		private LogicUnitSlot m_reinforcement;

		public LogicBuilding(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
		{
			LogicBuildingData buildingData = GetBuildingData();

			b_locked = buildingData.IsLocked();
			b_value351 = true;

			if (buildingData.GetHitpoints(0) > 0)
			{
				LogicHitpointComponent hitpointComponent = new LogicHitpointComponent(this, buildingData.GetHitpoints(0), 1);
				hitpointComponent.SetMaxRegenerationTime(buildingData.GetRegenerationTime(0));
				AddComponent(hitpointComponent);
			}

			if (buildingData.GetPartsLayout() != null)
			{
				AddComponent(new LogicBuildingCustomizeComponent(this));
			}

			if (buildingData == LogicDataTables.GetCapitalHouse())
			{
				AddComponent(new LogicAllianceMemberHomeComponent(this));
			}

			LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(0);

			if (buildingData.IsHeroTavern())
			{
				AddComponent(new LogicHeroTavernComponent(this));
			}

			if (buildingData.GetHeroData() != null && buildingData.IsHeroBarrack())
			{
				LogicHeroBaseComponent heroBaseComponent = new LogicHeroBaseComponent(this, buildingData.GetHeroData());

				AddComponent(heroBaseComponent);

				if (buildingData.GetShareHeroCombatData())
				{
					attackerItemData = GetSharedHeroCombatData(0);
					heroBaseComponent.SetSharedHeroCombatData(true);
				}
			}

			if (buildingData.IsLaboratory() || buildingData.IsPetShop())
			{
				LogicUnitUpgradeComponent unitUpgradeComponent = new LogicUnitUpgradeComponent(this);
				unitUpgradeComponent.SetEnabled(false);
				AddComponent(unitUpgradeComponent);
			}

			if (buildingData.GetArmySlotType() != LogicArmySlotType.NONE)
			{
				LogicVillage2UnitComponent village2UnitComponent = new LogicVillage2UnitComponent(this);
				village2UnitComponent.SetEnabled(false);
				AddComponent(village2UnitComponent);
			}

			if (buildingData.GetUnitProduction(0) > 0)
			{
				LogicUnitProductionComponent unitProductionComponent = new LogicUnitProductionComponent(this);
				unitProductionComponent.SetEnabled(false);
				AddComponent(unitProductionComponent);
			}

			if (buildingData.HasCombatStorageCapacity(0))
			{
				if (buildingData.IsAllianceCastle())
				{
					AddComponent(new LogicBunkerComponent(this, 0));
				}
				else
				{
					AddComponent(new LogicUnitStorageComponent(this, 0));
				}
			}

			if (attackerItemData.GetDamage(0) > 0 ||
				attackerItemData.GetDamage2() > 0 ||
				buildingData.GetAreaOfEffectSpell() != null ||
				attackerItemData.GetShockwavePushStrength() > 0 ||
				attackerItemData.GetHitSpell() != null ||
				buildingData.GetSpellOnNearbyDamage() != null ||
				buildingData.IsSeasonalDefense())
			{
				LogicCombatComponent combatComponent = new LogicCombatComponent(this);

				combatComponent.SetData(attackerItemData, 100);
				combatComponent.SetEnabled(buildingData.IsSeasonalDefense());

				AddComponent(combatComponent);
			}

			if (buildingData.GetProduceResource() != null)
			{
				LogicResourceProductionComponent resourceProductionComponent = new LogicResourceProductionComponent(this, buildingData.GetProduceResource());
				resourceProductionComponent.SetEnabled(false);
				AddComponent(resourceProductionComponent);
			}

			if (buildingData.StoresResources())
			{
				if (buildingData.IsAllianceCastle())
				{
					AddComponent(new LogicWarResourceStorageComponent(this));
				}
				else
				{
					AddComponent(new LogicResourceStorageComponent(this));
				}
			}

			AddComponent(new LogicLayoutComponent(this));

			if (buildingData.IsSeasonalDefense())
			{
				AddComponent(new LogicSpecialAbilityComponent(this));
				AddComponent(new LogicSeasonalDefenseComponent(this));
			}

			InitHidden(buildingData);

			if (buildingData.GetAreaOfEffectSpell() != null && m_level.IsInCombatState())
			{
				b_hasAreaOfEffectSpell = true;

				if (m_filter == null)
				{
					m_filter = new LogicGameObjectFilter();
					m_filter.AddGameObjectType(LogicGameObjectType.CHARACTER);
					m_filter.PassEnemyOnly(this);
					m_filter.SetValue26(true);
				}
			}

			if (buildingData.GetSpellOnNearbyDamage() != null && m_level.IsInCombatState())
			{
				b_value352 = true;
				i_value416 = GetCombatComponentData().GetAttackSpeed();
			}

			RefreshWeapon(false);
		}

		/// <summary>A projectile that will pull its target is on its way.</summary>
		public void SetValue348(bool value)
		{
			b_value348 = value;
		}

		/// <summary>A projectile is pulling its target.</summary>
		public void SetValue349(bool value)
		{
			b_value349 = value;
		}

		public void SetValue350(bool value)
		{
			m_value350 = value;
		}

		/// <summary>The event resource that an attack can take from the building.</summary>
		public int GetValue512()
		{
			return i_value512;
		}

		/// <summary>What is left of GetValue512.</summary>
		public int GetValue516()
		{
			return i_value516;
		}

		public void SetValue516(int value)
		{
			i_value516 = value;
		}

		/// <summary>The direction in thousandths of a degree.</summary>
		public void SetDirection(int value)
		{
			i_direction = value;
		}

		public LogicBuildingData GetBuildingData()
		{
			return (LogicBuildingData)m_data;
		}

		/// <summary>Gives the building the weapon that it uses in the current layout, or else the one of its level.</summary>
		public void RefreshWeapon(bool refreshCombat)
		{
			LogicBuildingData buildingData = GetBuildingData();
			LogicWeaponData weaponData;
			int layoutId = m_level.GetLayoutIndex();

			if (m_weaponMode[layoutId] != 0)
			{
				weaponData = (LogicWeaponData)LogicDataTables.GetDataById(m_weaponMode[layoutId], LogicDataType.WEAPON);
			}
			else if (buildingData.GetDefaultWeaponMode() != null)
			{
				weaponData = buildingData.GetDefaultWeaponMode();
				m_weaponMode[layoutId] = weaponData.GetGlobalID();
				m_draftWeaponMode[layoutId] = weaponData.GetGlobalID();
			}
			else
			{
				weaponData = buildingData.GetWeaponData(i_upgLevel);

				if (weaponData == null)
				{
					RemoveComponent(LogicComponentType.WEAPON);
					return;
				}
			}

			if (weaponData == null)
			{
				RemoveComponent(LogicComponentType.WEAPON);
			}
			else if (GetWeaponComponent()?.GetWeaponData() != weaponData)
			{
				RemoveComponent(LogicComponentType.WEAPON);
				AddComponent(new LogicWeaponComponent(this, weaponData));
			}

			LogicCombatComponent combatComponent = GetCombatComponent(false);

			if (refreshCombat && combatComponent != null)
			{
				combatComponent.SetEnabled(!IsConstructing());

				LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(i_upgLevel);
				LogicHeroData heroData = GetHeroBaseComponent()?.GetHeroData();

				if (heroData != null && buildingData.GetShareHeroCombatData())
				{
					attackerItemData = GetSharedHeroCombatData(m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(heroData));
				}

				combatComponent.SetData(ApplyWeaponToCombatData(attackerItemData), 100);
			}
		}

		// LogicBuilding::getExportWeaponModeName (0x100AEC154).
		public string GetExportWeaponModeName(int layoutId, bool draftMode)
		{
			int mode = GetWeaponMode(layoutId, draftMode);
			LogicWeaponComponentData data = mode != 0
				? ((LogicWeaponData)LogicDataTables.GetDataById(mode)).GetComponentData(i_upgLevel)
				: GetWeaponComponent().GetWeaponComponentData();

			return data.GetExportName();
		}

		public int GetWeaponMode(int layoutId, bool draftMode)
		{
			return draftMode ? m_draftWeaponMode[layoutId] : m_weaponMode[layoutId];
		}

		public void SetWeaponMode(int index, int layoutId, bool draftMode)
		{
			if (index >= 0 && index <= i_upgLevel)
			{
				int id = GetBuildingData().GetUnlockedWeaponMode(index).GetGlobalID();

				if (draftMode)
				{
					m_draftWeaponMode[layoutId] = id;
				}
				else
				{
					m_weaponMode[layoutId] = id;
				}

				RefreshWeapon(true);
			}
		}

		public void SetWeaponModeWithID(int id, int layoutId, bool draftMode)
		{
			if (draftMode)
			{
				m_draftWeaponMode[layoutId] = id;
			}
			else
			{
				m_weaponMode[layoutId] = id;
			}

			RefreshWeapon(false);
		}

		/// <summary>The building does not shoot while its weapon is upgraded.</summary>
		public override void OnWeaponUpgradeStarted()
		{
			GetCombatComponent(false)?.SetEnabled(false);
		}

		public override void OnWeaponUpgradeFinished()
		{
			LogicCombatComponent combatComponent = GetCombatComponent(false);

			if (combatComponent != null)
			{
				LogicBuildingData buildingData = GetBuildingData();

				combatComponent.SetEnabled(!IsConstructing());

				LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(i_upgLevel);
				LogicHeroData heroData = GetHeroBaseComponent()?.GetHeroData();

				if (heroData != null && buildingData.GetShareHeroCombatData())
				{
					attackerItemData = GetSharedHeroCombatData(m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(heroData));
				}

				combatComponent.SetData(ApplyWeaponToCombatData(attackerItemData), 100);
			}
		}

		private void SaveWeaponModes(LogicJSONObject jsonObject, int[] weaponMode, bool draftMode)
		{
			for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
			{
				if (weaponMode[i] != 0 && !m_level.IsLayoutLocked(i))
				{
					jsonObject.Put(LogicWeaponComponent.GetModeVariableName(i, draftMode), new LogicJSONNumber(weaponMode[i]));
				}
			}
		}

		private void LoadWeaponModes(LogicJSONObject jsonObject)
		{
			LogicWeaponData defaultWeaponMode = GetBuildingData().GetDefaultWeaponMode();

			for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
			{
				int weaponMode = jsonObject.GetJSONNumber(LogicWeaponComponent.GetModeVariableName(i, false))?.GetIntValue() ?? 0;
				int draftWeaponMode = jsonObject.GetJSONNumber(LogicWeaponComponent.GetModeVariableName(i, true))?.GetIntValue() ?? 0;

				if (weaponMode != 0)
				{
					m_weaponMode[i] = weaponMode;
				}
				else if (m_weaponMode[i] == 0 && defaultWeaponMode != null)
				{
					m_weaponMode[i] = defaultWeaponMode.GetGlobalID();
				}

				if (draftWeaponMode != 0)
				{
					m_draftWeaponMode[i] = draftWeaponMode;
				}
				else if (m_draftWeaponMode[i] == 0 && defaultWeaponMode != null)
				{
					m_draftWeaponMode[i] = m_weaponMode[i];
				}
			}
		}

		public void InitHidden(LogicBuildingData data)
		{
			if (data.IsHidden())
			{
				if (m_level.IsInCombatState() || m_level.IsCapitalScout())
				{
					b_hidden = true;

					if (m_filter == null)
					{
						m_filter = new LogicGameObjectFilter();
						m_filter.AddGameObjectType(LogicGameObjectType.CHARACTER);
						m_filter.PassEnemyOnly(this);
						m_filter.SetValue26(true);
					}
				}
			}
		}

		public LogicUnitProductionComponent GetUnitProductionComponent()
		{
			return (LogicUnitProductionComponent)GetComponent(LogicComponentType.UNIT_PRODUCTION);
		}

		public LogicUnitStorageComponent GetUnitStorageComponent()
		{
			return (LogicUnitStorageComponent)GetComponent(LogicComponentType.UNIT_STORAGE);
		}

		public LogicResourceStorageComponent GetResourceStorageComponentComponent()
		{
			return (LogicResourceStorageComponent)GetComponent(LogicComponentType.RESOURCE_STORAGE);
		}

		public LogicHeroTavernComponent GetHeroTavernComponent()
		{
			return (LogicHeroTavernComponent)GetComponent(LogicComponentType.HERO_TAVERN);
		}

		public LogicUnitUpgradeComponent GetUnitUpgradeComponent()
		{
			return (LogicUnitUpgradeComponent)GetComponent(LogicComponentType.UNIT_UPGRADE);
		}

		public LogicWarResourceStorageComponent GetWarResourceStorageComponent()
		{
			return (LogicWarResourceStorageComponent)GetComponent(LogicComponentType.WAR_RESOURCE_STORAGE);
		}

		public LogicVillage2UnitComponent GetVillage2UnitComponent(bool enabledOnly)
		{
			return (LogicVillage2UnitComponent)GetComponent(LogicComponentType.VILLAGE2_UNIT, enabledOnly);
		}

		public LogicVillage2UnitComponent GetVillage2UnitComponent()
		{
			return (LogicVillage2UnitComponent)GetComponent(LogicComponentType.VILLAGE2_UNIT);
		}

		public LogicTimer GetConstructionTimer()
		{
			return m_constructionTimer;
		}

		public int GetRemainingConstructionTime()
		{
			if (m_constructionTimer != null)
			{
				return m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());
			}

			return 0;
		}

		public int GetRemainingConstructionTimeMS()
		{
			if (m_constructionTimer != null)
			{
				return m_constructionTimer.GetRemainingMS(m_level.GetLogicTime());
			}

			return 0;
		}

		public int GetRemainingBoostCooldownTime()
		{
			if (m_boostCooldownTimer != null)
			{
				return m_boostCooldownTimer.GetRemainingSeconds(m_level.GetLogicTime());
			}

			return 0;
		}

		public int GetGearLevel()
		{
			return i_gear;
		}

		public void SetGearLevel(int value)
		{
			i_gear = value;
		}

		public LogicAttackerItemData GetAttackerItemData()
		{
			return GetBuildingData().GetAttackerItemData(i_upgLevel);
		}

		public override int GetRemainingBoostTime()
		{
			if (m_boostTimer != null)
			{
				return m_boostTimer.GetRemainingSeconds(m_level.GetLogicTime());
			}

			return 0;
		}

		public override int GetMaxFastForwardTime()
		{
			if (m_constructionTimer != null && !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
			{
				return LogicMath.Max(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()), 1);
			}

			LogicUnitProductionComponent unitProductionComponent = GetUnitProductionComponent();
			int boostTime = b_boostPause ? 0 : GetRemainingBoostTime();

			if (unitProductionComponent != null && unitProductionComponent.GetCurrentlyTrainedUnit() != null)
			{
				if (unitProductionComponent.IsWaitingForSpace())
				{
					return -1;
				}

				int remainingSecs = unitProductionComponent.GetRemainingSeconds();

				if (boostTime >= 1)
				{
					return LogicMath.Min(LogicMath.Max(remainingSecs / GetBoostMultiplier(), 1), boostTime);
				}

				return LogicMath.Max(remainingSecs, 1);
			}

			if (GetBuildingData().IsClockTower() && boostTime >= 1)
			{
				return boostTime;
			}

			return -1;
		}

		public int GetMaxBoostTime()
		{
			if (GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
			{
				return LogicDataTables.GetGlobals().GetResourceProductionBoostSecs();
			}

			if (GetComponent(LogicComponentType.UNIT_PRODUCTION) != null)
			{
				if (GetUnitProductionComponent().GetProductionType() == 0)
				{
					return LogicDataTables.GetGlobals().GetBarracksBoostSecs();
				}

				return LogicDataTables.GetGlobals().GetSpellFactoryBoostSecs();
			}

			if (GetComponent(LogicComponentType.HERO_BASE) != null)
			{
				LogicHeroBaseComponent heroBaseComponent = (LogicHeroBaseComponent)GetComponent(LogicComponentType.HERO_BASE);

				if (!heroBaseComponent.IsUpgrading() || m_level.CanHeroBeUsedWhileUpgrading(heroBaseComponent.GetHeroData()))
				{
					return LogicDataTables.GetGlobals().GetHeroRestBoostSecs();
				}
			}

			if (GetBuildingData().IsClockTower())
			{
				return LogicDataTables.GetGlobals().GetClockTowerBoostSecs(i_upgLevel);
			}

			if (GetBuildingData().IsWorkerBuilding())
			{
				return LogicDataTables.GetGlobals().GetBuildersBoosterSecs();
			}

			if (GetBuildingData().IsLaboratory())
			{
				return LogicDataTables.GetGlobals().GetLaboratoryBoosterSecs();
			}

			if (GetBuildingData().IsPetShop())
			{
				return LogicDataTables.GetGlobals().GetPetShopBoosterSecs();
			}

			if (GetBuildingData().IsHeroTavern())
			{
				return LogicDataTables.GetGlobals().GetHeroRestBoostSecs();
			}

			return 0;
		}

		/// <summary>What the building makes now. v17.360.13 LogicBuilding::getResourcePer100Hours (0x100AE4218), whose other types are for the upgrade screen.</summary>
		public int GetResourcePer100Hours()
		{
			LogicBuildingData buildingData = GetBuildingData();
			int resourcePer100Hours = buildingData.GetResourcePer100Hours(i_upgLevel);

			if (m_currentMiniLevel >= 0 && buildingData.GetMiniLevelData() != null)
			{
				resourcePer100Hours += buildingData.GetMiniLevelData().GetResourcePer100Hours(m_currentMiniLevel);
			}

			return LogicResourceFestEventUtil.ApplyResourceFestBonus(this, resourcePer100Hours);
		}

		/// <summary>What the building holds now before it stops. v17.360.13 LogicBuilding::getResourceMax (0x100AE4308).</summary>
		public int GetResourceMax()
		{
			LogicBuildingData buildingData = GetBuildingData();
			int resourceMax = buildingData.GetResourceMax(i_upgLevel);

			if (m_currentMiniLevel >= 0 && buildingData.GetMiniLevelData() != null)
			{
				resourceMax += buildingData.GetMiniLevelData().GetResourceMax(m_currentMiniLevel);
			}

			return LogicResourceFestEventUtil.ApplyResourceFestBonus(this, resourceMax);
		}

		public override void DeathEvent()
		{
			base.DeathEvent();

			LogicBuildingData data = GetBuildingData();
			LogicAvatar visitorAvatar = m_level.GetVisitorAvatar();

			if (IsCapitalObject() && i_value404 >= 1 && (m_level.GetMatchType() == 12 || m_level.GetMatchType() == 13))
			{
				LogicResourceData capitalResourceData = LogicDataTables.GetCapitalResourceData();

				m_level.GetBattleLog().IncreaseStolenResourceCount(capitalResourceData, i_value404, 0);
				m_listener?.ResourcesCollected(capitalResourceData, i_value404, true);

				if (visitorAvatar.IsClientAvatar())
				{
					int freeSpace = visitorAvatar.GetUnusedResourceCap(capitalResourceData);

					if (freeSpace >= 1)
					{
						((LogicClientAvatar)visitorAvatar).AddCapitalResource(LogicMath.Min(freeSpace, i_value404));
					}
				}

				LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

				if (homeOwnerAvatar != null && homeOwnerAvatar.IsNpcAvatar())
				{
					visitorAvatar.CommodityCountChangeHelper(1, ((LogicNpcAvatar)homeOwnerAvatar).GetNpcData(), i_value404);
				}
			}

			m_level.GetBattleLog().IncrementDestroyedBuildingCount(this, i_upgLevel);
			GetTileMap().OnGameObjectDestroyed(this);

			if (LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar()) == null)
			{
				int destructionXP = data.GetDestructionXP(i_upgLevel);

				visitorAvatar.XpGainHelper(destructionXP);
				m_listener?.XpGained(destructionXP);
			}

			SpawnUnitsFromBuilding(m_level.GetCalendar().GetSpawnUnitFromBuildingConf(this));

			LogicCombatComponent combatComponent = GetCombatComponent();
			LogicCombatItemData reinforcementData = m_reinforcement != null ? (LogicCombatItemData)m_reinforcement.GetData() : null;

			bool spellReinforcement = reinforcementData != null && reinforcementData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL;
			int troopCount = i_value528;
			int shieldTime = 0;

			if (combatComponent != null && combatComponent.UsesAmmo() && combatComponent.GetSpawnOnAttack() &&
				combatComponent.GetAttackerItemData().GetSummonTroopCount() >= 1)
			{
				troopCount += combatComponent.GetAttackerItemData().GetSummonTroopCount() *
							  (combatComponent.GetAmmoCount() - combatComponent.GetAttackerItemData().GetAmmoCount());
				shieldTime = 500;
			}

			if (troopCount > 0 || reinforcementData != null && !spellReinforcement && !data.GetDefenceTroopDynamic())
			{
				if (reinforcementData != null && !spellReinforcement)
				{
					SpawnUnitsFromBuilding(new LogicSpawnUnitFromBuildingConf(data, (LogicCharacterData)reinforcementData, m_reinforcement.GetCount(),
																				   m_reinforcement.GetLevel(), shieldTime, false, 0));
				}
				else
				{
					SpawnUnitsFromBuilding(new LogicSpawnUnitFromBuildingConf(data, data.GetSecondaryTroop(), troopCount, data.GetSecondaryTroopLvl(i_upgLevel) - 1,
																				   shieldTime, false, 0));
				}
			}

			if (i_value520 == 1)
			{
				visitorAvatar.SetVariableById(145, visitorAvatar.GetVariableById(145) + 1);
				visitorAvatar.SetVariableById(150, visitorAvatar.GetVariableById(150) + 1);
			}

			if (spellReinforcement)
			{
				LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(reinforcementData, m_level, m_villageType, m_stage);

				spell.SetUpgradeLevel(LogicMath.Clamp(m_reinforcement.GetLevel(), 0, reinforcementData.GetUpgradeLevelCount() - 1));
				spell.SetInitialPosition(GetMidX(), GetMidY());
				spell.SetDirection(i_direction / 1000);
				spell.SetTeam(0);

				GetGameObjectManager().AddGameObject(spell, -1);
			}

			m_listener?.RefreshState();
		}

		/// <summary>The index of the last finished mini level, or -1.</summary>
		public int GetMiniLevel()
		{
			return m_currentMiniLevel;
		}

		public void SetMiniLevel(int level)
		{
			m_currentMiniLevel = level;
		}

		public int GetValue404()
		{
			return i_value404;
		}

		public void SetValue404(int count)
		{
			i_value404 = count;
		}

		public bool IsConstructing()
		{
			return m_constructionTimer != null || i_value400 > 0;
		}

		public bool IsUpgrading()
		{
			return IsConstructing() && (b_upgrading || m_upgradingMiniLevel);
		}

		public bool IsGearing()
		{
			return m_constructionTimer != null && b_gearing;
		}

		public bool IsUpgradingAnything()
		{
			LogicWeaponComponent weaponComponent = GetWeaponComponent();

			return IsUpgrading() || weaponComponent != null && weaponComponent.IsUpgrading();
		}

		public bool IsLocked()
		{
			return b_locked;
		}

		public void SetLocked(bool locked)
		{
			b_locked = locked;
		}

		public void Lock()
		{
			b_locked = true;
			SetUpgradeLevel(0);
		}

		public override bool IsBuilding()
		{
			return true;
		}

		public override bool IsBoostPaused()
		{
			return b_boostPause;
		}

		public void SetBoostPause(bool state)
		{
			b_boostPause = state;
		}

		public int GetUpgradeLevel()
		{
			return i_upgLevel;
		}

		public override bool IsWall()
		{
			return GetBuildingData().IsWall();
		}

		public override bool IsPassable()
		{
			if (!LogicDataTables.GetGlobals().RemoveUntriggeredTesla() || !GetBuildingData().IsHidden())
			{
				int state = m_level.GetState();

				if (state != 1 && state != 4)
				{
					LogicHitpointComponent hitpointComponent = GetHitpointComponent();

					if (hitpointComponent != null && hitpointComponent.GetHitpoints() <= 0)
					{
						return true;
					}
				}

				return false;
			}

			return true;
		}

		public bool IsConnectedWall()
		{
			if (IsWall())
			{
				int connectedCount = 0;
				int tileX = GetTileX();
				int tileY = GetTileY();

				for (int i = -1; i < 2; i++)
				{
					for (int j = -1; j < 2; j++)
					{
						if ((i | j) != 0)
						{
							LogicTile tile = GetTileMap().GetTile(tileX + i, tileY + j);

							if (tile != null)
							{
								if (tile.IsFullyNotPassable())
								{
									connectedCount += 1;
								}
								else
								{
									for (int k = 0; k < tile.GetGameObjectCount(); k++)
									{
										if (tile.GetGameObject(k).IsWall())
										{
											connectedCount += 1;
										}
									}
								}
							}
						}
					}
				}

				return connectedCount >= 2 && connectedCount <= 7;
			}

			return false;
		}

		public override int GetWidthInTiles()
		{
			return GetBuildingData().GetWidth();
		}

		public override int GetHeightInTiles()
		{
			return GetBuildingData().GetHeight();
		}

		public override int PassableSubtilesAtEdge()
		{
			if (!IsWall())
			{
				return LogicMath.Max(1, GetBuildingData().GetWidth() - GetBuildingData().GetBuildingW());
			}

			return 0;
		}

		public override int PathFinderCost()
		{
			if (IsWall() && IsAlive())
			{
				LogicHitpointComponent hitpointComponent = GetHitpointComponent();

				if (hitpointComponent != null)
				{
					if (GetSpellTimer() <= 0)
					{
						int hp = hitpointComponent.GetHitpoints() / 100;
						int maxHp = hitpointComponent.GetMaxHitpoints() / 100;
						int wallCostBase = LogicDataTables.GetGlobals().GetWallCostBase();
						int hpMultiplier = 4000 - wallCostBase;

						if (i_selectedWallTime > 0)
						{
							hpMultiplier = (3 * hpMultiplier) >> 2;
						}

						return wallCostBase + Rand(0) % 256 + hp * hpMultiplier / maxHp;
					}

					return 100;
				}
			}

			return 0;
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_areaOfEffectSpell != null)
			{
				m_areaOfEffectSpell.SetValue324(true);
				m_areaOfEffectSpell = null;
			}

			m_shareHeroCombatData = null;
			m_auraSpell = null;
			m_reinforcement = null;

			if (m_filter != null)
			{
				m_filter.Destruct();
				m_filter = null;
			}

			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			if (m_boostCooldownTimer != null)
			{
				m_boostCooldownTimer.Destruct();
				m_boostCooldownTimer = null;
			}

			if (m_boostTimer != null)
			{
				m_boostTimer.Destruct();
				m_boostTimer = null;
			}
		}

		public override void Tick()
		{
			base.Tick();

			if (i_selectedWallTime > 0)
			{
				i_selectedWallTime = LogicMath.Max(i_selectedWallTime - 64, 0);

				if (i_selectedWallTime == 0)
				{
					RefreshPassable();
				}
			}

			if (m_constructionTimer != null)
			{
				LogicGamePlayUtil.ApplyClockTowerBoostToTimer(m_constructionTimer, m_level, m_villageType);
				LogicGamePlayUtil.ApplyBuilderBoostToTimer(m_constructionTimer, m_level, m_villageType);
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(m_constructionTimer, m_level, m_globalId, m_villageType, -1);

				if (m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()) <= 0)
				{
					FinishConstruction(false, true);
				}
			}

			if (m_boostTimer != null)
			{
				if (m_boostTimer.GetRemainingSeconds(m_level.GetLogicTime()) <= 0)
				{
					m_boostTimer.Destruct();
					m_boostTimer = null;

					if (m_listener != null)
					{
						m_listener.RefreshState();
					}
				}
			}

			LogicHitpointComponent hitpointComponent = GetHitpointComponent();

			if (hitpointComponent != null)
			{
				if (m_level.GetState() == 1)
				{
					hitpointComponent.EnableRegeneration(true);
				}
				else if (m_level.GetState() == 4 && !m_level.IsCapitalScout() && hitpointComponent.GetHitpoints() < hitpointComponent.GetMaxHitpoints())
				{
					hitpointComponent.SetHitpoints(hitpointComponent.GetMaxHitpoints());
					m_listener?.RefreshState();
				}
			}

			if (m_level.IsInCombatState())
			{
				if (b_hidden)
				{
					UpdateHidden();
				}

				if (b_hasAreaOfEffectSpell)
				{
					UpdateAoe();
				}

				if (b_value352)
				{
					UpdateSpellOnNearbyDamage();
				}

				LogicBuildingData data = GetBuildingData();

				if (IsAlive())
				{
					if (data.GetSpawnTimer() >= 1 && i_value528 >= 1)
					{
						int unitTypes = LogicBunkerComponent.HasUnitsInsideRadius(7680, GetMidX(), GetMidY(),
																				  m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER));
						int troopLevel = data.GetSecondaryTroopLvl(i_upgLevel) - 1;

						LogicAttackerItemData troopAttackerItemData = data.GetSecondaryTroop().GetAttackerItemData(troopLevel);

						if (troopAttackerItemData.GetTrackAirTargets(false) && (unitTypes & 2) != 0 ||
							troopAttackerItemData.GetTrackGroundTargets(false) && (unitTypes & 1) != 0)
						{
							i_value524 += ScaleValueWithFreeze(64);

							if (i_value524 > data.GetSpawnTimer())
							{
								LogicCombatComponent combatComponent = GetCombatComponent();

								int troopCount = LogicMath.Min(i_value528,
															   combatComponent != null ? LogicMath.Max(combatComponent.GetAttackerItemData().GetSummonTroopCount(), 1) : 1);

								i_value524 = 0;
								i_value528 -= troopCount;
								SpawnUnitsFromBuilding(new LogicSpawnUnitFromBuildingConf(data, data.GetSecondaryTroop(), troopCount, troopLevel, 1000, false, 0));
							}
						}
					}
				}
				else
				{
					LogicWeaponComponent weaponComponent = GetWeaponComponent();
					LogicWeaponComponentData weaponComponentData = weaponComponent?.GetWeaponComponentData();

					bool functional = !IsConstructing() && (weaponComponent == null || !weaponComponent.IsUpgrading());
					int prevDieTime = i_dieTime;

					if (prevDieTime == 0 && hitpointComponent != null && functional && weaponComponentData != null && weaponComponentData.GetAttackCenterOnDeath())
					{
						GetCombatComponent()?.ForceHitSelf();
					}

					i_dieTime += 64;

					if (hitpointComponent != null && functional)
					{
						int dieDamageDelay = weaponComponentData != null ? weaponComponentData.GetDieDamageDelay() : data.GetDieDamageDelay();

						if (dieDamageDelay >= prevDieTime && dieDamageDelay < i_dieTime)
						{
							int dieDamage = weaponComponentData != null ? weaponComponentData.GetDieDamage() : data.GetDieDamage(i_upgLevel);
							int dieDamageRadius = weaponComponentData != null ? weaponComponentData.GetDieDamageRadius() : data.GetDieDamageRadius();

							if (dieDamage >= 1 && dieDamageRadius >= 1)
							{
								LogicAttackerItemData attackerItemData = GetCombatComponent()?.GetAttackerItemData();

								int targetType = 2;

								if (attackerItemData != null)
								{
									if (!attackerItemData.GetTrackAirTargets(false))
									{
										targetType = 1;
									}
									else if (!attackerItemData.GetTrackGroundTargets(false))
									{
										targetType = 0;
									}
								}

								m_level.AreaDamage(0, GetMidX(), GetMidY(), dieDamageRadius, dieDamage, null, 0, null, hitpointComponent.GetTeam(), null, targetType,
														0, 0, 0, 0, false, 100, 0, this, 100, 0, 0, 0, false);

								// LogicBuilding::tick (0x100AE5954) takes the effect from the same source as the damage.
								m_listener?.PlayEffect(weaponComponentData != null ? weaponComponentData.GetDieDamageEffect() : data.GetDieDamageEffect(i_upgLevel));

								if (weaponComponentData != null && weaponComponentData.GetDieDamageSpell() != null)
								{
									LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(weaponComponentData.GetDieDamageSpell(), m_level, m_villageType,
																											m_stage);

									spell.SetUpgradeLevel(weaponComponent.GetWeaponLevel());
									spell.SetInitialPosition(GetMidX(), GetMidY());
									spell.SetTeam(hitpointComponent.GetTeam());

									GetGameObjectManager().AddGameObject(spell, -1);
								}
							}
						}
					}
				}

				UpdateAura();
			}
		}

		public override void SubTick()
		{
			LogicCombatComponent combatComponent = GetCombatComponent();

			combatComponent?.SubTick();
			GetSpecialAbilityComponent()?.SubTick();

			if (combatComponent != null && m_value350)
			{
				if (combatComponent.GetTarget(0) != null)
				{
					b_value351 = true;

					int angleToTarget = GetAngleToTarget();

					if (angleToTarget > 0)
					{
						i_direction += 16 * GetTurnSpeed();
					}
					else if (angleToTarget < 0)
					{
						i_direction -= 16 * GetTurnSpeed();
					}

					if (angleToTarget * GetAngleToTarget() < 0)
					{
						i_direction = 1000 * (GetDirection() + GetAngleToTarget());
					}

					if (i_direction >= 360000)
					{
						i_direction -= 360000;
					}
					else if (i_direction < 0)
					{
						i_direction += 360000;
					}

					int targetingConeAngle = combatComponent.GetAttackerItemData().GetTargetingConeAngle();

					if (targetingConeAngle > 0)
					{
						int aimAngle = 1000 * combatComponent.GetAimAngle(m_level.GetActiveLayout(m_villageType), false);
						int aimOffset = i_direction - aimAngle;

						if (aimOffset >= 180000)
						{
							aimOffset -= 360000;
						}
						else if (aimOffset < -180000)
						{
							aimOffset += 360000;
						}

						i_direction = aimAngle + LogicMath.Clamp(aimOffset, -500 * targetingConeAngle, 500 * targetingConeAngle);

						if (i_direction >= 360000)
						{
							i_direction -= 360000;
						}
						else if (i_direction < 0)
						{
							i_direction += 360000;
						}
					}
				}
				else if (!b_value351 && combatComponent.GetWakeUpTime() == 0)
				{
					LogicBuilding townHall = GetGameObjectManager().GetTownHall(m_stage);

					int angle = townHall != null
						? 1000 * LogicMath.GetAngle(GetMidX() - townHall.GetMidX(), GetMidY() - townHall.GetMidY()) - i_direction
						: 0;

					if (angle == 0)
					{
						b_value351 = true;
					}
					else
					{
						if (angle > 180000)
						{
							angle -= 360000;
						}
						else if (angle < -179999)
						{
							angle += 360000;
						}

						int turnAngle = LogicMath.Min(LogicMath.Abs(angle), 16 * GetTurnSpeed());

						i_direction += angle > 0 ? turnAngle : -turnAngle;

						if (i_direction >= 360000)
						{
							i_direction -= 360000;
						}
						else if (i_direction < 0)
						{
							i_direction += 360000;
						}
					}
				}
			}

			if (m_boostCooldownTimer != null && b_boostPause)
			{
				m_boostCooldownTimer.StartTimer(m_boostTimer.GetRemainingSeconds(m_level.GetLogicTime()), m_level.GetLogicTime(), false, -1);
			}
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			if (i_upgLevel != 0 || m_constructionTimer == null || IsUpgrading())
			{
				jsonObject.Put("lvl", new LogicJSONNumber(i_upgLevel));
			}
			else
			{
				jsonObject.Put("lvl", new LogicJSONNumber(-1));
			}

			if (b_gearing)
			{
				jsonObject.Put("gearing", new LogicJSONBoolean(true));
			}

			if (b_mergeCompleted)
			{
				jsonObject.Put("mergeCompleted", new LogicJSONBoolean(true));
			}

			if (m_constructionTimer != null)
			{
				jsonObject.Put("const_t", new LogicJSONNumber(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime())));

				if (m_constructionTimer.GetEndTimestamp() != -1)
				{
					jsonObject.Put("const_t_end", new LogicJSONNumber(m_constructionTimer.GetEndTimestamp()));
				}

				if (m_constructionTimer.GetFastForward() > 0)
				{
					jsonObject.Put("con_ff", new LogicJSONNumber(m_constructionTimer.GetFastForward()));
				}
			}

			if (i_value400 >= 1)
			{
				jsonObject.Put("ccc", new LogicJSONNumber(i_value400));
			}

			if (b_locked)
			{
				jsonObject.Put("locked", new LogicJSONBoolean(true));
			}

			SaveWeaponModes(jsonObject, m_weaponMode, false);
			SaveWeaponModes(jsonObject, m_draftWeaponMode, true);

			if (m_boostTimer != null)
			{
				jsonObject.Put("boost_t", new LogicJSONNumber(m_boostTimer.GetRemainingSeconds(m_level.GetLogicTime())));
			}

			if (b_boostPause)
			{
				jsonObject.Put("boost_pause", new LogicJSONBoolean(true));
			}

			if (GetRemainingBoostCooldownTime() > 0)
			{
				jsonObject.Put("bcd", new LogicJSONNumber(GetRemainingBoostCooldownTime()));
			}

			if (i_gear > 0)
			{
				jsonObject.Put("gear", new LogicJSONNumber(i_gear));
			}

			if (IsWall() && m_level.GetValue1296() != null && GetLayoutComponent() != null)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					if (IsGate(i, false))
					{
						jsonObject.Put(LogicLayoutComponent.GetGateVariableName(i, false), new LogicJSONBoolean(true));
					}

					if (IsGate(i, true))
					{
						jsonObject.Put(LogicLayoutComponent.GetGateVariableName(i, true), new LogicJSONBoolean(true));
					}
				}
			}

			SaveReinforcement(jsonObject);

			if (m_currentMiniLevel >= 0)
			{
				jsonObject.Put("minilvl", new LogicJSONNumber(m_currentMiniLevel));
			}

			if (m_upgradingMiniLevel)
			{
				jsonObject.Put("upgmini", new LogicJSONBoolean(true));
			}

			base.Save(jsonObject, villageType);
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			if (i_upgLevel != 0 || m_constructionTimer == null || IsUpgrading())
			{
				jsonObject.Put("lvl", new LogicJSONNumber(i_upgLevel));
			}
			else
			{
				jsonObject.Put("lvl", new LogicJSONNumber(-1));
			}

			if (b_gearing)
			{
				jsonObject.Put("gearing", new LogicJSONBoolean(true));
			}

			if (m_constructionTimer != null)
			{
				jsonObject.Put("const_t", new LogicJSONNumber(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime())));
			}

			if (i_value400 >= 1)
			{
				jsonObject.Put("ccc", new LogicJSONNumber(i_value400));
			}

			if (b_locked)
			{
				jsonObject.Put("locked", new LogicJSONBoolean(true));
			}

			if (i_gear > 0)
			{
				jsonObject.Put("gear", new LogicJSONNumber(i_gear));
			}

			if (IsWall() && m_level.GetValue1296() != null && IsGate(layoutId, false))
			{
				jsonObject.Put(LogicLayoutComponent.GetGateVariableName(0, false), new LogicJSONBoolean(true));
			}

			SaveReinforcement(jsonObject);

			if (m_currentMiniLevel >= 0)
			{
				jsonObject.Put("minilvl", new LogicJSONNumber(m_currentMiniLevel));
			}

			if (saveState && GetBuildingData().IsHidden() && m_level.GetState() == 2)
			{
				jsonObject.Put("hidden", new LogicJSONBoolean(b_hidden));
			}

			if (m_weaponMode[layoutId] != 0)
			{
				jsonObject.Put(LogicWeaponComponent.GetModeVariableName(0, false), new LogicJSONNumber(m_weaponMode[layoutId]));
			}

			base.SaveToSnapshot(jsonObject, layoutId, saveState);
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LoadUpgradeLevel(jsonObject);

			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			i_value400 = 0;
			b_upgrading = false;
			b_gearing = false;
			m_upgradingMiniLevel = false;
			b_mergeCompleted = false;

			if (IsCapitalObject())
			{
				i_value400 = LogicJSONHelper.GetInt(jsonObject, "ccc", 0);
				b_upgrading = i_upgLevel >= 0 && i_value400 > 0;
			}
			else
			{
				LoadConstruction(jsonObject);
			}

			LogicJSONNumber boostTimeObject = jsonObject.GetJSONNumber("boost_t");

			if (m_boostTimer != null)
			{
				m_boostTimer.Destruct();
				m_boostTimer = null;
			}

			if (boostTimeObject != null)
			{
				m_boostTimer = new LogicTimer();
				m_boostTimer.StartTimer(boostTimeObject.GetIntValue(), m_level.GetLogicTime(), false, -1);
			}

			LogicJSONNumber boostCooldownObject = jsonObject.GetJSONNumber("bcd");

			if (boostCooldownObject != null)
			{
				m_boostCooldownTimer = new LogicTimer();
				m_boostCooldownTimer.StartTimer(boostCooldownObject.GetIntValue(), m_level.GetLogicTime(), false, -1);
			}

			LogicJSONBoolean boostPauseObject = jsonObject.GetJSONBoolean("boost_pause");

			if (boostPauseObject != null)
			{
				b_boostPause = boostPauseObject.IsTrue();
			}

			if (m_boostTimer == null)
			{
				if (LogicDataTables.GetGlobals().StopBoostPauseWhenBoostTimeZeroOnLoad())
				{
					b_boostPause = false;
				}
			}

			if (IsWall() && m_level.GetValue1296() != null && GetLayoutComponent() != null)
			{
				for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
				{
					if (LogicJSONHelper.GetBool(jsonObject, LogicLayoutComponent.GetGateVariableName(i, false)))
					{
						SetGate(i, false, true);
					}

					if (LogicJSONHelper.GetBool(jsonObject, LogicLayoutComponent.GetGateVariableName(i, true)))
					{
						SetGate(i, true, true);
					}
				}
			}

			if (LogicDataTables.GetGlobals().FixMergeOldBarrackBoostPausing())
			{
				if (GetBuildingData().GetUnitProduction(0) > 0)
				{
					if (m_boostTimer != null)
					{
						m_boostTimer.Destruct();
						m_boostTimer = null;

						if (m_boostCooldownTimer != null)
						{
							m_boostCooldownTimer.Destruct();
							m_boostCooldownTimer = null;
						}
					}
				}
			}

			SetUpgradeLevel(LogicMath.Clamp(i_upgLevel, 0, GetBuildingData().GetUpgradeLevelCount() - 1));
			base.Load(jsonObject);
		}

		private void LoadConstruction(LogicJSONObject jsonObject)
		{
			b_mergeCompleted = jsonObject.GetJSONBoolean("mergeCompleted")?.IsTrue() ?? false;

			LogicJSONBoolean gearingObject = jsonObject.GetJSONBoolean("gearing");

			if (gearingObject != null)
			{
				b_gearing = gearingObject.IsTrue();
			}

			LogicJSONNumber constTimeObject = jsonObject.GetJSONNumber("const_t");
			LogicJSONNumber constTimeEndObject = jsonObject.GetJSONNumber("const_t_end");
			LogicJSONNumber conFFObject = jsonObject.GetJSONNumber("con_ff");

			m_upgradingMiniLevel = LogicJSONHelper.GetBool(jsonObject, "upgmini");

			if (constTimeObject == null)
			{
				// The names of the mini level upgrade in older saves.
				constTimeObject = jsonObject.GetJSONNumber("m_pUpgradeTimerRemainingSeconds");
				constTimeEndObject = jsonObject.GetJSONNumber("m_pUpgradeTimerEnd");
				conFFObject = jsonObject.GetJSONNumber("m_pUpgradeTimerFastForward");

				m_upgradingMiniLevel = constTimeObject != null;
			}

			if (m_upgradingMiniLevel)
			{
				if (!IsMiniLevelAvailable())
				{
					m_level.GetMiniLevelManager().MiniLevelsRemoved(this);
					m_upgradingMiniLevel = false;
					m_currentMiniLevel = -1;
					constTimeObject = null;
				}
				else if (m_currentMiniLevel >= GetBuildingData().GetMiniLevelData().GetLevelCount() - 1)
				{
					constTimeObject = null;
				}
			}

			if (constTimeObject != null)
			{
				int secs = constTimeObject.GetIntValue();

				if (!LogicDataTables.GetGlobals().ClampBuildingTimes())
				{
					if (m_upgradingMiniLevel)
					{
						secs = LogicMath.Min(secs, GetBuildingData().GetMiniLevelData().GetUpgradeTime(m_currentMiniLevel + 1, m_level));
					}
					else if (i_upgLevel < GetBuildingData().GetUpgradeLevelCount() - 1)
					{
						secs = LogicMath.Min(secs, GetBuildingData().GetConstructionTime(i_upgLevel + 1, m_level, 0));
					}
				}

				m_constructionTimer = new LogicTimer();
				m_constructionTimer.StartTimer(secs, m_level.GetLogicTime(), false, -1);

				if (constTimeEndObject != null)
				{
					m_constructionTimer.SetEndTimestamp(constTimeEndObject.GetIntValue());
				}

				if (conFFObject != null)
				{
					m_constructionTimer.SetFastForward(conFFObject.GetIntValue());
				}

				m_workerId = LogicJSONHelper.GetInt(jsonObject, "worker_id", 0);
				m_tempWorker = LogicJSONHelper.GetBool(jsonObject, "temp_worker");

				if (b_gearing)
				{
					m_level.AllocateGearUpWorker(this);
				}
				else
				{
					m_level.GetWorkerManagerById(m_villageType).AllocateWorker(this);
					b_upgrading = i_upgLevel != -1 && !m_upgradingMiniLevel;
				}
			}
		}

		public void LoadUpgradeLevel(LogicJSONObject jsonObject)
		{
			LogicJSONNumber lvlObject = jsonObject.GetJSONNumber("lvl");

			if (lvlObject != null)
			{
				i_upgLevel = lvlObject.GetIntValue();
				int maxUpgLevel = GetBuildingData().GetUpgradeLevelCount();

				if (i_upgLevel >= maxUpgLevel)
				{
					Debugger.Warning(string.Format("LogicBuilding::load() - Loaded upgrade level {0} is over max! (max = {1}) id {2} data id {3}", i_upgLevel, maxUpgLevel,
												   m_globalId, m_data.GetGlobalID()));
					i_upgLevel = maxUpgLevel - 1;
				}
				else
				{
					if (i_upgLevel < -1)
					{
						Debugger.Error("LogicBuilding::load() - Loaded an illegal upgrade level!");
					}
				}
			}
			else
			{
				Debugger.Error("LogicBuilding::load - Upgrade level was not found!");
				i_upgLevel = 0;
			}

			m_level.DeallocateGearUpWorker(this);
			m_level.GetWorkerManagerById(m_villageType).DeallocateWorker(this);

			LogicJSONNumber gearObject = jsonObject.GetJSONNumber("gear");

			if (gearObject != null)
			{
				i_gear = gearObject.GetIntValue();
			}

			LoadWeaponModes(jsonObject);

			LogicJSONBoolean lockedObject = jsonObject.GetJSONBoolean("locked");

			if (lockedObject != null)
			{
				b_locked = lockedObject.IsTrue();
			}
			else
			{
				b_locked = false;
			}

			LogicBuildingData data = GetBuildingData();

			if (data.GetSecondaryTroopAttacker() > 0 || data.GetDieSpellAttacker() || data.GetDefenceTroopDynamic())
			{
				LogicJSONObject reinforcementObject = jsonObject.GetJSONObject("reinforcement");

				if (reinforcementObject != null)
				{
					if (m_reinforcement == null)
					{
						m_reinforcement = new LogicUnitSlot(null, 0, 0);
					}

					m_reinforcement.ReadFromJSON(reinforcementObject);
				}
			}

			LoadMiniLevel(jsonObject);
		}

		private void LoadMiniLevel(LogicJSONObject jsonObject)
		{
			LogicJSONNumber miniLevelObject = jsonObject.GetJSONNumber("minilvl") ?? jsonObject.GetJSONNumber("m_currentMiniLevel");

			m_currentMiniLevel = miniLevelObject != null ? miniLevelObject.GetIntValue() : -1;

			if (m_currentMiniLevel >= 0)
			{
				m_level.GetMiniLevelManager().AddLoadedMiniLevels(m_currentMiniLevel + 1);

				if (IsMiniLevelAvailable())
				{
					m_currentMiniLevel = LogicMath.Min(m_currentMiniLevel, GetBuildingData().GetMiniLevelData().GetLevelCount() - 1);
				}
				else
				{
					m_currentMiniLevel = -1;
					m_level.GetMiniLevelManager().MiniLevelsRemoved(this);
				}
			}
		}

		/// <summary>Mini levels start after the last real level.</summary>
		private bool IsMiniLevelAvailable()
		{
			return GetBuildingData().GetMiniLevelData() != null && i_upgLevel >= GetBuildingData().GetUpgradeLevelCount() - 1;
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			if (m_data.GetVillageType() == 1)
			{
				Load(jsonObject);
				return;
			}

			LoadUpgradeLevel(jsonObject);

			if (IsWall() && m_level.GetValue1296() != null && GetLayoutComponent() != null &&
				LogicJSONHelper.GetBool(jsonObject, LogicLayoutComponent.GetGateVariableName(0, false)))
			{
				i_gate = 0x1FFF;
			}

			if (loadState)
			{
				LogicJSONBoolean hiddenObject = jsonObject.GetJSONBoolean("hidden");

				if (hiddenObject != null)
				{
					b_hidden = hiddenObject.IsTrue();
				}
			}

			SetUpgradeLevel(LogicMath.Clamp(i_upgLevel, 0, GetBuildingData().GetUpgradeLevelCount() - 1));
			base.LoadFromSnapshot(jsonObject, loadState);

			if (loadState && !IsAlive())
			{
				// A building that fell in an earlier attack does not hurt anybody again.
				LogicWeaponComponent weaponComponent = GetWeaponComponent();
				int dieDamageDelay = weaponComponent != null ? weaponComponent.GetWeaponComponentData().GetDieDamageDelay() : GetBuildingData().GetDieDamageDelay();

				if (dieDamageDelay >= 1)
				{
					i_dieTime = dieDamageDelay + 64;
				}
			}
		}

		private void SaveReinforcement(LogicJSONObject jsonObject)
		{
			LogicBuildingData data = GetBuildingData();

			if ((data.GetSecondaryTroopAttacker() > 0 || data.GetDieSpellAttacker() || data.GetDefenceTroopDynamic()) && m_reinforcement != null)
			{
				LogicJSONObject reinforcementObject = new LogicJSONObject();
				m_reinforcement.WriteToJSON(reinforcementObject);
				jsonObject.Put("reinforcement", reinforcementObject);
			}
		}

		public override void StopBoost()
		{
			if (m_boostTimer != null && CanStopBoost() && !b_boostPause)
			{
				b_boostPause = true;
			}
		}

		public override void FastForwardTime(int secs)
		{
			if (m_constructionTimer != null)
			{
				if (m_constructionTimer.GetEndTimestamp() == -1)
				{
					int remainingTime = m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());

					if (remainingTime > secs)
					{
						base.FastForwardTime(secs);
						m_constructionTimer.StartTimer(remainingTime - secs, m_level.GetLogicTime(), false, -1);
					}
					else
					{
						if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
						{
							base.FastForwardTime(secs);
							m_constructionTimer.StartTimer(0, m_level.GetLogicTime(), false, -1);
						}
						else
						{
							base.FastForwardTime(remainingTime);
							FinishConstruction(true, true);
							base.FastForwardTime(secs - remainingTime);
						}

						return;
					}
				}
				else
				{
					m_constructionTimer.AdjustEndSubtick(m_level);

					if (m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()) == 0)
					{
						if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
						{
							base.FastForwardTime(secs);
							m_constructionTimer.StartTimer(0, m_level.GetLogicTime(), false, -1);
						}
						else
						{
							base.FastForwardTime(0);
							FinishConstruction(true, true);
							base.FastForwardTime(secs);
						}

						return;
					}

					base.FastForwardTime(secs);
				}

				LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(m_constructionTimer, secs, m_level, m_data.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(m_constructionTimer, secs, m_level, m_data.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(m_constructionTimer, secs, m_level, m_globalId, m_data.GetVillageType(), -1);
			}
			else
			{
				base.FastForwardTime(secs);
			}
		}

		public override void FastForwardBoost(int secs)
		{
			base.FastForwardBoost(secs);

			if (GetBuildingData().IsClockTower())
			{
				if (m_boostCooldownTimer != null)
				{
					int remainingSecs = m_boostCooldownTimer.GetRemainingSeconds(m_level.GetLogicTime());

					if (remainingSecs <= secs)
					{
						m_boostCooldownTimer.Destruct();
						m_boostCooldownTimer = null;

						if (m_listener != null)
						{
							m_listener.RefreshState();
						}
					}
					else
					{
						m_boostCooldownTimer.StartTimer(remainingSecs - secs, m_level.GetLogicTime(), false, -1);
					}
				}
			}

			if (m_boostTimer != null)
			{
				if (!b_boostPause)
				{
					int remainingSecs = m_boostTimer.GetRemainingSeconds(m_level.GetLogicTime());

					if (remainingSecs <= secs)
					{
						m_boostTimer.Destruct();
						m_boostTimer = null;

						if (m_listener != null)
						{
							m_listener.RefreshState();
						}
					}
					else
					{
						m_boostTimer.StartTimer(remainingSecs - secs, m_level.GetLogicTime(), false, -1);
					}
				}

				if (m_boostTimer != null)
				{
					if (GetBuildingData().IsClockTower())
					{
						b_boostPause = false;
					}
				}
			}
		}

		public override int GetStrengthWeight()
		{
			LogicWeaponComponent weaponComponent = GetWeaponComponent();

			if (weaponComponent != null)
			{
				return weaponComponent.GetWeaponComponentData().GetStrengthWeight();
			}

			LogicSeasonalDefenseComponent seasonalDefenseComponent = GetSeasonalDefenseComponent();

			if (seasonalDefenseComponent != null)
			{
				return seasonalDefenseComponent.GetStrengthWeight();
			}

			int strengthWeight = GetBuildingData().GetStrengthWeight(i_upgLevel);

			return m_currentMiniLevel >= 0 ? strengthWeight + GetBuildingData().GetMiniLevelData().GetStrengthWeight(m_currentMiniLevel) : strengthWeight;
		}

		public bool IsFacingTowards(LogicGameObject gameObject)
		{
			LogicCombatComponent combatComponent = GetCombatComponent();

			if (combatComponent != null && combatComponent.GetAttackerItemData().GetTargetingConeAngle() != 0)
			{
				return LogicMath.Abs(GetAngleToTarget(gameObject)) <= combatComponent.GetAttackerItemData().GetTargetingConeAngle() / 2;
			}

			if (GetBuildingData().IsNeedsAim())
			{
				return LogicMath.Abs(GetAngleToTarget(gameObject)) < 5;
			}

			return true;
		}

		public int GetAngleToTarget()
		{
			LogicCombatComponent combatComponent = GetCombatComponent();

			if (combatComponent == null || combatComponent.GetTarget(0) == null)
			{
				return 0;
			}

			return GetAngleToTarget(combatComponent.GetTarget(0));
		}

		public int GetAngleToTarget(LogicGameObject gameObject)
		{
			int x = gameObject.GetMidX() - GetMidX();
			int y = gameObject.GetMidY() - GetMidY();

			if (x != 0 || y != 0)
			{
				return LogicMath.NormalizeAngle180(LogicMath.GetAngle(x, y) - GetDirection());
			}

			return 0;
		}

		public void FinishedRegenerating()
		{
			m_listener?.RefreshState();
		}

		public void UpdateHidden()
		{
			if (((m_level.GetLogicTime().GetTick() / 4) & 7) == 0 && !IsOvergrowthActive())
			{
				LogicWeaponComponent weaponComponent = GetWeaponComponent();

				if (IsConstructing() || weaponComponent != null && weaponComponent.IsUpgrading())
				{
					b_hidden = false;
				}

				int triggerRadius = GetBuildingData().GetTriggerRadius();

				LogicGameObject gameObject = GetGameObjectManager().GetClosestGameObject(GetMidX(), GetMidY(), m_filter);

				bool isInArea = gameObject != null && gameObject.GetPosition().GetDistanceSquaredTo(GetMidX(), GetMidY()) < triggerRadius * triggerRadius;

				if (isInArea || m_level.GetBattleLog().GetDestructionPercentage() > LogicDataTables.GetGlobals().GetHiddenBuildingAppearDestructionPercentage())
				{
					if (b_hidden)
					{
						GetTileMap().GetDeployArea()?.OnBuildingMadeVisible(this);
					}

					b_hidden = false;
					GetCombatComponent()?.RefreshCharacterTargets();
				}
			}
		}

		public bool IsMaxUpgradeLevel()
		{
			return i_upgLevel >= GetBuildingData().GetUpgradeLevelCount() - 1;
		}

		public int GetRequiredTownHallLevelForUpgrade()
		{
			// v17.360.13 LogicBuilding::getRequiredTownHallLevelForUpgrade (0x100AE6F64)
			int nextLevel = LogicMath.Min(i_upgLevel + 1, GetBuildingData().GetUpgradeLevelCount() - 1);

			if (m_data == LogicDataTables.GetDistrictHallData())
			{
				return m_level.GetValue1296().GetRequiredCapitalHallLevel(nextLevel);
			}

			if (IsCapitalObject() && m_level.GetValue1296().GetInstanceID() == 0)
			{
				return ((LogicCapitalBuildingData)m_data).GetRequiredCapitalHallLevel(nextLevel);
			}

			return GetBuildingData().GetRequiredTownHallLevel(nextLevel);
		}

		public int GetBoostMultiplier()
		{
			if (GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
			{
				return LogicDataTables.GetGlobals().GetResourceProductionBoostMultiplier();
			}

			if (GetComponent(LogicComponentType.UNIT_PRODUCTION) == null)
			{
				if (GetComponent(LogicComponentType.HERO_BASE) != null)
				{
					return LogicDataTables.GetGlobals().GetHeroRestBoostMultiplier();
				}

				if (GetBuildingData().IsClockTower())
				{
					return LogicDataTables.GetGlobals().GetClockTowerBoostMultiplier();
				}

				if (GetBuildingData().IsWorkerBuilding())
				{
					return LogicDataTables.GetGlobals().GetBuildersBoosterSpeedUp();
				}

				if (GetBuildingData().IsLaboratory())
				{
					return LogicDataTables.GetGlobals().GetLaboratoryBoosterSpeedUp();
				}

				if (GetBuildingData().IsPetShop())
				{
					return LogicDataTables.GetGlobals().GetPetShopBoosterSpeedUp();
				}
			}
			else
			{
				LogicUnitProductionComponent unitProductionComponent = (LogicUnitProductionComponent)GetComponent(LogicComponentType.UNIT_PRODUCTION);

				if (unitProductionComponent.GetProductionType() == 1)
				{
					return LogicDataTables.GetGlobals().GetSpellFactoryBoostNewMultiplier();
				}

				if (unitProductionComponent.GetProductionType() == 0)
				{
					return LogicDataTables.GetGlobals().GetBarracksBoostNewMultiplier();
				}
			}

			return 1;
		}

		public bool CanUnlock(bool canCallListener)
		{
			if (IsConstructing() || i_upgLevel != 0 || !b_locked)
			{
				return false;
			}

			bool canUnlock = m_level.GetTownHallLevel(m_level.GetVillageType()) >= GetBuildingData().GetRequiredTownHallLevel(0);

			if (!canUnlock)
			{
				m_level.GetGameListener().TownHallLevelTooLow(GetRequiredTownHallLevelForUpgrade());
			}

			return canUnlock;
		}

		public bool CanUpgrade(bool canCallListener)
		{
			if (GetBuildingData().IsHeroTavern() && (GetHeroTavernComponent()?.HasPendingUnlocks() ?? true))
			{
				return false;
			}

			LogicWeaponComponent weaponComponent = GetWeaponComponent();

			if (weaponComponent != null && (weaponComponent.IsUpgrading() || weaponComponent.CanUpgrade()))
			{
				return false;
			}

			if (!IsConstructing() && !IsMaxUpgradeLevel() && !GetBuildingData().HasUpgradeTasks())
			{
				if (m_data == LogicDataTables.GetCapitalHallData())
				{
					return GetRequiredTownHallLevelForUpgrade() < m_level.GetCapitalInfo().GetValue20();
				}

				if (m_data == LogicDataTables.GetDistrictHallData())
				{
					return GetRequiredTownHallLevelForUpgrade() <= m_level.GetCapitalInfo().GetValue16();
				}

				if (m_level.GetTownHallLevel(m_villageType) >= GetRequiredTownHallLevelForUpgrade())
				{
					return true;
				}

				if (canCallListener)
				{
					m_level.GetGameListener().TownHallLevelTooLow(GetRequiredTownHallLevelForUpgrade());
				}
			}

			return false;
		}

		public bool CanUpgradeMiniLevel()
		{
			// v17.360.13 LogicBuilding::canUpgradeMiniLevel (0x100AED78C)
			LogicMiniLevelData miniLevelData = GetBuildingData().GetMiniLevelData();
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();
			LogicWeaponComponent weaponComponent = GetWeaponComponent();

			if (weaponComponent != null && weaponComponent.IsUpgrading() || IsCapitalObject() || m_villageType != 0)
			{
				return false;
			}

			return miniLevelData != null && IsMaxUpgradeLevel() && !IsConstructing() && m_currentMiniLevel < miniLevelData.GetLevelCount() - 1 &&
				   homeOwnerAvatar != null && homeOwnerAvatar.GetTownHallLevel() >= miniLevelData.GetRequiredTownHallLevel();
		}

		public bool CanBeBoosted()
		{
			if (m_boostCooldownTimer != null && m_boostCooldownTimer.GetRemainingSeconds(m_level.GetLogicTime()) > 0)
			{
				return false;
			}

			if (m_data.GetVillageType() == 1)
			{
				if (GetBuildingData().IsClockTower())
				{
					return true;
				}
			}
			else
			{
				if (m_boostTimer == null)
				{
					int maxBoostTime = GetMaxBoostTime();

					if (maxBoostTime > 0)
					{
						return m_level.GetGameMode().GetCalendar().GetBuildingBoostCost(GetBuildingData(), i_upgLevel) > 0 || GetBuildingData().IsFreeBoost();
					}
				}
			}

			return false;
		}

		// v17.360.13 LogicBuilding::allowBoostPausing (0x100AEA1A4)
		public bool AllowBoostPausing()
		{
			return GetComponent(LogicComponentType.UNIT_PRODUCTION) != null || GetComponent(LogicComponentType.HERO_BASE) != null ||
				   GetComponent(LogicComponentType.HERO_TAVERN) != null;
		}

		public bool CanStopBoost()
		{
			return GetComponent(LogicComponentType.UNIT_PRODUCTION) != null || GetComponent(LogicComponentType.HERO_BASE) != null ||
				   GetBuildingData().IsClockTower();
		}

		public int GetBoostCost()
		{
			return m_level.GetGameMode().GetCalendar().GetBuildingBoostCost(GetBuildingData(), i_upgLevel);
		}

		public bool SpeedUpConstruction(int costType)
		{
			// v17.360.13 LogicBuilding::speedUpConstruction
			if (!IsConstructing())
			{
				return false;
			}

			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
			int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(GetRemainingConstructionTime(), 0, m_villageType);

			if (costType == 1)
			{
				int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
				LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(m_data, playerAvatar, boosterCost);

				if (boosterData == null)
				{
					return false;
				}

				playerAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
			}
			else
			{
				if (!playerAvatar.HasEnoughDiamonds(speedUpCost, true, m_level))
				{
					return false;
				}

				playerAvatar.UseDiamonds(speedUpCost);

				LogicData upgradeData = m_upgradingMiniLevel ? GetBuildingData().GetMiniLevelData() : m_data;
				int upgradeLevel = m_upgradingMiniLevel ? m_currentMiniLevel : i_upgLevel;
				playerAvatar.GetChangeListener().DiamondPurchaseMade(0, upgradeData.GetGlobalID(), upgradeLevel + (IsUpgrading() ? 2 : 1), speedUpCost, m_level.GetVillageType());
			}

			FinishConstruction(false, true);
			return true;
		}

		public bool SpeedUpBoostCooldown()
		{
			if (m_boostCooldownTimer != null)
			{
				int cooldownSecs = m_boostCooldownTimer.GetRemainingSeconds(m_level.GetLogicTime());

				if (cooldownSecs > 0)
				{
					LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
					int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(cooldownSecs, GetBuildingData().IsClockTower() ? 6 : 5, m_villageType);

					if (playerAvatar.HasEnoughDiamonds(speedUpCost, true, m_level))
					{
						playerAvatar.UseDiamonds(speedUpCost);
						playerAvatar.GetChangeListener().DiamondPurchaseMade(17, m_data.GetGlobalID(), i_upgLevel, speedUpCost, m_level.GetVillageType());

						m_boostCooldownTimer.Destruct();
						m_boostCooldownTimer = null;

						Boost(GetMaxBoostTime(), false);

						return true;
					}
				}
			}

			return false;
		}

		public void StartConstructing(bool updateListener)
		{
			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			if (IsCapitalObject())
			{
				i_value400 = 0;
				return;
			}

			int constructionTime = GetBuildingData().GetConstructionTime(i_upgLevel, m_level, 1);

			if (constructionTime <= 0)
			{
				FinishConstruction(updateListener, updateListener);
			}
			else
			{
				m_constructionTimer = new LogicTimer();
				m_constructionTimer.StartTimer(constructionTime, m_level.GetLogicTime(), true, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());

				m_level.GetWorkerManagerById(GetBuildingData().GetVillageType()).AllocateWorker(this);
			}

			if (m_villageType == 1 && b_locked)
			{
				// this.m_level.GetGameListener.???
			}

			m_level.GetOfferManager().RefreshStatus();
		}

		public void DestructBoost()
		{
			if (m_boostTimer != null)
			{
				m_boostTimer.Destruct();
				m_boostTimer = null;
			}
		}

		public void SetMergeParameters(int gameObjectId1, int gameObjectId2)
		{
			i_mergeGameObjectId1 = gameObjectId1;
			i_mergeGameObjectId2 = gameObjectId2;
		}

		/// <summary>Uses up the two buildings of <see cref="SetMergeParameters" /> and starts to build this one.</summary>
		public void StartMerging(bool updateListener)
		{
			// v17.360.13 LogicBuilding::startMerging (0x100AE54C0)
			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			LogicGameObjectManager gameObjectManager = m_level.GetGameObjectManager();
			LogicBuilding building1 = (LogicBuilding)gameObjectManager.GetGameObjectByID(i_mergeGameObjectId1);
			LogicBuilding building2 = (LogicBuilding)gameObjectManager.GetGameObjectByID(i_mergeGameObjectId2);

			building1.b_mergeCompleted = true;
			building2.b_mergeCompleted = true;

			LogicAvatarChangeListener changeListener = m_level.GetHomeOwnerAvatar().GetChangeListener();
			changeListener.Slot136(building1.m_globalId, building1.m_data.GetGlobalID(), building1.i_upgLevel);
			changeListener.Slot136(building2.m_globalId, building2.m_data.GetGlobalID(), building2.i_upgLevel);

			i_mergeGameObjectId1 = 0;
			i_mergeGameObjectId2 = 0;
			StartConstructing(updateListener);
		}

		public bool HasVisibleMiniLevelUpgrades()
		{
			// v17.360.13 LogicBuilding::hasVisibleMiniLevelUpgrades (0x100AE4510)
			LogicMiniLevelData miniLevelData = GetBuildingData().GetMiniLevelData();

			return miniLevelData != null && i_upgLevel >= GetBuildingData().GetUpgradeLevelCount() - 1 && m_level.GetHomeOwnerAvatar() != null &&
				   m_level.GetHomeOwnerAvatar().GetTownHallLevel() >= miniLevelData.GetRequiredTownHallLevel();
		}

		/// <summary>How long the running construction takes from start to end.</summary>
		/// <param name="next">The next upgrade of a building that is not under construction.</param>
		public int GetTotalConstructionTime(bool next)
		{
			// v17.360.13 LogicBuilding::getTotalConstructionTime (0x100AE4A9C)
			LogicBuildingData buildingData = GetBuildingData();

			if (IsConstructing() && m_upgradingMiniLevel || next && HasVisibleMiniLevelUpgrades())
			{
				LogicMiniLevelData miniLevelData = buildingData.GetMiniLevelData();
				return miniLevelData.GetUpgradeTime(LogicMath.Min(m_currentMiniLevel + 1, miniLevelData.GetLevelCount() - 1), m_level);
			}

			bool upgrade = IsConstructing() && b_upgrading || next && i_upgLevel < buildingData.GetUpgradeLevelCount() - 1;
			return buildingData.GetConstructionTime(upgrade ? i_upgLevel + 1 : i_upgLevel, m_level, upgrade ? 0 : 1);
		}

		public bool IsConstructingAnything()
		{
			// v17.360.13 LogicBuilding::isConstructingAnything (0x100AE4684)
			return IsConstructing() || (GetWeaponComponent()?.IsUpgrading() ?? false);
		}

		public void SetGate(int layoutId, bool draft, bool gate)
		{
			// v17.360.13 LogicBuilding::setGate (0x100AE94E4)
			if (draft)
			{
				i_gateDraft = gate ? i_gateDraft | 1 << layoutId : i_gateDraft & ~(1 << layoutId);
			}
			else
			{
				i_gate = gate ? i_gate | 1 << layoutId : i_gate & ~(1 << layoutId);
			}
		}

		public bool IsGate(int layoutId, bool draft)
		{
			return ((draft ? i_gateDraft : i_gate) >> layoutId & 1) != 0;
		}

		/// <summary>A building used up by a merge leaves the map on the next tick.</summary>
		public override bool ShouldDestruct()
		{
			return b_mergeCompleted;
		}

		public void StartUpgrading(bool updateListener, bool gearup, bool miniLevel = false)
		{
			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			int constructionTime;

			if (IsCapitalObject())
			{
				i_value400 = 0;
				b_upgrading = true;
				m_level.GetActionsTracker().StartedUpgrade(m_data);
				return;
			}

			if (gearup)
			{
				constructionTime = GetBuildingData().GetGearUpTime(i_upgLevel, m_level);
				b_gearing = true;
			}
			else if (miniLevel)
			{
				constructionTime = GetBuildingData().GetMiniLevelData().GetUpgradeTime(m_currentMiniLevel + 1, m_level);
				m_upgradingMiniLevel = true;
			}
			else
			{
				constructionTime = GetBuildingData().GetConstructionTime(i_upgLevel + 1, m_level, 0);
				b_upgrading = true;
			}

			if (constructionTime <= 0)
			{
				FinishConstruction(false, updateListener);
			}
			else
			{
				m_level.GetWorkerManagerById(b_gearing ? 1 : GetBuildingData().GetVillageType()).AllocateWorker(this, b_gearing);

				if (GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
				{
					GetResourceProductionComponent().CollectResources(false);
				}

				EnableComponent(LogicComponentType.RESOURCE_PRODUCTION, false);

				m_constructionTimer = new LogicTimer();
				m_constructionTimer.StartTimer(constructionTime, m_level.GetLogicTime(), true, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());

				if (m_upgradingMiniLevel)
				{
					LogicMiniLevelData miniLevelData = GetBuildingData().GetMiniLevelData();
					m_level.GetMiniLevelManager().UpgradeStarted(this, miniLevelData.GetBuildResource(),
																	  miniLevelData.GetUpgradeCost(m_currentMiniLevel + 1, m_level));
				}
			}

			if (i_mergeGameObjectId1 != 0)
			{
				((LogicBuilding)GetGameObjectManager().GetGameObjectByID(i_mergeGameObjectId1)).b_mergeCompleted = true;
			}

			m_level.GetActionsTracker().StartedUpgrade(miniLevel ? (LogicData)GetBuildingData().GetMiniLevelData() : m_data);
		}

		public void FinishConstruction(bool ignoreState, bool updateListener)
		{
			bool inHomeState = m_level.IsInHomeState();

			if (inHomeState || !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome() && ignoreState)
			{
				if (m_level.GetHomeOwnerAvatar() != null)
				{
					if (m_level.GetHomeOwnerAvatar().IsClientAvatar())
					{
						LogicClientAvatar homeOwnerAvatar = (LogicClientAvatar)m_level.GetHomeOwnerAvatar();

						if (m_constructionTimer != null)
						{
							m_constructionTimer.Destruct();
							m_constructionTimer = null;
						}

						i_value400 = 0;

						if (!IsCapitalObject())
						{
							m_level.GetWorkerManagerById(b_gearing ? 1 : GetBuildingData().GetVillageType()).DeallocateWorker(this);
						}

						b_locked = false;

						bool firstConstruction = false;

						if (b_gearing)
						{
							i_gear += 1;

							LogicCombatComponent combatComponent = GetCombatComponent(false);

							if (combatComponent != null)
							{
								combatComponent.ToggleAttackMode(m_level.GetLayoutIndex(), false);
							}

							m_level.UpgradeCompleted(m_data, i_upgLevel, false);
						}
						else if (m_upgradingMiniLevel)
						{
							LogicMiniLevelData miniLevelData = GetBuildingData().GetMiniLevelData();

							m_currentMiniLevel = LogicMath.Min(m_currentMiniLevel + 1, miniLevelData.GetLevelCount() - 1);
							m_level.GetMiniLevelManager().UpgradeCompleted(this);
							m_level.GetMiniLevelManager().MiniLevelAdded();
							SetUpgradeLevel(i_upgLevel);
							m_level.UpgradeCompleted(miniLevelData, m_currentMiniLevel, false);
							XpGainHelper(LogicGamePlayUtil.TimeToExp(miniLevelData.GetUpgradeTime(m_currentMiniLevel, m_level)), homeOwnerAvatar, ignoreState);
						}
						else
						{
							if (i_upgLevel != 0 || b_upgrading)
							{
								int newUpgLevel = i_upgLevel + 1;

								if (i_upgLevel >= GetBuildingData().GetUpgradeLevelCount() - 1)
								{
									Debugger.Warning("LogicBuilding - Trying to upgrade to level that doesn't exist! - " + GetBuildingData().GetName());
									newUpgLevel = GetBuildingData().GetUpgradeLevelCount() - 1;
								}

								int constructionTime = GetBuildingData().GetConstructionTime(newUpgLevel, m_level, 0);
								int xpGain = LogicGamePlayUtil.TimeToExp(constructionTime);
								SetUpgradeLevel(newUpgLevel);

								if (!IsCapitalObject())
								{
									XpGainHelper(xpGain, homeOwnerAvatar, ignoreState);
								}

								// The finished task building of the Builder Base gives the hut of the sixth builder.
								if (m_data.GetGlobalID() == 1000065 && IsMaxUpgradeLevel())
								{
									LogicBuildingData hutData = (LogicBuildingData)LogicDataTables.GetDataById(1000064);

									if (m_level.GetUnplacedBuildingCountPerData(hutData) == 0 &&
										m_level.GetGameObjectManagerAt(hutData.GetVillageType()).GetGameObjectCountByData(hutData) == 0)
									{
										m_level.AddUnplacedBuilding(new LogicDataSlot(hutData, 0));
									}
								}

								m_level.UpgradeCompleted(GetHeroBaseComponent()?.GetHeroData() ?? m_data, i_upgLevel, false);
							}
							else
							{
								firstConstruction = true;

								int constructionTime = GetBuildingData().GetConstructionTime(0, m_level, 0);
								int xpGain = LogicGamePlayUtil.TimeToExp(constructionTime);
								SetUpgradeLevel(i_upgLevel);
								m_level.UpgradeCompleted(m_data, 0, false);

								if (!IsCapitalObject())
								{
									XpGainHelper(xpGain, homeOwnerAvatar, ignoreState);
								}

								LogicCombatComponent combatComponent = GetCombatComponent();

								if (combatComponent != null)
								{
									if (combatComponent.UseAmmo())
									{
										combatComponent.LoadAmmo();
									}
								}

								if (GetComponent(LogicComponentType.HERO_BASE) != null)
								{
									LogicHeroData heroData = GetBuildingData().GetHeroData();

									if (heroData != null)
									{
										int heroState = heroData.HasNoDefence() ? 2 : 3;

										homeOwnerAvatar.SetHeroState(heroData, heroState);
										homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, heroData, heroState);
									}
									else
									{
										Debugger.Warning("No hero data in herobase/altar building");
									}
								}
							}
						}

						if (b_gearing)
						{
							m_level.GetActionsTracker().FinishedGearUp(m_data);
						}
						else if (!IsCapitalObject())
						{
							m_level.GetActionsTracker().FinishedUpgrade(m_data, i_upgLevel);
						}

						if (GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
						{
							((LogicResourceProductionComponent)GetComponent(LogicComponentType.RESOURCE_PRODUCTION)).RestartTimer();
						}

						b_upgrading = false;
						m_upgradingMiniLevel = false;
						b_gearing = false;
						i_mergeGameObjectId1 = 0;
						i_mergeGameObjectId2 = 0;

						if (m_listener != null)
						{
							m_listener.RefreshState();
						}

						if (inHomeState)
						{
							m_level.GetActionsTracker().RefreshStatus();
							m_level.GetOfferManager().RefreshStatus();
						}

						LogicBuildingClassData buildingClassData = GetBuildingData().GetBuildingClass();

						if (buildingClassData.IsTownHall() || buildingClassData.IsTownHall2())
						{
							m_level.TownhallUpgraded(m_data.GetVillageType());

							if (buildingClassData.IsTownHall2())
							{
								m_level.GetGameObjectManagerAt(1).Village2TownHallFixed();
							}
						}

						if (firstConstruction && inHomeState && GetBuildingData().HasUpgradeTasks())
						{
							m_level.GetUpgradeTaskManager().RefreshProgress(this);
						}

						if (inHomeState && GetBuildingData().IsAllianceCastle())
						{
							m_level.RefreshFriendlyArmyClanCastleUnits();
						}

						return;
					}
				}

				Debugger.Warning("LogicBuilding::finishCostruction failed - Avatar is null or not client avatar");
			}
		}

		public void CancelConstruction()
		{
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
			{
				if (IsConstructing())
				{
					m_constructionTimer?.Destruct();
					m_constructionTimer = null;
					i_value400 = 0;

					// v17.360.13 LogicBuilding::cancelConstruction (0x100AE72E0) forgets the job before it pays the refund.
					bool upgrading = b_upgrading;
					bool gearing = b_gearing;

					b_upgrading = false;
					b_gearing = false;

					if (m_upgradingMiniLevel)
					{
						m_upgradingMiniLevel = false;
						SetUpgradeLevel(i_upgLevel);
						m_level.GetMiniLevelManager().UpgradeCanceled(this, LogicDataTables.GetGlobals().GetBuildCancelMultiplier());
						m_level.GetWorkerManagerById(m_data.GetVillageType()).DeallocateWorker(this);

						if (m_listener != null)
						{
							m_listener.RefreshState();
						}

						return;
					}

					int upgLevel = i_upgLevel;

					if (upgrading)
					{
						SetUpgradeLevel(i_upgLevel);
						upgLevel += 1;
					}

					if (IsCapitalObject())
					{
						// The clan gets nothing back.
						if (upgLevel == 0)
						{
							GetGameObjectManager().RemoveGameObject(this);
						}
						else
						{
							m_listener?.RefreshState();
						}

						return;
					}

					LogicBuildingData data = GetBuildingData();
					LogicResourceData buildResourceData = data.GetBuildResource(upgLevel);

					int buildCost = data.GetBuildCost(upgLevel, m_level);

					if (gearing)
					{
						buildResourceData = data.GetGearUpResource();
						buildCost = data.GetGearUpCost(i_upgLevel, m_level);
					}

					homeOwnerAvatar.CommodityCountChangeHelper(0, buildResourceData, LogicMath.Max(LogicDataTables.GetGlobals().GetBuildCancelMultiplier() * buildCost / 100, 0));

					if (gearing)
					{
						m_level.DeallocateGearUpWorker(this);
					}
					else
					{
						m_level.GetWorkerManagerById(m_data.GetVillageType()).DeallocateWorker(this);

						if (upgLevel == 0)
						{
							GetGameObjectManager().RemoveGameObject(this);
							return;
						}
					}

					if (m_listener != null)
					{
						m_listener.RefreshState();
					}
				}
			}
		}

		public void Boost(int boostSecs, bool booster)
		{
			int remainingSecs = 0;

			if (m_boostTimer != null)
			{
				if (booster)
				{
					remainingSecs = m_boostTimer.GetRemainingSeconds(m_level.GetLogicTime());
				}

				m_boostTimer.Destruct();
				m_boostTimer = null;
			}

			if (!booster && GetBuildingData().IsClockTower())
			{
				m_boostCooldownTimer = new LogicTimer();
				m_boostCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetClockTowerBoostCooldownSecs() + boostSecs, m_level.GetLogicTime(), false, -1);
			}

			m_boostTimer = new LogicTimer();
			m_boostTimer.StartTimer(remainingSecs + boostSecs, m_level.GetLogicTime(), false, -1);
		}

		public void SetUpgradeLevel(int level)
		{
			LogicBuildingData buildingData = (LogicBuildingData)m_data;

			i_upgLevel = LogicMath.Clamp(level, 0, buildingData.GetUpgradeLevelCount() - 1);

			if ((buildingData.GetDefenceTroopCharacter(i_upgLevel) != null || buildingData.GetDefenceTroopDynamic()) && GetDefenceUnitProduction() == null)
			{
				AddComponent(new LogicDefenceUnitProductionComponent(this));
			}

			if (m_level.GetHomeOwnerAvatar() != null)
			{
				if (buildingData.IsAllianceCastle() && !b_locked)
				{
					m_level.GetHomeOwnerAvatar().GetChangeListener().SetAllianceCastleLevel(i_upgLevel);
					m_level.GetHomeOwnerAvatar().SetAllianceCastleLevel(i_upgLevel);

					LogicBuilding building = m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

					if (building != null)
					{
						building.SetTreasurySize();
					}
				}
				else if (buildingData.IsTownHall())
				{
					m_level.GetHomeOwnerAvatar().GetChangeListener().SetTownHallLevel(i_upgLevel);
					m_level.GetHomeOwnerAvatar().SetTownHallLevel(i_upgLevel);

					LogicBuilding building = m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

					if (building != null)
					{
						building.SetTreasurySize();
					}
				}
				else if (buildingData.IsTownHallVillage2())
				{
					m_level.GetHomeOwnerAvatar().GetChangeListener().SetVillage2TownHallLevel(i_upgLevel);
					m_level.GetHomeOwnerAvatar().SetVillage2TownHallLevel(i_upgLevel);
					m_level.GetGameObjectManagerAt(1).GetLootCart()?.RefreshResourceStorageCapacity();
				}
				else if (buildingData.IsLaboratory())
				{
					if (buildingData.GetVillageType() == 1)
					{
						m_level.GetHomeOwnerAvatar().SetLaboratoryLevelVillage2(i_upgLevel);
					}
					else
					{
						m_level.GetHomeOwnerAvatar().SetLaboratoryLevel(i_upgLevel);
					}
				}
				else if (!IsConstructing() || b_upgrading)
				{
					if (buildingData.IsPetShop())
					{
						m_level.GetHomeOwnerAvatar().SetPetShopLevel(i_upgLevel);
					}
					else if (buildingData == LogicDataTables.GetRecoveryBuildingData())
					{
						m_level.GetHomeOwnerAvatar().SetRecoveryBuildingLevel(i_upgLevel);
					}
					else if (buildingData.IsBlacksmith())
					{
						m_level.GetHomeOwnerAvatar().SetBlacksmithLevel(i_upgLevel);
					}
					else if (buildingData.IsHeroTavern())
					{
						m_level.GetHomeOwnerAvatar().SetHeroTavernLevel(i_upgLevel);
					}
				}

				if (buildingData.GetUnitProduction(i_upgLevel) >= 1)
				{
					m_level.GetHomeOwnerAvatar().SetProductionBuildingLevel(this);
				}
			}

			if (i_upgLevel != 0 || b_upgrading || !IsConstructing())
			{
				bool enable = !IsConstructing();

				EnableComponent(LogicComponentType.UNIT_PRODUCTION, enable || b_upgrading);
				EnableComponent(LogicComponentType.UNIT_UPGRADE, !b_locked);
				EnableComponent(LogicComponentType.COMBAT, enable);
				EnableComponent(LogicComponentType.VILLAGE2_UNIT, enable);
				EnableComponent(LogicComponentType.RESOURCE_PRODUCTION, enable);

				LogicUnitStorageComponent unitStorageComponent = GetUnitStorageComponent();

				if (unitStorageComponent != null)
				{
					unitStorageComponent.SetMaxCapacity(buildingData.GetCombatStorageCapacity(i_upgLevel, unitStorageComponent.GetStorageType()));
				}

				LogicBunkerComponent bunkerComponent = GetBunkerComponent();

				if (bunkerComponent != null)
				{
					bunkerComponent.SetMaxCapacity(buildingData.GetUnitStorageCapacity(i_upgLevel));
				}

				LogicDefenceUnitProductionComponent defenceUnitProductionComponent = GetDefenceUnitProduction();

				if (defenceUnitProductionComponent != null && buildingData.GetDefenceTroopDynamic())
				{
					if (m_reinforcement != null && m_reinforcement.GetCount() >= 1 && m_reinforcement.GetData() != null &&
						((LogicCombatItemData)m_reinforcement.GetData()).GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
					{
						defenceUnitProductionComponent.SetDefenceTroops((LogicCharacterData)m_reinforcement.GetData(), null, m_reinforcement.GetCount(),
																		m_reinforcement.GetLevel(), 1);
					}
					else
					{
						defenceUnitProductionComponent.SetDefenceTroops(null, null, 0, 0, 1);
					}
				}
				else if (defenceUnitProductionComponent != null)
				{
					defenceUnitProductionComponent.SetDefenceTroops(buildingData.GetDefenceTroopCharacter(i_upgLevel), buildingData.GetDefenceTroopCharacter2(i_upgLevel),
													 buildingData.GetDefenceTroopCount(i_upgLevel), buildingData.GetDefenceTroopLevel(i_upgLevel), 1);
				}

				LogicHitpointComponent hitpointComponent = GetHitpointComponent();

				if (hitpointComponent != null)
				{
					if (b_locked)
					{
						hitpointComponent.SetMaxHitpoints(0);
						hitpointComponent.SetHitpoints(0);
						hitpointComponent.SetMaxRegenerationTime(100);
					}
					else
					{
						int hitpoints = GetHitpoints(0);

						hitpointComponent.SetMaxHitpoints(hitpoints);
						hitpointComponent.SetHitpoints(hitpoints);
						hitpointComponent.SetMaxRegenerationTime(buildingData.GetRegenerationTime(i_upgLevel));
					}
				}

				LogicAttackerItemData attackerItemData = buildingData.GetAttackerItemData(i_upgLevel);

				if (GetHeroBaseComponent()?.GetHeroData() != null && buildingData.GetShareHeroCombatData())
				{
					attackerItemData = GetSharedHeroCombatData(0);
				}

				RefreshWeapon(false);

				LogicCombatComponent combatComponent = GetCombatComponent(false);

				if (attackerItemData.GetDamage(0) > 0 ||
					attackerItemData.GetDamage2() > 0 ||
					buildingData.GetAreaOfEffectSpell() != null ||
					attackerItemData.GetShockwavePushStrength() > 0 ||
					attackerItemData.GetHitSpell() != null ||
					GetComponent(LogicComponentType.WEAPON, false) != null ||
					buildingData.GetSpellOnNearbyDamage() != null ||
					buildingData.IsSeasonalDefense())
				{
					if (combatComponent == null)
					{
						combatComponent = new LogicCombatComponent(this);
						combatComponent.SetEnabled(enable);
						AddComponent(combatComponent);
					}

					combatComponent.SetData(ApplyWeaponToCombatData(attackerItemData), 100);
				}
				else if (combatComponent != null)
				{
					RemoveComponent(LogicComponentType.COMBAT);
					m_shareHeroCombatData = null;
				}

				LogicResourceProductionComponent resourceProductionComponent = GetResourceProductionComponent();

				if (resourceProductionComponent != null)
				{
					resourceProductionComponent.SetProduction(GetResourcePer100Hours(), GetResourceMax(), true);
				}

				LogicResourceStorageComponent resourceStorageComponent = GetResourceStorageComponentComponent();

				if (resourceStorageComponent != null)
				{
					LogicArrayList<int> maxStoredResourceCounts = buildingData.GetMaxStoredResourceCounts(i_upgLevel);

					if (m_currentMiniLevel >= 0 && buildingData.GetMiniLevelData() != null)
					{
						LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
						LogicArrayList<int> buffedResourceCounts = new LogicArrayList<int>(resourceTable.GetItemCount());

						for (int i = 0; i < resourceTable.GetItemCount(); i++)
						{
							buffedResourceCounts.Add(maxStoredResourceCounts[i] +
													 buildingData.GetMiniLevelData().GetMaxStoredResourceBuff(m_currentMiniLevel, (LogicResourceData)resourceTable.GetItemAt(i)));
						}

						maxStoredResourceCounts = buffedResourceCounts;
					}

					resourceStorageComponent.SetMaxArray(maxStoredResourceCounts);
					resourceStorageComponent.SetMaxPercentageArray(buildingData.GetMaxPercentageStoredResourceCounts(i_upgLevel));
				}

				SetTreasurySize();
				i_value528 = buildingData.GetSecondaryTroopCnt(i_upgLevel);

				if (m_reinforcement == null)
				{
					if (buildingData.GetDieSpellAttacker())
					{
						m_reinforcement = new LogicUnitSlot(LogicDataTables.GetLightningData(), 0, 1);
					}
					else if (buildingData.GetSecondaryTroopAttacker() == 1 || buildingData.GetDefenceTroopDynamic())
					{
						m_reinforcement = new LogicUnitSlot(LogicDataTables.GetBarbarianData(), 0, 1);
					}
					else if (buildingData.GetSecondaryTroopAttacker() == 2)
					{
						m_reinforcement = new LogicUnitSlot(LogicDataTables.GetPetByName("Barky", buildingData), 0, 1);
					}
				}

				if (buildingData.HasSpecialAbilities(i_upgLevel))
				{
					LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

					if (specialAbilityComponent == null)
					{
						specialAbilityComponent = new LogicSpecialAbilityComponent(this);
						AddComponent(specialAbilityComponent);
					}

					specialAbilityComponent.SetData(buildingData.GetSpecialAbilities(i_upgLevel), buildingData.GetSpecialAbilitiesLevel(i_upgLevel));
				}
			}
		}

		private void RemoveMiniLevelsAboveTownHall(int townHallLevel)
		{
			if (m_currentMiniLevel < 0 && !m_upgradingMiniLevel ||
				IsMiniLevelAvailable() && townHallLevel >= GetBuildingData().GetMiniLevelData().GetRequiredTownHallLevel())
			{
				return;
			}

			m_currentMiniLevel = -1;

			if (m_upgradingMiniLevel)
			{
				m_upgradingMiniLevel = false;

				if (m_constructionTimer != null)
				{
					m_constructionTimer.Destruct();
					m_constructionTimer = null;
				}

				m_level.GetWorkerManagerById(m_villageType).DeallocateWorker(this);
			}

			m_level.GetMiniLevelManager().MiniLevelsRemoved(this);
			SetUpgradeLevel(i_upgLevel);
		}

		public void SetTreasurySize()
		{
			LogicBuildingData data = GetBuildingData();
			LogicWarResourceStorageComponent component = GetWarResourceStorageComponent();

			if (data.IsAllianceCastle() && LogicDataTables.GetGlobals().TreasurySizeBasedOnTownHall())
			{
				LogicTownhallLevelData townhallLevelData = LogicDataTables.GetTownHallLevel(m_level.GetTownHallLevel(0));

				if (townhallLevelData != null)
				{
					component.SetMaxArray(townhallLevelData.GetTreasuryCaps());
					return;
				}
			}

			if (component != null)
			{
				component.SetMaxArray(data.GetMaxStoredResourceCounts(i_upgLevel));
			}
		}

		public override void LoadingFinished()
		{
			base.LoadingFinished();

			if (LogicDataTables.GetGlobals().ClampBuildingTimes())
			{
				if (IsCapitalObject())
				{
					if (i_value400 >= 1)
					{
						if (IsMaxUpgradeLevel())
						{
							CancelConstruction();
						}
						else if (i_value400 >= GetBuildingData().GetBuildCost(i_upgLevel + 1, m_level))
						{
							FinishConstruction(false, false);
						}
					}
				}
				else if (m_constructionTimer != null)
				{
					LogicBuildingData buildingData = GetBuildingData();

					int remainingSecs = m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());
					int totalSecs = 0;

					if (b_gearing)
					{
						totalSecs = buildingData.GetGearUpTime(i_upgLevel, m_level);
					}
					else if (m_upgradingMiniLevel)
					{
						totalSecs = buildingData.GetMiniLevelData().GetUpgradeTime(m_currentMiniLevel + 1, m_level);
					}
					else
					{
						int upgLevel = b_upgrading ? i_upgLevel : -1;

						if (upgLevel < buildingData.GetUpgradeLevelCount() - 1)
						{
							totalSecs = buildingData.GetConstructionTime(upgLevel + 1, m_level, 0);
						}
					}

					if (remainingSecs > totalSecs)
					{
						m_constructionTimer.StartTimer(totalSecs, m_level.GetLogicTime(), true, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
					}
				}
			}

			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

			if (homeOwnerAvatar != null)
			{
				LogicBuildingData buildingData = GetBuildingData();

				if (buildingData.IsAllianceCastle() && !b_locked)
				{
					if (homeOwnerAvatar.GetAllianceCastleLevel() != i_upgLevel)
					{
						m_level.GetHomeOwnerAvatar().GetChangeListener().SetAllianceCastleLevel(i_upgLevel);
						m_level.GetHomeOwnerAvatar().SetAllianceCastleLevel(i_upgLevel);

						LogicBuilding building = m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

						if (building != null)
						{
							building.SetTreasurySize();
						}
					}
				}
				else if (buildingData.IsTownHall())
				{
					if (homeOwnerAvatar.GetTownHallLevel() != i_upgLevel)
					{
						m_level.GetHomeOwnerAvatar().GetChangeListener().SetTownHallLevel(i_upgLevel);
						m_level.GetHomeOwnerAvatar().SetTownHallLevel(i_upgLevel);

						LogicBuilding building = m_level.GetGameObjectManagerAt(0).GetAllianceCastle();

						if (building != null)
						{
							building.SetTreasurySize();
						}
					}
				}
				else if (buildingData.IsTownHallVillage2())
				{
					if (homeOwnerAvatar.GetVillage2TownHallLevel() != i_upgLevel)
					{
						m_level.GetHomeOwnerAvatar().GetChangeListener().SetVillage2TownHallLevel(i_upgLevel);
						m_level.GetHomeOwnerAvatar().SetVillage2TownHallLevel(i_upgLevel);
						m_level.GetGameObjectManagerAt(1).GetLootCart()?.RefreshResourceStorageCapacity();
					}
				}
				else if (buildingData.IsLaboratory())
				{
					if (buildingData.GetVillageType() == 1)
					{
						homeOwnerAvatar.SetLaboratoryLevelVillage2(i_upgLevel);
					}
					else
					{
						homeOwnerAvatar.SetLaboratoryLevel(i_upgLevel);
					}
				}
				else if (!IsConstructing() || b_upgrading)
				{
					if (buildingData.IsPetShop())
					{
						homeOwnerAvatar.SetPetShopLevel(i_upgLevel);
					}
					else if (buildingData == LogicDataTables.GetRecoveryBuildingData())
					{
						homeOwnerAvatar.SetRecoveryBuildingLevel(i_upgLevel);
					}
					else if (buildingData.IsBlacksmith())
					{
						homeOwnerAvatar.SetBlacksmithLevel(i_upgLevel);
					}
					else if (buildingData.IsHeroTavern())
					{
						homeOwnerAvatar.SetHeroTavernLevel(i_upgLevel);
					}
				}

				if (buildingData.GetUnitProduction(i_upgLevel) >= 1)
				{
					homeOwnerAvatar.SetProductionBuildingLevel(this);
				}

				RemoveMiniLevelsAboveTownHall(homeOwnerAvatar.GetTownHallLevel());
			}

			LogicBuildingData data = GetBuildingData();
			LogicAttackerItemData attackerItemData = data.GetAttackerItemData(i_upgLevel);
			LogicCombatComponent combatComponent = GetCombatComponent();

			if (combatComponent != null)
			{
				if (combatComponent.GetAttackerItemData().GetTargetingConeAngle() >= 1)
				{
					i_direction = 1000 * combatComponent.GetAimAngle(m_level.GetActiveLayout(m_villageType), false);
				}
				else if (data.IsWorkerBuilding())
				{
					b_value351 = false;
				}
				else
				{
					LogicBuilding townHall = GetGameObjectManager().GetTownHall(m_stage);

					if (townHall != null)
					{
						i_direction = 1000 * LogicMath.GetAngle(GetMidX() - townHall.GetMidX(), GetMidY() - townHall.GetMidY());
					}
				}

				LogicHeroData heroData = GetHeroBaseComponent()?.GetHeroData();

				if (heroData != null && data.GetShareHeroCombatData())
				{
					int heroUpgLevel = homeOwnerAvatar.GetUnitUpgradeLevel(heroData);

					attackerItemData = GetSharedHeroCombatData(heroUpgLevel);

					if (homeOwnerAvatar.IsHeroAvailableForDefense(heroData))
					{
						LogicHitpointComponent hitpointComponent = GetHitpointComponent();

						if (hitpointComponent != null && !b_locked && m_level.IsInCombatState())
						{
							hitpointComponent.SetMaxHitpoints(heroData.GetHitpoints(heroUpgLevel));
							hitpointComponent.SetHitpoints(heroData.GetHitpoints(heroUpgLevel));
							hitpointComponent.SetMaxRegenerationTime(data.GetRegenerationTime(i_upgLevel));
						}
					}
					else
					{
						combatComponent.SetEnabled(false);
					}
				}
			}

			GetCombatComponent(false)?.SetData(ApplyWeaponToCombatData(attackerItemData), 100);
		}

		public override void GetChecksum(ChecksumHelper checksum, bool includeGameObjects)
		{
			checksum.StartObject("LogicBuilding");

			base.GetChecksum(checksum, includeGameObjects);

			if (GetComponent(LogicComponentType.RESOURCE_PRODUCTION) != null)
			{
				GetComponent(LogicComponentType.RESOURCE_PRODUCTION).GetChecksum(checksum);
			}

			checksum.EndObject();
		}

		public override int GetDirection()
		{
			return i_direction / 1000;
		}

		public override bool IsHidden()
		{
			return b_hidden;
		}

		public override LogicGameObjectType GetGameObjectType()
		{
			return LogicGameObjectType.BUILDING;
		}

		public LogicAttackerItemData GetSharedHeroCombatData(int heroUpgLevel)
		{
			m_shareHeroCombatData = GetHeroBaseComponent().GetHeroData().GetAttackerItemData(heroUpgLevel).Clone();
			m_shareHeroCombatData.AddAttackRange(72704 * GetBuildingData().GetWidth() / 200);

			return m_shareHeroCombatData;
		}

		/// <summary>The full hitpoints of the current level (0), the next level (1), the last level (2) or the next mini level (4).</summary>
		public int GetHitpoints(int statGetType)
		{
			LogicBuildingData buildingData = GetBuildingData();
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();
			LogicMiniLevelData miniLevelData = buildingData.GetMiniLevelData();

			int upgLevel = i_upgLevel;

			if (statGetType == 2)
			{
				upgLevel = buildingData.GetUpgradeLevelCount() - 1;
			}
			else if (statGetType == 1)
			{
				upgLevel = upgLevel < 0 ? 0 : LogicMath.Min(upgLevel + 1, buildingData.GetUpgradeLevelCount() - 1);
			}

			int hitpoints = buildingData.GetHitpoints(upgLevel);

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(53))
			{
				hitpoints = specialAbilityComponent.GetHealthOverride(statGetType) / 100;
			}

			if (statGetType == 1 || miniLevelData == null)
			{
				return hitpoints;
			}

			int miniLevel = m_currentMiniLevel;

			if (statGetType == 4)
			{
				miniLevel = miniLevel < 0 ? 0 : LogicMath.Min(miniLevel + 1, miniLevelData.GetLevelCount() - 1);
			}
			else if (statGetType == 2)
			{
				miniLevel = miniLevelData.GetLevelCount() - 1;
			}

			return miniLevel >= 0 ? hitpoints + miniLevelData.GetHitpoints(miniLevel) : hitpoints;
		}

		public LogicAttackerItemData ApplyWeaponToCombatData(LogicAttackerItemData attackerItemData)
		{
			if (m_shareHeroCombatData != attackerItemData)
			{
				m_shareHeroCombatData = null;

				LogicWeaponComponent weaponComponent = (LogicWeaponComponent)GetComponent(LogicComponentType.WEAPON, false);

				if (weaponComponent != null)
				{
					m_shareHeroCombatData = attackerItemData.Clone();
					m_shareHeroCombatData.ApplyWeaponData(weaponComponent.GetWeaponComponentData());

					return m_shareHeroCombatData;
				}
			}

			return attackerItemData;
		}

		public void UpdateAoe()
		{
			if (IsAlive())
			{
				bool altAttackMode = GetCombatComponent(false).UseAltAttackMode(m_level.GetActiveLayout(m_villageType), false);

				LogicGameObject gameObject = GetGameObjectManager().GetClosestGameObject(GetMidX(), GetMidY(), m_filter);

				if (gameObject != null)
				{
					int attackRange = GetCombatComponentData().GetAttackRange(altAttackMode);

					if (gameObject.GetPosition().GetDistanceSquaredTo(GetMidX(), GetMidY()) < attackRange * attackRange)
					{
						if (m_areaOfEffectSpell == null)
						{
							LogicSpellData spellData = altAttackMode ? GetBuildingData().GetAltAreaOfEffectSpell() : GetBuildingData().GetAreaOfEffectSpell();

							m_areaOfEffectSpell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(spellData, m_level, m_villageType, m_stage);
							m_areaOfEffectSpell.InitAsDefensiveAoe();
							m_areaOfEffectSpell.SetUpgradeLevel(i_upgLevel);
							m_areaOfEffectSpell.SetInitialPosition(GetMidX(), GetMidY());

							GetGameObjectManager().AddGameObject(m_areaOfEffectSpell, -1);
						}

						return;
					}
				}
			}

			if (m_areaOfEffectSpell != null)
			{
				m_areaOfEffectSpell.SetValue324(true);
				m_areaOfEffectSpell = null;
			}
		}

		public void UpdateSpellOnNearbyDamage()
		{
			if (!IsAlive())
			{
				return;
			}

			LogicArrayList<LogicComponent> components = GetComponentManager().GetComponents(LogicComponentType.HITPOINT);

			int attackRange = GetCombatComponentData().GetAttackRange(false);
			bool damagedNearby = false;

			for (int i = 0; i < components.Size() && !damagedNearby; i++)
			{
				LogicHitpointComponent hitpointComponent = (LogicHitpointComponent)components[i];
				LogicGameObject parent = hitpointComponent.GetParent();

				if (parent.IsValidTarget272() && !parent.IsHidden() && hitpointComponent.GetHitpoints() != 0 &&
					hitpointComponent.GetTeam() == GetHitpointComponent().GetTeam())
				{
					int distanceX = GetMidX() - parent.GetMidX();
					int distanceY = GetMidY() - parent.GetMidY();

					if (LogicMath.Abs(distanceX) <= attackRange && LogicMath.Abs(distanceY) <= attackRange &&
						distanceX * distanceX + distanceY * distanceY < attackRange * attackRange)
					{
						damagedNearby = hitpointComponent.GetHitpoints() < hitpointComponent.GetMaxHitpoints();
					}
				}
			}

			int remainingTime = i_value416 - GetCombatComponent().GetTickLength();

			i_value416 = LogicMath.Max(remainingTime, 0);

			if (damagedNearby)
			{
				if (remainingTime <= 0)
				{
					b_value353 = true;
				}
			}
			else
			{
				i_value416 = LogicMath.Max(i_value416, GetCombatComponentData().GetAttackSpeed());
			}

			if (b_value353 && m_level.GetBattleLog().GetBattleStarted())
			{
				LogicCombatComponent combatComponent = GetCombatComponent();

				if (combatComponent.GetDeployedHousingSpace() >= combatComponent.GetAttackerItemData().GetWakeUpSpace() && combatComponent.GetWakeUpTime() == 0)
				{
					b_value353 = false;
					i_value416 = GetCombatComponentData().GetAttackCooldownOverride() + GetCombatComponentData().GetAttackSpeed();

					LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(GetBuildingData().GetSpellOnNearbyDamage(), m_level, m_villageType,
																							m_stage);

					spell.SetUpgradeLevel(0);
					spell.SetInitialPosition(GetMidX(), GetMidY());
					spell.AllowDestruction(true);
					spell.SetTeam(GetHitpointComponent().GetTeam());

					GetGameObjectManager().AddGameObject(spell, -1);
				}
			}
		}

		public void SpawnUnitsFromBuilding(LogicSpawnUnitFromBuildingConf conf)
		{
			if (conf != null && conf.GetBuilding() == m_data && conf.GetTroop() != null)
			{
				LogicCharacterData troopData = conf.GetTroop();

				int upgLevel = troopData.UseUpgradeLevelByTownHall() ? m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(troopData) : conf.GetTroopLevel();

				SpawnEventParams spawnEventParams = new SpawnEventParams(troopData, conf.GetTroopCount(), upgLevel);

				spawnEventParams.SetPosition(GetMidX(), GetMidY());
				spawnEventParams.SetShieldTime(conf.GetInvulnerableTime());
				spawnEventParams.SetValue49(true);
				spawnEventParams.SetValue48(conf.GetForcedSide() != 0 ? conf.GetForcedSide() == 1 : conf.GetBuilding().GetSecondaryTroopAttacker() > 0);

				SpawnEvent(spawnEventParams);
			}
		}

		public override LogicCharacter SpawnEvent(SpawnEventParams spawnEventParams)
		{
			LogicCharacterData data = spawnEventParams.GetData();

			int upgLevel = spawnEventParams.GetUpgradeLevel();

			if (data == null)
			{
				data = GetBuildingData().GetSecondaryTroop();

				if (data == null)
				{
					return null;
				}

				upgLevel = GetBuildingData().GetSecondaryTroopLvl(i_upgLevel) - 1;
			}

			upgLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);

			int count = spawnEventParams.GetCount();
			int radius = 700;

			if (count == 0)
			{
				LogicCombatComponent combatComponent = GetCombatComponent();

				if (combatComponent != null && combatComponent.GetAttackerItemData().GetSummonTroopCount() >= 1)
				{
					count = combatComponent.GetAttackerItemData().GetSummonTroopCount();
					radius = combatComponent.GetDamageRadius();
				}
			}

			int team = spawnEventParams.GetValue48() ? 0 : GetHitpointComponent().GetTeam();

			LogicVector2 position = new LogicVector2();
			LogicCharacter character = null;

			for (int i = 0; i < count; i++)
			{
				int angle = 59 * m_globalId % 360 + 360 * i / count;

				if (data.IsFlying())
				{
					position.Set(spawnEventParams.GetX() + LogicMath.Sin(angle + 90) / 2, spawnEventParams.GetY() + LogicMath.Sin(angle) / 2);

					if (count == 1)
					{
						radius = 0;
						position.Set(spawnEventParams.GetX(), spawnEventParams.GetY());
					}
				}
				else if (data.GetSpeed() == 0)
				{
					position.Set(spawnEventParams.GetX(), spawnEventParams.GetY());
				}
				else if (!GetTileMap().GetNearestPassablePosition(spawnEventParams.GetX(), spawnEventParams.GetY(), position,
																	   m_level.GetValue1296() != null
																		   ? LogicDataTables.GetGlobals().GetMaxSpawnDistanceCapital()
																		   : LogicDataTables.GetGlobals().GetMaxSpawnDistance(), null))
				{
					continue;
				}

				character = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(data, m_level, m_villageType, m_stage);
				character.SetInitialPosition(position.m_x, position.m_y);

				if (upgLevel >= 1)
				{
					character.SetUpgradeLevel(upgLevel);
				}

				character.GetHitpointComponent()?.SetTeam(team);

				if (spawnEventParams.GetValue49() && character.IsPet())
				{
					LogicCharacter hero = GetGameObjectManager().GetClosestAttackingHero(character.GetPosition());

					if (hero != null)
					{
						character.GetCombatComponent().SetMaster(hero, ((LogicPetData)data).GetLeashLength(), false);
					}
				}

				if (radius >= 1)
				{
					position.Set(LogicMath.Sin(angle + 90) * radius / 1024, LogicMath.Sin(angle) * radius / 1024);

					int pushbackSpeed = LogicMath.Max(character.GetCharacterData().GetPushbackSpeed(), 1);

					character.GetMovementComponent().GetMovementSystem().ManualPushBack(position, 2 * radius / (3 * pushbackSpeed), m_globalId, false, false);
				}

				if (data.IsJumper() || team == 1 && LogicDataTables.GetGlobals().EnableDefendingAllianceTroopJump())
				{
					character.GetMovementComponent().EnableJump(3600000);
					character.GetCombatComponent().RefreshTarget(true);
				}

				if (m_level.GetValue1296() != null)
				{
					GetGameObjectManager().AddPersistedUnit(character);
				}

				if (spawnEventParams.GetShieldTime() >= 1)
				{
					character.GetHitpointComponent().SetShield(spawnEventParams.GetShieldTime(), 100);
				}

				GetGameObjectManager().AddGameObject(character, -1);
			}

			return character;
		}

		public void UpdateAura()
		{
			if (IsAlive())
			{
				LogicBuildingData data = GetBuildingData();

				if (data.GetShareHeroCombatData())
				{
					LogicHeroBaseComponent heroBaseComponent = GetHeroBaseComponent();

					if (heroBaseComponent != null)
					{
						LogicHeroData heroData = heroBaseComponent.GetHeroData();
						LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

						if (homeOwnerAvatar.IsHeroAvailableForDefense(heroData))
						{
							int heroUpgLevel = homeOwnerAvatar.GetUnitUpgradeLevel(heroData);

							LogicSpellData auraSpell = heroData.GetAuraSpell(heroUpgLevel);

							if (auraSpell != null)
							{
								if (m_auraSpell != null)
								{
									if (!m_auraSpell.GetHitsCompleted())
									{
										return;
									}

									GetGameObjectManager().RemoveGameObject(m_auraSpell);
									m_auraSpell = null;
								}

								if (m_level.GetBattleLog().GetBattleStarted())
								{
									LogicCombatComponent combatComponent = GetCombatComponent();

									if (combatComponent != null && combatComponent.GetDeployedHousingSpace() >= combatComponent.GetAttackerItemData().GetWakeUpSpace() &&
										combatComponent.GetWakeUpTime() == 0)
									{
										m_auraSpell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(auraSpell, m_level, m_villageType, m_stage);
										m_auraSpell.SetUpgradeLevel(heroData.GetAuraSpellLevel(heroUpgLevel));
										m_auraSpell.SetInitialPosition(GetMidX(), GetMidY());
										m_auraSpell.AllowDestruction(false);
										m_auraSpell.SetTeam(GetHitpointComponent().GetTeam());

										GetGameObjectManager().AddGameObject(m_auraSpell, -1);
									}
								}
							}
						}
					}
				}
			}
			else if (m_auraSpell != null)
			{
				GetGameObjectManager().RemoveGameObject(m_auraSpell);
				m_auraSpell = null;
			}
		}

		public int GetTurnSpeed()
		{
			LogicSpecialAbilityComponent specialAbilityComponent = GetSpecialAbilityComponent();

			if (specialAbilityComponent != null && specialAbilityComponent.HasOverrideActive(67))
			{
				return specialAbilityComponent.GetTurnSpeed();
			}

			return GetBuildingData().GetTurnSpeed();
		}

		public bool IsBroken()
		{
			LogicHitpointComponent hitpointComponent = GetHitpointComponent();
			return hitpointComponent != null && hitpointComponent.GetHitpoints() != hitpointComponent.GetMaxHitpoints();
		}

		public int GetStealableResourceCount()
		{
			LogicResourceStorageComponent resourceStorageComponent = GetResourceStorageComponentComponent();
			LogicResourceData storedResource = resourceStorageComponent?.GetStoredResource();

			if (storedResource != null)
			{
				return resourceStorageComponent.GetStealableResourceCount(storedResource.GetInstanceID());
			}

			LogicResourceProductionComponent resourceProductionComponent = GetResourceProductionComponent();

			return resourceProductionComponent != null && resourceProductionComponent.GetResourceData() != null ? resourceProductionComponent.GetStealableResourceCount() : 0;
		}

		public LogicResourceData GetStealableResourceType()
		{
			LogicResourceStorageComponent resourceStorageComponent = GetResourceStorageComponentComponent();

			return resourceStorageComponent != null ? resourceStorageComponent.GetStoredResource() : GetResourceProductionComponent()?.GetResourceData();
		}

		public LogicAttackerItemData GetCombatComponentData()
		{
			return m_shareHeroCombatData ?? GetBuildingData().GetAttackerItemData(i_upgLevel);
		}

		public void AttachAttacker()
		{
			int selectedWallTime = LogicDataTables.GetGlobals().GetSelectedWallTime();

			if (selectedWallTime > 0 && IsWall())
			{
				if (i_selectedWallTime == 0)
				{
					i_selectedWallTime = selectedWallTime;
					RefreshPassable();
					GetTileMap().GetPathFinder().InvalidateCache();
				}

				i_selectedWallTime = selectedWallTime;
			}
		}

		public bool IsShootyTownHall()
		{
			return GetBuildingData().IsTownHall() && GetCombatComponentData().GetDamage(0) > 0;
		}

		public bool IsSpawingTroopsAfterDeath()
		{
			return GetBuildingData().GetSecondaryTroop() != null;
		}

		public void CastSpellOnDamageEvent()
		{
			LogicWeaponComponent weaponComponent = GetWeaponComponent();
			LogicSpellData spellData = weaponComponent?.GetWeaponComponentData()?.GetSpellOnDamage();

			if (spellData != null)
			{
				LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(spellData, m_level, m_villageType, m_stage);

				spell.SetUpgradeLevel(weaponComponent.GetWeaponLevel());
				spell.SetInitialPosition(GetMidX(), GetMidY());
				spell.SetTeam(GetHitpointComponent().GetTeam());

				GetGameObjectManager().AddGameObject(spell, -1);
			}
		}

		public void SetReinforcements(LogicCombatItemData data, int upgLevel, int count)
		{
			LogicBuildingData buildingData = GetBuildingData();

			if (buildingData.GetSecondaryTroopAttacker() > 0 ||
				data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL && buildingData.GetDieSpellAttacker() ||
				buildingData.GetDefenceTroopDynamic())
			{
				m_reinforcement = new LogicUnitSlot(data, upgLevel, count);
			}
		}

		/// <summary>What the clan pays for the next level.</summary>
		public int GetTotalCapitalConstructionCost()
		{
			return GetBuildingData().GetBuildCost(i_upgLevel + 1, m_level);
		}

		/// <summary>What the clan still has to pay for the upgrade that has started.</summary>
		public int GetRemainingCapitalDonationProgress()
		{
			return i_value400 < 1 ? 0 : LogicMath.Max(GetTotalCapitalConstructionCost() - i_value400, 0);
		}

		public override bool HasOngoingCapitalUpgrade()
		{
			return i_value400 > 0;
		}

		public override bool CanHaveCapitalUpgrade()
		{
			return CanUpgrade(false);
		}

		public override AllianceCapitalUpgradeEntry GetCapitalUpgradeEntry()
		{
			// v17.360.13 LogicBuilding::getCapitalUpgradeEntry (0x100AEC6A8)
			if (i_value400 <= 0 && !CanUpgrade(false))
			{
				return null;
			}

			LogicWeaponComponent weaponComponent = GetWeaponComponent();

			if (weaponComponent != null && !weaponComponent.IsMaxUpgradeLevel())
			{
				return new AllianceCapitalUpgradeEntry(this, true, weaponComponent.GetWeaponLevel(), weaponComponent.GetValue36(), weaponComponent.GetTotalCapitalUpgradeCost());
			}

			return new AllianceCapitalUpgradeEntry(this, false, i_upgLevel, i_value400, GetTotalCapitalConstructionCost());
		}

		public override LogicGameObject ApplyCapitalUpgradeEntry(AllianceCapitalUpgradeEntry entry)
		{
			// v17.360.13 LogicBuilding::applyCapitalUpgradeEntry (0x100AEC7A4)
			if (entry.GetValue36() != i_upgLevel)
			{
				Debugger.Print("Level mismatch in LogicBuilding::applyCapitalUpgradeEntry");
				return this;
			}

			if (entry.IsValue32())
			{
				LogicWeaponComponent weaponComponent = GetWeaponComponent();

				if (!weaponComponent.IsUpgrading())
				{
					weaponComponent.StartUpgrade(true);
				}
			}
			else if (!IsConstructing())
			{
				if (i_upgLevel != 0 || !b_locked)
				{
					StartUpgrading(true, false, false);
				}
				else
				{
					StartConstructing(true);
				}
			}

			int previousProgress = i_value400;

			i_value400 = LogicMath.Min(entry.GetValue40(), GetTotalCapitalConstructionCost());

			if (i_value400 >= GetTotalCapitalConstructionCost())
			{
				FinishConstruction(false, true);
			}
			else if (previousProgress <= 0)
			{
				m_listener?.RefreshState();
			}

			return this;
		}

		/// <summary>The house in the Clan Capital where the member lives.</summary>
		public bool IsClanHouse(LogicLong avatarId)
		{
			if (m_data == LogicDataTables.GetCapitalHouse())
			{
				LogicAllianceMemberHomeComponent homeComponent = GetAllianceMemberHomeComponent();
				return homeComponent != null && homeComponent.IsOccupied() && homeComponent.GetAvatarId().Equals(avatarId);
			}

			return false;
		}

		public LogicMiniLevelData GetMiniLevelData()
		{
			return GetBuildingData().GetMiniLevelData();
		}

		public bool HasMiniLevelUpgrades()
		{
			return IsMiniLevelAvailable() && m_currentMiniLevel < GetBuildingData().GetMiniLevelData().GetLevelCount() - 1;
		}
	}
}