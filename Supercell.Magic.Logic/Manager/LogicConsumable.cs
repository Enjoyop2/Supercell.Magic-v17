namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicConsumable
    {
        private const int DEACTIVATION_CRITERIA_TIME = 2;
        private const int DEACTIVATION_CRITERIA_BATTLES = 4;
        private const int DEACTIVATION_CRITERIA_INSTANT_TRAINING = 8;
        private const int DEACTIVATION_CRITERIA_CC_REFILL = 16;
        private const int DEACTIVATION_CRITERIA_DEFENSES = 32;
        private const int DEACTIVATION_CRITERIA_AUTO_FILL_CC = 64;
        private const int DEACTIVATION_CRITERIA_EXTRA_STAR_BONUSES = 128;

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
        private int m_maxDefenses;
        private int m_defenseCount;
        private int m_maxAutoFillCCBattles;
        private int m_usedAutoFillCCBattles;
        private int m_maxExtraStarBonuses;
        private int m_usedExtraStarBonuses;
        private bool m_autoFillCCPending;
        private readonly LogicArrayList<LogicDataSlot> m_autoFillCCUnits = new LogicArrayList<LogicDataSlot>();
        private readonly LogicArrayList<LogicDataSlot> m_autoFillCCUnitsAtActivation = new LogicArrayList<LogicDataSlot>();

        public LogicConsumable()
        {
        }

        public LogicConsumable(LogicConsumableData data, LogicLevel level)
        {
            this.m_data = data;
            this.UpdateDeactivationCriteria(level);
        }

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

            if (this.m_data.GetDefenseUsages() > 0)
            {
                this.m_deactivationCriteria |= DEACTIVATION_CRITERIA_DEFENSES;
                this.m_maxDefenses += this.m_data.GetDefenseUsages();
            }

            if (this.m_data.GetAutoFillCCBattles() > 0)
            {
                this.m_deactivationCriteria |= DEACTIVATION_CRITERIA_AUTO_FILL_CC;
                this.m_maxAutoFillCCBattles += this.m_data.GetAutoFillCCBattles();
            }

            if (this.m_data.GetExtraStarBonuses() > 0)
            {
                this.m_deactivationCriteria |= DEACTIVATION_CRITERIA_EXTRA_STAR_BONUSES;
                this.m_maxExtraStarBonuses += this.m_data.GetExtraStarBonuses();
            }
        }

        public void LimitTime(int seconds, LogicLevel level)
        {
            if (!this.HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_TIME))
            {
                return;
            }

            seconds = LogicMath.Max(seconds, 0);
            this.m_totalTimeSeconds = LogicMath.Min(this.m_totalTimeSeconds, seconds);

            if (this.m_timer != null && this.m_timer.GetRemainingSeconds(level.GetLogicTime()) > seconds)
            {
                this.m_timer.StartTimer(seconds, level.GetLogicTime(), false, -1);
            }
        }

        public void Load(LogicJSONObject jsonObject, LogicLevel level)
        {
            this.m_data = (LogicConsumableData) LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_pData", 0), LogicDataType.CONSUMABLE);
            this.m_totalTimeSeconds = LogicJSONHelper.GetInt(jsonObject, "m_totalTimeSeconds", 0);
            this.m_isActive = LogicJSONHelper.GetBool(jsonObject, "m_isActive");
            this.m_timer = LogicTimer.Load(jsonObject, level.GetLogicTime(), "JSON_KEY_M_TIMER_3", "JSON_KEY_M_TIMER_3_END", "JSON_KEY_M_TIMER_FF");
            this.m_maxBattles = LogicJSONHelper.GetInt(jsonObject, "m_maxBattles", 0);
            this.m_battleCount = LogicJSONHelper.GetInt(jsonObject, "m_battleCount", 0);
            this.m_deactivationCriteria = LogicJSONHelper.GetInt(jsonObject, "m_deactivationCriteria", 0);
            this.m_totalInstantTrainingHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_totalInstantTrainingHouseSpace", 0);
            this.m_usedInstantTrainingHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_usedInstantTrainingHouseSpace", 0);
            this.m_totalFreeCCRefillHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_totalFreeCCRefillHouseSpace", 0);
            this.m_usedFreeCCRefillHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_usedFreeCCRefillHouseSpace", 0);
            this.m_maxInstantTraining = LogicJSONHelper.GetInt(jsonObject, "m_maxInstantTraining", 0);
            this.m_usedInstantTraining = LogicJSONHelper.GetInt(jsonObject, "m_usedInstantTraining", 0);
            this.m_maxDefenses = LogicJSONHelper.GetInt(jsonObject, "m_maxDefenses", 0);
            this.m_defenseCount = LogicJSONHelper.GetInt(jsonObject, "m_defenseCount", 0);
            this.m_maxAutoFillCCBattles = LogicJSONHelper.GetInt(jsonObject, "m_maxAutoFillCCBattles", 0);
            this.m_usedAutoFillCCBattles = LogicJSONHelper.GetInt(jsonObject, "m_usedAutoFillCCBattles", 0);
            this.m_autoFillCCPending = LogicJSONHelper.GetBool(jsonObject, "m_autoFillCCPending");
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_autoFillCCUnits"), this.m_autoFillCCUnits);
            LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray("m_autoFillCCUnitsAtActivation"), this.m_autoFillCCUnitsAtActivation);
            this.m_maxExtraStarBonuses = LogicJSONHelper.GetInt(jsonObject, "m_maxExtraStarBonuses", 0);
            this.m_usedExtraStarBonuses = LogicJSONHelper.GetInt(jsonObject, "m_usedExtraStarBonuses", 0);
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
                this.m_timer.Save(jsonObject, level.GetLogicTime(), "JSON_KEY_M_TIMER_3", "JSON_KEY_M_TIMER_3_END", "JSON_KEY_M_TIMER_FF");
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
            jsonObject.Put("m_maxDefenses", new LogicJSONNumber(this.m_maxDefenses));
            jsonObject.Put("m_defenseCount", new LogicJSONNumber(this.m_defenseCount));
            jsonObject.Put("m_maxAutoFillCCBattles", new LogicJSONNumber(this.m_maxAutoFillCCBattles));
            jsonObject.Put("m_usedAutoFillCCBattles", new LogicJSONNumber(this.m_usedAutoFillCCBattles));
            jsonObject.Put("m_autoFillCCPending", new LogicJSONBoolean(this.m_autoFillCCPending));

            if (this.m_autoFillCCUnits.Size() > 0)
            {
                jsonObject.Put("m_autoFillCCUnits", LogicDataSlot.WriteToJSON(this.m_autoFillCCUnits, true));
            }

            if (this.m_autoFillCCUnitsAtActivation.Size() > 0)
            {
                jsonObject.Put("m_autoFillCCUnitsAtActivation", LogicDataSlot.WriteToJSON(this.m_autoFillCCUnitsAtActivation, true));
            }

            jsonObject.Put("m_maxExtraStarBonuses", new LogicJSONNumber(this.m_maxExtraStarBonuses));
            jsonObject.Put("m_usedExtraStarBonuses", new LogicJSONNumber(this.m_usedExtraStarBonuses));

            return jsonObject;
        }

        public bool IsActive()
        {
            return this.m_isActive;
        }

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

            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_DEFENSES))
                deactivate |= this.m_defenseCount >= this.m_maxDefenses;

            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_AUTO_FILL_CC))
                deactivate |= this.m_usedAutoFillCCBattles >= this.m_maxAutoFillCCBattles;

            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_EXTRA_STAR_BONUSES))
                deactivate |= this.m_usedExtraStarBonuses >= this.m_maxExtraStarBonuses;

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

        public int HalveDuration(LogicLevel level)
        {
            if (!this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_TIME))
                return -1;

            this.m_totalTimeSeconds = LogicMath.Max(1, this.m_totalTimeSeconds / 2);
            this.m_timer?.StartTimer(this.GetTimeRemaining(level) / 2, level.GetLogicTime(), false, -1);
            return this.GetTimeRemaining(level);
        }

        public int AdjustUses(int delta)
        {
            int remaining = -1;
            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_EXTRA_STAR_BONUSES))
            {
                this.m_usedExtraStarBonuses = LogicMath.Clamp(this.m_usedExtraStarBonuses - delta, 0, this.m_maxExtraStarBonuses);
                remaining = this.m_maxExtraStarBonuses - this.m_usedExtraStarBonuses;
            }
            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_AUTO_FILL_CC))
            {
                this.m_usedAutoFillCCBattles = LogicMath.Clamp(this.m_usedAutoFillCCBattles - delta, 0, this.m_maxAutoFillCCBattles);
                remaining = this.m_maxAutoFillCCBattles - this.m_usedAutoFillCCBattles;
            }
            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_CC_REFILL))
            {
                this.m_usedFreeCCRefillHouseSpace = LogicMath.Clamp(this.m_usedFreeCCRefillHouseSpace - delta, 0, this.m_totalFreeCCRefillHouseSpace);
                remaining = this.GetCCRefillRemaining();
            }
            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_INSTANT_TRAINING))
            {
                this.m_usedInstantTraining = LogicMath.Clamp(this.m_usedInstantTraining - delta, 0, this.m_maxInstantTraining);
                remaining = this.m_maxInstantTraining - this.m_usedInstantTraining;
            }
            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_DEFENSES))
            {
                this.m_defenseCount = LogicMath.Clamp(this.m_defenseCount - delta, 0, this.m_maxDefenses);
                remaining = this.m_maxDefenses - this.m_defenseCount;
            }
            if (this.HasDeactivationCriteria(DEACTIVATION_CRITERIA_BATTLES))
            {
                this.m_battleCount = LogicMath.Clamp(this.m_battleCount - delta, 0, this.m_maxBattles);
                remaining = this.GetBattlesRemaining();
            }
            return remaining;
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

        public void IncreaseDefenseCount()
        {
            this.m_defenseCount += 1;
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

        public int GetExtraStarBonusesRemaining()
        {
            return LogicMath.Max(0, this.m_maxExtraStarBonuses - this.m_usedExtraStarBonuses);
        }

        public void IncreaseUsedExtraStarBonuses()
        {
            this.m_usedExtraStarBonuses += 1;
        }

        public int GetAutoFillCCBattlesRemaining()
        {
            return this.m_maxAutoFillCCBattles - this.m_usedAutoFillCCBattles;
        }

        public LogicArrayList<LogicDataSlot> GetAutoFillCCUnits()
        {
            return this.m_autoFillCCUnits;
        }

        public LogicArrayList<LogicDataSlot> GetAutoFillCCUnitsAtActivation()
        {
            return this.m_autoFillCCUnitsAtActivation;
        }

        public void SetAutoFillCCPending(bool pending)
        {
            this.m_autoFillCCPending = pending;
        }

        // The units that filled the castle on their own.
        public void AddAutoFillCCUnits(LogicArrayList<LogicDataSlot> units)
        {
            for (int i = 0; i < units.Size(); i++)
            {
                LogicDataSlot.AddCount(this.m_autoFillCCUnits, units[i].GetData(), units[i].GetCount());
                LogicConsumable.RemoveCount(this.m_autoFillCCUnitsAtActivation, units[i].GetData(), units[i].GetCount());
            }
        }

        public void AllianceUnitAdded(LogicCombatItemData data, int count)
        {
            if (this.m_data.GetAutoFillCCBattles() >= 1)
                LogicDataSlot.AddCount(this.m_autoFillCCUnitsAtActivation, data, count);
        }

        public void AllianceUnitRemoved(LogicCombatItemData data, int count)
        {
            LogicConsumable.RemoveCount(this.m_autoFillCCUnits, data, count);
        }

        public void AutoFillCCUsed(LogicAvatar playerAvatar)
        {
            if (!this.m_autoFillCCPending)
                return;

            this.m_autoFillCCPending = false;
            this.m_usedAutoFillCCBattles += 1;

            for (int i = this.m_autoFillCCUnits.Size() - 1; i >= 0; i--)
            {
                LogicDataSlot slot = this.m_autoFillCCUnits[i];
                int count = LogicUnitSlot.GetCountAnyLevel(playerAvatar.GetAllianceUnits(), slot.GetData());

                if (count >= slot.GetCount())
                    continue;
                if (count >= 1)
                    slot.SetCount(count);
                else
                    this.m_autoFillCCUnits.Remove(i);
            }
        }

        private static void RemoveCount(LogicArrayList<LogicDataSlot> slots, LogicData data, int count)
        {
            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() != data)
                    continue;

                if (slots[i].GetCount() > count)
                    slots[i].SetCount(slots[i].GetCount() - count);
                else
                    slots.Remove(i);
                return;
            }
        }

        public void Deactivate(LogicLevel level)
        {
            this.m_isActive = false;
            this.SetActivationData(level, false);
        }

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

            if (this.m_data.GetBoostLootPercentage() >= 1 || this.m_data.GetBoostDefenseLootPercentage() >= 1 || this.m_data.GetExtraStarBonuses() >= 1)
            {
                if (active)
                    playerAvatar.AddActiveConsumable(this.m_data);
                else
                    playerAvatar.RemoveActiveConsumable(this.m_data);
            }
        }

        public void Activate(LogicLevel level)
        {
            this.m_isActive = true;

            if (this.m_totalTimeSeconds > 0)
            {
                this.m_timer = new LogicTimer();
                this.m_timer.StartTimer(this.m_totalTimeSeconds, level.GetLogicTime(), false, -1);
            }

            this.SetActivationData(level, true);

            if (this.m_data.GetAutoFillCCBattles() >= 1)
            {
                this.m_autoFillCCUnitsAtActivation.Clear();

                LogicArrayList<LogicUnitSlot> units = level.GetPlayerAvatar().GetAllianceUnits();

                for (int i = 0; i < units.Size(); i++)
                {
                    if (units[i].GetCount() >= 1)
                        LogicDataSlot.AddCount(this.m_autoFillCCUnitsAtActivation, units[i].GetData(), units[i].GetCount());
                }
            }
        }

        private bool HasDeactivationCriteria(int criteria)
        {
            return (this.m_deactivationCriteria & criteria) != 0;
        }
    }
}
