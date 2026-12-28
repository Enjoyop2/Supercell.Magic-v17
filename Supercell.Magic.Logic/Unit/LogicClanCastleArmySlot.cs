namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicClanCastleArmySlot: donated units, which have a level of their own.</summary>
    public class LogicClanCastleArmySlot : LogicArmySlot
    {
        private int m_count;
        private int m_level;

        public LogicClanCastleArmySlot()
        {
            // LogicClanCastleArmySlot.
        }

        /// <summary>Takes any unit, also one that nobody can donate.</summary>
        public LogicClanCastleArmySlot(LogicCombatItemData data, int count, int level)
        {
            this.SetCombatItemData(data);
            this.m_count = count;
            this.m_level = level;
        }

        public override int GetSlotType()
        {
            return LogicArmySlotType.CLAN_CASTLE;
        }

        public override int GetCount()
        {
            return this.m_count;
        }

        public override bool TrySetCount(int count)
        {
            if (count < 0)
            {
                return false;
            }

            this.m_count = count;
            return true;
        }

        public int GetLevel()
        {
            return this.m_level;
        }

        public override bool TrySetLevel(int level)
        {
            this.m_level = level;
            return true;
        }

        public override LogicArmySlot Clone()
        {
            return new LogicClanCastleArmySlot(this.GetCombatItemData(), this.m_count, this.m_level);
        }

        public override int GetHashCode()
        {
            uint hash = (uint) base.GetHashCode();

            hash ^= (uint) this.m_count + (hash << 6) + (hash >> 2) - 1640531527;
            hash ^= (hash << 6) + 2 * (uint) this.m_level + (hash >> 2) - 1640531527;

            return (int) hash;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_level);
            encoder.WriteVInt(this.m_count);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_level = stream.ReadVInt();
            this.m_count = stream.ReadVInt();
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_count = LogicJSONHelper.GetInt(jsonObject, "m_count", 0);
            this.m_level = LogicJSONHelper.GetInt(jsonObject, "m_level", 0);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("m_count", new LogicJSONNumber(this.m_count));
            jsonObject.Put("m_level", new LogicJSONNumber(this.m_level));
            return jsonObject;
        }
    }
}
