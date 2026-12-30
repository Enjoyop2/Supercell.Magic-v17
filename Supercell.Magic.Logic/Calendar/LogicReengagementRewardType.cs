using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicReengagementRewardType: a reward and the first town hall level that gets it.</summary>
	public class LogicReengagementRewardType
	{
		private int
			i_rewardAmount,
			i_minTH;

		private LogicData m_reward;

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

		public LogicData GetReward() =>
			m_reward;

		public int GetRewardAmount() =>
			i_rewardAmount;

		public int GetMinTownHall() =>
			i_minTH;
	}
}