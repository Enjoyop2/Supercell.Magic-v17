namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class DonateStreamEntry : StreamEntry
    {
        private int m_castleLevel;
        private int m_castleTotalCapacity;
        private int m_castleTotalSpellCapacity;
        private int m_castleUsedCapacity;
        private int m_castleUsedSpellCapacity;
        private int m_castleTotalSiegeMachineCapacity;
        private int m_castleUsedSiegeMachineCapacity;
        private LogicArrayList<DonationContainer> m_donationContainerList;
        private string m_message;
        private LogicArrayList<LogicUnitSlot> m_allianceUnits;
        private bool m_requiredUnitsMaxLevel;
        private LogicArrayList<LogicDataSlot> m_requiredAllianceUnits;
        private int m_donationPendingRequestCount;

        public DonateStreamEntry()
        {
            this.m_donationContainerList = new LogicArrayList<DonationContainer>();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_castleLevel = stream.ReadInt();
            this.m_castleTotalCapacity = stream.ReadInt();
            this.m_castleTotalSpellCapacity = stream.ReadInt();
            this.m_castleUsedCapacity = stream.ReadInt();
            this.m_castleUsedSpellCapacity = stream.ReadInt();
            this.m_castleTotalSiegeMachineCapacity = stream.ReadInt();
            this.m_castleUsedSiegeMachineCapacity = stream.ReadInt();

            this.m_donationContainerList.Clear();

            for (int i = 0, size = stream.ReadInt(); i < size; i++)
            {
                DonationContainer donationContainer = new DonationContainer();
                donationContainer.Decode(stream);
                this.m_donationContainerList.Add(donationContainer);
            }

            if (stream.ReadBoolean())
            {
                this.m_message = stream.ReadString(900000);
            }

            int allianceUnitCount = stream.ReadInt();

            if (allianceUnitCount > -1)
            {
                this.m_allianceUnits = new LogicArrayList<LogicUnitSlot>(allianceUnitCount);

                for (int i = 0; i < allianceUnitCount; i++)
                {
                    LogicUnitSlot unitSlot = new LogicUnitSlot(null, -1, 0);
                    unitSlot.Decode(stream);
                    this.m_allianceUnits.Add(unitSlot);
                }
            }

            this.m_requiredUnitsMaxLevel = stream.ReadBoolean();

            int requiredAllianceUnitCount = stream.ReadInt();

            if (requiredAllianceUnitCount > -1)
            {
                this.m_requiredAllianceUnits = new LogicArrayList<LogicDataSlot>(requiredAllianceUnitCount);

                for (int i = 0; i < requiredAllianceUnitCount; i++)
                {
                    LogicDataSlot dataSlot = new LogicDataSlot(null, 0);
                    dataSlot.Decode(stream);
                    this.m_requiredAllianceUnits.Add(dataSlot);
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_castleLevel);
            encoder.WriteInt(this.m_castleTotalCapacity);
            encoder.WriteInt(this.m_castleTotalSpellCapacity);
            encoder.WriteInt(this.m_castleUsedCapacity);
            encoder.WriteInt(this.m_castleUsedSpellCapacity);
            encoder.WriteInt(this.m_castleTotalSiegeMachineCapacity);
            encoder.WriteInt(this.m_castleUsedSiegeMachineCapacity);

            encoder.WriteInt(this.m_donationContainerList.Size());

            for (int i = 0; i < this.m_donationContainerList.Size(); i++)
            {
                this.m_donationContainerList[i].Encode(encoder);
            }

            if (this.m_message != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteString(this.m_message);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            if (this.m_allianceUnits != null)
            {
                encoder.WriteInt(this.m_allianceUnits.Size());

                for (int i = 0; i < this.m_allianceUnits.Size(); i++)
                {
                    this.m_allianceUnits[i].Encode(encoder);
                }
            }
            else
            {
                encoder.WriteInt(-1);
            }

            encoder.WriteBoolean(this.m_requiredUnitsMaxLevel);

            if (this.m_requiredAllianceUnits != null)
            {
                encoder.WriteInt(this.m_requiredAllianceUnits.Size());

                for (int i = 0; i < this.m_requiredAllianceUnits.Size(); i++)
                {
                    this.m_requiredAllianceUnits[i].Encode(encoder);
                }
            }
            else
            {
                encoder.WriteInt(-1);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_castleLevel = 0;
            this.m_castleTotalCapacity = 0;
            this.m_castleTotalSpellCapacity = 0;
            this.m_castleUsedCapacity = 0;
            this.m_castleUsedSpellCapacity = 0;
            this.m_castleTotalSiegeMachineCapacity = 0;
            this.m_castleUsedSiegeMachineCapacity = 0;
            this.m_donationContainerList = new LogicArrayList<DonationContainer>();
            this.m_message = null;
            this.m_allianceUnits = null;
            this.m_requiredUnitsMaxLevel = false;
            this.m_requiredAllianceUnits = null;
            this.m_donationPendingRequestCount = 0;
        }

        public int GetCastleLevel()
        {
            return this.m_castleLevel;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public void SetAllianceUnits(LogicArrayList<LogicUnitSlot> value)
        {
            this.m_allianceUnits = value;
        }

        public bool GetRequiredUnitsMaxLevel()
        {
            return this.m_requiredUnitsMaxLevel;
        }

        public int GetDonationPendingRequestCount()
        {
            return this.m_donationPendingRequestCount;
        }

        public void SetDonationPendingRequestCount(int value)
        {
            this.m_donationPendingRequestCount = value;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.DONATE;
        }


        public void SetCastleLevel(int castleLevel, int castleUsedCapacity, int castleTotalCapacity, int castleUsedSpellCapacity, int castleTotalSpellCapacity,
                                   int castleUsedSiegeMachineCapacity, int castleTotalSiegeMachineCapacity)
        {
            this.m_castleLevel = castleLevel;
            this.m_castleUsedCapacity = castleUsedCapacity;
            this.m_castleTotalCapacity = castleTotalCapacity;
            this.m_castleUsedSpellCapacity = castleUsedSpellCapacity;
            this.m_castleTotalSpellCapacity = castleTotalSpellCapacity;
            this.m_castleUsedSiegeMachineCapacity = castleUsedSiegeMachineCapacity;
            this.m_castleTotalSiegeMachineCapacity = castleTotalSiegeMachineCapacity;
        }

        public void SetRequiredAllianceUnits(LogicArrayList<LogicDataSlot> requiredAllianceUnits, bool maxLevel)
        {
            this.m_requiredAllianceUnits = requiredAllianceUnits;
            this.m_requiredUnitsMaxLevel = maxLevel;
        }

        public int GetCastleTotalCapacity(int combatItemType)
        {
            switch (combatItemType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER: return this.m_castleTotalCapacity;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE: return this.m_castleTotalSiegeMachineCapacity;
                default: return this.m_castleTotalSpellCapacity;
            }
        }

        public int GetCastleUsedCapacity(int combatItemType)
        {
            int usedCapacity;

            switch (combatItemType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    usedCapacity = this.m_castleUsedCapacity;
                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    usedCapacity = this.m_castleUsedSiegeMachineCapacity;
                    break;
                default:
                    usedCapacity = this.m_castleUsedSpellCapacity;
                    break;
            }

            return usedCapacity + LogicDonationHelper.GetTotalDonationCapacity(this.m_donationContainerList, combatItemType);
        }

        public bool IsCastleFull()
        {
            return this.GetCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) >= this.m_castleTotalCapacity &&
                   this.GetCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) >= this.m_castleTotalSpellCapacity &&
                   this.GetCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) >= this.m_castleTotalSiegeMachineCapacity;
        }

        public int GetTotalDonateCount(LogicLong avatarId, int combatItemType)
        {
            return LogicDonationHelper.GetTotalDonateCount(this.m_donationContainerList, avatarId, combatItemType);
        }

        public int GetDonateCount(LogicLong avatarId, LogicCombatItemData data)
        {
            return LogicDonationHelper.GetDonateCount(this.m_donationContainerList, avatarId, data);
        }

        public int GetDonateCountAll(LogicCombatItemData data, int upgLevel)
        {
            return LogicDonationHelper.GetDonateCountAll(this.m_donationContainerList, data, upgLevel);
        }

        public int GetDonateCountAllMinLevel(LogicCombatItemData data, int upgLevel)
        {
            return LogicDonationHelper.GetDonateCountAllMinLevel(this.m_donationContainerList, data, upgLevel);
        }

        public int GetDonateCountAllAnyLevel(LogicCombatItemData data)
        {
            return LogicDonationHelper.GetDonateCountAllAnyLevel(this.m_donationContainerList, data);
        }

        public bool CanAddDonation(LogicLong avatarId, LogicCombatItemData data, int allianceLevel, int upgLevel)
        {
            return this.GetDonationStatus(avatarId, data, allianceLevel, upgLevel) == 0;
        }

        public int GetDonationStatus(LogicLong avatarId, LogicCombatItemData data, int allianceLevel, int upgLevel)
        {
            if (LogicLong.Equals(avatarId, this.GetSenderAvatarId()))
            {
                return 1;
            }

            int combatItemType = data.GetProductionQueueType();

            if (data.GetHousingSpace() > this.GetCastleTotalCapacity(combatItemType) - this.GetCastleUsedCapacity(combatItemType))
            {
                return 2;
            }

            if (!LogicDonationHelper.CanAddDonation(this.m_donationContainerList, avatarId, data, allianceLevel))
            {
                return 3;
            }

            if (!this.CanDonateByRestrictions(data, upgLevel, allianceLevel))
            {
                return 4;
            }

            if (data.DisallowDonation(0, this.m_castleLevel))
            {
                return 5;
            }

            return 0;
        }

        /// <summary>The space left for other units has to stay free for the units that the request asks for.</summary>
        public bool CanDonateByRestrictions(LogicCombatItemData data, int upgLevel, int allianceLevel)
        {
            if (data == null)
            {
                return false;
            }

            if (this.m_requiredAllianceUnits == null)
            {
                return true;
            }

            int combatItemType = data.GetProductionQueueType();

            LogicArrayList<LogicCombatItemData> items = new LogicArrayList<LogicCombatItemData>();
            LogicArrayList<int> counts = new LogicArrayList<int>();

            DonateStreamEntry.CreateCombatItemDataArrayForDonations(this.m_requiredAllianceUnits, combatItemType, items, counts);

            int housingSpaceLimit = LogicDonationHelper.GetRestrictedUnitHousingSpaceLimit(items, counts);

            if (housingSpaceLimit < 1)
            {
                return true;
            }

            for (int i = 0; i < items.Size(); i++)
            {
                if (LogicDonationHelper.IsMatchingDonation(items[i].GetGlobalID(), data, upgLevel, this.m_requiredUnitsMaxLevel, allianceLevel, this.m_castleLevel) &&
                    data.GetHousingSpace() * counts[i] >= data.GetHousingSpace() +
                    LogicDonationHelper.GetTotalDonationCapacity(this.m_donationContainerList, data, this.m_requiredUnitsMaxLevel, this.m_castleLevel))
                {
                    return true;
                }
            }

            int restrictedCapacityUsed = LogicDonationHelper.GetRestrictedUnitDonationCapacityUsed(this.m_donationContainerList, items, counts,
                                                                                                   this.m_requiredUnitsMaxLevel, this.m_castleLevel);
            int freeCapacity = LogicMath.Max(this.GetCastleTotalCapacity(combatItemType) - housingSpaceLimit, 0) -
                               LogicMath.Max(this.GetCastleUsedCapacity(combatItemType) - restrictedCapacityUsed, 0);

            return freeCapacity >= data.GetHousingSpace();
        }

        public bool CanDonateAnythingWithRestrictions(int combatItemType, LogicArrayList<LogicCombatItemData> combatItems, int allianceLevel, int housingSpace)
        {
            if (this.m_requiredAllianceUnits == null)
            {
                return true;
            }

            LogicArrayList<LogicCombatItemData> items = new LogicArrayList<LogicCombatItemData>();
            LogicArrayList<int> counts = new LogicArrayList<int>();

            DonateStreamEntry.CreateCombatItemDataArrayForDonations(this.m_requiredAllianceUnits, combatItemType, items, counts);

            int housingSpaceLimit = LogicDonationHelper.GetRestrictedUnitHousingSpaceLimit(items, counts);

            if (housingSpaceLimit < 1)
            {
                return true;
            }

            for (int i = 0; i < items.Size(); i++)
            {
                for (int j = 0; j < combatItems.Size(); j++)
                {
                    if (LogicDonationHelper.IsMatchingDonation(combatItems[j].GetGlobalID(), items[i], combatItems[j].GetUpgradeLevelCount() - 1, this.m_requiredUnitsMaxLevel,
                                                               allianceLevel, this.m_castleLevel) &&
                        items[i].GetHousingSpace() * counts[i] >= items[i].GetHousingSpace() +
                        LogicDonationHelper.GetTotalDonationCapacity(this.m_donationContainerList, items[i], this.m_requiredUnitsMaxLevel, this.m_castleLevel))
                    {
                        return true;
                    }
                }
            }

            int restrictedCapacityUsed = LogicDonationHelper.GetRestrictedUnitDonationCapacityUsed(this.m_donationContainerList, items, counts,
                                                                                                   this.m_requiredUnitsMaxLevel, this.m_castleLevel);
            int freeCapacity = LogicMath.Max(this.GetCastleTotalCapacity(combatItemType) - housingSpaceLimit, 0) -
                               LogicMath.Max(this.GetCastleUsedCapacity(combatItemType) - restrictedCapacityUsed, 0);

            return freeCapacity >= housingSpace;
        }

        public static void CreateCombatItemDataArrayForDonations(LogicArrayList<LogicDataSlot> requiredAllianceUnits, int combatItemType, LogicArrayList<LogicCombatItemData> items,
                                                                 LogicArrayList<int> counts)
        {
            if (requiredAllianceUnits != null)
            {
                for (int i = 0; i < requiredAllianceUnits.Size(); i++)
                {
                    LogicData data = requiredAllianceUnits[i].GetData();
                    int count = requiredAllianceUnits[i].GetCount();

                    if (data != null && count > 0 && (data.GetDataType() == LogicDataType.CHARACTER || data.GetDataType() == LogicDataType.SPELL))
                    {
                        LogicCombatItemData combatItemData = (LogicCombatItemData) data;

                        if (combatItemData.GetProductionQueueType() == combatItemType)
                        {
                            items.Add(combatItemData);
                            counts.Add(count);
                        }
                    }
                }
            }
        }

        public void AddDonation(LogicLong avatarId, LogicCombatItemData data, int upgLevel)
        {
            LogicDonationHelper.AddDonation(this.m_donationContainerList, avatarId, data, upgLevel);
        }

        public int RemoveDonation(LogicLong avatarId, LogicCombatItemData data)
        {
            return LogicDonationHelper.RemoveDonation(this.m_donationContainerList, avatarId, data);
        }

        public int GetAllianceUnitCount()
        {
            return this.m_allianceUnits != null ? this.m_allianceUnits.Size() : 0;
        }

        public LogicUnitSlot GetAllianceUnit(int idx)
        {
            return this.m_allianceUnits[idx];
        }

        public int GetRequiredAllianceUnitCount()
        {
            return this.m_requiredAllianceUnits != null ? this.m_requiredAllianceUnits.Size() : 0;
        }

        public LogicDataSlot GetRequiredAllianceUnit(int idx)
        {
            return this.m_requiredAllianceUnits[idx];
        }

        public bool IsUnfulfilledRequiredUnit(LogicCombatItemData data, int upgLevel)
        {
            for (int i = 0; i < this.GetRequiredAllianceUnitCount(); i++)
            {
                if (this.m_requiredAllianceUnits[i].GetData() == data)
                {
                    int count = this.m_requiredAllianceUnits[i].GetCount();

                    if (this.m_requiredUnitsMaxLevel)
                    {
                        int maxDonationLevel = data.GetMaxDonationLevel(this.m_castleLevel);
                        return maxDonationLevel <= upgLevel && this.GetDonateCountAllMinLevel(data, maxDonationLevel) < count;
                    }

                    return this.GetDonateCountAllAnyLevel(data) < count;
                }
            }

            return false;
        }

        public bool HasAnyUnfulfilledRequiredUnits()
        {
            for (int i = 0; i < this.GetRequiredAllianceUnitCount(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) this.m_requiredAllianceUnits[i].GetData();

                int donateCount = this.m_requiredUnitsMaxLevel
                    ? this.GetDonateCountAllMinLevel(data, data.GetMaxDonationLevel(this.m_castleLevel))
                    : this.GetDonateCountAllAnyLevel(data);

                if (donateCount < this.m_requiredAllianceUnits[i].GetCount())
                {
                    return true;
                }
            }

            return false;
        }

        public int GetXPReward(LogicLong avatarId)
        {
            for (int i = 0; i < this.m_donationContainerList.Size(); i++)
            {
                if (LogicLong.Equals(this.m_donationContainerList[i].GetAvatarId(), avatarId))
                {
                    return this.m_donationContainerList[i].GetXPReward();
                }
            }

            return 0;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("DonateStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_castleLevel = LogicJSONHelper.GetInt(jsonObject, "castle_level");
            this.m_castleUsedCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used");
            this.m_castleUsedSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_sp_used");
            this.m_castleUsedSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_siege_used", 0, false);
            this.m_castleTotalCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total");
            this.m_castleTotalSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_sp_total");
            this.m_castleTotalSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_siege_total", 0, false);

            LogicJSONString messageObject = jsonObject.GetJSONString("message");

            if (messageObject != null)
            {
                this.m_message = messageObject.GetStringValue();
            }

            LogicJSONArray donationArray = jsonObject.GetJSONArray("donators");

            if (donationArray != null)
            {
                for (int i = 0; i < donationArray.Size(); i++)
                {
                    DonationContainer donationContainer = new DonationContainer();
                    donationContainer.Load(donationArray.GetJSONObject(i));
                    this.m_donationContainerList.Add(donationContainer);
                }
            }

            LogicJSONArray unitArray = jsonObject.GetJSONArray("units");

            if (unitArray != null)
            {
                this.m_allianceUnits = new LogicArrayList<LogicUnitSlot>();

                for (int i = 0; i < unitArray.Size(); i++)
                {
                    LogicUnitSlot unitSlot = new LogicUnitSlot(null, -1, 0);
                    unitSlot.ReadFromJSON(unitArray.GetJSONObject(i));
                    this.m_allianceUnits.Add(unitSlot);
                }
            }

            LogicJSONArray requiredUnitArray = jsonObject.GetJSONArray("required_units");

            if (requiredUnitArray != null)
            {
                this.m_requiredAllianceUnits = new LogicArrayList<LogicDataSlot>();
                LogicDataSlot.ReadFromJSON(requiredUnitArray, this.m_requiredAllianceUnits);
            }

            this.m_requiredUnitsMaxLevel = LogicJSONHelper.GetBool(jsonObject, "required_units_max_level");
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("castle_level", new LogicJSONNumber(this.m_castleLevel));
            jsonObject.Put("castle_used", new LogicJSONNumber(this.m_castleUsedCapacity));
            jsonObject.Put("castle_sp_used", new LogicJSONNumber(this.m_castleUsedSpellCapacity));
            jsonObject.Put("castle_siege_used", new LogicJSONNumber(this.m_castleUsedSiegeMachineCapacity));
            jsonObject.Put("castle_total", new LogicJSONNumber(this.m_castleTotalCapacity));
            jsonObject.Put("castle_sp_total", new LogicJSONNumber(this.m_castleTotalSpellCapacity));
            jsonObject.Put("castle_siege_total", new LogicJSONNumber(this.m_castleTotalSiegeMachineCapacity));

            if (this.m_message != null)
            {
                jsonObject.Put("message", new LogicJSONString(this.m_message));
            }

            LogicJSONArray donationArray = new LogicJSONArray();

            for (int i = 0; i < this.m_donationContainerList.Size(); i++)
            {
                donationArray.Add(this.m_donationContainerList[i].Save());
            }

            jsonObject.Put("donators", donationArray);

            if (this.m_allianceUnits != null)
            {
                LogicJSONArray unitArray = new LogicJSONArray();

                for (int i = 0; i < this.m_allianceUnits.Size(); i++)
                {
                    LogicJSONObject obj = new LogicJSONObject();
                    this.m_allianceUnits[i].WriteToJSON(obj);
                    unitArray.Add(obj);
                }

                jsonObject.Put("units", unitArray);
            }

            if (this.m_requiredAllianceUnits != null)
            {
                jsonObject.Put("required_units", LogicDataSlot.WriteToJSON(this.m_requiredAllianceUnits, false));
            }

            jsonObject.Put("required_units_max_level", new LogicJSONBoolean(this.m_requiredUnitsMaxLevel));
        }
    }
}