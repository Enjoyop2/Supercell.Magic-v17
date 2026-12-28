namespace Supercell.Magic.Logic.Helper
{
    using Supercell.Magic.Logic.Data;

    /// <summary>v17.360.13 Reward: something that an event gives, and how to give it.</summary>
    public class Reward
    {
        private readonly LogicData m_data;
        private readonly int m_amount;

        private readonly bool m_value12;
        private readonly bool m_value13;
        private readonly int m_value16;

        /// <param name="value12">Gives the reward also above the limit of the player.</param>
        /// <param name="value13">Pays gems for the part that does not fit.</param>
        /// <param name="value16">What gems are for, see <see cref="Avatar.LogicClientAvatar.AddFreeDiamonds" />.</param>
        public Reward(LogicData data, int amount, bool value12 = false, bool value13 = false, int value16 = -1)
        {
            this.m_data = data;
            this.m_amount = amount;
            this.m_value12 = value12;
            this.m_value13 = value13;
            this.m_value16 = value16;
        }

        public LogicDataType GetRewardType()
        {
            return this.m_data.GetDataType();
        }

        public LogicData GetData()
        {
            return this.m_data;
        }

        public int GetAmount()
        {
            return this.m_amount;
        }

        public bool GetValue12()
        {
            return this.m_value12;
        }

        public bool GetValue13()
        {
            return this.m_value13;
        }

        public int GetValue16()
        {
            return this.m_value16;
        }
    }
}
