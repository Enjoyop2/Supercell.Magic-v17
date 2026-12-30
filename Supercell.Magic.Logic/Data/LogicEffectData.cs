using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicEffectData : LogicData
	{
		private bool
			b_looping,
			b_targeted;

		private static LogicEffectData m_pRecall; // LogicEffectData::sm_pRecall

		public LogicEffectData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicEffectData.
		}

		internal static void InitGlobalEffects()
		{
			// LogicEffectData::initGlobalEffects (0x100A2B6E8) uses the first effect row for reference diagnostics.
			LogicData caller = LogicDataTables.GetTable(LogicDataType.EFFECT).GetItemAt(0);
			LogicEffectData.m_pRecall = LogicDataTables.GetEffectByName("Recall Disappear", caller);
		}

		internal static LogicEffectData GetRecall() =>
			LogicEffectData.m_pRecall;

		public override void CreateReferences()
		{
			base.CreateReferences();

			// LogicEffectData::createReferences, offsets 341 and 342 (0x100A2A6BC).
			b_looping = GetBooleanValue("Looping", 0);
			b_targeted = GetBooleanValue("Targeted", 0);
		}

		public bool GetLooping() =>
			b_looping;

		public bool GetTargeted() =>
			b_targeted;
	}
}