using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Battle;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject.Component
{
	public sealed class LogicBunkerComponent : LogicUnitStorageComponent
	{
		public const int PATROL_PATHS = 16;

		private readonly LogicGameObjectFilter m_filter;
		private LogicTimer m_requestCooldownTimer;
		private LogicTimer m_clanMailCooldownTimer;
		private LogicTimer m_replayShareCooldownTimer;
		private LogicTimer m_elderKickCooldownTimer;
		private LogicTimer m_challengeCooldownTimer;
		private LogicTimer m_arrangeWarCooldownTimer;
		private LogicArrayList<LogicVector2> m_patrolPath;

		private int i_team;
		private int i_mode;
		private int i_updateAvatarCooldown;
		private int i_bunkerSearchTime;
		private int i_troopSpawnOffset;
		private int i_unloadSpeed;
		private int i_value92;
		private int i_value120;

		private bool b_value184;
		private bool b_value185;
		private bool b_value186;
		private bool b_value187;

		public LogicBunkerComponent(LogicGameObject gameObject, int capacity) : base(gameObject, capacity)
		{
			i_team = 1;
			i_mode = 1;

			m_filter = new LogicGameObjectFilter();
			m_filter.AddGameObjectType(LogicGameObjectType.CHARACTER);
			m_filter.PassEnemyOnly(gameObject);

			i_unloadSpeed = -1;
			b_value185 = true;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_filter.Destruct();
			m_patrolPath = null;

			m_requestCooldownTimer = null;
			m_clanMailCooldownTimer = null;
			m_replayShareCooldownTimer = null;
			m_elderKickCooldownTimer = null;
			m_challengeCooldownTimer = null;
			m_arrangeWarCooldownTimer = null;
		}

		/// <summary>The time until the next troop comes out.</summary>
		public void SetBunkerSearchTime(int value)
		{
			i_bunkerSearchTime = value;
		}

		/// <summary>The time between two troops, 0 for the one from the globals.</summary>
		public void SetValue92(int value)
		{
			i_value92 = value;
		}

		/// <summary>How far from the middle of the object the troops come out, 0 for its edge.</summary>
		public void SetValue120(int value)
		{
			i_value120 = value;
		}

		/// <summary>Whether the units are troops of a clan castle.</summary>
		public void SetValue185(bool value)
		{
			b_value185 = value;
		}

		/// <summary>Whether the troops come out at the position of the object itself.</summary>
		public void SetValue186(bool value)
		{
			b_value186 = value;
		}

		/// <summary>Whether the units are in the order in which they come out.</summary>
		public void SetValue187(bool value)
		{
			b_value187 = value;
		}

		public int GetTeam()
		{
			return i_team;
		}

		public void SetTeam(int value)
		{
			i_team = value;
		}

		public int GetMode()
		{
			return i_mode;
		}

		/// <summary>0 lets the troops come out, 1 keeps them asleep inside.</summary>
		public void SetMode(int value)
		{
			i_mode = value;
			m_parent.GetListener()?.RefreshState();
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.BUNKER;
		}

		public void StartRequestCooldownTime()
		{
			if (m_requestCooldownTimer == null)
			{
				m_requestCooldownTimer = new LogicTimer();
			}

			m_requestCooldownTimer.StartTimer(GetTotalRequestCooldownTime(), m_parent.GetLevel().GetLogicTime(), false, -1);
		}

		public void StartClanMailCooldownTime()
		{
			if (m_clanMailCooldownTimer == null)
			{
				m_clanMailCooldownTimer = new LogicTimer();
			}

			m_clanMailCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetClanMailCooldown(), m_parent.GetLevel().GetLogicTime(), false, -1);
		}

		public void StartChallengeCooldownTime()
		{
			StartChallengeCooldown();
		}

		public void StartChallengeCooldown()
		{
			if (m_challengeCooldownTimer == null)
			{
				m_challengeCooldownTimer = new LogicTimer();
			}

			m_challengeCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetChallengeCooldown(), m_parent.GetLevel().GetLogicTime(), false, -1);
		}

		public void StartReplayShareCooldownTime()
		{
			if (m_replayShareCooldownTimer == null)
			{
				m_replayShareCooldownTimer = new LogicTimer();
			}

			m_replayShareCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetReplayShareCooldown(), m_parent.GetLevel().GetLogicTime(), false, -1);
		}

		public void StartArrangedWarCooldownTime()
		{
			if (m_arrangeWarCooldownTimer == null)
			{
				m_arrangeWarCooldownTimer = new LogicTimer();
			}

			m_arrangeWarCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetArrangeWarCooldown(), m_parent.GetLevel().GetLogicTime(), false, -1);
		}

		public void StopRequestCooldownTime()
		{
			if (m_requestCooldownTimer != null)
			{
				m_requestCooldownTimer.Destruct();
				m_requestCooldownTimer = null;
			}
		}

		public void StopReplayShareCooldownTime()
		{
			if (m_replayShareCooldownTimer != null)
			{
				m_replayShareCooldownTimer.Destruct();
				m_replayShareCooldownTimer = null;
			}
		}

		public int GetRequestCooldownTime()
		{
			if (m_requestCooldownTimer != null)
			{
				return m_requestCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public void StartElderKickCooldownTime()
		{
			if (m_elderKickCooldownTimer == null)
			{
				m_elderKickCooldownTimer = new LogicTimer();
			}

			m_elderKickCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetElderKickCooldown(), m_parent.GetLevel().GetLogicTime(), false, -1);
		}

		public int GetElderCooldownTime()
		{
			return GetElderKickCooldownTime();
		}

		public int GetElderKickCooldownTime()
		{
			if (m_elderKickCooldownTimer != null)
			{
				return m_elderKickCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public int GetReplayShareCooldownTime()
		{
			if (m_replayShareCooldownTimer != null)
			{
				return m_replayShareCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public int GetArrangedWarCooldownTime()
		{
			if (m_arrangeWarCooldownTimer != null)
			{
				return m_arrangeWarCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public int GetTotalRequestCooldownTime()
		{
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

			if (homeOwnerAvatar != null)
			{
				return ((LogicClientAvatar)homeOwnerAvatar).GetAllianceTroopRequestCooldown();
			}

			return LogicDataTables.GetGlobals().GetAllianceTroopRequestCooldown();
		}

		public int GetClanMailCooldownTime()
		{
			if (m_clanMailCooldownTimer != null)
			{
				return m_clanMailCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public int GetChallengeCooldownTime()
		{
			if (m_challengeCooldownTimer != null)
			{
				return m_challengeCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());
			}

			return 0;
		}

		public override void LoadingFinished()
		{
			if (m_parent.GetLevel().IsInCombatState())
			{
				m_patrolPath = CreatePatrolPath();
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			if (m_requestCooldownTimer != null)
			{
				m_requestCooldownTimer.Destruct();
				m_requestCooldownTimer = null;
			}

			if (m_clanMailCooldownTimer != null)
			{
				m_clanMailCooldownTimer.Destruct();
				m_clanMailCooldownTimer = null;
			}

			if (m_replayShareCooldownTimer != null)
			{
				m_replayShareCooldownTimer.Destruct();
				m_replayShareCooldownTimer = null;
			}

			if (m_elderKickCooldownTimer != null)
			{
				m_elderKickCooldownTimer.Destruct();
				m_elderKickCooldownTimer = null;
			}

			if (m_challengeCooldownTimer != null)
			{
				m_challengeCooldownTimer.Destruct();
				m_challengeCooldownTimer = null;
			}

			if (m_arrangeWarCooldownTimer != null)
			{
				m_arrangeWarCooldownTimer.Destruct();
				m_arrangeWarCooldownTimer = null;
			}

			LogicJSONNumber unitRequestTimeNumber = jsonObject.GetJSONNumber("unit_req_time");

			if (unitRequestTimeNumber != null)
			{
				m_requestCooldownTimer = new LogicTimer();
				m_requestCooldownTimer.StartTimer(LogicMath.Min(unitRequestTimeNumber.GetIntValue(), GetTotalRequestCooldownTime()),
													   m_parent.GetLevel().GetLogicTime(), false, -1);
			}

			LogicJSONNumber clanMailTimeNumber = jsonObject.GetJSONNumber("clan_mail_time");

			if (clanMailTimeNumber != null)
			{
				m_clanMailCooldownTimer = new LogicTimer();
				m_clanMailCooldownTimer.StartTimer(LogicMath.Min(clanMailTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetClanMailCooldown()),
														m_parent.GetLevel().GetLogicTime(), false, -1);
			}

			LogicJSONNumber shareReplayTimeNumber = jsonObject.GetJSONNumber("share_replay_time");

			if (shareReplayTimeNumber != null)
			{
				m_replayShareCooldownTimer = new LogicTimer();
				m_replayShareCooldownTimer.StartTimer(LogicMath.Min(shareReplayTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetReplayShareCooldown()),
														   m_parent.GetLevel().GetLogicTime(), false, -1);
			}

			LogicJSONNumber elderKickTimeNumber = jsonObject.GetJSONNumber("elder_kick_time");

			if (elderKickTimeNumber != null)
			{
				m_elderKickCooldownTimer = new LogicTimer();
				m_elderKickCooldownTimer.StartTimer(LogicMath.Min(elderKickTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetElderKickCooldown()),
														 m_parent.GetLevel().GetLogicTime(), false, -1);
			}

			LogicJSONNumber challengeTimeNumber = jsonObject.GetJSONNumber("challenge_time");

			if (challengeTimeNumber != null)
			{
				m_challengeCooldownTimer = new LogicTimer();
				m_challengeCooldownTimer.StartTimer(LogicMath.Min(challengeTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetChallengeCooldown()),
														 m_parent.GetLevel().GetLogicTime(), false, -1);
			}

			LogicJSONNumber arrangeWarTimeNumber = jsonObject.GetJSONNumber("arrwar_time");

			if (arrangeWarTimeNumber != null)
			{
				m_arrangeWarCooldownTimer = new LogicTimer();
				m_arrangeWarCooldownTimer.StartTimer(LogicMath.Min(arrangeWarTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetArrangeWarCooldown()),
														  m_parent.GetLevel().GetLogicTime(), false, -1);
			}

			SetMode(m_parent.GetLevel().IsNpcVillage() ? 0 : LogicJSONHelper.GetInt(jsonObject, "mode", 1));
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			if (m_requestCooldownTimer != null)
			{
				int remainingSecs = m_requestCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());

				if (remainingSecs > 0)
				{
					jsonObject.Put("unit_req_time", new LogicJSONNumber(remainingSecs));
				}
			}

			if (m_clanMailCooldownTimer != null)
			{
				int remainingSecs = m_clanMailCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());

				if (remainingSecs > 0)
				{
					jsonObject.Put("clan_mail_time", new LogicJSONNumber(remainingSecs));
				}
			}

			if (m_replayShareCooldownTimer != null)
			{
				int remainingSecs = m_replayShareCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());

				if (remainingSecs > 0)
				{
					jsonObject.Put("share_replay_time", new LogicJSONNumber(remainingSecs));
				}
			}

			if (m_elderKickCooldownTimer != null)
			{
				int remainingSecs = m_elderKickCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());

				if (remainingSecs > 0)
				{
					jsonObject.Put("elder_kick_time", new LogicJSONNumber(remainingSecs));
				}
			}

			if (m_challengeCooldownTimer != null)
			{
				int remainingSecs = m_challengeCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());

				if (remainingSecs > 0)
				{
					jsonObject.Put("challenge_time", new LogicJSONNumber(remainingSecs));
				}
			}

			if (m_arrangeWarCooldownTimer != null)
			{
				int remainingSecs = m_arrangeWarCooldownTimer.GetRemainingSeconds(m_parent.GetLevel().GetLogicTime());

				if (remainingSecs > 0)
				{
					jsonObject.Put("arrwar_time", new LogicJSONNumber(remainingSecs));
				}
			}

			jsonObject.Put("mode", new LogicJSONNumber(i_mode));
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			jsonObject.Put("mode", new LogicJSONNumber(i_mode));
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			SetMode(0);
		}

		public override void Tick()
		{
			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

			int state = m_parent.GetLevel().GetState();

			if (homeOwnerAvatar != null && (state == 1 || state == 4))
			{
				i_updateAvatarCooldown += 64;

				if (i_updateAvatarCooldown > 1000)
				{
					if (state == 1)
					{
						homeOwnerAvatar.StarBonusTickSecond();
						homeOwnerAvatar.BuilderBaseStarBonusTickSecond();
						homeOwnerAvatar.MaxArmyTickSecond();
						homeOwnerAvatar.StarBonusMultiplierTickSecond();
					}

					homeOwnerAvatar.HeroPotionTickSecond();

					i_updateAvatarCooldown -= 1000;
				}
			}

			if (!m_parent.IsAlive() || IsEmpty() || i_mode == 1)
			{
				return;
			}

			bool consumedByProjectiles = false;

			if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
			{
				LogicCharacter parent = (LogicCharacter)m_parent;

				if (parent.GetRecalled() && !parent.GetValue394())
				{
					return;
				}

				consumedByProjectiles = parent.GetCharacterData().GetProjetileConsumesBunkerTroops();
			}

			if (i_bunkerSearchTime > 0 || consumedByProjectiles)
			{
				i_bunkerSearchTime -= 64;
				return;
			}

			int unitTypes = 0;
			bool unitsAllowed = true;

			if (i_team == 1)
			{
				int radius = m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? 38400 : LogicDataTables.GetGlobals().GetClanCastleRadius();

				unitTypes = LogicBunkerComponent.HasUnitsInsideRadius(radius, m_parent.GetMidX(), m_parent.GetMidY(),
																	  m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER));
				unitsAllowed = unitTypes != 0;

				LogicHitpointComponent hitpointComponent = m_parent.GetHitpointComponent();

				if (!unitsAllowed && hitpointComponent.GetMaxHitpoints() * 0.5f > hitpointComponent.GetHitpoints())
				{
					for (int i = 0; i < GetUnitTypeCount() && !unitsAllowed; i++)
					{
						LogicCombatItemData unitData = GetUnitType(i);

						unitsAllowed = unitData != null && unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER &&
									   ((LogicCharacterData)unitData).GetValue889();
					}
				}
			}

			LogicCharacterData data = null;
			int upgLevel = -1;

			if (unitsAllowed)
			{
				if (!b_value187)
				{
					SortUnits();
					b_value187 = true;
				}

				for (int i = 0; i < GetUnitTypeCount(); i++)
				{
					if (GetUnitType(i) == null || GetUnitCount(i) < 1)
					{
						continue;
					}

					b_value184 = true;

					if (GetUnitType(i).GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
					{
						continue;
					}

					LogicCharacterData unitData = (LogicCharacterData)GetUnitType(i);

					upgLevel = GetUnitLevel(i);

					if (upgLevel < unitData.GetUpgradeLevelCount() &&
						(unitTypes != 1 || unitData.GetAttackerItemData(upgLevel).GetTrackGroundTargets(false)) &&
						(unitTypes != 2 || unitData.GetAttackerItemData(upgLevel).GetTrackAirTargets(false)))
					{
						RemoveUnits(unitData, upgLevel, 1);
						data = unitData;
						break;
					}
				}
			}

			if (data != null)
			{
				LogicCharacterData spawnData = i_team == 1 && data.GetDefensiveTroop() != null ? data.GetDefensiveTroop() : data;
				LogicCharacter character = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(spawnData, m_parent.GetLevel(), m_parent.GetVillageType(), m_parent.GetStage());

				if (spawnData != data)
				{
					character.SetValue464(data);
				}

				character.GetHitpointComponent().SetTeam(i_team);

				upgLevel = upgLevel == -1 ? 0 : upgLevel;

				character.SetUpgradeLevel(upgLevel);
				character.SetSpawnedFromAllianceCastle();

				if (character.GetCharacterData().IsJumper())
				{
					character.GetMovementComponent().EnableJump(3600000);
				}

				if (i_team != 0)
				{
					if (LogicDataTables.GetGlobals().EnableDefendingAllianceTroopJump())
					{
						character.GetMovementComponent().EnableJump(3600000);
					}

					if (LogicDataTables.GetGlobals().AllianceTroopsPatrol())
					{
						character.GetCombatComponent().SetSearchRadius(LogicDataTables.GetGlobals().GetClanCastleRadius() >> 9);

						if (m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
						{
							character.GetMovementComponent().SetBaseBuilding(m_parent);
						}
					}

					if (b_value185)
					{
						m_parent.GetLevel().GetBattleLog().IncrementDeployedDefenderClanCastleUnits(spawnData, 1, upgLevel);
					}
				}
				else
				{
					LogicLevel level = m_parent.GetLevel();

					bool warAttack = level.GetState() == 2 && (level.GetMatchType() == 3 || level.GetMatchType() == 7 || level.GetMatchType() == 5 && level.GetArrangedWar());

					if (LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar()) == null && b_value185 && (!warAttack || level.GetValue1216()))
					{
						LogicAvatar visitorAvatar = m_parent.GetLevel().GetVisitorAvatar();

						visitorAvatar.RemoveAllianceUnit(spawnData, character.GetUpgradeLevel());
						visitorAvatar.GetChangeListener().AllianceUnitRemoved(spawnData, character.GetUpgradeLevel());
					}

					if (b_value185)
					{
						LogicBattleLog battleLog = m_parent.GetLevel().GetBattleLog();

						battleLog.IncrementDeployedAttackerClanCastleUnits(spawnData, 1, upgLevel);
						battleLog.SetAllianceCastleUsed();
					}
				}

				if (i_team == 1 && m_parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
				{
					int direction = (i_troopSpawnOffset & 1) != 0 ? -1 : 1;
					int directionX = (i_troopSpawnOffset & 2) != 0 ? 0 : direction;
					int directionY = (i_troopSpawnOffset & 2) != 0 ? direction : 0;

					i_troopSpawnOffset = i_troopSpawnOffset <= 2 ? i_troopSpawnOffset + 1 : 0;

					character.SetInitialPosition(m_parent.GetMidX() + ((m_parent.GetWidthInTiles() << 8) - 128) * directionX,
												 m_parent.GetMidY() + ((m_parent.GetHeightInTiles() << 8) - 128) * directionY);
				}
				else
				{
					int posX = m_parent.GetX();
					int posY = m_parent.GetY();

					if (!b_value186)
					{
						if (i_value120 >= 1)
						{
							int angle = m_parent.GetDirection();

							posX += (i_value120 * LogicMath.Cos(angle)) >> 10;
							posY += (i_value120 * LogicMath.Sin(angle)) >> 10;
						}
						else
						{
							posX += (m_parent.GetWidthInTiles() << 9) - 128;
							posY += m_parent.GetHeightInTiles() << 8;
						}

						if (!m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
						{
							posX = m_parent.GetX();
							posY = m_parent.GetY();
						}
					}

					if (!m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
					{
						LogicVector2 position = new LogicVector2();

						if (m_parent.GetTileMap().GetNearestPassablePosition(posX, posY, position, 1024))
						{
							posX = position.m_x;
							posY = position.m_y;
						}

						position.Destruct();
					}

					character.SetInitialPosition(posX, posY);
				}

				m_parent.GetGameObjectManager().AddGameObject(character, -1);

				character.ActivateSpecialAbility(false, false);

				LogicSpell.ApplyActiveSpells(character);
				LogicTriggerComponent.CheckTriggers(character);

				if (m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
				{
					LogicCharacter parent = (LogicCharacter)m_parent;

					if (parent.GetIsClonedUnit())
					{
						character.SetIsClonedUnit(true, parent.GetDuplicateLifeTime());
					}
				}
			}

			if (i_unloadSpeed >= 0)
			{
				i_bunkerSearchTime += i_unloadSpeed;
			}
			else
			{
				i_bunkerSearchTime = i_value92 > 0 ? i_value92 : LogicDataTables.GetGlobals().GetBunkerSearchTime();
			}

			i_bunkerSearchTime -= 64;
		}

		public override void FastForwardTime(int time)
		{
			if (m_requestCooldownTimer != null)
			{
				m_requestCooldownTimer.FastForward(time);
			}

			if (m_replayShareCooldownTimer != null)
			{
				m_replayShareCooldownTimer.FastForward(time);
			}

			if (m_elderKickCooldownTimer != null)
			{
				m_elderKickCooldownTimer.FastForward(time);
			}

			if (m_clanMailCooldownTimer != null)
			{
				m_clanMailCooldownTimer.FastForward(time);
			}

			if (m_challengeCooldownTimer != null)
			{
				m_challengeCooldownTimer.FastForward(time);
			}

			LogicAvatar homeOwnerAvatar = m_parent.GetLevel().GetHomeOwnerAvatar();

			if (homeOwnerAvatar != null)
			{
				homeOwnerAvatar.FastForwardStarBonusTimerSeconds(time);
				homeOwnerAvatar.FastForwardBuilderBaseStarBonusTimerSeconds(time);
			}
		}

		public LogicArrayList<LogicVector2> GetPatrolPath()
		{
			return m_patrolPath;
		}

		public LogicArrayList<LogicVector2> CreatePatrolPath()
		{
			int width = m_parent.GetWidthInTiles() << 8;
			int height = m_parent.GetHeightInTiles() << 8;

			if (width * width + height * height <= 0x240000)
			{
				int midX = m_parent.GetMidX();
				int midY = m_parent.GetMidY();

				LogicVector2 tmp1 = new LogicVector2();
				LogicVector2 tmp2 = new LogicVector2();
				LogicVector2 tmp3 = new LogicVector2();
				LogicVector2 tmp4 = new LogicVector2();

				tmp2.Set(midX, midY);

				LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(LogicBunkerComponent.PATROL_PATHS);

				for (int i = 0, j = 360; i < LogicBunkerComponent.PATROL_PATHS; i++, j += 720)
				{
					tmp1.Set(midX + LogicMath.Cos(j >> 5, 1536), midY + LogicMath.Sin(j >> 5, 1536));
					LogicHeroBaseComponent.FindPoint(m_parent.GetTileMap(), tmp3, tmp2, tmp1, tmp4);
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
				int startX = m_parent.GetX() + (m_parent.GetWidthInTiles() << 9) - 128;
				int startY = m_parent.GetY() + (m_parent.GetHeightInTiles() << 9) - 128;
				int endX = m_parent.GetX() + 128;
				int endY = m_parent.GetY() + 128;

				LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(4);

				wayPoints.Add(new LogicVector2(startX, startY));
				wayPoints.Add(new LogicVector2(endX, startY));
				wayPoints.Add(new LogicVector2(endX, endY));
				wayPoints.Add(new LogicVector2(startX, endY));

				return wayPoints;
			}
		}

		/// <returns>1 when a ground troop is inside the radius, 2 for a flying one and 3 for both.</returns>
		public static int HasUnitsInsideRadius(int radius, int x, int y, LogicArrayList<LogicGameObject> gameObjects)
		{
			int unitTypes = 0;

			for (int i = 0; i < gameObjects.Size(); i++)
			{
				LogicCharacter character = (LogicCharacter)gameObjects[i];
				int unitType = character.IsFlying() ? 2 : 1;

				if ((unitTypes & unitType) != 0)
				{
					continue;
				}

				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
				LogicCombatComponent combatComponent = character.GetCombatComponent();

				if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) ||
					character.IsInvisible() || character.GetCharacterData().GetDoesNotOpenCC())
				{
					continue;
				}

				if (character.IsAlive() && hitpointComponent != null && hitpointComponent.GetTeam() == 0 &&
					character.GetPosition().GetDistanceSquaredTo(x, y) < radius * radius)
				{
					unitTypes |= unitType;

					if (unitTypes == 3)
					{
						break;
					}
				}
			}

			return unitTypes;
		}

		public LogicCharacterData ConsumeBunkerUnitForAttack(out int upgLevel)
		{
			upgLevel = -1;

			if (!b_value187)
			{
				SortUnits();
				b_value187 = true;
			}

			if (i_team != 0)
			{
				return null;
			}

			LogicCharacterData data = null;

			for (int i = 0; i < GetUnitTypeCount(); i++)
			{
				if (GetUnitType(i) != null && GetUnitCount(i) >= 1)
				{
					b_value184 = true;

					if (GetUnitType(i).GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
					{
						data = (LogicCharacterData)GetUnitType(i);
						upgLevel = GetUnitLevel(i);
						break;
					}
				}
			}

			if (data == null)
			{
				return null;
			}

			RemoveUnits(data, upgLevel, 1);

			if (b_value185)
			{
				LogicAvatar visitorAvatar = m_parent.GetLevel().GetVisitorAvatar();

				visitorAvatar.RemoveAllianceUnit(data, upgLevel);
				visitorAvatar.GetChangeListener().AllianceUnitRemoved(data, upgLevel);

				LogicBattleLog battleLog = m_parent.GetLevel().GetBattleLog();

				battleLog.IncrementDeployedAttackerClanCastleUnits(data, 1, upgLevel);
				battleLog.SetAllianceCastleUsed();
			}

			return data;
		}

		public void ReleaseRemainingUnits()
		{
			LogicCharacterData data = ConsumeBunkerUnitForAttack(out int upgLevel);

			while (data != null)
			{
				LogicCharacterData spawnData = i_team == 1 && data.GetDefensiveTroop() != null ? data.GetDefensiveTroop() : data;
				LogicCharacter character = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(spawnData, m_parent.GetLevel(), m_parent.GetVillageType(), m_parent.GetStage());

				if (spawnData != data)
				{
					character.SetValue464(data);
				}

				character.GetHitpointComponent().SetTeam(i_team);

				upgLevel = upgLevel == -1 ? 0 : upgLevel;

				character.SetUpgradeLevel(upgLevel);
				character.SetSpawnedFromAllianceCastle();

				if (character.GetCharacterData().IsJumper())
				{
					character.GetMovementComponent().EnableJump(3600000);
				}

				if (i_team == 1)
				{
					int direction = (i_troopSpawnOffset & 1) != 0 ? -1 : 1;
					int directionX = (i_troopSpawnOffset & 2) != 0 ? 0 : direction;
					int directionY = (i_troopSpawnOffset & 2) != 0 ? direction : 0;

					i_troopSpawnOffset = i_troopSpawnOffset <= 2 ? i_troopSpawnOffset + 1 : 0;

					character.SetInitialPosition(m_parent.GetMidX() + ((m_parent.GetWidthInTiles() << 8) - 128) * directionX,
												 m_parent.GetMidY() + ((m_parent.GetHeightInTiles() << 8) - 128) * directionY);
				}
				else
				{
					int posX = m_parent.GetX();
					int posY = m_parent.GetY();

					if (!b_value186)
					{
						if (i_value120 >= 1)
						{
							int angle = m_parent.GetDirection();

							posX += (i_value120 * LogicMath.Cos(angle)) >> 10;
							posY += (i_value120 * LogicMath.Sin(angle)) >> 10;
						}
						else
						{
							posX += (m_parent.GetWidthInTiles() << 9) - 128;
							posY += m_parent.GetHeightInTiles() << 8;
						}

						if (!m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
						{
							posX = m_parent.GetX();
							posY = m_parent.GetY();
						}
					}

					if (!m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
					{
						LogicVector2 position = new LogicVector2();

						if (m_parent.GetTileMap().GetNearestPassablePosition(posX, posY, position, 1024))
						{
							posX = position.m_x;
							posY = position.m_y;
						}

						position.Destruct();
					}

					character.SetInitialPosition(posX, posY);
				}

				m_parent.GetGameObjectManager().AddGameObject(character, -1);

				character.ActivateSpecialAbility(false, false);

				LogicSpell.ApplyActiveSpells(character);
				LogicTriggerComponent.CheckTriggers(character);

				data = ConsumeBunkerUnitForAttack(out upgLevel);
			}
		}

		public void RefreshPatrolPath()
		{
			m_patrolPath = null;

			if (m_parent.GetLevel().IsInCombatState())
			{
				m_patrolPath = CreatePatrolPath();
			}
		}

		/// <summary>Many troops come out faster, so that all are out before the maximum time has passed.</summary>
		public void InitUnloadSpeed()
		{
			int maxTime = m_parent.GetLevel().GetLiveGlobalManager().GetSiegeUnloadMaxTime();

			if (maxTime < 1)
			{
				return;
			}

			int count = 0;

			for (int i = 0; i < GetUnitTypeCount(); i++)
			{
				count += GetUnitCount(i);
			}

			if (count > 1 && LogicDataTables.GetGlobals().GetBunkerSearchTime() * (count - 1) > maxTime)
			{
				i_unloadSpeed = maxTime / (count - 1);
			}
		}
	}
}