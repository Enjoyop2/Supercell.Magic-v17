namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicDonationHelper
    {
        public static int GetMaxDonationCount(int allianceLevel, int combatItemType)
        {
            LogicAllianceLevelData allianceLevelData = allianceLevel > 0 ? LogicDataTables.GetAllianceLevel(allianceLevel) : null;

            switch (combatItemType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    return allianceLevelData != null ? allianceLevelData.GetTroopDonationLimit() : LogicDataTables.GetGlobals().GetMaxTroopDonationCount();
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    return allianceLevelData != null ? allianceLevelData.GetSpellDonationLimit() : LogicDataTables.GetGlobals().GetMaxSpellDonationCount();
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    return allianceLevelData != null ? allianceLevelData.GetSiegeDonationLimit() : LogicDataTables.GetGlobals().GetMaxSiegeDonationCount();
                default:
                    return 0;
            }
        }

        public static int GetUnitTroopDonationUpgradeLevel(int allianceLevel)
        {
            LogicAllianceLevelData allianceLevelData = LogicDataTables.GetAllianceLevel(allianceLevel);
            return allianceLevelData != null ? allianceLevelData.GetTroopDonationUpgrade() : 0;
        }

        public static int GetRestrictedUnitHousingSpaceLimit(LogicArrayList<LogicCombatItemData> items, LogicArrayList<int> counts)
        {
            Debugger.DoAssert(items.Size() == counts.Size(), "Size of filtered require alliance units array and count array must match");

            int housingSpace = 0;

            for (int i = 0; i < items.Size(); i++)
            {
                housingSpace += items[i].GetHousingSpace() * counts[i];
            }

            return housingSpace;
        }

        public static int GetRestrictedUnitDonationCapacityUsed(LogicArrayList<DonationContainer> arrayList, LogicArrayList<LogicCombatItemData> items, LogicArrayList<int> counts,
                                                                bool maxLevel, int allianceCastleLevel)
        {
            if (arrayList == null)
            {
                return 0;
            }

            int capacity = 0;

            for (int i = 0; i < items.Size(); i++)
            {
                capacity += LogicMath.Min(LogicDonationHelper.GetTotalDonationCapacity(arrayList, items[i], maxLevel, allianceCastleLevel), items[i].GetHousingSpace() * counts[i]);
            }

            return capacity;
        }

        /// <summary>A request for the highest level only counts units that reach the highest level the castle takes.</summary>
        public static bool IsMatchingDonation(int globalId, LogicCombatItemData data, int upgLevel, bool maxLevel, int allianceLevel, int allianceCastleLevel)
        {
            if (data.GetGlobalID() != globalId)
            {
                return false;
            }

            return !maxLevel || data.GetMaxDonationLevel(allianceCastleLevel) <= upgLevel + LogicDonationHelper.GetUnitTroopDonationUpgradeLevel(allianceLevel);
        }

        public static int GetTotalDonationCapacity(LogicArrayList<DonationContainer> arrayList, LogicCombatItemData data, bool maxLevel, int allianceCastleLevel)
        {
            int capacity = 0;

            if (arrayList != null)
            {
                for (int i = 0; i < arrayList.Size(); i++)
                {
                    capacity += arrayList[i].GetDonationCapacity(data, maxLevel, allianceCastleLevel);
                }
            }

            return capacity;
        }

        public static int GetTotalDonationCapacity(LogicArrayList<DonationContainer> arrayList, int unitType)
        {
            if (arrayList != null)
            {
                int count = 0;

                for (int i = 0; i < arrayList.Size(); i++)
                {
                    count += arrayList[i].GetDonationCapacity(unitType);
                }

                return count;
            }

            return 0;
        }

        public static int GetTotalDonateCount(LogicArrayList<DonationContainer> arrayList, LogicLong avatarId, int unitType)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (LogicLong.Equals(arrayList[i].GetAvatarId(), avatarId))
                {
                    return arrayList[i].GetDonationTypeCount(unitType);
                }
            }

            return 0;
        }

        public static int GetDonateCount(LogicArrayList<DonationContainer> arrayList, LogicLong avatarId, LogicCombatItemData data)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (LogicLong.Equals(arrayList[i].GetAvatarId(), avatarId))
                {
                    return arrayList[i].GetDonationCount(data);
                }
            }

            return 0;
        }

        public static int GetDonateCountAll(LogicArrayList<DonationContainer> arrayList, LogicCombatItemData data, int upgLevel)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            int count = 0;

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (arrayList[i].GetUnitLevel(data) == upgLevel)
                {
                    count += arrayList[i].GetDonationCount(data);
                }
            }

            return count;
        }

        public static int GetDonateCountAllMinLevel(LogicArrayList<DonationContainer> arrayList, LogicCombatItemData data, int upgLevel)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            int count = 0;

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (arrayList[i].GetUnitLevel(data) >= upgLevel)
                {
                    count += arrayList[i].GetDonationCount(data);
                }
            }

            return count;
        }

        public static int GetDonateCountAllAnyLevel(LogicArrayList<DonationContainer> arrayList, LogicCombatItemData data)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            int count = 0;

            for (int i = 0; i < arrayList.Size(); i++)
            {
                count += arrayList[i].GetDonationCount(data);
            }

            return count;
        }

        public static bool CanAddDonation(LogicArrayList<DonationContainer> arrayList, LogicLong avatarId, LogicCombatItemData data, int allianceLevel)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (LogicLong.Equals(arrayList[i].GetAvatarId(), avatarId))
                {
                    return arrayList[i].CanAddUnit(data, allianceLevel);
                }
            }

            return true;
        }

        public static bool CanDonateAnything(LogicArrayList<DonationContainer> arrayList, LogicLong avatarId, int allianceLevel, bool includeSpells, bool includeSiegeMachines)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (LogicLong.Equals(arrayList[i].GetAvatarId(), avatarId))
                {
                    if (arrayList[i].IsDonationLimitReached(allianceLevel, includeSpells, includeSiegeMachines))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public static int AddDonation(LogicArrayList<DonationContainer> arrayList, LogicLong avatarId, LogicCombatItemData data, int upgLevel)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");
            int index = -1;

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (LogicLong.Equals(arrayList[i].GetAvatarId(), avatarId))
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                arrayList[index].AddUnit(data, upgLevel);
            }
            else
            {
                DonationContainer donationContainer = new DonationContainer(avatarId.Clone());
                donationContainer.AddUnit(data, upgLevel);
                arrayList.Add(donationContainer);
            }

            return data.GetHousingSpace();
        }

        public static void SetUnitLevel(LogicArrayList<DonationContainer> arrayList, LogicLong avatarId, LogicCombatItemData data, int upgLevel)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (LogicLong.Equals(arrayList[i].GetAvatarId(), avatarId))
                {
                    arrayList[i].SetUnitLevel(data, upgLevel);
                    break;
                }
            }
        }

        public static int RemoveDonation(LogicArrayList<DonationContainer> arrayList, LogicLong avatarId, LogicCombatItemData data)
        {
            Debugger.DoAssert(arrayList != null, "pDonations cannot be null");

            for (int i = 0; i < arrayList.Size(); i++)
            {
                if (LogicLong.Equals(arrayList[i].GetAvatarId(), avatarId))
                {
                    arrayList[i].RemoveUnit(data);
                    return data.GetHousingSpace();
                }
            }

            return 0;
        }
    }
}