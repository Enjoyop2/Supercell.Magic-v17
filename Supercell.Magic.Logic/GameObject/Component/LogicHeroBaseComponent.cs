using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	public sealed class LogicHeroBaseComponent : LogicComponent
	{
		public const int PATROL_PATHS = 8;

		private LogicTimer m_timer;
		private LogicArrayList<LogicVector2> m_patrolPath;

		private readonly LogicHeroTickDataHelper m_tickDataHelper;
		private LogicHeroData m_hero;

		private int i_upgLevel;

		private bool b_sharedHeroCombatData;

		public LogicHeroBaseComponent(LogicGameObject gameObject, LogicHeroData data) : base(gameObject)
		{
			m_hero = data;
			m_tickDataHelper = new LogicHeroTickDataHelper();
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_timer != null)
			{
				m_timer.Destruct();
				m_timer = null;
			}
		}

		public override void Tick()
		{
			LogicBuilding building = (LogicBuilding)m_parent;

			LogicGamePlayUtil.TickHeroVariables(building, m_tickDataHelper);

			if (LogicGamePlayUtil.ApplyHeroVariables(building, m_timer, m_hero, m_tickDataHelper))
			{
				FinishUpgrading();
			}
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.HERO_BASE;
		}

		public void FinishUpgrading()
		{
			if (m_timer != null)
			{
				LogicGamePlayUtil.FinishHeroUpgrade((LogicBuilding)m_parent, m_parent, m_hero, i_upgLevel);

				m_timer.Destruct();
				m_timer = null;
			}
		}

		public int GetUpgradeLevel()
		{
			return m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(m_hero);
		}

		public bool IsUpgrading()
		{
			return m_timer != null;
		}

		public LogicTimer GetUpgradeTimer()
		{
			return m_timer;
		}

		public int GetRemainingUpgradeSeconds()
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

		public int GetTotalSeconds()
		{
			if (m_timer != null)
			{
				return m_hero.GetUpgradeTime(m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(m_hero), m_parent.GetLevel());
			}

			return 0;
		}

		public LogicHeroData GetHeroData()
		{
			return m_hero;
		}

		public void SetSharedHeroCombatData(bool value)
		{
			b_sharedHeroCombatData = value;
		}

		public override void Save(LogicJSONObject root, int villageType)
		{
			LogicJSONObject heroObject = new LogicJSONObject();
			heroObject.Put("hero_global_id", new LogicJSONNumber(m_hero.GetGlobalID()));
			root.Put("hero", heroObject);

			if (m_timer != null)
			{
				LogicJSONObject jsonObject = new LogicJSONObject();

				jsonObject.Put("level", new LogicJSONNumber(i_upgLevel));
				jsonObject.Put("t", new LogicJSONNumber(m_timer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime())));

				if (m_timer.GetEndTimestamp() != -1)
				{
					jsonObject.Put("t_end", new LogicJSONNumber(m_timer.GetEndTimestamp()));
				}

				if (m_timer.GetFastForward() > 0)
				{
					jsonObject.Put("t_ff", new LogicJSONNumber(m_timer.GetFastForward()));
				}

				root.Put("hero_upg", jsonObject);
			}
		}

		public override void SaveToSnapshot(LogicJSONObject root, int layoutId, bool saveState = false)
		{
			if (m_hero != null)
			{
				LogicJSONObject heroObject = new LogicJSONObject();

				heroObject.Put("hero_global_id", new LogicJSONNumber(m_hero.GetGlobalID()));
				root.Put("hero", heroObject);
			}

			if (m_timer != null && m_hero != null)
			{
				LogicJSONObject jsonObject = new LogicJSONObject();

				jsonObject.Put("level", new LogicJSONNumber(i_upgLevel));
				jsonObject.Put("t", new LogicJSONNumber(0));

				root.Put("hero_upg", jsonObject);
			}
		}

		public override void Load(LogicJSONObject root)
		{
			if (m_timer != null)
			{
				m_timer.Destruct();
				m_timer = null;
			}

			LogicJSONObject heroObject = root.GetJSONObject("hero");

			if (heroObject != null)
			{
				m_hero = (LogicHeroData)LogicDataTables.GetDataById(LogicJSONHelper.GetInt(heroObject, "hero_global_id", 0), LogicDataType.HERO) ?? m_hero;
			}

			LogicJSONObject jsonObject = root.GetJSONObject("hero_upg");

			if (jsonObject != null)
			{
				LogicJSONNumber levelObject = jsonObject.GetJSONNumber("level");
				LogicJSONNumber timerObject = jsonObject.GetJSONNumber("t");
				LogicJSONNumber timerEndObject = jsonObject.GetJSONNumber("t_end");
				LogicJSONNumber timerFastForwardObject = jsonObject.GetJSONNumber("t_ff");

				if (levelObject != null)
				{
					i_upgLevel = levelObject.GetIntValue();
				}

				if (timerObject != null)
				{
					m_timer = new LogicTimer();
					m_timer.StartTimer(timerObject.GetIntValue(), m_parent.GetLevel().GetLogicTime(), false, -1);

					if (timerEndObject != null)
					{
						m_timer.SetEndTimestamp(timerEndObject.GetIntValue());
					}

					if (timerFastForwardObject != null)
					{
						m_timer.SetFastForward(timerFastForwardObject.GetIntValue());
					}

					m_parent.SetWorkerId(LogicJSONHelper.GetInt(root, "worker_id", 0));
					m_parent.SetTempWorker(LogicJSONHelper.GetBool(root, "temp_worker"));
					m_parent.GetLevel().GetWorkerManagerById(m_parent.GetVillageType()).AllocateWorker(m_parent);
				}
			}
		}

		public override void LoadFromSnapshot(LogicJSONObject root, bool loadState = false)
		{
			if (m_timer != null)
			{
				m_timer.Destruct();
				m_timer = null;
			}

			LogicJSONNumber heroGlobalId = root.GetJSONObject("hero")?.GetJSONNumber("hero_global_id");

			if (heroGlobalId != null)
			{
				LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

				for (int i = 0; i < heroTable.GetItemCount(); i++)
				{
					if (heroTable.GetItemAt(i).GetGlobalID() == heroGlobalId.GetIntValue())
					{
						m_hero = (LogicHeroData)heroTable.GetItemAt(i);
						break;
					}
				}
			}

			LogicJSONObject jsonObject = root.GetJSONObject("hero_upg");

			if (jsonObject != null)
			{
				LogicJSONNumber levelObject = jsonObject.GetJSONNumber("level");

				if (levelObject != null)
				{
					i_upgLevel = levelObject.GetIntValue();
				}
			}
		}

		public override void LoadingFinished()
		{
			if (m_parent.GetLevel().IsInCombatState())
			{
				if (m_parent.GetVillageType() == m_parent.GetLevel().GetVillageType())
				{
					if (m_parent.GetLevel().GetVillageType() == m_parent.GetVillageType())
					{
						m_patrolPath = LogicHeroBaseComponent.CreatePatrolPath(m_hero, m_parent);
					}
				}
			}

			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();
			LogicBuilding building = (LogicBuilding)m_parent;

			LogicGamePlayUtil.LoadingFinishedForHero(building, m_timer, m_hero, m_hero.GetUpgradeTime(homeOwnerAvatar.GetUnitUpgradeLevel(m_hero), m_parent.GetLevel()),
													 !building.IsLocked());

			if (homeOwnerAvatar.GetHeroState(m_hero) == 3)
			{
				if (m_parent.GetLevel().IsInCombatState())
				{
					if (!b_sharedHeroCombatData && !m_hero.HasNoDefence() && !m_parent.GetLevel().GetValue1216())
					{
						if (m_parent.GetVillageType() == m_parent.GetLevel().GetVillageType())
						{
							LogicHeroBaseComponent.AddDefendingHero(m_parent.GetLevel(), m_patrolPath, m_hero, m_parent);
						}
					}
				}
			}
		}

		public override void FastForwardTime(int time)
		{
			LogicBuilding building = (LogicBuilding)m_parent;

			LogicGamePlayUtil.ApplyHeroFastForwardVariables(building, m_timer, m_hero, LogicGamePlayUtil.CalcHeroFastForwardVariables(building, time));
		}

		public LogicArrayList<LogicVector2> GetPatrolPath()
		{
			return m_patrolPath;
		}

		/// <summary>The hero goes on at the nearest point of the new path.</summary>
		public void RefreshPatrolPath()
		{
			m_patrolPath = m_parent.GetLevel().IsInCombatState() ? LogicHeroBaseComponent.CreatePatrolPath(m_hero, m_parent) : null;

			LogicArrayList<LogicGameObject> characters = m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicCharacter character = (LogicCharacter)characters[i];

				if (character.GetData() == m_hero)
				{
					LogicMovementComponent movementComponent = character.GetMovementComponent();
					LogicVector2 point = m_patrolPath[movementComponent.GetClosestPatrolPoint(character.GetX(), character.GetY(), m_patrolPath)];

					character.SetInitialPosition(point.m_x, point.m_y);
					movementComponent.GetMovementSystem().ClearPath();
					return;
				}
			}
		}

		/// <summary>The points around a hero altar or a hero flag that its hero walks to in turn.</summary>
		public static LogicArrayList<LogicVector2> CreatePatrolPath(LogicHeroData hero, LogicGameObject gameObject)
		{
			int parentWidth = gameObject.GetWidthInTiles() << 8;
			int parentHeight = gameObject.GetHeightInTiles() << 8;
			int patrolRadius = hero.GetPatrolRadius();

			if (patrolRadius * patrolRadius >= parentWidth * parentWidth + parentHeight * parentHeight)
			{
				LogicVector2 tmp1 = new LogicVector2();
				LogicVector2 tmp2 = new LogicVector2();
				LogicVector2 tmp3 = new LogicVector2();
				LogicVector2 tmp4 = new LogicVector2();

				int parentMidX = gameObject.GetMidX();
				int parentMidY = gameObject.GetMidY();

				tmp2.Set(parentMidX, parentMidY);

				LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(LogicHeroBaseComponent.PATROL_PATHS);

				for (int i = 0, j = 22; i < LogicHeroBaseComponent.PATROL_PATHS; i++, j += 45)
				{
					tmp1.Set(parentMidX + LogicMath.Cos(j, patrolRadius), parentMidY + LogicMath.Sin(j, patrolRadius));
					LogicHeroBaseComponent.FindPoint(gameObject.GetTileMap(), tmp3, tmp2, tmp1, tmp4);
					wayPoints.Add(new LogicVector2(tmp4.m_x, tmp4.m_y));
				}

				tmp1.Destruct();
				tmp2.Destruct();
				tmp3.Destruct();
				tmp4.Destruct();

				return wayPoints;
			}
			else
			{
				int startX = gameObject.GetX() + (gameObject.GetWidthInTiles() << 9) - 128;
				int startY = gameObject.GetY() + (gameObject.GetWidthInTiles() << 9) - 128;
				int endX = gameObject.GetX() + 128;
				int endY = gameObject.GetY() + 128;

				LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(4);

				wayPoints.Add(new LogicVector2(startX, startY));
				wayPoints.Add(new LogicVector2(endX, startY));
				wayPoints.Add(new LogicVector2(endX, endY));
				wayPoints.Add(new LogicVector2(startX, endY));

				return wayPoints;
			}
		}

		/// <summary>v17.360.13 LogicHeroBaseComponent::addDefendingHero (0x100B5B0F4)</summary>
		public static LogicCharacter AddDefendingHero(LogicLevel level, LogicArrayList<LogicVector2> patrolPath, LogicHeroData heroData, LogicGameObject gameObject)
		{
			if (level == null || patrolPath == null || heroData == null || gameObject == null)
			{
				return null;
			}

			LogicAvatar visitorAvatar = level.GetVisitorAvatar();
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			int randomPatrolPoint = visitorAvatar != null && !homeOwnerAvatar.IsNpcAvatar() && !level.IsNpcReplay()
				? (int)(((visitorAvatar.GetResourceCount(LogicDataTables.GetGoldData()) + 10 * heroData.GetGlobalID()) & 0x7FFFFFFFu) % patrolPath.Size())
				: 0;
			int upgLevel = homeOwnerAvatar.GetUnitUpgradeLevelWithBooster(heroData);
			int heroHitpoints = heroData.GetHeroHitpoints(homeOwnerAvatar.GetHeroRegenerationSecondsLeft(heroData, true), upgLevel);

			if (!heroData.HasEnoughHealthForDefence(heroHitpoints, upgLevel))
			{
				return null;
			}

			LogicVector2 patrolPoint = patrolPath[randomPatrolPoint];
			LogicCharacter hero = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(heroData, level, gameObject.GetVillageType(), gameObject.GetStage());

			hero.GetMovementComponent().SetBaseBuilding(gameObject);
			hero.GetHitpointComponent().SetTeam(1);
			hero.SetUpgradeLevel(upgLevel);
			hero.GetHitpointComponent().SetHitpoints(heroHitpoints);

			hero.SetInitialPosition(patrolPoint.m_x, patrolPoint.m_y);

			gameObject.GetGameObjectManager().AddGameObject(hero, -1);

			hero.GetCombatComponent().SetSearchRadius(heroData.GetMaxSearchRadiusForDefender() / 512);

			if (LogicDataTables.GetGlobals().EnableDefendingAllianceTroopJump())
			{
				hero.GetMovementComponent().EnableJump(3600000);
			}

			return hero;
		}

		public bool SpeedUpUpgrade(int costType)
		{
			if (m_timer == null || !LogicGamePlayUtil.SpeedUpHeroUpgrade((LogicBuilding)m_parent, m_hero, costType, GetRemainingUpgradeSeconds()))
			{
				return false;
			}

			FinishUpgrading();
			return true;
		}

		public void CancelUpgrade()
		{
			if (m_timer != null)
			{
				LogicGamePlayUtil.CancelHeroUpgrade((LogicBuilding)m_parent, m_parent, m_hero);

				m_timer.Destruct();
				m_timer = null;
			}
			else
			{
				Debugger.Warning("LogicHeroBaseComponent::cancelUpgrade called even upgrade is not on going!");
			}
		}

		public bool CanStartUpgrading(bool callListener)
		{
			// Home village heroes are upgraded in the Hero Hall.
			if (m_parent.GetVillageType() != 0 && m_timer == null)
			{
				if (!IsMaxLevel())
				{
					LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

					int requiredTownHallLevel = m_hero.GetRequiredTownHallLevel(homeOwnerAvatar.GetUnitUpgradeLevel(m_hero) + 1);
					int townHallLevel = m_parent.GetLevel().GetTownHallLevel(m_parent.GetVillageType());

					if (townHallLevel >= requiredTownHallLevel)
					{
						return true;
					}
				}
			}

			return false;
		}

		public void StartUpgrading()
		{
			if (CanStartUpgrading(true))
			{
				int upgradeLevel = m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(m_hero);

				m_timer = LogicGamePlayUtil.StartHeroUpgrade((LogicBuilding)m_parent, m_parent, m_hero, m_hero.GetUpgradeTime(upgradeLevel, m_parent.GetLevel()));
				i_upgLevel = upgradeLevel + 1;
			}
		}

		public bool IsMaxLevel()
		{
			return m_parent.GetLevel().GetHomeOwnerAvatar().GetUnitUpgradeLevel(m_hero) >= m_hero.GetUpgradeLevelCount() - 1;
		}

		public bool SetSleep(bool enabled)
		{
			if (LogicDataTables.GetGlobals().HeroDefenceAutoHeal())
			{
				return false;
			}

			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

			if (homeOwnerAvatar.GetHeroState(m_hero) != (enabled ? 3 : 2))
			{
				return false;
			}

			int newState = enabled ? 2 : 3;

			homeOwnerAvatar.SetHeroState(m_hero, newState);
			homeOwnerAvatar.GetChangeListener().CommodityCountChanged(2, m_hero, newState);
			return true;
		}

		public bool SetHeroMode(int mode)
		{
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

			if (homeOwnerAvatar.GetHeroMode(m_hero) == mode)
			{
				return false;
			}

			homeOwnerAvatar.SetHeroMode(m_hero, mode);
			homeOwnerAvatar.GetChangeListener().CommodityCountChanged(3, m_hero, mode);

			return true;
		}

		public static bool FindPoint(LogicTileMap tileMap, LogicVector2 pos1, LogicVector2 pos2, LogicVector2 pos3, LogicVector2 pos4)
		{
			pos1.Set(pos2.m_x, pos2.m_y);
			pos1.Substract(pos3);

			int length = pos1.GetLength();

			pos1.m_x = (pos1.m_x << 7) / length;
			pos1.m_y = (pos1.m_y << 7) / length;

			pos4.Set(pos3.m_x, pos3.m_y);

			int radius = LogicMath.Clamp(length / 128, 10, 25);

			for (int i = 0; i < radius; i++)
			{
				if (tileMap.IsPassablePathFinder(pos4.m_x >> 8, pos4.m_y >> 8))
				{
					pos4.m_x = (int)((pos4.m_x & 0xFFFFFF00) | 128);
					pos4.m_y = (int)((pos4.m_y & 0xFFFFFF00) | 128);

					return true;
				}

				pos4.Add(pos1);
			}

			return false;
		}
	}
}