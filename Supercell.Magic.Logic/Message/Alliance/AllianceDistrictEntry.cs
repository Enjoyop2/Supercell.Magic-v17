namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class AllianceDistrictEntry
    {
        private LogicData m_district;
        private int m_districtHallLevel;
        private int m_value20;
        private int m_numCapitalUpgrades;
        private int m_totalCapitalLoot;
        private LogicArrayList<LogicDataSlot> m_buildings;
        private LogicArrayList<int> m_prioritizedUpgrades;

        public void SetDistrictHallLevel(int value) => this.m_districtHallLevel = value;

        public void SetBuildings(LogicArrayList<LogicDataSlot> value) => this.m_buildings = value;

        public void SetPrioritizedUpgrades(LogicArrayList<int> value) => this.m_prioritizedUpgrades = value;

        public void Decode(ByteStream stream)
        {
            this.m_totalCapitalLoot = stream.ReadVInt();
            this.m_numCapitalUpgrades = stream.ReadVInt();
            this.m_buildings = null;
            this.m_prioritizedUpgrades = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > 100)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__6");
                }

                this.m_buildings = new LogicArrayList<LogicDataSlot>();

                for (int i = 0; i < count; i++)
                {
                    LogicDataSlot slot = null;

                    if (stream.ReadBoolean())
                    {
                        slot = new LogicDataSlot(null, 0);
                        slot.Decode(stream);
                    }

                    this.m_buildings.Add(slot);
                }
            }

            this.m_value20 = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > 3)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__13");
                }

                this.m_prioritizedUpgrades = new LogicArrayList<int>();

                for (int i = 0; i < count; i++)
                {
                    this.m_prioritizedUpgrades.Add(stream.ReadVInt());
                }
            }

            this.m_district = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_districtHallLevel = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_totalCapitalLoot);
            encoder.WriteVInt(this.m_numCapitalUpgrades);
            if (this.m_buildings != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteVInt(this.m_buildings.Size());

                for (int i = 0; i < this.m_buildings.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_buildings[i] != null);
                    this.m_buildings[i]?.Encode(encoder);
                }
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_value20);

            if (this.m_prioritizedUpgrades != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteVInt(this.m_prioritizedUpgrades.Size());

                for (int i = 0; i < this.m_prioritizedUpgrades.Size(); i++)
                {
                    encoder.WriteVInt(this.m_prioritizedUpgrades[i]);
                }
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            ByteStreamHelper.WriteDataReference(encoder, this.m_district);
            encoder.WriteVInt(this.m_districtHallLevel);
        }

        public void Destruct()
        {
            this.m_buildings = null;
            this.m_prioritizedUpgrades = null;
        }

        public AllianceDistrictEntry Clone()
        {
            ByteStream stream = new ByteStream(256);
            this.Encode(stream);
            stream.ResetOffset();

            AllianceDistrictEntry clone = new AllianceDistrictEntry();
            clone.Decode(stream);
            return clone;
        }

        public LogicData GetDistrict()
        {
            return this.m_district;
        }

        public void SetDistrict(LogicData value)
        {
            this.m_district = value;
        }

        public int GetDistrictHallLevel()
        {
            return this.m_districtHallLevel;
        }

        public int GetTotalCapitalLoot()
        {
            return this.m_totalCapitalLoot;
        }

        public void SetTotalCapitalLoot(int value)
        {
            this.m_totalCapitalLoot = value;
        }

        public int GetNumCapitalUpgrades()
        {
            return this.m_numCapitalUpgrades;
        }

        public void SetNumCapitalUpgrades(int value)
        {
            this.m_numCapitalUpgrades = value;
        }

        public LogicArrayList<LogicDataSlot> GetBuildings()
        {
            return this.m_buildings;
        }

        public LogicArrayList<int> GetPrioritizedUpgrades()
        {
            return this.m_prioritizedUpgrades;
        }
    }
}
