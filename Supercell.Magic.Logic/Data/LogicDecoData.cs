using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicDecoData : LogicGameObjectData
	{
		private bool
			b_inShop,
			b_passable,
			b_isFadedAndPassableInCombat,
			b_nationalFlag;

		private int
			i_width,
			i_height,
			i_passableSubtilesAtEdge,
			i_buildCost,
			i_maxCount,
			i_requiredExpLevel,
			i_requiredTownHallLevel;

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

		public bool IsInShop() =>
			b_inShop;

		public int GetMaxCount() =>
			i_maxCount;

		public int GetRequiredExpLevel() =>
			i_requiredExpLevel;

		/// <summary>The upgrade level of the town hall in the village of the decoration, -1 without a requirement.</summary>
		public int GetRequiredTownHallLevel() =>
			i_requiredTownHallLevel;

		public int GetBuildCost() =>
			i_buildCost;

		public int GetWidth() =>
			i_width;

		public int GetHeight() =>
			i_height;

		public LogicResourceData GetBuildResource() =>
			m_buildResourceData;

		public int GetPassableSubtilesAtEdge() =>
			i_passableSubtilesAtEdge;

		public bool IsFadedAndPassableInCombat() =>
			b_isFadedAndPassableInCombat;

		public bool IsPassable() =>
			b_passable;

		public bool IsNationalFlag() =>
			b_nationalFlag;

		public LogicDecoAnimConfig GetAnimConfig() =>
			m_animConfig;
	}
}