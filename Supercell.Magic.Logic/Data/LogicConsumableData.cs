using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>v17.360.13 LogicConsumableData (consumables): a snack that boosts the village for a while or for some battles.</summary>
	public class LogicConsumableData : LogicData
	{
		private int m_villageType;
		private int m_durationSeconds;
		private int m_boostMultiplier;
		private int m_battleUsages;
		private int m_instantUsages;

		private bool m_boostUpgradeSpeed;
		private bool m_boostResearchSpeed;
		private bool m_boostTroopLevel;
		private bool m_boostSpellLevel;
		private bool m_boostHeroLevel;
		private bool m_boostPetLevel;
		private bool m_boostEquipmentLevel;
		private bool m_instantTraining;
		private bool m_refillClanCastle;

		public LogicConsumableData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicConsumableData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_villageType = GetIntegerValue("VillageType", 0);
			m_durationSeconds = GetIntegerValue("DurationSeconds", 0);
			m_boostMultiplier = GetIntegerValue("BoostMultiplier", 0);
			m_battleUsages = GetIntegerValue("BattleUsages", 0);
			m_instantUsages = GetIntegerValue("InstantUsages", 0);

			m_boostUpgradeSpeed = GetBooleanValue("BoostUpgradeSpeed", 0);
			m_boostResearchSpeed = GetBooleanValue("BoostResearchSpeed", 0);
			m_boostTroopLevel = GetBooleanValue("BoostTroopLevel", 0);
			m_boostSpellLevel = GetBooleanValue("BoostSpellLevel", 0);
			m_boostHeroLevel = GetBooleanValue("BoostHeroLevel", 0);
			m_boostPetLevel = GetBooleanValue("BoostPetLevel", 0);
			m_boostEquipmentLevel = GetBooleanValue("BoostEquipmentLevel", 0);
			m_instantTraining = GetBooleanValue("InstantTraining", 0);
			m_refillClanCastle = GetBooleanValue("RefillCC", 0);
		}

		public int GetVillageType()
		{
			return m_villageType;
		}

		public int GetDurationSeconds()
		{
			return m_durationSeconds;
		}

		public int GetBoostMultiplier()
		{
			return m_boostMultiplier;
		}

		public int GetBattleUsages()
		{
			return m_battleUsages;
		}

		public int GetInstantUsages()
		{
			return m_instantUsages;
		}

		public bool IsBoostUpgradeSpeed()
		{
			return m_boostUpgradeSpeed;
		}

		public bool IsBoostResearchSpeed()
		{
			return m_boostResearchSpeed;
		}

		public bool IsBoostTroopLevel()
		{
			return m_boostTroopLevel;
		}

		public bool IsBoostSpellLevel()
		{
			return m_boostSpellLevel;
		}

		public bool IsBoostHeroLevel()
		{
			return m_boostHeroLevel;
		}

		public bool IsBoostPetLevel()
		{
			return m_boostPetLevel;
		}

		public bool IsBoostEquipmentLevel()
		{
			return m_boostEquipmentLevel;
		}

		public bool IsInstantTraining()
		{
			return m_instantTraining;
		}

		public bool IsRefillClanCastle()
		{
			return m_refillClanCastle;
		}
	}
}