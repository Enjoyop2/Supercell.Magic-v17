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
		private int m_rarity;
		private int m_initialRarity;
		private string m_customRewardIconSwf;
		private string m_customRewardIconExportName;
		private int m_deliverStatus;

		public LogicRewardBoxInfo()
		{
		}

		public LogicRewardBoxInfo(LogicDataSlot reward, string customRewardIconSwf, string customRewardIconExportName)
		{
			m_reward = reward;
			m_customRewardIconSwf = customRewardIconSwf;
			m_customRewardIconExportName = customRewardIconExportName;
		}

		public LogicDataSlot GetReward()
		{
			return m_reward;
		}

		public int GetRarity()
		{
			return m_rarity;
		}

		public void SetRarity(int rarity)
		{
			m_rarity = rarity;
		}

		public int GetInitialRarity()
		{
			return m_initialRarity;
		}

		public void SetInitialRarity(int initialRarity)
		{
			m_initialRarity = initialRarity;
		}

		public int GetDeliverStatus()
		{
			return m_deliverStatus;
		}

		public void SetDeliverStatus(int deliverStatus)
		{
			m_deliverStatus = deliverStatus;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject rewardObject = jsonObject.GetJSONObject("m_pReward");

			if (rewardObject != null)
			{
				m_reward = new LogicDataSlot(null, 0);
				m_reward.ReadFromJSON(rewardObject);
			}

			m_rarity = LogicJSONHelper.GetInt(jsonObject, "m_rarity", 0);
			m_initialRarity = LogicJSONHelper.GetInt(jsonObject, "m_initialRarity", 0);
			m_customRewardIconSwf = LogicJSONHelper.GetString(jsonObject, "m_customRewardIconSwf", string.Empty, false);
			m_customRewardIconExportName = LogicJSONHelper.GetString(jsonObject, "m_customRewardIconExportName", string.Empty, false);
			m_deliverStatus = LogicJSONHelper.GetInt(jsonObject, "m_deliverStatus", 0);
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

			jsonObject.Put("m_rarity", new LogicJSONNumber(m_rarity));
			jsonObject.Put("m_initialRarity", new LogicJSONNumber(m_initialRarity));
			jsonObject.Put("m_customRewardIconSwf", new LogicJSONString(m_customRewardIconSwf));
			jsonObject.Put("m_customRewardIconExportName", new LogicJSONString(m_customRewardIconExportName));
			jsonObject.Put("m_deliverStatus", new LogicJSONNumber(m_deliverStatus));

			return jsonObject;
		}
	}
}