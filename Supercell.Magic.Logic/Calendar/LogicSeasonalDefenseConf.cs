using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicSeasonalDefenseConf: the season that an event brings, and who gets it.</summary>
	public class LogicSeasonalDefenseConf
	{
		private string m_seasonName;
		private int m_minTH;

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("seasonName", new LogicJSONString(m_seasonName));
			jsonObject.Put("minTH", new LogicJSONNumber(m_minTH));

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_seasonName = jsonObject.GetJSONString("seasonName")?.GetStringValue() ?? string.Empty;
			m_minTH = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
		}

		/// <summary>The name of a row of seasonal_defense.csv.</summary>
		public string GetSeasonName()
		{
			return m_seasonName;
		}

		/// <summary>The first town hall level that has the season, counted from 0.</summary>
		public int GetMinTH()
		{
			return m_minTH;
		}
	}
}