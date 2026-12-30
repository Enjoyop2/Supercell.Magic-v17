using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicReengagementRewardType: a reward and the first town hall level that gets it.</summary>
	public class LogicReengagementRewardType
	{
		private LogicData m_reward;
		private int i_rewardAmount;
		private int i_minTH;

		public void Load(LogicJSONObject jsonObject)
		{
			i_rewardAmount = LogicJSONHelper.GetInt(jsonObject, "rewardAmount", 0);
			i_minTH = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
			m_reward = LogicJSONHelper.GetLogicData(jsonObject, "reward");
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("rewardAmount", new LogicJSONNumber(i_rewardAmount));
			jsonObject.Put("minTH", new LogicJSONNumber(i_minTH));
			LogicJSONHelper.SetLogicData(jsonObject, "reward", m_reward);

			return jsonObject;
		}

		public LogicData GetReward()
		{
			return m_reward;
		}

		public int GetRewardAmount()
		{
			return i_rewardAmount;
		}

		public int GetMinTownHall()
		{
			return i_minTH;
		}
	}
}