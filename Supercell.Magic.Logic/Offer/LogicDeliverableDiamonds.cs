namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicDeliverableDiamonds: free gems. The source says what they are for.</summary>
    public class LogicDeliverableDiamonds : LogicDeliverableResource
    {
        private int m_source = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_source = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_source);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            jsonObject.Put("source", new LogicJSONNumber(this.m_source));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_source = LogicJSONHelper.GetInt(jsonObject, "source", -1);
        }

        public override int GetDeliverableType()
        {
            return 11;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (!this.CanBeDeliver(level, false))
            {
                return false;
            }

            if (this.IsRevoke())
            {
                LogicRevokeHelper.RevokeDiamonds(level, this.GetResourceAmount());
            }
            else
            {
                ((LogicClientAvatar) level.GetHomeOwnerAvatar()).AddFreeDiamonds(this.GetResourceAmount(), this.m_source);
            }

            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.GetResourceData().IsPremiumCurrency() && this.m_source >= 0;
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            return null;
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
