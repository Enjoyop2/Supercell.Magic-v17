using System;

using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Calendar
{
	public class LogicCalendarFunction
	{
		private LogicCalendarEventFunctionData m_functionData;
		private LogicCalendarEvent m_calendarEvent;
		private LogicCalendarErrorHandler m_errorHandler;
		private LogicArrayList<string> m_parameters;

		private int m_idx;

		public LogicCalendarFunction(LogicCalendarEvent calendarEvent, int idx, LogicJSONObject jsonObject, LogicCalendarErrorHandler errorHandler)
		{
			m_parameters = new LogicArrayList<string>();

			m_calendarEvent = calendarEvent;
			m_errorHandler = errorHandler;

			m_idx = idx;

			Load(jsonObject);
		}

		public void Destruct()
		{
			m_functionData = null;
			m_calendarEvent = null;
			m_errorHandler = null;
			m_parameters = null;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			Debugger.DoAssert(m_errorHandler != null, "LogicCalendarErrorHandler must not be NULL!");

			if (jsonObject == null)
			{
				m_errorHandler.ErrorFunction(m_calendarEvent, this, "Event function malformed.");
				return;
			}

			string name = LogicJSONHelper.GetString(jsonObject, "name");
			m_functionData = LogicDataTables.GetCalendarEventFunctionByName(name, null);

			if (m_functionData == null)
			{
				m_errorHandler.ErrorFunction(m_calendarEvent, this, string.Format("Event function '{0}' not found.", name));
				return;
			}

			LogicJSONArray parameterArray = jsonObject.GetJSONArray("parameters");

			if (parameterArray != null)
			{
				for (int i = 0; i < parameterArray.Size(); i++)
				{
					m_parameters.Add(parameterArray.GetJSONString(i).GetStringValue());
				}
			}

			LoadingFinished();
		}

		public void LoadingFinished()
		{
			if (m_functionData.IsDeprecated())
			{
				m_errorHandler.WarningFunction(m_calendarEvent, this, "Function is deprecated.");
			}

			if (m_parameters.Size() != m_functionData.GetParameterCount())
			{
				m_errorHandler.ErrorFunction(m_calendarEvent, this,
												  string.Format("Invalid number of parameters defined. Expected {0} got {1}.", m_functionData.GetParameterCount(),
																m_parameters.Size()));
			}

			for (int i = 0; i < m_parameters.Size(); i++)
			{
				int type = m_functionData.GetParameterType(i);

				switch (type)
				{
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_BOOLEAN:
						GetBoolParameter(i);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_INT:
						GetIntParameter(i);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_STRING:
						GetStringParameter(i);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_TROOP:
						GetDataParameter(i, LogicDataType.CHARACTER);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_SPELL:
						GetDataParameter(i, LogicDataType.SPELL);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_BUILDING:
						GetDataParameter(i, LogicDataType.BUILDING);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_TRAP:
						GetDataParameter(i, LogicDataType.TRAP);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_BUNDLE:
						GetDataParameter(i, LogicDataType.GEM_BUNDLE);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_BILLING_PACKAGE:
						GetDataParameter(i, LogicDataType.BILLING_PACKAGE);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_ANIMATION:
						// TODO: Implement this (client)
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_HERO:
						GetDataParameter(i, LogicDataType.HERO);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_BOOSTER:
						GetDataParameter(i, LogicDataType.BOOSTER);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_RESOURCE:
						GetDataParameter(i, LogicDataType.RESOURCE);
						break;
					case LogicCalendarEventFunctionData.PARAMETER_TYPE_SUPER_LICENCE:
						GetDataParameter(i, LogicDataType.SUPER_LICENCE);
						break;
					default:
						m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(i),
														  string.Format("Unhandled parameter type {0}!", type));
						break;
				}
			}
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();
			LogicJSONArray parameterArray = new LogicJSONArray(m_parameters.Size());

			jsonObject.Put("name", new LogicJSONString(m_functionData.GetName()));

			for (int i = 0; i < m_parameters.Size(); i++)
			{
				parameterArray.Add(new LogicJSONString(m_parameters[i]));
			}

			jsonObject.Put("parameters", parameterArray);

			return jsonObject;
		}

		public void ApplyToEvent(LogicCalendarEvent calendarEvent)
		{
			switch (m_functionData.GetFunctionType())
			{
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_TRAINING_BOOST:
					calendarEvent.SetNewTrainingBoostBarracksCost(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_BREWING_BOOST:
					calendarEvent.SetNewTrainingBoostSpellCost(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_BOOST:
					calendarEvent.AddBuildingBoost(GetDataParameter(0, LogicDataType.BUILDING), GetIntParameter(1));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_DISCOUNT:
					calendarEvent.AddDiscountedCombatItem(GetDataParameter(0, LogicDataType.CHARACTER), GetIntParameter(1));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_DISCOUNT:
					calendarEvent.AddDiscountedCombatItem(GetDataParameter(0, LogicDataType.SPELL), GetIntParameter(1));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_CLAN_XP_MULTIPLIER:
					calendarEvent.SetAllianceXpMultiplier(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_OFFER_BUNDLE:
					calendarEvent.AddEnabledData(GetDataParameter(0, LogicDataType.GEM_BUNDLE));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_STAR_BONUS_MULTIPLIER:
					calendarEvent.SetStarBonusMultiplier(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_TROOP:
					calendarEvent.AddEnabledData(GetDataParameter(0, LogicDataType.CHARACTER));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_SPELL:
					calendarEvent.AddEnabledData(GetDataParameter(0, LogicDataType.SPELL));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_TRAP:
					calendarEvent.AddEnabledData(GetDataParameter(0, LogicDataType.TRAP));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_TROOP:
					calendarEvent.AddUseTroop((LogicCombatItemData)GetDataParameter(0, LogicDataType.CHARACTER), GetIntParameter(1), GetIntParameter(2),
											  GetIntParameter(3), GetIntParameter(4));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_TARGETING_TOWN_HALL_LEVEL:
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_TARGETING_PURCHASED_DIAMONDS:
					Debugger.Warning("You should no longer target thru event functions.");
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_ENABLE_BILLING_PACKAGE:
					calendarEvent.AddEnabledData(GetDataParameter(0, LogicDataType.BILLING_PACKAGE));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_CHANGE_WORKER_LOOK:
					// TODO: Implement this (client).
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_TROOPS:
					calendarEvent.AddFreeCombatData((LogicCombatItemData)GetDataParameter(0, LogicDataType.CHARACTER), GetIntParameter(1));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_SPELLS:
					calendarEvent.AddFreeCombatData((LogicCombatItemData)GetDataParameter(0, LogicDataType.SPELL), GetIntParameter(1));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_HERO_HEALTH:
					if (GetDataParameter(0, LogicDataType.HERO) != null)
					{
						calendarEvent.AddFreeCombatData((LogicCombatItemData)GetDataParameter(0, LogicDataType.HERO), 1);
					}
					else
					{
						LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);

						for (int i = 0; i < table.GetItemCount(); i++)
						{
							calendarEvent.AddFreeCombatData((LogicCombatItemData)table.GetItemAt(i), 1);
						}
					}

					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_SIGN:
					// TODO: Implement this (client).
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_DESTROYED_SPAWN_UNIT:
					calendarEvent.AddBuildingSpawnUnits((LogicBuildingData)GetDataParameter(0, LogicDataType.BUILDING),
														(LogicCharacterData)GetDataParameter(1, LogicDataType.CHARACTER),
														GetIntParameter(2));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_SPELL:
					calendarEvent.AddUseTroop((LogicCombatItemData)GetDataParameter(0, LogicDataType.SPELL), GetIntParameter(1), GetIntParameter(2),
											  GetIntParameter(3), GetIntParameter(4));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER:
					calendarEvent.SetAllianceWarWinLootMultiplier(GetIntParameter(0));
					calendarEvent.SetAllianceWarDrawLootMultiplier(GetIntParameter(1));
					calendarEvent.SetAllianceWarLooseLootMultiplier(GetIntParameter(2));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_TROOP_GIVE_BOOSTER:
					AddUseTroopGiveBooster(calendarEvent, LogicDataType.CHARACTER);
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_USE_SPELL_GIVE_BOOSTER:
					AddUseTroopGiveBooster(calendarEvent, LogicDataType.SPELL);
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_TRAINING_TIME:
					calendarEvent.AddCombatItemTrainingTimePercent(GetDataParameter(0, LogicDataType.CHARACTER), GetIntParameter(1));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_BREWING_TIME:
					calendarEvent.AddCombatItemTrainingTimePercent(GetDataParameter(0, LogicDataType.SPELL), GetIntParameter(1));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_TROOP_TRAINING_TIME_ALL:
					calendarEvent.SetTroopTrainingTimePercent(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_SPELL_BREWING_TIME_ALL:
					calendarEvent.SetSpellBrewingTimePercent(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_HERO_HEAL_TIME:
					calendarEvent.SetHeroHealTimePercent(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDER_BASE_STAR_BONUS_MULTIPLIER:
					calendarEvent.SetBuilderBaseStarBonusMultiplier(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_COST:
					LogicData buildingData = GetDataParameter(0, LogicDataType.BUILDING);

					calendarEvent.AddOverridenBuildingCost(buildingData, GetIntParameter(1));
					calendarEvent.SetBuildNumberForOverridenBuildingCost(buildingData, GetIntParameter(3));
					calendarEvent.AddOverridenBuildingResource(buildingData, (LogicResourceData)GetDataParameter(2, LogicDataType.RESOURCE));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_CLAN_WAR_LOOT_MULTIPLIER_ORE:
					calendarEvent.SetAllianceWarWinOreMultiplier(GetIntParameter(0));
					calendarEvent.SetAllianceWarDrawOreMultiplier(GetIntParameter(1));
					calendarEvent.SetAllianceWarLooseOreMultiplier(GetIntParameter(2));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_GIVE_FREE_SUPER_LICENCE:
					calendarEvent.AddFreeSuperLicence((LogicSuperLicenceData)GetDataParameter(0, LogicDataType.SUPER_LICENCE));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_BUILDING_UPGRADE_TIME_DISCOUNT:
					calendarEvent.SetBuilderUpgradeTimeDiscount(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_LAB_RESEARCH_TIME_DISCOUNT:
					calendarEvent.SetLabResearchTimeDiscount(GetIntParameter(0));
					break;
				case LogicCalendarEventFunctionData.FUNCTION_TYPE_BONUS_MULTIPLAYER_TROOPS:
					calendarEvent.AddBonusMultiplayerTroops((LogicCharacterData)GetDataParameter(0, LogicDataType.CHARACTER), GetIntParameter(1),
															GetIntParameter(2) - 1, GetIntParameter(3) - 1);
					break;
				default:
					Debugger.Warning(string.Format("Unknown function type: {0}.", m_functionData.GetFunctionType()));
					break;
			}
		}

		private void AddUseTroopGiveBooster(LogicCalendarEvent calendarEvent, LogicDataType dataType)
		{
			calendarEvent.AddUseTroop((LogicCombatItemData)GetDataParameter(0, dataType), GetIntParameter(1), GetIntParameter(2), GetIntParameter(3),
									  GetIntParameter(4), (LogicBoosterData)GetDataParameter(5, LogicDataType.BOOSTER), GetIntParameter(6));
		}

		public LogicData GetDataParameter(int idx, LogicDataType tableIdx)
		{
			if (IsValidParameter(idx))
			{
				if (!LogicStringUtil.IsInteger(m_parameters[idx]))
				{
					m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(idx),
													  string.Format("Invalid global id: {0}.", m_parameters[idx]));
					return null;
				}

				int value = LogicStringUtil.ConvertToInt(m_parameters[idx]);

				if (value != 0)
				{
					LogicData data = LogicDataTables.GetDataById(value, tableIdx);

					if (data != null)
					{
						return data;
					}

					m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(idx),
														string.Format("Unable to find data by id {0} from tableId {1}.", value, tableIdx));
				}
				else
				{
					m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(idx),
														string.Format("Expected globalId got {0}.", value));
				}
			}

			return null;
		}

		public int GetIntParameter(int idx)
		{
			if (IsValidParameter(idx))
			{
				if (!LogicStringUtil.IsInteger(m_parameters[idx]))
				{
					m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(idx),
													  string.Format("Invalid integer: {0}.", m_parameters[idx]));
					return 0;
				}

				int value = LogicStringUtil.ConvertToInt(m_parameters[idx]);
				int minValue = m_functionData.GetMinValue(idx);
				int maxValue = m_functionData.GetMaxValue(idx);

				if (value < minValue || value > maxValue)
				{
					m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(idx),
														string.Format("Value {0} is not between {1} and {2}.", value, minValue, maxValue));
					return minValue;
				}

				return value;
			}

			return 0;
		}

		public bool GetBoolParameter(int index)
		{
			if (IsValidParameter(index))
			{
				string value = m_parameters[index];

				if (!value.Equals("true", StringComparison.InvariantCultureIgnoreCase))
				{
					if (!value.Equals("false", StringComparison.InvariantCultureIgnoreCase))
					{
						m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(index), string.Format("Invalid boolean value {0}.", value));
					}

					return false;
				}

				return true;
			}

			return false;
		}

		public string GetStringParameter(int index)
		{
			if (IsValidParameter(index))
			{
				return m_parameters[index];
			}

			return string.Empty;
		}

		public bool IsValidParameter(int idx)
		{
			if (m_parameters.Size() <= idx)
			{
				m_errorHandler.ErrorFunction(m_calendarEvent, this, m_functionData.GetParameterName(idx), "Parameter has not been defined.");
			}
			else
			{
				if (idx >= 0)
				{
					return true;
				}

				m_errorHandler.ErrorFunction(m_calendarEvent, this, "Got negative parameter index");
			}

			return false;
		}

		public string GetName()
		{
			return m_functionData != null ? m_functionData.GetName() : "<null>";
		}

		public LogicArrayList<string> GetParameters()
		{
			return m_parameters;
		}
	}
}