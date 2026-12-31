namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBuilderBaseUnitSlot
    {
        private LogicData m_slot;
        private LogicData m_unit;
        private int m_stage;
        private int m_unitCount;
        private int m_totalUnitCount;

        public LogicData Slot { get => this.m_slot; set => this.m_slot = value; }
        public LogicData Unit { get => this.m_unit; set => this.m_unit = value; }
        public int Stage { get => this.m_stage; set => this.m_stage = value; }
        public int UnitCount { get => this.m_unitCount; set => this.m_unitCount = value; }
        public int TotalUnitCount { get => this.m_totalUnitCount; set => this.m_totalUnitCount = value; }

        // Deployed units enter the checksum but stay out of the avatar stream.
        private readonly LogicArrayList<LogicCharacter> m_units = new LogicArrayList<LogicCharacter>();

        private bool m_temporarySelection;

        public LogicArrayList<LogicCharacter> GetUnits()
        {
            return this.m_units;
        }

        public void AddUnit(LogicCharacter character)
        {
            this.m_units.Add(character);
            this.m_temporarySelection = true;
        }

        public bool RemoveUnit(LogicCharacter character)
        {
            int idx = this.m_units.IndexOf(character);

            if (idx == -1)
            {
                return false;
            }

            this.m_units.Remove(idx);

            return true;
        }

        public bool ContainsUnit(LogicCharacter character)
        {
            return this.m_units.IndexOf(character) != -1;
        }

        public bool ContainsUnitByData(LogicCharacterData data)
        {
            for (int i = 0; i < this.m_units.Size(); i++)
            {
                if (this.m_units[i].GetData() == data)
                {
                    return true;
                }
            }

            return false;
        }

        public LogicCharacter GetHighestHPRecalledUnit()
        {
            LogicCharacter highest = null;
            int highestHitpoints = 0;

            for (int i = 0; i < this.m_units.Size(); i++)
            {
                LogicCharacter character = this.m_units[i];

                if (character.GetRecalled() && !character.IsRedeploying())
                {
                    int hitpoints = character.GetHitpointComponent().GetHitpoints();

                    if (hitpoints > highestHitpoints)
                    {
                        highestHitpoints = hitpoints;
                        highest = character;
                    }
                }
            }

            return highest;
        }

        public bool HasRecalledUnits()
        {
            return this.GetRecalledUnitCount() > 0;
        }

        public int GetRecalledUnitCount()
        {
            bool heroSlot = this.IsHeroSlot();
            int count = 0;

            for (int i = 0; i < this.m_units.Size(); i++)
            {
                LogicCharacter character = this.m_units[i];

                if (character.GetRecalled() && !character.IsRedeploying() && (!heroSlot || character.GetData() == this.Unit))
                {
                    ++count;
                }
            }

            return count;
        }

        public bool IsTemporarySelection()
        {
            return this.m_temporarySelection;
        }

        internal void SetTemporarySelection(bool value)
        {
            this.m_temporarySelection = value;
        }

        public void Decode(ByteStream stream)
        {
            this.Stage = stream.ReadVInt();
            this.UnitCount = stream.ReadVInt();
            this.TotalUnitCount = stream.ReadVInt();
            this.Slot = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BB_UNIT_SLOT);
            this.Unit = ByteStreamHelper.ReadDataReference(stream, this.IsHeroSlot() ? LogicDataType.HERO : LogicDataType.CHARACTER);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.Stage);
            encoder.WriteVInt(this.UnitCount);
            encoder.WriteVInt(this.TotalUnitCount);
            ByteStreamHelper.WriteDataReference(encoder, this.Slot);
            ByteStreamHelper.WriteDataReference(encoder, this.Unit);
        }

        public void GetChecksum(ChecksumHelper checksumHelper)
        {
            checksumHelper.StartObject("LogicBuilderBaseUnitSlot");
            if (this.Unit != null)
                checksumHelper.WriteValue("globalID", this.Unit.GetGlobalID());
            checksumHelper.WriteValue("m_unitCount", this.UnitCount);
            checksumHelper.WriteValue("m_totalUnitCount", this.TotalUnitCount);
            checksumHelper.WriteValue("m_stage", this.Stage);
            checksumHelper.StartArray("units");
            for (int i = 0; i < this.m_units.Size(); i++)
                checksumHelper.WriteValue("gid", this.m_units[i].GetGlobalID());
            checksumHelper.EndArray();
            checksumHelper.EndObject();
        }

        internal void Load(LogicJSONObject json)
        {
            this.Slot = LogicJSONHelper.GetDataFromObject(json, "slot", LogicDataType.BB_UNIT_SLOT, null);
            this.Stage = LogicJSONHelper.GetInt(json, "stage", 0);
            this.UnitCount = LogicJSONHelper.GetInt(json, "count", 0);
            this.TotalUnitCount = LogicJSONHelper.GetInt(json, "total", 0);
            this.Unit = LogicJSONHelper.GetDataFromObject(json, "unit", this.IsHeroSlot() ? LogicDataType.HERO : LogicDataType.CHARACTER, null);
        }

        internal void Save(LogicJSONObject json)
        {
            if (this.Slot != null)
            {
                LogicJSONHelper.PutDataToObjectAsInt(json, "slot", this.Slot);
            }

            LogicJSONHelper.SetInt(json, "stage", this.Stage);
            LogicJSONHelper.SetInt(json, "count", this.UnitCount);
            LogicJSONHelper.SetInt(json, "total", this.TotalUnitCount);
            LogicJSONHelper.PutDataToObjectAsInt(json, "unit", this.Unit);
        }

        public bool IsHeroSlot()
        {
            return this.Slot?.GetBooleanValue("Hero", 0) == true;
        }
    }
}
