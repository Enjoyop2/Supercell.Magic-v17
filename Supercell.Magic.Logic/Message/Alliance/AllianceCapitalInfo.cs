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
        private readonly int[] m_value48;

        private int m_value16;
        private int m_value20;
        private int m_value24;

        public AllianceCapitalInfo()
        {
            this.m_districts = new LogicArrayList<AllianceDistrictEntry>();
            this.m_availableCombatItemLevels = new LogicArrayList<LogicDataSlot>();
            this.m_value48 = new int[5];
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

            int districtCount = stream.ReadVInt();

            if (districtCount > LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT).GetItemCount())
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

            this.m_value16 = 0;
            this.m_value20 = 0;
            this.m_value24 = 0;

            LogicData firstDistrictData = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT).GetItemAt(0);

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                AllianceDistrictEntry district = this.m_districts[i];

                if (district.GetValue8() == firstDistrictData)
                {
                    this.m_value16 = district.GetValue16();
                }

                this.m_value20 += district.GetValue24();
                this.m_value24 += district.GetValue28();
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

            encoder.WriteVInt(this.m_districts.Size());

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                encoder.WriteBoolean(this.m_districts[i] != null);
                this.m_districts[i]?.Encode(encoder);
            }
        }

        public void Destruct()
        {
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

            this.m_value16 = 0;
            this.m_value20 = 0;
            this.m_value24 = 0;

            LogicData firstDistrictData = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT).GetItemAt(0);

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                AllianceDistrictEntry district = this.m_districts[i];

                if (district.GetValue8() == firstDistrictData)
                {
                    this.m_value16 = district.GetValue16();
                }

                this.m_value20 += district.GetValue24();
                this.m_value24 += district.GetValue28();
            }

            this.RecalculateArmyInfo();
        }

        /// <summary>Replaces the entry of the same district, or adds a new one.</summary>
        public void UpdateDistrict(AllianceDistrictEntry entry)
        {
            int idx = 0;

            while (idx < this.m_districts.Size() && this.m_districts[idx].GetValue8() != entry.GetValue8())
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

            this.m_value16 = 0;
            this.m_value20 = 0;
            this.m_value24 = 0;

            LogicData firstDistrictData = LogicDataTables.GetTable(LogicDataType.CAPITAL_DISTRICT).GetItemAt(0);

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                AllianceDistrictEntry district = this.m_districts[i];

                if (district.GetValue8() == firstDistrictData)
                {
                    this.m_value16 = district.GetValue16();
                }

                this.m_value20 += district.GetValue24();
                this.m_value24 += district.GetValue28();
            }

            this.RecalculateArmyInfo();
        }

        /// <summary>
        ///     The barracks and factories of all districts give the levels of the troops and spells. v17.360.13 AllianceCapitalInfo::recalculateArmyInfo
        ///     (0x100C144CC): the client also drops the levels that it has just received.
        /// </summary>
        public void RecalculateArmyInfo()
        {
            LogicArrayList<LogicCombatItemData> combatItems = LogicDataTables.GetAllCapitalCombatItems();

            this.m_availableCombatItemLevels.Clear();

            for (int i = 0; i < this.m_value48.Length; i++)
            {
                this.m_value48[i] = 0;
            }

            for (int i = 0; i < this.m_districts.Size(); i++)
            {
                LogicArrayList<LogicDataSlot> buildings = this.m_districts[i].GetValue32();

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

                        this.m_value48[0] += buildingData.GetCombatStorageCapacity(level, 0);
                        this.m_value48[1] += buildingData.GetCombatStorageCapacity(level, 1);
                        this.m_value48[3] += buildingData.GetCombatStorageCapacity(level, 3);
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
                if (this.m_districts[i].GetValue8() == data)
                {
                    return this.m_districts[i];
                }
            }

            return null;
        }

        /// <summary>The level of the Capital Hall.</summary>
        public int GetValue16()
        {
            return this.m_value16;
        }

        /// <summary>The sum of the upgrades of all districts.</summary>
        public int GetValue20()
        {
            return this.m_value20;
        }

        public int GetHousingSpaceForCombatItemType(int combatItemType)
        {
            return this.m_value48[combatItemType];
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
            LogicArrayList<int> prioritized = this.GetDistrict(districtData)?.GetValue40();

            return prioritized != null && prioritized.IndexOf(value) != -1;
        }

        public AllianceCapitalInfo Clone()
        {
            return new AllianceCapitalInfo(this.m_districts);
        }

        public static AllianceCapitalInfo MakeDefaultCapitalInfo(LogicData districtData)
        {
            AllianceDistrictEntry entry = new AllianceDistrictEntry();
            entry.SetValue8(districtData);

            LogicArrayList<AllianceDistrictEntry> districts = new LogicArrayList<AllianceDistrictEntry>(1);
            districts.Add(entry);
            return new AllianceCapitalInfo(districts);
        }
    }
}
