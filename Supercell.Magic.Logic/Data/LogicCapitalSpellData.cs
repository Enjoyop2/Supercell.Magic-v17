using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>A spell of the Clan Capital.</summary>
	public class LogicCapitalSpellData : LogicSpellData
	{
		private int m_capitalAttackCount;

		public LogicCapitalSpellData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCapitalSpellData.
		}

		/// <summary>v17.360.13 LogicCapitalSpellData::createReferences (0x1009ECCE8).</summary>
		public override void CreateReferences()
		{
			base.CreateReferences();
			m_capitalAttackCount = GetIntegerValue("CapitalAttackCount", 0);
		}

		public override int GetCapitalAttackCount()
		{
			return m_capitalAttackCount;
		}
	}
}