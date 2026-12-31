namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicTriggerComponent : LogicComponent
    {
        private readonly int m_triggerRadius;
        private readonly int m_minTriggerHousingLimit;
        private readonly int m_triggerTickModulo;
        private int m_value24;
        private int m_maxUnitHousing;

        private bool m_triggered;
        private bool m_airTrigger;
        private bool m_groundTrigger;
        private readonly bool m_triggeredByInvisibleUnits;

        public LogicTriggerComponent(LogicGameObject gameObject, int triggerRadius, bool airTrigger, bool groundTrigger, bool triggeredByInvisibleUnits, int minTriggerHousingLimit) :
            base(gameObject)
        {
            this.m_triggerRadius = triggerRadius;
            this.m_airTrigger = airTrigger;
            this.m_groundTrigger = groundTrigger;
            this.m_triggeredByInvisibleUnits = triggeredByInvisibleUnits;
            this.m_minTriggerHousingLimit = minTriggerHousingLimit;
            this.m_value24 = -1;
            this.m_triggerTickModulo = LogicDataTables.GetGlobals().GetTriggerModulo();

            if (gameObject.GetGameObjectType() == LogicGameObjectType.TRAP)
            {
                int triggerTickModulo = ((LogicTrap) gameObject).GetTrapData().GetTriggerTickModulo();

                if (triggerTickModulo != 0)
                {
                    this.m_triggerTickModulo = triggerTickModulo;
                }
            }
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.TRIGGER;
        }

        public override void Tick()
        {
            LogicLevel level = this.m_parent.GetLevel();

            if (this.m_triggered || !level.IsInCombatState() || level.GetGameMode().GetNextStageDelayMillis() >= 0)
            {
                return;
            }

            if (this.m_triggerTickModulo >= 1)
            {
                if (this.m_value24 == -1)
                {
                    int globalId = this.m_parent.GetGlobalID();

                    if (globalId == 0)
                    {
                        return;
                    }

                    this.m_value24 = globalId % this.m_triggerTickModulo;
                }

                if (++this.m_value24 % this.m_triggerTickModulo != 0)
                {
                    return;
                }

                this.m_value24 = 0;
            }

            bool sumHousingSpace = this.m_parent.GetGameObjectType() == LogicGameObjectType.TRAP && !((LogicTrap) this.m_parent).GetTrapData().IsSingleTarget();
            int totalHousingSpace = 0;

            LogicArrayList<LogicComponent> components = this.m_parent.GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicGameObject gameObject = components[i].GetParent();

                if (gameObject.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    continue;
                }

                LogicCharacter character = (LogicCharacter) gameObject;

                if (character.GetRecalled() && !character.IsRedeploying())
                {
                    continue;
                }

                LogicMovementComponent movementComponent = character.GetMovementComponent();

                bool triggerDisabled = movementComponent != null && movementComponent.GetMovementSystem().IsPushed() && movementComponent.GetMovementSystem().IgnorePush();

                if (!character.TriggersTraps() || triggerDisabled)
                {
                    continue;
                }

                int housingSpace = this.ObjectClose(character);

                if (sumHousingSpace)
                {
                    totalHousingSpace += housingSpace;
                }
                else if (housingSpace >= 1 && housingSpace >= this.m_minTriggerHousingLimit)
                {
                    this.m_triggered = true;
                    return;
                }
            }

            if (totalHousingSpace >= 1 && totalHousingSpace >= this.m_minTriggerHousingLimit)
            {
                this.m_triggered = true;
            }
        }

        public int ObjectClose(LogicCharacter character)
        {
            if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 || character.HasMovementOverrideAbility())
            {
                return 0;
            }

            LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

            if (hitpointComponent != null && (hitpointComponent.GetTeam() == 1 || hitpointComponent.GetHitpoints() < 1))
            {
                return 0;
            }

            LogicCharacterData data = character.GetCharacterData();
            int unitHousing = data.GetClampedIntegerValue("HousingSpace", LogicMath.Max(0, character.GetUpgradeLevel()));

            if (this.m_maxUnitHousing >= 1 && (unitHousing > this.m_maxUnitHousing || character.IsSiegeMachine()))
            {
                return 0;
            }

            LogicCombatComponent combatComponent = character.GetCombatComponent();

            if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null))
            {
                return 0;
            }

            if (character.IsFlying())
            {
                if (!this.m_airTrigger)
                {
                    return 0;
                }
            }
            else
            {
                LogicMovementComponent movementComponent = character.GetMovementComponent();

                if (!this.m_groundTrigger || movementComponent != null && movementComponent.GetMovementSystem().IgnorePush())
                {
                    return 0;
                }
            }

            if (!this.m_triggeredByInvisibleUnits && character.IsInvisible())
            {
                return 0;
            }

            int distanceX = character.GetX() - this.m_parent.GetMidX();
            int distanceY = character.GetY() - this.m_parent.GetMidY();

            if (LogicMath.Abs(distanceX) > this.m_triggerRadius || LogicMath.Abs(distanceY) > this.m_triggerRadius)
            {
                return 0;
            }

            int housingSpace = character.IsSiegeMachine() && this.m_minTriggerHousingLimit > 0 ? this.m_minTriggerHousingLimit : unitHousing;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.TRAP)
            {
                LogicTrap trap = (LogicTrap) this.m_parent;
                LogicTrapData trapData = trap.GetTrapData();

                if (trapData.HasRectangularTriggerArea(trap.GetUpgradeLevel()))
                {
                    int radius = trapData.GetPenetratingRadius();
                    int minX = -radius;
                    int maxX = radius;
                    int minY = -radius;
                    int maxY = radius;

                    switch (trap.GetTrapDirection(this.m_parent.GetLevel().GetLayoutIndex(), false))
                    {
                        case 0:
                            minX = 0;
                            maxX = this.m_triggerRadius;
                            break;
                        case 1:
                            minY = 0;
                            maxY = this.m_triggerRadius;
                            break;
                        case 2:
                            minX = -this.m_triggerRadius;
                            maxX = 0;
                            break;
                        case 3:
                            minY = -this.m_triggerRadius;
                            maxY = 0;
                            break;
                    }

                    return distanceX >= minX && distanceX <= maxX && distanceY >= minY && distanceY <= maxY ? housingSpace : 0;
                }
            }

            return distanceX * distanceX + distanceY * distanceY < (uint) (this.m_triggerRadius * this.m_triggerRadius) ? housingSpace : 0;
        }

        public void SetMaxUnitHousing(int value)
        {
            this.m_maxUnitHousing = value;
        }

        public void SetAirTrigger(bool value)
        {
            this.m_airTrigger = value;
        }

        public void SetGroundTrigger(bool value)
        {
            this.m_groundTrigger = value;
        }

        public bool IsTriggered()
        {
            return this.m_triggered;
        }

        public void SetTriggerToTrue()
        {
            this.m_triggered = true;
        }

        public static void CheckTriggers(LogicCharacter character)
        {
            if (!character.TriggersTraps())
            {
                return;
            }

            LogicArrayList<LogicComponent> components = character.GetLevel().GetComponentManager().GetComponents(LogicComponentType.TRIGGER);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicTriggerComponent triggerComponent = (LogicTriggerComponent) components[i];

                if (!triggerComponent.m_triggered)
                {
                    int housingSpace = triggerComponent.ObjectClose(character);

                    if (housingSpace >= 1 && housingSpace >= triggerComponent.m_minTriggerHousingLimit)
                    {
                        triggerComponent.m_triggered = true;
                    }
                }
            }
        }
    }
}
