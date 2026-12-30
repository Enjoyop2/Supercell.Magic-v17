using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicWeaponData (weapons).</summary>
	public class LogicWeaponData : LogicGameObjectData
	{
		private int m_upgradeLevelCount;
		private bool m_copyOwnerUpgradeLevel;

		private int m_value148;
		private int m_value152;
		private int m_value156;
		private string m_value160;
		private LogicWeaponComponentData[] m_componentData;
		private string m_value192;
		private LogicData[] m_value208;

		public LogicWeaponData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicWeaponData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			// LogicWeaponData::createReferences (0x100AA5C3C).
			m_upgradeLevelCount = m_row.GetBiggestArraySize();
			m_value160 = GetValue("SWF", 0);
			m_value148 = GetIntegerValue("HighlightEffectRed", 0);
			m_value152 = GetIntegerValue("HighlightEffectGreen", 0);
			m_value156 = GetIntegerValue("HighlightEffectBlue", 0);
			m_copyOwnerUpgradeLevel = GetBooleanValue("CopyOwnerUpgradeLevel", 0);
			m_componentData = new LogicWeaponComponentData[m_upgradeLevelCount];

			for (int i = 0; i < m_upgradeLevelCount; i++)
			{
				m_componentData[i] = new LogicWeaponComponentData();
				m_componentData[i].CreateReferences(m_row, this, i);
			}

			m_value192 = GetValue("ShortTID", 0);
			m_value208 = new LogicData[m_upgradeLevelCount];

			int scenarioCount = GetArraySize("PreviewScenario");
			LogicData scenario = null;

			for (int i = 0; i < m_upgradeLevelCount; i++)
			{
				if (i < scenarioCount)
				{
					string name = GetValue("PreviewScenario", i);

					if (name.Length > 0)
					{
						scenario = LogicDataTables.GetPreviewScenarioByName(name, this);
					}
				}

				m_value208[i] = scenario;
			}
		}

		public int GetUpgradeLevelCount()
		{
			return m_upgradeLevelCount;
		}

		/// <summary>A weapon that takes the level of its building has no upgrade of its own.</summary>
		public bool CopyOwnerUpgradeLevel()
		{
			return m_copyOwnerUpgradeLevel;
		}

		public LogicWeaponComponentData GetComponentData(int upgLevel)
		{
			return m_componentData[upgLevel];
		}

		public LogicBoosterData GetStartUpgradeBooster()
		{
			return LogicGamePlayUtil.GetUpgradeBoosterData(this);
		}

		public int GetStartUpgradeBoosterCost()
		{
			return 1;
		}
	}
}