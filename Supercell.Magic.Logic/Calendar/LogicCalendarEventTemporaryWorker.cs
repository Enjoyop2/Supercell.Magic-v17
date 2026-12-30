using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventTemporaryWorker: the player can hire goblin builders for single upgrades.</summary>
	public class LogicCalendarEventTemporaryWorker : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 33;

		private const int SECONDS_PER_MONTH = 30 * 86400;

		private int i_requiredWorkerCount;
		private int i_requiredTownHallLevel;
		private int i_temporaryWorkerCount;
		private int i_monthCost;
		private int i_minCost;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_requiredWorkerCount = LogicJSONHelper.GetInt(jsonObject, "requiredWorkerCount", 0);
			i_requiredTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "requiredTownHallLevel", 0);
			i_temporaryWorkerCount = LogicJSONHelper.GetInt(jsonObject, "temporaryWorkerCount", 0);
			i_monthCost = LogicJSONHelper.GetInt(jsonObject, "monthCost", 0);
			i_minCost = LogicJSONHelper.GetInt(jsonObject, "minCost", 0);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("requiredWorkerCount", new LogicJSONNumber(i_requiredWorkerCount));
			jsonObject.Put("requiredTownHallLevel", new LogicJSONNumber(i_requiredTownHallLevel));
			jsonObject.Put("temporaryWorkerCount", new LogicJSONNumber(i_temporaryWorkerCount));
			jsonObject.Put("monthCost", new LogicJSONNumber(i_monthCost));
			jsonObject.Put("minCost", new LogicJSONNumber(i_minCost));

			return jsonObject;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventTemporaryWorker.EVENT_TYPE;
		}

		public int GetRequiredWorkerCount()
		{
			return i_requiredWorkerCount;
		}

		public int GetRequiredTownHallLevel()
		{
			return i_requiredTownHallLevel;
		}

		public int GetTemporaryWorkerCount()
		{
			return i_temporaryWorkerCount;
		}

		/// <summary>What a goblin builder costs for this many seconds of work.</summary>
		public int GetCost(int secs)
		{
			// v17.360.13 LogicCalendarEventTemporaryWorker::getCost (0x1007E1FD0)
			return LogicMath.Max((int)((long)i_monthCost * secs / LogicCalendarEventTemporaryWorker.SECONDS_PER_MONTH), i_minCost);
		}
	}
}