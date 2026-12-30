using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicConsumable: a helper that works for a time, for some battles or for some troops.</summary>
	public class LogicConsumable
	{
		private const int DEACTIVATION_CRITERIA_TIME = 2;
		private const int DEACTIVATION_CRITERIA_BATTLES = 4;
		private const int DEACTIVATION_CRITERIA_INSTANT_TRAINING = 8;
		private const int DEACTIVATION_CRITERIA_CC_REFILL = 16;

		private LogicConsumableData m_data;
		private bool b_isActive;
		private LogicTimer m_timer;
		private int i_maxBattles;
		private int i_battleCount;
		private int i_totalTimeSeconds;
		private int i_deactivationCriteria;
		private int i_totalInstantTrainingHouseSpace;
		private int i_usedInstantTrainingHouseSpace;
		private int i_totalFreeCCRefillHouseSpace;
		private int i_usedFreeCCRefillHouseSpace;
		private int i_maxInstantTraining;
		private int i_usedInstantTraining;

		public LogicConsumable()
		{
		}

		public LogicConsumable(LogicConsumableData data, LogicLevel level)
		{
			m_data = data;
			UpdateDeactivationCriteria(level);
		}

		/// <summary>Adds the limits of one more consumable of the same kind.</summary>
		public void UpdateDeactivationCriteria(LogicLevel level)
		{
			if (m_data.GetBattleUsages() >= 1)
			{
				i_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_BATTLES;
				i_maxBattles += m_data.GetBattleUsages();
			}

			if (m_data.GetDurationSeconds() >= 1)
			{
				i_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_TIME;
				i_totalTimeSeconds += m_data.GetDurationSeconds();

				if (m_timer != null)
				{
					int remainingSeconds = m_timer.GetRemainingSeconds(level.GetLogicTime());
					m_timer.StartTimer(m_data.GetDurationSeconds() + remainingSeconds, level.GetLogicTime(), false, -1);
				}
			}

			if (m_data.IsInstantTraining() && m_data.GetInstantUsages() >= 1)
			{
				i_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_INSTANT_TRAINING;
				i_maxInstantTraining += m_data.GetInstantUsages();
			}

			if (m_data.IsRefillClanCastle() && m_data.GetInstantUsages() >= 1)
			{
				i_deactivationCriteria |= LogicConsumable.DEACTIVATION_CRITERIA_CC_REFILL;
				i_totalFreeCCRefillHouseSpace += m_data.GetInstantUsages();
			}
		}

		public void Load(LogicJSONObject jsonObject, LogicLevel level)
		{
			m_data = (LogicConsumableData)LogicDataTables.GetDataById(LogicJSONHelper.GetInt(jsonObject, "m_pData", 0), LogicDataType.CONSUMABLE);
			i_totalTimeSeconds = LogicJSONHelper.GetInt(jsonObject, "m_totalTimeSeconds", 0);
			b_isActive = LogicJSONHelper.GetBool(jsonObject, "m_isActive");

			int remainingSeconds = LogicMath.Min(LogicJSONHelper.GetInt(jsonObject, "JSON_KEY_M_TIMER_3", 0), i_totalTimeSeconds);

			if (remainingSeconds > 0)
			{
				m_timer = new LogicTimer();
				m_timer.StartTimer(remainingSeconds, level.GetLogicTime(), false, -1);
			}

			i_maxBattles = LogicJSONHelper.GetInt(jsonObject, "m_maxBattles", 0);
			i_battleCount = LogicJSONHelper.GetInt(jsonObject, "m_battleCount", 0);
			i_deactivationCriteria = LogicJSONHelper.GetInt(jsonObject, "m_deactivationCriteria", 0);
			i_totalInstantTrainingHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_totalInstantTrainingHouseSpace", 0);
			i_usedInstantTrainingHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_usedInstantTrainingHouseSpace", 0);
			i_totalFreeCCRefillHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_totalFreeCCRefillHouseSpace", 0);
			i_usedFreeCCRefillHouseSpace = LogicJSONHelper.GetInt(jsonObject, "m_usedFreeCCRefillHouseSpace", 0);
			i_maxInstantTraining = LogicJSONHelper.GetInt(jsonObject, "m_maxInstantTraining", 0);
			i_usedInstantTraining = LogicJSONHelper.GetInt(jsonObject, "m_usedInstantTraining", 0);
		}

		public LogicJSONObject Save(LogicLevel level)
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			if (m_data != null)
			{
				jsonObject.Put("m_pData", new LogicJSONNumber(m_data.GetGlobalID()));
			}

			jsonObject.Put("m_isActive", new LogicJSONBoolean(b_isActive));

			if (m_timer != null)
			{
				jsonObject.Put("JSON_KEY_M_TIMER_3", new LogicJSONNumber(m_timer.GetRemainingSeconds(level.GetLogicTime())));
			}

			jsonObject.Put("m_maxBattles", new LogicJSONNumber(i_maxBattles));
			jsonObject.Put("m_battleCount", new LogicJSONNumber(i_battleCount));
			jsonObject.Put("m_totalTimeSeconds", new LogicJSONNumber(i_totalTimeSeconds));
			jsonObject.Put("m_deactivationCriteria", new LogicJSONNumber(i_deactivationCriteria));
			jsonObject.Put("m_totalInstantTrainingHouseSpace", new LogicJSONNumber(i_totalInstantTrainingHouseSpace));
			jsonObject.Put("m_usedInstantTrainingHouseSpace", new LogicJSONNumber(i_usedInstantTrainingHouseSpace));
			jsonObject.Put("m_totalFreeCCRefillHouseSpace", new LogicJSONNumber(i_totalFreeCCRefillHouseSpace));
			jsonObject.Put("m_usedFreeCCRefillHouseSpace", new LogicJSONNumber(i_usedFreeCCRefillHouseSpace));
			jsonObject.Put("m_maxInstantTraining", new LogicJSONNumber(i_maxInstantTraining));
			jsonObject.Put("m_usedInstantTraining", new LogicJSONNumber(i_usedInstantTraining));

			return jsonObject;
		}

		public bool IsActive()
		{
			return b_isActive;
		}

		/// <summary>Starts a new consumable, and stops one that reached any of its limits.</summary>
		public void Tick(LogicLevel level)
		{
			if (!b_isActive)
			{
				Activate(level);
			}

			bool deactivate = false;

			if (HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_TIME))
			{
				deactivate = m_timer != null ? m_timer.GetRemainingSeconds(level.GetLogicTime()) == 0 : i_totalTimeSeconds > 0;
			}

			if (HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_BATTLES))
			{
				deactivate |= i_battleCount >= i_maxBattles;
			}

			if (HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_INSTANT_TRAINING))
			{
				deactivate |= i_usedInstantTraining >= i_maxInstantTraining;
			}

			if (HasDeactivationCriteria(LogicConsumable.DEACTIVATION_CRITERIA_CC_REFILL))
			{
				deactivate |= i_usedFreeCCRefillHouseSpace >= i_totalFreeCCRefillHouseSpace;
			}

			if (deactivate)
			{
				Deactivate(level);
			}
		}

		public void FastForwardTime(int secs, LogicLevel level)
		{
			if (m_timer != null)
			{
				int remainingSeconds = m_timer.GetRemainingSeconds(level.GetLogicTime());
				m_timer.StartTimer(LogicMath.Max(0, remainingSeconds - secs), level.GetLogicTime(), false, -1);
			}
		}

		public LogicConsumableData GetData()
		{
			return m_data;
		}

		public int GetBattlesRemaining()
		{
			return i_maxBattles - i_battleCount;
		}

		public int GetTimeRemaining(LogicLevel level)
		{
			return m_timer != null ? m_timer.GetRemainingSeconds(level.GetLogicTime()) : 0;
		}

		public int GetTimeRemainingMS(LogicLevel level)
		{
			return m_timer != null ? m_timer.GetRemainingMS(level.GetLogicTime()) : 0;
		}

		public int GetCCRefillRemaining()
		{
			return i_totalFreeCCRefillHouseSpace - i_usedFreeCCRefillHouseSpace;
		}

		public void IncreaseBattleCount()
		{
			i_battleCount += 1;
		}

		public void IncreaseHouseSpaceTrained(int count)
		{
			i_usedInstantTrainingHouseSpace += count;
		}

		public void IncreaseMaxHouseSpace(int count)
		{
			i_totalInstantTrainingHouseSpace += count;
		}

		public void IncreaseUsedInstantTraining(int count)
		{
			i_usedInstantTraining += count;
		}

		public void IncreaseCCRefilled(int count)
		{
			i_usedFreeCCRefillHouseSpace += count;
		}

		public void Deactivate(LogicLevel level)
		{
			b_isActive = false;
			SetActivationData(level, false);
		}

		/// <summary>The avatar does not save what the consumables raise to the highest level, so a loaded home sets it again.</summary>
		public void UpdateActivationData(LogicLevel level)
		{
			if (b_isActive)
			{
				SetActivationData(level, true);
			}
		}

		private void SetActivationData(LogicLevel level, bool active)
		{
			LogicAvatar playerAvatar = level.GetPlayerAvatar();

			if (m_data.IsBoostTroopLevel())
				playerAvatar.SetConsumableMaxOutTroops(active);
			if (m_data.IsBoostSpellLevel())
				playerAvatar.SetConsumableMaxOutSpells(active);
			if (m_data.IsBoostHeroLevel())
				playerAvatar.SetConsumableMaxOutHeroes(active);
			if (m_data.IsBoostPetLevel())
				playerAvatar.SetConsumableMaxOutPets(active);
			if (m_data.IsBoostEquipmentLevel())
				playerAvatar.SetConsumableMaxOutEquipment(active);
		}

		private void Activate(LogicLevel level)
		{
			b_isActive = true;

			if (i_totalTimeSeconds > 0)
			{
				m_timer = new LogicTimer();
				m_timer.StartTimer(i_totalTimeSeconds, level.GetLogicTime(), false, -1);
			}

			SetActivationData(level, true);
		}

		private bool HasDeactivationCriteria(int criteria)
		{
			return (i_deactivationCriteria & criteria) != 0;
		}
	}
}