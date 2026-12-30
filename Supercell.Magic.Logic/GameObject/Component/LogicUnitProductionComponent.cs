using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Unit;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	public class LogicUnitProductionComponent : LogicComponent
	{
		private LogicTimer m_timer;
		private readonly LogicArrayList<LogicDataSlot> m_slots;

		private bool m_mode;
		private int m_nextProduction;
		private int m_productionType;

		public LogicUnitProductionComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_slots = new LogicArrayList<LogicDataSlot>();
			SetProductionType(gameObject);
		}

		public void SetProductionType(LogicGameObject gameObject)
		{
			m_productionType = 0;

			if (gameObject.GetGameObjectType() == LogicGameObjectType.BUILDING)
			{
				m_productionType = ((LogicBuilding)gameObject).GetBuildingData().GetUnitProductionType();
			}
		}

		public int GetProductionType()
		{
			return m_productionType;
		}

		public int GetRemainingSeconds()
		{
			if (m_timer != null)
			{
				return m_timer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public int GetRemainingMS()
		{
			if (m_timer != null)
			{
				return m_timer.GetRemainingMS(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public LogicCombatItemData GetCurrentlyTrainedUnit()
		{
			if (m_slots.Size() > 0)
			{
				return (LogicCombatItemData)m_slots[0].GetData();
			}

			return null;
		}

		public bool ContainsUnit(LogicCombatItemData data)
		{
			for (int i = 0; i < m_slots.Size(); i++)
			{
				if (m_slots[i].GetData() == data)
				{
					return true;
				}
			}

			return false;
		}

		/// <summary>v17.360.13 LogicUnitProductionComponent::isWaitingForSpace (0x100B7F9CC)</summary>
		public bool IsWaitingForSpace()
		{
			return m_slots.Size() > 0 && GetRemainingSeconds() == 0 && m_nextProduction > 0;
		}

		/// <summary>v17.360.13 LogicUnitProductionComponent::migrateToNewTraining (0x100B7ECD4). The village trains the units from now on.</summary>
		private void MigrateToNewTraining()
		{
			LogicUnitProduction unitProduction = m_parent.GetLevel().GetGameObjectManagerAt(0).GetUnitProduction(m_productionType);

			if (unitProduction != null)
			{
				if (m_parent.GetRemainingBoostTime() >= 1)
				{
					unitProduction.Boost(-1, false);
					unitProduction.SetBoostPause(true);
				}

				for (int i = 0; i < m_slots.Size(); i++)
				{
					for (int j = 0; j < m_slots[i].GetCount(); j++)
					{
						unitProduction.AddUnitToQueue((LogicCombatItemData)m_slots[i].GetData());
					}
				}

				m_slots.Clear();
				m_timer = null;
				m_mode = true;
			}
		}

		private bool UnitFinished()
		{
			bool finished = m_parent.GetGameObjectManager().UnitFinished(this);
			m_nextProduction = finished ? 0 : 2000;
			return finished;
		}

		private int GetBoostMultiplier()
		{
			return m_productionType == 0
				? LogicDataTables.GetGlobals().GetBarracksBoostNewMultiplier()
				: LogicDataTables.GetGlobals().GetSpellFactoryBoostNewMultiplier();
		}

		/// <summary>v17.360.13 LogicUnitProductionComponent::startProducingNextUnit (0x100B7FA40)</summary>
		public void StartProducingNextUnit()
		{
			m_timer = null;

			if (m_slots.Size() > 0)
			{
				m_slots[0].SetCount(m_slots[0].GetCount() - 1);

				if (m_slots[0].GetCount() == 0)
				{
					m_slots.Remove(0);
				}

				if (m_slots.Size() > 0)
				{
					LogicLevel level = m_parent.GetLevel();
					LogicCombatItemData data = GetCurrentlyTrainedUnit();

					m_timer = new LogicTimer();
					m_timer.StartTimer(level.GetCalendar().GetTrainingTime(data, level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(data)), level.GetLogicTime(), false, -1);
				}

				for (int i = m_slots.Size() - 1; i > 0; i--)
				{
					if (m_slots[i].GetData() == m_slots[i - 1].GetData())
					{
						m_slots[i - 1].SetCount(m_slots[i - 1].GetCount() + m_slots[i].GetCount());
						m_slots.Remove(i);
					}
				}
			}
		}

		/// <summary>v17.360.13 LogicUnitProductionComponent::fastForwardTime (0x100B7F05C)</summary>
		public override void FastForwardTime(int secs)
		{
			LogicLevel level = m_parent.GetLevel();
			int boostSecs = m_parent.GetRemainingBoostTime();

			if (boostSecs >= 1 && !m_parent.IsBoostPaused())
			{
				secs += (GetBoostMultiplier() - 1) * LogicMath.Min(secs, boostSecs);
			}

			while (secs > 0 && m_slots.Size() > 0)
			{
				int remainingSecs = m_timer.GetRemainingSeconds(level.GetLogicTime());

				if (remainingSecs > secs)
				{
					m_timer.StartTimer(remainingSecs - secs, level.GetLogicTime(), false, -1);
					break;
				}

				secs -= remainingSecs;
				m_timer.StartTimer(0, level.GetLogicTime(), false, -1);

				if (!UnitFinished())
				{
					break;
				}
			}
		}

		/// <summary>v17.360.13 LogicUnitProductionComponent::tick (0x100B7EB5C)</summary>
		public override void Tick()
		{
			if (!m_mode && m_parent.GetLevel().GetState() == 1 && LogicDataTables.GetGlobals().DoMigrationFromOldTrainingToNew())
			{
				MigrateToNewTraining();

				if (!m_mode)
				{
					return;
				}
			}

			if (m_timer != null && m_parent.GetRemainingBoostTime() >= 1 && !m_parent.IsBoostPaused())
			{
				m_timer.FastForwardSubticks(4 * GetBoostMultiplier() - 4);
			}

			if (m_timer == null || GetRemainingSeconds() > 0)
			{
				m_nextProduction = 0;
				return;
			}

			m_nextProduction = LogicMath.Max(m_nextProduction - 64, 0);

			if (m_nextProduction == 0)
			{
				UnitFinished();
			}
		}

		public override void Load(LogicJSONObject root)
		{
			if (m_timer != null)
			{
				m_timer.Destruct();
				m_timer = null;
			}

			for (int i = m_slots.Size() - 1; i >= 0; i--)
			{
				m_slots[i].Destruct();
				m_slots.Remove(i);
			}

			LogicJSONObject jsonObject = root.GetJSONObject("unit_prod");

			if (jsonObject != null)
			{
				m_mode = jsonObject.GetJSONNumber("m") != null;

				LogicJSONNumber unitTypeObject = jsonObject.GetJSONNumber("unit_type");

				m_productionType = unitTypeObject != null ? unitTypeObject.GetIntValue() : 0;

				LogicJSONArray slotArray = jsonObject.GetJSONArray("slots");

				if (slotArray != null)
				{
					for (int i = 0; i < slotArray.Size(); i++)
					{
						LogicJSONObject slotObject = slotArray.GetJSONObject(i);

						if (slotObject != null)
						{
							LogicJSONNumber idObject = slotObject.GetJSONNumber("id");

							if (idObject != null)
							{
								LogicData data = LogicDataTables.GetDataById(idObject.GetIntValue(),
																			 m_productionType == 0 || m_productionType == 3 ? LogicDataType.CHARACTER : LogicDataType.SPELL);

								if (data != null)
								{
									LogicJSONNumber countObject = slotObject.GetJSONNumber("cnt");

									if (countObject != null)
									{
										if (countObject.GetIntValue() > 0)
										{
											m_slots.Add(new LogicDataSlot(data, countObject.GetIntValue()));
										}
									}
								}
							}
						}
					}
				}

				if (m_slots.Size() > 0)
				{
					LogicJSONNumber timeObject = jsonObject.GetJSONNumber("t");

					if (timeObject != null)
					{
						m_timer = new LogicTimer();
						m_timer.StartTimer(timeObject.GetIntValue(), m_parent.GetLevel().GetLogicTime(), false, -1);
					}
					else
					{
						LogicCombatItemData data = (LogicCombatItemData)m_slots[0].GetData();
						LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
						int upgLevel = homeOwnerAvatar != null ? homeOwnerAvatar.GetUnitUpgradeLevel(data) : 0;

						m_timer = new LogicTimer();
						m_timer.StartTimer(m_parent.GetLevel().GetCalendar().GetTrainingTime(data, upgLevel), m_parent.GetLevel().GetLogicTime(), false, -1);
					}
				}
			}
		}

		public override void Save(LogicJSONObject root, int villageType)
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("m", new LogicJSONNumber(1));
			jsonObject.Put("unit_type", new LogicJSONNumber(m_productionType));

			if (m_timer != null)
			{
				jsonObject.Put("t", new LogicJSONNumber(m_timer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime())));
			}

			if (m_slots.Size() > 0)
			{
				LogicJSONArray slotArray = new LogicJSONArray();

				for (int i = 0; i < m_slots.Size(); i++)
				{
					LogicDataSlot slot = m_slots[i];
					LogicJSONObject slotObject = new LogicJSONObject();

					slotObject.Put("id", new LogicJSONNumber(slot.GetData().GetGlobalID()));
					slotObject.Put("cnt", new LogicJSONNumber(slot.GetCount()));

					slotArray.Add(slotObject);
				}

				jsonObject.Put("slots", slotArray);
			}

			root.Put("unit_prod", jsonObject);
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.UNIT_PRODUCTION;
		}
	}
}