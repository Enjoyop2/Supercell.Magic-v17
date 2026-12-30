using System;

namespace Supercell.Magic.Logic.GameObject
{
	public static class LogicGameObjectStats
	{
		// 0x100a31908. Each name has the same stat number for both comparisons.
		public static int StringToStatType(string name, bool ignoreCase)
		{
			StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;

			if (string.Equals(name, "HitPoints", comparison))
				return 0;
			if (string.Equals(name, "DamagePerSecond", comparison))
				return 1;
			if (string.Equals(name, "ElixirProductionRate", comparison))
				return 2;
			if (string.Equals(name, "ElixirProductionCapacity", comparison))
				return 3;
			if (string.Equals(name, "SourElixirProductionRate", comparison))
				return 4;
			if (string.Equals(name, "SourElixirProductionCapacity", comparison))
				return 5;
			if (string.Equals(name, "DarkElixirProductionRate", comparison))
				return 6;
			if (string.Equals(name, "DarkElixirProductionCapacity", comparison))
				return 7;
			if (string.Equals(name, "GoldProductionRate", comparison))
				return 8;
			if (string.Equals(name, "GoldProductionCapacity", comparison))
				return 9;
			if (string.Equals(name, "GoldStorage", comparison))
				return 10;
			if (string.Equals(name, "ElixirStorage", comparison))
				return 11;
			if (string.Equals(name, "DarkElixirStorage", comparison))
				return 12;
			if (string.Equals(name, "DamageBlast", comparison))
				return 13;
			if (string.Equals(name, "DamageRadius", comparison))
				return 14;
			if (string.Equals(name, "NumberTargets", comparison))
				return 15;
			if (string.Equals(name, "TrainingCapacity", comparison))
				return 16;
			if (string.Equals(name, "WarGoldStorage", comparison))
				return 17;
			if (string.Equals(name, "WarElixirStorage", comparison))
				return 18;
			if (string.Equals(name, "WarDarkElixirStorage", comparison))
				return 19;
			if (string.Equals(name, "NumSpawnedUnits", comparison))
				return 20;
			if (string.Equals(name, "PushStrength", comparison))
				return 21;
			if (string.Equals(name, "HousingSpaceSpells", comparison))
				return 22;
			if (string.Equals(name, "DamagePerHit", comparison))
				return 23;
			if (string.Equals(name, "DamageShockWave", comparison))
				return 24;
			if (string.Equals(name, "EjectHousing", comparison))
				return 25;
			if (string.Equals(name, "DieDamage", comparison))
				return 26;
			if (string.Equals(name, "BurstCount", comparison))
				return 27;
			if (string.Equals(name, "Gold2Storage", comparison))
				return 28;
			if (string.Equals(name, "Elixir2Storage", comparison))
				return 29;
			if (string.Equals(name, "Elixir2ProductionRate", comparison))
				return 30;
			if (string.Equals(name, "Elixir2ProductionCapacity", comparison))
				return 31;
			if (string.Equals(name, "Gold2ProductionRate", comparison))
				return 32;
			if (string.Equals(name, "Gold2ProductionCapacity", comparison))
				return 33;
			if (string.Equals(name, "SpellDuration", comparison))
				return 34;
			if (string.Equals(name, "ProjectileHitSpellPoisonDuration", comparison))
				return 35;
			if (string.Equals(name, "DefenceTroopCount", comparison))
				return 36;
			if (string.Equals(name, "ClockTowerTimer", comparison))
				return 37;
			if (string.Equals(name, "DefenceTroopLevel", comparison))
				return 38;
			if (string.Equals(name, "DiamondProductionRate", comparison))
				return 39;
			if (string.Equals(name, "DiamondProductionCapacity", comparison))
				return 40;
			if (string.Equals(name, "DiamondStorage", comparison))
				return 41;
			if (string.Equals(name, "HousingSpaceSiege", comparison))
				return 42;
			if (string.Equals(name, "DamagePoison", comparison))
				return 43;
			if (string.Equals(name, "ProjectileHitSpellPoisonDamage", comparison))
				return 44;
			if (string.Equals(name, "AttackSpeed", comparison))
				return 45;
			if (string.Equals(name, "RepairPerSecond", comparison))
				return 46;
			if (string.Equals(name, "Heal", comparison))
				return 47;
			if (string.Equals(name, "Damage", comparison))
				return 48;
			if (string.Equals(name, "DamagePerSecondBase", comparison))
				return 49;
			if (string.Equals(name, "AdditionalDamagePerTargetHp", comparison))
				return 50;
			if (string.Equals(name, "DeathSpellTime", comparison))
				return 51;
			if (string.Equals(name, "AuraDamagePerSecond", comparison))
				return 52;
			if (string.Equals(name, "MaxSummonedUnitsCount", comparison))
				return 53;
			if (string.Equals(name, "DegenerationTime", comparison))
				return 54;
			if (string.Equals(name, "UnitsSpawned", comparison))
				return 55;
			if (string.Equals(name, "UnitsSecondarySpawned", comparison))
				return 56;
			if (string.Equals(name, "SummonedUnitsCount", comparison))
				return 57;
			if (string.Equals(name, "TrainingTime", comparison))
				return 58;
			if (string.Equals(name, "DamagePercent", comparison))
				return 59;
			if (string.Equals(name, "SpellTime", comparison))
				return 60;
			if (string.Equals(name, "DuplicateCapacity", comparison))
				return 61;
			if (string.Equals(name, "RecallCapacity", comparison))
				return 62;
			if (string.Equals(name, "Radius", comparison))
				return 63;
			if (string.Equals(name, "HeroHeal", comparison))
				return 64;
			if (string.Equals(name, "RegenTime", comparison))
				return 65;
			if (string.Equals(name, "GrowthPercent", comparison))
				return 66;
			if (string.Equals(name, "GrowthMax", comparison))
				return 67;
			if (string.Equals(name, "RechargeTime", comparison))
				return 68;
			if (string.Equals(name, "HeroAbilityLevel", comparison))
				return 69;
			if (string.Equals(name, "HeroAbilityNumSummonedTroops", comparison))
				return 70;
			if (string.Equals(name, "HeroAbilityDuration", comparison))
				return 71;
			if (string.Equals(name, "HeroAbilitySpeedup", comparison))
				return 72;
			if (string.Equals(name, "HeroAbilityHealthBoost", comparison))
				return 73;
			if (string.Equals(name, "HeroAbilityDamageBoost", comparison))
				return 74;
			if (string.Equals(name, "MaxHealthIncrease", comparison))
				return 75;
			if (string.Equals(name, "MaxDamageIncrease", comparison))
				return 76;
			if (string.Equals(name, "ReviveTime", comparison))
				return 77;
			if (string.Equals(name, "StunTime", comparison))
				return 78;
			if (string.Equals(name, "DamageRage", comparison))
				return 79;
			if (string.Equals(name, "AuraHitpointsIncrease", comparison))
				return 80;
			if (string.Equals(name, "ExtraDamage", comparison))
				return 81;
			if (string.Equals(name, "CommonOreStorage", comparison))
				return 82;
			if (string.Equals(name, "RareOreStorage", comparison))
				return 83;
			if (string.Equals(name, "EpicOreStorage", comparison))
				return 84;
			if (string.Equals(name, "ShieldPercent", comparison))
				return 85;
			if (string.Equals(name, "LifeSteal", comparison))
				return 86;
			if (string.Equals(name, "FreezeTime", comparison))
				return 87;
			if (string.Equals(name, "FreezePercent", comparison))
				return 88;
			if (string.Equals(name, "UnitsSpawnedLevel", comparison))
				return 89;
			if (string.Equals(name, "SummonedUnitsLevel", comparison))
				return 90;
			if (string.Equals(name, "MovementSpeedBoost", comparison))
				return 91;
			if (string.Equals(name, "AttackSpeedPercentage", comparison))
				return 92;
			if (string.Equals(name, "AttackRange", comparison))
				return 93;
			if (string.Equals(name, "Invisibility", comparison))
				return 94;
			if (string.Equals(name, "NumAttacks", comparison))
				return 95;
			if (string.Equals(name, "GivenAbilityDuration", comparison))
				return 96;
			if (string.Equals(name, "GivenAbilityDamageChange", comparison))
				return 97;
			if (string.Equals(name, "GivenAbilityDamageOverride", comparison))
				return 98;
			if (string.Equals(name, "GivenAbilityHealthOverride", comparison))
				return 99;
			if (string.Equals(name, "GivenAbilityDpsOverride", comparison))
				return 100;
			if (string.Equals(name, "GivenAbilityMovementSpeed", comparison))
				return 101;
			if (string.Equals(name, "GivenAbilityMovementSpeedBoost", comparison))
				return 102;
			if (string.Equals(name, "GivenAbilityShieldPercent", comparison))
				return 103;
			if (string.Equals(name, "BoostDuration", comparison))
				return 104;
			if (string.Equals(name, "BoostCooldown", comparison))
				return 105;
			if (string.Equals(name, "BoostMaxStorage", comparison))
				return 106;
			if (string.Equals(name, "BoostMultiplier", comparison))
				return 107;
			if (string.Equals(name, "UnitsSpawnedBySpell1", comparison))
				return 108;
			if (string.Equals(name, "UnitsSpawnedBySpell2", comparison))
				return 109;
			if (string.Equals(name, "UnitsSpawnedBySpell3", comparison))
				return 110;
			if (string.Equals(name, "UnitsSpawnedBySpell4", comparison))
				return 111;
			if (string.Equals(name, "NumUnitSpawnedByProjectileHitSpell1", comparison))
				return 112;
			if (string.Equals(name, "NumUnitSpawnedByProjectileHitSpell2", comparison))
				return 113;
			if (string.Equals(name, "NumUnitSpawnedByProjectileHitSpell3", comparison))
				return 114;
			if (string.Equals(name, "NumUnitSpawnedByProjectileHitSpell4", comparison))
				return 115;
			if (string.Equals(name, "UnitsSpawnedBySpellLevel1", comparison))
				return 116;
			if (string.Equals(name, "UnitsSpawnedBySpellLevel2", comparison))
				return 117;
			if (string.Equals(name, "UnitsSpawnedBySpellLevel3", comparison))
				return 118;
			if (string.Equals(name, "UnitsSpawnedBySpellLevel4", comparison))
				return 119;
			if (string.Equals(name, "UnifiedLevelOfUnitsSpawnedByProjectileHitSpell", comparison))
				return 120;
			if (string.Equals(name, "AbilityHealthPercentageChange", comparison))
				return 121;
			if (string.Equals(name, "ExtraLootStolen", comparison))
				return 122;
			if (string.Equals(name, "Range", comparison))
				return 123;
			if (string.Equals(name, "DamageType", comparison))
				return 124;
			if (string.Equals(name, "TargetType", comparison))
				return 125;
			if (string.Equals(name, "PreferredTargetType", comparison))
				return 126;
			if (string.Equals(name, "TriggerRadius", comparison))
				return 127;
			if (string.Equals(name, "HousingSpace", comparison))
				return 128;
			if (string.Equals(name, "SpringSize", comparison))
				return 129;
			if (string.Equals(name, "EnrageSpeed", comparison))
				return 130;
			if (string.Equals(name, "MovementSpeed", comparison))
				return 131;
			if (string.Equals(name, "TrainingTimeInfo", comparison))
				return 132;
			if (string.Equals(name, "SummonTroopType", comparison))
				return 133;
			if (string.Equals(name, "AbilityDuration", comparison))
				return 134;
			if (string.Equals(name, "ActivationType", comparison))
				return 135;
			if (string.Equals(name, "ThrowingPosition", comparison))
				return 136;
			if (string.Equals(name, "TriggerHousing", comparison))
				return 137;
			if (string.Equals(name, "DamageMultiplierTarget", comparison))
				return 138;
			if (string.Equals(name, "SpeedDecrease", comparison))
				return 139;
			if (string.Equals(name, "SpeedBoostFromSpell", comparison))
				return 140;
			if (string.Equals(name, "DamageReductionFromSpell", comparison))
				return 141;
			if (string.Equals(name, "Count", comparison))
				return 142;

			return -1;
		}
	}
}