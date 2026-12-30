using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Debug;

namespace Supercell.Magic.Logic.Data
{
	public sealed class LogicPetData : LogicCharacterData
	{
		public const int HERO_DEATH_ABILITY_TYPE_BOOST_SELF = 0;
		public const int HERO_DEATH_ABILITY_TYPE_RESURRECT_HERO = 1;
		public const int HERO_DEATH_ABILITY_TYPE_SWITCH_HERO = 2;

		private int i_leashLength;
		private int i_heroDeathAbilityType;
		private int[] ai_heroDeathAbilityLevel;
		private LogicSpellData m_heroDeathAbilitySpellData;
		private bool b_carriesMaster;
		private bool b_recallWithMaster;
		private string s_value1184;
		private string s_value1200;

		public LogicPetData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicPetData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_leashLength = (GetIntegerValue("LeashLength", 0) << 9) / 100;
			b_carriesMaster = GetBooleanValue("CarriesMaster", 0);
			b_recallWithMaster = GetBooleanValue("RecallWithMaster", 0);
			ai_heroDeathAbilityLevel = new int[GetUpgradeLevelCount()];

			for (int i = 0; i < ai_heroDeathAbilityLevel.Length; i++)
			{
				ai_heroDeathAbilityLevel[i] = GetClampedIntegerValue("HeroDeathAbilityLevel", i);
			}

			string heroDeathAbilityType = GetValue("HeroDeathAbilityType", 0);

			if (string.Equals(heroDeathAbilityType, "BoostSelf", StringComparison.InvariantCultureIgnoreCase))
			{
				i_heroDeathAbilityType = LogicPetData.HERO_DEATH_ABILITY_TYPE_BOOST_SELF;
			}
			else if (string.Equals(heroDeathAbilityType, "ResurrectHero", StringComparison.InvariantCultureIgnoreCase))
			{
				i_heroDeathAbilityType = LogicPetData.HERO_DEATH_ABILITY_TYPE_RESURRECT_HERO;
			}
			else
			{
				i_heroDeathAbilityType = string.Equals(heroDeathAbilityType, "SwitchHero", StringComparison.InvariantCultureIgnoreCase)
					? LogicPetData.HERO_DEATH_ABILITY_TYPE_SWITCH_HERO
					: -1;
			}

			if (i_heroDeathAbilityType == LogicPetData.HERO_DEATH_ABILITY_TYPE_BOOST_SELF ||
				i_heroDeathAbilityType == LogicPetData.HERO_DEATH_ABILITY_TYPE_RESURRECT_HERO)
			{
				string heroDeathAbilitySpell = GetValue("HeroDeathAbilitySpell", 0);
				Debugger.DoAssert(heroDeathAbilitySpell.Length > 0, "Hero death ability requires spell attribute");

				m_heroDeathAbilitySpellData = LogicDataTables.GetSpellByName(heroDeathAbilitySpell, this);
				Debugger.DoAssert(m_heroDeathAbilitySpellData != null, string.Format("{0} is not valid spell", heroDeathAbilitySpell));
			}

			s_value1184 = GetValue("ArmyTrainingPictureSWF", 0);
			s_value1200 = GetValue("ArmyTrainingPicture", 0);
			ParseStatBars();
		}

		/// <summary>0x100A5A36C. A pet's LaboratoryLevel column refers to its Pet Shop.</summary>
		public override int GetMaxUpgradeLevelForTownHallLevel(int townHallLevel)
		{
			LogicBuildingData petShop = LogicDataTables.GetPetShopData();

			if (petShop != null)
			{
				int maxLevel = petShop.GetMaxUpgradeLevelForTownHallLevel(townHallLevel);

				for (int i = GetUpgradeLevelCount() - 1; i >= 0; i--)
				{
					if (GetRequiredLaboratoryLevel(i) <= maxLevel)
					{
						return i;
					}
				}
			}

			return -1;
		}

		public int GetLeashLength()
		{
			return i_leashLength;
		}

		public int GetHeroDeathAbilityType()
		{
			return i_heroDeathAbilityType;
		}

		public int GetHeroDeathAbilityLevel(int upgLevel)
		{
			return ai_heroDeathAbilityLevel[upgLevel];
		}

		public LogicSpellData GetHeroDeathAbilitySpell()
		{
			return m_heroDeathAbilitySpellData;
		}

		public bool GetCarriesMaster()
		{
			return b_carriesMaster;
		}

		public bool GetRecallWithMaster()
		{
			return b_recallWithMaster;
		}

		public override int GetCombatItemType()
		{
			return LogicCombatItemData.COMBAT_ITEM_TYPE_PET;
		}
	}
}