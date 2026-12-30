using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicSpecialBuildingConf: which building of a type is special, and how it looks. -1 stands for every index, level or count.</summary>
	public class LogicSpecialBuildingConf
	{
		private int m_index;
		private int m_buildingLevel;
		private int m_requiredBuildingCount;

		private string m_infoTid;
		private string m_exportName;
		private string m_swf;
		private string m_exportNameDamaged;
		private string m_exportNameDamagedSWF;
		private string m_exportNameBase;
		private string m_swfBase;
		private string m_pickupEffect;
		private string m_destroyEffect;

		private bool m_forceBottomLayer;

		private LogicSpawnUnitFromBuildingConf m_buildingSpawnTroops;

		public LogicSpawnUnitFromBuildingConf GetBuildingSpawnTroops()
		{
			return m_buildingSpawnTroops;
		}

		public int GetIndex()
		{
			return m_index;
		}

		public int GetBuildingLevel()
		{
			return m_buildingLevel;
		}

		public int GetRequiredBuildingCount()
		{
			return m_requiredBuildingCount;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("index", new LogicJSONNumber(m_index));
			jsonObject.Put("buildingLevel", new LogicJSONNumber(m_buildingLevel));
			jsonObject.Put("requiredBuildingCount", new LogicJSONNumber(m_requiredBuildingCount));
			jsonObject.Put("infoTid", new LogicJSONString(m_infoTid));
			jsonObject.Put("exportName", new LogicJSONString(m_exportName));
			jsonObject.Put("swf", new LogicJSONString(m_swf));
			jsonObject.Put("exportNameDamaged", new LogicJSONString(m_exportNameDamaged));
			jsonObject.Put("exportNameDamagedSWF", new LogicJSONString(m_exportNameDamagedSWF));
			jsonObject.Put("exportNameBase", new LogicJSONString(m_exportNameBase));
			jsonObject.Put("swfBase", new LogicJSONString(m_swfBase));
			jsonObject.Put("forceBottomLayer", new LogicJSONBoolean(m_forceBottomLayer));
			jsonObject.Put("pickupEffect", new LogicJSONString(m_pickupEffect));
			jsonObject.Put("destroyEffect", new LogicJSONString(m_destroyEffect));

			if (m_buildingSpawnTroops != null)
			{
				jsonObject.Put("buildingSpawnTroops", m_buildingSpawnTroops.Save());
			}

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_index = LogicJSONHelper.GetInt(jsonObject, "index", -1);
			m_buildingLevel = LogicJSONHelper.GetInt(jsonObject, "buildingLevel", -1);
			m_requiredBuildingCount = LogicJSONHelper.GetInt(jsonObject, "requiredBuildingCount", -1);
			m_infoTid = LogicJSONHelper.GetString(jsonObject, "infoTid", string.Empty, false);
			m_exportName = LogicJSONHelper.GetString(jsonObject, "exportName", string.Empty, false);
			m_swf = LogicJSONHelper.GetString(jsonObject, "swf", string.Empty, false);
			m_exportNameDamaged = LogicJSONHelper.GetString(jsonObject, "exportNameDamaged", string.Empty, false);
			m_exportNameDamagedSWF = LogicJSONHelper.GetString(jsonObject, "exportNameDamagedSWF", string.Empty, false);
			m_exportNameBase = LogicJSONHelper.GetString(jsonObject, "exportNameBase", string.Empty, false);
			m_swfBase = LogicJSONHelper.GetString(jsonObject, "swfBase", string.Empty, false);
			m_forceBottomLayer = LogicJSONHelper.GetBool(jsonObject, "forceBottomLayer");
			m_pickupEffect = LogicJSONHelper.GetString(jsonObject, "pickupEffect", string.Empty, false);
			m_destroyEffect = LogicJSONHelper.GetString(jsonObject, "destroyEffect", string.Empty, false);

			LogicJSONObject buildingSpawnTroopsObject = jsonObject.GetJSONObject("buildingSpawnTroops");

			m_buildingSpawnTroops = null;

			if (buildingSpawnTroopsObject != null)
			{
				m_buildingSpawnTroops = new LogicSpawnUnitFromBuildingConf();
				m_buildingSpawnTroops.Load(buildingSpawnTroopsObject);
			}
		}
	}
}