using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public class LogicResourcePackData : LogicData
	{
		private LogicResourceData m_resourceData;
		private int m_capacityPercentage;
		private int m_villageType;

		public LogicResourcePackData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicResourcePackData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_resourceData = LogicDataTables.GetResourceByName(GetValue("Resource", 0), this);
			m_capacityPercentage = GetIntegerValue("CapacityPercentage", 0);
			m_villageType = GetIntegerValue("VillageType", 0);

			if ((uint)m_villageType >= 2)
			{
				Debugger.Error("invalid VillageType");
			}
		}

		public LogicResourceData GetResourceData()
		{
			return m_resourceData;
		}

		public int GetCapacityPercentage()
		{
			return m_capacityPercentage;
		}

		public bool GetAvailableFor(int villageType)
		{
			return m_villageType == villageType;
		}

		public int GetResourceCount(LogicClientAvatar avatar)
		{
			int count = avatar.GetResourceCount(m_resourceData);
			int cap = avatar.GetResourceCap(m_resourceData);

			return m_capacityPercentage == 100 ? cap - count : m_capacityPercentage * cap / 100;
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

			return (cap > count || m_capacityPercentage != 100) &&
				   (packCount <= cap - count || cap <= count || m_capacityPercentage > 99);
		}
	}
}