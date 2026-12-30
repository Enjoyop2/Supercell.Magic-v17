using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	/// <summary>v17.360.13 LogicHeroFlag: where a hero stands when it defends the village.</summary>
	public class LogicHeroFlag : LogicGameObject
	{
		private readonly LogicHeroData[] m_defendingHero;
		private readonly LogicHeroData[] m_defendingHeroDraft;
		private LogicArrayList<LogicVector2> m_patrolPath;

		public LogicHeroFlag(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
		{
			AddComponent(new LogicLayoutComponent(this));

			m_defendingHero = new LogicHeroData[LogicLevel.LAYOUT_COUNT];
			m_defendingHeroDraft = new LogicHeroData[LogicLevel.LAYOUT_COUNT];
		}

		public LogicHeroFlagData GetHeroFlagData()
		{
			return (LogicHeroFlagData)m_data;
		}

		/// <summary>The hero that defends in a layout, or in its draft.</summary>
		public LogicHeroData GetDefendingHero(int layout, bool draft)
		{
			return draft ? m_defendingHeroDraft[layout] : m_defendingHero[layout];
		}

		public void SetDefendingHero(LogicHeroData hero, int layout, bool draft)
		{
			(draft ? m_defendingHeroDraft : m_defendingHero)[layout] = hero;
			m_listener.RefreshState();
		}

		public LogicArrayList<LogicVector2> GetPatrolPath()
		{
			return m_patrolPath;
		}

		/// <summary>Takes over the hero that is already on the map, at the nearest point of the flag's path.</summary>
		public void RefreshPatrolPath()
		{
			LogicHeroData hero = GetDefendingHero(m_level.GetActiveLayout(m_villageType), false);
			LogicArrayList<LogicGameObject> characters = GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

			if (hero == null)
			{
				return;
			}

			m_patrolPath = LogicHeroBaseComponent.CreatePatrolPath(hero, this);

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicCharacter character = (LogicCharacter)characters[i];

				if (character.GetData() == hero)
				{
					LogicMovementComponent movementComponent = character.GetMovementComponent();
					LogicVector2 point = m_patrolPath[movementComponent.GetClosestPatrolPoint(character.GetX(), character.GetY(), m_patrolPath)];

					movementComponent.SetBaseBuilding(this);
					character.SetInitialPosition(point.m_x, point.m_y);
					movementComponent.GetMovementSystem().ClearPath();
					return;
				}
			}
		}

		/// <summary>A flag without a hero gets the first unlocked home hero that no other flag has in the layout.</summary>
		public void SetInitialHero(bool draft, int layout)
		{
			if (GetDefendingHero(layout, draft) != null)
			{
				return;
			}

			LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);
			LogicArrayList<LogicGameObject> flags = m_level.GetGameObjectManager().GetGameObjects(LogicGameObjectType.HERO_FLAG);

			for (int i = 0; i < table.GetItemCount(); i++)
			{
				LogicHeroData hero = (LogicHeroData)table.GetItemAt(i);

				if (hero.GetVillageType() == 0 && m_level.GetPlayerAvatar().GetHeroState(hero) != 0)
				{
					bool taken = false;

					for (int j = 0; j < flags.Size(); j++)
					{
						taken |= ((LogicHeroFlag)flags[j]).GetDefendingHero(layout, draft) == hero;
					}

					if (!taken)
					{
						SetDefendingHero(hero, layout, draft);
						return;
					}
				}
			}
		}

		public override LogicGameObjectType GetGameObjectType()
		{
			return LogicGameObjectType.HERO_FLAG;
		}

		public override int GetWidthInTiles()
		{
			return GetHeroFlagData().GetWidth();
		}

		public override int GetHeightInTiles()
		{
			return GetHeroFlagData().GetHeight();
		}

		public override int PassableSubtilesAtEdge()
		{
			return GetHeroFlagData().GetPassableSubtilesAtEdge();
		}

		public override bool IsPassable()
		{
			return false;
		}

		public override bool IsUnbuildable()
		{
			return true;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LoadCommon(jsonObject);
			base.Load(jsonObject);
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			LoadCommon(jsonObject);
			base.LoadFromSnapshot(jsonObject, loadState);
		}

		public override void LoadingFinished()
		{
			LogicHeroData hero = GetDefendingHero(m_level.GetActiveLayout(m_villageType), false);

			if (hero != null && m_level.IsInCombatState() && m_villageType == m_level.GetVillageType())
			{
				m_patrolPath = LogicHeroBaseComponent.CreatePatrolPath(hero, this);

				// The heroes of goblins have no state.
				if ((m_level.GetMatchType() == 2 || m_level.GetMatchType() == 3 && m_level.GetAllowDirectHeroControls() ||
					 m_level.GetHomeOwnerAvatar().GetHeroState(hero) == 3) && !m_level.GetValue1216())
				{
					LogicHeroBaseComponent.AddDefendingHero(m_level, m_patrolPath, hero, this);
				}
			}

			base.LoadingFinished();
		}

		/// <summary>A draft without its own hero has the hero of the layout.</summary>
		private void LoadCommon(LogicJSONObject jsonObject)
		{
			for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
			{
				m_defendingHero[i] = LoadHero(jsonObject, i, false);
				m_defendingHeroDraft[i] = LoadHero(jsonObject, i, true) ?? m_defendingHero[i];
			}
		}

		private LogicHeroData LoadHero(LogicJSONObject jsonObject, int layout, bool draft)
		{
			LogicJSONNumber number = jsonObject.GetJSONNumber(GetLayoutComponent().GetHeroVariableName(layout, draft));
			return number != null ? (LogicHeroData)LogicDataTables.GetDataById(number.GetIntValue(), LogicDataType.HERO) : null;
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			SaveHeroes(jsonObject, false);
			SaveHeroes(jsonObject, true);

			base.Save(jsonObject, villageType);
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			LogicHeroData hero = GetDefendingHero(layoutId, false);

			if (hero != null)
			{
				jsonObject.Put(GetLayoutComponent().GetHeroVariableName(0, false), new LogicJSONNumber(hero.GetGlobalID()));
			}

			base.SaveToSnapshot(jsonObject, layoutId, saveState);
		}

		private void SaveHeroes(LogicJSONObject jsonObject, bool draft)
		{
			for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
			{
				LogicHeroData hero = GetDefendingHero(i, draft);

				if (hero != null && !m_level.IsLayoutLocked(i))
				{
					jsonObject.Put(GetLayoutComponent().GetHeroVariableName(i, draft), new LogicJSONNumber(hero.GetGlobalID()));
				}
			}
		}
	}
}