using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Battle
{
	public class LogicBattleLog
	{
		private LogicLevel m_level;
		private LogicLong m_attackerHomeId = new LogicLong();
		private LogicLong m_defenderHomeId = new LogicLong();
		private LogicLong m_attackerAllianceId = new LogicLong();
		private LogicLong m_defenderAllianceId = new LogicLong();

		private readonly LogicArrayList<LogicDataSlot> m_stolenResources = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_extraStolenResources = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_totalResources = new LogicArrayList<LogicDataSlot>(); // one slot per resource, null for the ones of a clan war
		private readonly LogicArrayList<LogicDataSlot> m_castedUnitCount = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_castedSpellCount = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_unitLevelCount = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicUnitSlot> m_castedAllianceUnitCount = new LogicArrayList<LogicUnitSlot>();
		private readonly LogicArrayList<LogicUnitSlot> m_castedAllianceSpellCount = new LogicArrayList<LogicUnitSlot>();
		private readonly LogicArrayList<LogicUnitSlot> m_deployedDefenderAllianceUnits = new LogicArrayList<LogicUnitSlot>();
		private readonly LogicArrayList<LogicUnitSlot> m_defenderAllianceUnits = new LogicArrayList<LogicUnitSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_costCount = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_skins = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_characterItems = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<LogicDataSlot> m_defenderHeroes = new LogicArrayList<LogicDataSlot>();
		private readonly LogicArrayList<int> m_seasonalArchetypes = new LogicArrayList<int>();
		private readonly LogicArrayList<LogicDataSlot> m_seasonalModules = new LogicArrayList<LogicDataSlot>();

		private LogicUnitSlot m_value456; // the first siege machine of the attack

		private int i_battleTime;
		private int i_prepTime;
		private int i_tacticalViewTime;
		private int i_villageType;
		private int i_stage;
		private int i_battleModifier; // global ID, 0 without one
		private int i_boostedEventTroop; // global ID
		private int i_attackerBuilderHallLevel;
		private int i_defenderBuilderHallLevel;
		private int i_attackerStars;
		private int i_attackerScore;
		private int i_defenderScore;
		private int i_deployedHousingSpace;
		private int i_destructionPercentage;
		private int i_startDestructionPercentage;
		private int i_startStars;
		private int i_totalDefenseBonus;
		private int i_capitalAttackBonus;
		private int i_originalAttackerScore;
		private int i_originalDefenderScore;
		private int i_attackerAllianceBadgeId;
		private int i_defenderAllianceBadgeId;
		private int i_armyDeploymentPercentage;
		private int i_lootMultiplierByTownHallDiff;
		private int m_attackerAllianceLevel = -1;
		private int m_defenderAllianceLevel = -1;

		private string m_attackerAllianceName = string.Empty;
		private string m_defenderAllianceName = string.Empty;
		private string m_attackerName = string.Empty;
		private string m_defenderName = string.Empty;

		private bool b_battleStarted;
		private bool b_battleEnded;
		private bool b_townhallDestroyed;
		private bool b_startTownHallDestroyed;
		private bool b_allianceUsed;
		private bool b_maxOutArmyUsed;
		private bool b_heroPotionUsed;
		private bool b_legendaryMatch;

		public LogicBattleLog(LogicLevel level)
		{
			m_level = level;
		}

		public void Destruct()
		{
			m_level = null;
			m_attackerAllianceName = null;
			m_defenderAllianceName = null;
			m_attackerName = null;
			m_defenderName = null;
			m_attackerHomeId = null;
			m_defenderHomeId = null;
			m_attackerAllianceId = null;
			m_defenderAllianceId = null;
		}

		public int GetVillageType()
		{
			return i_villageType;
		}

		public void SetVillageType(int value)
		{
			i_villageType = value;
		}

		public int GetStage()
		{
			return i_stage;
		}

		public void SetStage(int stage)
		{
			i_stage = stage;
		}

		public int GetBattleModifier()
		{
			return i_battleModifier;
		}

		public void SetBattleModifier(int globalId)
		{
			i_battleModifier = globalId;
		}

		/// <returns>the first siege machine of the attack, null without one</returns>
		public LogicUnitSlot GetValue456()
		{
			return m_value456;
		}

		public void SetMaxOutArmyUsed(bool used)
		{
			b_maxOutArmyUsed = used;
		}

		public void SetHeroPotionUsed(bool used)
		{
			b_heroPotionUsed = used;
		}

		public void SetBoostedEventTroop(int globalId)
		{
			i_boostedEventTroop = globalId;
		}

		/// <summary>An attack of the Legend League.</summary>
		public void SetLegendaryMatch(bool legendaryMatch)
		{
			b_legendaryMatch = legendaryMatch;
		}

		public void SetAttackerBuilderHallLevel(int level)
		{
			i_attackerBuilderHallLevel = level;
		}

		public void SetDefenderBuilderHallLevel(int level)
		{
			i_defenderBuilderHallLevel = level;
		}

		/// <summary>v17.360.13 LogicBattleLog::setDefenderHeroes (0x100781D2C)</summary>
		public void SetDefenderHeroes(LogicArrayList<LogicDataSlot> heroes)
		{
			m_defenderHeroes.Clear();
			m_defenderHeroes.AddAll(heroes);
		}

		/// <summary>v17.360.13 LogicBattleLog::setSeasonalArchetypes (0x100781F64)</summary>
		public void SetSeasonalArchetypes(LogicArrayList<int> archetypes)
		{
			m_seasonalArchetypes.Clear();
			m_seasonalArchetypes.AddAll(archetypes);
		}

		/// <summary>v17.360.13 LogicBattleLog::setSeasonalModules (0x100782118)</summary>
		public void SetSeasonalModules(LogicArrayList<LogicDataSlot> modules)
		{
			m_seasonalModules.Clear();
			m_seasonalModules.AddAll(modules);
		}

		public int GetStars()
		{
			return (i_destructionPercentage >= 50 ? 1 : 0) + (i_destructionPercentage == 100 ? 1 : 0) + (b_townhallDestroyed ? 1 : 0);
		}

		public bool GetTownHallDestroyed()
		{
			return b_townhallDestroyed;
		}

		public int GetCapitalAttackBonus()
		{
			return i_capitalAttackBonus;
		}

		public void SetCapitalAttackBonus(int count)
		{
			i_capitalAttackBonus = count;
		}

		public int GetStartStars()
		{
			return i_startStars;
		}

		public void SetStartStars(int stars)
		{
			i_startStars = stars;
		}

		public int GetStartDestructionPercentage()
		{
			return i_startDestructionPercentage;
		}

		public void SetStartDestructionPercentage(int percentage)
		{
			i_startDestructionPercentage = percentage;
		}

		public void SetStartTownHallDestroyed(bool destroyed)
		{
			b_startTownHallDestroyed = destroyed;
		}

		public void SetTownHallDestroyed(bool destroyed)
		{
			b_townhallDestroyed = destroyed;
		}

		/// <summary>v17.360.13 LogicBattleLog::getStolenResource (0x1007829E4)</summary>
		public int GetStolenResource(LogicResourceData data)
		{
			return LogicDataSlot.GetCount(m_stolenResources, data);
		}

		/// <summary>v17.360.13 LogicBattleLog::getExtraStolenResource (0x100782D7C)</summary>
		public int GetExtraStolenResource(LogicResourceData data)
		{
			return LogicDataSlot.GetCount(m_extraStolenResources, data);
		}

		/// <summary>v17.360.13 LogicBattleLog::getTotalResources (0x1007829EC)</summary>
		public int GetTotalResources(LogicResourceData data)
		{
			return m_totalResources[data.GetInstanceID()].GetCount();
		}

		/// <summary>What can still be stolen. v17.360.13 LogicBattleLog::getAvailableResourcesForHUD (0x100782990)</summary>
		public int GetAvailableResourcesForHUD(LogicResourceData data)
		{
			return LogicMath.Max(GetTotalResources(data) - GetStolenResource(data), 0);
		}

		/// <summary>v17.360.13 LogicBattleLog::increaseStolenResourceCount (0x100781020)</summary>
		public void IncreaseStolenResourceCount(LogicResourceData data, int count, int extraCount)
		{
			if (m_level != null)
			{
				m_level.GetActionsTracker().IncreaseLoot(data, count + extraCount);
			}

			LogicDataSlot.AddCount(m_extraStolenResources, data, extraCount);
			LogicDataSlot.AddCount(m_stolenResources, data, count);
		}

		public LogicArrayList<LogicDataSlot> GetCastedSpells()
		{
			return m_castedSpellCount;
		}

		public LogicArrayList<LogicDataSlot> GetCastedUnits()
		{
			return m_castedUnitCount;
		}

		public LogicArrayList<LogicUnitSlot> GetCastedAllianceUnits()
		{
			return m_castedAllianceUnitCount;
		}

		/// <summary>v17.360.13 LogicBattleLog::getCombatCost (0x100781014)</summary>
		public int GetCombatCost(LogicResourceData data)
		{
			return LogicDataSlot.GetCount(m_costCount, data);
		}

		/// <summary>v17.360.13 LogicBattleLog::forceBattleStarted (0x100782A3C)</summary>
		public void ForceBattleStarted()
		{
			b_battleStarted = true;
		}

		/// <summary>
		///     A battle for fun, a duel or a raid counts from the first moment, any other from the first unit or spell. v17.360.13
		///     LogicBattleLog::getBattleStarted (0x100782A48).
		/// </summary>
		public bool GetBattleStarted()
		{
			if (b_battleStarted)
			{
				return true;
			}

			switch (m_level.GetMatchType())
			{
				case 3:
				case 7:
				case 8:
				case 11:
				case 13:
					return true;
				case 9:
					if (LogicNpcAvatar.GetTrainerAvatar(m_level.GetHomeOwnerAvatar()) == null)
					{
						return true;
					}

					break;
			}

			return HasDeployedUnitsOrSpells();
		}

		/// <summary>v17.360.13 LogicBattleLog::hasDeployedUnitsOrSpells (0x100782350)</summary>
		public bool HasDeployedUnitsOrSpells()
		{
			return m_castedUnitCount.Size() > 0 || m_castedSpellCount.Size() > 0 || m_castedAllianceUnitCount.Size() > 0 ||
				   m_castedAllianceSpellCount.Size() > 0;
		}

		/// <summary>The attacker used this unit, their own one or one of the clan.</summary>
		public bool IsDeployed(LogicData data)
		{
			if (LogicDataSlot.GetCount(m_castedUnitCount, data) > 0)
			{
				return true;
			}

			for (int i = 0; i < m_castedAllianceUnitCount.Size(); i++)
			{
				if (m_castedAllianceUnitCount[i].GetData() == data && m_castedAllianceUnitCount[i].GetCount() > 0)
				{
					return true;
				}
			}

			return false;
		}

		public bool GetBattleEnded()
		{
			return b_battleEnded;
		}

		public void SetBattleEnded(int battleTime)
		{
			i_battleTime = battleTime;
			b_battleEnded = true;
		}

		// Inlined reads at +288 and +292 in LogicLevel::combineStackedBattleLogs (0x100BAA7F0).
		internal int GetBattleTime() => i_battleTime;
		internal int GetPrepTime() => i_prepTime;

		public int GetTacticalViewTime()
		{
			return i_tacticalViewTime;
		}

		public void SetTacticalViewTime(int value)
		{
			i_tacticalViewTime = value;
		}

		public void SetPrepTime(int prepTime)
		{
			i_prepTime = prepTime;
		}

		public void SetAttackerHomeId(LogicLong homeId)
		{
			m_attackerHomeId = homeId;
		}

		public LogicLong GetDefenderHomeId()
		{
			return m_defenderHomeId;
		}

		public void SetDefenderHomeId(LogicLong homeId)
		{
			m_defenderHomeId = homeId;
		}

		public void SetAttackerAllianceId(LogicLong allianceId)
		{
			m_attackerAllianceId = allianceId;
		}

		public void SetDefenderAllianceId(LogicLong allianceId)
		{
			m_defenderAllianceId = allianceId;
		}

		public void SetAttackerAllianceBadge(int badgeId)
		{
			i_attackerAllianceBadgeId = badgeId;
		}

		public void SetDefenderAllianceBadge(int badgeId)
		{
			i_defenderAllianceBadgeId = badgeId;
		}

		public void SetAttackerAllianceLevel(int level)
		{
			m_attackerAllianceLevel = level;
		}

		public void SetDefenderAllianceLevel(int level)
		{
			m_defenderAllianceLevel = level;
		}

		public void SetAttackerAllianceName(string name)
		{
			m_attackerAllianceName = name;
		}

		public void SetDefenderAllianceName(string name)
		{
			m_defenderAllianceName = name;
		}

		/// <summary>v17.360.13 LogicBattleLog::setAttackerBonusStarsPreBattle (0x100782AF4)</summary>
		public void SetAttackerBonusStarsPreBattle(int stars)
		{
			i_attackerStars = stars;
		}

		public void SetAttackerScore(int count)
		{
			i_attackerScore = count;
		}

		public void SetDefenderScore(int count)
		{
			i_defenderScore = count;
		}

		public void SetOriginalAttackerScore(int count)
		{
			i_originalAttackerScore = count;
		}

		public void SetOriginalDefenderScore(int count)
		{
			i_originalDefenderScore = count;
		}

		public void SetAttackerName(string name)
		{
			m_attackerName = name;
		}

		public void SetDefenderName(string name)
		{
			m_defenderName = name;
		}

		/// <summary>v17.360.13 LogicBattleLog::setAllianceCastleUsed (0x100782D00)</summary>
		public void SetAllianceCastleUsed()
		{
			b_allianceUsed = true;
		}

		public bool IsAllianceUsed()
		{
			return b_allianceUsed;
		}

		/// <summary>v17.360.13 LogicBattleLog::calculateAvailableResources (0x10078239C)</summary>
		public void CalculateAvailableResources(LogicLevel level, int matchType)
		{
			m_totalResources.Clear();

			LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			for (int i = 0; i < resourceTable.GetItemCount(); i++)
			{
				LogicResourceData data = (LogicResourceData)resourceTable.GetItemAt(i);
				LogicResourceData warResourceReferenceData = data.GetWarResourceReferenceData();
				LogicDataSlot dataSlot;

				if (warResourceReferenceData != null)
				{
					int index = -1;

					for (int j = 0; j < m_totalResources.Size(); j++)
					{
						if (m_totalResources[j] != null && m_totalResources[j].GetData() == warResourceReferenceData)
						{
							index = j;
							break;
						}
					}

					Debugger.DoAssert(index != -1, "Didn't find the resource slot");
					dataSlot = m_totalResources[index];
					m_totalResources.Add(null);
				}
				else
				{
					m_totalResources.Add(dataSlot = new LogicDataSlot(data, 0));
				}

				if (matchType == 12 || matchType == 13 || level.GetState() == 4 && level.GetGameMode().GetVisitType() == 11)
				{
					if (data == LogicDataTables.GetCapitalResourceData())
					{
						LogicArrayList<LogicGameObject> buildings = level.GetGameObjectManagerAt(level.GetVillageType()).GetGameObjects(LogicGameObjectType.BUILDING);

						for (int j = 0; j < buildings.Size(); j++)
						{
							if (buildings[j].IsAlive())
							{
								dataSlot.SetCount(dataSlot.GetCount() + ((LogicBuilding)buildings[j]).GetValue404());
							}
						}
					}
				}
				else if (matchType == 8 || matchType == 9)
				{
					LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

					if (homeOwnerAvatar != null)
					{
						LogicArrayList<LogicDataSlot> resourceCount = homeOwnerAvatar.GetResources();

						for (int j = 0; j < resourceCount.Size(); j++)
						{
							if (resourceCount[j].GetData() == data)
							{
								dataSlot.SetCount(resourceCount[j].GetCount());
							}
						}
					}
				}
				else
				{
					LogicComponentManager componentManager = level.GetComponentManagerById(level.GetVillageType());

					if (warResourceReferenceData == null)
					{
						LogicArrayList<LogicComponent> resourceProductionComponents = componentManager.GetComponents(LogicComponentType.RESOURCE_PRODUCTION);
						LogicArrayList<LogicComponent> resourceStorageComponents = componentManager.GetComponents(LogicComponentType.RESOURCE_STORAGE);

						for (int j = 0; j < resourceProductionComponents.Size(); j++)
						{
							LogicResourceProductionComponent resourceProductionComponent = (LogicResourceProductionComponent)resourceProductionComponents[j];
							LogicGameObject gameObject = resourceProductionComponent.GetParent();

							if (gameObject.IsAlive() &&
								resourceProductionComponent.IsEnabled())
							{
								if (resourceProductionComponent.GetResourceData() == data)
								{
									dataSlot.SetCount(dataSlot.GetCount() + resourceProductionComponent.GetStealableResourceCount());
								}
							}
						}

						for (int j = 0; j < resourceStorageComponents.Size(); j++)
						{
							LogicResourceStorageComponent resourceStorageComponent = (LogicResourceStorageComponent)resourceStorageComponents[j];
							LogicGameObject gameObject = resourceStorageComponent.GetParent();

							if (gameObject.IsAlive() &&
								resourceStorageComponent.IsEnabled())
							{
								dataSlot.SetCount(dataSlot.GetCount() + resourceStorageComponent.GetStealableResourceCount(i));
							}
						}
					}
					else
					{
						LogicArrayList<LogicComponent> warResourceStorageComponents = componentManager.GetComponents(LogicComponentType.WAR_RESOURCE_STORAGE);

						for (int j = 0; j < warResourceStorageComponents.Size(); j++)
						{
							LogicWarResourceStorageComponent resourceWarStorageComponent = (LogicWarResourceStorageComponent)warResourceStorageComponents[j];
							LogicGameObject gameObject = resourceWarStorageComponent.GetParent();

							if (gameObject.IsAlive() &&
								resourceWarStorageComponent.IsEnabled())
							{
								dataSlot.SetCount(dataSlot.GetCount() + resourceWarStorageComponent.GetStealableResourceCount(i));
							}
						}
					}
				}
			}
		}

		private void IncreaseDeployedHousingSpace(int housingSpace)
		{
			i_deployedHousingSpace += housingSpace;

			int maxHousingSpace = LogicDataTables.GetTownHallLevel(m_level.GetTownHallLevel(0)).GetMaxHousingSpace();

			if (maxHousingSpace > 0)
			{
				i_armyDeploymentPercentage = (10000 * i_deployedHousingSpace / maxHousingSpace + 50) / 100;
			}
		}

		public void IncrementDeployedAttackerUnits(LogicCombatItemData data, int count)
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();
			int multiplier;

			switch (data.GetCombatItemType())
			{
				case LogicCombatItemData.COMBAT_ITEM_TYPE_HERO:
					multiplier = globals.GetHeroHousingCostMultiplier();
					break;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
					multiplier = globals.GetPetHousingCostMultiplier();
					break;
				default:
					multiplier = globals.GetUnitHousingCostMultiplier();
					break;
			}

			IncreaseDeployedHousingSpace(multiplier * data.GetHousingSpace() * count / 100);

			if (LogicDataSlot.GetDataIndex(m_castedUnitCount, data) == -1 && m_value456 == null &&
				data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
			{
				m_value456 = new LogicUnitSlot(data, -1, count);
			}

			LogicDataSlot.AddCount(m_castedUnitCount, data, count);
		}

		/// <summary>v17.360.13 LogicBattleLog::incrementDeployedAttackerClanCastleUnits (0x10078137C)</summary>
		public void IncrementDeployedAttackerClanCastleUnits(LogicCharacterData data, int count, int upgLevel)
		{
			IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetAllianceUnitHousingCostMultiplier() * data.GetHousingSpace() * count / 100);

			if (LogicUnitSlot.GetDataIndex(m_castedAllianceUnitCount, data, upgLevel) == -1 && m_value456 == null &&
				data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
			{
				m_value456 = new LogicUnitSlot(data, upgLevel, count);
			}

			LogicUnitSlot.AddCount(m_castedAllianceUnitCount, data, upgLevel, count);
		}

		/// <summary>v17.360.13 LogicBattleLog::incrementCastedSpells (0x1007815D0)</summary>
		public void IncrementCastedSpells(LogicSpellData data, int count)
		{
			IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetSpellHousingCostMultiplier() * data.GetHousingSpace() * count / 100);
			LogicDataSlot.AddCount(m_castedSpellCount, data, count);
		}

		/// <summary>v17.360.13 LogicBattleLog::incrementCastedClanCastleSpells (0x100781684)</summary>
		public void IncrementCastedClanCastleSpells(LogicSpellData data, int count, int upgLevel)
		{
			IncreaseDeployedHousingSpace(LogicDataTables.GetGlobals().GetSpellHousingCostMultiplier() * data.GetHousingSpace() * count / 100);
			LogicUnitSlot.AddCount(m_castedAllianceSpellCount, data, upgLevel, count);
		}

		/// <summary>v17.360.13 LogicBattleLog::incrementDeployedDefenderClanCastleUnits (0x100781AD0)</summary>
		public void IncrementDeployedDefenderClanCastleUnits(LogicCharacterData data, int count, int upgLevel)
		{
			LogicUnitSlot.AddCount(m_deployedDefenderAllianceUnits, data, upgLevel, count);
		}

		/// <summary>Every unit in the clan castle of the defender. v17.360.13 LogicBattleLog::setDefenderClanCastleUnits (0x100781AF4)</summary>
		public void SetDefenderClanCastleUnits(LogicArrayList<LogicUnitSlot> units)
		{
			m_defenderAllianceUnits.Clear();

			for (int i = 0; i < units.Size(); i++)
			{
				m_defenderAllianceUnits.Add(new LogicUnitSlot(units[i].GetData(), units[i].GetLevel(), units[i].GetCount()));
			}
		}

		/// <summary>v17.360.13 LogicBattleLog::incrementDefenseBonus (0x100781AE4)</summary>
		public void IncrementDefenseBonus(int count)
		{
			i_totalDefenseBonus += count;
		}

		/// <summary>v17.360.13 LogicBattleLog::incrementDefendingHeroKilled (0x100781748)</summary>
		public void IncrementDefendingHeroKilled(LogicHeroData data, int upgLevel)
		{
			if (m_level != null && m_level.GetHomeOwnerAvatar() != null && m_level.GetHomeOwnerAvatar().IsClientAvatar() && m_level.GetState() == 2 &&
				m_level.IsHomePvpBattle())
			{
				m_level.GetActionsTracker().DefendingHeroKilledInPVP(data, upgLevel);
			}
		}

		/// <summary>v17.360.13 LogicBattleLog::addSkin (0x1007817D0)</summary>
		public void AddSkin(LogicCharacterData characterData, LogicSkinData skinData)
		{
			m_skins.Add(new LogicDataSlot(characterData, skinData.GetGlobalID()));
		}

		/// <summary>v17.360.13 LogicBattleLog::getSkin (0x10078191C)</summary>
		public LogicSkinData GetSkin(LogicCharacterData characterData)
		{
			return (LogicSkinData)LogicDataTables.GetDataById(LogicDataSlot.GetCount(m_skins, characterData), LogicDataType.SKIN);
		}

		/// <summary>The same list keeps which items a hero has and which level an item has. v17.360.13 LogicBattleLog::addCharacterItem (0x100781940)</summary>
		public void AddCharacterItem(LogicCharacterData characterData, LogicCharacterItemData itemData, int upgLevel)
		{
			m_characterItems.Add(new LogicDataSlot(characterData, itemData.GetGlobalID()));
			LogicDataSlot.AddCount(m_characterItems, itemData, upgLevel);
		}

		/// <summary>v17.360.13 LogicBattleLog::getCharacterItem (0x100781AA4)</summary>
		public LogicCharacterItemData GetCharacterItem(LogicCharacterData characterData, int index)
		{
			return (LogicCharacterItemData)LogicDataTables.GetDataById(LogicDataSlot.GetCount(m_characterItems, characterData, index), LogicDataType.CHARACTER_ITEM);
		}

		/// <summary>v17.360.13 LogicBattleLog::getCharacterItemLevel (0x100781AC4)</summary>
		public int GetCharacterItemLevel(LogicCharacterItemData itemData)
		{
			return LogicDataSlot.GetCount(m_characterItems, itemData);
		}

		/// <summary>v17.360.13 LogicBattleLog::incrementDestroyedBuildingCount (0x100782B20)</summary>
		public void IncrementDestroyedBuildingCount(LogicBuilding building, int upgLevel)
		{
			LogicBuildingData data = building.GetBuildingData();

			if (data.IsTownHall() || data.IsTownHallVillage2() || data.IsOutpost())
			{
				b_townhallDestroyed = true;
				StarEarned();
			}

			if (m_level == null || m_level.GetHomeOwnerAvatar() == null || !m_level.GetHomeOwnerAvatar().IsClientAvatar() || m_level.GetState() != 2 ||
				!m_level.IsHomePvpBattle() && !m_level.IsBuilderPvpBattle())
			{
				return;
			}

			m_level.GetActionsTracker().BuildingDestroyedInPvP(data, upgLevel);

			if (data.IsHeroBarrack() && building.GetHeroBaseComponent() != null)
			{
				LogicHeroData heroData = building.GetHeroBaseComponent().GetHeroData();
				LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

				if (homeOwnerAvatar.GetHeroState(heroData) == 3)
				{
					m_level.GetActionsTracker().DefendingHeroKilledInPVP(heroData, homeOwnerAvatar.GetUnitUpgradeLevel(heroData));
				}
			}
		}

		/// <summary>v17.360.13 LogicBattleLog::starEarned (0x100782C50)</summary>
		public void StarEarned()
		{
			int remainingAttackSeconds = m_level.GetGameMode().GetRemainingAttackSeconds(false);

			if (m_level.GetState() == 5)
			{
				return;
			}

			if (m_level.IsHomePvpBattle())
			{
				m_level.GetActionsTracker().PvpHomeStarEarned(LogicDataTables.GetGlobals().GetAttackLength(0) - remainingAttackSeconds);
			}
			else if (m_level.IsBuilderPvpBattle())
			{
				m_level.GetActionsTracker().PvpBuilderStarEarned(LogicDataTables.GetGlobals().GetAttackLength(1) - remainingAttackSeconds);
			}
		}

		public void SetCombatItemLevel(LogicData data, int upgLevel)
		{
			LogicDataSlot.SetCount(m_unitLevelCount, data, upgLevel);
		}

		/// <summary>v17.360.13 LogicBattleLog::getCombatItemLevel (0x100782DBC)</summary>
		public int GetCombatItemLevel(LogicData data)
		{
			return LogicDataSlot.GetCount(m_unitLevelCount, data);
		}

		/// <summary>v17.360.13 LogicBattleLog::getDeployedUnitCountByData (0x100782DA8)</summary>
		public int GetDeployedUnitCountByData(LogicCharacterData data)
		{
			return LogicDataSlot.GetCount(m_castedUnitCount, data);
		}

		/// <summary>v17.360.13 LogicBattleLog::getDeployedUnitCount (0x100782DC8)</summary>
		public int GetDeployedUnitCount()
		{
			int count = 0;

			for (int i = 0; i < m_castedUnitCount.Size(); i++)
			{
				count += m_castedUnitCount[i].GetCount();
			}

			return count;
		}

		/// <summary>v17.360.13 LogicBattleLog::isUnitBoosted (0x100782E58)</summary>
		public bool IsUnitBoosted(LogicData data)
		{
			if (data != null)
			{
				if (data.GetDataType() == LogicDataType.HERO || data.GetDataType() == LogicDataType.PET)
				{
					return b_heroPotionUsed;
				}

				if (data.GetGlobalID() == i_boostedEventTroop)
				{
					return true;
				}
			}

			return b_maxOutArmyUsed;
		}

		public int GetDestructionPercentage()
		{
			return i_destructionPercentage;
		}

		public int GetDeployedHousingSpace()
		{
			return i_deployedHousingSpace;
		}

		public int GetArmyDeploymentPercentage()
		{
			return i_armyDeploymentPercentage;
		}

		public LogicArrayList<LogicDataSlot> GetStolenResources()
		{
			return m_stolenResources;
		}

		public void SetDestructionPercentage(int percentage)
		{
			if (i_destructionPercentage <= percentage)
			{
				i_destructionPercentage = percentage;
			}
			else
			{
				Debugger.Warning("LogicBattleLog: i_destructionPercentage decreases");
			}
		}

		public LogicJSONObject GenerateDefenderJSON()
		{
			return GenerateBattleLogJSON(m_attackerHomeId, m_attackerAllianceId, i_attackerAllianceBadgeId, m_attackerAllianceName,
											  i_defenderAllianceBadgeId, m_attackerAllianceLevel, m_defenderAllianceLevel,
											  i_defenderBuilderHallLevel, i_attackerBuilderHallLevel);
		}

		public LogicJSONObject GenerateAttackerJSON()
		{
			return GenerateBattleLogJSON(m_defenderHomeId, m_defenderAllianceId, i_defenderAllianceBadgeId, m_defenderAllianceName,
											  i_attackerAllianceBadgeId, m_defenderAllianceLevel, m_attackerAllianceLevel,
											  i_attackerBuilderHallLevel, i_defenderBuilderHallLevel);
		}

		public LogicJSONObject GenerateBattleLogJSON(LogicLong homeId, LogicLong allianceId, int allianceBadgeId, string allianceName, int allianceBadgeId2, int allianceExpLevel,
													 int allianceExpLevel2, int builderHallLevel, int builderHallLevel2)
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("villageType", new LogicJSONNumber(i_villageType));
			jsonObject.Put("stage", new LogicJSONNumber(i_stage));

			bool village2Match = true;

			if ((m_level.GetMatchType() & 0xFFFFFFFE) != 8)
			{
				jsonObject.Put("loot", LogicBattleLog.DataSlotArrayToJSONArray(m_stolenResources));

				if (m_extraStolenResources.Size() > 0)
				{
					jsonObject.Put("extraLoot", LogicBattleLog.DataSlotArrayToJSONArray(m_extraStolenResources));
				}

				jsonObject.Put("availableLoot", LogicBattleLog.DataSlotArrayToJSONArray(m_totalResources));

				village2Match = false;
			}

			jsonObject.Put("units", LogicBattleLog.DataSlotArrayToJSONArray(m_castedUnitCount));

			if (!village2Match)
			{
				if (m_castedAllianceUnitCount.Size() > 0)
				{
					jsonObject.Put("cc_units", LogicBattleLog.UnitSlotArrayToJSONArray(m_castedAllianceUnitCount));
				}

				if (m_castedAllianceSpellCount.Size() > 0)
				{
					jsonObject.Put("cc_spells", LogicBattleLog.UnitSlotArrayToJSONArray(m_castedAllianceSpellCount));
				}

				if (m_deployedDefenderAllianceUnits.Size() > 0)
				{
					jsonObject.Put("cc_units_defender", LogicBattleLog.UnitSlotArrayToJSONArray(m_deployedDefenderAllianceUnits));
				}

				if (m_defenderAllianceUnits.Size() > 0)
				{
					jsonObject.Put("cc_units_defender_all", LogicBattleLog.UnitSlotArrayToJSONArray(m_defenderAllianceUnits));
				}
			}

			if (m_costCount.Size() > 0)
			{
				jsonObject.Put("costs", LogicBattleLog.DataSlotArrayToJSONArray(m_costCount));
			}

			if (m_skins.Size() > 0)
			{
				jsonObject.Put("skins", LogicBattleLog.DataSlotArrayToJSONArray(m_skins));
			}

			if (m_characterItems.Size() > 0)
			{
				jsonObject.Put("items", LogicBattleLog.DataSlotArrayToJSONArray(m_characterItems));
			}

			if (m_defenderHeroes.Size() > 0)
			{
				jsonObject.Put("defender_heroes", LogicBattleLog.DataSlotArrayToJSONArray(m_defenderHeroes));
			}

			if (m_seasonalArchetypes.Size() > 0)
			{
				jsonObject.Put("seasonaldefense_archetypes", LogicJSONHelper.CreateJSONArray(m_seasonalArchetypes));
				jsonObject.Put("seasonaldefense_modules", LogicBattleLog.DataSlotArrayToJSONArray(m_seasonalModules));
			}

			if (!village2Match)
			{
				jsonObject.Put("spells", LogicBattleLog.DataSlotArrayToJSONArray(m_castedSpellCount));
			}

			jsonObject.Put("levels", LogicBattleLog.UnitLevelDataSlotArrayToJSONArray(m_unitLevelCount));

			LogicJSONObject statObject = new LogicJSONObject();

			statObject.Put("townhallDestroyed", new LogicJSONBoolean(b_townhallDestroyed));
			statObject.Put("battleEnded", new LogicJSONBoolean(b_battleEnded));

			if (!village2Match)
			{
				statObject.Put("allianceUsed", new LogicJSONBoolean(b_allianceUsed));
			}

			statObject.Put("destructionPercentage", new LogicJSONNumber(i_destructionPercentage));
			statObject.Put("battleTime", new LogicJSONNumber(i_battleTime));
			statObject.Put("prepTime", new LogicJSONNumber(i_prepTime));
			statObject.Put("tacticalViewTime", new LogicJSONNumber(i_tacticalViewTime));

			if (!village2Match)
			{
				statObject.Put("originalAttackerScore", new LogicJSONNumber(i_originalAttackerScore));
				statObject.Put("attackerScore", new LogicJSONNumber(i_attackerScore));
				statObject.Put("originalDefenderScore", new LogicJSONNumber(i_originalDefenderScore));
				statObject.Put("defenderScore", new LogicJSONNumber(i_defenderScore));
			}

			if (i_startDestructionPercentage != 0)
			{
				statObject.Put("startDestructionPercentage", new LogicJSONNumber(i_startDestructionPercentage));
				statObject.Put("startStars", new LogicJSONNumber(i_startStars));
				statObject.Put("startTownHallDestroyed", new LogicJSONBoolean(b_startTownHallDestroyed));
			}

			if (i_totalDefenseBonus != 0)
			{
				statObject.Put("totalDefenseBonus", new LogicJSONNumber(i_totalDefenseBonus));
			}

			if (b_legendaryMatch)
			{
				statObject.Put("legendaryMatch", new LogicJSONBoolean(true));
			}

			if (i_battleModifier != 0)
			{
				statObject.Put("battleModifier", new LogicJSONNumber(i_battleModifier));
			}

			statObject.Put("allianceName", new LogicJSONString(allianceName));

			if (!village2Match)
			{
				statObject.Put("attackerStars", new LogicJSONNumber(i_attackerStars));
			}

			if (m_level.GetMatchType() <= 7 || m_level.GetMatchType() == 10)
			{
				statObject.Put("attackerName", new LogicJSONString(m_attackerName));
				statObject.Put("defenderName", new LogicJSONString(m_defenderName));

				int lootMultiplierByTownHallDiff = 100;

				if (LogicDataTables.GetGlobals().UseTownHallLootPenaltyInWar())
				{
					lootMultiplierByTownHallDiff = LogicDataTables.GetGlobals().GetLootMultiplierByTownHallDiff(m_level.GetVisitorAvatar().GetTownHallLevel(),
																												m_level.GetHomeOwnerAvatar().GetTownHallLevel());
				}

				statObject.Put("lootMultiplierByTownHallDiff", new LogicJSONNumber(lootMultiplierByTownHallDiff));
			}

			LogicJSONArray homeIdArray = new LogicJSONArray(2);

			homeIdArray.Add(new LogicJSONNumber(homeId.GetHigherInt()));
			homeIdArray.Add(new LogicJSONNumber(homeId.GetLowerInt()));

			statObject.Put("homeID", homeIdArray);

			if (allianceBadgeId != -2)
			{
				statObject.Put("allianceBadge", new LogicJSONNumber(allianceBadgeId));
			}

			if (allianceBadgeId2 != -2)
			{
				statObject.Put("allianceBadge2", new LogicJSONNumber(allianceBadgeId2));
			}

			if (!allianceId.IsZero())
			{
				LogicJSONArray allianceIdArray = new LogicJSONArray(2);

				allianceIdArray.Add(new LogicJSONNumber(allianceId.GetHigherInt()));
				allianceIdArray.Add(new LogicJSONNumber(allianceId.GetLowerInt()));

				statObject.Put("allianceID", allianceIdArray);
			}

			if (!village2Match)
			{
				statObject.Put("deployedHousingSpace", new LogicJSONNumber(i_deployedHousingSpace));
				statObject.Put("armyDeploymentPercentage", new LogicJSONNumber(i_armyDeploymentPercentage));
			}

			if (allianceExpLevel > 0)
			{
				statObject.Put("allianceExp", new LogicJSONNumber(allianceExpLevel));
			}

			if (allianceExpLevel2 > 0)
			{
				statObject.Put("allianceExp2", new LogicJSONNumber(allianceExpLevel2));
			}

			statObject.Put("bbLevel", new LogicJSONNumber(builderHallLevel));
			statObject.Put("bbLevel2", new LogicJSONNumber(builderHallLevel2));

			jsonObject.Put("stats", statObject);

			return jsonObject;
		}

		/// <summary>v17.360.13 LogicBattleLog::loadFromDefenderJSON (0x10077F82C)</summary>
		public void LoadFromDefenderJSON(LogicJSONObject root)
		{
			LogicJSONObject stats = LoadBattleLogFromJSON(root);

			if (stats == null)
			{
				return;
			}

			i_attackerAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge", -2);
			m_attackerAllianceName = LogicJSONHelper.GetString(stats, "allianceName", string.Empty, false);
			LoadLogicLongFromJSON(stats, "homeID", ref m_attackerHomeId);
			LoadLogicLongFromJSON(stats, "allianceID", ref m_attackerAllianceId);

			if (i_originalAttackerScore < 0)
			{
				i_originalAttackerScore = LogicJSONHelper.GetInt(stats, "originalScore", -1);
				i_originalDefenderScore = 0;
			}

			i_defenderAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge2", -2);
			m_attackerAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp", -1);
			m_defenderAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp2", -1);
			i_defenderBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel", -1), 0);
			i_attackerBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel2", -1), 0);
		}

		/// <summary>v17.360.13 LogicBattleLog::loadFromAttackerJSON (0x1007805CC)</summary>
		public void LoadFromAttackerJSON(LogicJSONObject root)
		{
			LogicJSONObject stats = LoadBattleLogFromJSON(root);

			if (stats == null)
			{
				return;
			}

			i_defenderAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge", -2);
			m_defenderAllianceName = LogicJSONHelper.GetString(stats, "allianceName", string.Empty, false);
			LoadLogicLongFromJSON(stats, "homeID", ref m_defenderHomeId);
			LoadLogicLongFromJSON(stats, "allianceID", ref m_defenderAllianceId);

			if (i_originalDefenderScore < 0)
			{
				i_originalDefenderScore = LogicJSONHelper.GetInt(stats, "originalScore", -1);
				i_originalAttackerScore = 0;
			}

			i_attackerAllianceBadgeId = LogicJSONHelper.GetInt(stats, "allianceBadge2", -2);
			m_defenderAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp", -1);
			m_attackerAllianceLevel = LogicJSONHelper.GetInt(stats, "allianceExp2", -1);
			i_attackerBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel", -1), 0);
			i_defenderBuilderHallLevel = LogicMath.Max(LogicJSONHelper.GetInt(stats, "bbLevel2", -1), 0);
		}

		/// <summary>v17.360.13 LogicBattleLog::loadLogicLongFromJSON (0x100780518)</summary>
		private void LoadLogicLongFromJSON(LogicJSONObject jsonObject, string key, ref LogicLong value)
		{
			LogicJSONArray jsonArray = jsonObject.GetJSONArray(key);

			if (jsonArray != null && jsonArray.Size() == 2)
			{
				value = new LogicLong(jsonArray.GetJSONNumber(0).GetIntValue(), jsonArray.GetJSONNumber(1).GetIntValue());
			}
		}

		/// <returns>The stats, null without them. v17.360.13 LogicBattleLog::loadBattleLogFromJSON (0x10077FB0C)</returns>
		public LogicJSONObject LoadBattleLogFromJSON(LogicJSONObject root)
		{
			i_villageType = LogicJSONHelper.GetInt(root, "villageType", i_villageType);
			i_stage = LogicJSONHelper.GetInt(root, "stage", 0);

			if (AddJSONDataSlotsToArray(root.Get("loot"), m_stolenResources))
			{
				AddJSONDataSlotsToArray(root.Get("extraLoot"), m_extraStolenResources);
			}
			else if (i_villageType != 1)
			{
				Debugger.Warning("LogicBattleLog has no loot.");
			}

			if (!AddJSONDataSlotsToArray(root.Get("availableLoot"), m_totalResources) && i_villageType != 1)
			{
				Debugger.Warning("LogicBattleLog has no available loot.");
			}

			if (!AddJSONDataSlotsToArray(root.Get("units"), m_castedUnitCount))
			{
				Debugger.Warning("LogicBattleLog has no units.");
			}

			AddJSONUnitSlotsToArray(root.Get("cc_units"), m_castedAllianceUnitCount);
			AddJSONUnitSlotsToArray(root.Get("cc_spells"), m_castedAllianceSpellCount);
			AddJSONUnitSlotsToArray(root.Get("cc_units_defender"), m_deployedDefenderAllianceUnits);
			AddJSONUnitSlotsToArray(root.Get("cc_units_defender_all"), m_defenderAllianceUnits);
			AddJSONDataSlotsToArray(root.Get("costs"), m_costCount);
			AddJSONDataSlotsToArray(root.Get("skins"), m_skins);
			AddJSONDataSlotsToArray(root.Get("defender_heroes"), m_defenderHeroes);
			AddJSONIntArrayToArray(root.Get("seasonaldefense_archetypes"), m_seasonalArchetypes);
			AddJSONDataSlotsToArray(root.Get("seasonaldefense_modules"), m_seasonalModules);
			AddJSONDataSlotsToArray(root.Get("items"), m_characterItems);

			if (!AddJSONDataSlotsToArray(root.Get("spells"), m_castedSpellCount) && i_villageType != 1)
			{
				Debugger.Warning("LogicBattleLog has no spells.");
			}

			if (!AddJSONUnitLevelDataSlotsToArray(root.Get("levels"), m_unitLevelCount))
			{
				Debugger.Warning("LogicBattleLog has no levels.");
			}

			if (!(root.Get("stats") is LogicJSONObject stats))
			{
				Debugger.Warning("LogicBattleLog has no stats.");
				return null;
			}

			b_townhallDestroyed = LogicJSONHelper.GetBool(stats, "townhallDestroyed", b_townhallDestroyed);
			b_battleEnded = LogicJSONHelper.GetBool(stats, "battleEnded", b_battleEnded);
			b_allianceUsed = LogicJSONHelper.GetBool(stats, "allianceUsed", b_allianceUsed);
			i_destructionPercentage = LogicJSONHelper.GetInt(stats, "destructionPercentage", i_destructionPercentage);
			i_startDestructionPercentage = LogicJSONHelper.GetInt(stats, "startDestructionPercentage", i_startDestructionPercentage);
			i_startStars = LogicJSONHelper.GetInt(stats, "startStars", i_startStars);
			b_startTownHallDestroyed = LogicJSONHelper.GetBool(stats, "startTownHallDestroyed", b_startTownHallDestroyed);
			i_battleTime = LogicJSONHelper.GetInt(stats, "battleTime", i_battleTime);
			i_prepTime = LogicJSONHelper.GetInt(stats, "prepTime", i_prepTime);
			i_tacticalViewTime = LogicJSONHelper.GetInt(stats, "tacticalViewTime", i_tacticalViewTime);
			i_attackerScore = LogicJSONHelper.GetInt(stats, "attackerScore", i_attackerScore);
			i_defenderScore = LogicJSONHelper.GetInt(stats, "defenderScore", i_defenderScore);
			i_originalAttackerScore = LogicJSONHelper.GetInt(stats, "originalAttackerScore", -1);
			i_originalDefenderScore = LogicJSONHelper.GetInt(stats, "originalDefenderScore", -1);
			m_attackerName = LogicJSONHelper.GetString(stats, "attackerName", string.Empty, false);
			m_defenderName = LogicJSONHelper.GetString(stats, "defenderName", string.Empty, false);
			i_lootMultiplierByTownHallDiff = LogicJSONHelper.GetInt(stats, "lootMultiplierByTownHallDiff", -1);
			i_deployedHousingSpace = LogicJSONHelper.GetInt(stats, "deployedHousingSpace", i_deployedHousingSpace);
			i_totalDefenseBonus = LogicJSONHelper.GetInt(stats, "totalDefenseBonus", i_totalDefenseBonus);
			i_capitalAttackBonus = LogicJSONHelper.GetInt(stats, "capitalAttackBonus", i_capitalAttackBonus);
			i_armyDeploymentPercentage = LogicJSONHelper.GetInt(stats, "armyDeploymentPercentage", i_armyDeploymentPercentage);
			i_attackerStars = LogicJSONHelper.GetInt(stats, "attackerStars", i_attackerStars);
			b_maxOutArmyUsed = LogicJSONHelper.GetBool(stats, "maxOutArmyUsed", b_maxOutArmyUsed);
			b_heroPotionUsed = LogicJSONHelper.GetBool(stats, "heroPotionUsed", b_heroPotionUsed);
			i_boostedEventTroop = LogicJSONHelper.GetInt(stats, "boostedEventTroop", i_boostedEventTroop);
			m_value456 = null;

			for (int i = 0; i < m_castedUnitCount.Size() && m_value456 == null; i++)
			{
				LogicDataSlot slot = m_castedUnitCount[i];

				if (slot.GetCount() >= 1 && slot.GetData() is LogicCombatItemData data && data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
				{
					m_value456 = new LogicUnitSlot(slot.GetData(), slot.GetCount(), -1);
				}
			}

			for (int i = 0; i < m_castedAllianceUnitCount.Size() && m_value456 == null; i++)
			{
				LogicUnitSlot slot = m_castedAllianceUnitCount[i];

				if (slot.GetCount() >= 1 && slot.GetData() is LogicCombatItemData data && data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
				{
					m_value456 = new LogicUnitSlot(slot.GetData(), slot.GetLevel(), slot.GetCount());
				}
			}

			b_legendaryMatch = LogicJSONHelper.GetBool(stats, "legendaryMatch", b_legendaryMatch);
			i_battleModifier = LogicJSONHelper.GetInt(stats, "battleModifier", i_battleModifier);

			return stats;
		}

		/// <returns>False when the node is no array. v17.360.13 LogicBattleLog::addJSONDataSlotsToArray (0x1007808AC)</returns>
		private bool AddJSONDataSlotsToArray(LogicJSONNode node, LogicArrayList<LogicDataSlot> slots)
		{
			if (!(node is LogicJSONArray jsonArray))
			{
				return false;
			}

			for (int i = 0; i < jsonArray.Size(); i++)
			{
				LogicJSONArray slot = jsonArray.GetJSONArray(i);

				if (slot != null && slot.Size() == 2)
				{
					slots.Add(new LogicDataSlot(LogicDataTables.GetDataById(slot.GetJSONNumber(0).GetIntValue()), slot.GetJSONNumber(1).GetIntValue()));
				}
			}

			return true;
		}

		/// <summary>v17.360.13 LogicBattleLog::addJSONUnitSlotsToArray (0x100780A8C)</summary>
		private void AddJSONUnitSlotsToArray(LogicJSONNode node, LogicArrayList<LogicUnitSlot> slots)
		{
			if (!(node is LogicJSONArray jsonArray))
			{
				return;
			}

			for (int i = 0; i < jsonArray.Size(); i++)
			{
				LogicJSONArray slot = jsonArray.GetJSONArray(i);

				if (slot != null && slot.Size() == 3)
				{
					LogicCombatItemData data = (LogicCombatItemData)LogicDataTables.GetDataById(slot.GetJSONNumber(0).GetIntValue());
					slots.Add(new LogicUnitSlot(data, data.PersistedLevelToUnitLevel(slot.GetJSONNumber(1).GetIntValue()), slot.GetJSONNumber(2).GetIntValue()));
				}
			}
		}

		/// <summary>v17.360.13 LogicBattleLog::addJSONIntArrayToArray (0x100780C98)</summary>
		private void AddJSONIntArrayToArray(LogicJSONNode node, LogicArrayList<int> values)
		{
			if (!(node is LogicJSONArray jsonArray))
			{
				return;
			}

			for (int i = 0; i < jsonArray.Size(); i++)
			{
				LogicJSONNumber number = jsonArray.GetJSONNumber(i);

				if (number != null)
				{
					values.Add(number.GetIntValue());
				}
			}
		}

		/// <returns>False when the node is no array. v17.360.13 LogicBattleLog::addJSONUnitLevelDataSlotsToArray (0x100780E28)</returns>
		private bool AddJSONUnitLevelDataSlotsToArray(LogicJSONNode node, LogicArrayList<LogicDataSlot> slots)
		{
			if (!(node is LogicJSONArray jsonArray))
			{
				return false;
			}

			for (int i = 0; i < jsonArray.Size(); i++)
			{
				LogicJSONArray slot = jsonArray.GetJSONArray(i);

				if (slot != null && slot.Size() == 2)
				{
					LogicData data = LogicDataTables.GetDataById(slot.GetJSONNumber(0).GetIntValue());
					int level = slot.GetJSONNumber(1).GetIntValue();

					slots.Add(new LogicDataSlot(data, data is LogicCombatItemData combatItemData ? combatItemData.PersistedLevelToUnitLevel(level) : level));
				}
			}

			return true;
		}

		/// <summary>v17.360.13 LogicBattleLog::cloneForNextStage (0x100782EF8)</summary>
		public LogicBattleLog CloneForNextStage()
		{
			ByteStream stream = new ByteStream(256);
			Encode(stream);

			LogicBattleLog clone = new LogicBattleLog(m_level);
			clone.Decode(new ByteStream(stream.GetByteArray(), stream.GetLength()));

			return clone;
		}

		/// <summary>Only what the next stage has to know, not the units of this one. v17.360.13 LogicBattleLog::encode (0x100782F80)</summary>
		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteStringReference(m_defenderAllianceName);
			encoder.WriteBoolean(true);
			m_defenderHomeId.Encode(encoder);
			encoder.WriteStringReference(m_attackerAllianceName);
			encoder.WriteVInt(i_totalDefenseBonus);
			encoder.WriteVInt(i_originalAttackerScore);
			encoder.WriteVInt(i_defenderBuilderHallLevel);
			encoder.WriteVInt(m_totalResources.Size());

			for (int i = 0; i < m_totalResources.Size(); i++)
			{
				encoder.WriteBoolean(m_totalResources[i] != null);
				m_totalResources[i]?.Encode(encoder);
			}

			encoder.WriteBoolean(b_maxOutArmyUsed);
			encoder.WriteVInt(i_boostedEventTroop);
			encoder.WriteVInt(i_battleModifier);
			encoder.WriteBoolean(b_legendaryMatch);
			encoder.WriteBoolean(b_startTownHallDestroyed);
			encoder.WriteVInt(i_stage);
			encoder.WriteVInt(i_villageType);
			encoder.WriteBoolean(true);
			m_attackerAllianceId.Encode(encoder);
			encoder.WriteVInt(i_startStars);
			encoder.WriteVInt(m_stolenResources.Size());

			for (int i = 0; i < m_stolenResources.Size(); i++)
			{
				encoder.WriteBoolean(m_stolenResources[i] != null);
				m_stolenResources[i]?.Encode(encoder);
			}

			encoder.WriteVInt(m_extraStolenResources.Size());

			for (int i = 0; i < m_extraStolenResources.Size(); i++)
			{
				encoder.WriteBoolean(m_extraStolenResources[i] != null);
				m_extraStolenResources[i]?.Encode(encoder);
			}

			encoder.WriteVInt(m_defenderAllianceLevel);
			encoder.WriteBoolean(true);
			m_attackerHomeId.Encode(encoder);
			encoder.WriteStringReference(m_attackerName);
			encoder.WriteVInt(i_defenderAllianceBadgeId);
			encoder.WriteStringReference(m_defenderName);
			encoder.WriteBoolean(true);
			m_defenderAllianceId.Encode(encoder);
			encoder.WriteBoolean(b_battleStarted);
			encoder.WriteBoolean(b_heroPotionUsed);
			encoder.WriteVInt(i_attackerAllianceBadgeId);
			encoder.WriteVInt(m_attackerAllianceLevel);
			encoder.WriteVInt(i_startDestructionPercentage);
			encoder.WriteVInt(i_originalDefenderScore);
			encoder.WriteVInt(i_attackerBuilderHallLevel);
		}

		/// <summary>v17.360.13 LogicBattleLog::decode (0x100783380)</summary>
		public void Decode(ByteStream stream)
		{
			m_defenderAllianceName = stream.ReadStringReference(1024);

			if (stream.ReadBoolean())
			{
				m_defenderHomeId = new LogicLong();
				m_defenderHomeId.Decode(stream);
			}

			m_attackerAllianceName = stream.ReadStringReference(1024);
			i_totalDefenseBonus = stream.ReadVInt();
			i_originalAttackerScore = stream.ReadVInt();
			i_defenderBuilderHallLevel = stream.ReadVInt();
			m_totalResources.Clear();

			for (int i = stream.ReadVInt(); i > 0; i--)
			{
				m_totalResources.Add(stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null);
				m_totalResources[m_totalResources.Size() - 1]?.Decode(stream);
			}

			b_maxOutArmyUsed = stream.ReadBoolean();
			i_boostedEventTroop = stream.ReadVInt();
			i_battleModifier = stream.ReadVInt();
			b_legendaryMatch = stream.ReadBoolean();
			b_startTownHallDestroyed = stream.ReadBoolean();
			i_stage = stream.ReadVInt();
			i_villageType = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_attackerAllianceId = new LogicLong();
				m_attackerAllianceId.Decode(stream);
			}

			i_startStars = stream.ReadVInt();
			m_stolenResources.Clear();

			for (int i = stream.ReadVInt(); i > 0; i--)
			{
				m_stolenResources.Add(stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null);
				m_stolenResources[m_stolenResources.Size() - 1]?.Decode(stream);
			}

			m_extraStolenResources.Clear();

			for (int i = stream.ReadVInt(); i > 0; i--)
			{
				m_extraStolenResources.Add(stream.ReadBoolean() ? new LogicDataSlot(null, 0) : null);
				m_extraStolenResources[m_extraStolenResources.Size() - 1]?.Decode(stream);
			}

			m_defenderAllianceLevel = stream.ReadVInt();

			if (stream.ReadBoolean())
			{
				m_attackerHomeId = new LogicLong();
				m_attackerHomeId.Decode(stream);
			}

			m_attackerName = stream.ReadStringReference(1024);
			i_defenderAllianceBadgeId = stream.ReadVInt();
			m_defenderName = stream.ReadStringReference(1024);

			if (stream.ReadBoolean())
			{
				m_defenderAllianceId = new LogicLong();
				m_defenderAllianceId.Decode(stream);
			}

			b_battleStarted = stream.ReadBoolean();
			b_heroPotionUsed = stream.ReadBoolean();
			i_attackerAllianceBadgeId = stream.ReadVInt();
			m_attackerAllianceLevel = stream.ReadVInt();
			i_startDestructionPercentage = stream.ReadVInt();
			i_originalDefenderScore = stream.ReadVInt();
			i_attackerBuilderHallLevel = stream.ReadVInt();
		}

		public static LogicJSONArray DataSlotArrayToJSONArray(LogicArrayList<LogicDataSlot> dataSlotArray)
		{
			LogicJSONArray jsonArray = new LogicJSONArray(dataSlotArray.Size());

			for (int i = 0; i < dataSlotArray.Size(); i++)
			{
				LogicDataSlot dataSlot = dataSlotArray[i];

				if (dataSlot == null)
				{
					continue;
				}

				LogicJSONArray objectArray = new LogicJSONArray();

				objectArray.Add(new LogicJSONNumber(dataSlot.GetData().GetGlobalID()));
				objectArray.Add(new LogicJSONNumber(dataSlot.GetCount()));

				jsonArray.Add(objectArray);
			}

			return jsonArray;
		}

		/// <summary>The level of a super troop is stored like the level that the player sees.</summary>
		private static LogicJSONArray UnitLevelDataSlotArrayToJSONArray(LogicArrayList<LogicDataSlot> slots)
		{
			LogicJSONArray jsonArray = new LogicJSONArray(slots.Size());

			for (int i = 0; i < slots.Size(); i++)
			{
				LogicJSONArray slot = new LogicJSONArray(2);

				slot.Add(new LogicJSONNumber(slots[i].GetData().GetGlobalID()));
				slot.Add(new LogicJSONNumber(slots[i].GetData() is LogicCombatItemData data ? data.UnitLevelToPersistedLevel(slots[i].GetCount()) : slots[i].GetCount()));

				jsonArray.Add(slot);
			}

			return jsonArray;
		}

		public static LogicJSONArray UnitSlotArrayToJSONArray(LogicArrayList<LogicUnitSlot> dataSlotArray)
		{
			LogicJSONArray jsonArray = new LogicJSONArray(dataSlotArray.Size());

			for (int i = 0; i < dataSlotArray.Size(); i++)
			{
				LogicUnitSlot unitSlot = dataSlotArray[i];
				LogicJSONArray objectArray = new LogicJSONArray();

				objectArray.Add(new LogicJSONNumber(unitSlot.GetData().GetGlobalID()));
				objectArray.Add(new LogicJSONNumber(((LogicCombatItemData)unitSlot.GetData()).UnitLevelToPersistedLevel(unitSlot.GetLevel())));
				objectArray.Add(new LogicJSONNumber(unitSlot.GetCount()));

				jsonArray.Add(objectArray);
			}

			return jsonArray;
		}
	}
}