using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicVillageObjectData : LogicGameObjectData
	{
		private bool
			b_shipyard,
			b_rowBoat,
			b_clanGate,
			b_heroTavern,
			b_forge,
			b_seasonalDefenseUpgradeObject,
			b_lootCart,
			b_disabled,
			b_automaticUpgrades,
			b_requiresBuilder,
			b_hasInfoScreen,
			b_housesUnits;

		private int
			i_upgradeLevelCount,
			i_tileX100,
			i_tileY100,
			i_animX,
			i_animY,
			i_animID,
			i_animDir,
			i_animVisibilityOdds,
			i_unitHousing,
			i_goToStage;

		private int[]
			ai_buildTime,
			ai_buildCost,
			ai_requiredTownHallLevel;

		private LogicResourceData m_buildResourceData;
		private LogicEffectData m_pickUpEffect;

		public LogicVillageObjectData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicVillageObjectData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_disabled = GetBooleanValue("Disabled", 0);
			i_tileX100 = GetIntegerValue("TileX100", 0);
			i_tileY100 = GetIntegerValue("TileY100", 0);
			b_automaticUpgrades = GetBooleanValue("AutomaticUpgrades", 0);
			b_requiresBuilder = GetBooleanValue("RequiresBuilder", 0);
			m_pickUpEffect = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			i_animX = GetIntegerValue("AnimX", 0);
			i_animY = GetIntegerValue("AnimY", 0);
			i_animID = GetIntegerValue("AnimID", 0);
			i_animDir = GetIntegerValue("AnimDir", 0);
			i_animVisibilityOdds = GetIntegerValue("AnimVisibilityOdds", 0);
			i_goToStage = GetIntegerValue("GoToStage", 0);
			b_hasInfoScreen = GetBooleanValue("HasInfoScreen", 0);
			b_seasonalDefenseUpgradeObject = GetBooleanValue("IsSeasonalDefenseUpgradeObject", 0);
			i_unitHousing = GetIntegerValue("UnitHousing", 0);
			b_housesUnits = GetBooleanValue("HousesUnits", 0);

			b_shipyard = string.Equals("Shipyard", GetName());

			if (!b_shipyard)
			{
				b_shipyard = string.Equals("Shipyard2", GetName());
			}

			b_rowBoat = string.Equals("Rowboat", GetName());

			if (!b_rowBoat)
			{
				b_rowBoat = string.Equals("Rowboat2", GetName());
			}

			b_clanGate = string.Equals("ClanGate", GetName());
			b_heroTavern = GetName().StartsWith("HeroTavern", StringComparison.Ordinal);
			b_forge = string.Equals("Forge", GetName());
			b_lootCart = GetName().StartsWith("LootCart", StringComparison.Ordinal);

			i_upgradeLevelCount = m_row.GetBiggestArraySize();
			ai_buildCost = new int[m_row.GetBiggestArraySize()];
			ai_buildTime = new int[m_row.GetBiggestArraySize()];
			ai_requiredTownHallLevel = new int[m_row.GetBiggestArraySize()];

			for (int i = 0; i < i_upgradeLevelCount; i++)
			{
				ai_requiredTownHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
				ai_buildCost[i] = GetClampedIntegerValue("BuildCost", i);
				ai_buildTime[i] = 86400 * GetClampedIntegerValue("BuildTimeD", i) +
									  3600 * GetClampedIntegerValue("BuildTimeH", i) +
									  60 * GetClampedIntegerValue("BuildTimeM", i) +
									  GetClampedIntegerValue("BuildTimeS", i);
			}

			m_buildResourceData = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);
		}

		public bool IsShipyard() =>
			b_shipyard;

		public bool IsRowBoat() =>
			b_rowBoat;

		public bool IsLootCart() =>
			b_lootCart;

		/// <summary>Builders stand at this object while they upgrade a module of a seasonal defense.</summary>
		public bool IsSeasonalDefenseUpgradeObject() =>
			b_seasonalDefenseUpgradeObject;

		/// <summary>Builders stand at this object while they upgrade a hero of the Hero Hall.</summary>
		public bool IsHeroTavern() =>
			b_heroTavern;

		/// <summary>Builders stand at this object while they work for the forge.</summary>
		public bool IsForge() =>
			b_forge;

		public bool IsClanGate() =>
			b_clanGate;

		public int GetBuildTime(int index) =>
			ai_buildTime[index];

		public int GetBuildCost(int index) =>
			ai_buildCost[index];

		public int GetRequiredTownHallLevel(int index) =>
			ai_requiredTownHallLevel[index];

		public int GetUpgradeLevelCount() =>
			i_upgradeLevelCount;

		public LogicResourceData GetBuildResource() =>
			m_buildResourceData;

		public bool IsDisabled() =>
			b_disabled;

		public int GetTileX100() =>
			i_tileX100;

		public int GetTileY100() =>
			i_tileY100;

		public bool IsAutomaticUpgrades() =>
			b_automaticUpgrades;

		public bool IsRequiresBuilder() =>
			b_requiresBuilder;

		public LogicEffectData GetPickUpEffect() =>
			m_pickUpEffect;

		public int GetAnimX() =>
			i_animX;

		public int GetAnimY() =>
			i_animY;

		public int GetAnimID() =>
			i_animID;

		public int GetAnimDir() =>
			i_animDir;

		public int GetGoToStage() =>
			i_goToStage;

		public int GetAnimVisibilityOdds() =>
			i_animVisibilityOdds;

		public bool IsHasInfoScreen() =>
			b_hasInfoScreen;

		public int GetUnitHousing() =>
			i_unitHousing;

		public bool IsHousesUnits() =>
			b_housesUnits;
	}
}