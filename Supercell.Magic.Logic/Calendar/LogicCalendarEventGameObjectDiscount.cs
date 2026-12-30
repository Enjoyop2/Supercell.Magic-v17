using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	/// <summary>v17.360.13 LogicCalendarEventGameObjectDiscount: cheaper and faster upgrades, and a cheaper forge.</summary>
	public class LogicCalendarEventGameObjectDiscount : LogicCalendarEvent
	{
		private readonly LogicArrayList<LogicGameObjectDiscountConf> m_configs = new LogicArrayList<LogicGameObjectDiscountConf>();
		private readonly LogicArrayList<LogicGameObjectResourceTypeDiscountConf> m_resourceTypeDiscounts = new LogicArrayList<LogicGameObjectResourceTypeDiscountConf>();
		private readonly LogicArrayList<LogicGameObjectDiscountConf> m_exclude = new LogicArrayList<LogicGameObjectDiscountConf>();

		private LogicForgeDiscountConf m_forgeDiscount;
		private bool m_excludeSupercharges;

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			LogicCalendarEventGameObjectDiscount.LoadConfigs(jsonObject.GetJSONArray("configs"), m_configs);
			LogicCalendarEventGameObjectDiscount.LoadConfigs(jsonObject.GetJSONArray("exclude"), m_exclude);

			LogicJSONObject forgeDiscountObject = jsonObject.GetJSONObject("forgeDiscount");

			if (forgeDiscountObject != null)
			{
				m_forgeDiscount = new LogicForgeDiscountConf();
				m_forgeDiscount.Load(forgeDiscountObject);
			}

			LogicJSONArray resourceTypeArray = jsonObject.GetJSONArray("resourceTypeDiscounts");

			for (int i = 0; resourceTypeArray != null && i < resourceTypeArray.Size(); i++)
			{
				LogicGameObjectResourceTypeDiscountConf discount = new LogicGameObjectResourceTypeDiscountConf();
				discount.Load(resourceTypeArray.GetJSONObject(i));
				m_resourceTypeDiscounts.Add(discount);
			}

			m_excludeSupercharges = LogicJSONHelper.GetBool(jsonObject, "excludeSupercharges");
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			LogicCalendarEventGameObjectDiscount.SaveConfigs(jsonObject, "configs", m_configs);

			if (m_forgeDiscount != null)
			{
				jsonObject.Put("forgeDiscount", m_forgeDiscount.Save());
			}

			if (m_resourceTypeDiscounts.Size() > 0)
			{
				LogicJSONArray resourceTypeArray = new LogicJSONArray(m_resourceTypeDiscounts.Size());

				for (int i = 0; i < m_resourceTypeDiscounts.Size(); i++)
				{
					resourceTypeArray.Add(m_resourceTypeDiscounts[i].Save());
				}

				jsonObject.Put("resourceTypeDiscounts", resourceTypeArray);
			}

			LogicCalendarEventGameObjectDiscount.SaveConfigs(jsonObject, "exclude", m_exclude);
			jsonObject.Put("excludeSupercharges", new LogicJSONBoolean(m_excludeSupercharges));

			return jsonObject;
		}

		private static void LoadConfigs(LogicJSONArray jsonArray, LogicArrayList<LogicGameObjectDiscountConf> configs)
		{
			for (int i = 0; jsonArray != null && i < jsonArray.Size(); i++)
			{
				LogicGameObjectDiscountConf config = new LogicGameObjectDiscountConf();
				config.Load(jsonArray.GetJSONObject(i));
				configs.Add(config);
			}
		}

		private static void SaveConfigs(LogicJSONObject jsonObject, string key, LogicArrayList<LogicGameObjectDiscountConf> configs)
		{
			if (configs.Size() > 0)
			{
				LogicJSONArray jsonArray = new LogicJSONArray(configs.Size());

				for (int i = 0; i < configs.Size(); i++)
				{
					jsonArray.Add(configs[i].Save());
				}

				jsonObject.Put(key, jsonArray);
			}
		}

		public override int GetCalendarEventType()
		{
			return LogicCalendarEvent.EVENT_TYPE_GAME_OBJECT_DISCOUNT;
		}

		/// <summary>The discount for this level of an object, or null. Combat items count their levels from 1, everything else from 0.</summary>
		public LogicDiscountConf GetGameObjectDiscountConfig(LogicGameObjectData data, int upgLevel)
		{
			// v17.360.13 LogicCalendarEventGameObjectDiscount::getGameObjectDiscountConfig (0x1007B65E0)
			int clampedLevel = LogicCalendarEventGameObjectDiscount.ClampUpgradeLevel(upgLevel, data, m_excludeSupercharges);

			if (clampedLevel < upgLevel)
			{
				return null;
			}

			for (int i = 0; i < m_exclude.Size(); i++)
			{
				if (LogicCalendarEventGameObjectDiscount.IsConfigFor(m_exclude[i], data, upgLevel))
				{
					return null;
				}
			}

			LogicResourceData resourceData = null;

			if (data is LogicCombatItemData combatItemData)
			{
				resourceData = combatItemData.GetUpgradeResource(clampedLevel - 1);
			}
			else if (data is LogicDecoData decoData)
			{
				resourceData = decoData.GetBuildResource();
			}
			else if (data is LogicTrapData trapData)
			{
				resourceData = trapData.GetBuildResource();
			}
			else if (data is LogicWeaponData weaponData)
			{
				resourceData = weaponData.GetComponentData(clampedLevel).GetUpgradeResource();
			}
			else if (data is LogicBuildingData buildingData)
			{
				resourceData = !m_excludeSupercharges && upgLevel >= buildingData.GetUpgradeLevelCount() && buildingData.GetMiniLevelData() != null
					? buildingData.GetMiniLevelData().GetBuildResource()
					: buildingData.GetBuildResource(clampedLevel);
			}

			for (int i = 0; i < m_resourceTypeDiscounts.Size(); i++)
			{
				if (m_resourceTypeDiscounts[i].GetResourceData() == resourceData)
				{
					return m_resourceTypeDiscounts[i];
				}
			}

			for (int i = 0; i < m_configs.Size(); i++)
			{
				if (LogicCalendarEventGameObjectDiscount.IsConfigFor(m_configs[i], data, clampedLevel))
				{
					return m_configs[i];
				}
			}

			return null;
		}

		private static bool IsConfigFor(LogicGameObjectDiscountConf config, LogicGameObjectData data, int upgLevel)
		{
			return config.GetData() == data && config.GetMinUpgradeLevel() <= LogicMath.Max(upgLevel + 1, 0) &&
				   (config.GetMaxUpgradeLevel() < 1 || config.GetMaxUpgradeLevel() > upgLevel);
		}

		private static int ClampUpgradeLevel(int upgLevel, LogicGameObjectData data, bool excludeSupercharges)
		{
			// v17.360.13 LogicCalendarEventGameObjectDiscount::clampUpgradeLevel (0x1007B68DC)
			if (data is LogicCombatItemData combatItemData)
			{
				return LogicMath.Clamp(upgLevel, 1, combatItemData.GetUpgradeLevelCount());
			}

			int maxLevel;

			switch (data.GetDataType())
			{
				case LogicDataType.DECO:
				case LogicDataType.VILLAGE_OBJECT:
					return upgLevel;
				case LogicDataType.TRAP:
					return ((LogicTrapData)data).GetUpgradeLevelCount() - 1;
				case LogicDataType.WEAPON:
					maxLevel = ((LogicWeaponData)data).GetUpgradeLevelCount() - 1;
					break;
				case LogicDataType.BUILDING:
					LogicBuildingData buildingData = (LogicBuildingData)data;
					maxLevel = buildingData.GetUpgradeLevelCount() - 1;

					if (!excludeSupercharges && buildingData.GetUpgradeLevelCount() <= upgLevel && buildingData.GetMiniLevelData() != null)
					{
						maxLevel += buildingData.GetMiniLevelData().GetLevelCount() - 1;
					}

					break;
				default:
					return 0;
			}

			return upgLevel <= 0 ? 0 : LogicMath.Min(upgLevel, maxLevel);
		}

		/// <summary>The discount of the forge if it is for this tier, or null.</summary>
		public LogicForgeDiscountConf GetForgeDiscountConf(int tier)
		{
			if (m_forgeDiscount == null ||
				m_forgeDiscount.GetDiscountPercentageCost() < 1 && m_forgeDiscount.GetDiscountPercentageTime() < 1)
			{
				return null;
			}

			int minTier = m_forgeDiscount.GetMinForgeTier();
			int maxTier = m_forgeDiscount.GetMaxForgeTier();

			return (minTier < 1 || minTier <= tier) && (maxTier < 1 || maxTier >= tier) ? m_forgeDiscount : null;
		}

		public bool IsResourceDiscounted(LogicResourceData data)
		{
			for (int i = 0; i < m_resourceTypeDiscounts.Size(); i++)
			{
				if (m_resourceTypeDiscounts[i].GetResourceData() == data)
				{
					return true;
				}
			}

			return false;
		}
	}
}