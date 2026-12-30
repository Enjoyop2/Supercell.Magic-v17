using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicLeagueVillage2Data : LogicData
	{
		private int m_trophyLimitLow;
		private int m_trophyLimitHigh;
		private int m_seasonTrophyReset;
		private int m_maxDiamondCost;
		private int m_starBonusNumStars;
		private int m_starBonusGold;
		private int m_starBonusElixir;
		private int m_goldRewardBase;
		private int m_elixirRewardBase;
		private int m_trophyLoseMultiplier;
		private int m_nextTrophyLoseMultiplier;

		private LogicArrayList<int> m_rewardStar;

		public LogicLeagueVillage2Data(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicLeagueVillage2Data.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_trophyLimitLow = GetIntegerValue("TrophyLimitLow", 0);
			m_seasonTrophyReset = GetIntegerValue("SeasonTrophyReset", 0);
			m_maxDiamondCost = GetIntegerValue("MaxDiamondCost", 0);
			m_starBonusNumStars = GetIntegerValue("StarBonusNumStars", 0);
			m_starBonusGold = GetIntegerValue("StarBonusGold", 0);
			m_starBonusElixir = GetIntegerValue("StarBonusElixir", 0);
			m_goldRewardBase = GetIntegerValue("GoldRewardBase", 0);
			m_elixirRewardBase = GetIntegerValue("ElixirRewardBase", 0);
			m_trophyLoseMultiplier = GetIntegerValue("TrophyLoseMultiplier", 0);
			m_rewardStar = new LogicArrayList<int>();

			for (int i = 1; m_row.GetColumnIndexByName("RewardStar" + i) != -1; i++)
			{
				m_rewardStar.Add(GetIntegerValue("RewardStar" + i, 0));
			}
		}

		public override void CreateReferences2()
		{
			base.CreateReferences2();

			int nextIndex = GetInstanceID() + 1;

			if (nextIndex < m_table.GetItemCount())
			{
				LogicLeagueVillage2Data nextLeague = (LogicLeagueVillage2Data)m_table.GetItemAt(nextIndex);

				m_trophyLimitHigh = nextLeague.m_trophyLimitLow;
				m_nextTrophyLoseMultiplier = nextLeague.m_trophyLoseMultiplier;
			}
			else
			{
				m_trophyLimitHigh = int.MaxValue;
				m_nextTrophyLoseMultiplier = m_trophyLoseMultiplier;
			}
		}

		public int GetStarBonusNumStars()
		{
			return m_starBonusNumStars;
		}

		public int GetStarBonusGold()
		{
			return m_starBonusGold;
		}

		public int GetStarBonusElixir()
		{
			return m_starBonusElixir;
		}

		/// <summary>The gold for an attack: a fixed part, and one for every star.</summary>
		public int GetAttackGoldReward(int stars)
		{
			int gold = m_goldRewardBase;

			for (int i = 0; i < LogicMath.Min(stars, m_rewardStar.Size()); i++)
			{
				gold += m_rewardStar[i];
			}

			return gold;
		}

		/// <summary>The elixir for a defense: every star of the attacker takes a part away.</summary>
		public int GetDefenceElixirReward(int stars)
		{
			int elixir = m_elixirRewardBase;

			for (int i = 0; i < LogicMath.Min(stars, m_rewardStar.Size()); i++)
			{
				elixir -= m_rewardStar[i];
			}

			return LogicMath.Max(elixir, 0);
		}

		public int GetTrophyLimitLow()
		{
			return m_trophyLimitLow;
		}

		public int GetTrophyLimitHigh()
		{
			return m_trophyLimitHigh;
		}

		public int GetTrophyLoseMultiplier()
		{
			return m_trophyLoseMultiplier;
		}

		/// <summary>The multiplier of the league above, or the own one of the last league.</summary>
		public int GetNextTrophyLoseMultiplier()
		{
			return m_nextTrophyLoseMultiplier;
		}

		public int GetSeasonTrophyReset()
		{
			return m_seasonTrophyReset;
		}

		public int GetMaxDiamondCost()
		{
			return m_maxDiamondCost;
		}
	}
}