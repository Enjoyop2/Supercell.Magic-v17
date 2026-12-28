namespace Supercell.Magic.Logic
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Titan.Math;

    public class LogicTargetList
    {
        private readonly int m_charVersusCharRandomDistance;
        private readonly int m_targetListSize;

        private int m_value20;

        private LogicGameObject[] m_targets;
        private int[] m_targetCosts;

        public LogicTargetList()
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_charVersusCharRandomDistance = globals.GetCharVersusCharRandomDistanceLimit();
            this.m_targetListSize = globals.GetExtraTargetPathCostPenalty() <= 0 ? globals.GetTargetListSize() : globals.GetMaxTargetListSize();

            this.m_targets = new LogicGameObject[this.m_targetListSize];
            this.m_targetCosts = new int[this.m_targetListSize];

            this.Clear();
        }

        public void Destruct()
        {
            this.m_targets = null;
            this.m_targetCosts = null;
        }

        /// <summary>The number of candidates in the list.</summary>
        public int GetValue20()
        {
            return this.m_value20;
        }

        public void Clear()
        {
            for (int i = 0; i < this.m_targetListSize; i++)
            {
                this.m_targets[i] = null;
                this.m_targetCosts[i] = 0x7FFFFFFF;
            }

            this.m_value20 = 0;
        }

        public LogicGameObject EvaluateTargets(LogicCombatComponent combatComponent)
        {
            LogicGameObject parent = combatComponent.GetParent();

            if (this.m_value20 >= 2 && combatComponent.GetAttackerItemData().GetRandomizeTarget())
            {
                bool hasTargetInRange = false;
                int firstX = 0;
                int firstY = 0;
                int count = 0;

                for (; count < this.m_value20; count++)
                {
                    LogicGameObject target = this.m_targets[count];

                    if (target == null)
                    {
                        continue;
                    }

                    if (!combatComponent.IsInRange(target, 100))
                    {
                        break;
                    }

                    if (!hasTargetInRange)
                    {
                        hasTargetInRange = true;
                        firstX = target.GetMidX();
                        firstY = target.GetMidY();
                    }
                    else
                    {
                        int distanceX = firstX - target.GetMidX();
                        int distanceY = firstY - target.GetMidY();

                        if (distanceX * distanceX + distanceY * distanceY >= this.m_charVersusCharRandomDistance * this.m_charVersusCharRandomDistance)
                        {
                            break;
                        }
                    }
                }

                if (hasTargetInRange)
                {
                    LogicGameObject target = this.m_targets[parent.GetGlobalID() % count];

                    if (target != null)
                    {
                        return target;
                    }
                }
            }

            LogicMovementComponent movementComponent = parent.GetMovementComponent();

            if (movementComponent == null || this.m_value20 == 1 || movementComponent.IsFlying() || movementComponent.GetMovementSystem().GetValue136() <= 0)
            {
                return this.m_targets[0];
            }

            LogicGlobals globals = LogicDataTables.GetGlobals();
            LogicGameObject closestTarget = null;

            int targetListSize = globals.GetTargetListSize();
            bool onlyMovingTargets = true;
            int minCost = 0x7FFFFFFF;
            int maxCost = 0;

            if (targetListSize == globals.GetMaxTargetListSize() && globals.GetExtraTargetPathCostPenalty() <= 0)
            {
                int count = 0;

                for (int i = 0; i < this.m_value20; i++)
                {
                    LogicGameObject target = this.m_targets[i];

                    if (target != null)
                    {
                        if (combatComponent.IsInRange(target, 100))
                        {
                            return target;
                        }

                        int cost = movementComponent.EvaluateTargetCost(target);

                        count += 1;
                        onlyMovingTargets &= target.GetMovementComponent() != null;
                        maxCost = LogicMath.Max(cost, maxCost);

                        if (cost < minCost)
                        {
                            closestTarget = target;
                            minCost = cost;
                        }
                    }
                }

                if (count > 1 && onlyMovingTargets && minCost != 0x7FFFFFFF && maxCost - minCost < this.m_charVersusCharRandomDistance)
                {
                    return this.m_targets[parent.GetGlobalID() % count];
                }

                return closestTarget;
            }

            for (int i = 0; i < this.m_value20; i++)
            {
                LogicGameObject target = this.m_targets[i];

                if (target == null)
                {
                    continue;
                }

                if (combatComponent.IsInRange(target, 100))
                {
                    return target;
                }

                int penalty = 0;

                if (minCost != 0x7FFFFFFF)
                {
                    int randomDistance = 0;

                    if (i >= targetListSize)
                    {
                        penalty = globals.GetExtraTargetPathCostPenalty() * (1 - targetListSize + i);

                        if (penalty >= minCost)
                        {
                            break;
                        }
                    }
                    else if (onlyMovingTargets && target.GetMovementComponent() != null)
                    {
                        randomDistance = this.m_charVersusCharRandomDistance;
                    }

                    int attackDistance = movementComponent.GetAttackDist(target);
                    long maxDistance = (long) minCost + penalty + randomDistance + attackDistance;

                    if (maxDistance * maxDistance < combatComponent.GetDistanceSquaredTo(target))
                    {
                        onlyMovingTargets &= i >= targetListSize;
                        continue;
                    }
                }

                int cost = movementComponent.EvaluateTargetCost(target) + penalty;

                if (cost < minCost)
                {
                    onlyMovingTargets &= i < targetListSize;
                    closestTarget = target;
                    minCost = cost;
                }

                if (i < targetListSize)
                {
                    if (target.GetMovementComponent() != null)
                    {
                        maxCost = LogicMath.Max(cost, maxCost);
                    }
                    else
                    {
                        onlyMovingTargets = false;
                    }
                }
            }

            if (onlyMovingTargets && minCost != 0x7FFFFFFF && maxCost != 0 && maxCost - minCost < this.m_charVersusCharRandomDistance)
            {
                return this.m_targets[parent.GetGlobalID() % LogicMath.Min(targetListSize, this.m_value20)];
            }

            return closestTarget;
        }

        public void AddCandidate(LogicGameObject target, int cost)
        {
            for (int i = 0; i < this.m_targetListSize; i++)
            {
                if (this.m_targetCosts[i] > cost)
                {
                    for (int j = this.m_targetListSize - 1; j > i; j--)
                    {
                        this.m_targets[j] = this.m_targets[j - 1];
                        this.m_targetCosts[j] = this.m_targetCosts[j - 1];
                    }

                    this.m_targets[i] = target;
                    this.m_targetCosts[i] = cost;

                    if (this.m_value20 < this.m_targetListSize)
                    {
                        this.m_value20 += 1;
                    }

                    return;
                }
            }
        }
    }
}
