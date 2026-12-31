namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Util;

    // One attack that jumps from target to target.
    public class LogicChainedAttack
    {
        private readonly LogicArrayList<LogicGameObject> m_targets = new LogicArrayList<LogicGameObject>();
        private readonly LogicArrayList<int> m_value16 = new LogicArrayList<int>();
        private readonly LogicArrayList<int> m_value32 = new LogicArrayList<int>();

        private int m_depth;
        private int m_factor;
        private int m_targetIndex;
        private int m_distance;
        private int m_initialDamage;
        private int m_damage;
        private int m_damageReductionPercent;
        private int m_delay;
        private int m_timer;
        private int m_stunTime;
        private int m_frostTime;
        private int m_frostPercent;
        private int m_damageMultiplierPercent;
        private bool m_keepOriginalDamage;
        private bool m_frostOrStun;
        private LogicData m_damageMultiplierTarget;

        public LogicArrayList<LogicGameObject> GetTargets()
        {
            return this.m_targets;
        }

        public int GetSquadHitCount(int group)
        {
            int idx = this.m_value16.IndexOf(group);

            return idx != -1 ? this.m_value32[idx] : 0;
        }

        public void AddSquadHit(int group)
        {
            int idx = this.m_value16.IndexOf(group);

            if (idx != -1)
            {
                this.m_value32[idx] += 1;
            }
            else
            {
                this.m_value16.Add(group);
                this.m_value32.Add(1);
            }
        }

        public void Clear()
        {
            this.m_targets.Clear();
            this.m_value16.Clear();
            this.m_value32.Clear();
        }

        public bool IsActive()
        {
            return this.m_targets.Size() != 0;
        }

        // Returns false when no damage is left.
        public bool ReduceDamage()
        {
            this.m_damage = (100 - this.m_damageReductionPercent) * this.m_damage / 100;

            return this.m_damage > 0 ? this.m_initialDamage >= 0 : this.m_initialDamage <= 0;
        }

        public int GetDepth()
        {
            return this.m_depth;
        }

        public void SetDepth(int value)
        {
            this.m_depth = value;
        }

        public int GetFactor()
        {
            return this.m_factor;
        }

        public void SetFactor(int value)
        {
            this.m_factor = value;
        }

        public int GetTargetIndex()
        {
            return this.m_targetIndex;
        }

        public void SetTargetIndex(int value)
        {
            this.m_targetIndex = value;
        }

        public int GetDistance()
        {
            return this.m_distance;
        }

        public void SetDistance(int value)
        {
            this.m_distance = value;
        }

        public int GetInitialDamage()
        {
            return this.m_initialDamage;
        }

        public void SetInitialDamage(int value)
        {
            this.m_initialDamage = value;
        }

        public int GetDamage()
        {
            return this.m_damage;
        }

        public void SetDamage(int value)
        {
            this.m_damage = value;
        }

        public int GetDamageReductionPercent()
        {
            return this.m_damageReductionPercent;
        }

        public void SetDamageReductionPercent(int value)
        {
            this.m_damageReductionPercent = value;
        }

        public int GetDelay()
        {
            return this.m_delay;
        }

        public void SetDelay(int value)
        {
            this.m_delay = value;
        }

        public int GetTimer()
        {
            return this.m_timer;
        }

        public void SetTimer(int value)
        {
            this.m_timer = value;
        }

        public int GetStunTime()
        {
            return this.m_stunTime;
        }

        public void SetStunTime(int value)
        {
            this.m_stunTime = value;
        }

        public int GetFrostTime()
        {
            return this.m_frostTime;
        }

        public void SetFrostTime(int value)
        {
            this.m_frostTime = value;
        }

        public int GetFrostPercent()
        {
            return this.m_frostPercent;
        }

        public void SetFrostPercent(int value)
        {
            this.m_frostPercent = value;
        }

        public int GetDamageMultiplierPercent()
        {
            return this.m_damageMultiplierPercent;
        }

        public void SetDamageMultiplierPercent(int value)
        {
            this.m_damageMultiplierPercent = value;
        }

        public bool IsKeepOriginalDamage()
        {
            return this.m_keepOriginalDamage;
        }

        public void SetKeepOriginalDamage(bool value)
        {
            this.m_keepOriginalDamage = value;
        }

        public bool IsFrostOrStun()
        {
            return this.m_frostOrStun;
        }

        public void SetFrostOrStun(bool value)
        {
            this.m_frostOrStun = value;
        }

        public LogicData GetDamageMultiplierTarget()
        {
            return this.m_damageMultiplierTarget;
        }

        public void SetDamageMultiplierTarget(LogicData value)
        {
            this.m_damageMultiplierTarget = value;
        }
    }
}
