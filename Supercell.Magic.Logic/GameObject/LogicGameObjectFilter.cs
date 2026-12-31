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
        private bool m_deadOnly;
        private bool m_excludeUndergroundAndGarrisonedUnits;
        private bool m_excludeInvisible;
        private bool m_excludeHidden;
        private bool m_excludeMovementOverride;
        private bool m_validTargetOnly;
        private bool m_hitpointComponentOnly;
        private bool m_movementComponentOnly;
        private bool m_combatComponentOnly;
        private bool m_canOpenClanCastleOnly;
        private int m_ignoreMasterId;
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

                if (hitpointComponent != null && this.m_enemyOnly != (hitpointComponent.GetTeam() != this.m_team))
                {
                    return false;
                }
            }

            if (this.m_deadOnly && gameObject.IsAlive() || this.m_aliveOnly && !gameObject.IsAlive())
            {
                return false;
            }

            LogicCombatComponent combatComponent = gameObject.GetCombatComponent();

            if (this.m_excludeUndergroundAndGarrisonedUnits && combatComponent != null &&
                (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null))
            {
                return false;
            }

            if (this.m_excludeInvisible && gameObject.IsInvisible() ||
                this.m_excludeHidden && gameObject.IsHidden() ||
                this.m_excludeMovementOverride && gameObject.HasMovementOverrideAbility() ||
                this.m_validTargetOnly && !gameObject.IsValidTarget272() ||
                this.m_hitpointComponentOnly && gameObject.GetHitpointComponent() == null ||
                this.m_movementComponentOnly && gameObject.GetMovementComponent() == null ||
                this.m_combatComponentOnly && combatComponent == null)
            {
                return false;
            }

            if (this.m_canOpenClanCastleOnly &&
                (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER || ((LogicCharacter) gameObject).GetCharacterData().GetDoesNotOpenCC()))
            {
                return false;
            }

            return this.m_ignoreMasterId == 0 || combatComponent == null || combatComponent.GetMaster() == null ||
                   combatComponent.GetMaster().GetGlobalID() != this.m_ignoreMasterId;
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

        public void SetDeadOnly(bool value)
        {
            this.m_deadOnly = value;
        }

        public void SetExcludeUndergroundAndGarrisonedUnits(bool value)
        {
            this.m_excludeUndergroundAndGarrisonedUnits = value;
        }

        public void SetExcludeInvisible(bool value)
        {
            this.m_excludeInvisible = value;
        }

        public void SetExcludeHidden(bool value)
        {
            this.m_excludeHidden = value;
        }

        public void SetExcludeMovementOverride(bool value)
        {
            this.m_excludeMovementOverride = value;
        }

        public void SetValidTargetOnly(bool value)
        {
            this.m_validTargetOnly = value;
        }

        public void SetHitpointComponentOnly(bool value)
        {
            this.m_hitpointComponentOnly = value;
        }

        public void SetMovementComponentOnly(bool value)
        {
            this.m_movementComponentOnly = value;
        }

        public void SetCombatComponentOnly(bool value)
        {
            this.m_combatComponentOnly = value;
        }

        public void SetCanOpenClanCastleOnly(bool value)
        {
            this.m_canOpenClanCastleOnly = value;
        }

        public void IgnoreUnitsOfMaster(LogicGameObject master)
        {
            this.m_ignoreMasterId = master.GetGlobalID();
        }
    }
}