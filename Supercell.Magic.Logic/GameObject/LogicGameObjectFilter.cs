namespace Supercell.Magic.Logic.GameObject
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Titan.Util;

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
            this.m_team = -1;
            this.m_villageType = -1;
            this.m_aliveOnly = true;
        }

        public virtual void Destruct()
        {
            this.m_objectData = null;
            this.m_gameObjectTypes = null;

            if (this.m_ignoreGameObjects != null)
            {
                this.m_ignoreGameObjects.Destruct();
                this.m_ignoreGameObjects = null;
            }
        }

        public bool ContainsGameObjectType(int type)
        {
            if (this.m_gameObjectTypes != null)
                return this.m_gameObjectTypes[type];
            return true;
        }

        public void AddGameObjectType(LogicGameObjectType type)
        {
            if (this.m_gameObjectTypes == null)
                this.m_gameObjectTypes = new bool[LogicGameObject.GAMEOBJECT_TYPE_COUNT];
            this.m_gameObjectTypes[(int) type] = true;
        }


        public virtual bool TestGameObject(LogicGameObject gameObject)
        {
            if (this.m_villageType >= 0 && gameObject.GetVillageType() != this.m_villageType)
                return false;
            if (this.m_gameObjectTypes != null && !this.m_gameObjectTypes[(int) gameObject.GetGameObjectType()])
                return false;
            if (this.m_objectData != null && this.m_objectData.IndexOf(gameObject.GetData().GetGlobalID()) == -1)
                return false;
            if (this.m_ignoreGameObjects != null && this.m_ignoreGameObjects.IndexOf(gameObject.GetGlobalID()) != -1)
                return false;

            if (this.m_team != -1)
            {
                LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

                if (hitpointComponent != null)
                {
                    if (this.m_enemyOnly != (hitpointComponent.GetTeam() != this.m_team) || this.m_aliveOnly && !gameObject.IsAlive())
                    {
                        return false;
                    }

                    if (this.m_value26)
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
                this.m_team = hitpointComponent.GetTeam();
                this.m_enemyOnly = true;
            }
            else
            {
                this.m_team = -1;
            }
        }

        public void PassFriendlyOnly(LogicGameObject gameObject)
        {
            LogicHitpointComponent hitpointComponent = gameObject.GetHitpointComponent();

            if (hitpointComponent != null)
            {
                this.m_team = hitpointComponent.GetTeam();
                this.m_enemyOnly = false;
            }
            else
            {
                this.m_team = -1;
            }
        }

        public void RemoveAllIgnoreObjects()
        {
            if (this.m_ignoreGameObjects != null)
            {
                this.m_ignoreGameObjects.Destruct();
                this.m_ignoreGameObjects = null;
            }
        }

        public void AddIgnoreObject(LogicGameObject gameObject)
        {
            if (this.m_ignoreGameObjects == null)
                this.m_ignoreGameObjects = new LogicArrayList<int>();
            this.m_ignoreGameObjects.Add(gameObject.GetGlobalID());
        }

        public void AddObjectData(LogicData data)
        {
            if (this.m_objectData == null)
                this.m_objectData = new LogicArrayList<int>();
            this.m_objectData.Add(data.GetGlobalID());
        }

        public void SetAliveOnly(bool value)
        {
            this.m_aliveOnly = value;
        }

        public void SetValue26(bool value)
        {
            this.m_value26 = value;
        }
    }
}