namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Titan.CSV;

    public class LogicSuperLicenceData : LogicData
    {
        private LogicCombatItemData m_original;
        private LogicCombatItemData m_replacement;
        private int m_minOriginalLevel;
        private int m_duration;
        private int m_cooldown;
        private LogicResourceData m_resource;
        private int m_resourceCost;
        private LogicNpcData m_trialNPC;
        private bool m_enabledByCalendar;

        public LogicSuperLicenceData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicSuperLicenceData.
        }

        public int GetCooldown() => this.m_cooldown;
        public LogicNpcData GetTrialNPC() => this.m_trialNPC;

        public override void CreateReferences()
        {
            base.CreateReferences();
            this.m_original = LogicDataTables.GetCombatItemByName(this.GetValue("Original", 0), this);
            this.m_replacement = LogicDataTables.GetCombatItemByName(this.GetValue("Replacement", 0), this);
            this.m_minOriginalLevel = this.GetIntegerValue("MinOriginalLevel", 0);
            this.m_duration = 3600 * this.GetIntegerValue("DurationH", 0);
            this.m_cooldown = 3600 * this.GetIntegerValue("CooldownH", 0);
            this.m_resource = LogicDataTables.GetResourceByName(this.GetValue("Resource", 0), this);
            this.m_resourceCost = this.GetIntegerValue("ResourceCost", 0);
            this.m_trialNPC = LogicDataTables.GetNpcByName(this.GetValue("TrialNPC", 0), this);
            this.m_enabledByCalendar = this.GetBooleanValue("EnabledByCalendar", 0);
        }

        public LogicCombatItemData GetOriginal()
        {
            return this.m_original;
        }

        public LogicCombatItemData GetReplacement()
        {
            return this.m_replacement;
        }

        public int GetMinOriginalLevel()
        {
            return this.m_minOriginalLevel;
        }

        public int GetDuration()
        {
            return this.m_duration;
        }

        public LogicResourceData GetResource()
        {
            return this.m_resource;
        }

        public int GetResourceCost()
        {
            return this.m_resourceCost;
        }

        public override bool IsEnableByCalendar()
        {
            return this.m_enabledByCalendar;
        }

        public bool IsEnabled(LogicCalendar calendar)
        {
            return calendar.IsEnabled(this);
        }

        public LogicBoosterData GetBooster()
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.BOOSTER);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicBoosterData booster = (LogicBoosterData) table.GetItemAt(i);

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
                LogicSuperLicenceData licence = (LogicSuperLicenceData) table.GetItemAt(i);

                if (licence.m_replacement == data)
                {
                    return licence;
                }
            }

            return null;
        }
    }
}
