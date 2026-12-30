using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicWeaponData (weapons).</summary>
	public class LogicWeaponData : LogicGameObjectData
	{
		private int i_upgradeLevelCount;
		private bool b_copyOwnerUpgradeLevel;

		private int i_value148;
		private int i_value152;
		private int i_value156;
		private string s_value160;
		private LogicWeaponComponentData[] m_componentData;
		private string s_value192;
		private LogicData[] m_value208;

		public LogicWeaponData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicWeaponData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			// LogicWeaponData::createReferences (0x100AA5C3C).
			i_upgradeLevelCount = m_row.GetBiggestArraySize();
			s_value160 = GetValue("SWF", 0);
			i_value148 = GetIntegerValue("HighlightEffectRed", 0);
			i_value152 = GetIntegerValue("HighlightEffectGreen", 0);
			i_value156 = GetIntegerValue("HighlightEffectBlue", 0);
			b_copyOwnerUpgradeLevel = GetBooleanValue("CopyOwnerUpgradeLevel", 0);
			m_componentData = new LogicWeaponComponentData[i_upgradeLevelCount];

			for (int i = 0; i < i_upgradeLevelCount; i++)
			{
				m_componentData[i] = new LogicWeaponComponentData();
				m_componentData[i].CreateReferences(m_row, this, i);
			}

			s_value192 = GetValue("ShortTID", 0);
			m_value208 = new LogicData[i_upgradeLevelCount];

			int scenarioCount = GetArraySize("PreviewScenario");
			LogicData scenario = null;

			for (int i = 0; i < i_upgradeLevelCount; i++)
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
			return i_upgradeLevelCount;
		}

		/// <summary>A weapon that takes the level of its building has no upgrade of its own.</summary>
		public bool CopyOwnerUpgradeLevel()
		{
			return b_copyOwnerUpgradeLevel;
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