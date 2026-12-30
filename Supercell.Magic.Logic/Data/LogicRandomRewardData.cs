using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicRandomRewardData (random_rewards): one reward, with an amount per town hall and builder hall level.</summary>
	public class LogicRandomRewardData : LogicData
	{
		private int i_rewardType;
		private string s_rewardId;
		private string s_iconSWF;

		private int[] ai_minAmounts;
		private int[] ai_maxAmounts;
		private int[] ai_requiredTownHallLevels;
		private int[] ai_requiredBuilderHallLevels;

		public LogicRandomRewardData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRandomRewardData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_rewardType = LogicRandomRewardData.GetRewardTypeByName(GetValue("RewardType", 0));
			s_rewardId = GetValue("RewardId", 0);
			s_iconSWF = GetValue("IconSWF", 0);
			ai_minAmounts = GetIntegerValues("MinAmount");
			ai_maxAmounts = GetIntegerValues("MaxAmount");
			ai_requiredTownHallLevels = GetIntegerValues("RequiredTHLevel");
			ai_requiredBuilderHallLevels = GetIntegerValues("RequiredBHLevel");
		}

		private int[] GetIntegerValues(string column)
		{
			int[] values = new int[GetArraySize(column)];

			for (int i = 0; i < values.Length; i++)
			{
				values[i] = GetIntegerValue(column, i);
			}

			return values;
		}

		private static int GetRewardTypeByName(string name)
		{
			switch (name.ToLowerInvariant())
			{
				case "resource":
					return (int)LogicDataType.RESOURCE;
				case "booster":
					return (int)LogicDataType.BOOSTER;
				case "skin":
					return (int)LogicDataType.SKIN;
				case "deco":
					return (int)LogicDataType.DECO;
				case "buildingpart":
					return (int)LogicDataType.BUILDING_PART;
				case "characteritem":
					return (int)LogicDataType.CHARACTER_ITEM;
				case "consumable":
					return (int)LogicDataType.CONSUMABLE;
				default:
					return -1;
			}
		}

		/// <summary>The data type of the reward, or -1.</summary>
		public int GetRewardType()
		{
			return i_rewardType;
		}

		public string GetRewardId()
		{
			return s_rewardId;
		}

		public string GetIconSWF()
		{
			return s_iconSWF;
		}

		public int GetLevelCount()
		{
			return ai_requiredTownHallLevels.Length;
		}

		public int GetMinAmount(int index)
		{
			return ai_minAmounts[index];
		}

		public int GetMaxAmount(int index)
		{
			return ai_maxAmounts[index];
		}

		public int GetRequiredTownHallLevel(int index)
		{
			return ai_requiredTownHallLevels[index];
		}

		public int GetRequiredBuilderHallLevel(int index)
		{
			return ai_requiredBuilderHallLevels[index];
		}
	}
}