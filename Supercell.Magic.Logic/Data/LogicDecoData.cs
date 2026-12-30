using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicDecoData : LogicGameObjectData
	{
		private int i_width;
		private int i_height;
		private int i_passableSubtilesAtEdge;
		private int i_buildCost;
		private int i_maxCount;
		private int i_requiredExpLevel;
		private int i_requiredTownHallLevel;

		private bool b_inShop;
		private bool b_passable;
		private bool b_isFadedAndPassableInCombat;
		private bool b_nationalFlag;

		private LogicResourceData m_buildResourceData;
		private LogicDecoAnimConfig m_animConfig;

		public LogicDecoData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicDecoData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_width = GetIntegerValue("Width", 0);
			i_height = GetIntegerValue("Height", 0);
			i_passableSubtilesAtEdge = GetIntegerValue("PassableSubtilesAtEdge", 0);
			i_maxCount = GetIntegerValue("MaxCount", 0);
			b_inShop = !GetBooleanValue("NotInShop", 0);
			i_buildCost = GetIntegerValue("BuildCost", 0);
			i_requiredExpLevel = GetIntegerValue("RequiredExpLevel", 0);
			i_requiredTownHallLevel = GetIntegerValue("RequiredTownHallLevel", 0) - 1;
			b_passable = GetBooleanValue("DecoPath", 0);
			b_isFadedAndPassableInCombat = GetBooleanValue("IsFadedAndPassableInCombat", 0);
			b_nationalFlag = GetName().EndsWith(" Flag") && GetBooleanValue("NationalFlag", 0);

			m_buildResourceData = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);
			m_animConfig = new LogicDecoAnimConfig(this);
		}

		public bool IsInShop()
		{
			return b_inShop;
		}

		public int GetMaxCount()
		{
			return i_maxCount;
		}

		public int GetRequiredExpLevel()
		{
			return i_requiredExpLevel;
		}

		/// <summary>The upgrade level of the town hall in the village of the decoration, -1 without a requirement.</summary>
		public int GetRequiredTownHallLevel()
		{
			return i_requiredTownHallLevel;
		}

		public int GetBuildCost()
		{
			return i_buildCost;
		}

		public int GetWidth()
		{
			return i_width;
		}

		public int GetHeight()
		{
			return i_height;
		}

		public LogicResourceData GetBuildResource()
		{
			return m_buildResourceData;
		}

		public int GetPassableSubtilesAtEdge()
		{
			return i_passableSubtilesAtEdge;
		}

		public bool IsFadedAndPassableInCombat()
		{
			return b_isFadedAndPassableInCombat;
		}

		public bool IsPassable()
		{
			return b_passable;
		}

		public bool IsNationalFlag()
		{
			return b_nationalFlag;
		}

		public LogicDecoAnimConfig GetAnimConfig()
		{
			return m_animConfig;
		}
	}
}