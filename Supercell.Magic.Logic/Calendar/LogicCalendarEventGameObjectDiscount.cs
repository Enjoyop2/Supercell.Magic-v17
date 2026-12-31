namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicCalendarEventGameObjectDiscount : LogicCalendarEvent
    {
        private readonly LogicArrayList<LogicGameObjectDiscountConf> m_configs = new LogicArrayList<LogicGameObjectDiscountConf>();
        private readonly LogicArrayList<LogicGameObjectResourceTypeDiscountConf> m_resourceTypeDiscounts = new LogicArrayList<LogicGameObjectResourceTypeDiscountConf>();
        private readonly LogicArrayList<LogicGameObjectDiscountConf> m_exclude = new LogicArrayList<LogicGameObjectDiscountConf>();

        private LogicForgeDiscountConf m_forgeDiscount;
        private bool m_excludeSupercharges;
        private int m_discountPriority;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);

            LogicCalendarEventGameObjectDiscount.LoadConfigs(jsonObject.GetJSONArray("configs"), this.m_configs);
            LogicCalendarEventGameObjectDiscount.LoadConfigs(jsonObject.GetJSONArray("exclude"), this.m_exclude);

            LogicJSONObject forgeDiscountObject = jsonObject.GetJSONObject("forgeDiscount");

            if (forgeDiscountObject != null)
            {
                this.m_forgeDiscount = new LogicForgeDiscountConf();
                this.m_forgeDiscount.Load(forgeDiscountObject);
            }

            LogicJSONArray resourceTypeArray = jsonObject.GetJSONArray("resourceTypeDiscounts");

            for (int i = 0; resourceTypeArray != null && i < resourceTypeArray.Size(); i++)
            {
                LogicGameObjectResourceTypeDiscountConf discount = new LogicGameObjectResourceTypeDiscountConf();
                discount.Load(resourceTypeArray.GetJSONObject(i));
                this.m_resourceTypeDiscounts.Add(discount);
            }

            this.m_discountPriority = LogicJSONHelper.GetInt(jsonObject, "discountPriority", 0);
            this.m_excludeSupercharges = LogicJSONHelper.GetBool(jsonObject, "excludeSupercharges");
        }

        public override LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = base.Save();

            LogicCalendarEventGameObjectDiscount.SaveConfigs(jsonObject, "configs", this.m_configs);

            if (this.m_forgeDiscount != null)
            {
                jsonObject.Put("forgeDiscount", this.m_forgeDiscount.Save());
            }

            if (this.m_resourceTypeDiscounts.Size() > 0)
            {
                LogicJSONArray resourceTypeArray = new LogicJSONArray(this.m_resourceTypeDiscounts.Size());

                for (int i = 0; i < this.m_resourceTypeDiscounts.Size(); i++)
                {
                    resourceTypeArray.Add(this.m_resourceTypeDiscounts[i].Save());
                }

                jsonObject.Put("resourceTypeDiscounts", resourceTypeArray);
            }

            LogicCalendarEventGameObjectDiscount.SaveConfigs(jsonObject, "exclude", this.m_exclude);
            jsonObject.Put("discountPriority", new LogicJSONNumber(this.m_discountPriority));
            jsonObject.Put("excludeSupercharges", new LogicJSONBoolean(this.m_excludeSupercharges));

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

        public int GetDiscountPriority()
        {
            return this.m_discountPriority;
        }

        public override bool IsNeededForReplay()
        {
            return false;
        }

        public override int GetCalendarEventType()
        {
            return LogicCalendarEvent.EVENT_TYPE_GAME_OBJECT_DISCOUNT;
        }

        // Combat item levels start at one. Other levels start at zero.
        public LogicDiscountConf GetGameObjectDiscountConfig(LogicData data, int upgLevel)
        {
            int clampedLevel = LogicCalendarEventGameObjectDiscount.ClampUpgradeLevel(upgLevel, data, this.m_excludeSupercharges);

            if (clampedLevel < upgLevel)
            {
                return null;
            }

            for (int i = 0; i < this.m_exclude.Size(); i++)
            {
                if (LogicCalendarEventGameObjectDiscount.IsConfigFor(this.m_exclude[i], data, upgLevel))
                {
                    return null;
                }
            }

            LogicResourceData resourceData = LogicCalendarEventGameObjectDiscount.GetUpgradeResource(data, upgLevel, this.m_excludeSupercharges);

            for (int i = 0; i < this.m_resourceTypeDiscounts.Size(); i++)
            {
                if (this.m_resourceTypeDiscounts[i].GetResourceData() == resourceData)
                {
                    return this.m_resourceTypeDiscounts[i];
                }
            }

            for (int i = 0; i < this.m_configs.Size(); i++)
            {
                if (LogicCalendarEventGameObjectDiscount.IsConfigFor(this.m_configs[i], data, clampedLevel))
                {
                    return this.m_configs[i];
                }
            }

            return null;
        }

        internal static LogicResourceData GetUpgradeResource(LogicData data, int upgLevel, bool excludeSupercharges)
        {
            int clampedLevel = LogicCalendarEventGameObjectDiscount.ClampUpgradeLevel(upgLevel, data, excludeSupercharges);

            if (data is LogicCombatItemData combatItemData)
            {
                return combatItemData.GetUpgradeResource(clampedLevel - 1);
            }

            if (data is LogicGuardianData guardian)
            {
                return guardian.GetUpgradeData().GetUpgradeResource(clampedLevel);
            }

            if (data is LogicDecoData decoData)
            {
                return decoData.GetBuildResource();
            }

            if (data is LogicTrapData trapData)
            {
                return trapData.GetBuildResource();
            }

            if (data is LogicWeaponData weaponData)
            {
                return weaponData.GetComponentData(clampedLevel).GetUpgradeResource();
            }

            if (data is LogicBuildingData buildingData)
            {
                return !excludeSupercharges && upgLevel >= buildingData.GetUpgradeLevelCount() && buildingData.GetMiniLevelData() != null
                    ? buildingData.GetMiniLevelData().GetBuildResource()
                    : buildingData.GetBuildResource(clampedLevel);
            }

            return null;
        }

        private static bool IsConfigFor(LogicGameObjectDiscountConf config, LogicData data, int upgLevel)
        {
            return config.GetData() == data && config.GetMinUpgradeLevel() <= LogicMath.Max(upgLevel + 1, 0) &&
                   (config.GetMaxUpgradeLevel() < 1 || config.GetMaxUpgradeLevel() > upgLevel);
        }

        private static int ClampUpgradeLevel(int upgLevel, LogicData data, bool excludeSupercharges)
        {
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
                    return ((LogicTrapData) data).GetUpgradeLevelCount() - 1;
                case LogicDataType.GUARDIAN:
                    maxLevel = ((LogicGuardianData) data).GetUpgradeData().GetArraySize("UpgradeLevel") - 1;
                    break;
                case LogicDataType.WEAPON:
                    maxLevel = ((LogicWeaponData) data).GetUpgradeLevelCount() - 1;
                    break;
                case LogicDataType.BUILDING:
                    LogicBuildingData buildingData = (LogicBuildingData) data;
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

        public LogicForgeDiscountConf GetForgeDiscountConf(int tier)
        {
            if (this.m_forgeDiscount == null ||
                this.m_forgeDiscount.GetDiscountPercentageCost() < 1 && this.m_forgeDiscount.GetDiscountPercentageTime() < 1)
            {
                return null;
            }

            int minTier = this.m_forgeDiscount.GetMinForgeTier();
            int maxTier = this.m_forgeDiscount.GetMaxForgeTier();

            return (minTier < 1 || minTier <= tier) && (maxTier < 1 || maxTier >= tier) ? this.m_forgeDiscount : null;
        }

        public bool IsResourceDiscounted(LogicResourceData data)
        {
            for (int i = 0; i < this.m_resourceTypeDiscounts.Size(); i++)
            {
                if (this.m_resourceTypeDiscounts[i].GetResourceData() == data)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
