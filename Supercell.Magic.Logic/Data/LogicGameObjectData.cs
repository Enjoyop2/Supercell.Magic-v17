using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public abstract class LogicGameObjectData : LogicData
	{
		protected int m_villageType;
		private int i_stage;

		protected LogicGameObjectData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			m_villageType = -1;
		}

		public override void CreateReferences()
		{
			base.CreateReferences();
			int columnIndex = m_row.GetColumnIndexByName("VillageType");

			if (columnIndex > 0)
			{
				m_villageType = m_row.GetIntegerValueAt(columnIndex, 0);
			}

			i_stage = GetIntegerValue("Stage", 0) - 1;
		}

		/// <summary>The bit that protects this object from a spell or a hit with a matching immunity mask, 0 when nothing does.</summary>
		public virtual int GetImmunityType()
		{
			return 0;
		}

		/// <summary>The only Builder Base stage this may stand on, or -1 when it fits on every stage.</summary>
		public int GetStage()
		{
			return i_stage;
		}

		public bool IsEnabledOnStage(int stage)
		{
			return i_stage == -1 || i_stage == stage;
		}

		public int GetVillageType()
		{
			return m_villageType;
		}

		public bool IsEnabledInVillageType(int villageType)
		{
			return m_villageType == -1 || m_villageType == villageType;
		}
	}
}