namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicEventRewardTrackConfig: the track as its calendar event describes it.</summary>
    public class LogicEventRewardTrackConfig
    {
        private bool m_scaleByTH;

        private readonly LogicArrayList<LogicEventRewardTrackTier> m_tiers = new LogicArrayList<LogicEventRewardTrackTier>();

        public bool IsScaleByTH()
        {
            return this.m_scaleByTH;
        }

        public LogicArrayList<LogicEventRewardTrackTier> GetTiers()
        {
            return this.m_tiers;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_scaleByTH = LogicJSONHelper.GetBool(jsonObject, "scaleByTH");
            LogicEventRewardTrackTier.Load(jsonObject.GetJSONArray("tiers"), this.m_tiers);
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("scaleByTH", new LogicJSONBoolean(this.m_scaleByTH));

            if (this.m_tiers.Size() > 0)
            {
                jsonObject.Put("tiers", LogicEventRewardTrackTier.Save(this.m_tiers));
            }

            return jsonObject;
        }
    }
}
