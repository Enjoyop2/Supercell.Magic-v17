namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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
            this.m_maxHousingSpace = -1;
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_buildingCaps = new LogicArrayList<int>();
            this.m_buildingGearupCaps = new LogicArrayList<int>();
            this.m_trapCaps = new LogicArrayList<int>();
            this.m_treasuryCaps = new LogicArrayList<int>();

            LogicTownhallLevelData previousItem = null;

            if (this.GetInstanceID() > 0)
            {
                previousItem = (LogicTownhallLevelData) this.m_table.GetItemAt(this.GetInstanceID() - 1);
            }

            LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

            for (int i = 0; i < buildingTable.GetItemCount(); i++)
            {
                LogicData item = buildingTable.GetItemAt(i);

                int cap = this.GetIntegerValue(item.GetName(), 0);
                int gearup = this.GetIntegerValue(item.GetName() + "_gearup", 0);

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

                this.m_buildingCaps.Add(cap);
                this.m_buildingGearupCaps.Add(gearup);
            }

            LogicDataTable trapTable = LogicDataTables.GetTable(LogicDataType.TRAP);

            for (int i = 0; i < trapTable.GetItemCount(); i++)
            {
                int cap = this.GetIntegerValue(trapTable.GetItemAt(i).GetName(), 0);

                if (previousItem != null)
                {
                    if (cap == 0)
                    {
                        cap = previousItem.m_trapCaps[i];
                    }
                }

                this.m_trapCaps.Add(cap);
            }

            LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);

            for (int i = 0; i < resourceTable.GetItemCount(); i++)
            {
                this.m_treasuryCaps.Add(this.GetIntegerValue("Treasury" + resourceTable.GetItemAt(i).GetName(), 0));
            }

            this.m_attackCost = this.GetIntegerValue("AttackCost", 0);
            this.m_attackCostVillage2 = this.GetIntegerValue("AttackCostVillage2", 0);
            this.m_resourceStorageLootPercentage = this.GetIntegerValue("ResourceStorageLootPercentage", 0);
            this.m_darkElixirStorageLootPercentage = this.GetIntegerValue("DarkElixirStorageLootPercentage", 0);
            this.m_resourceStorageLootCap = this.GetIntegerValue("ResourceStorageLootCap", 0);
            this.m_darkElixirStorageLootCap = this.GetIntegerValue("DarkElixirStorageLootCap", 0);
            this.m_warPrizeResourceCap = this.GetIntegerValue("WarPrizeResourceCap", 0);
            this.m_legendPrizeGoldCap = this.GetIntegerValue("LegendPrizeGoldCap", 0);
            this.m_legendPrizeElixirCap = this.GetIntegerValue("LegendPrizeElixirCap", 0);
            this.m_legendPrizeDarkElixirCap = this.GetIntegerValue("LegendPrizeDarkElixirCap", 0);
            this.m_warPrizeDarkElixirCap = this.GetIntegerValue("WarPrizeDarkElixirCap", 0);
            this.m_warPrizeCommonOreCap = this.GetIntegerValue("WarPrizeCommonOreCap", 0);
            this.m_warPrizeRareOreCap = this.GetIntegerValue("WarPrizeRareOreCap", 0);
            this.m_warPrizeEpicOreCap = this.GetIntegerValue("WarPrizeEpicOreCap", 0);
            this.m_warPrizeAllianceExpCap = this.GetIntegerValue("WarPrizeAllianceExpCap", 0);
            this.m_cartLootCapResource = this.GetIntegerValue("CartLootCapResource", 0);
            this.m_cartLootReengagementResource = this.GetIntegerValue("CartLootReengagementResource", 0);
            this.m_cartLootCapDarkElixir = this.GetIntegerValue("CartLootCapDarkElixir", 0);
            this.m_cartLootReengagementDarkElixir = this.GetIntegerValue("CartLootReengagementDarkElixir", 0);
            this.m_reengagementBuildingBudget = this.GetIntegerValue("ReengagementBuildingBudget", 0);
            this.m_reengagementHeroBudget = this.GetIntegerValue("ReengagementHeroBudget", 0);
            this.m_heroBoostHours = this.GetIntegerValue("HeroBoostHours", 0);
            this.m_powerBoostHours = this.GetIntegerValue("PowerBoostHours", 0);
            this.m_starBonusBoostHours = this.GetIntegerValue("StarBonusBoostHours", 0);
            this.m_resourceProductionBoostHours = this.GetIntegerValue("ResourceProductionBoostHours", 0);
            this.m_reengagementWallBudget = this.GetIntegerValue("ReengagementWallBudget", 0);
            this.m_reengagementLabBudget = this.GetIntegerValue("ReengagementLabBudget", 0);
            this.m_elixirCartStorageCap = this.GetIntegerValue("ElixirCartStorageCap", 0);
            this.m_strengthMaxTroopTypes = this.GetIntegerValue("StrengthMaxTroopTypes", 0);
            this.m_strengthMaxSpellTypes = this.GetIntegerValue("StrengthMaxSpellTypes", 0);
            this.m_strengthMaxSiegeTypes = this.GetIntegerValue("StrengthMaxSiegeTypes", 0);
            this.m_friendlyCost = this.GetIntegerValue("FriendlyCost", 0);
            this.m_packElixir = this.GetIntegerValue("PackElixir", 0);
            this.m_packGold = this.GetIntegerValue("PackGold", 0);
            this.m_packDarkElixir = this.GetIntegerValue("PackDarkElixir", 0);
            this.m_packGold2 = this.GetIntegerValue("PackGold2", 0);
            this.m_packElixir2 = this.GetIntegerValue("PackElixir2", 0);
            this.m_duelPrizeResourceCap = this.GetIntegerValue("DuelPrizeResourceCap", 0);
            this.m_unlockStage = LogicMath.Max(this.GetIntegerValue("UnlockStage", 0) - 1, previousItem?.m_unlockStage ?? 0);
            this.m_resourceScalingPercentage = this.GetIntegerValue("ResourceScalingPercentage", 0);
            this.m_resourceScalingPercentage2 = this.GetIntegerValue("ResourceScalingPercentage2", 0);

            if ((uint) this.m_darkElixirStorageLootPercentage > 100 || (uint) this.m_darkElixirStorageLootPercentage > 100)
            {
                Debugger.Error("townhall_levels.csv: Invalid loot percentage!");
            }
        }

        public int GetStorageLootPercentage(LogicResourceData data)
        {
            if (LogicDataTables.GetDarkElixirData() == data)
            {
                return this.m_darkElixirStorageLootPercentage;
            }

            return this.m_resourceStorageLootPercentage;
        }

        public int GetAttackCost()
        {
            return this.m_attackCost;
        }

        public int GetAttackCostVillage2()
        {
            return this.m_attackCostVillage2;
        }

        public int GetFriendlyCost()
        {
            return this.m_friendlyCost;
        }

        public int GetStorageLootCap(LogicResourceData data)
        {
            if (data != null && !data.IsPremiumCurrency())
            {
                if (LogicDataTables.GetDarkElixirData() == data)
                {
                    return this.m_darkElixirStorageLootCap;
                }

                return this.m_resourceStorageLootCap;
            }

            return 0;
        }

        public int GetWarPrizeResourceCap()
        {
            return this.m_warPrizeResourceCap;
        }

        public int GetWarPrizeDarkElixirCap()
        {
            return this.m_warPrizeDarkElixirCap;
        }

        public int GetWarPrizeCommonOreCap()
        {
            return this.m_warPrizeCommonOreCap;
        }

        public int GetWarPrizeRareOreCap()
        {
            return this.m_warPrizeRareOreCap;
        }

        public int GetWarPrizeEpicOreCap()
        {
            return this.m_warPrizeEpicOreCap;
        }

        public int GetWarPrizeAllianceExpCap()
        {
            return this.m_warPrizeAllianceExpCap;
        }

        public int GetResourceCapLegendPrize(LogicResourceData data)
        {
            if (data == LogicDataTables.GetGoldData())
            {
                return this.m_legendPrizeGoldCap;
            }

            if (data == LogicDataTables.GetElixirData())
            {
                return this.m_legendPrizeElixirCap;
            }

            return data != null && data == LogicDataTables.GetDarkElixirData() ? this.m_legendPrizeDarkElixirCap : 0;
        }

        public int GetResourceCapLootCart(LogicResourceData data)
        {
            if (data == LogicDataTables.GetGoldData() || data == LogicDataTables.GetElixirData())
            {
                return this.m_cartLootCapResource;
            }

            if (data == LogicDataTables.GetDarkElixirData())
            {
                return this.m_cartLootCapDarkElixir;
            }

            return data == LogicDataTables.GetElixir2Data() ? this.m_elixirCartStorageCap : 0;
        }

        public int GetReengagementBuildingBudget()
        {
            return this.m_reengagementBuildingBudget;
        }

        public int GetReengagementHeroBudget()
        {
            return this.m_reengagementHeroBudget;
        }

        public int GetReengagementWallBudget()
        {
            return this.m_reengagementWallBudget;
        }

        public int GetReengagementLabBudget()
        {
            return this.m_reengagementLabBudget;
        }

        public int GetResourceReengagementLootCart(LogicResourceData data)
        {
            if (data == LogicDataTables.GetGoldData() || data == LogicDataTables.GetElixirData())
            {
                return this.m_cartLootReengagementResource;
            }

            return data == LogicDataTables.GetDarkElixirData() ? this.m_cartLootReengagementDarkElixir : 0;
        }

        public int GetMaxHousingSpace()
        {
            if (this.m_maxHousingSpace == -1)
            {
                this.CalculateHousingSpaceCap();
            }

            return this.m_maxHousingSpace;
        }

        public void CalculateHousingSpaceCap()
        {
            this.m_maxHousingSpace = 0;

            LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);
            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicBuildingData heroTavernData = null;
            int townHallLevel = this.GetInstanceID();

            for (int i = 0; i < buildingTable.GetItemCount(); i++)
            {
                LogicBuildingData buildingData = (LogicBuildingData) buildingTable.GetItemAt(i);

                if (buildingData.IsHeroTavern())
                {
                    heroTavernData = buildingData;
                }

                int count = this.m_buildingCaps[i];

                if (count < 1 || buildingData.GetVillageType() != 0)
                {
                    continue;
                }

                int maxUpgLevel = buildingData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);

                if (maxUpgLevel < 0)
                {
                    continue;
                }

                int multiplier;
                int housingSpace;

                if (buildingData.IsAllianceCastle())
                {
                    multiplier = globals.GetAllianceUnitHousingCostMultiplierForTotal();
                    housingSpace = buildingData.GetUnitStorageCapacity(maxUpgLevel);
                }
                else if (buildingData.IsForgesMiniSpells() || buildingData.IsForgesSpells())
                {
                    multiplier = globals.GetSpellHousingCostMultiplierForTotal();
                    housingSpace = buildingData.GetAltUnitStorageCapacity(maxUpgLevel);
                }
                else if (buildingData.IsHeroBarrack())
                {
                    LogicHeroData heroData = buildingData.GetHeroData();

                    multiplier = globals.GetHeroHousingCostMultiplierForTotal();
                    housingSpace = LogicGamePlayUtil.GetHousingSpace(heroData, heroData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));
                }
                else
                {
                    bool siegeWorkshop = buildingData.GetName() is "Siege Workshop" or "SiegeWorkshop";

                    multiplier = globals.GetUnitHousingCostMultiplierForTotal();
                    housingSpace = buildingData.GetCombatStorageCapacity(maxUpgLevel, siegeWorkshop ? LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE : LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
                }

                this.m_maxHousingSpace += multiplier * count * housingSpace / 100;
            }

            int heroTavernLevel = heroTavernData?.GetMaxUpgradeLevelForTownHallLevel(townHallLevel) ?? -1;

            if (heroTavernLevel == -1)
            {
                return;
            }

            int[] heroSlots = new int[globals.GetHeroSlotCount(heroTavernLevel)];
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData heroData = (LogicHeroData) heroTable.GetItemAt(i);

                if (heroData.GetVillageType() != 0 || heroData.GetRequiredHeroTavernLevel(0) > heroTavernLevel)
                {
                    continue;
                }

                int housingSpace = globals.GetHeroHousingCostMultiplierForTotal() *
                                   LogicGamePlayUtil.GetHousingSpace(heroData, heroData.GetMaxUpgradeLevelForHeroTavernLevel(heroTavernLevel)) / 100;

                for (int j = 0; j < heroSlots.Length; j++)
                {
                    if (heroSlots[j] < housingSpace)
                    {
                        heroSlots[j] = housingSpace;
                        break;
                    }
                }
            }

            for (int i = 0; i < heroSlots.Length; i++)
            {
                this.m_maxHousingSpace += heroSlots[i];
            }
        }

        public int GetUnlockedBuildingCount(LogicBuildingData data)
        {
            return this.m_buildingCaps[data.GetInstanceID()];
        }

        public int GetUnlockedBuildingGearupCount(LogicBuildingData data)
        {
            return this.m_buildingGearupCaps[data.GetInstanceID()];
        }

        public int GetUnlockedTrapCount(LogicTrapData data)
        {
            return this.m_trapCaps[data.GetInstanceID()];
        }

        public LogicArrayList<int> GetTreasuryCaps()
        {
            return this.m_treasuryCaps;
        }

        public int GetStrengthMaxTroopTypes()
        {
            return this.m_strengthMaxTroopTypes;
        }

        public int GetStrengthMaxSpellTypes()
        {
            return this.m_strengthMaxSpellTypes;
        }

        public int GetStrengthMaxSiegeTypes()
        {
            return this.m_strengthMaxSiegeTypes;
        }

        public int GetPackElixir()
        {
            return this.m_packElixir;
        }

        public int GetPackGold()
        {
            return this.m_packGold;
        }

        public int GetPackDarkElixir()
        {
            return this.m_packDarkElixir;
        }

        public int GetPackGold2()
        {
            return this.m_packGold2;
        }

        public int GetPackElixir2()
        {
            return this.m_packElixir2;
        }

        public int GetDuelPrizeResourceCap()
        {
            return this.m_duelPrizeResourceCap;
        }

        public int GetUnlockStage()
        {
            return this.m_unlockStage;
        }

        public int GetResourceScalingPercentage()
        {
            return this.m_resourceScalingPercentage;
        }

        public int GetResourceScalingPercentage2()
        {
            return this.m_resourceScalingPercentage2;
        }

        public int GetHeroBoostHours()
        {
            return this.m_heroBoostHours;
        }

        public int GetPowerBoostHours()
        {
            return this.m_powerBoostHours;
        }

        public int GetStarBonusBoostHours()
        {
            return this.m_starBonusBoostHours;
        }

        public int GetResourceProductionBoostHours()
        {
            return this.m_resourceProductionBoostHours;
        }

        public int GetStrengthMaxSquadTypes() => GetIntegerValue("StrengthMaxSquadTypes", 0);
        public int GetLeagueTier() => GetIntegerValue("LeagueTier", 0);
        public int GetUnrankedGoldRewardStarBonus() => GetIntegerValue("UnrankedGoldRewardStarBonus", 0);
        public int GetUnrankedElixirRewardStarBonus() => GetIntegerValue("UnrankedElixirRewardStarBonus", 0);
        public int GetUnrankedDarkElixirRewardStarBonus() => GetIntegerValue("UnrankedDarkElixirRewardStarBonus", 0);
        public int GetUnrankedCommonOreRewardStarBonus() => GetIntegerValue("UnrankedCommonOreRewardStarBonus", 0);
        public int GetUnrankedRareOreRewardStarBonus() => GetIntegerValue("UnrankedRareOreRewardStarBonus", 0);
        public int GetUnrankedEpicOreRewardStarBonus() => GetIntegerValue("UnrankedEpicOreRewardStarBonus", 0);
        public int GetSeasonPassResourceScalingPercentage() => GetIntegerValue("SeasonPassResourceScalingPercentage", 0);
        public int GetSeasonPassResourceScalingPercentage2() => GetIntegerValue("SeasonPassResourceScalingPercentage2", 0);
        public int GetScaleByTHPercent() => GetIntegerValue("ScaleByTHPercent", 0);
        public int GetRankedPrestigeCap() => GetIntegerValue("RankedPrestigeCap", 0);
    }
}