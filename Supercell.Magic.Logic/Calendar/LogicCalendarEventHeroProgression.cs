namespace Supercell.Magic.Logic.Calendar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicCalendarEventHeroProgression : LogicCalendarEvent
    {
        public const int EVENT_TYPE = 68;

        internal const int NODE_SUB_TYPE_PREVIEW = 0;
        internal const int NODE_SUB_TYPE_MILESTONE = 1;

        internal const int MILESTONE_TYPE_EQUIPMENT = 0;
        internal const int MILESTONE_TYPE_SKIN = 1;

        private LogicJSONArray m_equipmentPools;
        private LogicJSONArray m_skinPool;
        private LogicJSONArray m_migrationMinEquipmentLevels;
        private LogicJSONArray m_migrationRewardCaps;
        private LogicJSONArray m_rewards;
        private LogicJSONArray m_quests;
        private LogicJSONArray m_oreBaseline;
        private int m_minTownHall;
        private int m_questDuration;
        private int m_claimDuration;
        private int m_reactivationWindow;
        private int m_fallbackOre;
        private int m_questNodeExpirationNotificationHours;
        private int m_rewardNodeClaimExpirationNotificationHours;
        private LogicCalendarFile m_trackProgressSound;
        private LogicCalendarFile m_trackMilestoneReachedSound;
        private LogicCalendarFile m_rewardClaimSound;

        private readonly LogicArrayList<int> m_rewardThresholds = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_rewardSubTypes = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicDataSlot> m_rewardSlots = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<int> m_milestoneTypes = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicHeroData> m_milestoneHeroes = new LogicArrayList<LogicHeroData>();
        private readonly LogicArrayList<int> m_milestoneEquipmentLevels = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_questThresholds = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicTaskData> m_questTasks = new LogicArrayList<LogicTaskData>();
        private readonly LogicArrayList<int> m_questStarsRequired = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_questReactivationGemCosts = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicHeroData> m_poolHeroes = new LogicArrayList<LogicHeroData>();
        private readonly LogicArrayList<LogicCharacterItemData> m_poolEquipment = new LogicArrayList<LogicCharacterItemData>();
        private readonly LogicArrayList<int> m_poolPriorities = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicSkinData> m_poolSkins = new LogicArrayList<LogicSkinData>();

        public override bool HasEventEntry() => false;

        public override int GetCalendarEventType() => EVENT_TYPE;

        public override void Load(LogicJSONObject jsonObject)
        {
            base.Load(jsonObject);
            this.m_equipmentPools = jsonObject.GetJSONArray("equipmentPools");
            this.m_skinPool = jsonObject.GetJSONArray("skinPool");
            this.m_migrationMinEquipmentLevels = jsonObject.GetJSONArray("migrationMinEquipmentLevels");
            this.m_migrationRewardCaps = jsonObject.GetJSONArray("migrationRewardCaps");
            this.m_rewards = jsonObject.GetJSONArray("rewardNodes");
            this.m_quests = jsonObject.GetJSONArray("questNodes");
            this.m_oreBaseline = jsonObject.GetJSONArray("oreBaseline");
            this.m_minTownHall = LogicJSONHelper.GetInt(jsonObject, "minTownHallLevel", 1) - 1;
            this.m_questDuration = LogicJSONHelper.GetInt(jsonObject, "questNodeTimerSeconds", 1209600);
            this.m_claimDuration = LogicJSONHelper.GetInt(jsonObject, "rewardNodeClaimTimerSeconds", 604800);
            this.m_reactivationWindow = LogicJSONHelper.GetInt(jsonObject, "questReactivationWindowSeconds", 1209600);
            this.m_fallbackOre = LogicJSONHelper.GetInt(jsonObject, "milestoneFallbackStarryOreAmount", 50);
            this.m_questNodeExpirationNotificationHours = LogicJSONHelper.GetInt(jsonObject, "questNodeExpirationNotificationHours", 0);
            this.m_rewardNodeClaimExpirationNotificationHours = LogicJSONHelper.GetInt(jsonObject, "rewardNodeClaimExpirationNotificationHours", 0);
            this.m_trackProgressSound = this.ParseFile(jsonObject, "trackProgressSound", "ogg", null);
            this.m_trackMilestoneReachedSound = this.ParseFile(jsonObject, "trackMilestoneReachedSound", "ogg", null);
            this.m_rewardClaimSound = this.ParseFile(jsonObject, "rewardClaimSound", "ogg", null);
            this.LoadRewardNodes();
            this.LoadQuestNodes();
            this.LoadPools();
        }

        private void LoadRewardNodes()
        {
            this.m_rewardThresholds.Clear();
            this.m_rewardSubTypes.Clear();
            this.m_rewardSlots.Clear();
            this.m_milestoneTypes.Clear();
            this.m_milestoneHeroes.Clear();
            this.m_milestoneEquipmentLevels.Clear();

            for (int i = 0; i < (this.m_rewards?.Size() ?? 0); i++)
            {
                LogicJSONObject row = this.m_rewards.GetJSONObject(i);

                if (row == null)
                {
                    continue;
                }

                bool milestone = row.GetJSONString("nodeSubType")?.GetStringValue() == "Milestone";
                string milestoneType = milestone ? row.GetJSONString("milestoneType")?.GetStringValue() : null;

                this.m_rewardThresholds.Add(LogicJSONHelper.GetInt(row, "scoreThreshold", 0));
                this.m_rewardSubTypes.Add(milestone ? LogicCalendarEventHeroProgression.NODE_SUB_TYPE_MILESTONE : LogicCalendarEventHeroProgression.NODE_SUB_TYPE_PREVIEW);
                this.m_rewardSlots.Add(milestone ? null : new LogicDataSlot(LogicJSONHelper.GetLogicData(row, "rewardData", null), LogicJSONHelper.GetInt(row, "rewardAmount", 0)));
                this.m_milestoneTypes.Add(milestoneType == "Equipment" ? LogicCalendarEventHeroProgression.MILESTONE_TYPE_EQUIPMENT :
                                          milestoneType == "Skin" ? LogicCalendarEventHeroProgression.MILESTONE_TYPE_SKIN : -1);
                this.m_milestoneHeroes.Add(milestone ? LogicJSONHelper.GetLogicData(row, "milestoneHero", null) as LogicHeroData : null);
                this.m_milestoneEquipmentLevels.Add(milestoneType == "Equipment" ? LogicJSONHelper.GetInt(row, "milestoneEquipmentLevel", 1) : 0);
            }
        }

        private void LoadQuestNodes()
        {
            this.m_questThresholds.Clear();
            this.m_questTasks.Clear();
            this.m_questStarsRequired.Clear();
            this.m_questReactivationGemCosts.Clear();

            for (int i = 0; i < (this.m_quests?.Size() ?? 0); i++)
            {
                LogicJSONObject row = this.m_quests.GetJSONObject(i);

                if (row == null)
                {
                    continue;
                }

                this.m_questThresholds.Add(LogicJSONHelper.GetInt(row, "scoreThreshold", 0));
                this.m_questTasks.Add(LogicJSONHelper.GetLogicData(row, "questTaskData", null) as LogicTaskData);
                this.m_questStarsRequired.Add(LogicJSONHelper.GetInt(row, "questStarsRequired", 0));
                this.m_questReactivationGemCosts.Add(LogicJSONHelper.GetInt(row, "reactivationGemCost", 0));
            }
        }

        private void LoadPools()
        {
            this.m_poolHeroes.Clear();
            this.m_poolEquipment.Clear();
            this.m_poolPriorities.Clear();
            this.m_poolSkins.Clear();

            for (int i = 0; i < (this.m_equipmentPools?.Size() ?? 0); i++)
            {
                LogicJSONObject row = this.m_equipmentPools.GetJSONObject(i);

                if (row == null)
                {
                    continue;
                }

                this.m_poolHeroes.Add(LogicJSONHelper.GetLogicData(row, "hero", null) as LogicHeroData);
                this.m_poolEquipment.Add(LogicJSONHelper.GetLogicData(row, "equipmentData", null) as LogicCharacterItemData);
                this.m_poolPriorities.Add(LogicJSONHelper.GetInt(row, "priority", 0));
            }

            for (int i = 0; i < (this.m_skinPool?.Size() ?? 0); i++)
            {
                LogicJSONObject row = this.m_skinPool.GetJSONObject(i);

                if (row != null)
                {
                    this.m_poolSkins.Add(LogicJSONHelper.GetLogicData(row, "skinData", null) as LogicSkinData);
                }
            }
        }

        public override LogicJSONObject Save()
        {
            var json = base.Save();
            if (this.m_equipmentPools != null)
                json.Put("equipmentPools", this.m_equipmentPools);
            if (this.m_skinPool != null)
                json.Put("skinPool", this.m_skinPool);
            if (this.m_migrationMinEquipmentLevels != null)
                json.Put("migrationMinEquipmentLevels", this.m_migrationMinEquipmentLevels);
            if (this.m_migrationRewardCaps != null)
                json.Put("migrationRewardCaps", this.m_migrationRewardCaps);
            if (this.m_rewards != null)
                json.Put("rewardNodes", this.m_rewards);
            if (this.m_quests != null)
                json.Put("questNodes", this.m_quests);
            if (this.m_oreBaseline != null)
                json.Put("oreBaseline", this.m_oreBaseline);
            json.Put("minTownHallLevel", new LogicJSONNumber(this.m_minTownHall + 1));
            json.Put("questNodeTimerSeconds", new LogicJSONNumber(this.m_questDuration));
            json.Put("rewardNodeClaimTimerSeconds", new LogicJSONNumber(this.m_claimDuration));
            json.Put("questReactivationWindowSeconds", new LogicJSONNumber(this.m_reactivationWindow));
            json.Put("milestoneFallbackStarryOreAmount", new LogicJSONNumber(this.m_fallbackOre));
            json.Put("questNodeExpirationNotificationHours", new LogicJSONNumber(this.m_questNodeExpirationNotificationHours));
            json.Put("rewardNodeClaimExpirationNotificationHours", new LogicJSONNumber(this.m_rewardNodeClaimExpirationNotificationHours));
            LogicCalendarEvent.SaveFile(json, "trackProgressSound", this.m_trackProgressSound);
            LogicCalendarEvent.SaveFile(json, "trackMilestoneReachedSound", this.m_trackMilestoneReachedSound);
            LogicCalendarEvent.SaveFile(json, "rewardClaimSound", this.m_rewardClaimSound);
            return json;
        }

        internal int GetMinTownHall() => this.m_minTownHall;

        internal int GetRewardNodeCount() => this.m_rewardThresholds.Size();
        internal int GetRewardNodeThreshold(int index) => this.m_rewardThresholds[index];
        internal int GetRewardNodeSubType(int index) => this.m_rewardSubTypes[index];
        internal LogicDataSlot GetRewardNodeReward(int index) => this.m_rewardSlots[index];
        internal int GetMilestoneType(int index) => this.m_milestoneTypes[index];
        internal LogicHeroData GetMilestoneHero(int index) => this.m_milestoneHeroes[index];
        internal int GetMilestoneEquipmentLevel(int index) => this.m_milestoneEquipmentLevels[index];

        internal int GetQuestNodeCount() => this.m_questThresholds.Size();
        internal int GetQuestNodeThreshold(int index) => this.m_questThresholds[index];
        internal LogicTaskData GetQuestTaskData(int index) => this.m_questTasks[index];
        internal int GetQuestStarsRequired(int index) => this.m_questStarsRequired[index];
        internal int GetReactivationGemCost(int index) => this.m_questReactivationGemCosts[index];

        internal int GetEquipmentPoolSize() => this.m_poolEquipment.Size();
        internal LogicHeroData GetEquipmentPoolHero(int index) => this.m_poolHeroes[index];
        internal LogicCharacterItemData GetEquipmentPoolItem(int index) => this.m_poolEquipment[index];
        internal int GetEquipmentPoolPriority(int index) => this.m_poolPriorities[index];
        internal LogicArrayList<LogicSkinData> GetSkinPool() => this.m_poolSkins;

        internal LogicJSONObject GetMigrationMinEquipmentLevel(int townHall)
        {
            for (int i = 0; i < (this.m_migrationMinEquipmentLevels?.Size() ?? 0); i++)
            {
                var row = this.m_migrationMinEquipmentLevels.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetInt(row, "townHallLevel", 0) == townHall + 1)
                    return row;
            }
            return null;
        }

        internal int GetRewardDuration() => this.m_claimDuration;
        internal int GetQuestDuration() => this.m_questDuration;
        internal int GetReactivationWindow() => this.m_reactivationWindow;
        internal int GetFallbackOre() => this.m_fallbackOre;

        internal LogicJSONObject GetOreBaseline(int townHall, LogicResourceData ore)
        {
            for (int i = 0; i < (this.m_oreBaseline?.Size() ?? 0); i++)
            {
                var row = this.m_oreBaseline.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetInt(row, "townHallLevel", 0) == townHall + 1 &&
                    LogicJSONHelper.GetLogicData(row, "oreRarity", null) == ore)
                    return row;
            }
            return null;
        }

        internal int GetMigrationRewardCap(int townHall, LogicData data)
        {
            for (int i = 0; i < (this.m_migrationRewardCaps?.Size() ?? 0); i++)
            {
                var row = this.m_migrationRewardCaps.GetJSONObject(i);
                if (row != null && LogicJSONHelper.GetInt(row, "townHallLevel", 0) == townHall + 1 &&
                    LogicJSONHelper.GetLogicData(row, "rewardData", null) == data)
                    return LogicJSONHelper.GetInt(row, "maxAmount", 0);
            }
            return -1;
        }
    }
}
