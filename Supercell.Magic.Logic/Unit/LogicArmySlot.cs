namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicArmySlot: one unit of an army loadout.</summary>
    public abstract class LogicArmySlot
    {
        private LogicCombatItemData m_combatItemData;

        public abstract int GetSlotType();

        public abstract int GetCount();

        public abstract bool TrySetCount(int count);

        public abstract LogicArmySlot Clone();

        public LogicCombatItemData GetCombatItemData()
        {
            return this.m_combatItemData;
        }

        protected void SetCombatItemData(LogicCombatItemData data)
        {
            this.m_combatItemData = data;
        }

        public virtual bool TrySetCombatItemData(LogicCombatItemData data)
        {
            if (!LogicArmySlotType.IsCombatItemAllowed(this.GetSlotType(), data))
            {
                return false;
            }

            this.m_combatItemData = data;
            return true;
        }

        public virtual bool TrySetLevel(int level)
        {
            return true;
        }

        public override int GetHashCode()
        {
            return this.m_combatItemData != null ? this.GetCount() + 97 * this.GetSlotType() + 13 * this.m_combatItemData.GetGlobalID() : 0;
        }

        public virtual void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_combatItemData);
        }

        public virtual void Decode(ByteStream stream)
        {
            this.m_combatItemData = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
        }

        public virtual void Load(LogicJSONObject jsonObject)
        {
            LogicCombatItemData data = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "id", 0)) as LogicCombatItemData;

            if (LogicArmySlotType.IsCombatItemAllowed(this.GetSlotType(), data))
            {
                this.m_combatItemData = data;
            }
        }

        public virtual LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "id", this.m_combatItemData);
            return jsonObject;
        }

        /// <summary>Null when the unit, its number or its level does not fit.</summary>
        public static LogicArmySlot TryCreate(int type, LogicCombatItemData data, int count, int level)
        {
            LogicArmySlot slot = LogicArmySlot.Create(type);
            return slot.TrySetCombatItemData(data) && slot.TrySetCount(count) && slot.TrySetLevel(level) ? slot : null;
        }

        /// <summary>Null when the unit does not fit. Only a hero slot may be empty.</summary>
        public static LogicArmySlot TryCreateFromJSON(int type, LogicJSONObject jsonObject)
        {
            LogicArmySlot slot = LogicArmySlot.Create(type);
            slot.Load(jsonObject);
            return type == LogicArmySlotType.HERO || slot.m_combatItemData != null ? slot : null;
        }

        public static LogicArmySlot Create(int type)
        {
            switch (type)
            {
                case LogicArmySlotType.TROOP:
                    return new LogicTroopArmySlot();
                case LogicArmySlotType.SPELL:
                    return new LogicSpellArmySlot();
                case LogicArmySlotType.SIEGE:
                    return new LogicSiegeArmySlot();
                case LogicArmySlotType.CLAN_CASTLE:
                    return new LogicClanCastleArmySlot();
                default:
                    return new LogicHeroArmySlot();
            }
        }
    }
}
