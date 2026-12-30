using Supercell.Magic.Logic.Data;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>
	///     v17.360.13 LogicSafeResourceStorageComponent: the resources that wait in a loot cart until the player collects them.
	///     Attackers cannot take them, so a battle snapshot does not have them.
	/// </summary>
	public class LogicSafeResourceStorageComponent : LogicComponent
	{
		private readonly int[] m_max;
		private readonly int[] m_count;

		// Identifies the filling that the player can collect.
		private long m_collectId;

		public LogicSafeResourceStorageComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_max = new int[LogicDataTables.GetTable(LogicDataType.RESOURCE).GetItemCount()];
			m_count = new int[m_max.Length];
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.SAFE_RESOURCE_STORAGE;
		}

		public int GetResourceTypeCount()
		{
			return m_count.Length;
		}

		public int GetCount(int idx)
		{
			return m_count[idx];
		}

		public int GetCount(LogicResourceData data)
		{
			return data != null ? m_count[data.GetInstanceID()] : 0;
		}

		/// <summary>Takes more than the limit too. Only the loot of a defended attack stays below it.</summary>
		public void SetCount(int idx, int count)
		{
			m_count[idx] = LogicMath.Max(count, 0);
		}

		public void SetCount(LogicResourceData data, int count)
		{
			if (data != null)
			{
				SetCount(data.GetInstanceID(), count);
			}
		}

		public int GetMax(int idx)
		{
			return m_max[idx];
		}

		public int GetMax(LogicResourceData data)
		{
			return data != null ? m_max[data.GetInstanceID()] : 0;
		}

		public void SetMaxArray(LogicArrayList<int> max)
		{
			for (int i = 0; i < max.Size(); i++)
			{
				m_max[i] = max[i];
			}

			m_parent.GetLevel().RefreshResourceCaps();
		}

		public void SetCollectId(LogicLong collectId)
		{
			m_collectId = collectId;
		}

		public bool IsEmpty()
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			for (int i = 0; i < m_count.Length; i++)
			{
				LogicResourceData data = (LogicResourceData)table.GetItemAt(i);

				if (!data.IsPremiumCurrency() && data.GetWarResourceReferenceData() == null && m_count[i] > 0)
				{
					return false;
				}
			}

			return true;
		}

		/// <summary>The key of a resource that a loot cart can hold, or null.</summary>
		private static string GetJSONKey(LogicData data)
		{
			if (data == LogicDataTables.GetGoldData())
			{
				return "defg";
			}

			if (data == LogicDataTables.GetElixirData())
			{
				return "defe";
			}

			if (data == LogicDataTables.GetDarkElixirData())
			{
				return "defde";
			}

			return data == LogicDataTables.GetElixir2Data() ? "defe2" : null;
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);

			jsonObject.Put("colId", new LogicJSONNumber(m_collectId));

			for (int i = 0; i < m_count.Length; i++)
			{
				if (m_count[i] > 0)
				{
					jsonObject.Put(LogicSafeResourceStorageComponent.GetJSONKey(table.GetItemAt(i)), new LogicJSONNumber(m_count[i]));
				}
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.RESOURCE);
			LogicJSONNumber collectIdNumber = jsonObject.GetJSONNumber("colId");

			if (collectIdNumber != null)
			{
				m_collectId = collectIdNumber.GetLongValue();
			}

			for (int i = 0; i < m_count.Length; i++)
			{
				string key = LogicSafeResourceStorageComponent.GetJSONKey(table.GetItemAt(i));
				LogicJSONNumber countNumber = key != null ? jsonObject.GetJSONNumber(key) : null;

				if (countNumber != null)
				{
					m_count[i] = LogicMath.Max(countNumber.GetIntValue(), 0);
				}
			}
		}
	}
}