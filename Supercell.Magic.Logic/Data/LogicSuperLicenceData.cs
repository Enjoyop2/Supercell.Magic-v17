using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicSuperLicenceData : LogicData
	{
		private LogicCombatItemData m_original;
		private LogicCombatItemData m_replacement;
		private LogicResourceData m_resource;

		private int m_minOriginalLevel;
		private int m_duration;
		private int m_resourceCost;

		private bool m_enabledByCalendar;

		public LogicSuperLicenceData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicSuperLicenceData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_original = LogicDataTables.GetCombatItemByName(GetValue("Original", 0), this);
			m_replacement = LogicDataTables.GetCombatItemByName(GetValue("Replacement", 0), this);
			m_minOriginalLevel = GetIntegerValue("MinOriginalLevel", 0);
			m_duration = 3600 * GetIntegerValue("DurationH", 0);
			m_resource = LogicDataTables.GetResourceByName(GetValue("Resource", 0), this);
			m_resourceCost = GetIntegerValue("ResourceCost", 0);
			m_enabledByCalendar = GetBooleanValue("EnabledByCalendar", 0);
		}

		public LogicCombatItemData GetOriginal()
		{
			return m_original;
		}

		public LogicCombatItemData GetReplacement()
		{
			return m_replacement;
		}

		public int GetMinOriginalLevel()
		{
			return m_minOriginalLevel;
		}

		/// <summary>How long the licence lasts, in seconds.</summary>
		public int GetDuration()
		{
			return m_duration;
		}

		public LogicResourceData GetResource()
		{
			return m_resource;
		}

		public int GetResourceCost()
		{
			return m_resourceCost;
		}

		public override bool IsEnableByCalendar()
		{
			return m_enabledByCalendar;
		}

		public bool IsEnabled(LogicCalendar calendar)
		{
			// v17.360.13 LogicSuperLicenceData::isEnabled (0x100A8715C)
			return calendar.IsEnabled(this);
		}

		/// <summary>The potion that pays for a licence.</summary>
		public LogicBoosterData GetBooster()
		{
			// v17.360.13 LogicSuperLicenceData::getBooster (0x100A87170)
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BOOSTER);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicBoosterData booster = (LogicBoosterData)table.GetItemAt(i);

				if (booster.IsSuperTroop() && booster.IsStartAndFinishUpgrade())
				{
					return booster;
				}
			}

			return null;
		}

		public static LogicSuperLicenceData FindLicenceGivingItem(LogicCombatItemData data)
		{
			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicSuperLicenceData licence = (LogicSuperLicenceData)table.GetItemAt(i);

				if (licence.m_replacement == data)
				{
					return licence;
				}
			}

			return null;
		}
	}
}