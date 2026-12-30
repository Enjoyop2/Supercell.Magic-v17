using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>One unit being researched in a laboratory or pet house, with its timer.</summary>
	public sealed class LogicUnitUpgradeSlot
	{
		private readonly LogicBuilding m_building;

		private LogicTimer m_timer;
		private LogicCombatItemData m_unit;
		private int m_unitType;

		public LogicUnitUpgradeSlot(LogicBuilding building)
		{
			m_building = building;
		}

		public LogicCombatItemData GetUnit()
		{
			return m_unit;
		}

		public LogicTimer GetTimer()
		{
			return m_timer;
		}

		public void Tick()
		{
			if (m_timer != null)
			{
				LogicGamePlayUtil.ApplyClockTowerBoostToTimer(m_timer, m_building.GetLevel(), m_building.GetBuildingData().GetVillageType());

				if (m_building.GetRemainingBoostTime() >= 1 && !m_building.IsBoostPaused())
				{
					m_timer.SetFastForward(m_timer.GetFastForward() + 4 * m_building.GetBoostMultiplier() - 4);
				}
			}
		}

		public void Save(LogicJSONObject jsonObject)
		{
			if (m_timer != null && m_unit != null)
			{
				jsonObject.Put("unit_type", new LogicJSONNumber(m_unitType));
				jsonObject.Put("t", new LogicJSONNumber(GetRemainingSeconds()));
				jsonObject.Put("id", new LogicJSONNumber(m_unit.GetGlobalID()));

				if (m_timer.GetEndTimestamp() != -1)
				{
					jsonObject.Put("t_end", new LogicJSONNumber(m_timer.GetEndTimestamp()));
				}

				if (m_timer.GetFastForward() > 0)
				{
					jsonObject.Put("t_ff", new LogicJSONNumber(m_timer.GetFastForward()));
				}
			}
		}

		public void Load(LogicJSONObject jsonObject)
		{
			StopUpgrading();

			if (jsonObject == null)
			{
				return;
			}

			LogicJSONNumber unitTypeObject = jsonObject.GetJSONNumber("unit_type");
			LogicJSONNumber idObject = jsonObject.GetJSONNumber("id");
			LogicJSONNumber timerObject = jsonObject.GetJSONNumber("t");
			LogicJSONNumber timerEndObject = jsonObject.GetJSONNumber("t_end");
			LogicJSONNumber timerFastForwardObject = jsonObject.GetJSONNumber("t_ff");

			m_unitType = unitTypeObject != null ? unitTypeObject.GetIntValue() : 0;

			if (idObject == null || timerObject == null)
			{
				return;
			}

			LogicDataType dataType;

			switch (m_unitType)
			{
				case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
				case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
					dataType = LogicDataType.CHARACTER;
					break;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
					dataType = LogicDataType.SPELL;
					break;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
					dataType = LogicDataType.PET;
					break;
				default:
					return;
			}

			m_unit = (LogicCombatItemData)LogicDataTables.GetDataById(idObject.GetIntValue(), dataType);

			if (m_unit != null)
			{
				m_timer = new LogicTimer();
				m_timer.StartTimer(timerObject.GetIntValue(), m_building.GetLevel().GetLogicTime(), false, -1);

				if (timerEndObject != null)
				{
					m_timer.SetEndTimestamp(timerEndObject.GetIntValue());
				}

				if (timerFastForwardObject != null)
				{
					m_timer.SetFastForward(timerFastForwardObject.GetIntValue());
				}
			}
		}

		public void StartUpgrading(LogicCombatItemData data)
		{
			LogicLevel level = m_building.GetLevel();

			m_unit = data;
			m_unitType = data.GetCombatItemType();
			m_timer = new LogicTimer();
			m_timer.StartTimer(GetUpgradeTime(), level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
		}

		public void StopUpgrading()
		{
			if (m_timer != null)
			{
				m_timer.Destruct();
				m_timer = null;
			}

			m_unit = null;
			m_unitType = 0;
		}

		/// <summary>
		/// v17.360.13 LogicUnitUpgradeSlot::canUpgrade. Does not say whether the slot is free.
		/// </summary>
		public bool CanUpgrade(LogicCombatItemData data)
		{
			if (data == null || data.UseUpgradeLevelByTownHall() || data.IsEnabledBySuperLicence())
			{
				return false;
			}

			if (m_building.IsLocked() || m_building.IsConstructing() && !m_building.IsUpgrading())
			{
				return false;
			}

			bool petHouse = m_building.GetBuildingData().IsPetShop();

			switch (data.GetCombatItemType())
			{
				case LogicCombatItemData.COMBAT_ITEM_TYPE_HERO:
					return false;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
					LogicPetData petData = (LogicPetData)data;

					if (petData.IsSecondaryTroop() || petData.IsDeprecated() || !petHouse)
					{
						return false;
					}

					break;
				default:
					if (petHouse || !m_building.GetLevel().GetCalendar().IsProductionEnabled(data))
					{
						return false;
					}

					break;
			}

			if (m_building.GetVillageType() != data.GetVillageType())
			{
				return false;
			}

			int upgradeLevel = m_building.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(data);

			return upgradeLevel < data.GetUpgradeLevelCount() - 1 &&
				   m_building.GetComponentManager().GetMaxUnitProductionBuildingLevel(data.GetProductionHouseData()) >= data.GetRequiredProductionHouseLevel() &&
				   m_building.GetUpgradeLevel() >= data.GetRequiredLaboratoryLevel(upgradeLevel + 1);
		}

		public void FastForwardTime(int time)
		{
			if (m_timer == null)
			{
				return;
			}

			LogicLevel level = m_building.GetLevel();

			if (m_timer.GetEndTimestamp() == -1)
			{
				m_timer.StartTimer(GetRemainingSeconds() - time, level.GetLogicTime(), false, -1);
			}
			else
			{
				m_timer.AdjustEndSubtick(level);
			}

			LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(m_timer, time, level, m_building.GetBuildingData().GetVillageType());

			int boostTime = m_building.GetRemainingBoostTime();
			int boostMultiplier = m_building.GetBoostMultiplier();

			if (boostTime >= 1 && boostMultiplier >= 2 && !m_building.IsBoostPaused())
			{
				m_timer.AddSpecialFastForwardedSeconds(LogicMath.Min(time, boostTime) * (boostMultiplier - 1));
			}
		}

		public void LoadingFinished()
		{
			if (m_timer == null)
			{
				return;
			}

			LogicLevel level = m_building.GetLevel();
			int remainingSecs = GetRemainingSeconds();
			int totalSecs = GetUpgradeTime();

			if (!LogicDataTables.GetGlobals().ClampUpgradeTimes())
			{
				m_timer.StartTimer(LogicMath.Min(remainingSecs, totalSecs), level.GetLogicTime(), false, -1);
			}
			else if (remainingSecs > totalSecs)
			{
				m_timer.StartTimer(totalSecs, level.GetLogicTime(), true, level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
			}
		}

		public int GetRemainingMS()
		{
			return m_timer != null ? m_timer.GetRemainingMS(m_building.GetLevel().GetLogicTime()) : 0;
		}

		public int GetRemainingSeconds()
		{
			return m_timer != null ? m_timer.GetRemainingSeconds(m_building.GetLevel().GetLogicTime()) : 0;
		}

		public int GetUpgradeTime()
		{
			return m_unit != null ? m_unit.GetUpgradeTime(m_building.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(m_unit), m_building.GetLevel()) : 0;
		}
	}
}