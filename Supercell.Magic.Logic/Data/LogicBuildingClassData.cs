namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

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

            this.m_canBuy = this.GetBooleanValue("CanBuy", 0);
            this.m_shopCategoryResource = this.GetBooleanValue("ShopCategoryResource", 0);
            this.m_shopCategoryArmy = this.GetBooleanValue("ShopCategoryArmy", 0);
            this.m_shopCategoryDefense = this.GetBooleanValue("ShopCategoryDefense", 0);

            this.m_workerClass = string.Equals("Worker", this.GetName());

            if (!this.m_workerClass)
            {
                this.m_workerClass = string.Equals("Worker2", this.GetName());
            }

            this.m_townHallClass = string.Equals("Town Hall", this.GetName());
            this.m_townHall2Class = string.Equals("Town Hall2", this.GetName());
            this.m_wallClass = string.Equals("Wall", this.GetName());
            this.m_npc = this.GetBooleanValue("Npc", 0);
            this.m_nonFunctional = string.Equals("NonFunctional", this.GetName());
            this.m_anyBuilding = string.Equals("Any Building", this.GetName());

            if (this.GetValue("ParentClass", 0).Length != 0)
            {
                this.m_parentClass = LogicDataTables.GetBuildingClassByName(this.GetValue("ParentClass", 0), this);
            }
        }

        /// <summary>A class takes these properties from every class above it.</summary>
        public override void CreateReferences2()
        {
            for (LogicBuildingClassData parentClass = this.m_parentClass; parentClass != null; parentClass = parentClass.m_parentClass)
            {
                this.m_townHallClass |= parentClass.m_townHallClass;
                this.m_townHall2Class |= parentClass.m_townHall2Class;
                this.m_npc |= parentClass.m_npc;
                this.m_wallClass |= parentClass.m_wallClass;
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
            return this.m_npc;
        }

        public bool IsNonFunctional()
        {
            return this.m_nonFunctional;
        }

        public bool IsAnyBuilding()
        {
            return this.m_anyBuilding;
        }

        public bool IsWorker()
        {
            return this.m_workerClass;
        }

        public bool IsTownHall()
        {
            return this.m_townHallClass;
        }

        public bool IsTownHall2()
        {
            return this.m_townHall2Class;
        }

        public bool IsWall()
        {
            return this.m_wallClass;
        }

        public bool CanBuy()
        {
            return this.m_canBuy;
        }

        public bool IsShopCategoryResource()
        {
            return this.m_shopCategoryResource;
        }

        public bool IsShopCategoryArmy()
        {
            return this.m_shopCategoryArmy;
        }

        public bool IsShopCategoryDefense()
        {
            return this.m_shopCategoryDefense;
        }
    }
}