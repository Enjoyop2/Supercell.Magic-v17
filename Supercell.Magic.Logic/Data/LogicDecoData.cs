using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicDecoData : LogicGameObjectData
	{
		private int m_width;
		private int m_height;
		private int m_passableSubtilesAtEdge;
		private int m_buildCost;
		private int m_maxCount;
		private int m_requiredExpLevel;
		private int m_requiredTownHallLevel;

		private bool m_inShop;
		private bool m_passable;
		private bool m_isFadedAndPassableInCombat;
		private bool m_nationalFlag;

		private LogicResourceData m_buildResourceData;
		private LogicDecoAnimConfig m_animConfig;

		public LogicDecoData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicDecoData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_width = GetIntegerValue("Width", 0);
			m_height = GetIntegerValue("Height", 0);
			m_passableSubtilesAtEdge = GetIntegerValue("PassableSubtilesAtEdge", 0);
			m_maxCount = GetIntegerValue("MaxCount", 0);
			m_inShop = !GetBooleanValue("NotInShop", 0);
			m_buildCost = GetIntegerValue("BuildCost", 0);
			m_requiredExpLevel = GetIntegerValue("RequiredExpLevel", 0);
			m_requiredTownHallLevel = GetIntegerValue("RequiredTownHallLevel", 0) - 1;
			m_passable = GetBooleanValue("DecoPath", 0);
			m_isFadedAndPassableInCombat = GetBooleanValue("IsFadedAndPassableInCombat", 0);
			m_nationalFlag = GetName().EndsWith(" Flag") && GetBooleanValue("NationalFlag", 0);

			m_buildResourceData = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);
			m_animConfig = new LogicDecoAnimConfig(this);
		}

		public bool IsInShop()
		{
			return m_inShop;
		}

		public int GetMaxCount()
		{
			return m_maxCount;
		}

		public int GetRequiredExpLevel()
		{
			return m_requiredExpLevel;
		}

		/// <summary>The upgrade level of the town hall in the village of the decoration, -1 without a requirement.</summary>
		public int GetRequiredTownHallLevel()
		{
			return m_requiredTownHallLevel;
		}

		public int GetBuildCost()
		{
			return m_buildCost;
		}

		public int GetWidth()
		{
			return m_width;
		}

		public int GetHeight()
		{
			return m_height;
		}

		public LogicResourceData GetBuildResource()
		{
			return m_buildResourceData;
		}

		public int GetPassableSubtilesAtEdge()
		{
			return m_passableSubtilesAtEdge;
		}

		public bool IsFadedAndPassableInCombat()
		{
			return m_isFadedAndPassableInCombat;
		}

		public bool IsPassable()
		{
			return m_passable;
		}

		public bool IsNationalFlag()
		{
			return m_nationalFlag;
		}

		public LogicDecoAnimConfig GetAnimConfig()
		{
			return m_animConfig;
		}
	}
}