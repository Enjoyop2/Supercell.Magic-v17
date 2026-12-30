using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicSpecialBuildingConf: which building of a type is special, and how it looks. -1 stands for every index, level or count.</summary>
	public class LogicSpecialBuildingConf
	{
		private int i_index;
		private int i_buildingLevel;
		private int i_requiredBuildingCount;

		private string s_infoTid;
		private string s_exportName;
		private string s_swf;
		private string s_exportNameDamaged;
		private string s_exportNameDamagedSWF;
		private string s_exportNameBase;
		private string s_swfBase;
		private string s_pickupEffect;
		private string s_destroyEffect;

		private bool b_forceBottomLayer;

		private LogicSpawnUnitFromBuildingConf m_buildingSpawnTroops;

		public LogicSpawnUnitFromBuildingConf GetBuildingSpawnTroops()
		{
			return m_buildingSpawnTroops;
		}

		public int GetIndex()
		{
			return i_index;
		}

		public int GetBuildingLevel()
		{
			return i_buildingLevel;
		}

		public int GetRequiredBuildingCount()
		{
			return i_requiredBuildingCount;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("index", new LogicJSONNumber(i_index));
			jsonObject.Put("buildingLevel", new LogicJSONNumber(i_buildingLevel));
			jsonObject.Put("requiredBuildingCount", new LogicJSONNumber(i_requiredBuildingCount));
			jsonObject.Put("infoTid", new LogicJSONString(s_infoTid));
			jsonObject.Put("exportName", new LogicJSONString(s_exportName));
			jsonObject.Put("swf", new LogicJSONString(s_swf));
			jsonObject.Put("exportNameDamaged", new LogicJSONString(s_exportNameDamaged));
			jsonObject.Put("exportNameDamagedSWF", new LogicJSONString(s_exportNameDamagedSWF));
			jsonObject.Put("exportNameBase", new LogicJSONString(s_exportNameBase));
			jsonObject.Put("swfBase", new LogicJSONString(s_swfBase));
			jsonObject.Put("forceBottomLayer", new LogicJSONBoolean(b_forceBottomLayer));
			jsonObject.Put("pickupEffect", new LogicJSONString(s_pickupEffect));
			jsonObject.Put("destroyEffect", new LogicJSONString(s_destroyEffect));

			if (m_buildingSpawnTroops != null)
			{
				jsonObject.Put("buildingSpawnTroops", m_buildingSpawnTroops.Save());
			}

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			i_index = LogicJSONHelper.GetInt(jsonObject, "index", -1);
			i_buildingLevel = LogicJSONHelper.GetInt(jsonObject, "buildingLevel", -1);
			i_requiredBuildingCount = LogicJSONHelper.GetInt(jsonObject, "requiredBuildingCount", -1);
			s_infoTid = LogicJSONHelper.GetString(jsonObject, "infoTid", string.Empty, false);
			s_exportName = LogicJSONHelper.GetString(jsonObject, "exportName", string.Empty, false);
			s_swf = LogicJSONHelper.GetString(jsonObject, "swf", string.Empty, false);
			s_exportNameDamaged = LogicJSONHelper.GetString(jsonObject, "exportNameDamaged", string.Empty, false);
			s_exportNameDamagedSWF = LogicJSONHelper.GetString(jsonObject, "exportNameDamagedSWF", string.Empty, false);
			s_exportNameBase = LogicJSONHelper.GetString(jsonObject, "exportNameBase", string.Empty, false);
			s_swfBase = LogicJSONHelper.GetString(jsonObject, "swfBase", string.Empty, false);
			b_forceBottomLayer = LogicJSONHelper.GetBool(jsonObject, "forceBottomLayer");
			s_pickupEffect = LogicJSONHelper.GetString(jsonObject, "pickupEffect", string.Empty, false);
			s_destroyEffect = LogicJSONHelper.GetString(jsonObject, "destroyEffect", string.Empty, false);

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