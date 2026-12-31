namespace Supercell.Magic.Logic.Battle
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBattleOptionsManager : LogicBattleActionListener
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicBattleOption> m_options = new();
        private int m_actionId = -1;
        private int m_value48 = -1; // Place of the options in the battle log.
        private int m_maxStars;
        private int m_value56; // Reached destruction triggers.
        private int m_value60; // Choices of the destruction triggers before the last one.
        private int m_optionGroupCount;
        private readonly LogicArrayList<int> m_pendingOptionGroups = new();
        private readonly LogicArrayList<int> m_pendingOptionIndices = new();

        public LogicBattleOptionsManager(LogicLevel level)
        {
            this.m_level = level;
        }

        // Separate queues for starts and responses.
        public void QueueDebugOption()
        {
            if (this.m_level.IsBorrowedArmyAttack())
                return;
            this.m_maxStars = LogicMath.Max(this.m_maxStars, this.m_level.GetBattleLog()?.GetStars() ?? 0);
            this.m_pendingOptionGroups.Add(++this.m_optionGroupCount);
            this.m_pendingOptionIndices.Add(-1);
            this.m_level.GetGameMode().GetBattleActionManager().AddAction(101, 5000, this);
        }

        public void StarsChanged(int stars)
        {
            var actions = this.m_level.GetGameMode()?.GetBattleActionManager();
            if (actions == null)
                return;
            var entry = this.m_level.IsBorrowedArmyAttack() ? null : this.GetEvent();
            this.UpdateEventVariables(entry);
            while (this.m_maxStars < stars)
            {
                this.m_maxStars += 1;
                if (entry != null && entry.IsUseStarTriggers())
                    this.Trigger(actions, entry, 100, this.m_maxStars > 2);
            }
        }

        public void DestructionChanged(int destructionPercentage)
        {
            var actions = this.m_level.GetGameMode()?.GetBattleActionManager();
            var entry = actions == null || this.m_level.IsBorrowedArmyAttack() ? null : this.GetEvent();
            if (entry == null)
                return;
            this.UpdateEventVariables(entry);
            while (this.m_value56 < entry.GetDestructionTriggerCount())
            {
                int triggerPercentage = entry.GetDestructionPercentage(this.m_value56);
                if (destructionPercentage < triggerPercentage)
                    break;
                this.m_value56 += 1;
                if (destructionPercentage >= 1)
                    this.Trigger(actions, entry, 102, triggerPercentage == 100);
            }
        }

        // Ranked battles do not pause. Only the choice at the end of the battle does.
        private void Trigger(LogicBattleActionManager actions, LogicCalendarEventBattleOptions entry, int type, bool endOfBattle)
        {
            int matchType = this.m_level.GetMatchType();
            if (!entry.IsMatchTypeAllowed(matchType))
                return;
            if (!endOfBattle && matchType is 10 or 15)
            {
                this.GrantWithoutPause(actions, type);
                return;
            }

            bool hasOptions = this.GetOptions(entry, ++this.m_optionGroupCount, false).Exists(options => options.Count > 0);
            int index = !endOfBattle && type == 102 ? this.m_value60++ : -1;
            if (hasOptions)
            {
                int duration = entry.GetPauseDuration(this.m_level.GetPlayerAvatar()?.GetVariableById(202) ?? 0, endOfBattle);
                this.m_pendingOptionGroups.Add(this.m_optionGroupCount);
                this.m_pendingOptionIndices.Add(index);
                actions.AddAction(endOfBattle ? 103 : type, duration, this);
            }
        }

        private void GrantWithoutPause(LogicBattleActionManager actions, int type)
        {
            int id = actions.GetNextActionId();
            int index = type == 102 ? this.m_value60++ : -1;
            this.m_optionGroupCount += 1;
            if (actions.HasPendingAction())
                return;
            this.DrawOptions(id, this.m_optionGroupCount, true, type);
            this.Grant(this.AutoSelect(id), index, true);
            this.m_options.Clear();
            this.m_value48 = -1;
        }

        private LogicCalendarEventBattleOptions GetEvent()
        {
            return this.m_level.GetCalendar()?.GetFirstActiveCalendarEventOfType(LogicCalendarEventBattleOptions.EVENT_TYPE) as LogicCalendarEventBattleOptions;
        }

        // The number of choices starts again with each event.
        private void UpdateEventVariables(LogicCalendarEventBattleOptions entry)
        {
            var player = entry != null ? this.m_level.GetPlayerAvatar() : null;
            if (player != null && player.GetVariableById(203) != entry.GetId())
            {
                player.SetVariableById(203, entry.GetId());
                player.SetVariableById(202, 0);
            }
        }

        public void OnBattleActionStarted(int type, int id)
        {
            if ((uint) (type - 100) > 3)
                return;
            int optionGroup = this.m_pendingOptionGroups.Size() > 0 ? this.m_pendingOptionGroups[0] : ++this.m_optionGroupCount;
            if (this.m_pendingOptionGroups.Size() > 0)
                this.m_pendingOptionGroups.Remove(0);
            if (id != -1)
                this.DrawOptions(id, optionGroup, false, type);
            this.m_actionId = id;
            if (id == -1 || this.m_options.Size() == 0)
                return;
            if (!this.m_level.IsBorrowedArmyAttack())
                this.UpdateEventVariables(this.GetEvent());
            var player = this.m_level.GetPlayerAvatar();
            player.SetVariableById(202, player.GetVariableById(202) + 1);
            this.m_level.GetGameListener()?.BattleOptionsStarted();
        }

        private LogicRandom GetRandom(int id, int offset)
        {
            var avatarId = this.m_level.GetPlayerAvatar().GetId();
            if (avatarId == null)
                return new LogicRandom(id);
            uint seed = (uint) (this.m_level.GetGameMode().GetStartTime() + id + offset -
                                1255572915 * (avatarId.GetHigherInt() + 198491317 * avatarId.GetLowerInt()));
            seed = (seed ^ (seed >> 8)) + 1759714724;
            seed = 458671337 * (seed ^ (seed << 8));
            return new LogicRandom((int) (seed ^ (seed >> 8)));
        }

        // The options of each slot that the player can get.
        private List<List<LogicBattleOption>> GetOptions(LogicCalendarEventBattleOptions entry, int optionGroup, bool resourcesOnly)
        {
            var options = new List<List<LogicBattleOption>>();
            var player = this.m_level.GetPlayerAvatar();
            var slots = player != null ? entry?.GetSlots(optionGroup) : null;
            if (slots == null)
                return options;
            int primary = this.m_level.GetCraftingEventManager().GetPrimaryResource();
            var events = this.m_level.GetCalendar().GetActiveCalendarEvents();
            for (int slot = 0; slot < LogicMath.Min(3, slots.Size()); slot++)
            {
                options.Add(new List<LogicBattleOption>());
                AddItems(slots.GetJSONObject(slot)?.GetJSONArray("items"), slot, entry, 0);
            }

            for (int j = 0; j < events.Size(); j++)
            {
                var contributor = events[j];
                var targets = contributor != entry ? contributor.GetBattleOptionsSlots(optionGroup) : null;
                int percent = targets != null ? contributor.GetBattleOptionPercentIncrease(this.m_level.GetMatchType(), this.m_level.GetBattleLog()) : 0;
                for (int k = 0; k < (targets?.Size() ?? 0); k++)
                {
                    var target = targets.GetJSONObject(k);
                    int slot = (target?.GetJSONNumber("targetSlot")?.GetIntValue() ?? 0) - 1;
                    if ((uint) slot < options.Count)
                        AddItems(target.GetJSONArray("items"), slot, contributor, percent);
                }
            }

            return options;

            void AddItems(LogicJSONArray items, int slot, LogicCalendarEvent source, int percent)
            {
                for (int i = 0; i < (items?.Size() ?? 0); i++)
                {
                    var row = items.GetJSONObject(i);
                    if (row == null)
                        continue;
                    var option = new LogicBattleOption(row, source.GetId());
                    if (!option.IsEligible(player, primary) || resourcesOnly && option.GetData() is not LogicResourceData)
                        continue;
                    if (option.GetData() is LogicResourceData resource)
                    {
                        for (int j = 0; j < events.Size(); j++)
                            option.SetResourceCap(events[j].GetResourceCap(resource));
                    }
                    option.SetPercentIncrease(percent);
                    option.SetRecommended(source.IsBattleOptionRecommended(option, player));
                    options[slot].Add(option);
                }
            }
        }

        // The last choice of a battle can offer the rare resource of the crafting event.
        private LogicCalendarEventCrafting GetRareResourceEvent(int optionGroup)
        {
            if (!this.m_level.IsHomePvpBattle() || this.m_level.IsBorrowedArmyAttack() ||
                this.m_level.GetCalendar()?.GetFirstActiveCalendarEventOfType(LogicCalendarEventCrafting.EVENT_TYPE) is not LogicCalendarEventCrafting crafting || crafting.GetRareResource() == null)
                return null;
            return this.GetOptions(this.GetEvent(), optionGroup, false).Exists(options => options.Exists(option => IsRareResource(option, crafting))) ? crafting : null;
        }

        private static bool IsRareResource(LogicBattleOption option, LogicCalendarEventCrafting crafting)
        {
            return crafting != null && option.GetData() == crafting.GetRareResource() && option.GetEventId() == crafting.GetId();
        }

        private void DrawOptions(int id, int optionGroup, bool resourcesOnly, int type)
        {
            this.m_options.Clear();
            this.m_value48 = -1;
            var player = this.m_level.GetPlayerAvatar();
            var slots = this.GetOptions(this.GetEvent(), optionGroup, resourcesOnly);
            if (slots.Count == 0)
                return;

            var crafting = type == 103 ? this.GetRareResourceEvent(optionGroup) : null;
            int misses = 0;
            if (crafting != null)
            {
                if (player.GetVariableById(208) != crafting.GetId())
                {
                    player.SetVariableById(208, crafting.GetId());
                    player.SetVariableById(207, 0);
                }
                misses = LogicMath.Clamp(player.GetVariableById(207), 0, 3);
            }

            // After three battles without it the rare resource is certain.
            int rareSlot = misses == 3 ? slots.FindLastIndex(options => options.Exists(option => IsRareResource(option, crafting))) : -1;
            var random = this.GetRandom(id, 0);
            var excluded = new HashSet<LogicData>();
            for (int slot = 0; slot < slots.Count; slot++)
            {
                slots[slot].RemoveAll(option => excluded.Contains(option.GetData()));
                var choices = slot == rareSlot && !this.IsOffered(crafting.GetRareResource())
                    ? slots[slot].FindAll(option => IsRareResource(option, crafting))
                    : slots[slot].FindAll(option => !option.IsFull(player));
                if (choices.Count == 0)
                    choices = slots[slot];
                int total = 0;
                foreach (var option in choices)
                    total += option.GetWeight();
                if (total < 1)
                    continue;
                int roll = random.Rand(total);
                foreach (var option in choices)
                {
                    if ((roll -= option.GetWeight()) >= 0)
                        continue;
                    option.RollAmount(player, random);
                    this.m_options.Add(option);
                    if (option.IsUnique())
                        excluded.Add(option.GetData());
                    break;
                }
            }

            if (this.m_options.Size() == 0)
                return;
            if (crafting != null)
                player.SetVariableById(207, this.IsOffered(crafting.GetRareResource()) ? 0 : LogicMath.Min(misses, 2) + 1);

            var ids = new LogicArrayList<int>();
            var amounts = new LogicArrayList<int>();
            for (int i = 0; i < this.m_options.Size(); i++)
            {
                ids.Add(this.m_options[i].GetData().GetGlobalID());
                amounts.Add(this.m_options[i].GetAmount());
            }
            this.m_value48 = this.m_level.GetBattleLog()?.AddBattleOptions(type, ids, amounts) ?? -1;
        }

        private bool IsOffered(LogicResourceData resource)
        {
            for (int i = 0; i < this.m_options.Size(); i++)
                if (this.m_options[i].GetData() == resource)
                    return true;
            return false;
        }

        private int AutoSelect(int id)
        {
            if (this.m_options.Size() == 0)
                return 0;
            var random = this.GetRandom(id, 7919);
            var player = this.m_level.GetPlayerAvatar();
            var choices = new List<int>();
            for (int i = 0; i < this.m_options.Size(); i++)
            {
                if (this.m_options[i].IsFull(player))
                    continue;
                choices.Add(i);
            }
            if (choices.Count == 0)
                return random.Rand(this.m_options.Size());
            if (choices.Exists(i => this.m_options[i].GetData() is LogicResourceData))
                choices.RemoveAll(i => this.m_options[i].GetData() is not LogicResourceData);
            if (choices.Exists(i => this.m_options[i].GetRarity() == 2))
                choices.RemoveAll(i => this.m_options[i].GetRarity() < 2);
            if (choices.Exists(i => this.m_options[i].IsRecommended()))
                choices.RemoveAll(i => !this.m_options[i].IsRecommended());
            if (choices.Exists(i => this.m_options[i].IsAutoSelectPriority()))
                choices.RemoveAll(i => !this.m_options[i].IsAutoSelectPriority());
            return choices[random.Rand(choices.Count)];
        }

        public void OnBattleActionResponse(int type, int id, int data, int source)
        {
            int index = -1;
            if ((uint) (type - 100) <= 3 && this.m_pendingOptionIndices.Size() > 0)
            {
                index = this.m_pendingOptionIndices[0];
                this.m_pendingOptionIndices.Remove(0);
            }
            else if (type == 102)
                index = this.m_value60++;
            if (source == 1 || source == 2)
                data = this.AutoSelect(id);
            if (this.m_actionId == id)
            {
                this.Grant(data, index, source is 1 or 2 or 4);
                this.m_level.GetGameListener()?.BattleOptionSelected(data, source);
            }
            this.m_value48 = -1;
            this.m_actionId = -1;
            this.m_options.Clear();
            this.m_level.GetGameListener()?.BattleOptionsEnded();
        }

        private void Grant(int selected, int index, bool autoSelected)
        {
            if ((uint) selected >= this.m_options.Size())
                return;
            this.m_level.GetBattleLog()?.SetSelectedBattleOption(this.m_value48, selected, autoSelected);
            var option = this.m_options[selected];
            var player = this.m_level.GetPlayerAvatar();
            int amount = option.GetAmount();
            if (amount < 1 || player == null || this.m_level.GetState() is not (2 or 5))
                return;
            if (option.GetData() is LogicResourceData resource)
            {
                if (option.GetResourceCap() > 0)
                {
                    amount = LogicMath.Min(amount, option.GetResourceCap() - player.GetResourceCount(resource));
                    if (amount <= 0)
                        return;
                }
                this.m_level.GetBattleLog().IncreaseStolenResourceCount(resource, 0, amount);
                player.CommodityCountChangeHelper(0, resource, amount);
            }
            else
            {
                if (player.CommodityCountChangeHelper(0, option.GetData(), amount) < 1)
                    return;
                this.m_level.GetGameListener()?.BattleOptionCommodityGranted(0);
            }
            this.m_level.GetGameListener()?.BattleOptionGranted(option.GetData(), option.GetAmount(), index, option.GetEventId());
        }
    }
}
