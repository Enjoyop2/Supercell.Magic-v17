using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicRandomRewardData (random_rewards): one reward, with an amount per town hall and builder hall level.</summary>
	public class LogicRandomRewardData : LogicData
	{
		private int m_rewardType;
		private string m_rewardId;
		private string m_iconSWF;

		private int[] m_minAmounts;
		private int[] m_maxAmounts;
		private int[] m_requiredTownHallLevels;
		private int[] m_requiredBuilderHallLevels;

		public LogicRandomRewardData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicRandomRewardData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_rewardType = LogicRandomRewardData.GetRewardTypeByName(GetValue("RewardType", 0));
			m_rewardId = GetValue("RewardId", 0);
			m_iconSWF = GetValue("IconSWF", 0);
			m_minAmounts = GetIntegerValues("MinAmount");
			m_maxAmounts = GetIntegerValues("MaxAmount");
			m_requiredTownHallLevels = GetIntegerValues("RequiredTHLevel");
			m_requiredBuilderHallLevels = GetIntegerValues("RequiredBHLevel");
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
			return m_rewardType;
		}

		public string GetRewardId()
		{
			return m_rewardId;
		}

		public string GetIconSWF()
		{
			return m_iconSWF;
		}

		public int GetLevelCount()
		{
			return m_requiredTownHallLevels.Length;
		}

		public int GetMinAmount(int index)
		{
			return m_minAmounts[index];
		}

		public int GetMaxAmount(int index)
		{
			return m_maxAmounts[index];
		}

		public int GetRequiredTownHallLevel(int index)
		{
			return m_requiredTownHallLevels[index];
		}

		public int GetRequiredBuilderHallLevel(int index)
		{
			return m_requiredBuilderHallLevels[index];
		}
	}
}