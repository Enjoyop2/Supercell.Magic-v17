namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public class LogicDeliverableClanGift : LogicDeliverableBundle
    {
        private int m_giftLimit;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_giftLimit = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_giftLimit);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            jsonObject.Put("giftLimit", new LogicJSONNumber(this.m_giftLimit));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_giftLimit = LogicJSONHelper.GetInt(jsonObject, "giftLimit");
        }

        public override int GetDeliverableType()
        {
            return 6;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (!this.IsRevoke())
            {
                level.GetHomeOwnerAvatar().GetChangeListener().DeliverableAllianceGift(this);
            }

            return true;
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return level.GetHomeOwnerAvatar().IsInAlliance();
        }

        public override LogicDeliverable Clone()
        {
            LogicDeliverableClanGift clanGift = (LogicDeliverableClanGift) base.Clone();
            clanGift.m_giftLimit = this.m_giftLimit;
            return clanGift;
        }

        public override LogicDeliverable CloneFinal(LogicClientAvatar avatar)
        {
            LogicDeliverableClanGift clanGift = (LogicDeliverableClanGift) base.CloneFinal(avatar);
            clanGift.m_giftLimit = this.m_giftLimit;
            return clanGift;
        }

        public int GetGiftLimit()
        {
            return this.m_giftLimit;
        }

        public void SetGiftLimit(int value)
        {
            this.m_giftLimit = value;
        }
    }
}