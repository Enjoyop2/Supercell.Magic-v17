namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class AllianceCapitalInfo
    {
        private readonly LogicArrayList<AllianceDistrictEntry> m_districts;
        private readonly LogicArrayList<LogicDataSlot> m_availableCombatItemLevels;
        private readonly int[] m_combatStorageCapacity;

        private int m_capitalHallLevel;
        private int m_numCapitalUpgrades;
        private int m_totalCapitalLoot;
        private long m_value72;

        public AllianceCapitalInfo()
        {
            this.m_districts = new LogicArrayList<AllianceDistrictEntry>();
            this.m_availableCombatItemLevels = new LogicArrayList<LogicDataSlot>();
            this.m_combatStorageCapacity = new int[5];
        }

        public AllianceCapitalInfo(LogicArrayList<AllianceDistrictEntry> districts) : this()
        {
            this.SetDistricts(districts);
        }

        public void Decode(ByteStream stream)
        {
            this.m_availableCombatItemLevels.Clear();
            this.m_districts.Clear();

            int itemCount = stream.ReadVInt();

            if (itemCount > 1024)
            {
                Debugger.Error("Too many items in array decode, var:m_availableCombatItemLevels");
            }

            for (int i = 0; i < itemCount; i++)
            {
                LogicDataSlot slot = null;

                if (stream.ReadBoolean())
                {
                    slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                }

                this.m_availableCombatItemLevels.Add(slot);
            }

            this.m_value72 = stream.ReadVLong();
            int districtCount = stream.ReadVInt();

            var districtTable = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT);
            if (districtTable != null && districtCount > districtTable.GetItemCount())
            {
                Debugger.Error("Too many items in array decode, var:m_districts");
            }

            for (int i = 0; i < districtCount; i++)
            {
                AllianceDistrictEntry entry = null;

                if (stream.ReadBoolean())
                {
                    entry = new AllianceDistrictEntry();
                    entry.Decode(stream);
                }

                this.m_districts.Add(entry);
            }

            this.m_capitalHallLevel = 0;
            this.m_numCapitalUpgrades = 0;
            this.m_totalCapitalLoot = 0;

            LogicData firstDistrictData = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT)?.GetItemAt(0);

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                AllianceDistrictEntry district = this.m_districts[i];

                if (district.GetDistrict() == firstDistrictData)
                {
                    this.m_capitalHallLevel = district.GetDistrictHallLevel();
                }

                this.m_numCapitalUpgrades += district.GetNumCapitalUpgrades();
                this.m_totalCapitalLoot += district.GetTotalCapitalLoot();
            }

            this.RecalculateArmyInfo();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_availableCombatItemLevels.Size());

            for (int i = 0; i < this.m_availableCombatItemLevels.Size(); i++)
            {
                encoder.WriteBoolean(this.m_availableCombatItemLevels[i] != null);
                this.m_availableCombatItemLevels[i]?.Encode(encoder);
            }

            encoder.WriteVLong(this.m_value72);
            encoder.WriteVInt(this.m_districts.Size());

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                encoder.WriteBoolean(this.m_districts[i] != null);
                this.m_districts[i]?.Encode(encoder);
            }
        }

        public long GetValue72() => this.m_value72;

        public void SetValue72(long value) => this.m_value72 = value;

        public void Destruct()
        {
            this.m_value72 = 0;
            this.m_districts.Clear();
            this.m_availableCombatItemLevels.Clear();
        }

        public void SetDistricts(LogicArrayList<AllianceDistrictEntry> districts)
        {
            this.m_districts.Clear();

            for (int i = 0; i < districts.Size(); i++)
            {
                this.m_districts.Add(districts[i].Clone());
            }

            this.m_capitalHallLevel = 0;
            this.m_numCapitalUpgrades = 0;
            this.m_totalCapitalLoot = 0;

            LogicData firstDistrictData = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT)?.GetItemAt(0);

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                AllianceDistrictEntry district = this.m_districts[i];

                if (district.GetDistrict() == firstDistrictData)
                {
                    this.m_capitalHallLevel = district.GetDistrictHallLevel();
                }

                this.m_numCapitalUpgrades += district.GetNumCapitalUpgrades();
                this.m_totalCapitalLoot += district.GetTotalCapitalLoot();
            }

            this.RecalculateArmyInfo();
        }

        public void UpdateDistrict(AllianceDistrictEntry entry)
        {
            int idx = 0;

            while (idx < this.m_districts.Size() && this.m_districts[idx].GetDistrict() != entry.GetDistrict())
            {
                ++idx;
            }

            if (idx < this.m_districts.Size())
            {
                this.m_districts[idx] = entry;
            }
            else
            {
                this.m_districts.Add(entry);
            }

            this.m_capitalHallLevel = 0;
            this.m_numCapitalUpgrades = 0;
            this.m_totalCapitalLoot = 0;

            LogicData firstDistrictData = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT)?.GetItemAt(0);

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                AllianceDistrictEntry district = this.m_districts[i];

                if (district.GetDistrict() == firstDistrictData)
                {
                    this.m_capitalHallLevel = district.GetDistrictHallLevel();
                }

                this.m_numCapitalUpgrades += district.GetNumCapitalUpgrades();
                this.m_totalCapitalLoot += district.GetTotalCapitalLoot();
            }

            this.RecalculateArmyInfo();
        }

        public void RecalculateArmyInfo()
        {
            LogicArrayList<LogicCombatItemData> combatItems = LogicDataTables.GetAllCapitalCombatItems();

            this.m_availableCombatItemLevels.Clear();

            for (int i = 0; i < this.m_combatStorageCapacity.Length; i++)
            {
                this.m_combatStorageCapacity[i] = 0;
            }

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                LogicArrayList<LogicDataSlot> buildings = this.m_districts[i].GetBuildings();

                for (int j = 0; buildings != null && j < buildings.Size(); j++)
                {
                    if (buildings[j]?.GetData() is LogicBuildingData buildingData)
                    {
                        int level = buildings[j].GetCount();

                        for (int k = 0; k < combatItems.Size(); k++)
                        {
                            if (combatItems[k].IsProductionEnabled() && combatItems[k].GetProductionHouseData() == buildingData)
                            {
                                LogicDataSlot.SetCount(this.m_availableCombatItemLevels, combatItems[k], level);
                            }
                        }

                        this.m_combatStorageCapacity[0] += buildingData.GetCombatStorageCapacity(level, 0);
                        this.m_combatStorageCapacity[1] += buildingData.GetCombatStorageCapacity(level, 1);
                        this.m_combatStorageCapacity[3] += buildingData.GetCombatStorageCapacity(level, 3);
                    }
                }
            }
        }

        public LogicArrayList<AllianceDistrictEntry> GetDistricts()
        {
            return this.m_districts;
        }

        public AllianceDistrictEntry GetDistrict(LogicData data)
        {
            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                if (this.m_districts[i].GetDistrict() == data)
                {
                    return this.m_districts[i];
                }
            }

            return null;
        }

        public int GetCapitalHallLevel()
        {
            return this.m_capitalHallLevel;
        }

        public int GetNumCapitalUpgrades()
        {
            return this.m_numCapitalUpgrades;
        }

        public int GetHousingSpaceForCombatItemType(int combatItemType)
        {
            return this.m_combatStorageCapacity[combatItemType];
        }

        public int GetCombatItemLevel(LogicData data)
        {
            for (int i = 0; i < this.m_availableCombatItemLevels.Size(); i++)
            {
                if (this.m_availableCombatItemLevels[i].GetData() == data)
                {
                    return this.m_availableCombatItemLevels[i].GetCount();
                }
            }

            return -1;
        }

        public bool IsUpgradePrioritized(LogicData districtData, int value)
        {
            LogicArrayList<int> prioritized = this.GetDistrict(districtData)?.GetPrioritizedUpgrades();

            return prioritized != null && prioritized.IndexOf(value) != -1;
        }

        public AllianceCapitalInfo Clone()
        {
            return new AllianceCapitalInfo(this.m_districts) { m_value72 = this.m_value72 };
        }

        public static AllianceCapitalInfo MakeDefaultCapitalInfo(LogicData districtData)
        {
            AllianceDistrictEntry entry = new AllianceDistrictEntry();
            entry.SetDistrict(districtData);

            LogicArrayList<AllianceDistrictEntry> districts = new LogicArrayList<AllianceDistrictEntry>(1);
            districts.Add(entry);
            return new AllianceCapitalInfo(districts);
        }
    }
}
