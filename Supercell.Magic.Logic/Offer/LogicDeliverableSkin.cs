namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicDeliverableSkin: a skin for a hero.</summary>
    public class LogicDeliverableSkin : LogicDeliverable
    {
        private LogicSkinData m_skinData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_skinData = (LogicSkinData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_skinData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "skin", this.m_skinData);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_skinData = (LogicSkinData) LogicJSONHelper.GetLogicData(jsonObject, "skin");
        }

        public override int GetDeliverableType()
        {
            return 9;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeSkin(level, this.m_skinData);
            }

            level.AddSkin(this.m_skinData);
            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.IsAvailable(level, 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return !level.HasSkin(this.m_skinData);
        }

        public override bool IsRevokable()
        {
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_skinData;
        }

        public LogicSkinData GetSkinData()
        {
            return this.m_skinData;
        }

        public void SetSkinData(LogicSkinData data)
        {
            this.m_skinData = data;
        }
    }
}
