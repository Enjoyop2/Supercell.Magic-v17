using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventVillageBackground: the files of a scenery, which may be free while the event runs.</summary>
	public class LogicCalendarEventVillageBackground : LogicCalendarEvent
	{
		public const int EVENT_TYPE = 18;

		private LogicVillageBackgroundData m_villageBackground;
		private bool m_isFree;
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

			m_villageBackground =
				LogicJSONHelper.GetDataFromObject(jsonObject, "villageBackground", LogicDataType.VILLAGE_BACKGROUND, null) as LogicVillageBackgroundData;
			m_isFree = LogicJSONHelper.GetBool(jsonObject, "isFree");
			m_nightMode = LogicJSONHelper.GetBool(jsonObject, "nightMode");
			m_update = LogicJSONHelper.GetBool(jsonObject, "update");
			m_foregroundExportName = LogicJSONHelper.GetString(jsonObject, "foregroundExportName", string.Empty, false);
			m_backgroundExportName = LogicJSONHelper.GetString(jsonObject, "backgroundExportName", string.Empty, false);
			m_additiveLayerExportName = LogicJSONHelper.GetString(jsonObject, "additiveLayerExportName", string.Empty, false);
			m_topLayerExportName = LogicJSONHelper.GetString(jsonObject, "topLayerExportName", string.Empty, false);
			m_tid = LogicJSONHelper.GetString(jsonObject, "tid", string.Empty, false);
			m_makeCreator = LogicJSONHelper.GetString(jsonObject, "makeCreator", string.Empty, false);
			m_homeType = LogicJSONHelper.GetInt(jsonObject, "homeType", 0);
			m_requiredTHLevel = LogicJSONHelper.GetInt(jsonObject, "requiredTHLevel", 0) - 1;
			m_maxZoom = LogicJSONHelper.GetInt(jsonObject, "maxZoom", 0);
			m_isLarge = LogicJSONHelper.GetBool(jsonObject, "isLarge");
			m_sceneryScFile = ParseFile(jsonObject, "sceneryScFile", "sc", null);
			m_baseScFile = ParseFile(jsonObject, "baseScFile", "sc", null);
			m_buildingBasesScFile = ParseFile(jsonObject, "buildingBasesScFile", "sc", null);
			m_iconFile = ParseFile(jsonObject, "iconFile", "ktx", "sctx");
			m_animatedIconScFile = ParseFile(jsonObject, "animatedIconScFile", "sc", null);
			m_animatedIconExportName = LogicJSONHelper.GetString(jsonObject, "animatedIconExportName", string.Empty, false);
			DoFieldAssert((m_animatedIconScFile != null) == (m_animatedIconExportName.Length != 0), "animatedIconExportName",
							   "animatedIconScFile and animatedIconExportName must be both set or both unset.");
			m_thumbnailFile = ParseFile(jsonObject, "thumbnailFile", "ktx", "sctx");
			m_musicFile = ParseFile(jsonObject, "musicFile", "ogg", null);
			m_enterAnimScFile = ParseFile(jsonObject, "enterAnimScFile", "sc", null);
			m_enterAnimExportName = LogicJSONHelper.GetString(jsonObject, "enterAnimExportName", string.Empty, false);
			m_enterAnimEffectName = LogicJSONHelper.GetString(jsonObject, "enterAnimEffectName", string.Empty, false);
			DoFieldAssert((m_enterAnimScFile != null) == (m_enterAnimExportName.Length != 0), "enterAnimExportName",
							   "enterAnimScFile and enterAnimExportName must be both set or both unset.");

			LoadParallaxLayers(jsonObject.GetJSONArray("parallaxLayers"));
			LogicCalendarEventVillageBackground.LoadStrings(jsonObject.GetJSONArray("clanBadgeClips"), m_clanBadgeClips);
			LoadVillageObjectLocators(jsonObject.GetJSONArray("villageObjectLocators"));
			LogicCalendarEventVillageBackground.LoadStrings(jsonObject.GetJSONArray("components"), m_components);
			LoadClickables(jsonObject.GetJSONArray("clickables"));

			Validate();
		}

		private void Validate()
		{
			if (m_villageBackground == null)
			{
				RaiseFieldError("villageBackground", "Missing village background object");
			}
			else if (m_foregroundExportName.Length == 0 && m_backgroundExportName.Length == 0)
			{
				RaiseFieldError("foregroundExportName", "Either foreground or background export name must be specified");
			}
			else if (m_homeType < LogicVillageBackgroundData.HOME_TYPE_HOME || m_homeType > LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
			{
				RaiseFieldError("homeType", "Incorrect home type");
			}
			else if (!m_villageBackground.IsEnableByCalendar() && m_villageBackground.GetHomeType() != m_homeType)
			{
				RaiseFieldError("homeType", "Home type does not match the replaced data");
			}
			else
			{
				DoFieldAssert(m_update != m_villageBackground.IsEnableByCalendar(), "update",
								   "Check update if you want to update and existing scenery");
			}

			for (int i = 0; i < m_villageObjectLocators.Size(); i++)
			{
				DoFieldAssert(m_villageObjectLocators[i].GetVillageObjectData() != null, "villageObjectLocators", "Invalid Village Object");
				DoFieldAssert(m_villageObjectLocators[i].GetLocator().Length != 0, "villageObjectLocators", "Missing locator");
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
					m_parallaxLayers.Add(layer);
					m_parallaxStrengths.Add(LogicJSONHelper.GetInt(layerObject, "strength", 0));
				}
			}
		}

		private void LoadVillageObjectLocators(LogicJSONArray locatorArray)
		{
			for (int i = 0; locatorArray != null && i < locatorArray.Size(); i++)
			{
				LogicVillageObjectLocatorData locator = new LogicVillageObjectLocatorData();
				locator.Load(locatorArray.GetJSONObject(i));
				m_villageObjectLocators.Add(locator);
			}
		}

		private void LoadClickables(LogicJSONArray clickableArray)
		{
			for (int i = 0; clickableArray != null && i < clickableArray.Size(); i++)
			{
				LogicJSONObject clickableObject = clickableArray.GetJSONObject(i);

				m_clickableTriggerInstanceNames.Add(LogicJSONHelper.GetString(clickableObject, "triggerInstanceName", string.Empty, false));
				m_clickableGroups.Add(LogicJSONHelper.GetInt(clickableObject, "group", 0));
				m_clickableSpawnInstanceNames.Add(LogicJSONHelper.GetString(clickableObject, "spawnInstanceName", string.Empty, false));
				m_clickableSwfs.Add(ParseFile(clickableObject, "swf", "sc", null));
				m_clickableExportNames.Add(LogicJSONHelper.GetString(clickableObject, "exportName", string.Empty, false));
				m_clickableSfxs.Add(LogicJSONHelper.GetString(clickableObject, "sfx", string.Empty, false));
				m_clickableSfxVolumes.Add(LogicJSONHelper.GetInt(clickableObject, "sfxVolume", 0));
				DoFieldAssert(m_clickableGroups[i] >= 0 && m_clickableGroups[i] <= 10, "group", "Group must be between 0 and 10.");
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

			if (m_villageBackground != null)
			{
				LogicJSONHelper.SetLogicData(jsonObject, "villageBackground", m_villageBackground);
			}

			LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "isFree", m_isFree);
			LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "nightMode", m_nightMode);
			LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "update", m_update);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "foregroundExportName", m_foregroundExportName);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "backgroundExportName", m_backgroundExportName);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "additiveLayerExportName", m_additiveLayerExportName);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "topLayerExportName", m_topLayerExportName);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "tid", m_tid);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "makeCreator", m_makeCreator);
			LogicCalendarEventVillageBackground.SaveNumber(jsonObject, "homeType", m_homeType);

			if (m_requiredTHLevel >= 1)
			{
				jsonObject.Put("requiredTHLevel", new LogicJSONNumber(m_requiredTHLevel + 1));
			}

			LogicCalendarEventVillageBackground.SaveNumber(jsonObject, "maxZoom", m_maxZoom);
			LogicCalendarEventVillageBackground.SaveFlag(jsonObject, "isLarge", m_isLarge);
			LogicCalendarEvent.SaveFile(jsonObject, "sceneryScFile", m_sceneryScFile);
			LogicCalendarEvent.SaveFile(jsonObject, "baseScFile", m_baseScFile);
			LogicCalendarEvent.SaveFile(jsonObject, "buildingBasesScFile", m_buildingBasesScFile);
			LogicCalendarEvent.SaveFile(jsonObject, "iconFile", m_iconFile);
			LogicCalendarEvent.SaveFile(jsonObject, "animatedIconScFile", m_animatedIconScFile);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "animatedIconExportName", m_animatedIconExportName);
			LogicCalendarEvent.SaveFile(jsonObject, "thumbnailFile", m_thumbnailFile);
			LogicCalendarEvent.SaveFile(jsonObject, "musicFile", m_musicFile);
			LogicCalendarEvent.SaveFile(jsonObject, "enterAnimScFile", m_enterAnimScFile);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "enterAnimExportName", m_enterAnimExportName);
			LogicCalendarEventVillageBackground.SaveString(jsonObject, "enterAnimEffectName", m_enterAnimEffectName);

			SaveParallaxLayers(jsonObject);
			LogicCalendarEventVillageBackground.SaveStrings(jsonObject, "clanBadgeClips", m_clanBadgeClips);
			SaveVillageObjectLocators(jsonObject);
			LogicCalendarEventVillageBackground.SaveStrings(jsonObject, "components", m_components);
			SaveClickables(jsonObject);

			return jsonObject;
		}

		private void SaveParallaxLayers(LogicJSONObject jsonObject)
		{
			if (m_parallaxLayers.Size() > 0)
			{
				LogicJSONArray layerArray = new LogicJSONArray(m_parallaxLayers.Size());

				for (int i = 0; i < m_parallaxLayers.Size(); i++)
				{
					LogicJSONObject layerObject = new LogicJSONObject();
					layerObject.Put("layer", new LogicJSONString(m_parallaxLayers[i]));
					layerObject.Put("strength", new LogicJSONNumber(m_parallaxStrengths[i]));
					layerArray.Add(layerObject);
				}

				jsonObject.Put("parallaxLayers", layerArray);
			}
		}

		private void SaveVillageObjectLocators(LogicJSONObject jsonObject)
		{
			if (m_villageObjectLocators.Size() > 0)
			{
				LogicJSONArray locatorArray = new LogicJSONArray(m_villageObjectLocators.Size());

				for (int i = 0; i < m_villageObjectLocators.Size(); i++)
				{
					locatorArray.Add(m_villageObjectLocators[i].Save());
				}

				jsonObject.Put("villageObjectLocators", locatorArray);
			}
		}

		private void SaveClickables(LogicJSONObject jsonObject)
		{
			if (m_clickableGroups.Size() > 0)
			{
				LogicJSONArray clickableArray = new LogicJSONArray(m_clickableGroups.Size());

				for (int i = 0; i < m_clickableGroups.Size(); i++)
				{
					LogicJSONObject clickableObject = new LogicJSONObject();
					clickableObject.Put("triggerInstanceName", new LogicJSONString(m_clickableTriggerInstanceNames[i]));
					clickableObject.Put("group", new LogicJSONNumber(m_clickableGroups[i]));
					clickableObject.Put("spawnInstanceName", new LogicJSONString(m_clickableSpawnInstanceNames[i]));
					LogicCalendarEvent.SaveFile(clickableObject, "swf", m_clickableSwfs[i]);
					clickableObject.Put("exportName", new LogicJSONString(m_clickableExportNames[i]));
					clickableObject.Put("sfx", new LogicJSONString(m_clickableSfxs[i]));
					clickableObject.Put("sfxVolume", new LogicJSONNumber(m_clickableSfxVolumes[i]));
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

		public override int GetCalendarEventType()
		{
			return LogicCalendarEventVillageBackground.EVENT_TYPE;
		}

		public LogicVillageBackgroundData GetVillageBackground()
		{
			return m_villageBackground;
		}

		public bool IsFree()
		{
			return m_isFree;
		}

		public int GetHomeType()
		{
			return m_homeType;
		}

		public int GetRequiredTownHallLevel()
		{
			return m_requiredTHLevel;
		}
	}
}