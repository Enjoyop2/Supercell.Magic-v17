namespace Supercell.Magic.Logic.Manager
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;

    public sealed class LogicCraftingManager
    {
        private readonly LogicClientAvatar m_avatar;
        private readonly Dictionary<int, int> m_limits = new Dictionary<int, int>();
        private readonly int m_eventId;

        public LogicCraftingManager(LogicClientAvatar avatar, int eventId)
        {
            this.m_avatar = avatar;
            this.m_eventId = eventId;
        }

        public int GetEventId() => this.m_eventId;
        public void SetResourceLimit(LogicResourceData resource, int limit) => this.m_limits[resource.GetGlobalID()] = limit;

        public int GetTradeAmount(LogicResourceData resource, int requested)
        {
            int limit = this.m_limits.GetValueOrDefault(resource.GetGlobalID());
            if (this.m_avatar == null || limit <= 0)
                return requested;
            return System.Math.Min(requested, System.Math.Max(0, limit - this.m_avatar.GetResourceCount(resource)));
        }
    }
}
