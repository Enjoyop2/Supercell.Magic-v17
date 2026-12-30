using System;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject
{
	/// <summary>v17.360.13 LogicSpawnUnitFromBuildingConf: troops which leave a building.</summary>
	public class LogicSpawnUnitFromBuildingConf
	{
		private static readonly string[] ForcedSides = { "FORCED_SIDE_NONE", "FORCED_SIDE_ATTACKER", "FORCED_SIDE_DEFENDER" };

		private LogicBuildingData m_building;
		private LogicCharacterData m_troop;

		private int m_troopCount;
		private int m_troopLevel;
		private int m_invulnerableTime;
		private bool m_showOnBuilding;
		private int m_forcedSide;

		public LogicSpawnUnitFromBuildingConf()
		{
			// LogicSpawnUnitFromBuildingConf.
		}

		public LogicSpawnUnitFromBuildingConf(LogicBuildingData building, LogicCharacterData troop, int troopCount, int troopLevel, int invulnerableTime, bool showOnBuilding, int forcedSide)
		{
			m_building = building;
			m_troop = troop;
			m_troopCount = troopCount;
			m_troopLevel = troopLevel;
			m_invulnerableTime = invulnerableTime;
			m_showOnBuilding = showOnBuilding;
			m_forcedSide = forcedSide;
		}

		public LogicJSONObject Save()
		{
			// v17.360.13 LogicSpawnUnitFromBuildingConf::save (0x100806A04)
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("troopCount", new LogicJSONNumber(m_troopCount));
			jsonObject.Put("troopLevel", new LogicJSONNumber(m_troopLevel));
			jsonObject.Put("invulnerableTime", new LogicJSONNumber(m_invulnerableTime));
			jsonObject.Put("showOnBuilding", new LogicJSONBoolean(m_showOnBuilding));
			jsonObject.Put("forcedSide", new LogicJSONString(LogicSpawnUnitFromBuildingConf.ForcedSides[m_forcedSide]));
			LogicJSONHelper.SetLogicData(jsonObject, "building", m_building);
			LogicJSONHelper.SetLogicData(jsonObject, "troop", m_troop);

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			// v17.360.13 LogicSpawnUnitFromBuildingConf::load (0x100806BB4)
			m_troopCount = LogicJSONHelper.GetInt(jsonObject, "troopCount", 0);
			m_troopLevel = LogicJSONHelper.GetInt(jsonObject, "troopLevel", 0);
			m_invulnerableTime = LogicJSONHelper.GetInt(jsonObject, "invulnerableTime", 0);
			m_showOnBuilding = LogicJSONHelper.GetBool(jsonObject, "showOnBuilding");
			m_forcedSide = LogicMath.Max(Array.IndexOf(LogicSpawnUnitFromBuildingConf.ForcedSides, LogicJSONHelper.GetString(jsonObject, "forcedSide", string.Empty, false)), 0);
			m_building = LogicJSONHelper.GetLogicData(jsonObject, "building") as LogicBuildingData;
			m_troop = LogicJSONHelper.GetLogicData(jsonObject, "troop") as LogicCharacterData;
		}

		public LogicBuildingData GetBuilding()
		{
			return m_building;
		}

		public LogicCharacterData GetTroop()
		{
			return m_troop;
		}

		public int GetTroopCount()
		{
			return m_troopCount;
		}

		public int GetTroopLevel()
		{
			return m_troopLevel;
		}

		public int GetInvulnerableTime()
		{
			return m_invulnerableTime;
		}

		public bool IsShownOnBuilding()
		{
			return m_showOnBuilding;
		}

		public int GetForcedSide()
		{
			return m_forcedSide;
		}
	}
}