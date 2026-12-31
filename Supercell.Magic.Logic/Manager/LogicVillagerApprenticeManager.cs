namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicVillagerApprenticeManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicVillagerApprentice> m_apprentices = new LogicArrayList<LogicVillagerApprentice>();

        private LogicTimer m_cooldownTimer;

        public LogicVillagerApprenticeManager(LogicLevel level)
        {
            this.m_level = level;

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.VILLAGER_APPRENTICE);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicVillagerApprenticeData data = (LogicVillagerApprenticeData) table.GetItemAt(i);

                switch (data.GetApprenticeType())
                {
                    case LogicVillagerApprenticeData.TYPE_BUILDER:
                        this.m_apprentices.Add(new LogicBuilderApprentice(data));
                        break;
                    case LogicVillagerApprenticeData.TYPE_RESEARCHER:
                        this.m_apprentices.Add(new LogicResearcherApprentice(data));
                        break;
                    case LogicVillagerApprenticeData.TYPE_ALCHEMIST:
                        this.m_apprentices.Add(new LogicAlchemistApprentice(data));
                        break;
                    case LogicVillagerApprenticeData.TYPE_PROSPECTOR:
                        this.m_apprentices.Add(new LogicProspectorApprentice(data));
                        break;
                }
            }
        }

        internal void ClearAllJobs()
        {
            for (int i = 0; i < this.m_apprentices.Size(); i++)
            {
                switch (this.m_apprentices[i])
                {
                    case LogicBuilderApprentice builder:
                        builder.RemoveJob(this.m_level, false);
                        break;
                    case LogicResearcherApprentice researcher:
                        researcher.RemoveJob(this.m_level, false);
                        break;
                    case LogicAlchemistApprentice alchemist:
                        alchemist.FinishJob(this.m_level);
                        break;
                }
            }
        }

        internal void ResetApprentices()
        {
            for (int i = 0; i < this.m_apprentices.Size(); i++)
            {
                this.m_apprentices[i].SetState(LogicVillagerApprentice.STATE_LOCKED);
                this.m_apprentices[i].SetLevel(-1);
            }
        }

        public void Load(LogicJSONObject root)
        {
            LogicJSONObject jsonObject = root.GetJSONObject("villagerapprentice");

            if (jsonObject == null)
            {
                return;
            }

            bool builderSeen = LogicJSONHelper.GetBool(jsonObject, "seen");

            for (int i = 0; i < this.m_apprentices.Size(); i++)
            {
                LogicJSONObject apprenticeObject = jsonObject.GetJSONObject("apprentice" + i);

                if (apprenticeObject != null)
                {
                    this.m_apprentices[i].Load(apprenticeObject, this.m_level);
                }

                if (builderSeen && this.m_apprentices[i].GetData().GetApprenticeType() == LogicVillagerApprenticeData.TYPE_BUILDER)
                {
                    this.m_apprentices[i].SetSeen(true);
                }
            }

            this.m_cooldownTimer = LogicTimer.Load(jsonObject, this.m_level.GetLogicTime(), "timer", "timer_end", "timer_ff");
        }

        public void LoadingFinished()
        {
            this.m_cooldownTimer?.Clamp(this.m_level, LogicDataTables.GetGlobals().GetVillagersCooldownTime(), false);

            for (int i = 0; i < this.m_apprentices.Size(); i++)
            {
                this.m_apprentices[i].LoadingFinished(this.m_level);
            }
        }

        public void Save(LogicJSONObject root)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            for (int i = 0; i < this.m_apprentices.Size(); i++)
            {
                LogicJSONObject apprenticeObject = new LogicJSONObject();
                this.m_apprentices[i].Save(apprenticeObject, this.m_level);
                jsonObject.Put("apprentice" + i, apprenticeObject);
            }

            if (this.m_cooldownTimer != null)
            {
                this.m_cooldownTimer.Save(jsonObject, this.m_level.GetLogicTime(), "timer", "timer_end", "timer_ff");
            }

            root.Put("villagerapprentice", jsonObject);
        }

        public LogicVillagerApprentice GetApprentice(int type)
        {
            for (int i = 0; i < this.m_apprentices.Size(); i++)
            {
                if (this.m_apprentices[i].GetData().GetApprenticeType() == type)
                {
                    return this.m_apprentices[i];
                }
            }

            return null;
        }

        public bool IsOnCooldown()
        {
            return this.m_cooldownTimer != null && this.m_cooldownTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) > 0;
        }

        public void StartCooldown(int secs)
        {
            if (this.m_cooldownTimer == null)
            {
                this.m_cooldownTimer = new LogicTimer();
            }

            if (this.m_cooldownTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) == 0)
            {
                this.m_cooldownTimer.StartTimer(secs, this.m_level.GetLogicTime(), false, -1);
            }
        }

        public int GetCooldownRemaining()
        {
            return this.m_cooldownTimer != null ? this.m_cooldownTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) : 0;
        }

        public bool GetHasSeenVillagerApprentice(int type)
        {
            LogicVillagerApprentice apprentice = this.GetApprentice(type);
            return apprentice != null && (apprentice.IsSeen() || apprentice.GetLevel() >= 0);
        }

        public void SetHasSeenVillagerApprentice(int type, bool seen)
        {
            this.GetApprentice(type)?.SetSeen(seen);
        }

        public void Tick()
        {
            bool resting = this.IsOnCooldown();

            if (!resting)
            {
                this.m_cooldownTimer = null;
            }

            for (int i = 0; i < this.m_apprentices.Size(); i++)
            {
                LogicVillagerApprentice apprentice = this.m_apprentices[i];

                if (!resting && apprentice.GetState() == LogicVillagerApprentice.STATE_COOLDOWN)
                {
                    apprentice.SetState(LogicVillagerApprentice.STATE_READY);
                    apprentice.ProcessRecurrence(this.m_level);
                }

                apprentice.Tick(this.m_level);
            }
        }

        public void FastForwardTime(int secs)
        {
            for (int i = 0; i < 20 && secs >= 1; i++)
            {
                int cooldownSecs = 0;
                int jobSecs = 0;
                bool cooldownEnded = false;

                if (this.m_cooldownTimer != null)
                {
                    int remainingSeconds = this.GetCooldownRemaining();

                    cooldownSecs = LogicMath.Min(remainingSeconds, secs);
                    this.m_cooldownTimer.StartTimer(LogicMath.Max(0, remainingSeconds - secs), this.m_level.GetLogicTime(), false, -1);
                    secs -= cooldownSecs;

                    if (!this.IsOnCooldown())
                    {
                        this.m_cooldownTimer = null;
                        cooldownEnded = true;
                    }
                }

                for (int j = 0; j < this.m_apprentices.Size(); j++)
                {
                    LogicVillagerApprentice apprentice = this.m_apprentices[j];
                    bool rested = false;

                    if (cooldownSecs >= 1)
                    {
                        apprentice.FastForwardTime(cooldownSecs, this.m_level);
                    }

                    if (cooldownEnded && (apprentice.GetState() == LogicVillagerApprentice.STATE_COOLDOWN || apprentice.GetState() == LogicVillagerApprentice.STATE_READY))
                    {
                        apprentice.SetState(LogicVillagerApprentice.STATE_READY);
                        apprentice.ProcessRecurrence(this.m_level);
                        rested = true;
                    }

                    int remainingSeconds = LogicMath.Min(apprentice.GetJobTimeRemaining(this.m_level), secs);

                    if (remainingSeconds >= 1)
                    {
                        if (rested && apprentice.IsRecurrentUsage())
                        {
                            apprentice.ProcessRecurrenceFastForward(this.m_level, remainingSeconds);
                        }

                        apprentice.FastForwardTime(remainingSeconds, this.m_level);
                        jobSecs = LogicMath.Max(jobSecs, remainingSeconds);
                    }
                }

                secs -= jobSecs;

                if (jobSecs == 0 && cooldownSecs == 0)
                {
                    return;
                }
            }
        }
    }
}
