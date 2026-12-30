using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.GameObject
{
	public class LogicBuildingFilter : LogicGameObjectFilter
	{
		private LogicData m_buildingClass;

		public LogicBuildingFilter()
		{
			AddGameObjectType(LogicGameObjectType.BUILDING);
		}

		public override void Destruct()
		{
			base.Destruct();
			m_buildingClass = null;
		}

		public void AddBuildingClass(LogicData data)
		{
			m_buildingClass = data;
		}

		public override bool TestGameObject(LogicGameObject gameObject)
		{
			return base.TestGameObject(gameObject) && gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING &&
				   (m_buildingClass == null || ((LogicBuilding)gameObject).GetBuildingData().GetBuildingClass().IsA(m_buildingClass));
		}
	}
}