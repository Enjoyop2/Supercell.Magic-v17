namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class DonationContainer
    {
        private LogicLong m_avatarId;
        private LogicArrayList<LogicCombatItemData> m_donationData;
        private LogicArrayList<int> m_donationLevel;

        public DonationContainer()
        {
            this.m_avatarId = new LogicLong();
            this.m_donationData = new LogicArrayList<LogicCombatItemData>();
            this.m_donationLevel = new LogicArrayList<int>();
        }

        public DonationContainer(LogicLong avatarId)
        {
            this.m_avatarId = avatarId;
            this.m_donationData = new LogicArrayList<LogicCombatItemData>();
            this.m_donationLevel = new LogicArrayList<int>();
        }

        public void Destruct()
        {
            this.m_avatarId = null;
            this.m_donationData = null;
            this.m_donationLevel = null;
        }

        public void Decode(ByteStream stream)
        {
            this.m_avatarId = stream.ReadLong();
            this.m_donationData.Clear();
            this.m_donationLevel.Clear();

            for (int i = 0, size = stream.ReadInt(); i < size; i++)
            {
                LogicCombatItemData data = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
                int persistedLevel = stream.ReadInt();

                if (data != null)
                {
                    this.m_donationData.Add(data);
                    this.m_donationLevel.Add(data.PersistedLevelToUnitLevel(persistedLevel));
                }
                else
                {
                    Debugger.Error("DonationContainer::decode() character data is nullptr");
                }
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_avatarId);
            encoder.WriteInt(this.m_donationData.Size());

            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                ByteStreamHelper.WriteDataReference(encoder, this.m_donationData[i]);
                encoder.WriteInt(this.m_donationData[i].UnitLevelToPersistedLevel(this.m_donationLevel[i]));
            }
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public bool CanAddUnit(LogicCombatItemData data, int allianceLevel)
        {
            int combatItemType = data.GetProductionQueueType();
            return this.GetDonationTypeCount(combatItemType) < LogicDonationHelper.GetMaxDonationCount(allianceLevel, combatItemType);
        }

        public int GetDonationTypeCount(int combatItemType)
        {
            int count = 0;

            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                if (this.m_donationData[i].GetProductionQueueType() == combatItemType)
                {
                    count += 1;
                }
            }

            return count;
        }

        public bool IsDonationLimitReached(int allianceLevel, bool includeSpells, bool includeSiegeMachines)
        {
            if (this.GetDonationTypeCount(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) <
                LogicDonationHelper.GetMaxDonationCount(allianceLevel, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER))
            {
                return false;
            }

            bool spellLimitReached = this.GetDonationTypeCount(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) >=
                                     LogicDonationHelper.GetMaxDonationCount(allianceLevel, LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
            bool siegeMachineLimitReached = this.GetDonationTypeCount(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) >=
                                            LogicDonationHelper.GetMaxDonationCount(allianceLevel, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);

            return (!includeSpells || spellLimitReached) && (!includeSiegeMachines || siegeMachineLimitReached);
        }

        public void AddUnit(LogicCombatItemData data, int upgLevel)
        {
            if (data != null)
            {
                if (upgLevel < 0)
                {
                    int idx = this.m_donationData.IndexOf(data);

                    if (idx != -1)
                    {
                        upgLevel = this.m_donationLevel[idx];
                    }
                }

                this.m_donationData.Add(data);
                this.m_donationLevel.Add(upgLevel);
            }
        }

        public int GetUnitLevel(LogicCombatItemData data)
        {
            int upgLevel = -1;
            int idx = this.m_donationData.IndexOf(data);

            if (idx != -1)
            {
                upgLevel = this.m_donationLevel[idx];
            }

            return upgLevel;
        }

        public bool DiscardUnit(LogicCombatItemData data, int upgLevel)
        {
            bool discarded = false;

            if (data != null)
            {
                for (int i = this.m_donationData.Size() - 1; i >= 0; i--)
                {
                    if (this.m_donationData[i].GetGlobalID() == data.GetGlobalID() && this.m_donationLevel[i] == upgLevel)
                    {
                        this.m_donationData.Remove(i);
                        this.m_donationLevel.Remove(i);

                        discarded = true;
                    }
                }
            }

            return discarded;
        }

        public void RemoveUnit(LogicCombatItemData data)
        {
            if (data != null)
            {
                for (int i = this.m_donationData.Size() - 1; i >= 0; i--)
                {
                    if (this.m_donationData[i].GetGlobalID() == data.GetGlobalID())
                    {
                        this.m_donationData.Remove(i);
                        this.m_donationLevel.Remove(i);

                        break;
                    }
                }
            }
        }

        public void SetUnitLevel(LogicCombatItemData data, int level)
        {
            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                if (this.m_donationData[i] == data)
                {
                    this.m_donationLevel[i] = level;
                }
            }
        }

        public int GetDonationCount()
        {
            return this.m_donationData.Size();
        }

        public int GetDonationCount(LogicCombatItemData data)
        {
            int count = 0;

            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                if (this.m_donationData[i] == data)
                {
                    ++count;
                }
            }

            return count;
        }

        public int GetDonationCapacity(int combatItemType)
        {
            int capacity = 0;

            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                if (this.m_donationData[i].GetProductionQueueType() == combatItemType)
                {
                    capacity += this.m_donationData[i].GetHousingSpace();
                }
            }

            return capacity;
        }

        public int GetDonationCapacity(LogicCombatItemData data, bool maxLevel, int allianceCastleLevel)
        {
            int capacity = 0;

            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                if (LogicDonationHelper.IsMatchingDonation(data.GetGlobalID(), this.m_donationData[i], this.m_donationLevel[i], maxLevel, 1, allianceCastleLevel))
                {
                    capacity += data.GetHousingSpace();
                }
            }

            return capacity;
        }

        public int GetXPReward()
        {
            int count = 0;

            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                if (this.m_donationData[i].GetDataType() == LogicDataType.CHARACTER)
                {
                    count += ((LogicCharacterData) this.m_donationData[i]).GetDonateXP();
                }
                else
                {
                    count += LogicDataTables.GetGlobals().GetDarkSpellDonationXP() * this.m_donationData[i].GetHousingSpace();
                }
            }

            return count;
        }

        public LogicCombatItemData GetUnitByIndex(int idx)
        {
            return this.m_donationData[idx];
        }

        public int GetUnitLevelByIndex(int idx)
        {
            return this.m_donationLevel[idx];
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("avatar_id_high", new LogicJSONNumber(this.m_avatarId.GetHigherInt()));
            jsonObject.Put("avatar_id_low", new LogicJSONNumber(this.m_avatarId.GetLowerInt()));

            LogicJSONArray donationArray = new LogicJSONArray(this.m_donationData.Size());

            for (int i = 0; i < this.m_donationData.Size(); i++)
            {
                LogicJSONArray array = new LogicJSONArray();

                array.Add(new LogicJSONNumber(this.m_donationData[i].GetGlobalID()));
                array.Add(new LogicJSONNumber(this.m_donationLevel[i]));

                donationArray.Add(array);
            }

            jsonObject.Put("donations", donationArray);

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONNumber avatarIdHighObject = jsonObject.GetJSONNumber("avatar_id_high");
            LogicJSONNumber avatarIdLowObject = jsonObject.GetJSONNumber("avatar_id_low");

            if (avatarIdHighObject != null && avatarIdLowObject != null)
            {
                this.m_avatarId = new LogicLong(avatarIdHighObject.GetIntValue(), avatarIdLowObject.GetIntValue());
            }

            LogicJSONArray donationArray = jsonObject.GetJSONArray("donations");

            if (donationArray != null)
            {
                for (int i = 0; i < donationArray.Size(); i++)
                {
                    LogicJSONArray array = donationArray.GetJSONArray(i);

                    if (array != null && array.Size() == 2)
                    {
                        LogicData data = LogicDataTables.GetDataById(array.GetJSONNumber(0).GetIntValue());

                        if (data != null)
                        {
                            this.m_donationData.Add((LogicCombatItemData) data);
                            this.m_donationLevel.Add(array.GetJSONNumber(1).GetIntValue());
                        }
                    }
                }
            }
        }
    }
}