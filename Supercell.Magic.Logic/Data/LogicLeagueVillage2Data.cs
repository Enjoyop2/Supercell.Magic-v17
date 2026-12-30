using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public class LogicLeagueVillage2Data : LogicData
	{
		private int
			i_trophyLimitLow,
			i_trophyLimitHigh,
			i_seasonTrophyReset,
			i_maxDiamondCost,
			i_starBonusNumStars,
			i_starBonusGold,
			i_starBonusElixir,
			i_goldRewardBase,
			i_elixirRewardBase,
			i_trophyLoseMultiplier,
			i_nextTrophyLoseMultiplier;

		private LogicArrayList<int> m_rewardStar;

		public LogicLeagueVillage2Data(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicLeagueVillage2Data.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_trophyLimitLow = GetIntegerValue("TrophyLimitLow", 0);
			i_seasonTrophyReset = GetIntegerValue("SeasonTrophyReset", 0);
			i_maxDiamondCost = GetIntegerValue("MaxDiamondCost", 0);
			i_starBonusNumStars = GetIntegerValue("StarBonusNumStars", 0);
			i_starBonusGold = GetIntegerValue("StarBonusGold", 0);
			i_starBonusElixir = GetIntegerValue("StarBonusElixir", 0);
			i_goldRewardBase = GetIntegerValue("GoldRewardBase", 0);
			i_elixirRewardBase = GetIntegerValue("ElixirRewardBase", 0);
			i_trophyLoseMultiplier = GetIntegerValue("TrophyLoseMultiplier", 0);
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

				i_trophyLimitHigh = nextLeague.i_trophyLimitLow;
				i_nextTrophyLoseMultiplier = nextLeague.i_trophyLoseMultiplier;
			}
			else
			{
				i_trophyLimitHigh = int.MaxValue;
				i_nextTrophyLoseMultiplier = i_trophyLoseMultiplier;
			}
		}

		public int GetStarBonusNumStars() =>
			i_starBonusNumStars;

		public int GetStarBonusGold() =>
			i_starBonusGold;

		public int GetStarBonusElixir() =>
			i_starBonusElixir;

		/// <summary>The gold for an attack: a fixed part, and one for every star.</summary>
		public int GetAttackGoldReward(int stars)
		{
			int gold = i_goldRewardBase;

			for (int i = 0; i < LogicMath.Min(stars, m_rewardStar.Size()); i++)
			{
				gold += m_rewardStar[i];
			}

			return gold;
		}

		/// <summary>The elixir for a defense: every star of the attacker takes a part away.</summary>
		public int GetDefenceElixirReward(int stars)
		{
			int elixir = i_elixirRewardBase;

			for (int i = 0; i < LogicMath.Min(stars, m_rewardStar.Size()); i++)
			{
				elixir -= m_rewardStar[i];
			}

			return LogicMath.Max(elixir, 0);
		}

		public int GetTrophyLimitLow() =>
			i_trophyLimitLow;

		public int GetTrophyLimitHigh() =>
			i_trophyLimitHigh;

		public int GetTrophyLoseMultiplier() =>
			i_trophyLoseMultiplier;

		/// <summary>The multiplier of the league above, or the own one of the last league.</summary>
		public int GetNextTrophyLoseMultiplier() =>
			i_nextTrophyLoseMultiplier;

		public int GetSeasonTrophyReset() =>
			i_seasonTrophyReset;

		public int GetMaxDiamondCost() =>
			i_maxDiamondCost;
	}
}