namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;

    public class LogicBuildingFilter : LogicGameObjectFilter
    {
        private LogicData m_buildingClass;
        private LogicData m_preferredTarget;
        private bool m_excludeWalls;
        private bool m_excludeConsumedDebris;

        public LogicBuildingFilter()
        {
            this.AddGameObjectType(LogicGameObjectType.BUILDING);
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_buildingClass = null;
            this.m_preferredTarget = null;
        }

        public void AddBuildingClass(LogicData data)
        {
            this.m_buildingClass = data;
        }

        public void SetPreferredTarget(LogicData data)
        {
            this.m_preferredTarget = data;
        }

        public void SetExcludeWalls(bool value)
        {
            this.m_excludeWalls = value;
        }

        public void SetExcludeConsumedDebris(bool value)
        {
            this.m_excludeConsumedDebris = value;
        }

        public override bool TestGameObject(LogicGameObject gameObject)
        {
            return base.TestGameObject(gameObject) && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING &&
                   (!this.m_excludeWalls || !gameObject.IsWall()) &&
                   (this.m_buildingClass == null || ((LogicBuilding) gameObject).GetBuildingData().GetBuildingClass().IsA(this.m_buildingClass)) &&
                   (this.m_preferredTarget == null || LogicCombatComponent.IsPreferredTarget(this.m_preferredTarget, gameObject)) &&
                   (!this.m_excludeConsumedDebris || !((LogicBuilding) gameObject).IsDebrisConsumed());
        }
    }
}
