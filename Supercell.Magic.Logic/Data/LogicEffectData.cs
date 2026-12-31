namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicEffectData : LogicData
    {
        private static LogicEffectData m_pRecall;

        private bool m_looping;
        private bool m_targeted;

        public LogicEffectData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicEffectData.
        }

        internal static void InitGlobalEffects()
        {
            LogicData caller = LogicDataTables.GetTable(LogicDataType.EFFECT).GetItemAt(0);
            LogicEffectData.m_pRecall = LogicDataTables.GetEffectByName("Recall Disappear", caller);
        }

        internal static LogicEffectData GetRecall()
        {
            return LogicEffectData.m_pRecall;
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_looping = this.GetBooleanValue("Looping", 0);
            this.m_targeted = this.GetBooleanValue("Targeted", 0);
        }

        public bool GetLooping()
        {
            return this.m_looping;
        }

        public bool GetTargeted()
        {
            return this.m_targeted;
        }
    }
}