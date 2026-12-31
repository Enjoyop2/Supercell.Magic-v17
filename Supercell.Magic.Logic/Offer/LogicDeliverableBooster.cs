namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public class LogicDeliverableBooster : LogicDeliverable
    {
        private LogicBoosterData m_boosterData;
        private int m_boosterAmount;
        private int m_source;

        private int m_chronosEventId = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_chronosEventId = stream.ReadVInt();
            this.m_boosterData = (LogicBoosterData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BOOSTER);
            this.m_boosterAmount = stream.ReadVInt();
            this.m_source = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_chronosEventId);
            ByteStreamHelper.WriteDataReference(encoder, this.m_boosterData);
            encoder.WriteVInt(this.m_boosterAmount);
            encoder.WriteVInt(this.m_source);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            LogicJSONHelper.SetLogicData(jsonObject, "magicItem", this.m_boosterData);
            jsonObject.Put("magicItemAmount", new LogicJSONNumber(this.m_boosterAmount));
            jsonObject.Put("source", new LogicJSONNumber(this.m_source));
            jsonObject.Put("chronosEventId", new LogicJSONNumber(this.m_chronosEventId));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);

            this.m_boosterData = (LogicBoosterData) LogicJSONHelper.GetLogicData(jsonObject, "magicItem");
            this.m_boosterAmount = LogicJSONHelper.GetInt(jsonObject, "magicItemAmount");
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "source", 0);
            this.m_chronosEventId = LogicJSONHelper.GetInt(jsonObject, "chronosEventId", -1);
        }

        public override int GetDeliverableType()
        {
            return 8;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                LogicRevokeHelper.RevokeBooster(level, this.m_boosterData, this.m_boosterAmount);
                return true;
            }

            LogicAvatar playerAvatar = level.GetPlayerAvatar();
            int count = playerAvatar.GetBoosterCount(this.m_boosterData) + this.m_boosterAmount;

            playerAvatar.SetBoosterCount(this.m_boosterData, count);
            level.GetHomeOwnerAvatar().GetChangeListener().CommodityCountChanged(0, this.m_boosterData, count);

            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return !checkLimits || level.GetPlayerAvatar().GetBoosterCount(this.m_boosterData) + this.m_boosterAmount <= this.m_boosterData.GetMaxItems();
        }

        public override bool IsRevokable()
        {
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_boosterData;
        }

        public LogicBoosterData GetBoosterData()
        {
            return this.m_boosterData;
        }

        public void SetBoosterData(LogicBoosterData data)
        {
            this.m_boosterData = data;
        }

        public int GetBoosterAmount()
        {
            return this.m_boosterAmount;
        }

        public void SetBoosterAmount(int value)
        {
            this.m_boosterAmount = value;
        }

        public int GetSource()
        {
            return this.m_source;
        }

        public void SetSource(int value)
        {
            this.m_source = value;
        }
    }
}
