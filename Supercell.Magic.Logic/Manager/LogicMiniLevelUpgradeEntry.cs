using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicMiniLevelUpgradeEntry: what the player paid for a running mini level upgrade.</summary>
	public class LogicMiniLevelUpgradeEntry
	{
		private int i_gameObjectId;
		private int i_cost;
		private LogicResourceData m_resourceData;

		public LogicMiniLevelUpgradeEntry()
		{
			// LogicMiniLevelUpgradeEntry.
		}

		public LogicMiniLevelUpgradeEntry(int gameObjectId, LogicResourceData resourceData, int cost)
		{
			i_gameObjectId = gameObjectId;
			m_resourceData = resourceData;
			i_cost = cost;
		}

		public int GetGameObjectId()
		{
			return i_gameObjectId;
		}

		public int GetCost()
		{
			return i_cost;
		}

		public LogicResourceData GetResourceData()
		{
			return m_resourceData;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("g", new LogicJSONNumber(i_gameObjectId));
			jsonObject.Put("c", new LogicJSONNumber(i_cost));

			if (m_resourceData != null)
			{
				jsonObject.Put("r", new LogicJSONNumber(m_resourceData.GetGlobalID()));
			}

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			i_gameObjectId = LogicJSONHelper.GetInt(jsonObject, "g", 0);
			i_cost = LogicJSONHelper.GetInt(jsonObject, "c", 0);
			m_resourceData = (LogicResourceData)LogicJSONHelper.GetDataFromObject(jsonObject, "r", LogicDataType.RESOURCE, null);
		}
	}
}