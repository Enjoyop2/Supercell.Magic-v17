using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicRewardBoxInfo: what an opened chest gives.</summary>
	public class LogicRewardBoxInfo
	{
		public const int DELIVER_STATUS_DELIVERED = 0;
		public const int DELIVER_STATUS_CONSUMABLE = 1;
		public const int DELIVER_STATUS_INTERMEDIATE_STORAGE = 2;
		public const int DELIVER_STATUS_PARTIAL = 3;
		public const int DELIVER_STATUS_STORAGE_FULL = 4;

		private LogicDataSlot m_reward;
		private int i_rarity;
		private int i_initialRarity;
		private string s_customRewardIconSwf;
		private string s_customRewardIconExportName;
		private int i_deliverStatus;

		public LogicRewardBoxInfo()
		{
		}

		public LogicRewardBoxInfo(LogicDataSlot reward, string customRewardIconSwf, string customRewardIconExportName)
		{
			m_reward = reward;
			s_customRewardIconSwf = customRewardIconSwf;
			s_customRewardIconExportName = customRewardIconExportName;
		}

		public LogicDataSlot GetReward()
		{
			return m_reward;
		}

		public int GetRarity()
		{
			return i_rarity;
		}

		public void SetRarity(int rarity)
		{
			i_rarity = rarity;
		}

		public int GetInitialRarity()
		{
			return i_initialRarity;
		}

		public void SetInitialRarity(int initialRarity)
		{
			i_initialRarity = initialRarity;
		}

		public int GetDeliverStatus()
		{
			return i_deliverStatus;
		}

		public void SetDeliverStatus(int deliverStatus)
		{
			i_deliverStatus = deliverStatus;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject rewardObject = jsonObject.GetJSONObject("m_pReward");

			if (rewardObject != null)
			{
				m_reward = new LogicDataSlot(null, 0);
				m_reward.ReadFromJSON(rewardObject);
			}

			i_rarity = LogicJSONHelper.GetInt(jsonObject, "m_rarity", 0);
			i_initialRarity = LogicJSONHelper.GetInt(jsonObject, "m_initialRarity", 0);
			s_customRewardIconSwf = LogicJSONHelper.GetString(jsonObject, "m_customRewardIconSwf", string.Empty, false);
			s_customRewardIconExportName = LogicJSONHelper.GetString(jsonObject, "m_customRewardIconExportName", string.Empty, false);
			i_deliverStatus = LogicJSONHelper.GetInt(jsonObject, "m_deliverStatus", 0);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			if (m_reward != null)
			{
				LogicJSONObject rewardObject = new LogicJSONObject();
				m_reward.WriteToJSON(rewardObject);
				jsonObject.Put("m_pReward", rewardObject);
			}

			jsonObject.Put("m_rarity", new LogicJSONNumber(i_rarity));
			jsonObject.Put("m_initialRarity", new LogicJSONNumber(i_initialRarity));
			jsonObject.Put("m_customRewardIconSwf", new LogicJSONString(s_customRewardIconSwf));
			jsonObject.Put("m_customRewardIconExportName", new LogicJSONString(s_customRewardIconExportName));
			jsonObject.Put("m_deliverStatus", new LogicJSONNumber(i_deliverStatus));

			return jsonObject;
		}
	}
}