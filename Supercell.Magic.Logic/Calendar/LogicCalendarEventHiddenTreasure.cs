using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventHiddenTreasure: enemy buildings hide treasure boxes for the time of the event.</summary>
	public class LogicCalendarEventHiddenTreasure : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 43;

		private int i_realTreasurePerAttack;
		private int i_fakeTreasurePerAttack;
		private int i_treasurePerRefresh;
		private int i_treasureRefreshTimeMinutes;
		private int i_minTownHallLevel;

		private readonly LogicArrayList<LogicData> m_lootableBuildingClasses = new LogicArrayList<LogicData>();
		private readonly LogicArrayList<LogicData> m_lootableBuildingTypes = new LogicArrayList<LogicData>();

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_realTreasurePerAttack = LogicJSONHelper.GetInt(jsonObject, "realTreasurePerAttack", 0);
			i_fakeTreasurePerAttack = LogicJSONHelper.GetInt(jsonObject, "fakeTreasurePerAttack", 0);
			i_treasurePerRefresh = LogicJSONHelper.GetInt(jsonObject, "treasurePerRefresh", 0);
			i_treasureRefreshTimeMinutes = LogicJSONHelper.GetInt(jsonObject, "treasureRefreshTimeMinutes", 0);
			i_minTownHallLevel = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;

			LogicCalendarEventHiddenTreasure.LoadDataArray(jsonObject.GetJSONArray("lootableBuildingClasses"), m_lootableBuildingClasses);
			LogicCalendarEventHiddenTreasure.LoadDataArray(jsonObject.GetJSONArray("lootableBuildingTypes"), m_lootableBuildingTypes);
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put("realTreasurePerAttack", new LogicJSONNumber(i_realTreasurePerAttack));
			jsonObject.Put("fakeTreasurePerAttack", new LogicJSONNumber(i_fakeTreasurePerAttack));
			jsonObject.Put("treasurePerRefresh", new LogicJSONNumber(i_treasurePerRefresh));
			jsonObject.Put("treasureRefreshTimeMinutes", new LogicJSONNumber(i_treasureRefreshTimeMinutes));
			jsonObject.Put("minTownHallLevel", new LogicJSONNumber(i_minTownHallLevel + 1));

			LogicCalendarEventHiddenTreasure.SaveDataArray(jsonObject, "lootableBuildingClasses", m_lootableBuildingClasses);
			LogicCalendarEventHiddenTreasure.SaveDataArray(jsonObject, "lootableBuildingTypes", m_lootableBuildingTypes);

			return jsonObject;
		}

		private static void LoadDataArray(LogicJSONArray jsonArray, LogicArrayList<LogicData> values)
		{
			values.Clear();

			for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
			{
				values.Add(LogicJSONHelper.GetDataFromArray(jsonArray, i));
			}
		}

		private static void SaveDataArray(LogicJSONObject jsonObject, string key, LogicArrayList<LogicData> values)
		{
			if (values.Size() > 0)
			{
				LogicJSONArray jsonArray = new LogicJSONArray(values.Size());

				for (int i = 0; i < values.Size(); i++)
				{
					LogicJSONHelper.AddDataToArray(jsonArray, values[i]);
				}

				jsonObject.Put(key, jsonArray);
			}
		}

		public override bool IsNeededForReplay()
		{
			return true;
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventHiddenTreasure.EVENT_TYPE;
		}

		/// <summary>A new event starts with no treasure found.</summary>
		public override void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
			{
				LogicLastEventIdStore lastEventIdStore = level.GetLastEventIdStore();

				if (lastEventIdStore.GetLastEventId(GetCalendarEventType()) != GetId())
				{
					lastEventIdStore.SetLastEventId(GetCalendarEventType(), GetId());
					homeOwnerAvatar.SetVariableByName("HiddenTreasureRemaining", 0);
				}
			}
		}

		public bool IsActiveForPlayer(int timestamp, int townHallLevel)
		{
			return i_minTownHallLevel <= townHallLevel && GetStartTime() <= timestamp && GetEndTime() >= timestamp;
		}

		public int GetRealTreasurePerAttack()
		{
			return i_realTreasurePerAttack;
		}

		public int GetFakeTreasurePerAttack()
		{
			return i_fakeTreasurePerAttack;
		}

		public int GetTreasurePerRefresh()
		{
			return i_treasurePerRefresh;
		}

		public int GetTreasureRefreshTimeMinutes()
		{
			return i_treasureRefreshTimeMinutes;
		}
	}
}