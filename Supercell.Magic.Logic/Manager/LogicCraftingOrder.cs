namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    internal sealed class LogicCraftingOrder
    {
        private readonly int m_type;
        private readonly int m_r1;
        private readonly int m_a1;
        private readonly int m_r2;
        private readonly int m_a2;
        private readonly int m_r3;
        private readonly int m_a3;
        private readonly int m_rew;
        private int m_state;
        private readonly int m_slot;
        private readonly bool m_prem;
        private readonly int m_seq;
        private int m_stk;

        internal LogicCraftingOrder(int type, int[] resources, int[] amounts, int reward, int slot, bool premium, int sequence)
        {
            this.m_type = type;
            this.m_r1 = resources[0];
            this.m_r2 = resources[1];
            this.m_r3 = resources[2];
            this.m_a1 = amounts[0];
            this.m_a2 = amounts[1];
            this.m_a3 = amounts[2];
            this.m_rew = reward;
            this.m_slot = slot;
            this.m_prem = premium;
            this.m_seq = sequence;
        }

        internal LogicCraftingOrder(LogicJSONObject row)
        {
            this.m_type = LogicJSONHelper.GetInt(row, "type", 0);
            this.m_r1 = LogicJSONHelper.GetInt(row, "r1", 0);
            this.m_a1 = LogicJSONHelper.GetInt(row, "a1", 0);
            this.m_r2 = LogicJSONHelper.GetInt(row, "r2", 0);
            this.m_a2 = LogicJSONHelper.GetInt(row, "a2", 0);
            this.m_r3 = LogicJSONHelper.GetInt(row, "r3", 0);
            this.m_a3 = LogicJSONHelper.GetInt(row, "a3", 0);
            this.m_rew = LogicJSONHelper.GetInt(row, "rew", 0);
            this.m_state = LogicJSONHelper.GetInt(row, "state", 0);
            this.m_slot = LogicJSONHelper.GetInt(row, "slot", 0);
            this.m_prem = LogicJSONHelper.GetBool(row, "prem");
            this.m_seq = LogicJSONHelper.GetInt(row, "seq", 0);
            this.m_stk = LogicJSONHelper.GetInt(row, "stk", 0);
        }

        internal LogicJSONObject Save()
        {
            var row = new LogicJSONObject();
            row.Put("type", new LogicJSONNumber(this.m_type));
            row.Put("r1", new LogicJSONNumber(this.m_r1));
            row.Put("a1", new LogicJSONNumber(this.m_a1));
            if (this.m_r2 != 0)
            {
                row.Put("r2", new LogicJSONNumber(this.m_r2));
                row.Put("a2", new LogicJSONNumber(this.m_a2));
            }
            if (this.m_r3 != 0)
            {
                row.Put("r3", new LogicJSONNumber(this.m_r3));
                row.Put("a3", new LogicJSONNumber(this.m_a3));
            }
            row.Put("rew", new LogicJSONNumber(this.m_rew));
            row.Put("state", new LogicJSONNumber(this.m_state));
            row.Put("slot", new LogicJSONNumber(this.m_slot));
            if (this.m_prem)
                row.Put("prem", new LogicJSONBoolean(this.m_prem));
            row.Put("seq", new LogicJSONNumber(this.m_seq));
            if (this.m_stk > 0)
                row.Put("stk", new LogicJSONNumber(this.m_stk));
            return row;
        }

        internal int GetOrderType() => this.m_type;
        internal int GetSlot() => this.m_slot;
        internal int GetState() => this.m_state;
        internal int GetStack() => this.m_stk;
        internal bool IsPremium() => this.m_prem;
        internal int GetReward() => this.m_rew;
        internal void SetState(int state) => this.m_state = state;
        internal void SetStack(int stack) => this.m_stk = stack;
        internal int GetResource(int i) => i == 0 ? this.m_r1 : i == 1 ? this.m_r2 : this.m_r3;
        internal int GetAmount(int i) => i == 0 ? this.m_a1 : i == 1 ? this.m_a2 : this.m_a3;

        internal void StackOrder(int limit) => this.m_stk = System.Math.Min(this.m_stk + 1, limit);
    }
}
