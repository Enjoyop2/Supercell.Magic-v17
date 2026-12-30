using System;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendarEvent
	{
		public const int EVENT_TYPE_BASE = 0;
		public const int EVENT_TYPE_OFFER = 1;
		public const int EVENT_TYPE_DUEL_LOOT_LIMIT = 4;
		public const int EVENT_TYPE_TASK = 12;
		public const int EVENT_TYPE_TASK_NPC_CHALLENGE = 17;
		public const int EVENT_TYPE_GAME_OBJECT_DISCOUNT = 55;

		private int m_id;
		private int m_version;
		private int m_variantId;
		private int m_impressionId;
		private int m_eventPriority;
		private bool m_hideEventEntry;

		private int m_visibleTime;
		private int m_startTime;
		private int m_endTime;
		private int m_visibleEndTime;

		private int m_newTrainingBoostBarracksCost;
		private int m_newTrainingBoostSpellCost;
		private int m_allianceXpMultiplier;
		private int m_allianceWarWinLootMultiplier;
		private int m_allianceWarDrawLootMultiplier;
		private int m_allianceWarLooseLootMultiplier;
		private int m_allianceWarWinOreMultiplier;
		private int m_allianceWarDrawOreMultiplier;
		private int m_allianceWarLooseOreMultiplier;
		private int m_starBonusMultiplier;
		private int m_builderBaseStarBonusMultiplier;
		private int m_heroHealTimePercent;
		private int m_troopTrainingTimePercent;
		private int m_spellBrewingTimePercent;
		private int m_builderUpgradeTimeDiscount;
		private int m_labResearchTimeDiscount;

		private string m_notificationTid;

		private readonly LogicArrayList<LogicCalendarFunction> m_functions;
		private readonly LogicArrayList<LogicDataSlot> m_buildingBoostCost;
		private readonly LogicArrayList<LogicDataSlot> m_buildingCost;
		private readonly LogicArrayList<LogicDataSlot> m_buildingCostBuildNumber;
		private readonly LogicArrayList<LogicDataSlot> m_buildingResource;
		private readonly LogicArrayList<LogicDataSlot> m_discountedCombatItems;
		private readonly LogicArrayList<LogicDataSlot> m_trainingTimePercent;
		private readonly LogicArrayList<LogicCalendarUseTroop> m_useTroops;
		private readonly LogicArrayList<LogicData> m_enabledData;
		private readonly LogicArrayList<LogicSuperLicenceData> m_freeSuperLicences;
		private readonly LogicArrayList<LogicCalendarBonusMultiplayerTroop> m_bonusMultiplayerTroops;

		private LogicCalendarFile m_localizationFile;
		private LogicCalendarFile m_imageFile;
		private LogicCalendarFile m_scFile;

		private LogicSpawnUnitFromBuildingConf m_spawnUnitFromBuildingConf;
		private LogicCalendarTargeting m_targeting;
		private LogicCalendarErrorHandler m_errorHandler;

		public LogicCalendarEvent()
		{
			m_errorHandler = new LogicCalendarErrorHandler();

			m_functions = new LogicArrayList<LogicCalendarFunction>();
			m_buildingBoostCost = new LogicArrayList<LogicDataSlot>();
			m_buildingCost = new LogicArrayList<LogicDataSlot>();
			m_buildingCostBuildNumber = new LogicArrayList<LogicDataSlot>();
			m_buildingResource = new LogicArrayList<LogicDataSlot>();
			m_discountedCombatItems = new LogicArrayList<LogicDataSlot>();
			m_trainingTimePercent = new LogicArrayList<LogicDataSlot>();
			m_useTroops = new LogicArrayList<LogicCalendarUseTroop>();
			m_enabledData = new LogicArrayList<LogicData>();
			m_freeSuperLicences = new LogicArrayList<LogicSuperLicenceData>();
			m_bonusMultiplayerTroops = new LogicArrayList<LogicCalendarBonusMultiplayerTroop>();

			m_impressionId = 1;
			m_allianceXpMultiplier = 1;
			m_allianceWarWinLootMultiplier = 1;
			m_allianceWarDrawLootMultiplier = 1;
			m_allianceWarLooseLootMultiplier = 1;
			m_allianceWarWinOreMultiplier = 1;
			m_allianceWarDrawOreMultiplier = 1;
			m_allianceWarLooseOreMultiplier = 1;
			m_starBonusMultiplier = 1;
			m_builderBaseStarBonusMultiplier = 1;
			m_heroHealTimePercent = 100;
			m_troopTrainingTimePercent = 100;
			m_spellBrewingTimePercent = 100;
			m_notificationTid = string.Empty;
		}

		public virtual void Destruct()
		{
			for (int i = m_functions.Size() - 1; i >= 0; i--)
			{
				m_functions[i].Destruct();
				m_functions.Remove(i);
			}

			m_buildingBoostCost.Clear();
			m_buildingCost.Clear();
			m_buildingCostBuildNumber.Clear();
			m_buildingResource.Clear();
			m_discountedCombatItems.Clear();
			m_trainingTimePercent.Clear();
			m_useTroops.Clear();
			m_enabledData.Clear();
			m_freeSuperLicences.Clear();
			m_bonusMultiplayerTroops.Clear();

			m_localizationFile = null;
			m_imageFile = null;
			m_scFile = null;
			m_notificationTid = string.Empty;
			m_spawnUnitFromBuildingConf = null;
			m_targeting = null;
			m_errorHandler = null;
		}

		public void SetErrorHandler(LogicCalendarErrorHandler errorHandler)
		{
			m_errorHandler = errorHandler ?? new LogicCalendarErrorHandler();
		}

		public void Init(LogicJSONObject jsonObject)
		{
			Load(jsonObject);
			ApplyFunctions();
		}

		public virtual void Load(LogicJSONObject jsonObject)
		{
			DoAssert(jsonObject != null, "Json cannot be null");

			m_id = LogicJSONHelper.GetInt(jsonObject, "id", -1);
			m_version = LogicJSONHelper.GetInt(jsonObject, "version", 0);
			m_variantId = LogicJSONHelper.GetInt(jsonObject, "variantId", 0);
			m_impressionId = LogicJSONHelper.GetInt(jsonObject, "impressionId", 1);
			m_eventPriority = LogicJSONHelper.GetInt(jsonObject, "eventPriority", 0);
			m_hideEventEntry = LogicJSONHelper.GetBool(jsonObject, "hideEventEntry");

			m_newTrainingBoostBarracksCost = LogicDataTables.GetGlobals().GetNewTrainingBoostBarracksCost();
			m_newTrainingBoostSpellCost = LogicDataTables.GetGlobals().GetNewTrainingBoostLaboratoryCost();

			m_imageFile = ParseFile(jsonObject, "imageFile", "png", "ktx");
			m_scFile = ParseFile(jsonObject, "scFile", "sc", null);
			m_localizationFile = ParseFile(jsonObject, "localizationFile", "csv", null);

			m_startTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "startTime"), false);
			m_endTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "endTime"), true);

			bool withoutTimes = m_startTime == 0 && m_endTime == 0;

			DoFieldAssert(withoutTimes || m_startTime < m_endTime, "endTime", "End time must be after start time.");

			string visibleTime = LogicJSONHelper.GetString(jsonObject, "visibleTime", string.Empty, false);

			if (visibleTime.Length != 0)
			{
				m_visibleTime = LogicCalendarEvent.ConvertStringToTimestamp(visibleTime, false);
				DoFieldAssert(m_visibleTime == 0 || m_visibleTime <= m_startTime, "visibleTime", "Visible time must be before or at start time.");
			}
			else
			{
				m_visibleTime = 0;
			}

			if (!SupportsVisibleTime())
			{
				if (m_visibleTime == m_startTime)
				{
					m_visibleTime = 0;
				}

				DoFieldAssert(m_visibleTime == 0, "visibleTime", "Visible time should not be set for this event type.");
			}

			string visibleEndTime = LogicJSONHelper.GetString(jsonObject, "visibleEndTime", string.Empty, false);

			if (visibleEndTime.Length != 0)
			{
				m_visibleEndTime = LogicCalendarEvent.ConvertStringToTimestamp(visibleEndTime, false);
				DoFieldAssert(m_visibleEndTime == 0 || m_visibleEndTime >= m_endTime, "visibleEndTime",
								   "Visible end time must be after or at end time.");
			}
			else
			{
				m_visibleEndTime = 0;
			}

			if (HasEventEntry() && SupportsVisibleTime() && m_visibleTime == 0)
			{
				m_visibleTime = m_startTime;
			}

			m_notificationTid = LogicJSONHelper.GetString(jsonObject, "notificationTid", string.Empty, false);

			LogicJSONObject targetingObject = jsonObject.GetJSONObject("targeting");

			if (targetingObject != null)
			{
				m_targeting = new LogicCalendarTargeting(targetingObject);
			}

			LogicJSONArray functionArray = jsonObject.GetJSONArray("functions");

			if (functionArray != null)
			{
				for (int i = 0; i < functionArray.Size(); i++)
				{
					m_functions.Add(new LogicCalendarFunction(this, i, functionArray.GetJSONObject(i), m_errorHandler));
				}
			}
		}

		public virtual LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("type", new LogicJSONNumber(GetCalendarEventType()));
			jsonObject.Put("id", new LogicJSONNumber(m_id));
			jsonObject.Put("version", new LogicJSONNumber(m_version));
			jsonObject.Put("variantId", new LogicJSONNumber(m_variantId));
			jsonObject.Put("eventPriority", new LogicJSONNumber(m_eventPriority));
			jsonObject.Put("hideEventEntry", new LogicJSONBoolean(m_hideEventEntry));
			jsonObject.Put("impressionId", new LogicJSONNumber(m_impressionId));
			jsonObject.Put("visibleTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_visibleTime)));
			jsonObject.Put("startTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_startTime)));
			jsonObject.Put("endTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_endTime)));
			jsonObject.Put("visibleEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(m_visibleEndTime)));

			LogicEventEntryData eventEntryData = GetEventEntryData();

			if (eventEntryData != null)
			{
				jsonObject.Put("eventEntryName", new LogicJSONString(eventEntryData.GetName()));
			}

			if (m_notificationTid.Length != 0)
			{
				jsonObject.Put("notificationTid", new LogicJSONString(m_notificationTid));
			}

			LogicCalendarEvent.SaveFile(jsonObject, "imageFile", m_imageFile);
			LogicCalendarEvent.SaveFile(jsonObject, "scFile", m_scFile);
			LogicCalendarEvent.SaveFile(jsonObject, "localizationFile", m_localizationFile);

			if (m_functions.Size() > 0)
			{
				LogicJSONArray functionArray = new LogicJSONArray(m_functions.Size());

				for (int i = 0; i < m_functions.Size(); i++)
				{
					functionArray.Add(m_functions[i].Save());
				}

				jsonObject.Put("functions", functionArray);
			}

			if (m_targeting != null)
			{
				LogicJSONObject targetingObject = new LogicJSONObject();
				m_targeting.Save(targetingObject);
				jsonObject.Put("targeting", targetingObject);
			}

			return jsonObject;
		}

		protected static void SaveFile(LogicJSONObject jsonObject, string key, LogicCalendarFile file)
		{
			if (file != null)
			{
				jsonObject.Put(key, file.Save());
			}
		}

		protected LogicCalendarFile ParseFile(LogicJSONObject jsonObject, string key, string extension, string alternativeExtension)
		{
			LogicJSONObject fileObject = jsonObject.GetJSONObject(key);

			if (fileObject == null)
			{
				return null;
			}

			string path = LogicJSONHelper.GetString(fileObject, "Path", string.Empty, false);

			if (path.Length == 0)
			{
				RaiseFieldError(key, "Path not defined!");
				return null;
			}

			return CheckFileExtension(path, key, extension, alternativeExtension) ? new LogicCalendarFile(fileObject) : null;
		}

		private bool CheckFileExtension(string path, string key, string extension, string alternativeExtension)
		{
			int modifiers = path.IndexOf('+');
			string name = modifiers >= 0 ? path.Substring(0, modifiers) : path;

			if (name.EndsWith(extension, StringComparison.OrdinalIgnoreCase) ||
				alternativeExtension != null && name.EndsWith(alternativeExtension, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}

			RaiseFieldError(key, string.Format("File {0} does not have expected file type {1}", path, extension));
			return false;
		}

		protected void RaiseError(string message)
		{
			m_errorHandler.Error(this, message);
		}

		protected void RaiseFieldError(string field, string message)
		{
			m_errorHandler.ErrorField(this, field, message);
		}

		protected void DoAssert(bool condition, string message)
		{
			if (!condition)
			{
				RaiseError(message);
			}
		}

		protected void DoFieldAssert(bool condition, string field, string message)
		{
			if (!condition)
			{
				RaiseFieldError(field, message);
			}
		}

		public void ApplyFunctions()
		{
			for (int i = 0; i < m_functions.Size(); i++)
			{
				m_functions[i].ApplyToEvent(this);
			}
		}

		protected static int ConvertStringToTimestamp(string time, bool round)
		{
			int spliter = time.IndexOf("T");

			Debugger.DoAssert(spliter == 8, "Unable to convert time. ISO8601 expected.");
			LogicGregDate date = new LogicGregDate(LogicStringUtil.ConvertToInt(time, 0, 4),
												   LogicStringUtil.ConvertToInt(time, 4, 6),
												   LogicStringUtil.ConvertToInt(time, 6, 8));

			int totalSecs = date.GetIndex() * 86400;
			string dayTime = time.Substring(spliter + 1);

			if (dayTime.Length >= 2)
			{
				totalSecs += 3600 * LogicStringUtil.ConvertToInt(dayTime, 0, 2);
			}
			else if (round)
			{
				totalSecs += 82800;
			}

			if (dayTime.Length >= 4)
			{
				totalSecs += 60 * LogicStringUtil.ConvertToInt(dayTime, 2, 4);
			}
			else if (round)
			{
				totalSecs += 3540;
			}

			if (dayTime.Length >= 6)
			{
				totalSecs += LogicStringUtil.ConvertToInt(dayTime, 4, 6);
			}
			else if (round)
			{
				totalSecs += 59;
			}

			return totalSecs;
		}

		protected static string ConvertTimestampToString(int timestamp)
		{
			LogicGregDate gregDate = new LogicGregDate(timestamp / 86400);
			return string.Format("{0:D4}{1:D2}{2:D2}T{3:D2}{4:D2}{5:D2}.000Z", gregDate.GetYear(), gregDate.GetMonth(), gregDate.GetDay(),
								 timestamp % 86400 / 3600,
								 timestamp % 86400 % 3600 / 60,
								 timestamp % 86400 % 3600 % 60);
		}

		public virtual int GetCalendarEventType()
		{
			return LogicCalendarEvent.EVENT_TYPE_BASE;
		}

		public virtual long GetProgress()
		{
			return 0;
		}

		public virtual long GetMaximumProgress()
		{
			return 0;
		}

		public int GetId()
		{
			return m_id;
		}

		public void SetId(int value)
		{
			m_id = value;
		}

		public int GetVersion()
		{
			return m_version;
		}

		public void SetVersion(int value)
		{
			m_version = value;
		}

		public int GetStartTime()
		{
			return m_startTime;
		}

		public void SetStartTime(int value)
		{
			m_startTime = value;
		}

		public int GetEndTime()
		{
			return m_endTime;
		}

		public void SetEndTime(int value)
		{
			m_endTime = value;
		}

		public int GetVisibleTime()
		{
			return m_visibleTime;
		}

		public void SetVisibleTime(int value)
		{
			m_visibleTime = value;
		}

		public int GetVisibleEndTime()
		{
			return m_visibleEndTime;
		}

		public void SetVisibleEndTime(int value)
		{
			m_visibleEndTime = value;
		}

		public int GetVariantId()
		{
			return m_variantId;
		}

		public int GetImpressionId()
		{
			return m_impressionId;
		}

		public string GetNotificationTid()
		{
			return m_notificationTid;
		}

		public LogicCalendarFile GetImageFile()
		{
			return m_imageFile;
		}

		public LogicEventEntryData GetEventEntryData()
		{
			return HasEventEntry() ? LogicDataTables.GetEventEntryByName("CustomSCLoading", null) : null;
		}

		public LogicCalendarFile GetSCFile()
		{
			return m_scFile;
		}

		public virtual bool HasEventEntry()
		{
			return !m_hideEventEntry;
		}

		public virtual bool SupportsVisibleTime()
		{
			return true;
		}

		public virtual bool IsNeededForReplay()
		{
			return false;
		}

		public virtual void TimesChanged()
		{
			// TimesChanged.
		}

		public int GetSecondsUntilEnd(int timestamp)
		{
			return m_endTime - timestamp;
		}

		public int GetSecondsUntilStart(int timestamp)
		{
			return m_startTime - timestamp;
		}

		public bool IsVisible(int timestamp, bool useVisibleEndTime)
		{
			if (m_visibleTime == 0 || m_visibleTime > timestamp)
			{
				return false;
			}

			int endTime = useVisibleEndTime && m_visibleEndTime != 0 ? m_visibleEndTime : m_endTime;
			return endTime >= timestamp;
		}

		public bool IsActive(int timestamp)
		{
			return m_startTime <= timestamp && m_endTime >= timestamp;
		}

		public int GetNewTrainingBoostBarracksCost()
		{
			return m_newTrainingBoostBarracksCost;
		}

		public void SetNewTrainingBoostBarracksCost(int value)
		{
			m_newTrainingBoostBarracksCost = value;
		}

		public int GetNewTrainingBoostSpellCost()
		{
			return m_newTrainingBoostSpellCost;
		}

		public void SetNewTrainingBoostSpellCost(int value)
		{
			m_newTrainingBoostSpellCost = value;
		}

		public void AddBuildingBoost(LogicData data, int count)
		{
			m_buildingBoostCost.Add(new LogicDataSlot(data, count));
		}

		public int GetBuildingBoostCost(LogicBuildingData data, int upgLevel)
		{
			for (int i = 0; i < m_buildingBoostCost.Size(); i++)
			{
				LogicDataSlot slot = m_buildingBoostCost[i];

				if (slot.GetData() == data)
				{
					return slot.GetCount();
				}
			}

			return data.GetBoostCost(upgLevel);
		}

		public void AddOverridenBuildingCost(LogicData data, int cost)
		{
			m_buildingCost.Add(new LogicDataSlot(data, cost));
		}

		/// <summary>The cost is only for the copy of the building with this number, or for every copy when it is 0.</summary>
		public void SetBuildNumberForOverridenBuildingCost(LogicData data, int number)
		{
			m_buildingCostBuildNumber.Add(new LogicDataSlot(data, number));
		}

		public void AddOverridenBuildingResource(LogicData data, LogicResourceData resourceData)
		{
			m_buildingResource.Add(new LogicDataSlot(data, resourceData != null ? resourceData.GetGlobalID() : 0));
		}

		private bool IsNextCopyOverriden(LogicBuildingData data, LogicLevel level)
		{
			int number = 0;

			for (int i = 0; i < m_buildingCostBuildNumber.Size(); i++)
			{
				if (m_buildingCostBuildNumber[i].GetData() == data)
				{
					number = m_buildingCostBuildNumber[i].GetCount();
				}
			}

			return number == 0 || number == level.GetPurchasedBuildingCountPerData(data, data.GetVillageType()) + 1;
		}

		public int GetBuildingCost(LogicBuildingData data, LogicLevel level)
		{
			LogicDataSlot slot = IsNextCopyOverriden(data, level) ? LogicCalendarEvent.FindSlot(m_buildingCost, data) : null;
			return slot != null ? slot.GetCount() : 0;
		}

		public LogicResourceData GetBuildingResource(LogicBuildingData data, LogicLevel level)
		{
			LogicDataSlot slot = IsNextCopyOverriden(data, level) ? LogicCalendarEvent.FindSlot(m_buildingResource, data) : null;
			return slot != null ? (LogicResourceData)LogicDataTables.GetDataById(slot.GetCount()) : null;
		}

		private static LogicDataSlot FindSlot(LogicArrayList<LogicDataSlot> slots, LogicData data)
		{
			for (int i = 0; i < slots.Size(); i++)
			{
				if (slots[i].GetData() == data)
				{
					return slots[i];
				}
			}

			return null;
		}

		public void AddDiscountedCombatItem(LogicData data, int percent)
		{
			m_discountedCombatItems.Add(new LogicDataSlot(data, percent));
		}

		public LogicArrayList<LogicDataSlot> GetDiscountedCombatItemList()
		{
			return m_discountedCombatItems;
		}

		public void AddCombatItemTrainingTimePercent(LogicData data, int percent)
		{
			m_trainingTimePercent.Add(new LogicDataSlot(data, percent));
		}

		public LogicArrayList<LogicDataSlot> GetCombatItemTrainingTimePercents()
		{
			return m_trainingTimePercent;
		}

		public int GetTrainingTime(LogicCombatItemData data, int trainingTime)
		{
			LogicDataSlot slot = LogicCalendarEvent.FindSlot(m_trainingTimePercent, data);

			if (slot != null)
			{
				return (slot.GetCount() * trainingTime + 99) / 100;
			}

			if (data.GetVillageType() == 0)
			{
				bool spell = data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL;
				return ((spell ? m_spellBrewingTimePercent : m_troopTrainingTimePercent) * trainingTime + 99) / 100;
			}

			return trainingTime;
		}

		public void AddEnabledData(LogicData data)
		{
			m_enabledData.Add(data);
		}

		public LogicArrayList<LogicData> GetEnabledDataList()
		{
			return m_enabledData;
		}

		public virtual bool IsEnabled(LogicData data, LogicClientAvatar avatar = null, LogicLevel level = null)
		{
			if (!data.IsEnableByCalendar())
			{
				return true;
			}

			if (avatar != null && m_targeting != null && !m_targeting.Test(avatar))
			{
				return false;
			}

			return m_enabledData.IndexOf(data) != -1;
		}

		public virtual bool IsCombatItemLockedByCalendarEvent(LogicCombatItemData data, LogicLevel level)
		{
			return false;
		}

		public void AddFreeSuperLicence(LogicSuperLicenceData data)
		{
			if (m_freeSuperLicences.IndexOf(data) == -1)
			{
				m_freeSuperLicences.Add(data);
			}
		}

		public virtual bool IsFreeSuperLicenceGrantedForCombatItem(LogicCombatItemData data, LogicLevel level)
		{
			for (int i = 0; i < m_freeSuperLicences.Size(); i++)
			{
				if (m_freeSuperLicences[i].GetReplacement() == data)
				{
					return true;
				}
			}

			return false;
		}

		public virtual int GetFreeSuperLicenceGrantedForCombatItemEndTime(LogicCombatItemData data, LogicLevel level)
		{
			return IsFreeSuperLicenceGrantedForCombatItem(data, level) ? m_endTime : 0;
		}

		/// <summary>The game keeps the free troops with the discounts and never hands them out.</summary>
		public void AddFreeCombatData(LogicCombatItemData data, int count)
		{
			if (!data.IsProductionEnabled())
			{
				Debugger.Warning(data.GetName() + " cannot be produced!");
			}

			m_discountedCombatItems.Add(new LogicDataSlot(data, count));
		}

		public void AddBonusMultiplayerTroops(LogicCharacterData data, int count, int minTownHallLevel, int maxTownHallLevel)
		{
			m_bonusMultiplayerTroops.Add(new LogicCalendarBonusMultiplayerTroop(data, count, minTownHallLevel, maxTownHallLevel));
		}

		public LogicArrayList<LogicCalendarBonusMultiplayerTroop> GetBonusMultiplayerTroops()
		{
			return m_bonusMultiplayerTroops;
		}

		public void AddUseTroop(LogicCombatItemData data, int count, int ratioOfHousing, int rewardDiamonds, int rewardXp, LogicBoosterData boosterData = null,
								int boosterCount = 0)
		{
			LogicCalendarUseTroop calendarUseTroop = new LogicCalendarUseTroop(data);

			calendarUseTroop.AddParameter(count);
			calendarUseTroop.AddParameter(ratioOfHousing);
			calendarUseTroop.AddParameter(rewardDiamonds);
			calendarUseTroop.AddParameter(rewardXp);
			calendarUseTroop.SetBooster(boosterData);
			calendarUseTroop.AddParameter(boosterCount);

			m_useTroops.Add(calendarUseTroop);
		}

		/// <summary>v17.360.13 LogicCalendarEvent::addBuildingSpawnUnits (0x10079E0C0)</summary>
		public void AddBuildingSpawnUnits(LogicBuildingData building, LogicCharacterData troop, int count)
		{
			m_spawnUnitFromBuildingConf = new LogicSpawnUnitFromBuildingConf(building, troop, count, 0, 1000, false, 0);
		}

		public int GetAllianceXpMultiplier()
		{
			return m_allianceXpMultiplier;
		}

		public void SetAllianceXpMultiplier(int value)
		{
			m_allianceXpMultiplier = value;
		}

		public int GetStarBonusMultiplier()
		{
			return m_starBonusMultiplier;
		}

		public void SetStarBonusMultiplier(int value)
		{
			m_starBonusMultiplier = value;
		}

		public int GetAllianceWarWinLootMultiplier()
		{
			return m_allianceWarWinLootMultiplier;
		}

		public void SetAllianceWarWinLootMultiplier(int value)
		{
			m_allianceWarWinLootMultiplier = value;
		}

		public int GetAllianceWarDrawLootMultiplier()
		{
			return m_allianceWarDrawLootMultiplier;
		}

		public void SetAllianceWarDrawLootMultiplier(int value)
		{
			m_allianceWarDrawLootMultiplier = value;
		}

		public int GetAllianceWarLooseLootMultiplier()
		{
			return m_allianceWarLooseLootMultiplier;
		}

		public void SetAllianceWarLooseLootMultiplier(int value)
		{
			m_allianceWarLooseLootMultiplier = value;
		}

		public int GetAllianceWarWinOreMultiplier()
		{
			return m_allianceWarWinOreMultiplier;
		}

		public void SetAllianceWarWinOreMultiplier(int value)
		{
			m_allianceWarWinOreMultiplier = value;
		}

		public int GetAllianceWarDrawOreMultiplier()
		{
			return m_allianceWarDrawOreMultiplier;
		}

		public void SetAllianceWarDrawOreMultiplier(int value)
		{
			m_allianceWarDrawOreMultiplier = value;
		}

		public int GetAllianceWarLooseOreMultiplier()
		{
			return m_allianceWarLooseOreMultiplier;
		}

		public void SetAllianceWarLooseOreMultiplier(int value)
		{
			m_allianceWarLooseOreMultiplier = value;
		}

		public int GetBuilderBaseStarBonusMultiplier()
		{
			return m_builderBaseStarBonusMultiplier;
		}

		public void SetBuilderBaseStarBonusMultiplier(int value)
		{
			m_builderBaseStarBonusMultiplier = value;
		}

		public int GetHeroHealTimePercent()
		{
			return m_heroHealTimePercent;
		}

		public void SetHeroHealTimePercent(int value)
		{
			m_heroHealTimePercent = value;
		}

		public int GetTroopTrainingTimePercent()
		{
			return m_troopTrainingTimePercent;
		}

		public void SetTroopTrainingTimePercent(int value)
		{
			m_troopTrainingTimePercent = value;
		}

		public int GetSpellBrewingTimePercent()
		{
			return m_spellBrewingTimePercent;
		}

		public void SetSpellBrewingTimePercent(int value)
		{
			m_spellBrewingTimePercent = value;
		}

		public int GetBuilderUpgradeTimeDiscount()
		{
			return m_builderUpgradeTimeDiscount;
		}

		public void SetBuilderUpgradeTimeDiscount(int value)
		{
			m_builderUpgradeTimeDiscount = value;
		}

		public int GetLabResearchTimeDiscount()
		{
			return m_labResearchTimeDiscount;
		}

		public void SetLabResearchTimeDiscount(int value)
		{
			m_labResearchTimeDiscount = value;
		}

		public bool IsEqual(LogicCalendarEvent calendarEvent)
		{
			if (m_id == calendarEvent.m_id)
			{
				return m_version == calendarEvent.m_version;
			}

			return false;
		}

		public virtual void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			if (homeOwnerAvatar == null)
			{
				return;
			}

			for (int i = 0; i < m_useTroops.Size(); i++)
			{
				LogicCalendarUseTroop calendarUseTroop = m_useTroops[i];
				LogicCombatItemData data = calendarUseTroop.GetData();

				int housingSpace = data.GetHousingSpace();
				int ratioOfHousing = calendarUseTroop.GetParameter(1);
				int unitCount;
				int maxUnitCount;

				if (data.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
				{
					int totalMaxHousing = level.GetComponentManagerById(data.GetVillageType()).GetTotalMaxHousing(data.GetCombatItemType());

					unitCount = (housingSpace + 2 * (totalMaxHousing * ratioOfHousing / 100)) / (2 * housingSpace);
					maxUnitCount = totalMaxHousing / housingSpace;
				}
				else
				{
					LogicBuildingData troopHousingData = LogicDataTables.GetBuildingByName("Troop Housing", null);

					int townHallLevel = homeOwnerAvatar.GetTownHallLevel();
					int totalMaxHousing = LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(troopHousingData) *
										  troopHousingData.GetUnitStorageCapacity(troopHousingData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));

					unitCount = (int)((housingSpace * 0.5f + totalMaxHousing * ratioOfHousing / 100) / housingSpace);
					maxUnitCount = totalMaxHousing / housingSpace;

					if (data.GetUnitOfType() == 1 && !LogicCalendarEvent.IsProducedInTownHallLevel("Barrack", data, townHallLevel) ||
						data.GetUnitOfType() == 2 && !LogicCalendarEvent.IsProducedInTownHallLevel("Dark Elixir Barrack", data, townHallLevel))
					{
						LogicBuildingData allianceCastleData = LogicDataTables.GetBuildingByName("Alliance Castle", null);

						maxUnitCount = allianceCastleData.GetUnitStorageCapacity(allianceCastleData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel)) / housingSpace;
						unitCount = maxUnitCount;
					}
				}

				int eventCounter = (unitCount <= 1 ? 1 : LogicMath.Min(unitCount, maxUnitCount)) << 16;

				homeOwnerAvatar.SetCommodityCount(6, data, eventCounter);
				homeOwnerAvatar.GetChangeListener().CommodityCountChanged(6, data, eventCounter);
			}
		}

		private static bool IsProducedInTownHallLevel(string productionHouse, LogicCombatItemData data, int townHallLevel)
		{
			return LogicDataTables.GetBuildingByName(productionHouse, null).GetRequiredTownHallLevel(data.GetRequiredProductionHouseLevel()) <= townHallLevel;
		}

		public virtual void EventRefreshed(LogicAvatar homeOwnerAvatar, LogicLevel level)
		{
			// EventRefreshed.
		}

		public virtual LogicSpawnUnitFromBuildingConf GetSpawnUnitFromBuildingConf(LogicBuilding building)
		{
			// v17.360.13 LogicCalendarEvent::getSpawnUnitFromBuildingConf (0x10079E03C)
			if (building != null && m_spawnUnitFromBuildingConf != null && m_spawnUnitFromBuildingConf.GetBuilding() == building.GetBuildingData())
			{
				return m_spawnUnitFromBuildingConf;
			}

			return null;
		}

		public LogicArrayList<LogicCalendarUseTroop> GetUseTroops()
		{
			return m_useTroops;
		}

		public LogicArrayList<LogicCalendarFunction> GetFunctions()
		{
			return m_functions;
		}
	}
}