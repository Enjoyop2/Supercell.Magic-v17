using System;

using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicCookbookArmyData (cookbook_armies): an army that the game suggests to players.</summary>
	public class LogicCookbookArmyData : LogicData
	{
		public const int ARMY_TYPE_SUGGESTED = 0;
		public const int ARMY_TYPE_CREATOR = 1;
		public const int ARMY_TYPE_EVENT = 2;

		private string s_armyName;
		private string s_armyCode;
		private int i_armyType;
		private bool b_enabledByCalendar;

		public LogicCookbookArmyData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicCookbookArmyData.
		}

		/// <summary>The recipe of a calendar event is in no table.</summary>
		public LogicCookbookArmyData(string armyName, string armyCode, int armyType) : base(null, null)
		{
			s_armyName = armyName;
			s_armyCode = armyCode;
			i_armyType = armyType;
			b_enabledByCalendar = true;
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			s_armyName = GetValue("ArmyName", 0);
			s_armyCode = GetValue("ArmyCode", 0);
			i_armyType = LogicCookbookArmyData.StringToArmyType(GetValue("ArmyType", 0), true);
			b_enabledByCalendar = GetBooleanValue("EnabledByCalendar", 0);
		}

		public string GetArmyName()
		{
			return s_armyName;
		}

		public string GetArmyCode()
		{
			return s_armyCode;
		}

		public int GetArmyType()
		{
			return i_armyType;
		}

		public override bool IsEnableByCalendar()
		{
			return b_enabledByCalendar;
		}

		public static int StringToArmyType(string value, bool ignoreCase)
		{
			StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

			if (string.Equals(value, "CREATOR", comparison))
			{
				return LogicCookbookArmyData.ARMY_TYPE_CREATOR;
			}

			return string.Equals(value, "EVENT", comparison) ? LogicCookbookArmyData.ARMY_TYPE_EVENT : LogicCookbookArmyData.ARMY_TYPE_SUGGESTED;
		}

		public static string ArmyTypeToString(int armyType)
		{
			switch (armyType)
			{
				case LogicCookbookArmyData.ARMY_TYPE_CREATOR:
					return "CREATOR";
				case LogicCookbookArmyData.ARMY_TYPE_EVENT:
					return "EVENT";
				default:
					return "SUGGESTED";
			}
		}
	}
}