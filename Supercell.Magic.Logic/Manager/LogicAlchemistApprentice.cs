namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicAlchemistApprentice: the apprentice who turns one resource into others.</summary>
    public class LogicAlchemistApprentice : LogicVillagerApprentice
    {
        private LogicResourceData m_source;
        private LogicResourceData m_target;
        private int m_amountSelected = 50;

        public LogicAlchemistApprentice(LogicVillagerApprenticeData data) : base(data)
        {
            this.m_source = data.GetSourceResources()[0];
        }

        public override void Load(LogicJSONObject jsonObject, LogicLevel level)
        {
            base.Load(jsonObject, level);

            // The home keeps only what the alchemist takes, under the name of the target.
            this.m_source = (LogicResourceData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "targetId", -1), LogicDataType.RESOURCE) ?? this.m_data.GetSourceResources()[0];
            this.m_amountSelected = LogicJSONHelper.GetInt(jsonObject, "amountSelected", 0);
        }

        public override void Save(LogicJSONObject jsonObject, LogicLevel level)
        {
            base.Save(jsonObject, level);

            jsonObject.Put("targetId", new LogicJSONNumber(this.m_source.GetGlobalID()));
            jsonObject.Put("amountSelected", new LogicJSONNumber(this.m_amountSelected));
        }

        public LogicResourceData GetSourceResource()
        {
            return this.m_source;
        }

        public void SetSourceResource(LogicResourceData data)
        {
            this.m_source = data;
        }

        public LogicResourceData GetTargetResource()
        {
            return this.m_target;
        }

        public void SetTargetResource(LogicResourceData data)
        {
            this.m_target = data;
        }

        /// <summary>How many percent of the largest trade the player wants.</summary>
        public int GetAmountSelected()
        {
            return this.m_amountSelected;
        }

        public void SetAmountSelected(int amount)
        {
            this.m_amountSelected = amount;
        }

        public void StartJob(int secs, LogicLevel level)
        {
            this.StartJobTimer(secs, level);
            this.m_state = LogicVillagerApprentice.STATE_WORKING;
        }

        public void FinishJob(LogicLevel level)
        {
            this.m_jobTimer = null;

            if (this.m_state == LogicVillagerApprentice.STATE_WORKING)
            {
                this.m_state = level.GetVillagerApprenticeManager().IsOnCooldown() ? LogicVillagerApprentice.STATE_COOLDOWN : LogicVillagerApprentice.STATE_READY;
            }
        }

        public override void Tick(LogicLevel level)
        {
            if (this.m_jobTimer != null && this.GetJobTimeRemaining(level) <= 0)
            {
                this.FinishJob(level);
            }
        }

        public override void FastForwardTime(int secs, LogicLevel level)
        {
            if (this.m_jobTimer != null)
            {
                int remainingSeconds = this.GetJobTimeRemaining(level);

                this.StartJobTimer(LogicMath.Max(0, remainingSeconds - secs), level);

                if (remainingSeconds >= 1 && remainingSeconds <= secs)
                {
                    this.FinishJob(level);
                }
            }
        }
    }
}
