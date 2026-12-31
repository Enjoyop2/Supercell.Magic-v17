namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicHeroProgressionManager : LogicActionsListener
    {
        private const string REWARD_NODE_DEAD_FIX = "HeroProgressionRewardNodeDeadFix";
        private const int REWARD_EXPIRATION = 86400;
        private const int NO_REWARD_DIAMONDS = 50;

        // What the player received, for the avatar change listener.
        private const int REWARD_TYPE_COMMODITY = 0;
        private const int REWARD_TYPE_EQUIPMENT = 1;
        private const int REWARD_TYPE_SKIN = 2;
        private const int REWARD_TYPE_CHESTS = 4;

        private readonly LogicLevel m_level;
        private LogicClientAvatar m_avatar;
        private LogicCalendarEventHeroProgression m_event;
        private int m_score;
        private int m_lastSeenScore;
        private bool m_migrated;
        private int m_eventId;
        private int m_loadLevelBaseline;
        private bool m_hpMigOf;
        private bool m_hpRecDead;

        // Loaded nodes wait in the second list until the login finds their event.
        private readonly List<LogicHeroProgressionNode> m_nodes = new List<LogicHeroProgressionNode>();
        private readonly List<LogicHeroProgressionNode> m_loadedNodes = new List<LogicHeroProgressionNode>();
        private readonly List<LogicHeroProgressionNode> m_activeQuestNodes = new List<LogicHeroProgressionNode>();
        private readonly List<LogicDataSlot> m_pendMig = new List<LogicDataSlot>();

        public LogicHeroProgressionManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Load(LogicJSONObject json)
        {
            this.m_score = LogicJSONHelper.GetInt(json, "score", 0);
            this.m_lastSeenScore = LogicJSONHelper.GetInt(json, "lastSeenScore", 0);
            this.m_migrated = LogicJSONHelper.GetInt(json, "migrated", 0) != 0;
            this.m_eventId = LogicJSONHelper.GetInt(json, "eventId", 0);
            this.m_loadLevelBaseline = LogicJSONHelper.GetInt(json, "loadLevelBaseline", 0);
            this.m_hpMigOf = LogicJSONHelper.GetInt(json, "hpMigOf", 0) != 0;
            this.m_hpRecDead = LogicJSONHelper.GetInt(json, "hpRecDead", 0) != 0;
            this.m_loadedNodes.Clear();

            LogicJSONArray nodes = json.GetJSONArray("nodes");

            if (nodes == null)
            {
                return;
            }

            for (int i = 0; i < nodes.Size(); i++)
            {
                if (nodes.GetJSONObject(i) is LogicJSONObject node)
                {
                    this.m_loadedNodes.Add(new LogicHeroProgressionNode(node));
                }
            }

            this.m_pendMig.Clear();

            LogicJSONArray pending = json.GetJSONArray("pendMig");

            for (int i = 0; i < (pending?.Size() ?? 0); i++)
            {
                if (pending.GetJSONObject(i) is not LogicJSONObject row || LogicJSONHelper.GetLogicData(row, "gid", null) is not LogicData data)
                {
                    continue;
                }

                int count = LogicJSONHelper.GetInt(row, "n", 0);

                if (data is LogicCharacterItemData item)
                {
                    count = LogicMath.Max(0, LogicMath.Min(count, item.GetUpgradeLevelCount() - 1));
                }

                if (count > 0 || data is LogicSkinData or LogicCharacterItemData)
                {
                    this.m_pendMig.Add(new LogicDataSlot(data, count));
                }
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject json = new LogicJSONObject();
            json.Put("score", new LogicJSONNumber(this.m_score));
            json.Put("lastSeenScore", new LogicJSONNumber(this.m_lastSeenScore));
            json.Put("migrated", new LogicJSONNumber(this.m_migrated ? 1 : 0));
            json.Put("eventId", new LogicJSONNumber(this.m_eventId));

            if (this.m_loadLevelBaseline != 0)
            {
                json.Put("loadLevelBaseline", new LogicJSONNumber(this.m_loadLevelBaseline));
            }

            if (this.m_hpMigOf)
            {
                json.Put("hpMigOf", new LogicJSONNumber(1));
            }

            if (this.m_hpRecDead)
            {
                json.Put("hpRecDead", new LogicJSONNumber(1));
            }

            if (this.m_nodes.Count > 0)
            {
                LogicJSONArray nodes = new LogicJSONArray();

                foreach (LogicHeroProgressionNode node in this.m_nodes)
                {
                    nodes.Add(node.Save());
                }

                json.Put("nodes", nodes);
            }

            if (this.m_pendMig.Count > 0)
            {
                LogicJSONArray pending = new LogicJSONArray();

                foreach (LogicDataSlot reward in this.m_pendMig)
                {
                    LogicJSONObject row = new LogicJSONObject();
                    row.Put("gid", new LogicJSONNumber(reward.GetData().GetGlobalID()));
                    row.Put("n", new LogicJSONNumber(reward.GetCount()));
                    pending.Add(row);
                }

                json.Put("pendMig", pending);
            }

            return json;
        }

        public void GetChecksum(ChecksumHelper checksum)
        {
            checksum.WriteValue("score", this.m_score);
            checksum.WriteValue("lastSeenScore", this.m_lastSeenScore);
            checksum.WriteValue("migrated", this.m_migrated ? 1 : 0);
            checksum.WriteValue("eventId", this.m_eventId);
            checksum.WriteValue("loadLevelBaseline", this.m_loadLevelBaseline);
            checksum.WriteValue("hpMigOf", this.m_hpMigOf ? 1 : 0);
            checksum.WriteValue("hpRecDead", this.m_hpRecDead ? 1 : 0);
            checksum.StartArray("nodes");

            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                node.GetChecksum(checksum);
            }

            checksum.EndArray();
            checksum.StartArray("pendMig");

            foreach (LogicDataSlot reward in this.m_pendMig)
            {
                checksum.StartObject("");
                checksum.WriteValue("gid", reward.GetData().GetGlobalID());
                checksum.WriteValue("n", reward.GetCount());
                checksum.EndObject();
            }

            checksum.EndArray();
        }

        // The event of the login stays until the next login.
        internal void LoadingFinished(LogicCalendar calendar, int state, int currentTime)
        {
            this.m_avatar = this.m_level.GetPlayerAvatar();
            this.m_event = calendar?.GetFirstActiveCalendarEventOfType(LogicCalendarEventHeroProgression.EVENT_TYPE) as LogicCalendarEventHeroProgression;

            if (this.m_event == null || this.m_level.GetTownHallLevel(0) < this.m_event.GetMinTownHall())
            {
                return;
            }

            if (this.m_migrated && this.m_eventId != 0 && this.m_eventId != this.m_event.GetId())
            {
                this.ArchiveNodes();
            }

            this.StartEvent(state);

            if (state != 1)
            {
                return;
            }

            if (!this.m_migrated)
            {
                this.Migrate();
            }

            this.m_score = this.GetHeroScore();

            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                if (node.GetRowIndex() >= 0 && node.GetThreshold() > this.m_score &&
                    node.GetState() is LogicHeroProgressionNode.STATE_CLAIMED or LogicHeroProgressionNode.STATE_DEAD)
                {
                    node.Reset();
                }
            }

            this.ActivateReachedNodes(currentTime);
            this.ApplyPendingAttack();
        }

        private void ArchiveNodes()
        {
            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                if (node.GetState() != LogicHeroProgressionNode.STATE_LOCKED)
                {
                    node.SetRowIndex(LogicHeroProgressionNode.ROW_OLDER_EVENT);
                    node.SetTask(null);
                    this.m_loadedNodes.Add(node);
                }
            }

            this.m_nodes.Clear();
            this.m_activeQuestNodes.Clear();
        }

        private void StartEvent(int state)
        {
            this.m_eventId = this.m_event.GetId();
            this.CreateNodes();
            this.RestoreNodes(state);
        }

        // Rewards come before quests of the same score.
        private void CreateNodes()
        {
            this.m_nodes.Clear();
            this.m_activeQuestNodes.Clear();

            int reward = 0;
            int quest = 0;

            while (reward < this.m_event.GetRewardNodeCount() || quest < this.m_event.GetQuestNodeCount())
            {
                if (quest >= this.m_event.GetQuestNodeCount() || reward < this.m_event.GetRewardNodeCount() &&
                    this.m_event.GetRewardNodeThreshold(reward) <= this.m_event.GetQuestNodeThreshold(quest))
                {
                    this.m_nodes.Add(new LogicHeroProgressionNode(LogicHeroProgressionNode.TYPE_REWARD, reward, this.m_event.GetRewardNodeThreshold(reward)));
                    reward += 1;
                }
                else
                {
                    this.m_nodes.Add(new LogicHeroProgressionNode(LogicHeroProgressionNode.TYPE_QUEST, quest, this.m_event.GetQuestNodeThreshold(quest)));
                    quest += 1;
                }
            }
        }

        private void RestoreNodes(int state)
        {
            bool deadFix = this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn(LogicHeroProgressionManager.REWARD_NODE_DEAD_FIX);
            bool recover = state == 1 && this.m_migrated && deadFix && !this.m_hpRecDead;

            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                int index = this.m_loadedNodes.FindIndex(loaded => loaded.GetNodeType() == node.GetNodeType() && loaded.GetThreshold() == node.GetThreshold());

                if (index >= 0)
                {
                    node.Restore(this.m_loadedNodes[index]);
                    this.m_loadedNodes.RemoveAt(index);
                }

                if (state != 1 || !this.m_migrated)
                {
                    continue;
                }

                if (recover && !node.IsQuest() && node.GetState() == LogicHeroProgressionNode.STATE_DEAD && index >= 0 && node.GetThreshold() <= this.m_score)
                {
                    node.Reset();
                }
                else if (node.GetState() == LogicHeroProgressionNode.STATE_LOCKED && node.GetThreshold() <= this.m_score && (!deadFix || index < 0))
                {
                    node.SetState(LogicHeroProgressionNode.STATE_DEAD);
                }
            }

            if (recover)
            {
                this.m_hpRecDead = true;
            }

            foreach (LogicHeroProgressionNode node in this.m_loadedNodes)
            {
                if (LogicHeroProgressionManager.IsKeptWithoutRow(node))
                {
                    int index = this.m_nodes.FindIndex(other => other.GetThreshold() > node.GetThreshold());
                    this.m_nodes.Insert(index >= 0 ? index : this.m_nodes.Count, node);
                }
            }

            for (int i = 0; i < this.m_nodes.Count; i++)
            {
                if (this.m_nodes[i].IsQuest())
                {
                    this.CreateTask(this.m_nodes[i], i);
                }
            }

            this.m_loadedNodes.Clear();
            this.m_activeQuestNodes.Clear();
        }

        private static bool IsKeptWithoutRow(LogicHeroProgressionNode node)
        {
            LogicHeroProgressionNodeSnapshot snapshot = node.GetSnapshot();

            return snapshot != null && (node.GetRowIndex() == LogicHeroProgressionNode.ROW_OLDER_EVENT || LogicHeroProgressionManager.IsUnfinished(node)) &&
                   (node.GetNodeType() != LogicHeroProgressionNode.TYPE_QUEST || snapshot.GetQuestTaskData() != null);
        }

        private static bool IsUnfinished(LogicHeroProgressionNode node)
        {
            return node.GetState() is LogicHeroProgressionNode.STATE_OPEN or LogicHeroProgressionNode.STATE_FAILED or LogicHeroProgressionNode.STATE_REACTIVATED;
        }

        private void CreateTask(LogicHeroProgressionNode node, int index)
        {
            LogicTaskData data = this.GetQuestTaskData(node);

            if (data == null)
            {
                node.SetTask(null);
                return;
            }

            LogicTask task = new LogicTask();
            task.SetData(data);
            task.SetInstanceId(index);
            task.SetQuantity(this.GetQuestStarsRequired(node));
            task.SetDataParam(data.GetData1());
            task.SetDataParam2(data.GetData2());

            if (data.GetObjectiveType() == LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_EQUIPMENT)
            {
                LogicHeroProgressionNodeSnapshot snapshot = node.GetSnapshot();
                bool sameTask = snapshot.GetQuestTaskData() == data;

                if (sameTask && snapshot.GetQuestEquipment() != null)
                {
                    task.SetDataParam(snapshot.GetQuestEquipment().GetGlobalID());
                }
                else if (this.GetQuestEquipment(data) is LogicCharacterItemData item)
                {
                    if (sameTask && LogicHeroProgressionManager.IsUnfinished(node))
                    {
                        snapshot.SetQuestEquipment(item);
                    }

                    task.SetDataParam(item.GetGlobalID());
                }
            }

            node.SetTask(task);
        }

        // A common item takes the place of one that the player cannot use yet, if possible of the same hero.
        private LogicCharacterItemData GetQuestEquipment(LogicTaskData task)
        {
            LogicCharacterItemData item = LogicDataTables.GetDataById(task.GetData1()) as LogicCharacterItemData;

            if (item == null || this.m_avatar == null || this.m_avatar.IsCharacterItemUnlocked(item))
            {
                return item;
            }

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            LogicCharacterItemData first = null;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterItemData other = (LogicCharacterItemData) table.GetItemAt(i);

                if (other.GetRarity() != 0 || !this.m_avatar.IsCharacterItemUnlocked(other))
                {
                    continue;
                }

                LogicArrayList<LogicCharacterData> characters = other.GetAllowedCharacters();

                for (int j = 0; j < characters.Size(); j++)
                {
                    if (characters[j] != null && characters[j].GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO &&
                        item.IsAllowedForCharacter(characters[j]))
                    {
                        return other;
                    }
                }

                first ??= other;
            }

            return first ?? item;
        }

        private void ActivateReachedNodes(int currentTime)
        {
            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                if (node.GetState() == LogicHeroProgressionNode.STATE_LOCKED && node.GetThreshold() <= this.m_score)
                {
                    this.ActivateNode(node, currentTime);
                }
            }
        }

        private void ActivateNode(LogicHeroProgressionNode node, int currentTime)
        {
            node.SetState(LogicHeroProgressionNode.STATE_OPEN);
            node.SetActivationTime(currentTime);

            int row = node.GetRowIndex();
            LogicHeroProgressionNodeSnapshot snapshot = node.GetSnapshot();

            if (row >= 0)
            {
                if (node.IsQuest())
                {
                    LogicTaskData data = this.m_event.GetQuestTaskData(row);
                    LogicCharacterItemData item = data != null && data.GetObjectiveType() == LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_EQUIPMENT
                        ? this.GetQuestEquipment(data) : null;
                    snapshot.SetQuest(data, this.m_event.GetQuestStarsRequired(row), this.m_event.GetReactivationGemCost(row), item, this.m_event.GetQuestDuration());
                }
                else
                {
                    snapshot.SetReward(this.m_event.GetRewardNodeSubType(row), this.m_event.GetRewardNodeReward(row), this.m_event.GetMilestoneType(row),
                                       this.m_event.GetMilestoneHero(row), this.m_event.GetMilestoneEquipmentLevel(row), this.m_event.GetRewardDuration());
                }
            }

            if (node.IsQuest())
            {
                if (node.GetTask() != null && snapshot.GetQuestEquipment() != null)
                {
                    node.GetTask().SetDataParam(snapshot.GetQuestEquipment().GetGlobalID());
                }

                this.m_activeQuestNodes.Add(node);
            }
        }

        // The stars of the attacks since the last login.
        private void ApplyPendingAttack()
        {
            LogicPendingHeroProgressionAttack attack = this.m_avatar?.GetPendingHeroProgressionAttack();

            if (attack == null || attack.IsEmpty())
            {
                return;
            }

            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                LogicTask task = node.GetTask();

                if (!node.IsQuest() || task == null || node.GetState() != LogicHeroProgressionNode.STATE_OPEN && node.GetState() != LogicHeroProgressionNode.STATE_REACTIVATED)
                {
                    continue;
                }

                int stars = 0;

                switch (task.GetTaskData().GetObjectiveType())
                {
                    case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_HERO:
                        stars = attack.GetHeroStars(task.GetHeroParam());
                        break;
                    case LogicTaskObjectiveType.GET_HERO_PROGRESSION_STARS_WITH_EQUIPMENT:
                        stars = attack.GetEquipmentStars(task.GetEquipmentParam());
                        break;
                }

                if (stars < 1)
                {
                    continue;
                }

                int previous = node.GetQuestProgress();
                int progress = previous + stars;
                int required = task.GetQuantity();
                node.SetQuestProgress(progress);

                if (required >= 1)
                {
                    this.m_level.GetGameListener().HeroProgressionQuestProgressChanged(task, previous, LogicMath.Min(progress, required), required);

                    if (previous < required && progress >= required)
                    {
                        this.m_avatar.GetChangeListener()?.HeroProgressionQuestCompleted(task.GetTaskData().GetGlobalID());
                    }
                }
            }

            this.m_avatar.ClearPendingHeroProgressionAttack();
        }

        private void Migrate()
        {
            this.m_score = 0;
            this.m_lastSeenScore = 0;
            this.m_loadLevelBaseline = 0;
            this.m_pendMig.Clear();
            this.m_activeQuestNodes.Clear();

            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                node.Reset();
            }

            this.m_score = this.GetHeroScore();

            for (int i = 0; i < this.m_nodes.Count && this.m_nodes[i].GetThreshold() <= this.m_score; i++)
            {
                if (this.m_nodes[i].IsQuest())
                {
                    this.m_nodes[i].SetState(LogicHeroProgressionNode.STATE_DEAD);
                }
                else
                {
                    this.MigrateReward(i);
                }
            }

            this.AddMissingMigrationEquipment();
            this.RaiseMigrationEquipment();
            this.m_migrated = true;
        }

        private void MigrateReward(int index)
        {
            LogicHeroProgressionNode node = this.m_nodes[index];

            if (this.GetNodeSubType(node) != LogicCalendarEventHeroProgression.NODE_SUB_TYPE_MILESTONE)
            {
                LogicDataSlot reward = this.GetReward(index);

                if (reward?.GetData() is LogicSkinData && reward.GetCount() >= 1)
                {
                    this.AddMigrationSkin((LogicSkinData) reward.GetData());
                }
                else if (reward?.GetData() != null)
                {
                    this.AddMigrationReward(reward.GetData(), reward.GetCount());
                }
            }
            else if (this.GetMilestoneType(node) == LogicCalendarEventHeroProgression.MILESTONE_TYPE_SKIN)
            {
                this.AddMigrationSkin(this.GetMilestoneSkin(index));
            }
            else if (this.GetMilestoneType(node) == LogicCalendarEventHeroProgression.MILESTONE_TYPE_EQUIPMENT)
            {
                LogicHeroData hero = this.GetMilestoneHero(node);

                if (this.GetMigrationEquipmentCount() < this.GetReachedEquipmentMilestones(out _) && hero != null && this.m_avatar.GetHeroState(hero) != 0 &&
                    this.GetMilestoneEquipment(hero) is LogicCharacterItemData item)
                {
                    this.AddMigrationEquipment(item, LogicMath.Max(1, this.GetMilestoneEquipmentLevel(node)) - 1);
                }
            }

            node.SetState(LogicHeroProgressionNode.STATE_CLAIMED);
        }

        private LogicDataSlot GetPendingMigrationReward(LogicData data)
        {
            return this.m_pendMig.Find(slot => slot.GetData() == data);
        }

        private void AddMigrationSkin(LogicSkinData skin)
        {
            if (skin != null && this.GetPendingMigrationReward(skin) == null)
            {
                this.m_pendMig.Add(new LogicDataSlot(skin, 1));
            }
        }

        private void AddMigrationEquipment(LogicCharacterItemData item, int upgradeLevel)
        {
            LogicDataSlot pending = this.GetPendingMigrationReward(item);

            if (pending == null)
            {
                this.m_pendMig.Add(new LogicDataSlot(item, upgradeLevel));
            }
            else if (upgradeLevel > pending.GetCount())
            {
                pending.SetCount(upgradeLevel);
            }
        }

        private void AddMigrationReward(LogicData data, int count)
        {
            if (count < 1)
            {
                return;
            }

            if (data is LogicResourceData resource && resource.GetResourceReferenceData() != null)
            {
                data = resource.GetResourceReferenceData();
            }

            int cap = this.m_event.GetMigrationRewardCap(this.m_level.GetTownHallLevel(0), data);
            LogicDataSlot pending = this.GetPendingMigrationReward(data);
            int total = (pending?.GetCount() ?? 0) + count;

            if (cap >= 0)
            {
                total = LogicMath.Min(total, cap);
            }

            if (pending == null)
            {
                this.m_pendMig.Add(new LogicDataSlot(data, total));
            }
            else
            {
                pending.SetCount(total);
            }
        }

        private int GetReachedEquipmentMilestones(out int upgradeLevel)
        {
            int count = 0;
            upgradeLevel = 1;

            foreach (LogicHeroProgressionNode node in this.m_nodes)
            {
                if (node.GetThreshold() > this.m_score)
                {
                    break;
                }

                if (!node.IsQuest() && this.GetNodeSubType(node) == LogicCalendarEventHeroProgression.NODE_SUB_TYPE_MILESTONE &&
                    this.GetMilestoneType(node) == LogicCalendarEventHeroProgression.MILESTONE_TYPE_EQUIPMENT)
                {
                    count += 1;
                    upgradeLevel = LogicMath.Max(upgradeLevel, LogicMath.Max(1, this.GetMilestoneEquipmentLevel(node)) - 1);
                }
            }

            return count;
        }

        private int GetMigrationEquipmentCount()
        {
            int count = 0;

            foreach (LogicDataSlot pending in this.m_pendMig)
            {
                if (pending.GetData() is LogicCharacterItemData)
                {
                    count += 1;
                }
            }

            for (int i = 0; i < this.m_event.GetEquipmentPoolSize(); i++)
            {
                LogicCharacterItemData item = this.m_event.GetEquipmentPoolItem(i);

                if (item != null && this.m_avatar.IsCharacterItemClaimed(item))
                {
                    count += 1;
                }
            }

            return count;
        }

        // Heroes that the player has come first.
        private void AddMissingMigrationEquipment()
        {
            int required = this.GetReachedEquipmentMilestones(out int upgradeLevel);
            int count = this.GetMigrationEquipmentCount();
            List<int> pool = this.GetEquipmentPool(null);

            for (int pass = 0; pass < 2; pass++)
            {
                for (int i = 0; i < pool.Count && count < required; i++)
                {
                    LogicCharacterItemData item = this.m_event.GetEquipmentPoolItem(pool[i]);
                    LogicHeroData hero = this.m_event.GetEquipmentPoolHero(pool[i]);

                    if (item != null && !this.m_avatar.IsCharacterItemClaimed(item) && this.GetPendingMigrationReward(item) == null &&
                        (pass == 1 || hero != null && this.m_avatar.GetHeroState(hero) != 0))
                    {
                        this.m_pendMig.Add(new LogicDataSlot(item, upgradeLevel));
                        count += 1;
                    }
                }
            }
        }

        private void RaiseMigrationEquipment()
        {
            LogicJSONObject row = this.m_event.GetMigrationMinEquipmentLevel(this.m_avatar.GetTownHallLevel());

            if (row == null)
            {
                return;
            }

            int minCount = LogicJSONHelper.GetInt(row, "minEquipmentCount", 0);
            int minUpgradeLevel = LogicJSONHelper.GetInt(row, "minEquipmentLevel", 0) - 1;

            if (minCount < 1 || minUpgradeLevel < 1)
            {
                return;
            }

            List<LogicDataSlot> items = new List<LogicDataSlot>();
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterItemData item = (LogicCharacterItemData) table.GetItemAt(i);
                LogicDataSlot pending = this.GetPendingMigrationReward(item);
                bool claimed = this.m_avatar.IsCharacterItemClaimed(item);

                if (item.GetRarity() == 1 && (claimed || pending != null))
                {
                    int level = LogicMath.Max(claimed ? this.m_avatar.GetCharacterItemUpgradeLevel(item) : 0, pending?.GetCount() ?? 0);
                    int index = items.FindIndex(other => other.GetCount() < level);
                    items.Insert(index >= 0 ? index : items.Count, new LogicDataSlot(item, level));
                }
            }

            for (int i = 0; i < items.Count && i < minCount; i++)
            {
                if (items[i].GetCount() < minUpgradeLevel)
                {
                    this.AddMigrationEquipment((LogicCharacterItemData) items[i].GetData(), minUpgradeLevel);
                }
            }
        }

        // Rows of the pool by priority.
        private List<int> GetEquipmentPool(LogicHeroData hero)
        {
            List<int> pool = new List<int>();

            for (int i = 0; i < this.m_event.GetEquipmentPoolSize(); i++)
            {
                if (hero == null || this.m_event.GetEquipmentPoolHero(i) == hero)
                {
                    pool.Add(i);
                }
            }

            for (int i = 0; i < pool.Count; i++)
            {
                for (int j = i + 1; j < pool.Count; j++)
                {
                    if (this.m_event.GetEquipmentPoolPriority(pool[j]) < this.m_event.GetEquipmentPoolPriority(pool[i]))
                    {
                        (pool[i], pool[j]) = (pool[j], pool[i]);
                    }
                }
            }

            return pool;
        }

        private LogicCharacterItemData GetMilestoneEquipment(LogicHeroData hero)
        {
            if (hero != null && this.m_event != null)
            {
                foreach (int index in this.GetEquipmentPool(hero))
                {
                    LogicCharacterItemData item = this.m_event.GetEquipmentPoolItem(index);

                    if (item != null && !this.m_avatar.IsCharacterItemClaimed(item))
                    {
                        return item;
                    }
                }
            }

            return null;
        }

        private LogicSkinData GetMilestoneSkin(int index)
        {
            LogicArrayList<LogicSkinData> pool = this.m_event.GetSkinPool();
            List<LogicSkinData> skins = new List<LogicSkinData>();

            for (int i = 0; i < pool.Size(); i++)
            {
                if (pool[i] != null && !this.m_level.HasSkin(pool[i]))
                {
                    skins.Add(pool[i]);
                }
            }

            if (skins.Count == 0)
            {
                return null;
            }

            int seed = unchecked(99338871 * index + 506952113 * this.m_avatar.GetId().GetLowerInt());
            return skins[(seed & int.MaxValue) % skins.Count];
        }

        private int GetHeroScore()
        {
            return LogicMath.Max(0, this.GetTotalHeroLevels() - this.m_loadLevelBaseline);
        }

        private int GetTotalHeroLevels()
        {
            LogicClientAvatar avatar = this.m_level.GetHomeOwnerAvatar() as LogicClientAvatar ?? this.m_avatar;
            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            int total = 0;

            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);

                if (hero.GetVillageType() == 0 && avatar.GetHeroState(hero) != 0)
                {
                    total += LogicMath.Max(-1, avatar.GetUnitUpgradeLevel(hero)) + 1;
                }
            }

            return total;
        }

        // A loaded test village starts without progress.
        internal void ResetForLoadedLevel()
        {
            this.m_nodes.Clear();
            this.m_loadedNodes.Clear();
            this.m_activeQuestNodes.Clear();
            this.m_score = 0;
            this.m_eventId = 0;
            this.m_migrated = false;
            this.m_loadLevelBaseline = this.GetTotalHeroLevels();
        }

        public bool HasEvent() => this.m_event != null;
        public int GetRewardCount() => this.m_nodes.Count;
        public int GetLevelRewardCount() => this.m_pendMig.Count;
        public int GetNodeType(int index) => this.m_nodes[index].GetNodeType();
        public void SetLastSeenReward(int index) => this.m_lastSeenScore = index;

        // Without a row in the event the snapshot decides.
        private int GetNodeSubType(LogicHeroProgressionNode node)
        {
            return node.GetRowIndex() >= 0 ? this.m_event.GetRewardNodeSubType(node.GetRowIndex()) : node.GetSnapshot().GetNodeSubType();
        }

        private int GetMilestoneType(LogicHeroProgressionNode node)
        {
            return node.GetRowIndex() >= 0 ? this.m_event.GetMilestoneType(node.GetRowIndex()) : node.GetSnapshot().GetMilestoneType();
        }

        private LogicHeroData GetMilestoneHero(LogicHeroProgressionNode node)
        {
            return node.GetRowIndex() >= 0 ? this.m_event.GetMilestoneHero(node.GetRowIndex()) : node.GetSnapshot().GetMilestoneHero();
        }

        private int GetMilestoneEquipmentLevel(LogicHeroProgressionNode node)
        {
            return node.GetRowIndex() >= 0 ? this.m_event.GetMilestoneEquipmentLevel(node.GetRowIndex()) : node.GetSnapshot().GetMilestoneEquipmentLevel();
        }

        private LogicTaskData GetQuestTaskData(LogicHeroProgressionNode node)
        {
            return node.GetRowIndex() >= 0 ? this.m_event.GetQuestTaskData(node.GetRowIndex()) : node.GetSnapshot().GetQuestTaskData();
        }

        private int GetQuestStarsRequired(LogicHeroProgressionNode node)
        {
            return node.GetRowIndex() >= 0 ? this.m_event.GetQuestStarsRequired(node.GetRowIndex()) : node.GetSnapshot().GetQuestStarsRequired();
        }

        private int GetReactivationGemCost(LogicHeroProgressionNode node)
        {
            return node.GetRowIndex() >= 0 ? this.m_event.GetReactivationGemCost(node.GetRowIndex()) : node.GetSnapshot().GetReactivationGemCost();
        }

        private int GetExpirationTime(LogicHeroProgressionNode node)
        {
            int duration = node.GetRowIndex() < 0 ? node.GetSnapshot().GetDuration() : node.IsQuest() ? this.m_event.GetQuestDuration() : this.m_event.GetRewardDuration();
            return node.GetActivationTime() + duration;
        }

        public bool CanClaimReward(int index)
        {
            if ((uint) index >= this.m_nodes.Count)
            {
                return false;
            }

            LogicHeroProgressionNode node = this.m_nodes[index];

            if (!node.IsQuest())
            {
                return node.GetState() == LogicHeroProgressionNode.STATE_OPEN;
            }

            return node.GetState() is LogicHeroProgressionNode.STATE_OPEN or LogicHeroProgressionNode.STATE_REACTIVATED &&
                   node.GetQuestProgress() >= this.GetQuestStarsRequired(node);
        }

        public LogicDataSlot GetReward(int index)
        {
            if ((uint) index >= this.m_nodes.Count || this.m_nodes[index].IsQuest())
            {
                return null;
            }

            LogicHeroProgressionNode node = this.m_nodes[index];

            if (node.GetRowIndex() >= 0)
            {
                return this.m_event.GetRewardNodeReward(node.GetRowIndex());
            }

            LogicHeroProgressionNodeSnapshot snapshot = node.GetSnapshot();
            return snapshot.GetRewardData() != null && snapshot.GetRewardAmount() >= 1 ? new LogicDataSlot(snapshot.GetRewardData(), snapshot.GetRewardAmount()) : null;
        }

        public bool ClaimReward(int index)
        {
            if (!this.CanClaimReward(index))
            {
                return false;
            }

            if (this.m_nodes[index].IsQuest())
            {
                this.ClaimQuest(index);
            }
            else
            {
                this.GiveReward(index, false);
            }

            this.RemoveFinishedNodes();
            return true;
        }

        private void GiveReward(int index, bool timeIsUp)
        {
            LogicHeroProgressionNode node = this.m_nodes[index];
            LogicDataSlot reward = this.GetReward(index);

            if (this.GetNodeSubType(node) != LogicCalendarEventHeroProgression.NODE_SUB_TYPE_MILESTONE)
            {
                if (reward?.GetData() != null && reward.GetCount() >= 1)
                {
                    this.GiveCommodity(reward.GetData(), reward.GetCount(), node.GetThreshold());
                }
            }
            else if (this.GetMilestoneType(node) == LogicCalendarEventHeroProgression.MILESTONE_TYPE_EQUIPMENT)
            {
                this.GiveMilestoneEquipment(node, timeIsUp);
            }
            else if (this.GetMilestoneType(node) == LogicCalendarEventHeroProgression.MILESTONE_TYPE_SKIN && this.GetMilestoneSkin(index) is LogicSkinData skin)
            {
                this.m_level.AddSkin(skin);

                if (!timeIsUp)
                {
                    this.m_level.GetGameListener().OnSkinPurchased(skin);
                }

                this.NotifyRewardReceived(skin, node.GetThreshold(), 1, LogicHeroProgressionManager.REWARD_TYPE_SKIN);
            }
            else
            {
                this.m_avatar.AddFreeDiamonds(LogicHeroProgressionManager.NO_REWARD_DIAMONDS, 9, LogicDataTables.GetDiamondsData());
            }

            node.SetState(LogicHeroProgressionNode.STATE_CLAIMED);
            this.m_level.GetGameListener().HeroProgressionRewardClaimed(index, reward?.GetData(), reward?.GetCount() ?? 0, this.m_score);

            if (timeIsUp)
            {
                this.m_level.GetGameListener().HeroProgressionOverflowAllowed();
            }
        }

        private void GiveMilestoneEquipment(LogicHeroProgressionNode node, bool timeIsUp)
        {
            LogicHeroData hero = this.GetMilestoneHero(node);

            if (this.GetMilestoneEquipment(hero) is LogicCharacterItemData item)
            {
                this.m_avatar.CommodityCountChangeHelper(0, item, 1, true, 1);
                int missingLevels = LogicMath.Max(1, this.GetMilestoneEquipmentLevel(node)) - 1 - this.m_avatar.GetCharacterItemUpgradeLevel(item);

                if (missingLevels > 0)
                {
                    this.m_avatar.CommodityCountChangeHelper(1, item, missingLevels, true, 1);
                }

                this.m_avatar.GetChangeListener()?.CharacterItemReceived(item);

                if (!timeIsUp)
                {
                    this.m_level.GetGameListener().OnCharacterItemClaimed(item);
                }

                this.NotifyRewardReceived(item, node.GetThreshold(), 1, LogicHeroProgressionManager.REWARD_TYPE_EQUIPMENT);
            }
            else if (this.m_event != null && this.m_event.GetFallbackOre() >= 1)
            {
                LogicResourceData ore = LogicDataTables.GetEpicOreData();
                int count = this.m_event.GetFallbackOre();
                this.m_avatar.CommodityCountChangeHelper(0, ore, count, false, 1);

                if (!timeIsUp)
                {
                    this.m_level.GetGameListener().HeroProgressionFallbackOreReceived(hero, count);
                }

                this.NotifyRewardReceived(ore, node.GetThreshold(), count, LogicHeroProgressionManager.REWARD_TYPE_EQUIPMENT);
            }
            else
            {
                this.m_avatar.AddFreeDiamonds(LogicHeroProgressionManager.NO_REWARD_DIAMONDS, 9, LogicDataTables.GetDiamondsData());
            }
        }

        private void GiveCommodity(LogicData data, int count, int threshold)
        {
            LogicDataSlot reward = new LogicDataSlot(data, count);

            switch (data.GetDataType())
            {
                case LogicDataType.CONSUMABLE:
                    this.m_level.GetIntermediateStorageManager().AddToIntermediateStorage(
                        data, count, this.m_level.GetGameMode().GetCurrentTime() + LogicHeroProgressionManager.REWARD_EXPIRATION, 24);
                    break;
                case LogicDataType.SKIN:
                    this.m_level.AddSkin((LogicSkinData) data);
                    this.NotifyRewardReceived(data, threshold, 1, LogicHeroProgressionManager.REWARD_TYPE_SKIN);
                    return;
                case LogicDataType.RESOURCE or LogicDataType.BOOSTER or LogicDataType.CHARACTER_ITEM:
                    int fittingCount = LogicMath.Min(LogicEventRewardTrackUtil.GetFittingCount(reward, this.m_avatar), count);

                    if (fittingCount >= 1)
                    {
                        this.m_avatar.CommodityCountChangeHelper(0, data, fittingCount, false, 1);
                    }

                    if (count - fittingCount >= 1)
                    {
                        int diamonds = LogicEventRewardTrackUtil.GetAlternativeDiamonds(data, count - fittingCount, count);

                        if (diamonds >= 1)
                        {
                            this.m_avatar.AddFreeDiamonds(diamonds, 9, data);
                        }
                    }

                    break;
                default:
                    this.m_avatar.CommodityCountChangeHelper(0, data, count, false, 1);
                    break;
            }

            this.NotifyRewardReceived(data, threshold, count, LogicHeroProgressionManager.REWARD_TYPE_COMMODITY);
        }

        private void NotifyRewardReceived(LogicData data, int threshold, int count, int type)
        {
            this.m_avatar.GetChangeListener()?.HeroProgressionRewardReceived(data?.GetGlobalID() ?? 0, threshold, count, type, this.m_event?.GetId() ?? 0);
        }

        private void ClaimQuest(int index)
        {
            LogicHeroProgressionNode node = this.m_nodes[index];
            int common = this.GetQuestOre(index, LogicDataTables.GetCommonOreData());
            int rare = this.GetQuestOre(index, LogicDataTables.GetRareOreData());
            int epic = this.GetQuestOre(index, LogicDataTables.GetEpicOreData());
            int chests = this.GiveOreChest("HeroOreChestCommon", common) + this.GiveOreChest("HeroOreChestRare", rare) + this.GiveOreChest("HeroOreChestEpic", epic);

            node.SetState(LogicHeroProgressionNode.STATE_CLAIMED);
            this.m_level.GetGameListener().HeroProgressionRewardSold(index, this.m_score);

            if (node.GetTask()?.GetTaskData() != null)
            {
                this.NotifyRewardReceived(null, node.GetThreshold(), chests, LogicHeroProgressionManager.REWARD_TYPE_CHESTS);
            }
        }

        private int GiveOreChest(string name, int count)
        {
            if (count < 1)
            {
                return 0;
            }

            this.m_level.GetRewardBoxManager().GiveSpecificBox(name, 1, this.m_event?.GetId() ?? 0, 0, 0, 15, count);
            return 1;
        }

        // Players that spent less ore on their equipment than expected for their town hall can get more.
        private int GetQuestOre(int index, LogicResourceData ore)
        {
            LogicJSONObject row = this.m_event?.GetOreBaseline(this.m_avatar.GetTownHallLevel(), ore);

            if (row == null)
            {
                return 0;
            }

            bool below = this.GetSpentOre(ore) < LogicJSONHelper.GetInt(row, "baseline", 0);
            int min = LogicJSONHelper.GetInt(row, below ? "minBelowBaseline" : "minAtOrAboveBaseline", 0);
            int max = LogicJSONHelper.GetInt(row, below ? "maxBelowBaseline" : "maxAtOrAboveBaseline", 0);

            if (max <= 0 && min < 1)
            {
                return 0;
            }

            return max > min ? min + new LogicRandom(this.m_avatar.GetId().GetLowerInt() + index + ore.GetGlobalID()).Rand(max - min + 1) : min;
        }

        private int GetSpentOre(LogicResourceData ore)
        {
            LogicDataTable items = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);
            int spent = 0;

            for (int i = 0; i < items.GetItemCount(); i++)
            {
                LogicCharacterItemData item = (LogicCharacterItemData) items.GetItemAt(i);

                if (item.IsDeprecated() || !this.m_avatar.IsCharacterItemClaimed(item) && !this.m_avatar.IsCharacterItemUnlocked(item))
                {
                    continue;
                }

                int upgradeLevel = this.m_avatar.GetCharacterItemUpgradeLevel(item);

                for (int j = 0; j < upgradeLevel; j++)
                {
                    LogicArrayList<LogicResourceData> resources = item.GetUpgradeResources(j);
                    LogicArrayList<int> costs = item.GetUpgradeCosts(j);

                    for (int k = 0; k < resources.Size() && k < costs.Size(); k++)
                    {
                        if (resources[k] == ore)
                        {
                            spent += costs[k];
                        }
                    }
                }
            }

            return spent;
        }

        public bool SellReward(int index)
        {
            if ((uint) index >= this.m_nodes.Count || this.m_nodes[index].GetState() == LogicHeroProgressionNode.STATE_CLAIMED)
            {
                return false;
            }

            this.m_nodes[index].SetState(LogicHeroProgressionNode.STATE_CLAIMED);
            this.RemoveFinishedNodes();
            return true;
        }

        public bool SellOverflow(LogicLevel level, LogicDataSlot reward) => LogicEventRewardTrackUtil.SellOverflow(reward, level, false, 9);

        private void RemoveFinishedNodes()
        {
            if (this.m_nodes.RemoveAll(node => node.GetRowIndex() == LogicHeroProgressionNode.ROW_REMOVED &&
                                               node.GetState() is LogicHeroProgressionNode.STATE_CLAIMED or LogicHeroProgressionNode.STATE_DEAD) > 0)
            {
                this.m_activeQuestNodes.Clear();
            }
        }

        private bool HasLaterQuest(int index)
        {
            return this.m_nodes.FindIndex(index + 1, node => node.IsQuest() && node.GetState() != LogicHeroProgressionNode.STATE_LOCKED) >= 0;
        }

        public bool ReactivateReward(int index)
        {
            LogicHeroProgressionNode node = this.m_nodes[index];
            int currentTime = this.m_level.GetGameMode().GetCurrentTime();

            if (node.GetNodeType() != LogicHeroProgressionNode.TYPE_QUEST || node.GetState() != LogicHeroProgressionNode.STATE_FAILED || node.IsReactivated() ||
                currentTime > this.GetExpirationTime(node) + this.m_event.GetReactivationWindow() || this.HasLaterQuest(index))
            {
                return false;
            }

            int cost = this.GetReactivationGemCost(node);

            if (!this.m_avatar.HasEnoughDiamonds(cost, true, this.m_level))
            {
                return false;
            }

            this.m_avatar.UseDiamonds(cost);
            this.m_avatar.GetChangeListener().DiamondPurchaseMade(37, 0, index, cost, this.m_level.GetVillageType());
            node.SetState(LogicHeroProgressionNode.STATE_REACTIVATED);
            node.SetActivationTime(currentTime);
            node.SetReactivated(true);
            node.SetQuestProgress(0);
            this.m_level.GetGameListener().HeroProgressionRewardReactivated(index, cost);
            return true;
        }

        public void ClaimLevelReward(int currentTime)
        {
            int count = this.m_pendMig.Count;

            if (this.m_avatar == null || count == 0)
            {
                return;
            }

            foreach (LogicDataSlot reward in this.m_pendMig)
            {
                this.GiveLevelReward(reward, currentTime + LogicHeroProgressionManager.REWARD_EXPIRATION);
            }

            this.m_hpMigOf = true;
            this.m_pendMig.Clear();
            this.m_level.GetGameListener().HeroProgressionMigrationCompleted(count, this.m_score);
        }

        private void GiveLevelReward(LogicDataSlot reward, int expiration)
        {
            LogicData data = reward.GetData();
            int count = reward.GetCount();

            if (data is LogicSkinData skin)
            {
                this.m_level.AddSkin(skin);
                this.NotifyRewardReceived(skin, this.m_score, 1, LogicHeroProgressionManager.REWARD_TYPE_SKIN);
                return;
            }

            if (data is LogicCharacterItemData item)
            {
                if (!this.m_avatar.IsCharacterItemClaimed(item))
                {
                    this.m_avatar.CommodityCountChangeHelper(0, item, 1, true, 2);
                }

                int upgradeLevel = this.m_avatar.GetCharacterItemUpgradeLevel(item);

                if (count > upgradeLevel)
                {
                    this.m_avatar.CommodityCountChangeHelper(1, item, count - upgradeLevel, true, 2);
                }

                this.NotifyRewardReceived(item, this.m_score, 1, LogicHeroProgressionManager.REWARD_TYPE_EQUIPMENT);
                return;
            }

            if (count < 1)
            {
                return;
            }

            switch (data.GetDataType())
            {
                case LogicDataType.RESOURCE:
                    LogicResourceData resource = (LogicResourceData) data;
                    bool mayOverfill = resource == LogicDataTables.GetDarkElixirData() || resource == LogicDataTables.GetElixirData() || resource == LogicDataTables.GetCommonOreData() ||
                                       resource == LogicDataTables.GetRareOreData() || resource == LogicDataTables.GetEpicOreData();
                    bool ignoreCap = mayOverfill && !this.m_hpMigOf && this.m_avatar.GetResourceCount(resource) + count > this.m_avatar.GetResourceCap(resource);
                    this.m_avatar.CommodityCountChangeHelper(0, resource, count, ignoreCap, 2);
                    break;
                case LogicDataType.BOOSTER:
                    this.m_level.GetIntermediateStorageManager().DeliverReward(reward, this.m_avatar, this.m_level, 9, 23, expiration, false);
                    break;
                case LogicDataType.CONSUMABLE:
                    this.m_level.GetIntermediateStorageManager().AddToIntermediateStorage(data, count, expiration, 23);
                    break;
                default:
                    this.m_avatar.CommodityCountChangeHelper(0, data, count, false, 2);
                    break;
            }

            this.NotifyRewardReceived(data, this.m_score, count, LogicHeroProgressionManager.REWARD_TYPE_COMMODITY);
        }

        internal void Tick()
        {
            if (this.m_event == null || this.m_level.GetState() != 1)
            {
                return;
            }

            int currentTime = this.m_level.GetGameMode().GetCurrentTime();

            if (this.m_nodes.Count == 0 && this.m_level.GetTownHallLevel(0) >= this.m_event.GetMinTownHall())
            {
                this.StartEvent(1);

                if (!this.m_migrated)
                {
                    this.Migrate();
                }

                this.m_score = this.GetHeroScore();
                this.ActivateReachedNodes(currentTime);
            }

            int score = this.GetHeroScore();

            if (score != this.m_score)
            {
                this.m_score = score;
                this.ActivateReachedNodes(currentTime);
            }

            this.m_activeQuestNodes.Clear();

            for (int i = 0; i < this.m_nodes.Count; i++)
            {
                this.UpdateNode(i, currentTime);
            }

            this.RemoveFinishedNodes();
        }

        private void UpdateNode(int index, int currentTime)
        {
            LogicHeroProgressionNode node = this.m_nodes[index];
            int expirationTime = this.GetExpirationTime(node);

            switch (node.GetState())
            {
                case LogicHeroProgressionNode.STATE_FAILED:
                    if (this.HasLaterQuest(index) || currentTime > expirationTime + this.m_event.GetReactivationWindow())
                    {
                        node.SetState(LogicHeroProgressionNode.STATE_DEAD);
                    }

                    break;

                case LogicHeroProgressionNode.STATE_OPEN when !node.IsQuest():
                    if (currentTime >= expirationTime && !this.IsSkinReward(index))
                    {
                        this.GiveReward(index, true);
                    }

                    break;

                case LogicHeroProgressionNode.STATE_OPEN:
                case LogicHeroProgressionNode.STATE_REACTIVATED:
                    if (currentTime < expirationTime)
                    {
                        this.m_activeQuestNodes.Add(node);
                    }
                    else if (node.GetQuestProgress() >= this.GetQuestStarsRequired(node))
                    {
                        this.ClaimQuest(index);
                    }
                    else
                    {
                        node.SetState(node.IsReactivated() || node.GetState() == LogicHeroProgressionNode.STATE_REACTIVATED
                                          ? LogicHeroProgressionNode.STATE_DEAD : LogicHeroProgressionNode.STATE_FAILED);
                    }

                    break;
            }
        }

        private bool IsSkinReward(int index)
        {
            LogicHeroProgressionNode node = this.m_nodes[index];

            return this.GetNodeSubType(node) == LogicCalendarEventHeroProgression.NODE_SUB_TYPE_MILESTONE
                ? this.GetMilestoneType(node) == LogicCalendarEventHeroProgression.MILESTONE_TYPE_SKIN
                : this.GetReward(index)?.GetData() is LogicSkinData;
        }

        internal void AddTasks(LogicArrayList<LogicTaskInfo> tasks)
        {
            if (this.m_event == null)
            {
                return;
            }

            foreach (LogicHeroProgressionNode node in this.m_activeQuestNodes)
            {
                LogicTask task = node.GetTask();

                if (task != null)
                {
                    LogicTaskProgress progress = new LogicTaskProgress();
                    progress.InitWithTask(task);
                    progress.SetProgress(node.GetQuestProgress());
                    progress.SetExpirationTime(this.GetExpirationTime(node));
                    tasks.Add(new LogicTaskInfo(task, progress, LogicTaskInfo.TYPE_HERO_PROGRESSION, task.GetInstanceId(), -1));
                }
            }
        }

        internal void OnProgressChanged(LogicTaskInfo taskInfo)
        {
            LogicTask task = taskInfo.GetTask();
            int progress = taskInfo.GetTaskProgress().GetProgress();

            foreach (LogicHeroProgressionNode node in this.m_activeQuestNodes)
            {
                if (node.GetTask() == task && node.GetQuestProgress() != progress)
                {
                    int previous = node.GetQuestProgress();
                    node.SetQuestProgress(progress);

                    if (task.GetQuantity() >= 1)
                    {
                        this.m_level.GetGameListener().HeroProgressionQuestProgressChanged(task, previous, progress, task.GetQuantity());
                    }
                }
            }
        }

        public override void FinishedUpgrade(LogicData data, int upgLevel)
        {
            int state = this.m_level.GetState();

            if (data.GetDataType() != LogicDataType.HERO ||
                state != 1 && this.m_level.GetLiveGlobalManager().IsDynamicFeatureFlagOn(LogicHeroProgressionManager.REWARD_NODE_DEAD_FIX))
            {
                return;
            }

            int score = this.GetHeroScore();

            if (score != this.m_score)
            {
                this.m_score = score;

                if (state == 1)
                {
                    this.ActivateReachedNodes(this.m_level.GetGameMode().GetCurrentTime());
                }
            }
        }

        public override void PvpHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
            this.AddAttackStars(stars, units);
        }

        public override void WarAttackWon(int stars, LogicArrayList<LogicDataSlot> units)
        {
            this.AddAttackStars(stars, units);
        }

        // Every hero of the attack and its equipment gets the stars.
        private void AddAttackStars(int stars, LogicArrayList<LogicDataSlot> units)
        {
            if (stars < 1 || (this.m_level.GetVisitorAvatar() ?? this.m_level.GetPlayerAvatar()) is not LogicClientAvatar avatar)
            {
                return;
            }

            LogicArrayList<int> heroIds = new LogicArrayList<int>();
            LogicArrayList<int> equipmentIds = new LogicArrayList<int>();
            LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();

            for (int i = 0; i < units.Size(); i++)
            {
                if (units[i].GetCount() < 1 || units[i].GetData() is not LogicHeroData hero || hero.GetProductionQueueType() != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                {
                    continue;
                }

                heroIds.Add(hero.GetGlobalID());
                items.Clear();
                avatar.AddEquippedCharacterItems(hero, items);

                for (int j = 0; j < items.Size(); j++)
                {
                    if (items[j] != null)
                    {
                        equipmentIds.Add(items[j].GetGlobalID());
                    }
                }
            }

            if (heroIds.Size() != 0)
            {
                avatar.GetChangeListener()?.HeroProgressionStarsEarned(stars, heroIds, equipmentIds);
                avatar.AddPendingHeroProgressionStars(stars, heroIds, equipmentIds);
            }
        }
    }
}
