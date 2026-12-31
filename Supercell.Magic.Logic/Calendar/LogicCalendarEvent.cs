namespace Supercell.Magic.Logic.Calendar
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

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
        private readonly LogicArrayList<LogicGameObjectSign> m_gameObjectSigns = new();
        private LogicWorkerConf m_workerConf;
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
            this.m_errorHandler = new LogicCalendarErrorHandler();

            this.m_functions = new LogicArrayList<LogicCalendarFunction>();
            this.m_buildingBoostCost = new LogicArrayList<LogicDataSlot>();
            this.m_buildingCost = new LogicArrayList<LogicDataSlot>();
            this.m_buildingCostBuildNumber = new LogicArrayList<LogicDataSlot>();
            this.m_buildingResource = new LogicArrayList<LogicDataSlot>();
            this.m_discountedCombatItems = new LogicArrayList<LogicDataSlot>();
            this.m_trainingTimePercent = new LogicArrayList<LogicDataSlot>();
            this.m_useTroops = new LogicArrayList<LogicCalendarUseTroop>();
            this.m_enabledData = new LogicArrayList<LogicData>();
            this.m_freeSuperLicences = new LogicArrayList<LogicSuperLicenceData>();
            this.m_bonusMultiplayerTroops = new LogicArrayList<LogicCalendarBonusMultiplayerTroop>();

            this.m_impressionId = 1;
            this.m_allianceXpMultiplier = 1;
            this.m_allianceWarWinLootMultiplier = 1;
            this.m_allianceWarDrawLootMultiplier = 1;
            this.m_allianceWarLooseLootMultiplier = 1;
            this.m_allianceWarWinOreMultiplier = 1;
            this.m_allianceWarDrawOreMultiplier = 1;
            this.m_allianceWarLooseOreMultiplier = 1;
            this.m_starBonusMultiplier = 1;
            this.m_builderBaseStarBonusMultiplier = 1;
            this.m_heroHealTimePercent = 100;
            this.m_troopTrainingTimePercent = 100;
            this.m_spellBrewingTimePercent = 100;
            this.m_notificationTid = string.Empty;
        }

        public virtual void Destruct()
        {
            for (int i = this.m_functions.Size() - 1; i >= 0; i--)
            {
                this.m_functions[i].Destruct();
                this.m_functions.Remove(i);
            }

            this.m_buildingBoostCost.Clear();
            this.m_buildingCost.Clear();
            this.m_buildingCostBuildNumber.Clear();
            this.m_buildingResource.Clear();
            this.m_discountedCombatItems.Clear();
            this.m_trainingTimePercent.Clear();
            this.m_useTroops.Clear();
            this.m_enabledData.Clear();
            this.m_freeSuperLicences.Clear();
            this.m_bonusMultiplayerTroops.Clear();
            this.m_gameObjectSigns.Clear();
            this.m_workerConf = null;

            this.m_localizationFile = null;
            this.m_imageFile = null;
            this.m_scFile = null;
            this.m_notificationTid = string.Empty;
            this.m_spawnUnitFromBuildingConf = null;
            this.m_targeting = null;
            this.m_errorHandler = null;
        }

        public void SetErrorHandler(LogicCalendarErrorHandler errorHandler)
        {
            this.m_errorHandler = errorHandler ?? new LogicCalendarErrorHandler();
        }

        public void Init(LogicJSONObject jsonObject)
        {
            this.Load(jsonObject);
            this.ApplyFunctions();
        }

        public virtual void Load(LogicJSONObject jsonObject)
        {
            this.DoAssert(jsonObject != null, "Json cannot be null");

            this.m_grants.Clear();
            this.m_functions.Clear();
            this.m_id = LogicJSONHelper.GetInt(jsonObject, "id", -1);
            this.m_version = LogicJSONHelper.GetInt(jsonObject, "version", 0);
            this.m_variantId = LogicJSONHelper.GetInt(jsonObject, "variantId", 0);
            this.m_impressionId = LogicJSONHelper.GetInt(jsonObject, "impressionId", 1);
            this.m_eventPriority = LogicJSONHelper.GetInt(jsonObject, "eventPriority", 0);
            this.m_hideEventEntry = LogicJSONHelper.GetBool(jsonObject, "hideEventEntry");

            this.m_newTrainingBoostBarracksCost = LogicDataTables.GetGlobals().GetNewTrainingBoostBarracksCost();
            this.m_newTrainingBoostSpellCost = LogicDataTables.GetGlobals().GetNewTrainingBoostLaboratoryCost();

            this.m_imageFile = this.ParseFile(jsonObject, "imageFile", "png", "sctx");
            this.m_scFile = this.ParseFile(jsonObject, "scFile", "sc", null);
            this.m_localizationFile = this.ParseFile(jsonObject, "localizationFile", "csv", null);

            this.m_startTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "startTime"), false);
            this.m_endTime = LogicCalendarEvent.ConvertStringToTimestamp(LogicJSONHelper.GetString(jsonObject, "endTime"), true);

            bool withoutTimes = this.m_startTime == 0 && this.m_endTime == 0;

            this.DoFieldAssert(withoutTimes || this.m_startTime < this.m_endTime, "endTime", "End time must be after start time.");

            string visibleTime = LogicJSONHelper.GetString(jsonObject, "visibleTime", string.Empty, false);

            if (visibleTime.Length != 0)
            {
                this.m_visibleTime = LogicCalendarEvent.ConvertStringToTimestamp(visibleTime, false);
                this.DoFieldAssert(this.m_visibleTime == 0 || this.m_visibleTime <= this.m_startTime, "visibleTime", "Visible time must be before or at start time.");
            }
            else
            {
                this.m_visibleTime = 0;
            }

            if (!this.SupportsVisibleTime())
            {
                if (this.m_visibleTime == this.m_startTime)
                {
                    this.m_visibleTime = 0;
                }

                this.DoFieldAssert(this.m_visibleTime == 0, "visibleTime", "Visible time should not be set for this event type.");
            }

            string visibleEndTime = LogicJSONHelper.GetString(jsonObject, "visibleEndTime", string.Empty, false);

            if (visibleEndTime.Length != 0)
            {
                this.m_visibleEndTime = LogicCalendarEvent.ConvertStringToTimestamp(visibleEndTime, false);
                this.DoFieldAssert(this.m_visibleEndTime == 0 || this.m_visibleEndTime >= this.m_endTime, "visibleEndTime",
                                   "Visible end time must be after or at end time.");
            }
            else
            {
                this.m_visibleEndTime = 0;
            }

            if (this.HasEventEntry() && this.SupportsVisibleTime() && this.m_visibleTime == 0)
            {
                this.m_visibleTime = this.m_startTime;
            }

            this.m_notificationTid = LogicJSONHelper.GetString(jsonObject, "notificationTid", string.Empty, false);

            LogicJSONObject targetingObject = jsonObject.GetJSONObject("targeting");

            if (targetingObject != null)
            {
                this.m_targeting = new LogicCalendarTargeting(targetingObject);
            }

            LogicJSONArray functionArray = jsonObject.GetJSONArray("functions");

            if (functionArray != null)
            {
                for (int i = 0; i < functionArray.Size(); i++)
                {
                    this.m_functions.Add(new LogicCalendarFunction(this, i, functionArray.GetJSONObject(i), this.m_errorHandler));
                }
            }
        }

        public virtual LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("type", new LogicJSONNumber(this.GetCalendarEventType()));
            jsonObject.Put("id", new LogicJSONNumber(this.m_id));
            jsonObject.Put("version", new LogicJSONNumber(this.m_version));
            jsonObject.Put("variantId", new LogicJSONNumber(this.m_variantId));
            jsonObject.Put("eventPriority", new LogicJSONNumber(this.m_eventPriority));
            jsonObject.Put("hideEventEntry", new LogicJSONBoolean(this.m_hideEventEntry));
            jsonObject.Put("impressionId", new LogicJSONNumber(this.m_impressionId));
            jsonObject.Put("visibleTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_visibleTime)));
            jsonObject.Put("startTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_startTime)));
            jsonObject.Put("endTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_endTime)));
            jsonObject.Put("visibleEndTime", new LogicJSONString(LogicCalendarEvent.ConvertTimestampToString(this.m_visibleEndTime)));

            LogicEventEntryData eventEntryData = this.GetEventEntryData();

            if (eventEntryData != null)
            {
                jsonObject.Put("eventEntryName", new LogicJSONString(eventEntryData.GetName()));
            }

            if (this.m_notificationTid.Length != 0)
            {
                jsonObject.Put("notificationTid", new LogicJSONString(this.m_notificationTid));
            }

            LogicCalendarEvent.SaveFile(jsonObject, "imageFile", this.m_imageFile);
            LogicCalendarEvent.SaveFile(jsonObject, "scFile", this.m_scFile);
            LogicCalendarEvent.SaveFile(jsonObject, "localizationFile", this.m_localizationFile);

            if (this.m_functions.Size() > 0)
            {
                LogicJSONArray functionArray = new LogicJSONArray(this.m_functions.Size());

                for (int i = 0; i < this.m_functions.Size(); i++)
                {
                    functionArray.Add(this.m_functions[i].Save());
                }

                jsonObject.Put("functions", functionArray);
            }

            if (this.m_targeting != null)
            {
                LogicJSONObject targetingObject = new LogicJSONObject();
                this.m_targeting.Save(targetingObject);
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

        protected LogicCalendarFile ParseFile(LogicJSONObject jsonObject, string key, string extension, string alternativeExtension,
                                              string secondAlternativeExtension = null, bool allowEncryption = true)
        {
            LogicJSONObject fileObject = jsonObject.GetJSONObject(key);

            if (fileObject == null)
            {
                return null;
            }

            string path = LogicJSONHelper.GetString(fileObject, "Path", string.Empty, false);

            if (path.Length == 0)
            {
                this.RaiseFieldError(key, "Path not defined!");
                return null;
            }

            if (!this.CheckFileExtension(path, key, extension, alternativeExtension, secondAlternativeExtension))
            {
                return null;
            }

            LogicCalendarFile file = new LogicCalendarFile(fileObject);

            if (file.GetKey() == null)
            {
                if (LogicJSONHelper.GetString(fileObject, "Key", string.Empty, false).Length != 0)
                {
                    this.RaiseFieldError(key, string.Format("File {0} has an invalid encryption key", path));
                    return null;
                }
            }
            else if (!allowEncryption)
            {
                this.RaiseFieldError(key, string.Format("File {0} encryption is not allowed", path));
                return null;
            }

            return file;
        }

        private bool CheckFileExtension(string path, string key, string extension, string alternativeExtension, string secondAlternativeExtension)
        {
            int modifiers = path.IndexOf('+');
            string name = modifiers >= 0 ? path.Substring(0, modifiers) : path;

            if (name.EndsWith(extension, StringComparison.OrdinalIgnoreCase) ||
                alternativeExtension != null && name.EndsWith(alternativeExtension, StringComparison.OrdinalIgnoreCase) ||
                secondAlternativeExtension != null && name.EndsWith(secondAlternativeExtension, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (alternativeExtension != null)
            {
                extension += " or " + alternativeExtension;
            }

            if (secondAlternativeExtension != null)
            {
                extension += " or " + secondAlternativeExtension;
            }

            this.RaiseFieldError(key, string.Format("File {0} does not have expected file type {1}", path, extension));
            return false;
        }

        protected void RaiseError(string message)
        {
            this.m_errorHandler.Error(this, message);
        }

        protected void RaiseFieldError(string field, string message)
        {
            this.m_errorHandler.ErrorField(this, field, message);
        }

        protected LogicData LoadFieldData(LogicJSONObject jsonObject, string key, string field)
        {
            int id = LogicJSONHelper.GetInt(jsonObject, key, -1);

            if (id <= 0)
            {
                this.RaiseFieldError(field, "Unable to load data. key: " + key);
                return null;
            }

            LogicData data = LogicDataTables.GetDataById(id);

            if (data == null)
            {
                this.m_errorHandler.WarningField(this, field, string.Format("Unable to find data by id {0}. key: {1}", id, key));
            }

            return data;
        }

        protected void DoAssert(bool condition, string message)
        {
            if (!condition)
            {
                this.RaiseError(message);
            }
        }

        protected void DoFieldAssert(bool condition, string field, string message)
        {
            if (!condition)
            {
                this.RaiseFieldError(field, message);
            }
        }

        public void ApplyFunctions()
        {
            for (int i = 0; i < this.m_functions.Size(); i++)
            {
                this.m_functions[i].ApplyToEvent(this);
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
            return this.m_id;
        }

        public void SetId(int value)
        {
            this.m_id = value;
        }

        public int GetVersion()
        {
            return this.m_version;
        }

        public void SetVersion(int value)
        {
            this.m_version = value;
        }

        public int GetStartTime()
        {
            return this.m_startTime;
        }

        public void SetStartTime(int value)
        {
            this.m_startTime = value;
        }

        public int GetEndTime()
        {
            return this.m_endTime;
        }

        public void SetEndTime(int value)
        {
            this.m_endTime = value;
        }

        public int GetVisibleTime()
        {
            return this.m_visibleTime;
        }

        public void SetVisibleTime(int value)
        {
            this.m_visibleTime = value;
        }

        public int GetVisibleEndTime()
        {
            return this.m_visibleEndTime;
        }

        public void SetVisibleEndTime(int value)
        {
            this.m_visibleEndTime = value;
        }

        public int GetVariantId()
        {
            return this.m_variantId;
        }

        public int GetImpressionId()
        {
            return this.m_impressionId;
        }

        public string GetNotificationTid()
        {
            return this.m_notificationTid;
        }

        public LogicCalendarFile GetImageFile()
        {
            return this.m_imageFile;
        }

        public LogicEventEntryData GetEventEntryData()
        {
            return this.HasEventEntry() ? LogicDataTables.GetEventEntryByName("CustomSCLoading", null) : null;
        }

        public LogicCalendarFile GetLocalizationFile()
        {
            return this.m_localizationFile;
        }

        public LogicCalendarFile GetSCFile()
        {
            return this.m_scFile;
        }

        public virtual bool HasEventEntry()
        {
            return !this.m_hideEventEntry;
        }

        public virtual bool SupportsVisibleTime()
        {
            return true;
        }

        public virtual LogicJSONArray GetBattleOptionsSlots(int pull) => null;

        public virtual int GetBattleOptionPercentIncrease(int matchType, LogicBattleLog battleLog) => 0;

        public virtual int GetResourceCap(LogicResourceData resource) => -1;

        public virtual bool IsBattleOptionRecommended(LogicBattleOption option, LogicClientAvatar player) => option.IsRecommended();

        public virtual bool IsNeededForReplay()
        {
            for (int i = 0; i < this.m_functions.Size(); i++)
                if (this.m_functions[i].GetName() == "EnableHero")
                    return true;
            return false;
        }

        public virtual void TimesChanged()
        {
            // TimesChanged.
        }

        public int GetSecondsUntilEnd(int timestamp)
        {
            return this.m_endTime - timestamp;
        }

        public int GetSecondsUntilStart(int timestamp)
        {
            return this.m_startTime - timestamp;
        }

        public bool IsVisible(int timestamp, bool useVisibleEndTime)
        {
            if (this.m_visibleTime == 0 || this.m_visibleTime > timestamp)
            {
                return false;
            }

            int endTime = useVisibleEndTime && this.m_visibleEndTime != 0 ? this.m_visibleEndTime : this.m_endTime;
            return endTime >= timestamp;
        }

        public bool IsActive(int timestamp)
        {
            return this.m_startTime <= timestamp && this.m_endTime >= timestamp;
        }

        public int GetNewTrainingBoostBarracksCost()
        {
            return this.m_newTrainingBoostBarracksCost;
        }

        public void SetNewTrainingBoostBarracksCost(int value)
        {
            this.m_newTrainingBoostBarracksCost = value;
        }

        public int GetNewTrainingBoostSpellCost()
        {
            return this.m_newTrainingBoostSpellCost;
        }

        public void SetNewTrainingBoostSpellCost(int value)
        {
            this.m_newTrainingBoostSpellCost = value;
        }

        public void AddBuildingBoost(LogicData data, int count)
        {
            this.m_buildingBoostCost.Add(new LogicDataSlot(data, count));
        }

        public int GetBuildingBoostCost(LogicBuildingData data, int upgLevel)
        {
            for (int i = 0; i < this.m_buildingBoostCost.Size(); i++)
            {
                LogicDataSlot slot = this.m_buildingBoostCost[i];

                if (slot.GetData() == data)
                {
                    return slot.GetCount();
                }
            }

            return data.GetBoostCost(upgLevel);
        }

        public void AddOverridenBuildingCost(LogicData data, int cost)
        {
            this.m_buildingCost.Add(new LogicDataSlot(data, cost));
        }

        public void SetBuildNumberForOverridenBuildingCost(LogicData data, int number)
        {
            this.m_buildingCostBuildNumber.Add(new LogicDataSlot(data, number));
        }

        public void AddOverridenBuildingResource(LogicData data, LogicResourceData resourceData)
        {
            this.m_buildingResource.Add(new LogicDataSlot(data, resourceData != null ? resourceData.GetGlobalID() : 0));
        }

        private bool IsNextCopyOverriden(LogicBuildingData data, LogicLevel level)
        {
            int number = 0;

            for (int i = 0; i < this.m_buildingCostBuildNumber.Size(); i++)
            {
                if (this.m_buildingCostBuildNumber[i].GetData() == data)
                {
                    number = this.m_buildingCostBuildNumber[i].GetCount();
                }
            }

            return number == 0 || number == level.GetPurchasedBuildingCountPerData(data, data.GetVillageType()) + 1;
        }

        public int GetBuildingCost(LogicBuildingData data, LogicLevel level)
        {
            LogicDataSlot slot = this.IsNextCopyOverriden(data, level) ? LogicCalendarEvent.FindSlot(this.m_buildingCost, data) : null;
            return slot != null ? slot.GetCount() : 0;
        }

        public LogicResourceData GetBuildingResource(LogicBuildingData data, LogicLevel level)
        {
            LogicDataSlot slot = this.IsNextCopyOverriden(data, level) ? LogicCalendarEvent.FindSlot(this.m_buildingResource, data) : null;
            return slot != null ? (LogicResourceData) LogicDataTables.GetDataById(slot.GetCount()) : null;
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
            this.m_discountedCombatItems.Add(new LogicDataSlot(data, percent));
        }

        public LogicArrayList<LogicDataSlot> GetDiscountedCombatItemList()
        {
            return this.m_discountedCombatItems;
        }

        public void AddCombatItemTrainingTimePercent(LogicData data, int percent)
        {
            this.m_trainingTimePercent.Add(new LogicDataSlot(data, percent));
        }

        public LogicArrayList<LogicDataSlot> GetCombatItemTrainingTimePercents()
        {
            return this.m_trainingTimePercent;
        }

        public int GetTrainingTime(LogicCombatItemData data, int trainingTime)
        {
            LogicDataSlot slot = LogicCalendarEvent.FindSlot(this.m_trainingTimePercent, data);

            if (slot != null)
            {
                return (slot.GetCount() * trainingTime + 99) / 100;
            }

            if (data.GetVillageType() == 0)
            {
                bool spell = data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL;
                return ((spell ? this.m_spellBrewingTimePercent : this.m_troopTrainingTimePercent) * trainingTime + 99) / 100;
            }

            return trainingTime;
        }

        public void SetWorkerConf(LogicWorkerConf worker) => this.m_workerConf = worker;
        public LogicWorkerConf GetWorkerConf() => this.m_workerConf;

        public void AddGameObjectSign(LogicGameObjectData data)
        {
            this.m_gameObjectSigns.Add(new LogicGameObjectSign(data, this));
        }

        public LogicGameObjectSign GetGameObjectSign(LogicGameObjectData data)
        {
            for (int i = 0; i < this.m_gameObjectSigns.Size(); i++)
                if (this.m_gameObjectSigns[i].GetData() == data)
                    return this.m_gameObjectSigns[i];
            return null;
        }

        public void AddEnabledData(LogicData data)
        {
            this.m_enabledData.Add(data);
        }

        public LogicArrayList<LogicData> GetEnabledDataList()
        {
            return this.m_enabledData;
        }

        public virtual bool IsEnabled(LogicData data, LogicClientAvatar avatar = null, LogicLevel level = null)
        {
            if (!data.IsEnableByCalendar())
            {
                return true;
            }

            if (avatar != null && this.m_targeting != null && !this.m_targeting.Test(avatar))
            {
                return false;
            }

            return this.m_enabledData.IndexOf(data) != -1;
        }

        public virtual bool IsCombatItemLockedByCalendarEvent(LogicCombatItemData data, LogicLevel level)
        {
            return false;
        }

        public void AddFreeSuperLicence(LogicSuperLicenceData data)
        {
            if (this.m_freeSuperLicences.IndexOf(data) == -1)
            {
                this.m_freeSuperLicences.Add(data);
            }
        }

        public virtual bool IsFreeSuperLicenceGrantedForCombatItem(LogicCombatItemData data, LogicLevel level)
        {
            for (int i = 0; i < this.m_freeSuperLicences.Size(); i++)
            {
                if (this.m_freeSuperLicences[i].GetReplacement() == data)
                {
                    return true;
                }
            }

            return false;
        }

        public virtual int GetFreeSuperLicenceGrantedForCombatItemEndTime(LogicCombatItemData data, LogicLevel level)
        {
            return this.IsFreeSuperLicenceGrantedForCombatItem(data, level) ? this.m_endTime : 0;
        }

        public void AddFreeCombatData(LogicCombatItemData data, int count)
        {
            if (!data.IsProductionEnabled())
            {
                Debugger.Warning(data.GetName() + " cannot be produced!");
            }

            this.m_discountedCombatItems.Add(new LogicDataSlot(data, count));
        }

        public void AddBonusMultiplayerTroops(LogicCombatItemData data, int count, int minTownHallLevel, int maxTownHallLevel)
        {
            this.m_bonusMultiplayerTroops.Add(new LogicCalendarBonusMultiplayerTroop(data, count, minTownHallLevel, maxTownHallLevel));
        }

        public LogicArrayList<LogicCalendarBonusMultiplayerTroop> GetBonusMultiplayerTroops()
        {
            return this.m_bonusMultiplayerTroops;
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

            this.m_useTroops.Add(calendarUseTroop);
        }

        public void AddBuildingSpawnUnits(LogicBuildingData building, LogicCharacterData troop, int count)
        {
            this.m_spawnUnitFromBuildingConf = new LogicSpawnUnitFromBuildingConf(building, troop, count, 0, 1000, false, 0);
        }

        public int GetAllianceXpMultiplier()
        {
            return this.m_allianceXpMultiplier;
        }

        public void SetAllianceXpMultiplier(int value)
        {
            this.m_allianceXpMultiplier = value;
        }

        public int GetStarBonusMultiplier()
        {
            return this.m_starBonusMultiplier;
        }

        public void SetStarBonusMultiplier(int value)
        {
            this.m_starBonusMultiplier = value;
        }

        public int GetAllianceWarWinLootMultiplier()
        {
            return this.m_allianceWarWinLootMultiplier;
        }

        public void SetAllianceWarWinLootMultiplier(int value)
        {
            this.m_allianceWarWinLootMultiplier = value;
        }

        public int GetAllianceWarDrawLootMultiplier()
        {
            return this.m_allianceWarDrawLootMultiplier;
        }

        public void SetAllianceWarDrawLootMultiplier(int value)
        {
            this.m_allianceWarDrawLootMultiplier = value;
        }

        public int GetAllianceWarLooseLootMultiplier()
        {
            return this.m_allianceWarLooseLootMultiplier;
        }

        public void SetAllianceWarLooseLootMultiplier(int value)
        {
            this.m_allianceWarLooseLootMultiplier = value;
        }

        public int GetAllianceWarWinOreMultiplier()
        {
            return this.m_allianceWarWinOreMultiplier;
        }

        public void SetAllianceWarWinOreMultiplier(int value)
        {
            this.m_allianceWarWinOreMultiplier = value;
        }

        public int GetAllianceWarDrawOreMultiplier()
        {
            return this.m_allianceWarDrawOreMultiplier;
        }

        public void SetAllianceWarDrawOreMultiplier(int value)
        {
            this.m_allianceWarDrawOreMultiplier = value;
        }

        public int GetAllianceWarLooseOreMultiplier()
        {
            return this.m_allianceWarLooseOreMultiplier;
        }

        public void SetAllianceWarLooseOreMultiplier(int value)
        {
            this.m_allianceWarLooseOreMultiplier = value;
        }

        public int GetBuilderBaseStarBonusMultiplier()
        {
            return this.m_builderBaseStarBonusMultiplier;
        }

        public void SetBuilderBaseStarBonusMultiplier(int value)
        {
            this.m_builderBaseStarBonusMultiplier = value;
        }

        public int GetHeroHealTimePercent()
        {
            return this.m_heroHealTimePercent;
        }

        public void SetHeroHealTimePercent(int value)
        {
            this.m_heroHealTimePercent = value;
        }

        public int GetTroopTrainingTimePercent()
        {
            return this.m_troopTrainingTimePercent;
        }

        public void SetTroopTrainingTimePercent(int value)
        {
            this.m_troopTrainingTimePercent = value;
        }

        public int GetSpellBrewingTimePercent()
        {
            return this.m_spellBrewingTimePercent;
        }

        public void SetSpellBrewingTimePercent(int value)
        {
            this.m_spellBrewingTimePercent = value;
        }

        public int GetBuilderUpgradeTimeDiscount()
        {
            return this.m_builderUpgradeTimeDiscount;
        }

        public void SetBuilderUpgradeTimeDiscount(int value)
        {
            this.m_builderUpgradeTimeDiscount = value;
        }

        public int GetLabResearchTimeDiscount()
        {
            return this.m_labResearchTimeDiscount;
        }

        public void SetLabResearchTimeDiscount(int value)
        {
            this.m_labResearchTimeDiscount = value;
        }

        public bool IsEqual(LogicCalendarEvent calendarEvent)
        {
            if (this.m_id == calendarEvent.m_id)
            {
                return this.m_version == calendarEvent.m_version;
            }

            return false;
        }

        public virtual void EventStarted(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            if (homeOwnerAvatar == null)
            {
                return;
            }

            for (int i = 0; i < this.m_useTroops.Size(); i++)
            {
                LogicCalendarUseTroop calendarUseTroop = this.m_useTroops[i];
                LogicCombatItemData data = calendarUseTroop.GetData();

                int housingSpace = LogicGamePlayUtil.GetHousingSpace(data, homeOwnerAvatar.GetUnitUpgradeLevel(data));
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
                    LogicBuildingData troopHousingData = LogicDataTables.GetBuildingByName("Army Camp", null) ??
                                                         LogicDataTables.GetBuildingByName("Troop Housing", null);

                    int townHallLevel = homeOwnerAvatar.GetTownHallLevel();
                    int totalMaxHousing = LogicDataTables.GetTownHallLevel(townHallLevel).GetUnlockedBuildingCount(troopHousingData) *
                                          troopHousingData.GetUnitStorageCapacity(troopHousingData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel));

                    unitCount = (int) ((housingSpace * 0.5f + totalMaxHousing * ratioOfHousing / 100) / housingSpace);
                    maxUnitCount = totalMaxHousing / housingSpace;

                    LogicBuildingData productionHouseData = data.GetProductionHouseData();

                    if (productionHouseData != null && data.GetRequiredProductionHouseLevel() >= 0 &&
                        productionHouseData.GetRequiredTownHallLevel(data.GetRequiredProductionHouseLevel()) > townHallLevel)
                    {
                        LogicBuildingData allianceCastleData = LogicDataTables.GetAllianceCastleData();

                        maxUnitCount = allianceCastleData.GetUnitStorageCapacity(allianceCastleData.GetMaxUpgradeLevelForTownHallLevel(townHallLevel)) / housingSpace;
                        unitCount = maxUnitCount;
                    }
                }

                int eventCounter = (unitCount <= 1 ? 1 : LogicMath.Min(unitCount, maxUnitCount)) << 16;

                homeOwnerAvatar.SetCommodityCount(6, data, eventCounter);
                homeOwnerAvatar.GetChangeListener().CommodityCountChanged(6, data, eventCounter);
            }
        }

        public virtual void EventRefreshed(LogicAvatar homeOwnerAvatar, LogicLevel level)
        {
            // EventRefreshed.
        }

        public virtual LogicSpawnUnitFromBuildingConf GetSpawnUnitFromBuildingConf(LogicBuilding building)
        {
            if (building != null && this.m_spawnUnitFromBuildingConf != null && this.m_spawnUnitFromBuildingConf.GetBuilding() == building.GetBuildingData())
            {
                return this.m_spawnUnitFromBuildingConf;
            }

            return null;
        }

        public LogicArrayList<LogicCalendarUseTroop> GetUseTroops()
        {
            return this.m_useTroops;
        }

        public LogicArrayList<LogicCalendarFunction> GetFunctions()
        {
            return this.m_functions;
        }

        public virtual bool CanClaimTrack(LogicLevel level, int trackId) => true;

        internal virtual string GetGameEvent() => null;

        private readonly System.Collections.Generic.List<(LogicExpendableCombatItemData Data, int Amount, int Minutes, bool Auto)> m_grants = new();

        internal void AddExpendable(LogicCombatItemData combatItem, int amount, int minutes, bool auto)
        {
            if (combatItem == null)
                return;
            var rows = LogicDataTables.GetTable(LogicDataType.EXPENDABLE_COMBAT_ITEM);
            for (int i = 0; i < rows.GetItemCount(); i++)
                if (rows.GetItemAt(i) is LogicExpendableCombatItemData row && row.GetCombatItem() == combatItem)
                {
                    this.m_grants.Add((row, amount, minutes, auto));
                    return;
                }
        }

        internal bool HasExpendable(int globalId) => this.m_grants.Exists(grant => grant.Data.GetGlobalID() == globalId);

        internal int ActivateExpendable(LogicLevel level, int globalId)
        {
            var grant = this.m_grants.Find(row => row.Data.GetGlobalID() == globalId);
            if (grant.Data == null || grant.Auto)
                return -2;
            return level.GetExpendableCombatItemManager().ClaimGrant(this, grant.Data, grant.Amount);
        }

        internal virtual bool IsCurrentPass(LogicLevel level) => false;
        internal virtual int PurchaseTier(int eventId, int tier) => 2;

        internal void RefreshExpendables(Manager.LogicExpendableCombatItemManager manager, int now, bool loading)
        {
            foreach (var grant in this.m_grants)
                manager.RefreshGrant(this, grant.Data, grant.Amount, grant.Minutes, grant.Auto, now, loading);
        }
    }
}
