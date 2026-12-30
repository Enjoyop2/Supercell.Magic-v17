using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public class LogicGameObjectFilter
	{
		private int m_team;
		private int m_villageType;
		private bool m_enemyOnly;
		private bool m_aliveOnly;
		private bool m_value26;
		private bool[] m_gameObjectTypes;

		private LogicArrayList<int> m_objectData;
		private LogicArrayList<int> m_ignoreGameObjects;

		public LogicGameObjectFilter()
		{
			m_team = -1;
			m_villageType = -1;
			m_aliveOnly = true;
		}

		public virtual void Destruct()
		{
			m_objectData = null;
			m_gameObjectTypes = null;

			if (m_ignoreGameObjects != null)
			{
				m_ignoreGameObjects.Destruct();
				m_ignoreGameObjects = null;
			}
		}

		public bool ContainsGameObjectType(int type)
		{
			if (m_gameObjectTypes != null)
				return m_gameObjectTypes[type];
			return true;
		}

		public void AddGameObjectType(LogicGameObjectType type)
		{
			if (m_gameObjectTypes == null)
				m_gameObjectTypes = new bool[LogicGameObject.GAMEOBJECT_TYPE_COUNT];
			m_gameObjectTypes[(int)type] = true;
		}


		public virtual bool TestGameObject(LogicGameObject gameObject)
		{
			if (m_villageType >= 0 && gameObject.GetVillageType() != m_villageType)
				return false;
			if (m_gameObjectTypes != null && !m_gameObjectTypes[(int)gameObject.GetGameObjectType()])
				return false;
			if (m_objectData != null && m_objectData.IndexOf(gameObject.GetData().GetGlobalID()) == -1)
				return false;
			if (m_ignoreGameObjects != null && m_ignoreGameObjects.IndexOf(gameObject.GetGlobalID()) != -1)
				return false;

			if (m_team != -1)
			{
				LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

				if (hitpointComponent != null)
				{
					if (m_enemyOnly != (hitpointComponent.GetTeam() != m_team) || m_aliveOnly && !gameObject.IsAlive())
					{
						return false;
					}

					if (m_value26)
					{
						LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

						if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
						{
							return false;
						}
					}
				}
			}

			return true;
		}

		public virtual bool IsComponentFilter()
		{
			return false;
		}

		public void PassEnemyOnly(LogicGameObject gameObject)
		{
			LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

			if (hitpointComponent != null)
			{
				m_team = hitpointComponent.GetTeam();
				m_enemyOnly = true;
			}
			else
			{
				m_team = -1;
			}
		}

		public void PassFriendlyOnly(LogicGameObject gameObject)
		{
			LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

			if (hitpointComponent != null)
			{
				m_team = hitpointComponent.GetTeam();
				m_enemyOnly = false;
			}
			else
			{
				m_team = -1;
			}
		}

		public void RemoveAllIgnoreObjects()
		{
			if (m_ignoreGameObjects != null)
			{
				m_ignoreGameObjects.Destruct();
				m_ignoreGameObjects = null;
			}
		}

		public void AddIgnoreObject(LogicGameObject gameObject)
		{
			if (m_ignoreGameObjects == null)
				m_ignoreGameObjects = new LogicArrayList<int>();
			m_ignoreGameObjects.Add(gameObject.GetGlobalID());
		}

		public void AddObjectData(LogicData data)
		{
			if (m_objectData == null)
				m_objectData = new LogicArrayList<int>();
			m_objectData.Add(data.GetGlobalID());
		}

		public void SetAliveOnly(bool value)
		{
			m_aliveOnly = value;
		}

		public void SetValue26(bool value)
		{
			m_value26 = value;
		}
	}
}