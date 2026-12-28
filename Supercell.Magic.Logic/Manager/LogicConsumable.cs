namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicConsumable: a helper that works for a time, for some battles or for some troops.</summary>
    public class LogicConsumable
    {
        private const int DEACTIVATION_CRITERIA_TIME = 2;
        private const int DEACTIVATION_CRITERIA_BATTLES = 4;
        private const int DEACTIVATION_CRITERIA_INSTANT_TRAINING = 8;
        private const int DEACTIVATION_CRITERIA_CC_REFILL = 16;

        private LogicConsumableData m_data;
        private bool m_isActive;
        private LogicTimer m_timer;
        private int m_maxBattles;
        private int m_battleCount;
        private int m_totalTimeSeconds;
        private int m_deactivationCriteria;
        private int m_totalInstantTrainingHouseSpace;
        private int m_usedInstantTrainingHouseSpace;
        private int m_totalFreeCCRefillHouseSpace;
        private int m_usedFreeCCRefillHouseSpace;
        private int m_maxInstantTraining;
        private int m_usedInstantTraining;

        public LogicConsumable()
        {
        }

        public LogicConsumable(LogicConsumableData data, LogicLevel level)
        {
            this.m_data = data;
            this.UpdateDeactivationCriteria(level);
        }

        /// <summary>Adds the limits of one more consumable of the same kind.</summary>
        public void UpdateDeactivationCriteria(LogicLevel level)
        {
            if (this.m_data.GetBattleUsages() >= 1)
            {
                this.m_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_BATTLES;
                this.m_maxBattles += this.m_data.GetBattleUsages();
            }

            if (this.m_data.GetDurationSeconds() >= 1)
            {
                this.m_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_TIME;
                this.m_totalTimeSeconds += this.m_data.GetDurationSeconds();

                if (this.m_timer != null)
                {
                    int remainingSeconds = this.m_timer.GetRemainingSeconds(level.GetLogicTime());
                    this.m_timer.StartTimer(this.m_data.GetDurationSeconds() + remainingSeconds, level.GetLogicTime(), false, -1);
                }
            }

            if (this.m_data.IsInstantTraining() && this.m_data.GetInstantUsages() >= 1)
            {
                this.m_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_INSTANT_TRAINING;
                this.m_maxInstantTraining += this.m_data.GetInstantUsages();
            }

            if (this.m_data.IsRefillClanCastle() && this.m_data.GetInstantUsages() >= 1)
            {
                this.m_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_CC_REFILL;
                this.m_totalFreeCCRefillHouseSpace += this.m_data.GetInstantUsages();
            }
        }

        public void Load(LogicJSONObject jsonObject, LogicLevel level)
        {
            this.m_data = (LogicConsumableData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_pData", 0), LogicDataType.CONSUMABLE);
            this.m_totalTimeSeconds = LogicJSONHelper.GetInt(jsonObject, "m_totalTimeSeconds", 0);
            this.m_isActive = LogicJSONHelper.GetBool(jsonObject, "m_isActive");

            int remainingSeconds = LogicMath.Min(LogicJSONHelper.GetInt(jsonObject, "JSON_KEY_M_TIMER_3", 0), this.m_totalTimeSeconds);

            if (remainingSeconds > 0)
            {
                this.m_timer = new LogicTimer();
                this.m_timer.StartTimer(remainingSeconds, level.GetLogicTime(), false, -1);
            }

            this.m_maxBattles = LogicJSONHelper.GetInt(jsonObject, "m_maxBattles", 0);
            this.m_battleCount = LogicJSONHelper.GetInt(jsonObject, "m_battleCount", 0);
            this.m_deactivationCriteria = LogicJSONHelper.GetInt(jsonObject, "m_deactivationCriteria", 0);
            this.m_totalInstantTrainingHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_totalInstantTrainingHouseSpace", 0);
            this.m_usedInstantTrainingHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_usedInstantTrainingHouseSpace", 0);
            this.m_totalFreeCCRefillHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_totalFreeCCRefillHouseSpace", 0);
            this.m_usedFreeCCRefillHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_usedFreeCCRefillHouseSpace", 0);
            this.m_maxInstantTraining = LogicJSONHelper.GetInt(jsonObject, "m_maxInstantTraining", 0);
            this.m_usedInstantTraining = LogicJSONHelper.GetInt(jsonObject, "m_usedInstantTraining", 0);
        }

        public LogicJSONObject Save(LogicLevel level)
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_data != null)
            {
                jsonObject.Put("m_pData", new LogicJSONNumber(this.m_data.GetGlobalID()));
            }

            jsonObject.Put("m_isActive", new LogicJSONBoolean(this.m_isActive));

            if (this.m_timer != null)
            {
                jsonObject.Put("JSON_KEY_M_TIMER_3", new LogicJSONNumber(this.m_timer.GetRemainingSeconds(level.GetLogicTime())));
            }

            jsonObject.Put("m_maxBattles", new LogicJSONNumber(this.m_maxBattles));
            jsonObject.Put("m_battleCount", new LogicJSONNumber(this.m_battleCount));
            jsonObject.Put("m_totalTimeSeconds", new LogicJSONNumber(this.m_totalTimeSeconds));
            jsonObject.Put("m_deactivationCriteria", new LogicJSONNumber(this.m_deactivationCriteria));
            jsonObject.Put("m_totalInstantTrainingHouseSpace", new LogicJSONNumber(this.m_totalInstantTrainingHouseSpace));
            jsonObject.Put("m_usedInstantTrainingHouseSpace", new LogicJSONNumber(this.m_usedInstantTrainingHouseSpace));
            jsonObject.Put("m_totalFreeCCRefillHouseSpace", new LogicJSONNumber(this.m_totalFreeCCRefillHouseSpace));
            jsonObject.Put("m_usedFreeCCRefillHouseSpace", new LogicJSONNumber(this.m_usedFreeCCRefillHouseSpace));
            jsonObject.Put("m_maxInstantTraining", new LogicJSONNumber(this.m_maxInstantTraining));
            jsonObject.Put("m_usedInstantTraining", new LogicJSONNumber(this.m_usedInstantTraining));

            return jsonObject;
        }

        public bool IsActive()
        {
            return this.m_isActive;
        }

        /// <summary>Starts a new consumable, and stops one that reached any of its limits.</summary>
        public void Tick(LogicLevel level)
        {
            if (!this.m_isActive)
            {
                this.Activate(level);
            }

            bool deactivate = false;

            if (this.HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_TIME))
            {
                deactivate = this.m_timer != null ? this.m_timer.GetRemainingSeconds(level.GetLogicTime()) == 0 : this.m_totalTimeSeconds > 0;
            }

            if (this.HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_BATTLES))
            {
                deactivate |= this.m_battleCount >= this.m_maxBattles;
            }

            if (this.HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_INSTANT_TRAINING))
            {
                deactivate |= this.m_usedInstantTraining >= this.m_maxInstantTraining;
            }

            if (this.HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_CC_REFILL))
            {
                deactivate |= this.m_usedFreeCCRefillHouseSpace >= this.m_totalFreeCCRefillHouseSpace;
            }

            if (deactivate)
            {
                this.Deactivate(level);
            }
        }

        public void FastForwardTime(int secs, LogicLevel level)
        {
            if (this.m_timer != null)
            {
                int remainingSeconds = this.m_timer.GetRemainingSeconds(level.GetLogicTime());
                this.m_timer.StartTimer(LogicMath.Max(0, remainingSeconds - secs), level.GetLogicTime(), false, -1);
            }
        }

        public LogicConsumableData GetData()
        {
            return this.m_data;
        }

        public int GetBattlesRemaining()
        {
            return this.m_maxBattles - this.m_battleCount;
        }

        public int GetTimeRemaining(LogicLevel level)
        {
            return this.m_timer != null ? this.m_timer.GetRemainingSeconds(level.GetLogicTime()) : 0;
        }

        public int GetTimeRemainingMS(LogicLevel level)
        {
            return this.m_timer != null ? this.m_timer.GetRemainingMS(level.GetLogicTime()) : 0;
        }

        public int GetCCRefillRemaining()
        {
            return this.m_totalFreeCCRefillHouseSpace - this.m_usedFreeCCRefillHouseSpace;
        }

        public void IncreaseBattleCount()
        {
            this.m_battleCount += 1;
        }

        public void IncreaseHouseSpaceTrained(int count)
        {
            this.m_usedInstantTrainingHouseSpace += count;
        }

        public void IncreaseMaxHouseSpace(int count)
        {
            this.m_totalInstantTrainingHouseSpace += count;
        }

        public void IncreaseUsedInstantTraining(int count)
        {
            this.m_usedInstantTraining += count;
        }

        public void IncreaseCCRefilled(int count)
        {
            this.m_usedFreeCCRefillHouseSpace += count;
        }

        public void Deactivate(LogicLevel level)
        {
            this.m_isActive = false;
            this.SetActivationData(level, false);
        }

        /// <summary>The avatar does not save what the consumables raise to the highest level, so a loaded home sets it again.</summary>
        public void UpdateActivationData(LogicLevel level)
        {
            if (this.m_isActive)
            {
                this.SetActivationData(level, true);
            }
        }

        private void SetActivationData(LogicLevel level, bool active)
        {
            LogicAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_data.IsBoostTroopLevel())
                playerAvatar.SetConsumableMaxOutTroops(active);
            if (this.m_data.IsBoostSpellLevel())
                playerAvatar.SetConsumableMaxOutSpells(active);
            if (this.m_data.IsBoostHeroLevel())
                playerAvatar.SetConsumableMaxOutHeroes(active);
            if (this.m_data.IsBoostPetLevel())
                playerAvatar.SetConsumableMaxOutPets(active);
            if (this.m_data.IsBoostEquipmentLevel())
                playerAvatar.SetConsumableMaxOutEquipment(active);
        }

        private void Activate(LogicLevel level)
        {
            this.m_isActive = true;

            if (this.m_totalTimeSeconds > 0)
            {
                this.m_timer = new LogicTimer();
                this.m_timer.StartTimer(this.m_totalTimeSeconds, level.GetLogicTime(), false, -1);
            }

            this.SetActivationData(level, true);
        }

        private bool HasDeactivationCriteria(int criteria)
        {
            return (this.m_deactivationCriteria & criteria) != 0;
        }
    }
}
