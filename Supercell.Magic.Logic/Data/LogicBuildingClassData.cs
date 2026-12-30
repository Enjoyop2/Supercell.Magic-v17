using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicBuildingClassData : LogicData
	{
		private bool b_townHall2Class;
		private bool b_townHallClass;
		private bool b_wallClass;
		private bool b_workerClass;
		private bool b_canBuy;
		private bool b_shopCategoryResource;
		private bool b_shopCategoryArmy;
		private bool b_shopCategoryDefense;
		private bool b_npc;
		private bool b_nonFunctional;
		private bool b_anyBuilding;

		private LogicBuildingClassData m_parentClass;

		public LogicBuildingClassData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBuildingClassData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			b_canBuy = GetBooleanValue("CanBuy", 0);
			b_shopCategoryResource = GetBooleanValue("ShopCategoryResource", 0);
			b_shopCategoryArmy = GetBooleanValue("ShopCategoryArmy", 0);
			b_shopCategoryDefense = GetBooleanValue("ShopCategoryDefense", 0);

			b_workerClass = string.Equals("Worker", GetName());

			if (!b_workerClass)
			{
				b_workerClass = string.Equals("Worker2", GetName());
			}

			b_townHallClass = string.Equals("Town Hall", GetName());
			b_townHall2Class = string.Equals("Town Hall2", GetName());
			b_wallClass = string.Equals("Wall", GetName());
			b_npc = GetBooleanValue("Npc", 0);
			b_nonFunctional = string.Equals("NonFunctional", GetName());
			b_anyBuilding = string.Equals("Any Building", GetName());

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
				b_townHallClass |= parentClass.b_townHallClass;
				b_townHall2Class |= parentClass.b_townHall2Class;
				b_npc |= parentClass.b_npc;
				b_wallClass |= parentClass.b_wallClass;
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
			return b_npc;
		}

		public bool IsNonFunctional()
		{
			return b_nonFunctional;
		}

		public bool IsAnyBuilding()
		{
			return b_anyBuilding;
		}

		public bool IsWorker()
		{
			return b_workerClass;
		}

		public bool IsTownHall()
		{
			return b_townHallClass;
		}

		public bool IsTownHall2()
		{
			return b_townHall2Class;
		}

		public bool IsWall()
		{
			return b_wallClass;
		}

		public bool CanBuy()
		{
			return b_canBuy;
		}

		public bool IsShopCategoryResource()
		{
			return b_shopCategoryResource;
		}

		public bool IsShopCategoryArmy()
		{
			return b_shopCategoryArmy;
		}

		public bool IsShopCategoryDefense()
		{
			return b_shopCategoryDefense;
		}
	}
}