using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicConsumableData (consumables): a snack that boosts the village for a while or for some battles.</summary>
	public class LogicConsumableData : LogicData
	{
		private int i_villageType;
		private int i_durationSeconds;
		private int i_boostMultiplier;
		private int i_battleUsages;
		private int i_instantUsages;

		private bool b_boostUpgradeSpeed;
		private bool b_boostResearchSpeed;
		private bool b_boostTroopLevel;
		private bool b_boostSpellLevel;
		private bool b_boostHeroLevel;
		private bool b_boostPetLevel;
		private bool b_boostEquipmentLevel;
		private bool b_instantTraining;
		private bool b_refillClanCastle;

		public LogicConsumableData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicConsumableData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			i_villageType = GetIntegerValue("VillageType", 0);
			i_durationSeconds = GetIntegerValue("DurationSeconds", 0);
			i_boostMultiplier = GetIntegerValue("BoostMultiplier", 0);
			i_battleUsages = GetIntegerValue("BattleUsages", 0);
			i_instantUsages = GetIntegerValue("InstantUsages", 0);

			b_boostUpgradeSpeed = GetBooleanValue("BoostUpgradeSpeed", 0);
			b_boostResearchSpeed = GetBooleanValue("BoostResearchSpeed", 0);
			b_boostTroopLevel = GetBooleanValue("BoostTroopLevel", 0);
			b_boostSpellLevel = GetBooleanValue("BoostSpellLevel", 0);
			b_boostHeroLevel = GetBooleanValue("BoostHeroLevel", 0);
			b_boostPetLevel = GetBooleanValue("BoostPetLevel", 0);
			b_boostEquipmentLevel = GetBooleanValue("BoostEquipmentLevel", 0);
			b_instantTraining = GetBooleanValue("InstantTraining", 0);
			b_refillClanCastle = GetBooleanValue("RefillCC", 0);
		}

		public int GetVillageType()
		{
			return i_villageType;
		}

		public int GetDurationSeconds()
		{
			return i_durationSeconds;
		}

		public int GetBoostMultiplier()
		{
			return i_boostMultiplier;
		}

		public int GetBattleUsages()
		{
			return i_battleUsages;
		}

		public int GetInstantUsages()
		{
			return i_instantUsages;
		}

		public bool IsBoostUpgradeSpeed()
		{
			return b_boostUpgradeSpeed;
		}

		public bool IsBoostResearchSpeed()
		{
			return b_boostResearchSpeed;
		}

		public bool IsBoostTroopLevel()
		{
			return b_boostTroopLevel;
		}

		public bool IsBoostSpellLevel()
		{
			return b_boostSpellLevel;
		}

		public bool IsBoostHeroLevel()
		{
			return b_boostHeroLevel;
		}

		public bool IsBoostPetLevel()
		{
			return b_boostPetLevel;
		}

		public bool IsBoostEquipmentLevel()
		{
			return b_boostEquipmentLevel;
		}

		public bool IsInstantTraining()
		{
			return b_instantTraining;
		}

		public bool IsRefillClanCastle()
		{
			return b_refillClanCastle;
		}
	}
}