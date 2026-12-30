using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicVillageObjectLocatorData: where a scenery shows a village object.</summary>
	public class LogicVillageObjectLocatorData
	{
		private string s_locator;

		private LogicVillageObjectData m_villageObjectData;

		public void Load(LogicJSONObject jsonObject)
		{
			s_locator = LogicJSONHelper.GetString(jsonObject, "locator", string.Empty, false);
			m_villageObjectData =
				LogicJSONHelper.GetDataFromObject(jsonObject, "villageObject", LogicDataType.VILLAGE_OBJECT, null) as LogicVillageObjectData;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();
			jsonObject.Put("locator", new LogicJSONString(s_locator));
			LogicJSONHelper.SetLogicData(jsonObject, "villageObject", m_villageObjectData);
			return jsonObject;
		}

		public LogicVillageObjectData GetVillageObjectData() =>
			m_villageObjectData;

		public string GetLocator() =>
			s_locator;
	}
}