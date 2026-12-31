namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicEmoteManager : LogicBattleActionListener
    {
        private readonly LogicLevel m_level;
        private readonly SortedSet<int> m_seen = new();
        private bool m_value36;

        public LogicEmoteManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void GiveEmote(LogicEmoteData data, int source, int value1, int value2)
        {
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            if (data == null || player == null || player.HasEmote(data))
                return;

            player.CommodityCountChangeHelper(0, data, 1, false, source);
            this.m_level.GetGameListener()?.EmoteUnlocked(data, source, value1, value2);
            this.GiveSetBonus(data.GetSetID());
        }

        private void GiveSetBonus(int setId)
        {
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            if (setId == 0 || player == null)
                return;

            LogicEmoteData bonus = null;
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.EMOTE);
            for (int i = 0; i < table.GetItemCount(); i++)
            {
                var member = (LogicEmoteData) table.GetItemAt(i);
                if (member == null || member.GetSetID() != setId)
                    continue;
                if (member.GetIsBonusEmote())
                    bonus = member;
                else if (!player.HasEmote(member))
                    return;
            }
            if (bonus != null && !player.HasEmote(bonus))
            {
                this.GiveEmote(bonus, 4, 0, 0);
                this.m_level.GetGameListener()?.EmoteSetUnlocked(setId);
            }
        }

        public void LoadingFinished()
        {
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            this.m_seen.RemoveWhere(id => LogicDataTables.GetDataById(id) is LogicEmoteData emote && !this.HasEmote(emote));
            for (int i = 0; player != null && i < 6; i++)
                if (!this.HasEmote(LogicDataTables.GetDataById(player.GetEmoteActionSlot(i)) as LogicEmoteData))
                    player.SetEmoteActionSlot(i, 0);

            this.GiveDefaultEmotes();

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.EMOTE);
            for (int i = 0; i < (table?.GetItemCount() ?? 0); i++)
                if (table.GetItemAt(i) is LogicEmoteData emote)
                    this.GiveSetBonus(emote.GetSetID());
        }

        public void GiveDefaultEmotes()
        {
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            if (this.m_level.GetState() != 1 || player == null || player.GetTownHallLevel() < LogicDataTables.GetGlobals().GetMinTownHallLevelForEmotes())
                return;

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.EMOTE);
            for (int i = 0; i < (table?.GetItemCount() ?? 0); i++)
            {
                if (table.GetItemAt(i) is not LogicEmoteData emote || !emote.GetDefaultSet() || emote.GetDisabled())
                    continue;

                this.GiveEmote(emote, 8, 0, 0);
                this.SetSeen(emote);
                for (int j = 0; j < table.GetItemCount(); j++)
                {
                    if (table.GetItemAt(j) is LogicEmoteData bonus && bonus.GetSetID() == emote.GetSetID() && bonus.GetIsBonusEmote())
                    {
                        this.SetSeen(bonus);
                        break;
                    }
                }
            }
        }

        public void RemoveEmote(LogicEmoteData emote)
        {
            if (!this.HasEmote(emote))
                return;

            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            player.CommodityCountChangeHelper(0, emote, -1);
            this.m_seen.Remove(emote.GetGlobalID());
            for (int i = 0; i < 6; i++)
                if (player.GetEmoteActionSlot(i) == emote.GetGlobalID())
                    player.SetEmoteActionSlot(i, 0);
        }

        public void ClearEmotes()
        {
            this.m_seen.Clear();
            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            if (player == null)
                return;

            LogicArrayList<LogicData> owned = player.GetEmotes();
            while (owned.Size() > 0)
                player.CommodityCountChangeHelper(0, owned[0], -1);

            for (int i = 0; i < 6; i++)
                player.SetEmoteActionSlot(i, 0);
        }

        public bool HasEmote(LogicEmoteData emote) => emote != null && this.m_level.GetPlayerAvatar()?.HasEmote(emote) == true;

        public void AddEmote(LogicEmoteData emote, int source, LogicResourceData resource, int cost)
        {
            this.GiveEmote(emote, source, resource?.GetGlobalID() ?? 0, cost);
        }

        public void SetSeen(LogicEmoteData emote)
        {
            if (this.HasEmote(emote))
                this.m_seen.Add(emote.GetGlobalID());
        }

        public bool SetActionEmote(int slot, LogicEmoteData emote)
        {
            var player = this.m_level.GetPlayerAvatar();
            if (player == null || (uint) slot >= 6 || emote != null && !player.HasEmote(emote))
                return false;
            player.SetEmoteActionSlot(slot, emote?.GetGlobalID() ?? 0);
            return true;
        }

        public void BattleFinalized()
        {
            if (this.m_value36 || !this.CanSendBattleEmote())
                return;

            this.m_value36 = true;
            this.m_level.GetGameMode().GetBattleActionManager().AddAction(200, 5000, this);
        }

        private bool CanSendBattleEmote()
        {
            if (this.m_level.GetState() != 2 || this.m_level.IsBorrowedArmyAttack() ||
                this.m_level.GetGameMode().GetConfiguration()?.IsDynamicFeatureFlagOn("Emotes", true) == false)
                return false;

            LogicClientAvatar player = this.m_level.GetPlayerAvatar();
            return player != null && player.GetTownHallLevel() >= LogicDataTables.GetGlobals().GetMinTownHallLevelForEmotes() &&
                   player.GetEmotes().Size() > 0;
        }

        public void OnBattleActionStarted(int type, int id)
        {
        }

        // Source 2 is a skipped emote.
        public void OnBattleActionResponse(int type, int id, int data, int source)
        {
            if (type == 200)
                this.m_level.GetBattleLog()?.SetEmote(source == 2 ? 0 : LogicEmoteManager.GetUsableEmote(this.m_level.GetPlayerAvatar(), data));
        }

        public static int GetUsableEmote(LogicAvatar avatar, int globalId)
        {
            return globalId != 0 && avatar != null && LogicDataTables.GetDataById(globalId, LogicDataType.EMOTE) is LogicEmoteData emote &&
                   avatar.HasEmote(emote) && !emote.GetDisabled() ? globalId : 0;
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_seen.Clear();
            var ids = json.GetJSONArray("seen");
            for (int i = 0; i < (ids?.Size() ?? 0); i++)
                if (ids.GetJSONNumber(i) is LogicJSONNumber id && GlobalID.GetClassID(id.GetIntValue()) == (int) LogicDataType.EMOTE + 1)
                    this.m_seen.Add(id.GetIntValue());
        }

        internal LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            if (this.m_seen.Count > 0)
            {
                var ids = new LogicJSONArray();
                foreach (int id in this.m_seen)
                    ids.Add(new LogicJSONNumber(id));
                json.Put("seen", ids);
            }
            return json;
        }
    }
}
