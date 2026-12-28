namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicLastSeenManager: what the player already looked at.</summary>
    public class LogicLastSeenManager
    {
        private const int SEEN_TYPE_COUNT = 4;

        private readonly LogicArrayList<int> m_lastSeen = new LogicArrayList<int>();
        private readonly LogicArrayList<LogicData> m_leagueShopSeen = new LogicArrayList<LogicData>();

        public int GetLastSeen(int seenType)
        {
            return seenType < LogicLastSeenManager.SEEN_TYPE_COUNT && seenType < this.m_lastSeen.Size() ? this.m_lastSeen[seenType] : 0;
        }

        public bool SetLastSeen(int seenType, int value)
        {
            if (seenType >= LogicLastSeenManager.SEEN_TYPE_COUNT)
            {
                return false;
            }

            while (this.m_lastSeen.Size() <= seenType)
            {
                this.m_lastSeen.Add(0);
            }

            this.m_lastSeen[seenType] = value;
            return true;
        }

        /// <summary>Only hero equipment is shown as new.</summary>
        public bool IsLeagueMedalShopItemSeen(LogicData data)
        {
            return data.GetDataType() != LogicDataType.CHARACTER_ITEM || this.m_leagueShopSeen.IndexOf(data) != -1;
        }

        public void SetLeagueMedalShopItemSeen(LogicData data, bool seen)
        {
            if (data.GetDataType() != LogicDataType.CHARACTER_ITEM)
            {
                return;
            }

            int index = this.m_leagueShopSeen.IndexOf(data);

            if (seen && index == -1)
            {
                this.m_leagueShopSeen.Add(data);
            }
            else if (!seen && index != -1)
            {
                this.m_leagueShopSeen.Remove(index);
            }
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONHelper.CopyIntArray(jsonObject.GetJSONArray("lastSeen"), this.m_lastSeen, 0);

            LogicJSONArray leagueShopSeenArray = jsonObject.GetJSONArray("leagueShopSeen");

            for (int i = 0; leagueShopSeenArray != null && i < leagueShopSeenArray.Size(); i++)
            {
                this.m_leagueShopSeen.Add(LogicDataTables.GetDataById((leagueShopSeenArray.Get(i) as LogicJSONNumber)?.GetIntValue() ?? 0));
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_lastSeen.Size() > 0)
            {
                jsonObject.Put("lastSeen", LogicJSONHelper.CreateJSONArray(this.m_lastSeen));
            }

            if (this.m_leagueShopSeen.Size() > 0)
            {
                jsonObject.Put("leagueShopSeen", LogicJSONHelper.CreateJSONArray(this.m_leagueShopSeen));
            }

            return jsonObject;
        }
    }
}
