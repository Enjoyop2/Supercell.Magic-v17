using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public class LogicGameObjectFilter
	{
		private int i_team;
		private int i_villageType;
		private bool b_enemyOnly;
		private bool b_aliveOnly;
		private bool b_value26;
		private bool[] ab_gameObjectTypes;

		private LogicArrayList<int> m_objectData;
		private LogicArrayList<int> m_ignoreGameObjects;

		public LogicGameObjectFilter()
		{
			i_team = -1;
			i_villageType = -1;
			b_aliveOnly = true;
		}

		public virtual void Destruct()
		{
			m_objectData = null;
			ab_gameObjectTypes = null;

			if (m_ignoreGameObjects != null)
			{
				m_ignoreGameObjects.Destruct();
				m_ignoreGameObjects = null;
			}
		}

		public bool ContainsGameObjectType(int type)
		{
			if (ab_gameObjectTypes != null)
				return ab_gameObjectTypes[type];
			return true;
		}

		public void AddGameObjectType(LogicGameObjectType type)
		{
			if (ab_gameObjectTypes == null)
				ab_gameObjectTypes = new bool[LogicGameObject.GAMEOBJECT_TYPE_COUNT];
			ab_gameObjectTypes[(int)type] = true;
		}


		public virtual bool TestGameObject(LogicGameObject gameObject)
		{
			if (i_villageType >= 0 && gameObject.GetVillageType() != i_villageType)
				return false;
			if (ab_gameObjectTypes != null && !ab_gameObjectTypes[(int)gameObject.GetGameObjectType()])
				return false;
			if (m_objectData != null && m_objectData.IndexOf(gameObject.GetData().GetGlobalID()) == -1)
				return false;
			if (m_ignoreGameObjects != null && m_ignoreGameObjects.IndexOf(gameObject.GetGlobalID()) != -1)
				return false;

			if (i_team != -1)
			{
				LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

				if (hitpointComponent != null)
				{
					if (b_enemyOnly != (hitpointComponent.GetTeam() != i_team) || b_aliveOnly && !gameObject.IsAlive())
					{
						return false;
					}

					if (b_value26)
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
				i_team = hitpointComponent.GetTeam();
				b_enemyOnly = true;
			}
			else
			{
				i_team = -1;
			}
		}

		public void PassFriendlyOnly(LogicGameObject gameObject)
		{
			LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

			if (hitpointComponent != null)
			{
				i_team = hitpointComponent.GetTeam();
				b_enemyOnly = false;
			}
			else
			{
				i_team = -1;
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
			b_aliveOnly = value;
		}

		public void SetValue26(bool value)
		{
			b_value26 = value;
		}
	}
}