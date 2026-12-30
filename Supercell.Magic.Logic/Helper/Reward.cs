using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.Helper
{
	/// <summary>v17.360.13 Reward: something that an event gives, and how to give it.</summary>
	public class Reward
	{
		private readonly bool
			m_value12,
			m_value13;

		private readonly int
			m_amount,
			m_value16;

		private readonly LogicData m_data;

		/// <param name="value12">Gives the reward also above the limit of the player.</param>
		/// <param name="value13">Pays gems for the part that does not fit.</param>
		/// <param name="value16">What gems are for, see <see cref="Avatar.LogicClientAvatar.AddFreeDiamonds" />.</param>
		public Reward(LogicData data, int amount, bool value12 = false, bool value13 = false, int value16 = -1)
		{
			m_data = data;
			m_amount = amount;
			m_value12 = value12;
			m_value13 = value13;
			m_value16 = value16;
		}

		public LogicDataType GetRewardType() =>
			m_data.GetDataType();

		public LogicData GetData() =>
			m_data;

		public int GetAmount() =>
			m_amount;

		public bool GetValue12() =>
			m_value12;

		public bool GetValue13() =>
			m_value13;

		public int GetValue16() =>
			m_value16;
	}
}