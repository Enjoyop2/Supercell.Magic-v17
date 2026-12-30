using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicIntermediateStorageItem: a reward that waits until it expires.</summary>
	public class LogicIntermediateStorageItem
	{
		private int i_expirationTimestamp;
		private LogicDataSlot m_reward;

		public LogicIntermediateStorageItem()
		{
		}

		public LogicIntermediateStorageItem(int expirationTimestamp, LogicDataSlot reward)
		{
			i_expirationTimestamp = expirationTimestamp;
			m_reward = reward;
		}

		public int GetExpirationTimestamp()
		{
			return i_expirationTimestamp;
		}

		public LogicDataSlot GetReward()
		{
			return m_reward;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			i_expirationTimestamp = LogicJSONHelper.GetInt(jsonObject, "m_expirationTimestamp", 0);

			LogicJSONObject rewardObject = jsonObject.GetJSONObject("m_reward");

			if (rewardObject != null)
			{
				m_reward = new LogicDataSlot(null, 0);
				m_reward.ReadFromJSON(rewardObject);
			}
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("m_expirationTimestamp", new LogicJSONNumber(i_expirationTimestamp));

			if (m_reward != null)
			{
				LogicJSONObject rewardObject = new LogicJSONObject();
				m_reward.WriteToJSON(rewardObject);
				jsonObject.Put("m_reward", rewardObject);
			}

			return jsonObject;
		}
	}
}