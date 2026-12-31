namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventVillageBackground : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 18;

        private LogicVillageBackgroundData m_villageBackground;
        private bool m_isFree;
        private LogicJSONArray m_clickables;
        private bool m_nightMode;
        private bool m_update;
        private string m_foregroundExportName;
        private string m_backgroundExportName;
        private string m_additiveLayerExportName;
        private string m_topLayerExportName;
        private string m_tid;
        private string m_makeCreator;
        private int m_homeType;
        private int m_requiredTHLevel;
        private int m_maxZoom;
        private int m_cameraHideGameObjectHudZoomLevel;
        private bool m_isLarge;
        private LogicCalendarFile m_sceneryScFile;
        private LogicCalendarFile m_baseScFile;
        private LogicCalendarFile m_buildingBasesScFile;
        private LogicCalendarFile m_iconFile;
        private LogicCalendarFile m_animatedIconScFile;
        private string m_animatedIconExportName;
        private LogicCalendarFile m_thumbnailFile;
        private LogicCalendarFile m_musicFile;
        private LogicCalendarFile m_enterAnimScFile;
        private string m_enterAnimExportName;
        private string m_enterAnimEffectName;

        private readonly LogicArrayList<string> m_parallaxLayers = new LogicArrayList<string>();
        private readonly LogicArrayList<int> m_parallaxStrengths = new LogicArrayList<int>();
        private readonly LogicArrayList<string> m_clanBadgeClips = new LogicArrayList<string>();
        private readonly LogicArrayList<LogicVillageObjectLocatorData> m_villageObjectLocators = new LogicArrayList<LogicVillageObjectLocatorData>();
        private readonly LogicArrayList<string> m_components = new LogicArrayList<string>();
        private readonly LogicArrayList<string> m_clickableTriggerInstanceNames = new LogicArrayList<string>();
        private readonly LogicArrayList<int> m_clickableGroups = new LogicArrayList<int>();
        private readonly LogicArrayList<string> m_clickableSpawnInstanceNames = new LogicArrayList<string>();
        private readonly LogicArrayList<LogicCalendarFile> m_clickableSwfs = new LogicArrayList<LogicCalendarFile>();
        private readonly LogicArrayList<string> m_clickableExportNames = new LogicArrayList<string>();
        private readonly LogicArrayList<string> m_clickableSfxs = new LogicArrayList<string>();
        private readonly LogicArrayList<int> m_clickableSfxVolumes = new LogicArrayList<int>();

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            this.m_villageBackground =
                LogicJSONHelper.GetDataFromObject(jsonObject, "villageBackground", LogicDataType.VILLAGE_BACKGROUND, null) as LogicVillageBackgroundData;
            this.m_isFree = LogicJSONHelper.GetBool(jsonObject, "isFree");
            this.m_nightMode = LogicJSONHelper.GetBool(jsonObject, "nightMode");
            this.m_update = LogicJSONHelper.GetBool(jsonObject, "update");
            this.m_foregroundExportName = LogicJSONHelper.GetString(jsonObject, "foregroundExportName", string.Empty, false);
            this.m_backgroundExportName = LogicJSONHelper.GetString(jsonObject, "backgroundExportName", string.Empty, false);
            this.m_additiveLayerExportName = LogicJSONHelper.GetString(jsonObject, "additiveLayerExportName", string.Empty, false);
            this.m_topLayerExportName = LogicJSONHelper.GetString(jsonObject, "topLayerExportName", string.Empty, false);
            this.m_tid = LogicJSONHelper.GetString(jsonObject, "tid", string.Empty, false);
            this.m_makeCreator = LogicJSONHelper.GetString(jsonObject, "makeCreator", string.Empty, false);
            this.m_homeType = LogicJSONHelper.GetInt(jsonObject, "homeType", 0);
            this.m_requiredTHLevel = LogicJSONHelper.GetInt(jsonObject, "requiredTHLevel", 0) - 1;
            this.m_maxZoom = LogicJSONHelper.GetInt(jsonObject, "maxZoom", 0);
            this.m_cameraHideGameObjectHudZoomLevel = LogicJSONHelper.GetInt(jsonObject, "cameraHideGameObjectHudZoomLevel", 0);
            this.m_isLarge = LogicJSONHelper.GetBool(jsonObject, "isLarge");
            this.m_sceneryScFile = this.ParseFile(jsonObject, "sceneryScFile", "sc", null);
            this.m_baseScFile = this.ParseFile(jsonObject, "baseScFile", "sc", null);
            this.m_buildingBasesScFile = this.ParseFile(jsonObject, "buildingBasesScFile", "sc", null);
            this.m_iconFile = this.ParseFile(jsonObject, "iconFile", "ktx", "sctx");
            this.m_animatedIconScFile = this.ParseFile(jsonObject, "animatedIconScFile", "sc", null);
            this.m_animatedIconExportName = LogicJSONHelper.GetString(jsonObject, "animatedIconExportName", string.Empty, false);
            this.DoFieldAssert((this.m_animatedIconScFile != null) == (this.m_animatedIconExportName.Length != 0), "animatedIconExportName",
                               "animatedIconScFile and animatedIconExportName must be both set or both unset.");
            this.m_thumbnailFile = this.ParseFile(jsonObject, "thumbnailFile", "ktx", "sctx");
            this.m_musicFile = this.ParseFile(jsonObject, "musicFile", "ogg", null);
            this.m_enterAnimScFile = this.ParseFile(jsonObject, "enterAnimScFile", "sc", null);
            this.m_enterAnimExportName = LogicJSONHelper.GetString(jsonObject, "enterAnimExportName", string.Empty, false);
            this.m_enterAnimEffectName = LogicJSONHelper.GetString(jsonObject, "enterAnimEffectName", string.Empty, false);
            this.DoFieldAssert((this.m_enterAnimScFile != null) == (this.m_enterAnimExportName.Length != 0), "enterAnimExportName",
                               "enterAnimScFile and enterAnimExportName must be both set or both unset.");

            this.LoadParallaxLayers(jsonObject.GetJSONArray("parallaxLayers"));
            LogicCalendarEventVillageBackground.LoadStrings(jsonObject.GetJSONArray("clanBadgeClips"), this.m_clanBadgeClips);
            this.LoadVillageObjectLocators(jsonObject.GetJSONArray("villageObjectLocators"));
            LogicCalendarEventVillageBackground.LoadStrings(jsonObject.GetJSONArray("components"), this.m_components);
            this.m_clickables = jsonObject.GetJSONArray("clickables");
            this.LoadClickables(this.m_clickables);

            this.Validate();
        }

        private void Validate()
        {
            if (this.m_villageBackground == null)
            {
                this.RaiseFieldError("villageBackground", "Missing village background object");
            }
            else if (this.m_foregroundExportName.Length == 0 && this.m_backgroundExportName.Length == 0)
            {
                this.RaiseFieldError("foregroundExportName", "Either foreground or background export name must be specified");
            }
            else if (this.m_homeType < LogicVillageBackgroundData.HOME_TYPE_HOME || this.m_homeType > LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
            {
                this.RaiseFieldError("homeType", "Incorrect home type");
            }
            else if (!this.m_villageBackground.IsEnableByCalendar() && this.m_villageBackground.GetHomeType() != this.m_homeType)
            {
                this.RaiseFieldError("homeType", "Home type does not match the replaced data");
            }
            else
            {
                this.DoFieldAssert(this.m_update != this.m_villageBackground.IsEnableByCalendar(), "update",
                                   "Check update if you want to update and existing scenery");
            }

            for (int i = 0; i < this.m_villageObjectLocators.Size(); i++)
            {
                this.DoFieldAssert(this.m_villageObjectLocators[i].GetVillageObjectData() != null, "villageObjectLocators", "Invalid Village Object");
                this.DoFieldAssert(this.m_villageObjectLocators[i].GetLocator().Length != 0, "villageObjectLocators", "Missing locator");
            }
        }

        private void LoadParallaxLayers(LogicJSONArray layerArray)
        {
            for (int i = 0; layerArray != null && i < layerArray.Size(); i++)
            {
                LogicJSONObject layerObject = layerArray.GetJSONObject(i);
                string layer = LogicJSONHelper.GetString(layerObject, "layer", string.Empty, false);

                if (layer.Length != 0)
                {
                    this.m_parallaxLayers.Add(layer);
                    this.m_parallaxStrengths.Add(LogicJSONHelper.GetInt(layerObject, "strength", 0));
                }
            }
        }

        private void LoadVillageObjectLocators(LogicJSONArray locatorArray)
        {
            for (int i = 0; locatorArray != null && i < locatorArray.Size(); i++)
            {
                LogicVillageObjectLocatorData locator = new LogicVillageObjectLocatorData();
                locator.Load(locatorArray.GetJSONObject(i));
                this.m_villageObjectLocators.Add(locator);
            }
        }

        private void LoadClickables(LogicJSONArray clickableArray)
        {
            for (int i = 0; clickableArray != null && i < clickableArray.Size(); i++)
            {
                LogicJSONObject clickableObject = clickableArray.GetJSONObject(i);

                if (clickableObject == null || clickableObject.Get("sceneryClickable") != null)
                    continue;
                this.m_clickableTriggerInstanceNames.Add(LogicJSONHelper.GetString(clickableObject, "triggerInstanceName", string.Empty, false));
                this.m_clickableGroups.Add(LogicJSONHelper.GetInt(clickableObject, "group", 0));
                this.m_clickableSpawnInstanceNames.Add(LogicJSONHelper.GetString(clickableObject, "spawnInstanceName", string.Empty, false));
                this.m_clickableSwfs.Add(this.ParseFile(clickableObject, "swf", "sc", null));
                this.m_clickableExportNames.Add(LogicJSONHelper.GetString(clickableObject, "exportName", string.Empty, false));
                this.m_clickableSfxs.Add(LogicJSONHelper.GetString(clickableObject, "sfx", string.Empty, false));
                this.m_clickableSfxVolumes.Add(LogicJSONHelper.GetInt(clickableObject, "sfxVolume", 0));
                this.DoFieldAssert(this.m_clickableGroups[this.m_clickableGroups.Size() - 1] >= 0 && this.m_clickableGroups[this.m_clickableGroups.Size() - 1] <= 10, "group", "Group must be between 0 and 10.");
            }
        }

        private static void LoadStrings(LogicJSONArray stringArray, LogicArrayList<string> values)
        {
            for (int i = 0; stringArray != null && i < stringArray.Size(); i++)
            {
                string value = stringArray.GetJSONString(i)?.GetStringValue();

                if (!string.IsNullOrEmpty(value))
                {
                    values.Add(value);
                }
            }
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            if (this.m_villageBackground != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "villageBackground", this.m_villageBackground);
            }

            LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "isFree", this.m_isFree);
            LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "nightMode", this.m_nightMode);
            LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "update", this.m_update);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "foregroundExportName", this.m_foregroundExportName);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "backgroundExportName", this.m_backgroundExportName);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "additiveLayerExportName", this.m_additiveLayerExportName);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "topLayerExportName", this.m_topLayerExportName);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "tid", this.m_tid);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "makeCreator", this.m_makeCreator);
            LogicCalendarEventVillageBackground.SaveNumber(jsonObject, "homeType", this.m_homeType);

            if (this.m_requiredTHLevel >= 1)
            {
                jsonObject.Put("requiredTHLevel", new LogicJSONNumber(this.m_requiredTHLevel + 1));
            }

            LogicCalendarEventVillageBackground.SaveNumber(jsonObject, "maxZoom", this.m_maxZoom);
            LogicCalendarEventVillageBackground.SaveNumber(jsonObject, "cameraHideGameObjectHudZoomLevel", this.m_cameraHideGameObjectHudZoomLevel);
            LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "isLarge", this.m_isLarge);
            LogicCalendarEvent.SaveFile(jsonObject, "sceneryScFile", this.m_sceneryScFile);
            LogicCalendarEvent.SaveFile(jsonObject, "baseScFile", this.m_baseScFile);
            LogicCalendarEvent.SaveFile(jsonObject, "buildingBasesScFile", this.m_buildingBasesScFile);
            LogicCalendarEvent.SaveFile(jsonObject, "iconFile", this.m_iconFile);
            LogicCalendarEvent.SaveFile(jsonObject, "animatedIconScFile", this.m_animatedIconScFile);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "animatedIconExportName", this.m_animatedIconExportName);
            LogicCalendarEvent.SaveFile(jsonObject, "thumbnailFile", this.m_thumbnailFile);
            LogicCalendarEvent.SaveFile(jsonObject, "musicFile", this.m_musicFile);
            LogicCalendarEvent.SaveFile(jsonObject, "enterAnimScFile", this.m_enterAnimScFile);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "enterAnimExportName", this.m_enterAnimExportName);
            LogicCalendarEventVillageBackground.SaveString(jsonObject, "enterAnimEffectName", this.m_enterAnimEffectName);

            this.SaveParallaxLayers(jsonObject);
            LogicCalendarEventVillageBackground.SaveStrings(jsonObject, "clanBadgeClips", this.m_clanBadgeClips);
            this.SaveVillageObjectLocators(jsonObject);
            LogicCalendarEventVillageBackground.SaveStrings(jsonObject, "components", this.m_components);
            if (this.m_clickables != null)
                jsonObject.Put("clickables", this.m_clickables);
            else
                this.SaveClickables(jsonObject);

            return jsonObject;
        }

        private void SaveParallaxLayers(LogicJSONObject jsonObject)
        {
            if (this.m_parallaxLayers.Size() > 0)
            {
                LogicJSONArray layerArray = new LogicJSONArray(this.m_parallaxLayers.Size());

                for (int i = 0; i < this.m_parallaxLayers.Size(); i++)
                {
                    LogicJSONObject layerObject = new LogicJSONObject();
                    layerObject.Put("layer", new LogicJSONString(this.m_parallaxLayers[i]));
                    layerObject.Put("strength", new LogicJSONNumber(this.m_parallaxStrengths[i]));
                    layerArray.Add(layerObject);
                }

                jsonObject.Put("parallaxLayers", layerArray);
            }
        }

        private void SaveVillageObjectLocators(LogicJSONObject jsonObject)
        {
            if (this.m_villageObjectLocators.Size() > 0)
            {
                LogicJSONArray locatorArray = new LogicJSONArray(this.m_villageObjectLocators.Size());

                for (int i = 0; i < this.m_villageObjectLocators.Size(); i++)
                {
                    locatorArray.Add(this.m_villageObjectLocators[i].Save());
                }

                jsonObject.Put("villageObjectLocators", locatorArray);
            }
        }

        private void SaveClickables(LogicJSONObject jsonObject)
        {
            if (this.m_clickableGroups.Size() > 0)
            {
                LogicJSONArray clickableArray = new LogicJSONArray(this.m_clickableGroups.Size());

                for (int i = 0; i < this.m_clickableGroups.Size(); i++)
                {
                    LogicJSONObject clickableObject = new LogicJSONObject();
                    clickableObject.Put("triggerInstanceName", new LogicJSONString(this.m_clickableTriggerInstanceNames[i]));
                    clickableObject.Put("group", new LogicJSONNumber(this.m_clickableGroups[i]));
                    clickableObject.Put("spawnInstanceName", new LogicJSONString(this.m_clickableSpawnInstanceNames[i]));
                    LogicCalendarEvent.SaveFile(clickableObject, "swf", this.m_clickableSwfs[i]);
                    clickableObject.Put("exportName", new LogicJSONString(this.m_clickableExportNames[i]));
                    clickableObject.Put("sfx", new LogicJSONString(this.m_clickableSfxs[i]));
                    clickableObject.Put("sfxVolume", new LogicJSONNumber(this.m_clickableSfxVolumes[i]));
                    clickableArray.Add(clickableObject);
                }

                jsonObject.Put("clickables", clickableArray);
            }
        }

        private static void SaveStrings(LogicJSONObject jsonObject, string key, LogicArrayList<string> values)
        {
            if (values.Size() > 0)
            {
                LogicJSONArray stringArray = new LogicJSONArray(values.Size());

                for (int i = 0; i < values.Size(); i++)
                {
                    stringArray.Add(new LogicJSONString(values[i]));
                }

                jsonObject.Put(key, stringArray);
            }
        }

        private static void SaveString(LogicJSONObject jsonObject, string key, string value)
        {
            if (value.Length != 0)
            {
                jsonObject.Put(key, new LogicJSONString(value));
            }
        }

        private static void SaveNumber(LogicJSONObject jsonObject, string key, int value)
        {
            if (value >= 1)
            {
                jsonObject.Put(key, new LogicJSONNumber(value));
            }
        }

        private static void SaveFlag(LogicJSONObject jsonObject, string key, bool value)
        {
            if (value)
            {
                jsonObject.Put(key, new LogicJSONBoolean(true));
            }
        }

        public override bool IsNeededForReplay()
        {
            return true;
        }

        public override bool SupportsVisibleTime()
        {
            return this.GetSCFile() != null && this.GetImageFile() != null && this.GetLocalizationFile() != null;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEventVillageBackground.EVENT_TYPE;
        }

        public LogicVillageBackgroundData GetVillageBackground()
        {
            return this.m_villageBackground;
        }

        public bool IsFree()
        {
            return this.m_isFree;
        }

        public int GetHomeType()
        {
            return this.m_homeType;
        }

        public int GetRequiredTownHallLevel()
        {
            return this.m_requiredTHLevel;
        }

        internal LogicSceneryEvent FindClickable(int itemId)
        {
            for (int i = 0; i < (this.m_clickables?.Size() ?? 0); i++)
            {
                var row = this.m_clickables.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetLogicData(row, "sceneryClickable", null) is LogicSceneryClickableData data)
                {
                    var entry = new LogicSceneryEvent(data, row);
                    if (entry.HasItem(itemId))
                        return entry;
                }
            }
            return null;
        }
    }
}
