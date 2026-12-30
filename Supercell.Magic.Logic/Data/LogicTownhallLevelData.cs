using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicTownhallLevelData : LogicData
	{
		private LogicArrayList<int> m_buildingCaps;
		private LogicArrayList<int> m_buildingGearupCaps;
		private LogicArrayList<int> m_trapCaps;
		private LogicArrayList<int> m_treasuryCaps;

		private int m_attackCost;
		private int m_attackCostVillage2;
		private int m_maxHousingSpace;
		private int m_friendlyCost;
		private int m_resourceStorageLootPercentage;
		private int m_darkElixirStorageLootPercentage;
		private int m_resourceStorageLootCap;
		private int m_darkElixirStorageLootCap;
		private int m_warPrizeResourceCap;
		private int m_warPrizeDarkElixirCap;
		private int m_warPrizeCommonOreCap;
		private int m_warPrizeRareOreCap;
		private int m_warPrizeEpicOreCap;
		private int m_warPrizeAllianceExpCap;
		private int m_legendPrizeGoldCap;
		private int m_legendPrizeElixirCap;
		private int m_legendPrizeDarkElixirCap;
		private int m_cartLootCapResource;
		private int m_cartLootReengagementResource;
		private int m_cartLootCapDarkElixir;
		private int m_cartLootReengagementDarkElixir;
		private int m_reengagementBuildingBudget;
		private int m_reengagementHeroBudget;
		private int m_heroBoostHours;
		private int m_powerBoostHours;
		private int m_starBonusBoostHours;
		private int m_resourceProductionBoostHours;
		private int m_reengagementWallBudget;
		private int m_reengagementLabBudget;
		private int m_elixirCartStorageCap;
		private int m_strengthMaxTroopTypes;
		private int m_strengthMaxSpellTypes;
		private int m_strengthMaxSiegeTypes;
		private int m_packElixir;
		private int m_packGold;
		private int m_packDarkElixir;
		private int m_packGold2;
		private int m_packElixir2;
		private int m_duelPrizeResourceCap;
		private int m_unlockStage;
		private int m_resourceScalingPercentage;
		private int m_resourceScalingPercentage2;

		public LogicTownhallLevelData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			m_maxHousingSpace = -1;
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

			m_attackCost = GetIntegerValue("AttackCost", 0);
			m_attackCostVillage2 = GetIntegerValue("AttackCostVillage2", 0);
			m_resourceStorageLootPercentage = GetIntegerValue("ResourceStorageLootPercentage", 0);
			m_darkElixirStorageLootPercentage = GetIntegerValue("DarkElixirStorageLootPercentage", 0);
			m_resourceStorageLootCap = GetIntegerValue("ResourceStorageLootCap", 0);
			m_darkElixirStorageLootCap = GetIntegerValue("DarkElixirStorageLootCap", 0);
			m_warPrizeResourceCap = GetIntegerValue("WarPrizeResourceCap", 0);
			m_legendPrizeGoldCap = GetIntegerValue("LegendPrizeGoldCap", 0);
			m_legendPrizeElixirCap = GetIntegerValue("LegendPrizeElixirCap", 0);
			m_legendPrizeDarkElixirCap = GetIntegerValue("LegendPrizeDarkElixirCap", 0);
			m_warPrizeDarkElixirCap = GetIntegerValue("WarPrizeDarkElixirCap", 0);
			// LogicTownHallLevelData::createReferencesCustom (0x100A8E8D0), offsets 220, 224 and 228.
			m_warPrizeCommonOreCap = GetIntegerValue("WarPrizeCommonOreCap", 0);
			m_warPrizeRareOreCap = GetIntegerValue("WarPrizeRareOreCap", 0);
			m_warPrizeEpicOreCap = GetIntegerValue("WarPrizeEpicOreCap", 0);
			m_warPrizeAllianceExpCap = GetIntegerValue("WarPrizeAllianceExpCap", 0);
			m_cartLootCapResource = GetIntegerValue("CartLootCapResource", 0);
			m_cartLootReengagementResource = GetIntegerValue("CartLootReengagementResource", 0);
			m_cartLootCapDarkElixir = GetIntegerValue("CartLootCapDarkElixir", 0);
			m_cartLootReengagementDarkElixir = GetIntegerValue("CartLootReengagementDarkElixir", 0);
			m_reengagementBuildingBudget = GetIntegerValue("ReengagementBuildingBudget", 0);
			m_reengagementHeroBudget = GetIntegerValue("ReengagementHeroBudget", 0);
			m_heroBoostHours = GetIntegerValue("HeroBoostHours", 0);
			m_powerBoostHours = GetIntegerValue("PowerBoostHours", 0);
			m_starBonusBoostHours = GetIntegerValue("StarBonusBoostHours", 0);
			m_resourceProductionBoostHours = GetIntegerValue("ResourceProductionBoostHours", 0);
			m_reengagementWallBudget = GetIntegerValue("ReengagementWallBudget", 0);
			m_reengagementLabBudget = GetIntegerValue("ReengagementLabBudget", 0);
			m_elixirCartStorageCap = GetIntegerValue("ElixirCartStorageCap", 0);
			m_strengthMaxTroopTypes = GetIntegerValue("StrengthMaxTroopTypes", 0);
			m_strengthMaxSpellTypes = GetIntegerValue("StrengthMaxSpellTypes", 0);
			m_strengthMaxSiegeTypes = GetIntegerValue("StrengthMaxSiegeTypes", 0);
			m_friendlyCost = GetIntegerValue("FriendlyCost", 0);
			m_packElixir = GetIntegerValue("PackElixir", 0);
			m_packGold = GetIntegerValue("PackGold", 0);
			m_packDarkElixir = GetIntegerValue("PackDarkElixir", 0);
			m_packGold2 = GetIntegerValue("PackGold2", 0);
			m_packElixir2 = GetIntegerValue("PackElixir2", 0);
			m_duelPrizeResourceCap = GetIntegerValue("DuelPrizeResourceCap", 0);
			m_unlockStage = LogicMath.Max(GetIntegerValue("UnlockStage", 0) - 1, previousItem?.m_unlockStage ?? 0);
			m_resourceScalingPercentage = GetIntegerValue("ResourceScalingPercentage", 0);
			m_resourceScalingPercentage2 = GetIntegerValue("ResourceScalingPercentage2", 0);

			if ((uint)m_darkElixirStorageLootPercentage > 100 || (uint)m_darkElixirStorageLootPercentage > 100)
			{
				Debugger.Error("townhall_levels.csv: Invalid loot percentage!");
			}
		}

		public int GetStorageLootPercentage(LogicResourceData data)
		{
			if (LogicDataTables.GetDarkElixirData() == data)
			{
				return m_darkElixirStorageLootPercentage;
			}

			return m_resourceStorageLootPercentage;
		}

		public int GetAttackCost()
		{
			return m_attackCost;
		}

		public int GetAttackCostVillage2()
		{
			return m_attackCostVillage2;
		}

		public int GetFriendlyCost()
		{
			return m_friendlyCost;
		}

		public int GetStorageLootCap(LogicResourceData data)
		{
			if (data != null && !data.IsPremiumCurrency())
			{
				if (LogicDataTables.GetDarkElixirData() == data)
				{
					return m_darkElixirStorageLootCap;
				}

				return m_resourceStorageLootCap;
			}

			return 0;
		}

		public int GetWarPrizeResourceCap()
		{
			return m_warPrizeResourceCap;
		}

		public int GetWarPrizeDarkElixirCap()
		{
			return m_warPrizeDarkElixirCap;
		}

		public int GetWarPrizeCommonOreCap()
		{
			return m_warPrizeCommonOreCap;
		}

		public int GetWarPrizeRareOreCap()
		{
			return m_warPrizeRareOreCap;
		}

		public int GetWarPrizeEpicOreCap()
		{
			return m_warPrizeEpicOreCap;
		}

		public int GetWarPrizeAllianceExpCap()
		{
			return m_warPrizeAllianceExpCap;
		}

		public int GetResourceCapLegendPrize(LogicResourceData data)
		{
			if (data == LogicDataTables.GetGoldData())
			{
				return m_legendPrizeGoldCap;
			}

			if (data == LogicDataTables.GetElixirData())
			{
				return m_legendPrizeElixirCap;
			}

			return data != null && data == LogicDataTables.GetDarkElixirData() ? m_legendPrizeDarkElixirCap : 0;
		}

		public int GetResourceCapLootCart(LogicResourceData data)
		{
			if (data == LogicDataTables.GetGoldData() || data == LogicDataTables.GetElixirData())
			{
				return m_cartLootCapResource;
			}

			if (data == LogicDataTables.GetDarkElixirData())
			{
				return m_cartLootCapDarkElixir;
			}

			return data == LogicDataTables.GetElixir2Data() ? m_elixirCartStorageCap : 0;
		}

		public int GetReengagementBuildingBudget()
		{
			return m_reengagementBuildingBudget;
		}

		public int GetReengagementHeroBudget()
		{
			return m_reengagementHeroBudget;
		}

		public int GetReengagementWallBudget()
		{
			return m_reengagementWallBudget;
		}

		public int GetReengagementLabBudget()
		{
			return m_reengagementLabBudget;
		}

		public int GetResourceReengagementLootCart(LogicResourceData data)
		{
			if (data == LogicDataTables.GetGoldData() || data == LogicDataTables.GetElixirData())
			{
				return m_cartLootReengagementResource;
			}

			return data == LogicDataTables.GetDarkElixirData() ? m_cartLootReengagementDarkElixir : 0;
		}

		public int GetMaxHousingSpace()
		{
			if (m_maxHousingSpace == -1)
			{
				CalculateHousingSpaceCap();
			}

			return m_maxHousingSpace;
		}

		public void CalculateHousingSpaceCap()
		{
			m_maxHousingSpace = 0;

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
								m_maxHousingSpace += multiplier * count * housingSpace / 100;
							}
						}
					}
				} while (++idx != dataTableCount);
			}
		}

		public int GetUnlockedBuildingCount(LogicBuildingData data)
		{
			return m_buildingCaps[data.GetInstanceID()];
		}

		public int GetUnlockedBuildingGearupCount(LogicBuildingData data)
		{
			return m_buildingGearupCaps[data.GetInstanceID()];
		}

		public int GetUnlockedTrapCount(LogicTrapData data)
		{
			return m_trapCaps[data.GetInstanceID()];
		}

		public LogicArrayList<int> GetTreasuryCaps()
		{
			return m_treasuryCaps;
		}

		public int GetStrengthMaxTroopTypes()
		{
			return m_strengthMaxTroopTypes;
		}

		public int GetStrengthMaxSpellTypes()
		{
			return m_strengthMaxSpellTypes;
		}

		public int GetStrengthMaxSiegeTypes()
		{
			return m_strengthMaxSiegeTypes;
		}

		public int GetPackElixir()
		{
			return m_packElixir;
		}

		public int GetPackGold()
		{
			return m_packGold;
		}

		public int GetPackDarkElixir()
		{
			return m_packDarkElixir;
		}

		public int GetPackGold2()
		{
			return m_packGold2;
		}

		public int GetPackElixir2()
		{
			return m_packElixir2;
		}

		public int GetDuelPrizeResourceCap()
		{
			return m_duelPrizeResourceCap;
		}

		/// <summary>The last Builder Base stage that a Builder Hall of this level opens.</summary>
		public int GetUnlockStage()
		{
			return m_unlockStage;
		}

		/// <summary>The part of a scaled resource reward that this town hall gets.</summary>
		public int GetResourceScalingPercentage()
		{
			return m_resourceScalingPercentage;
		}

		/// <summary>The part of a scaled Builder Base resource reward that this builder hall gets.</summary>
		public int GetResourceScalingPercentage2()
		{
			return m_resourceScalingPercentage2;
		}

		public int GetHeroBoostHours()
		{
			return m_heroBoostHours;
		}

		public int GetPowerBoostHours()
		{
			return m_powerBoostHours;
		}

		public int GetStarBonusBoostHours()
		{
			return m_starBonusBoostHours;
		}

		public int GetResourceProductionBoostHours()
		{
			return m_resourceProductionBoostHours;
		}
	}
}