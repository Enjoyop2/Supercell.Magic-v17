namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicDeliverableVillagerApprentice: a helper of the village that the player does not have yet.</summary>
    public class LogicDeliverableVillagerApprentice : LogicDeliverable
    {
        private LogicVillagerApprenticeData m_villagerApprenticeData;
        private int m_villagerLevel;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_villagerLevel = stream.ReadVInt();
            this.m_villagerApprenticeData = (LogicVillagerApprenticeData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGER_APPRENTICE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_villagerLevel);
            ByteStreamHelper.WriteDataReference(encoder, this.m_villagerApprenticeData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONHelper.SetLogicData(jsonObject, "villagerApprentice", this.m_villagerApprenticeData);
            jsonObject.Put("villagerLevel", new LogicJSONNumber(this.m_villagerLevel));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_villagerApprenticeData = (LogicVillagerApprenticeData) LogicJSONHelper.GetLogicData(jsonObject, "villagerApprentice");
            this.m_villagerLevel = LogicMath.Clamp(LogicJSONHelper.GetInt(jsonObject, "villagerLevel", 0), 0, this.m_villagerApprenticeData.GetLevelCount() - 1);
        }

        public override int GetDeliverableType()
        {
            return 17;
        }

        public override bool Deliver(LogicLevel level)
        {
            LogicVillagerApprenticeManager apprenticeManager = level.GetVillagerApprenticeManager();
            LogicVillagerApprentice apprentice = apprenticeManager.GetApprentice(this.m_villagerApprenticeData.GetApprenticeType());

            apprentice.SetLevel(this.m_villagerLevel);
            apprentice.SetState(apprenticeManager.IsOnCooldown() ? LogicVillagerApprentice.STATE_COOLDOWN : LogicVillagerApprentice.STATE_READY);

            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.IsAvailable(level, 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            LogicVillagerApprentice apprentice = level.GetVillagerApprenticeManager().GetApprentice(this.m_villagerApprenticeData.GetApprenticeType());
            return apprentice != null && apprentice.GetLevel() < 0 && apprentice.GetState() == LogicVillagerApprentice.STATE_LOCKED;
        }

        public override LogicData GetData()
        {
            return this.m_villagerApprenticeData;
        }

        public LogicVillagerApprenticeData GetVillagerApprenticeData()
        {
            return this.m_villagerApprenticeData;
        }

        public int GetVillagerLevel()
        {
            return this.m_villagerLevel;
        }
    }
}
