using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBuildingClassData : LogicData
	{
		private bool m_townHall2Class;
		private bool m_townHallClass;
		private bool m_wallClass;
		private bool m_workerClass;
		private bool m_canBuy;
		private bool m_shopCategoryResource;
		private bool m_shopCategoryArmy;
		private bool m_shopCategoryDefense;
		private bool m_npc;
		private bool m_nonFunctional;
		private bool m_anyBuilding;

		private LogicBuildingClassData m_parentClass;

		public LogicBuildingClassData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBuildingClassData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			m_canBuy = GetBooleanValue("CanBuy", 0);
			m_shopCategoryResource = GetBooleanValue("ShopCategoryResource", 0);
			m_shopCategoryArmy = GetBooleanValue("ShopCategoryArmy", 0);
			m_shopCategoryDefense = GetBooleanValue("ShopCategoryDefense", 0);

			m_workerClass = string.Equals("Worker", GetName());

			if (!m_workerClass)
			{
				m_workerClass = string.Equals("Worker2", GetName());
			}

			m_townHallClass = string.Equals("Town Hall", GetName());
			m_townHall2Class = string.Equals("Town Hall2", GetName());
			m_wallClass = string.Equals("Wall", GetName());
			m_npc = GetBooleanValue("Npc", 0);
			m_nonFunctional = string.Equals("NonFunctional", GetName());
			m_anyBuilding = string.Equals("Any Building", GetName());

			if (GetValue("ParentClass", 0).Length != 0)
			{
				m_parentClass = LogicDataTables.GetBuildingClassByName(GetValue("ParentClass", 0), this);
			}
		}

		/// <summary>A class takes these properties from every class above it.</summary>
		public override void CreateReferences2()
		{
			for (LogicBuildingClassData parentClass = m_parentClass; parentClass != null; parentClass = parentClass.m_parentClass)
			{
				m_townHallClass |= parentClass.m_townHallClass;
				m_townHall2Class |= parentClass.m_townHall2Class;
				m_npc |= parentClass.m_npc;
				m_wallClass |= parentClass.m_wallClass;
			}
		}

		/// <summary>A class is itself and every class above it.</summary>
		public bool IsA(LogicData data)
		{
			LogicBuildingClassData buildingClass = this;

			while (buildingClass != data && buildingClass.m_parentClass != null)
			{
				buildingClass = buildingClass.m_parentClass;
			}

			return buildingClass == data;
		}

		public bool IsNpc()
		{
			return m_npc;
		}

		public bool IsNonFunctional()
		{
			return m_nonFunctional;
		}

		public bool IsAnyBuilding()
		{
			return m_anyBuilding;
		}

		public bool IsWorker()
		{
			return m_workerClass;
		}

		public bool IsTownHall()
		{
			return m_townHallClass;
		}

		public bool IsTownHall2()
		{
			return m_townHall2Class;
		}

		public bool IsWall()
		{
			return m_wallClass;
		}

		public bool CanBuy()
		{
			return m_canBuy;
		}

		public bool IsShopCategoryResource()
		{
			return m_shopCategoryResource;
		}

		public bool IsShopCategoryArmy()
		{
			return m_shopCategoryArmy;
		}

		public bool IsShopCategoryDefense()
		{
			return m_shopCategoryDefense;
		}
	}
}