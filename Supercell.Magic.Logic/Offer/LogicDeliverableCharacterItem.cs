namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicDeliverableCharacterItem: a piece of hero equipment.</summary>
    public class LogicDeliverableCharacterItem : LogicDeliverable
    {
        private LogicCharacterItemData m_characterItemData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_characterItemData = (LogicCharacterItemData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_characterItemData);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            LogicJSONHelper.SetLogicData(jsonObject, "characterItem", this.m_characterItemData);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_characterItemData = (LogicCharacterItemData) LogicJSONHelper.GetLogicData(jsonObject, "characterItem");
        }

        public override int GetDeliverableType()
        {
            return 15;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeCharacterItem(level, this.m_characterItemData);
            }

            return level.GetHomeOwnerAvatar().CommodityCountChangeHelper(0, this.m_characterItemData, 1) > 0;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.IsAvailable(level, 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return this.m_characterItemData.IsClaimable() && !level.GetPlayerAvatar().IsCharacterItemClaimed(this.m_characterItemData);
        }

        public override LogicData GetData()
        {
            return this.m_characterItemData;
        }

        public LogicCharacterItemData GetCharacterItemData()
        {
            return this.m_characterItemData;
        }

        public void SetCharacterItemData(LogicCharacterItemData data)
        {
            this.m_characterItemData = data;
        }
    }
}
