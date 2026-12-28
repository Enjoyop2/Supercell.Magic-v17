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
        private int m_value28;

        private bool m_triggered;
        private bool m_airTrigger;
        private bool m_groundTrigger;
        private readonly bool m_value35; // invisible troops trigger it as well

        public LogicTriggerComponent(LogicGameObject gameObject, int triggerRadius, bool airTrigger, bool groundTrigger, bool value35, int minTriggerHousingLimit) :
            base(gameObject)
        {
            this.m_triggerRadius = triggerRadius;
            this.m_airTrigger = airTrigger;
            this.m_groundTrigger = groundTrigger;
            this.m_value35 = value35;
            this.m_minTriggerHousingLimit = minTriggerHousingLimit;
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.TRIGGER;
        }

        public override void Tick()
        {
            LogicLevel level = this.m_parent.GetLevel();

            if (this.m_triggered || !level.IsInCombatState() || level.GetGameMode().GetValue84() >= 0 || ((level.GetLogicTime().GetTick() / 4) & 7) != 0)
            {
                return;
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
                LogicMovementComponent movementComponent = character.GetMovementComponent();

                bool triggerDisabled = movementComponent != null && movementComponent.GetMovementSystem().IsPushed() && movementComponent.GetMovementSystem().IgnorePush();

                if (!character.GetCharacterData().GetTriggersTraps() || triggerDisabled)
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

        /// <returns>The housing space that the character counts for when it is close enough, else 0.</returns>
        public int ObjectClose(LogicCharacter character)
        {
            LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

            if (hitpointComponent != null && (hitpointComponent.GetTeam() == 1 || hitpointComponent.GetHitpoints() < 1))
            {
                return 0;
            }

            LogicCharacterData data = character.GetCharacterData();

            if (this.m_value28 >= 1 && (data.GetHousingSpace() > this.m_value28 || character.IsSiegeMachine()))
            {
                return 0;
            }

            LogicCombatComponent combatComponent = character.GetCombatComponent();

            if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
            {
                return 0;
            }

            if (character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
            {
                return 0;
            }

            if (character.IsFlying() ? !this.m_airTrigger : !this.m_groundTrigger)
            {
                return 0;
            }

            if (!this.m_value35 && character.IsInvisible())
            {
                return 0;
            }

            int distanceX = character.GetX() - this.m_parent.GetMidX();
            int distanceY = character.GetY() - this.m_parent.GetMidY();

            if (LogicMath.Abs(distanceX) > this.m_triggerRadius || LogicMath.Abs(distanceY) > this.m_triggerRadius)
            {
                return 0;
            }

            int housingSpace = character.IsSiegeMachine() && this.m_minTriggerHousingLimit > 0 ? this.m_minTriggerHousingLimit : data.GetHousingSpace();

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

        /// <summary>Troops that need more housing space than this do not trigger the trap, 0 for no limit.</summary>
        public void SetValue28(int value)
        {
            this.m_value28 = value;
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

        /// <summary>A character that has just come to the battlefield can stand on a trap already.</summary>
        public static void CheckTriggers(LogicCharacter character)
        {
            if (!character.GetCharacterData().GetTriggersTraps())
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
