namespace Supercell.Magic.Logic.Battle
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Util;

    // The first action saves the clock. The last restores it.
    public sealed class LogicBattleActionManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<int> m_types = new();
        private readonly LogicArrayList<int> m_ticks = new();
        private readonly LogicArrayList<int> m_ids = new();
        private readonly LogicArrayList<int> m_durations = new();
        private readonly LogicArrayList<LogicBattleActionListener> m_listeners = new();
        private int m_nextId;
        private int m_battleSpeedMultiplier = 1;
        private int m_savedLastBattleSpeedChangeTick = -1;
        private int m_savedFirstBattleSpeedChangeTick = -1;
        private int m_actionStartTick = -1;

        public LogicBattleActionManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public int GetActionType() => this.m_types.Size() == 0 ? -1 : this.m_types[0];
        public int GetActionId() => this.m_ids.Size() == 0 ? -1 : this.m_ids[0];
        public int GetActionDuration() => this.m_durations.Size() == 0 ? 0 : this.m_durations[0];
        public bool HasPendingAction() => this.m_types.Size() > 0;
        public int GetNextActionId() => this.m_nextId++;

        public void AddAction(int type, int duration, LogicBattleActionListener listener)
        {
            int tick = this.m_level.GetLogicTime().GetTick();
            this.m_types.Add(type);
            this.m_ticks.Add(tick);
            this.m_ids.Add(this.GetNextActionId());
            this.m_durations.Add(duration);
            this.m_listeners.Add(listener);
            if (this.m_types.Size() == 1)
            {
                this.m_battleSpeedMultiplier = this.m_level.GetBattleSpeedMultiplier();
                this.m_savedLastBattleSpeedChangeTick = this.m_level.m_lastBattleSpeedChangeTick;
                this.m_savedFirstBattleSpeedChangeTick = this.m_level.m_firstBattleSpeedChangeTick;
                this.m_level.SetBattleSpeedWhilePaused(0);
                this.m_actionStartTick = tick;
                listener?.OnBattleActionStarted(type, this.m_ids[0]);
            }
        }

        // Remove first. The listener can queue another action.
        public void Respond(int data, int source)
        {
            if (!this.HasPendingAction())
                return;
            int type = this.m_types[0];
            int id = this.m_ids[0];
            LogicBattleActionListener listener = this.m_listeners[0];
            this.RemoveAction();
            listener?.OnBattleActionResponse(type, id, data, source);
            if (this.HasPendingAction())
            {
                this.m_actionStartTick = this.m_level.GetLogicTime().GetTick();
                this.m_listeners[0]?.OnBattleActionStarted(this.m_types[0], this.m_ids[0]);
            }
        }

        private void RemoveAction()
        {
            this.m_types.Remove(0);
            this.m_ticks.Remove(0);
            this.m_ids.Remove(0);
            this.m_durations.Remove(0);
            this.m_listeners.Remove(0);
            if (!this.HasPendingAction())
            {
                this.m_actionStartTick = -1;
                this.m_level.SetBattleSpeedWhilePaused(this.m_battleSpeedMultiplier);
                this.m_level.m_lastBattleSpeedChangeTick = this.m_savedLastBattleSpeedChangeTick;
                this.m_level.m_firstBattleSpeedChangeTick = this.m_savedFirstBattleSpeedChangeTick;
            }
        }
    }
}
