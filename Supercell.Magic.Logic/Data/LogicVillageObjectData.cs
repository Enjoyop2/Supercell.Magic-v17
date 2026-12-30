using System;

using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Data
{
	public class LogicVillageObjectData : LogicGameObjectData
	{
		private int m_upgradeLevelCount;
		private int m_tileX100;
		private int m_tileY100;
		private int m_animX;
		private int m_animY;
		private int m_animID;
		private int m_animDir;
		private int m_animVisibilityOdds;
		private int m_unitHousing;
		private int m_goToStage;

		private int[] m_buildTime;
		private int[] m_buildCost;
		private int[] m_requiredTownHallLevel;

		private bool m_shipyard;
		private bool m_rowBoat;
		private bool m_clanGate;
		private bool m_heroTavern;
		private bool m_forge;
		private bool m_seasonalDefenseUpgradeObject;
		private bool m_lootCart;
		private bool m_disabled;
		private bool m_automaticUpgrades;
		private bool m_requiresBuilder;
		private bool m_hasInfoScreen;
		private bool m_housesUnits;

		private LogicResourceData m_buildResourceData;
		private LogicEffectData m_pickUpEffect;

		public LogicVillageObjectData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicVillageObjectData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_disabled = GetBooleanValue("Disabled", 0);
			m_tileX100 = GetIntegerValue("TileX100", 0);
			m_tileY100 = GetIntegerValue("TileY100", 0);
			m_automaticUpgrades = GetBooleanValue("AutomaticUpgrades", 0);
			m_requiresBuilder = GetBooleanValue("RequiresBuilder", 0);
			m_pickUpEffect = LogicDataTables.GetEffectByName(GetValue("PickUpEffect", 0), this);
			m_animX = GetIntegerValue("AnimX", 0);
			m_animY = GetIntegerValue("AnimY", 0);
			m_animID = GetIntegerValue("AnimID", 0);
			m_animDir = GetIntegerValue("AnimDir", 0);
			m_animVisibilityOdds = GetIntegerValue("AnimVisibilityOdds", 0);
			m_goToStage = GetIntegerValue("GoToStage", 0);
			m_hasInfoScreen = GetBooleanValue("HasInfoScreen", 0);
			m_seasonalDefenseUpgradeObject = GetBooleanValue("IsSeasonalDefenseUpgradeObject", 0);
			m_unitHousing = GetIntegerValue("UnitHousing", 0);
			m_housesUnits = GetBooleanValue("HousesUnits", 0);

			m_shipyard = string.Equals("Shipyard", GetName());

			if (!m_shipyard)
			{
				m_shipyard = string.Equals("Shipyard2", GetName());
			}

			m_rowBoat = string.Equals("Rowboat", GetName());

			if (!m_rowBoat)
			{
				m_rowBoat = string.Equals("Rowboat2", GetName());
			}

			m_clanGate = string.Equals("ClanGate", GetName());
			m_heroTavern = GetName().StartsWith("HeroTavern", StringComparison.Ordinal);
			m_forge = string.Equals("Forge", GetName());
			m_lootCart = GetName().StartsWith("LootCart", StringComparison.Ordinal);

			m_upgradeLevelCount = m_row.GetBiggestArraySize();
			m_buildCost = new int[m_row.GetBiggestArraySize()];
			m_buildTime = new int[m_row.GetBiggestArraySize()];
			m_requiredTownHallLevel = new int[m_row.GetBiggestArraySize()];

			for (int i = 0; i < m_upgradeLevelCount; i++)
			{
				m_requiredTownHallLevel[i] = LogicMath.Max(GetClampedIntegerValue("TownHallLevel", i) - 1, 0);
				m_buildCost[i] = GetClampedIntegerValue("BuildCost", i);
				m_buildTime[i] = 86400 * GetClampedIntegerValue("BuildTimeD", i) +
									  3600 * GetClampedIntegerValue("BuildTimeH", i) +
									  60 * GetClampedIntegerValue("BuildTimeM", i) +
									  GetClampedIntegerValue("BuildTimeS", i);
			}

			m_buildResourceData = LogicDataTables.GetResourceByName(GetValue("BuildResource", 0), this);
		}

		public bool IsShipyard()
		{
			return m_shipyard;
		}

		public bool IsRowBoat()
		{
			return m_rowBoat;
		}

		public bool IsLootCart()
		{
			return m_lootCart;
		}

		/// <summary>Builders stand at this object while they upgrade a module of a seasonal defense.</summary>
		public bool IsSeasonalDefenseUpgradeObject()
		{
			return m_seasonalDefenseUpgradeObject;
		}

		/// <summary>Builders stand at this object while they upgrade a hero of the Hero Hall.</summary>
		public bool IsHeroTavern()
		{
			return m_heroTavern;
		}

		/// <summary>Builders stand at this object while they work for the forge.</summary>
		public bool IsForge()
		{
			return m_forge;
		}

		public bool IsClanGate()
		{
			return m_clanGate;
		}

		public int GetBuildTime(int index)
		{
			return m_buildTime[index];
		}

		public int GetBuildCost(int index)
		{
			return m_buildCost[index];
		}

		public int GetRequiredTownHallLevel(int index)
		{
			return m_requiredTownHallLevel[index];
		}

		public int GetUpgradeLevelCount()
		{
			return m_upgradeLevelCount;
		}

		public LogicResourceData GetBuildResource()
		{
			return m_buildResourceData;
		}

		public bool IsDisabled()
		{
			return m_disabled;
		}

		public int GetTileX100()
		{
			return m_tileX100;
		}

		public int GetTileY100()
		{
			return m_tileY100;
		}

		public bool IsAutomaticUpgrades()
		{
			return m_automaticUpgrades;
		}

		public bool IsRequiresBuilder()
		{
			return m_requiresBuilder;
		}

		public LogicEffectData GetPickUpEffect()
		{
			return m_pickUpEffect;
		}

		public int GetAnimX()
		{
			return m_animX;
		}

		public int GetAnimY()
		{
			return m_animY;
		}

		public int GetAnimID()
		{
			return m_animID;
		}

		public int GetAnimDir()
		{
			return m_animDir;
		}

		public int GetGoToStage()
		{
			return m_goToStage;
		}

		public int GetAnimVisibilityOdds()
		{
			return m_animVisibilityOdds;
		}

		public bool IsHasInfoScreen()
		{
			return m_hasInfoScreen;
		}

		public int GetUnitHousing()
		{
			return m_unitHousing;
		}

		public bool IsHousesUnits()
		{
			return m_housesUnits;
		}
	}
}