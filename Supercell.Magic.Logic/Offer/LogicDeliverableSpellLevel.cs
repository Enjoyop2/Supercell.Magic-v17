namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeliverableSpellLevel : LogicDeliverable
    {
        private LogicSpellData m_spell;
        private int m_level;

        public override int GetDeliverableType() => 27;
        public override LogicData GetData() => this.m_spell;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_level = stream.ReadVInt();
            this.m_spell = (LogicSpellData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SPELL);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_level);
            ByteStreamHelper.WriteDataReference(encoder, this.m_spell);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.m_spell = LogicJSONHelper.GetLogicData(jsonObject, "spell", null) as LogicSpellData;
            int level = LogicJSONHelper.GetInt(jsonObject, "level", 0);
            this.m_level = System.Math.Max(0, System.Math.Min(level, (this.m_spell?.GetUpgradeLevelCount() ?? 1) - 1));
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "spell", this.m_spell);
            jsonObject.Put("level", new LogicJSONNumber(this.m_level));
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return LogicDeliverableTroopLevel.CanUpgrade(this.m_spell, this.m_level, level.GetPlayerAvatar())
                   && level.GetCalendar()?.IsProductionEnabled(this.m_spell) != false
                   && LogicDeliverableTroopLevel.GetEffectiveLevel(level, this.m_spell) < this.m_level;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits) => this.IsAvailable(level, 0);

        public override bool Deliver(LogicLevel level)
        {
            return !this.IsRevoke() && this.IsAvailable(level, 0)
                   && LogicDeliverableTroopLevel.FinishResearch(level, this.m_spell)
                   && LogicDeliverableTroopLevel.Upgrade(level, this.m_spell, this.m_level);
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            return this.m_spell == null ? new LogicDeliverableBundle()
                : LogicDeliverableTroopLevel.GetUpgradeCosts(level, this.m_spell, LogicDeliverableTroopLevel.GetEffectiveLevel(level, this.m_spell), this.m_level);
        }
    }
}
