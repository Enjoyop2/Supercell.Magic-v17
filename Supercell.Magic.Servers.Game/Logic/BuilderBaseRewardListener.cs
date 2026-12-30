using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Avatar.Change;
using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Servers.Game.Logic
{
	// Listen only during native loot delivery. Loading the level beforehand can
	// update the hall, refill camps and run other unrelated login migrations.
	internal sealed class BuilderBaseRewardListener : LogicAvatarChangeListener
	{
		private readonly LogicClientAvatar m_credited;
		private readonly int m_timestamp;

		internal BuilderBaseRewardListener(LogicClientAvatar credited, int timestamp)
		{
			m_credited = credited;
			m_timestamp = timestamp;
		}

		public override int GetCurrentTimestamp() => m_timestamp;

		public override void CommodityCountChanged(int commodityType, LogicData data, int count)
		{
			if (commodityType != 0)
				return;

			if (data is LogicResourceData resource)
				m_credited.SetResourceCount(resource, count);
			else if (data is LogicVariableData variable)
				m_credited.SetVariable(variable, count);
		}
	}
}