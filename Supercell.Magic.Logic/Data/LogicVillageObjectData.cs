using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicVillageObjectData : LogicGameObjectData
	{
		private int i_upgradeLevelCount;
		private int i_tileX100;
		private int i_tileY100;
		private int i_animX;
		private int i_animY;
		private int i_animID;
		private int i_animDir;
		private int i_animVisibilityOdds;
		private int i_unitHousing;
		private int i_goToStage;

		private int[] ai_buildTime;
		private int[] ai_buildCost;
		private int[] ai_requiredTownHallLevel;

		private bool b_shipyard;
		private bool b_rowBoat;
		private bool b_clanGate;
		private bool b_heroTavern;
		private bool b_forge;
		private bool b_seasonalDefenseUpgradeObject;
		private bool b_lootCart;
		private bool b_disabled;
		private bool b_automaticUpgrades;
		private bool b_requiresBuilder;
		private bool b_hasInfoScreen;
		private bool b_housesUnits;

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

		public bool IsShipyard()
		{
			return b_shipyard;
		}

		public bool IsRowBoat()
		{
			return b_rowBoat;
		}

		public bool IsLootCart()
		{
			return b_lootCart;
		}

		/// <summary>Builders stand at this object while they upgrade a module of a seasonal defense.</summary>
		public bool IsSeasonalDefenseUpgradeObject()
		{
			return b_seasonalDefenseUpgradeObject;
		}

		/// <summary>Builders stand at this object while they upgrade a hero of the Hero Hall.</summary>
		public bool IsHeroTavern()
		{
			return b_heroTavern;
		}

		/// <summary>Builders stand at this object while they work for the forge.</summary>
		public bool IsForge()
		{
			return b_forge;
		}

		public bool IsClanGate()
		{
			return b_clanGate;
		}

		public int GetBuildTime(int index)
		{
			return ai_buildTime[index];
		}

		public int GetBuildCost(int index)
		{
			return ai_buildCost[index];
		}

		public int GetRequiredTownHallLevel(int index)
		{
			return ai_requiredTownHallLevel[index];
		}

		public int GetUpgradeLevelCount()
		{
			return i_upgradeLevelCount;
		}

		public LogicResourceData GetBuildResource()
		{
			return m_buildResourceData;
		}

		public bool IsDisabled()
		{
			return b_disabled;
		}

		public int GetTileX100()
		{
			return i_tileX100;
		}

		public int GetTileY100()
		{
			return i_tileY100;
		}

		public bool IsAutomaticUpgrades()
		{
			return b_automaticUpgrades;
		}

		public bool IsRequiresBuilder()
		{
			return b_requiresBuilder;
		}

		public LogicEffectData GetPickUpEffect()
		{
			return m_pickUpEffect;
		}

		public int GetAnimX()
		{
			return i_animX;
		}

		public int GetAnimY()
		{
			return i_animY;
		}

		public int GetAnimID()
		{
			return i_animID;
		}

		public int GetAnimDir()
		{
			return i_animDir;
		}

		public int GetGoToStage()
		{
			return i_goToStage;
		}

		public int GetAnimVisibilityOdds()
		{
			return i_animVisibilityOdds;
		}

		public bool IsHasInfoScreen()
		{
			return b_hasInfoScreen;
		}

		public int GetUnitHousing()
		{
			return i_unitHousing;
		}

		public bool IsHousesUnits()
		{
			return b_housesUnits;
		}
	}
}