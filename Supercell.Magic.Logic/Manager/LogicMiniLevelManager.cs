using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>
	///     v17.360.13 LogicMiniLevelManager: counts the mini levels of a home and remembers the ones that went away, with the
	///     resources that the player gets back for them.
	/// </summary>
	public class LogicMiniLevelManager
	{
		private LogicLevel m_level;

		private int m_miniLevelCount;
		private int m_loadedMiniLevelCount;
		private bool m_hasEverSeenInfoScreens;

		private LogicArrayList<LogicData> m_removedBuildingData;
		private LogicArrayList<LogicData> m_refundResourceData;
		private LogicArrayList<int> m_refundAmount;
		private LogicArrayList<LogicMiniLevelUpgradeEntry> m_upgradeEntries;

		public LogicMiniLevelManager(LogicLevel level)
		{
			m_level = level;
			m_removedBuildingData = new LogicArrayList<LogicData>();
			m_refundResourceData = new LogicArrayList<LogicData>();
			m_refundAmount = new LogicArrayList<int>();
			m_upgradeEntries = new LogicArrayList<LogicMiniLevelUpgradeEntry>();
		}

		public void Destruct()
		{
			m_removedBuildingData = null;
			m_refundResourceData = null;
			m_refundAmount = null;
			m_upgradeEntries = null;
			m_level = null;
		}

		public int GetMiniLevelCount()
		{
			return m_miniLevelCount;
		}

		public void MiniLevelAdded()
		{
			m_miniLevelCount += 1;
		}

		public void AddLoadedMiniLevels(int count)
		{
			m_loadedMiniLevelCount += count;
		}

		public void MiniLevelsRemoved(LogicBuilding building)
		{
			if (m_removedBuildingData.IndexOf(building.GetBuildingData()) == -1)
			{
				m_removedBuildingData.Add(building.GetBuildingData());
			}

			LogicMiniLevelUpgradeEntry entry = RemoveUpgradeEntry(building);

			if (entry != null && entry.GetResourceData() != null && entry.GetCost() > 0)
			{
				AddRefundData(entry.GetResourceData(), entry.GetCost());
			}
		}

		public int GetRemovedBuildingCount()
		{
			return m_removedBuildingData.Size();
		}

		public LogicArrayList<LogicData> GetRefundResourceData()
		{
			return m_refundResourceData;
		}

		public LogicArrayList<int> GetRefundAmount()
		{
			return m_refundAmount;
		}

		/// <summary>The player has seen which mini levels went away, and has the refund.</summary>
		public void RemovedLevelsAcknowledged()
		{
			m_removedBuildingData.Clear();
			m_refundResourceData.Clear();
			m_refundAmount.Clear();
		}

		public bool HasEverSeenInfoScreens()
		{
			return m_hasEverSeenInfoScreens;
		}

		public void SetHasEverSeenInfoScreens(bool value)
		{
			m_hasEverSeenInfoScreens = value;
		}

		public void UpgradeStarted(LogicBuilding building, LogicResourceData resourceData, int cost)
		{
			m_upgradeEntries.Add(new LogicMiniLevelUpgradeEntry(building.GetGlobalID(), resourceData, cost));
		}

		public void UpgradeCompleted(LogicBuilding building)
		{
			RemoveUpgradeEntry(building);
		}

		public void UpgradeCanceled(LogicBuilding building, int refundPercentage)
		{
			LogicMiniLevelUpgradeEntry entry = RemoveUpgradeEntry(building);

			if (entry != null && entry.GetResourceData() != null)
			{
				m_level.GetHomeOwnerAvatar().CommodityCountChangeHelper(0, entry.GetResourceData(), LogicMath.Max(entry.GetCost() * refundPercentage / 100, 0));
			}
		}

		private LogicMiniLevelUpgradeEntry RemoveUpgradeEntry(LogicBuilding building)
		{
			for (int i = 0; i < m_upgradeEntries.Size(); i++)
			{
				LogicMiniLevelUpgradeEntry entry = m_upgradeEntries[i];

				if (entry != null && entry.GetGameObjectId() == building.GetGlobalID())
				{
					m_upgradeEntries.Remove(i);
					return entry;
				}
			}

			return null;
		}

		private void AddRefundData(LogicResourceData data, int amount)
		{
			int index = m_refundResourceData.IndexOf(data);

			if (index == -1)
			{
				m_refundResourceData.Add(data);
				m_refundAmount.Add(amount);
			}
			else
			{
				m_refundAmount[index] += amount;
			}
		}

		public void LoadingFinished()
		{
			m_miniLevelCount = LogicMath.Max(m_miniLevelCount, m_loadedMiniLevelCount);
			m_loadedMiniLevelCount = 0;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("cnt", new LogicJSONNumber(m_miniLevelCount));
			jsonObject.Put("m_hasEverSeenInfoScreens", new LogicJSONBoolean(m_hasEverSeenInfoScreens));

			if (m_removedBuildingData.Size() > 0)
			{
				jsonObject.Put("bld", LogicJSONHelper.CreateJSONArray(m_removedBuildingData));
			}

			if (m_refundResourceData.Size() > 0)
			{
				jsonObject.Put("res", LogicJSONHelper.CreateJSONArray(m_refundResourceData));
			}

			if (m_refundAmount.Size() > 0)
			{
				jsonObject.Put("amount", LogicJSONHelper.CreateJSONArray(m_refundAmount));
			}

			if (m_upgradeEntries.Size() > 0)
			{
				LogicJSONArray upgradeArray = new LogicJSONArray(m_upgradeEntries.Size());

				for (int i = 0; i < m_upgradeEntries.Size(); i++)
				{
					upgradeArray.Add((LogicJSONNode)m_upgradeEntries[i]?.Save() ?? new LogicJSONNull());
				}

				jsonObject.Put("upg", upgradeArray);
			}

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_miniLevelCount = LogicJSONHelper.GetInt(jsonObject, "cnt", 0);
			m_hasEverSeenInfoScreens = LogicJSONHelper.GetBool(jsonObject, "m_hasEverSeenInfoScreens");

			LogicJSONHelper.CopyDataArray(jsonObject.GetJSONArray("bld"), m_removedBuildingData, LogicDataType.BUILDING);
			LogicJSONHelper.CopyDataArray(jsonObject.GetJSONArray("res"), m_refundResourceData, LogicDataType.RESOURCE);

			m_refundAmount.Clear();
			m_upgradeEntries.Clear();

			LogicJSONArray amountArray = jsonObject.GetJSONArray("amount");

			for (int i = 0; amountArray != null && i < amountArray.Size(); i++)
			{
				m_refundAmount.Add(amountArray.GetJSONNumber(i)?.GetIntValue() ?? 0);
			}

			LogicJSONArray upgradeArray = jsonObject.GetJSONArray("upg");

			for (int i = 0; upgradeArray != null && i < upgradeArray.Size(); i++)
			{
				LogicMiniLevelUpgradeEntry entry = null;

				if (upgradeArray.Get(i) is LogicJSONObject entryObject)
				{
					entry = new LogicMiniLevelUpgradeEntry();
					entry.Load(entryObject);
				}

				m_upgradeEntries.Add(entry);
			}
		}
	}
}