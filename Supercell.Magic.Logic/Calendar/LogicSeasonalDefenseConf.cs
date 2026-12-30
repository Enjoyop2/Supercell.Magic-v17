using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicSeasonalDefenseConf: the season that an event brings, and who gets it.</summary>
	public class LogicSeasonalDefenseConf
	{
		private string s_seasonName;
		private int i_minTH;

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("seasonName", new LogicJSONString(s_seasonName));
			jsonObject.Put("minTH", new LogicJSONNumber(i_minTH));

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			s_seasonName = jsonObject.GetJSONString("seasonName")?.GetStringValue() ?? string.Empty;
			i_minTH = LogicJSONHelper.GetInt(jsonObject, "minTH", 0);
		}

		/// <summary>The name of a row of seasonal_defense.csv.</summary>
		public string GetSeasonName()
		{
			return s_seasonName;
		}

		/// <summary>The first town hall level that has the season, counted from 0.</summary>
		public int GetMinTH()
		{
			return i_minTH;
		}
	}
}