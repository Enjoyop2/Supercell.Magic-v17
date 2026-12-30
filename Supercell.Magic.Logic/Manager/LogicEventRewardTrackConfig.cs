using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicEventRewardTrackConfig: the track as its calendar event describes it.</summary>
	public class LogicEventRewardTrackConfig
	{
		private bool b_scaleByTH;

		private readonly LogicArrayList<LogicEventRewardTrackTier> m_tiers = new LogicArrayList<LogicEventRewardTrackTier>();

		public bool IsScaleByTH()
		{
			return b_scaleByTH;
		}

		public LogicArrayList<LogicEventRewardTrackTier> GetTiers()
		{
			return m_tiers;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			b_scaleByTH = LogicJSONHelper.GetBool(jsonObject, "scaleByTH");
			LogicEventRewardTrackTier.Load(jsonObject.GetJSONArray("tiers"), m_tiers);
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("scaleByTH", new LogicJSONBoolean(b_scaleByTH));

			if (m_tiers.Size() > 0)
			{
				jsonObject.Put("tiers", LogicEventRewardTrackTier.Save(m_tiers));
			}

			return jsonObject;
		}
	}
}