namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class StarBonusDeliveryReward
    {
        private int m_multiplier = 1;
        private string m_chest = string.Empty;
        private LogicArrayList<LogicDataSlot> m_resources = new LogicArrayList<LogicDataSlot>();
        private LogicData m_reward;

        public void Decode(ByteStream stream)
        {
            this.m_multiplier = stream.ReadVInt();
            this.m_chest = stream.ReadStringReference(256);
            this.m_resources = new LogicArrayList<LogicDataSlot>();
            for (int count = stream.ReadVInt(); count > 0; count--)
            {
                LogicDataSlot entry = null;
                if (stream.ReadBoolean())
                {
                    entry = new LogicDataSlot(null, 0);
                    entry.Decode(stream);
                }
                this.m_resources.Add(entry);
            }
            this.m_reward = ByteStreamHelper.ReadDataReference(stream, LogicDataType.STAR_BONUS);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_multiplier);
            encoder.WriteStringReference(this.m_chest);
            encoder.WriteVInt(this.m_resources.Size());
            for (int i = 0; i < this.m_resources.Size(); i++)
            {
                LogicDataSlot entry = this.m_resources[i];
                encoder.WriteBoolean(entry != null);
                entry?.Encode(encoder);
            }
            ByteStreamHelper.WriteDataReference(encoder, this.m_reward);
        }

        public int GetMultiplier() => this.m_multiplier;
        public void SetMultiplier(int value) => this.m_multiplier = value;
        public string GetChest() => this.m_chest;
        public void SetChest(string value) => this.m_chest = value;
        public LogicArrayList<LogicDataSlot> GetResources() => this.m_resources;
        public void SetResources(LogicArrayList<LogicDataSlot> value) => this.m_resources = value;
        public LogicData GetReward() => this.m_reward;
        public void SetReward(LogicData value) => this.m_reward = value;
    }
}
