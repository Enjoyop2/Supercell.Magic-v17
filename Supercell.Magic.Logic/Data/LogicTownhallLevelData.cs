using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicTownhallLevelData : LogicData
	{
		private int
			i_attackCost,
			i_attackCostVillage2,
			i_maxHousingSpace,
			i_friendlyCost,
			i_resourceStorageLootPercentage,
			i_darkElixirStorageLootPercentage,
			i_resourceStorageLootCap,
			i_darkElixirStorageLootCap,
			i_warPrizeResourceCap,
			i_warPrizeDarkElixirCap,
			i_warPrizeCommonOreCap,
			i_warPrizeRareOreCap,
			i_warPrizeEpicOreCap,
			i_warPrizeAllianceExpCap,
			i_legendPrizeGoldCap,
			i_legendPrizeElixirCap,
			i_legendPrizeDarkElixirCap,
			i_cartLootCapResource,
			i_cartLootReengagementResource,
			i_cartLootCapDarkElixir,
			i_cartLootReengagementDarkElixir,
			i_reengagementBuildingBudget,
			i_reengagementHeroBudget,
			i_heroBoostHours,
			i_powerBoostHours,
			i_starBonusBoostHours,
			i_resourceProductionBoostHours,
			i_reengagementWallBudget,
			i_reengagementLabBudget,
			i_elixirCartStorageCap,
			i_strengthMaxTroopTypes,
			i_strengthMaxSpellTypes,
			i_strengthMaxSiegeTypes,
			i_packElixir,
			i_packGold,
			i_packDarkElixir,
			i_packGold2,
			i_packElixir2,
			i_duelPrizeResourceCap,
			i_unlockStage,
			i_resourceScalingPercentage,
			i_resourceScalingPercentage2;

		private LogicArrayList<int> m_buildingCaps;
		private LogicArrayList<int> m_buildingGearupCaps;
		private LogicArrayList<int> m_trapCaps;
		private LogicArrayList<int> m_treasuryCaps;

		public LogicTownhallLevelData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			i_maxHousingSpace = -1;
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_buildingCaps = new LogicArrayList<int>();
			m_buildingGearupCaps = new LogicArrayList<int>();
			m_trapCaps = new LogicArrayList<int>();
			m_treasuryCaps = new LogicArrayList<int>();

			LogicTownhallLevelData previousItem = null;

			if (GetInstanceID() > 0)
			{
				previousItem = (LogicTownhallLevelData)m_table.GetItemAt(GetInstanceID() - 1);
			}

			LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

			for (int i = 0; i < buildingTable.GetItemCount(); i++)
			{
				LogicData item = buildingTable.GetItemAt(i);

				int cap = GetIntegerValue(item.GetName(), 0);
				int gearup = GetIntegerValue(item.GetName() + "_gearup", 0);

				if (previousItem != null)
				{
					if (cap == 0)
					{
						cap = previousItem.m_buildingCaps[i];
					}

					if (gearup == 0)
					{
						gearup = previousItem.m_buildingGearupCaps[i];
					}
				}

				m_buildingCaps.Add(cap);
				m_buildingGearupCaps.Add(gearup);
			}

			LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);

			for (int i = 0; i < trapTable.GetItemCount(); i++)
			{
				int cap = GetIntegerValue(trapTable.GetItemAt(i).GetName(), 0);

				if (previousItem != null)
				{
					if (cap == 0)
					{
						cap = previousItem.m_trapCaps[i];
					}
				}

				m_trapCaps.Add(cap);
			}

			LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			for (int i = 0; i < resourceTable.GetItemCount(); i++)
			{
				m_treasuryCaps.Add(GetIntegerValue("Treasury" + resourceTable.GetItemAt(i).GetName(), 0));
			}

			i_attackCost = GetIntegerValue("AttackCost", 0);
			i_attackCostVillage2 = GetIntegerValue("AttackCostVillage2", 0);
			i_resourceStorageLootPercentage = GetIntegerValue("ResourceStorageLootPercentage", 0);
			i_darkElixirStorageLootPercentage = GetIntegerValue("DarkElixirStorageLootPercentage", 0);
			i_resourceStorageLootCap = GetIntegerValue("ResourceStorageLootCap", 0);
			i_darkElixirStorageLootCap = GetIntegerValue("DarkElixirStorageLootCap", 0);
			i_warPrizeResourceCap = GetIntegerValue("WarPrizeResourceCap", 0);
			i_legendPrizeGoldCap = GetIntegerValue("LegendPrizeGoldCap", 0);
			i_legendPrizeElixirCap = GetIntegerValue("LegendPrizeElixirCap", 0);
			i_legendPrizeDarkElixirCap = GetIntegerValue("LegendPrizeDarkElixirCap", 0);
			i_warPrizeDarkElixirCap = GetIntegerValue("WarPrizeDarkElixirCap", 0);
			// LogicTownHallLevelData::createReferencesCustom (0x100A8E8D0), offsets 220, 224 and 228.
			i_warPrizeCommonOreCap = GetIntegerValue("WarPrizeCommonOreCap", 0);
			i_warPrizeRareOreCap = GetIntegerValue("WarPrizeRareOreCap", 0);
			i_warPrizeEpicOreCap = GetIntegerValue("WarPrizeEpicOreCap", 0);
			i_warPrizeAllianceExpCap = GetIntegerValue("WarPrizeAllianceExpCap", 0);
			i_cartLootCapResource = GetIntegerValue("CartLootCapResource", 0);
			i_cartLootReengagementResource = GetIntegerValue("CartLootReengagementResource", 0);
			i_cartLootCapDarkElixir = GetIntegerValue("CartLootCapDarkElixir", 0);
			i_cartLootReengagementDarkElixir = GetIntegerValue("CartLootReengagementDarkElixir", 0);
			i_reengagementBuildingBudget = GetIntegerValue("ReengagementBuildingBudget", 0);
			i_reengagementHeroBudget = GetIntegerValue("ReengagementHeroBudget", 0);
			i_heroBoostHours = GetIntegerValue("HeroBoostHours", 0);
			i_powerBoostHours = GetIntegerValue("PowerBoostHours", 0);
			i_starBonusBoostHours = GetIntegerValue("StarBonusBoostHours", 0);
			i_resourceProductionBoostHours = GetIntegerValue("ResourceProductionBoostHours", 0);
			i_reengagementWallBudget = GetIntegerValue("ReengagementWallBudget", 0);
			i_reengagementLabBudget = GetIntegerValue("ReengagementLabBudget", 0);
			i_elixirCartStorageCap = GetIntegerValue("ElixirCartStorageCap", 0);
			i_strengthMaxTroopTypes = GetIntegerValue("StrengthMaxTroopTypes", 0);
			i_strengthMaxSpellTypes = GetIntegerValue("StrengthMaxSpellTypes", 0);
			i_strengthMaxSiegeTypes = GetIntegerValue("StrengthMaxSiegeTypes", 0);
			i_friendlyCost = GetIntegerValue("FriendlyCost", 0);
			i_packElixir = GetIntegerValue("PackElixir", 0);
			i_packGold = GetIntegerValue("PackGold", 0);
			i_packDarkElixir = GetIntegerValue("PackDarkElixir", 0);
			i_packGold2 = GetIntegerValue("PackGold2", 0);
			i_packElixir2 = GetIntegerValue("PackElixir2", 0);
			i_duelPrizeResourceCap = GetIntegerValue("DuelPrizeResourceCap", 0);
			i_unlockStage = LogicMath.Max(GetIntegerValue("UnlockStage", 0) - 1, previousItem?.i_unlockStage ?? 0);
			i_resourceScalingPercentage = GetIntegerValue("ResourceScalingPercentage", 0);
			i_resourceScalingPercentage2 = GetIntegerValue("ResourceScalingPercentage2", 0);

			if ((uint)i_darkElixirStorageLootPercentage > 100 || (uint)i_darkElixirStorageLootPercentage > 100)
			{
				Debugger.Error("townhall_levels.csv: Invalid loot percentage!");
			}
		}

		public int GetStorageLootPercentage(LogicResourceData data)
		{
			if (LogicDataTables.GetDarkElixirData() == data)
			{
				return i_darkElixirStorageLootPercentage;
			}

			return i_resourceStorageLootPercentage;
		}

		public int GetAttackCost() =>
			i_attackCost;

		public int GetAttackCostVillage2() =>
			i_attackCostVillage2;

		public int GetFriendlyCost() =>
			i_friendlyCost;

		public int GetStorageLootCap(LogicResourceData data)
		{
			if (data != null && !data.IsPremiumCurrency())
			{
				if (LogicDataTables.GetDarkElixirData() == data)
				{
					return i_darkElixirStorageLootCap;
				}

				return i_resourceStorageLootCap;
			}

			return 0;
		}

		public int GetWarPrizeResourceCap() =>
			i_warPrizeResourceCap;

		public int GetWarPrizeDarkElixirCap() =>
			i_warPrizeDarkElixirCap;

		public int GetWarPrizeCommonOreCap() =>
			i_warPrizeCommonOreCap;

		public int GetWarPrizeRareOreCap() =>
			i_warPrizeRareOreCap;

		public int GetWarPrizeEpicOreCap() =>
			i_warPrizeEpicOreCap;

		public int GetWarPrizeAllianceExpCap() =>
			i_warPrizeAllianceExpCap;

		public int GetResourceCapLegendPrize(LogicResourceData data)
		{
			if (data == LogicDataTables.GetGoldData())
			{
				return i_legendPrizeGoldCap;
			}

			if (data == LogicDataTables.GetElixirData())
			{
				return i_legendPrizeElixirCap;
			}

			return data != null && data == LogicDataTables.GetDarkElixirData() ? i_legendPrizeDarkElixirCap : 0;
		}

		public int GetResourceCapLootCart(LogicResourceData data)
		{
			if (data == LogicDataTables.GetGoldData() || data == LogicDataTables.GetElixirData())
			{
				return i_cartLootCapResource;
			}

			if (data == LogicDataTables.GetDarkElixirData())
			{
				return i_cartLootCapDarkElixir;
			}

			return data == LogicDataTables.GetElixir2Data() ? i_elixirCartStorageCap : 0;
		}

		public int GetReengagementBuildingBudget() =>
			i_reengagementBuildingBudget;

		public int GetReengagementHeroBudget() =>
			i_reengagementHeroBudget;

		public int GetReengagementWallBudget() =>
			i_reengagementWallBudget;

		public int GetReengagementLabBudget() =>
			i_reengagementLabBudget;

		public int GetResourceReengagementLootCart(LogicResourceData data)
		{
			if (data == LogicDataTables.GetGoldData() || data == LogicDataTables.GetElixirData())
			{
				return i_cartLootReengagementResource;
			}

			return data == LogicDataTables.GetDarkElixirData() ? i_cartLootReengagementDarkElixir : 0;
		}

		public int GetMaxHousingSpace()
		{
			if (i_maxHousingSpace == -1)
			{
				CalculateHousingSpaceCap();
			}

			return i_maxHousingSpace;
		}

		public void CalculateHousingSpaceCap()
		{
			i_maxHousingSpace = 0;

			if (GetInstanceID() > 0)
			{
				m_table.GetItemAt(GetInstanceID() - 1); // Thx supercell for the crappy code.
			}

			LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);
			int dataTableCount = m_table.GetItemCount();

			if (dataTableCount > 0)
			{
				int unitHousingCostMultiplierForTotal = LogicDataTables.GetGlobals().GetUnitHousingCostMultiplierForTotal();
				int spellHousingCostMultiplierForTotal = LogicDataTables.GetGlobals().GetSpellHousingCostMultiplierForTotal();
				int heroHousingCostMultiplierForTotal = LogicDataTables.GetGlobals().GetHeroHousingCostMultiplierForTotal();
				int allianceUnitHousingCostMultiplierForTotal = LogicDataTables.GetGlobals().GetAllianceUnitHousingCostMultiplierForTotal();

				int idx = 0;

				do
				{
					LogicBuildingData buildingData = (LogicBuildingData)buildingTable.GetItemAt(idx);
					int count = m_buildingCaps[idx];

					if (count > 0)
					{
						int multiplier = unitHousingCostMultiplierForTotal;
						int maxUpgLevel = buildingData.GetMaxUpgradeLevelForTownHallLevel(GetInstanceID());

						if (maxUpgLevel >= 0)
						{
							int housingSpace = buildingData.GetUnitStorageCapacity(maxUpgLevel);

							if (!buildingData.IsAllianceCastle())
							{
								if (buildingData.IsForgesMiniSpells() || buildingData.IsForgesSpells())
								{
									multiplier = spellHousingCostMultiplierForTotal;
								}
								else if (buildingData.IsHeroBarrack())
								{
									housingSpace = buildingData.GetHeroData().GetHousingSpace();
									multiplier = heroHousingCostMultiplierForTotal;
								}
							}
							else
							{
								multiplier = allianceUnitHousingCostMultiplierForTotal;
							}

							if (housingSpace > 0)
							{
								i_maxHousingSpace += multiplier * count * housingSpace / 100;
							}
						}
					}
				} while (++idx != dataTableCount);
			}
		}

		public int GetUnlockedBuildingCount(LogicBuildingData data) =>
			m_buildingCaps[data.GetInstanceID()];

		public int GetUnlockedBuildingGearupCount(LogicBuildingData data) =>
			m_buildingGearupCaps[data.GetInstanceID()];

		public int GetUnlockedTrapCount(LogicTrapData data) =>
			m_trapCaps[data.GetInstanceID()];

		public LogicArrayList<int> GetTreasuryCaps() =>
			m_treasuryCaps;

		public int GetStrengthMaxTroopTypes() =>
			i_strengthMaxTroopTypes;

		public int GetStrengthMaxSpellTypes() =>
			i_strengthMaxSpellTypes;

		public int GetStrengthMaxSiegeTypes() =>
			i_strengthMaxSiegeTypes;

		public int GetPackElixir() =>
			i_packElixir;

		public int GetPackGold() =>
			i_packGold;

		public int GetPackDarkElixir() =>
			i_packDarkElixir;

		public int GetPackGold2() =>
			i_packGold2;

		public int GetPackElixir2() =>
			i_packElixir2;

		public int GetDuelPrizeResourceCap() =>
			i_duelPrizeResourceCap;

		/// <summary>The last Builder Base stage that a Builder Hall of this level opens.</summary>
		public int GetUnlockStage() =>
			i_unlockStage;

		/// <summary>The part of a scaled resource reward that this town hall gets.</summary>
		public int GetResourceScalingPercentage() =>
			i_resourceScalingPercentage;

		/// <summary>The part of a scaled Builder Base resource reward that this builder hall gets.</summary>
		public int GetResourceScalingPercentage2() =>
			i_resourceScalingPercentage2;

		public int GetHeroBoostHours() =>
			i_heroBoostHours;

		public int GetPowerBoostHours() =>
			i_powerBoostHours;

		public int GetStarBonusBoostHours() =>
			i_starBonusBoostHours;

		public int GetResourceProductionBoostHours() =>
			i_resourceProductionBoostHours;
	}
}