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

		private int i_troopCount;
		private int i_troopLevel;
		private int i_invulnerableTime;
		private bool b_showOnBuilding;
		private int i_forcedSide;

		public LogicSpawnUnitFromBuildingConf()
		{
			// LogicSpawnUnitFromBuildingConf.
		}

		public LogicSpawnUnitFromBuildingConf(LogicBuildingData building, LogicCharacterData troop, int troopCount, int troopLevel, int invulnerableTime, bool showOnBuilding, int forcedSide)
		{
			m_building = building;
			m_troop = troop;
			i_troopCount = troopCount;
			i_troopLevel = troopLevel;
			i_invulnerableTime = invulnerableTime;
			b_showOnBuilding = showOnBuilding;
			i_forcedSide = forcedSide;
		}

		public LogicJSONObject Save()
		{
			// v17.360.13 LogicSpawnUnitFromBuildingConf::save (0x100806A04)
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("troopCount", new LogicJSONNumber(i_troopCount));
			jsonObject.Put("troopLevel", new LogicJSONNumber(i_troopLevel));
			jsonObject.Put("invulnerableTime", new LogicJSONNumber(i_invulnerableTime));
			jsonObject.Put("showOnBuilding", new LogicJSONBoolean(b_showOnBuilding));
			jsonObject.Put("forcedSide", new LogicJSONString(LogicSpawnUnitFromBuildingConf.ForcedSides[i_forcedSide]));
			LogicJSONHelper.SetLogicData(jsonObject, "building", m_building);
			LogicJSONHelper.SetLogicData(jsonObject, "troop", m_troop);

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			// v17.360.13 LogicSpawnUnitFromBuildingConf::load (0x100806BB4)
			i_troopCount = LogicJSONHelper.GetInt(jsonObject, "troopCount", 0);
			i_troopLevel = LogicJSONHelper.GetInt(jsonObject, "troopLevel", 0);
			i_invulnerableTime = LogicJSONHelper.GetInt(jsonObject, "invulnerableTime", 0);
			b_showOnBuilding = LogicJSONHelper.GetBool(jsonObject, "showOnBuilding");
			i_forcedSide = LogicMath.Max(Array.IndexOf(LogicSpawnUnitFromBuildingConf.ForcedSides, LogicJSONHelper.GetString(jsonObject, "forcedSide", string.Empty, false)), 0);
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
			return i_troopCount;
		}

		public int GetTroopLevel()
		{
			return i_troopLevel;
		}

		public int GetInvulnerableTime()
		{
			return i_invulnerableTime;
		}

		public bool IsShownOnBuilding()
		{
			return b_showOnBuilding;
		}

		public int GetForcedSide()
		{
			return i_forcedSide;
		}
	}
}