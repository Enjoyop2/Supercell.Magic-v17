namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class StarBonusDeliveryData
    {
        private int m_value16;
        private int m_value0;
        private int m_value4;
        private int m_value8;
        private LogicArrayList<StarBonusDeliveryReward> m_rewards = new LogicArrayList<StarBonusDeliveryReward>();
        private int m_value12;

        public void Decode(ByteStream stream)
        {
            this.m_value16 = stream.ReadVInt();
            this.m_value0 = stream.ReadVInt();
            this.m_value4 = stream.ReadVInt();
            this.m_value8 = stream.ReadVInt();
            this.m_rewards = new LogicArrayList<StarBonusDeliveryReward>();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                StarBonusDeliveryReward entry = null;
                if (stream.ReadBoolean())
                {
                    entry = new StarBonusDeliveryReward();
                    entry.Decode(stream);
                }
                this.m_rewards.Add(entry);
            }
            this.m_value12 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value16);
            encoder.WriteVInt(this.m_value0);
            encoder.WriteVInt(this.m_value4);
            encoder.WriteVInt(this.m_value8);
            encoder.WriteVInt(this.m_rewards.Size());
            for (int i = 0; i < this.m_rewards.Size(); i++)
            {
                StarBonusDeliveryReward entry = this.m_rewards[i];
                encoder.WriteBoolean(entry != null);
                entry?.Encode(encoder);
            }
            encoder.WriteVInt(this.m_value12);
        }

        public int GetValue16() => this.m_value16;
        public void SetValue16(int value) => this.m_value16 = value;
        public int GetValue0() => this.m_value0;
        public void SetValue0(int value) => this.m_value0 = value;
        public int GetValue4() => this.m_value4;
        public void SetValue4(int value) => this.m_value4 = value;
        public int GetValue8() => this.m_value8;
        public void SetValue8(int value) => this.m_value8 = value;
        public LogicArrayList<StarBonusDeliveryReward> GetRewards() => this.m_rewards;
        public void SetRewards(LogicArrayList<StarBonusDeliveryReward> value) => this.m_rewards = value;
        public int GetValue12() => this.m_value12;
        public void SetValue12(int value) => this.m_value12 = value;
    }
}
