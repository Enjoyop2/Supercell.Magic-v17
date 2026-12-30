using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicResourcePackData : LogicData
	{
		private int
			i_capacityPercentage,
			i_villageType;

		private LogicResourceData m_resourceData;

		public LogicResourcePackData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicResourcePackData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_resourceData = LogicDataTables.GetResourceByName(GetValue("Resource", 0), this);
			i_capacityPercentage = GetIntegerValue("CapacityPercentage", 0);
			i_villageType = GetIntegerValue("VillageType", 0);

			if ((uint)i_villageType >= 2)
			{
				Debugger.Error("invalid VillageType");
			}
		}

		public LogicResourceData GetResourceData() =>
			m_resourceData;

		public int GetCapacityPercentage() =>
			i_capacityPercentage;

		public bool GetAvailableFor(int villageType) =>
			i_villageType == villageType;

		public int GetResourceCount(LogicClientAvatar avatar)
		{
			int count = avatar.GetResourceCount(m_resourceData);
			int cap = avatar.GetResourceCap(m_resourceData);

			return i_capacityPercentage == 100 ? cap - count : i_capacityPercentage * cap / 100;
		}

		public bool ShowInShop(LogicClientAvatar avatar)
		{
			int packCount = GetResourceCount(avatar);

			if (packCount < 1)
			{
				return false;
			}

			if (m_resourceData == LogicDataTables.GetDarkElixirData() && !avatar.IsDarkElixirUnlocked())
			{
				return false;
			}

			int count = avatar.GetResourceCount(m_resourceData);
			int cap = avatar.GetResourceCap(m_resourceData);

			return (cap > count || i_capacityPercentage != 100) &&
				   (packCount <= cap - count || cap <= count || i_capacityPercentage > 99);
		}
	}
}