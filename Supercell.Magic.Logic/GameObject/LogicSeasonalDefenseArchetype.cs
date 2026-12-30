using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	/// <summary>v17.360.13 LogicSeasonalDefenseArchetype: one defense of the platform, made of modules.</summary>
	public class LogicSeasonalDefenseArchetype
	{
		private readonly LogicGameObject m_parent;
		private LogicSeasonalDefenseArchetypeData m_archetypeData;
		private readonly LogicArrayList<LogicSeasonalDefenseModule> m_modules;

		public LogicSeasonalDefenseArchetype(LogicGameObject parent)
		{
			m_parent = parent;
			m_modules = new LogicArrayList<LogicSeasonalDefenseModule>();
		}

		public LogicSeasonalDefenseArchetype(LogicGameObject parent, LogicSeasonalDefenseArchetypeData data) : this(parent)
		{
			m_archetypeData = data;

			for (int i = 0; i < data.GetModules().Size(); i++)
			{
				m_modules.Add(new LogicSeasonalDefenseModule(parent, data.GetModules()[i], 0));
			}

			parent.GetSpecialAbilityComponent()?.AddSpecialAbility(data.GetSpecialAbility(), 0);
		}

		public void Destruct()
		{
			for (int i = 0; i < m_modules.Size(); i++)
			{
				m_modules[i].Destruct();
			}

			m_modules.Clear();

			if (m_archetypeData != null)
			{
				m_parent.GetSpecialAbilityComponent()?.RemoveSpecialAbility(GetSpecialAbility());
			}
		}

		public LogicSeasonalDefenseArchetypeData GetData()
		{
			return m_archetypeData;
		}

		public LogicSpecialAbilityData GetSpecialAbility()
		{
			return m_archetypeData.GetSpecialAbility();
		}

		public LogicArrayList<LogicSeasonalDefenseModule> GetModules()
		{
			return m_modules;
		}

		public LogicSeasonalDefenseModule GetLogicModule(LogicSeasonalDefenseModuleData data)
		{
			for (int i = 0; i < m_modules.Size(); i++)
			{
				if (m_modules[i].GetData() == data)
				{
					return m_modules[i];
				}
			}

			return null;
		}

		public LogicSeasonalDefenseModule GetUpgradingModule()
		{
			for (int i = 0; i < m_modules.Size(); i++)
			{
				if (m_modules[i].IsUpgrading())
				{
					return m_modules[i];
				}
			}

			return null;
		}

		public bool IsUpgrading()
		{
			return GetUpgradingModule() != null;
		}

		/// <summary>Switches the abilities of the archetype and of its modules on or off.</summary>
		public void SetActive(bool active)
		{
			// v17.360.13 LogicSeasonalDefenseArchetype::setActive (0x100B21688)
			m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(GetSpecialAbility())?.SetActivatedFromGameSystem(active);

			for (int i = 0; i < m_modules.Size(); i++)
			{
				m_modules[i].SetActive(active);
			}
		}

		public void RefreshAbilityLevel()
		{
			LogicSpecialAbility ability = m_parent.GetSpecialAbilityComponent()?.GetSpecialAbility(GetSpecialAbility());

			if (ability != null)
			{
				ability.SetLevel(GetLevel());
				bool active = ability.IsActive();
				ability.SetActivatedFromGameSystem(false);
				ability.SetActivatedFromGameSystem(active);
			}
		}

		public void FinishUpgrading(LogicSeasonalDefenseModuleData data)
		{
			GetLogicModule(data).FinishUpgrading();
			RefreshAbilityLevel();
		}

		public int GetModulesTotalLevel()
		{
			int totalLevel = 0;

			for (int i = 0; i < m_modules.Size(); i++)
			{
				totalLevel += m_modules[i].GetLevel();
			}

			return totalLevel;
		}

		public int GetLevel()
		{
			LogicArrayList<int> thresholds = m_archetypeData.GetTotalModuleLevelThresholds();
			int totalLevel = GetModulesTotalLevel();
			int level = 0;

			for (int i = 0; i < thresholds.Size(); i++)
			{
				if (totalLevel >= thresholds[i])
				{
					level = i + 1;
				}
			}

			return level;
		}

		public void Tick()
		{
			for (int i = 0; i < m_modules.Size(); i++)
			{
				m_modules[i].Tick();
			}
		}

		public void FastForward(int secs)
		{
			for (int i = 0; i < m_modules.Size(); i++)
			{
				m_modules[i].FastForward(secs);
			}
		}

		public void LoadingFinished()
		{
			m_parent.GetSpecialAbilityComponent()?.AddSpecialAbility(GetSpecialAbility(), 0);

			for (int i = 0; i < m_modules.Size(); i++)
			{
				m_modules[i].LoadingFinished();
			}
		}

		public LogicJSONObject Save(bool snapshot)
		{
			LogicJSONObject jsonObject = new LogicJSONObject();
			LogicJSONArray moduleArray = new LogicJSONArray(m_modules.Size());

			for (int i = 0; i < m_modules.Size(); i++)
			{
				moduleArray.Add(snapshot ? m_modules[i].SaveToSnapshot() : m_modules[i].Save());
			}

			jsonObject.Put("m_pArchetypeData", new LogicJSONNumber(m_archetypeData.GetGlobalID()));

			if (m_modules.Size() > 0)
			{
				jsonObject.Put("m_modules", moduleArray);
			}

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			LoadArchetypeData(jsonObject);
			LoadModules(jsonObject, false);
		}

		public void LoadFromSnapshot(LogicJSONObject jsonObject)
		{
			LoadArchetypeData(jsonObject);
			LoadModules(jsonObject, true);
		}

		private void LoadArchetypeData(LogicJSONObject jsonObject)
		{
			// load and loadSnapShot (0x100B220D4, 0x100B22524) detach the archetype before its modules.
			if (m_archetypeData != null)
			{
				m_parent.GetSpecialAbilityComponent()?.RemoveSpecialAbility(GetSpecialAbility());
			}

			for (int i = 0; i < m_modules.Size(); i++)
			{
				m_modules[i].Destruct();
			}

			m_modules.Clear();
			m_archetypeData = (LogicSeasonalDefenseArchetypeData)LogicJSONHelper.GetDataFromObject(
				jsonObject, "m_pArchetypeData", LogicDataType.SEASONAL_DEFENSE_ARCHETYPE, null);
		}

		private void LoadModules(LogicJSONObject jsonObject, bool snapshot)
		{
			LogicJSONArray moduleArray = jsonObject.GetJSONArray("m_modules");

			for (int i = 0; moduleArray != null && i < moduleArray.Size(); i++)
			{
				LogicJSONObject moduleObject = moduleArray.Get(i) as LogicJSONObject;
				LogicJSONObject slotObject = moduleObject?.GetJSONObject("slot");

				if (LogicJSONHelper.GetDataFromObject(slotObject, "id", LogicDataType.SEASONAL_DEFENSE_MODULE, null) is LogicSeasonalDefenseModuleData)
				{
					LogicSeasonalDefenseModule module = new LogicSeasonalDefenseModule(m_parent);

					if (snapshot)
					{
						module.LoadFromSnapshot(moduleObject);
					}
					else
					{
						module.Load(moduleObject);
					}

					m_modules.Add(module);
				}
			}
		}
	}
}