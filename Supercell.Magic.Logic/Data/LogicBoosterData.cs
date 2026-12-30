using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBoosterData : LogicData
	{
		private int
			i_maxItems,
			i_diamondValue;

		private bool
			b_enabled,
			b_troop,
			b_building,
			b_spell,
			b_hero,
			b_superTroop,
			b_finishUpgrade,
			b_startAndFinishUpgrade,
			b_maxLevelArmy,
			b_boostResource,
			b_boostProduction,
			b_boostBuilders,
			b_boostClocktower,
			b_boostLaboratory,
			b_boostPetShop,
			b_chargeBBStarBonus;

		private LogicResourceData
			m_fillStorageResource;

		public LogicBoosterData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBoosterData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_enabled = GetBooleanValue("Enabled", 0);

			i_maxItems = GetIntegerValue("MaxItems", 0);
			i_diamondValue = GetIntegerValue("DiamondValue", 0);

			b_troop = GetBooleanValue("Troop", 0);
			b_building = GetBooleanValue("Building", 0);
			b_spell = GetBooleanValue("Spell", 0);
			b_hero = GetBooleanValue("Hero", 0);
			b_superTroop = GetBooleanValue("SuperTroop", 0);
			b_finishUpgrade = !GetBooleanValue("StartUpgrade", 0) && GetBooleanValue("FinishUpgrade", 0);
			b_startAndFinishUpgrade = GetBooleanValue("StartUpgrade", 0) && GetBooleanValue("FinishUpgrade", 0);
			b_maxLevelArmy = GetBooleanValue("MaxLevelArmy", 0);
			b_boostResource = GetBooleanValue("BoostResource", 0);
			b_boostProduction = GetBooleanValue("BoostProduction", 0);
			b_boostBuilders = GetBooleanValue("BoostBuilders", 0);
			b_boostClocktower = GetBooleanValue("BoostClocktower", 0);
			b_boostLaboratory = GetBooleanValue("BoostLaboratory", 0);
			b_boostPetShop = GetBooleanValue("BoostPetShop", 0);
			b_chargeBBStarBonus = GetBooleanValue("ChargeBBStarBonus", 0);
			m_fillStorageResource = LogicDataTables.GetResourceByName(GetValue("FillStorageResource", 0), this);
		}

		public bool IsEnabled() =>
			b_enabled;


		public bool IsTroop() =>
			b_troop;


		public bool IsBuilding() =>
			b_building;


		public bool IsSpell() =>
			b_spell;


		public bool IsHero() =>
			b_hero;


		public bool IsSuperTroop() =>
			b_superTroop;


		public bool IsFinishUpgrade() =>
			b_finishUpgrade;


		public bool IsStartAndFinishUpgrade() =>
			b_startAndFinishUpgrade;


		public bool IsChargeBBStarBonus() =>
			b_chargeBBStarBonus;


		public int GetMaxItems() =>
			i_maxItems;


		public int GetDiamondValue() =>
			i_diamondValue;


		public LogicResourceData GetFillStorageResource() =>
			m_fillStorageResource;


		public int GetDuration()
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();

			if (b_maxLevelArmy)
				return globals.GetMaxArmyBoosterSecs();
			if (b_boostResource)
				return globals.GetResourceProductionBoostSecs();
			if (b_boostProduction)
				return globals.GetBarracksBoostSecs();
			if (b_boostBuilders)
				return globals.GetBuildersBoosterSecs();
			if (b_boostClocktower)
				return globals.GetClockTowerBoosterSecs();
			if (b_hero && this == LogicDataTables.GetHeroPotionBoosterData())
				return globals.GetHeroPotionBoosterSecs();
			if (b_boostLaboratory)
				return globals.GetLaboratoryBoosterSecs();
			if (b_boostPetShop)
				return globals.GetPetShopBoosterSecs();

			return 0;
		}
	}
}