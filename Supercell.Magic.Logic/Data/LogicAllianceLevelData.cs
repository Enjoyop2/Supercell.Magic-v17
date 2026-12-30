using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicAllianceLevelData : LogicData
	{

		private bool
			b_visible;

		private int
			i_expPoints,
			i_troopRequestCooldown,
			i_troopDonationLimit,
			i_spellDonationLimit,
			i_siegeDonationLimit,
			i_troopDonationUpgrade,
			i_warLootCapacityPercent,
			i_warLootMultiplierPercent,
			i_badgeLevel;

		public LogicAllianceLevelData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicAllianceLevelData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_visible = GetBooleanValue("IsVisible", 0);
			i_expPoints = GetIntegerValue("ExpPoints", 0);

			LogicAllianceLevelData previousLevel = null;

			if (GetInstanceID() > 0)
			{
				previousLevel = (LogicAllianceLevelData)m_table.GetItemAt(GetInstanceID() - 1);
			}

			i_troopRequestCooldown = GetIntegerValue("TroopRequestCooldown", 0);

			if (previousLevel != null)
			{
				if (i_troopRequestCooldown == 0)
				{
					i_troopRequestCooldown = previousLevel.i_troopRequestCooldown;
				}
			}

			i_troopDonationLimit = GetIntegerValue("TroopDonationLimit", 0);

			if (previousLevel != null)
			{
				if (i_troopDonationLimit == 0)
				{
					i_troopDonationLimit = previousLevel.i_troopDonationLimit;
				}
			}

			i_spellDonationLimit = GetIntegerValue("SpellDonationLimit", 0);

			if (previousLevel != null)
			{
				if (i_spellDonationLimit == 0)
				{
					i_spellDonationLimit = previousLevel.i_spellDonationLimit;
				}
			}

			i_siegeDonationLimit = GetIntegerValue("SiegeDonationLimit", 0);

			if (previousLevel != null)
			{
				if (i_siegeDonationLimit == 0)
				{
					i_siegeDonationLimit = previousLevel.i_siegeDonationLimit;
				}
			}


			i_troopDonationUpgrade = GetIntegerValue("TroopDonationUpgrade", 0);

			if (previousLevel != null)
			{
				if (i_troopDonationUpgrade == 0)
				{
					i_troopDonationUpgrade = previousLevel.i_troopDonationUpgrade;
				}
			}

			i_warLootCapacityPercent = GetIntegerValue("WarLootCapacityPercent", 0);

			if (previousLevel != null)
			{
				if (i_warLootCapacityPercent == 0)
				{
					i_warLootCapacityPercent = previousLevel.i_warLootCapacityPercent;
				}
			}

			i_warLootMultiplierPercent = GetIntegerValue("WarLootMultiplierPercent", 0);

			if (previousLevel != null)
			{
				if (i_warLootMultiplierPercent == 0)
				{
					i_warLootMultiplierPercent = previousLevel.i_warLootMultiplierPercent;
				}
			}

			i_badgeLevel = GetIntegerValue("BadgeLevel", 0);

			if (previousLevel != null)
			{
				if (i_badgeLevel == 0)
				{
					i_badgeLevel = previousLevel.i_badgeLevel;
				}
			}
		}

		public bool IsVisible() => 
			b_visible;


		public int GetExpPoints() =>
			i_expPoints;


		public int GetTroopRequestCooldown() =>
			i_troopRequestCooldown;


		public int GetSpellDonationLimit() =>
			i_spellDonationLimit;


		public int GetSiegeDonationLimit() =>
			i_siegeDonationLimit;


		public int GetTroopDonationLimit() =>
			i_troopDonationLimit;


		public int GetTroopDonationUpgrade() =>
			i_troopDonationUpgrade;


		public int GetWarLootCapacityPercent() =>
			i_warLootCapacityPercent;


		public int GetWarLootMultiplierPercent() =>
			i_warLootMultiplierPercent;


		public int GetBadgeLevel() =>
			i_badgeLevel;
	}
}