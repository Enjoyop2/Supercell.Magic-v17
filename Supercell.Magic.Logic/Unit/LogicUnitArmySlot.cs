namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public abstract class LogicUnitArmySlot : LogicArmySlot
    {
        private int m_count;

        protected LogicUnitArmySlot()
        {
            // LogicUnitArmySlot.
        }

        protected LogicUnitArmySlot(LogicCombatItemData data, int count)
        {
            this.SetCombatItemData(data);
            this.m_count = count;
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

        public override LogicArmySlot Clone()
        {
            LogicUnitArmySlot slot = (LogicUnitArmySlot) LogicArmySlot.Create(this.GetSlotType());

            slot.SetCombatItemData(this.GetCombatItemData());
            slot.m_count = this.m_count;

            return slot;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_count);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_count = stream.ReadVInt();
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_count = LogicJSONHelper.GetInt(jsonObject, "m_count", 0);
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();
            jsonObject.Put("m_count", new LogicJSONNumber(this.m_count));
            return jsonObject;
        }
    }
}
