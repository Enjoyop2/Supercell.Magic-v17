using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicConsumableData (consumables): a snack that boosts the village for a while or for some battles.</summary>
	public class LogicConsumableData : LogicData
	{
		private bool
			b_boostUpgradeSpeed,
			b_boostResearchSpeed,
			b_boostTroopLevel,
			b_boostSpellLevel,
			b_boostHeroLevel,
			b_boostPetLevel,
			b_boostEquipmentLevel,
			b_instantTraining,
			b_refillClanCastle;

		private int
			i_villageType,
			i_durationSeconds,
			i_boostMultiplier,
			i_battleUsages,
			i_instantUsages;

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

		public int GetVillageType() =>
			i_villageType;

		public int GetDurationSeconds() =>
			i_durationSeconds;

		public int GetBoostMultiplier() =>
			i_boostMultiplier;

		public int GetBattleUsages() =>
			i_battleUsages;

		public int GetInstantUsages() =>
			i_instantUsages;

		public bool IsBoostUpgradeSpeed() =>
			b_boostUpgradeSpeed;

		public bool IsBoostResearchSpeed() =>
			b_boostResearchSpeed;

		public bool IsBoostTroopLevel() =>
			b_boostTroopLevel;

		public bool IsBoostSpellLevel() =>
			b_boostSpellLevel;

		public bool IsBoostHeroLevel() =>
			b_boostHeroLevel;

		public bool IsBoostPetLevel() =>
			b_boostPetLevel;

		public bool IsBoostEquipmentLevel() =>
			b_boostEquipmentLevel;

		public bool IsInstantTraining() =>
			b_instantTraining;

		public bool IsRefillClanCastle() =>
			b_refillClanCastle;
	}
}