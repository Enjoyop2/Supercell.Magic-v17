namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;

    public class LogicBuildingFilter : LogicGameObjectFilter
    {
        private LogicData m_buildingClass;

        public LogicBuildingFilter()
        {
            this.AddGameObjectType(LogicGameObjectType.BUILDING);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_buildingClass = null;
        }

        public void AddBuildingClass(LogicData data)
        {
            this.m_buildingClass = data;
        }

        public override bool TestGameObject(LogicGameObject gameObject)
        {
            return base.TestGameObject(gameObject) && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING &&
                   (this.m_buildingClass == null || ((LogicBuilding) gameObject).GetBuildingData().GetBuildingClass().IsA(this.m_buildingClass));
        }
    }
}
