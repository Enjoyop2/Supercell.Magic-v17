using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicHintData : LogicData
	{
		private bool b_hiddenYoungPlayer;

		private int
			i_townHallLevelMin,
			i_townHallLevelMax,
			i_villageType;

		private string s_iOSTID;

		public LogicHintData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicHintData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_townHallLevelMin = GetIntegerValue("TownHallLevelMin", 0) - 1;
			i_townHallLevelMax = LogicMath.Max(GetIntegerValue("TownHallLevelMax", 0) - 1, i_townHallLevelMin);
			s_iOSTID = GetValue("iOSTID", 0);
			i_villageType = GetIntegerValue("VillageType", 0);
			b_hiddenYoungPlayer = GetBooleanValue("HiddenYoungPlayer", 0);
		}

		public bool IsTownHallLevelOk(int townHallLevel, int townHallVillage2Level, int villageType)
		{
			int level = villageType == 1 ? townHallVillage2Level : townHallLevel;

			return level >= i_townHallLevelMin &&
				   level <= i_townHallLevelMax &&
				   (i_villageType == -1 || i_villageType == villageType);
		}

		public override string GetTID()
		{
			string tid = base.GetTID();
			return string.IsNullOrEmpty(tid) ? s_iOSTID : tid;
		}

		public bool IsHiddenYoungPlayer() =>
			b_hiddenYoungPlayer;
	}
}