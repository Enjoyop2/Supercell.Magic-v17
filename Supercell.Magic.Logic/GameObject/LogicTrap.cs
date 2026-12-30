using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.GameObject
{
	public sealed class LogicTrap : LogicGameObject
	{
		private LogicTimer m_constructionTimer;

		private bool b_upgrading;
		private bool b_disarmed;

		private int i_upgLevel;
		private int i_numSpawns;
		private int i_fadeTime;
		private int i_spawnInitDelay;
		private int i_hitTime; // 132
		private int i_hitCount; // 136
		private int i_actionTime; // 128
		private int i_value452; // what the clan has paid for the next level of a Clan Capital trap
		private int i_value456; // the number of attacks on the district in which the trap went off

		private readonly bool[] m_useAirMode;
		private readonly bool[] m_draftUseAirMode;

		private readonly int[] m_direction;
		private readonly int[] m_draftDirection;

		public LogicTrap(LogicGameObjectData data, LogicLevel level, int villageType) : base(data, level, villageType)
		{
			i_fadeTime = -1;
			i_hitTime = -1;

			m_useAirMode = new bool[LogicLevel.LAYOUT_COUNT];
			m_draftUseAirMode = new bool[LogicLevel.LAYOUT_COUNT];
			m_direction = new int[LogicLevel.LAYOUT_COUNT];
			m_draftDirection = new int[LogicLevel.LAYOUT_COUNT];

			LogicTrapData trapData = (LogicTrapData)data;

			bool triggeredByInvisible = trapData.GetDamageRadius(0) > 0 || trapData.GetProjectile(0) != null || trapData.GetSpell() != null || trapData.GetEjectVictims();

			AddComponent(new LogicTriggerComponent(this, trapData.GetTriggerRadius(), trapData.GetAirTrigger(), trapData.GetGroundTrigger(), triggeredByInvisible,
														trapData.GetMinTriggerHousingLimit()));
			AddComponent(new LogicLayoutComponent(this));

			i_numSpawns = trapData.GetNumSpawns(0);
			i_spawnInitDelay = trapData.GetSpawnInitialDelayMS() / 64;
		}

		public LogicTrapData GetTrapData()
		{
			return (LogicTrapData)m_data;
		}

		public override void Destruct()
		{
			base.Destruct();

			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}
		}

		public override void GetChecksum(ChecksumHelper checksum, bool includeGameObjects)
		{
			checksum.StartObject("LogicTrap");

			base.GetChecksum(checksum, includeGameObjects);

			if (m_constructionTimer != null)
			{
				checksum.WriteValue("remainingMS", m_constructionTimer.GetRemainingMS(m_level.GetLogicTime()));
			}

			checksum.EndObject();
		}

		public override bool ShouldDestruct()
		{
			if (GetTrapData().GetCapitalTriggerCount() <= 0 && i_fadeTime >= GetTrapData().GetFadeTimeMS())
			{
				LogicTownhallLevelData townhallLevelData = LogicDataTables.GetTownHallLevel(m_level.GetTownHallLevel(m_villageType));

				return GetGameObjectManager().GetGameObjectCountByData(m_data) > townhallLevelData.GetUnlockedTrapCount(GetTrapData());
			}

			return false;
		}

		public void FinishConstruction(bool ignoreState)
		{
			bool inHomeState = m_level.IsInHomeState();

			if (inHomeState || !LogicDataTables.GetGlobals().CompleteConstructionOnlyHome() && ignoreState)
			{
				LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

				if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
				{
					LogicTrapData data = GetTrapData();

					if (m_constructionTimer != null)
					{
						m_constructionTimer.Destruct();
						m_constructionTimer = null;
					}

					i_value452 = 0;

					if (!IsCapitalObject())
					{
						m_level.GetWorkerManagerById(m_data.GetVillageType()).DeallocateWorker(this);
					}

					if (i_upgLevel != 0 || b_upgrading)
					{
						if (i_upgLevel >= data.GetUpgradeLevelCount() - 1)
						{
							Debugger.Warning("LogicTrap - Trying to upgrade to level that doesn't exist! - " + data.GetName());
							i_upgLevel = data.GetUpgradeLevelCount() - 1;
						}
						else
						{
							i_upgLevel += 1;
						}

						i_numSpawns = data.GetNumSpawns(i_upgLevel);
						m_level.UpgradeCompleted(data, i_upgLevel, false);
					}

					if (!IsCapitalObject())
					{
						XpGainHelper(LogicGamePlayUtil.TimeToExp(data.GetConstructionTime(i_upgLevel, m_level)), homeOwnerAvatar, ignoreState);
					}

					Repair();
					b_upgrading = false;

					if (m_listener != null)
					{
						m_listener.RefreshState();
					}

					if (inHomeState)
					{
						m_level.GetActionsTracker().RefreshStatus();
						m_level.GetOfferManager().RefreshStatus();
					}
				}
				else
				{
					Debugger.Warning("LogicTrap::finishCostruction failed - Avatar is null or not client avatar");
				}
			}
		}

		public bool IsFadingOut()
		{
			return i_fadeTime > 0;
		}

		public bool IsDisarmed()
		{
			return b_disarmed;
		}

		public void Repair()
		{
			b_disarmed = false;
			i_fadeTime = 0;
			i_actionTime = 0;
			i_hitTime = -1;
			i_hitCount = 0;
		}

		public void Disarm()
		{
			b_disarmed = true;
			i_fadeTime = -1;
			i_actionTime = 0;
			i_hitTime = -1;
			i_hitCount = 0;
		}

		public void RepairTrap()
		{
			Repair();
		}

		public void DisarmTrap()
		{
			Disarm();
		}

		public void SetUpgradeLevel(int upgLevel)
		{
			LogicTrapData data = GetTrapData();

			i_upgLevel = LogicMath.Clamp(upgLevel, 0, data.GetUpgradeLevelCount() - 1);
			i_numSpawns = data.GetNumSpawns(i_upgLevel);
		}

		public void SpawnCreatures(int count)
		{
			LogicTrapData data = GetTrapData();
			LogicCharacterData spawnData = m_useAirMode[m_level.GetActiveLayout(m_villageType)] ? data.GetSpawnedCharAir() : data.GetSpawnedCharGround();

			if (spawnData == null)
			{
				return;
			}

			LogicVector2 position = new LogicVector2();

			for (int i = 0; i < count; i++)
			{
				int angle = 59 * (i + 1) * i_numSpawns % 360 + 360 * i / data.GetNumSpawns(i_upgLevel);
				int distance = (i & 1) != 0 ? 256 : 384;
				int posX = GetMidX() + LogicMath.GetRotatedX(distance, 0, angle);
				int posY = GetMidY() + LogicMath.GetRotatedY(distance, 0, angle);

				if (spawnData.IsFlying())
				{
					position.m_x = posX;
					position.m_y = posY;
				}
				else if (!GetTileMap().GetNearestPassablePosition(posX, posY, position, 1536))
				{
					continue;
				}

				LogicCharacter character = (LogicCharacter)LogicGameObjectFactory.CreateGameObject(spawnData, m_level, m_villageType, m_stage);

				character.GetHitpointComponent().SetTeam(1);
				character.GetMovementComponent().EnableJump(3600000);
				character.SetUpgradeLevel(data.GetSpawnLvl(i_upgLevel));
				character.SetInitialPosition(position.m_x, position.m_y);
				character.SetSpawnDelay(200);

				GetGameObjectManager().AddGameObject(character, -1);

				character.ActivateSpecialAbility(false, false);
			}

			position.Destruct();
		}

		public void CreateProjectile(LogicProjectileData data)
		{
			LogicTrapData trapData = GetTrapData();
			LogicArrayList<LogicCharacter> targets = new LogicArrayList<LogicCharacter>();
			LogicVector2 position = new LogicVector2();

			int count = 1;

			if (trapData.GetPenetratingProjectile() && trapData.GetDirectionCount() >= 1)
			{
				int direction = GetTrapDirection(m_level.GetLayoutIndex(), false);

				position.m_x = GetThrowDirX(direction);
				position.m_y = GetThrowDirY(direction);
			}
			else
			{
				bool airAndGround = trapData.GetAirTrigger() && trapData.GetGroundTrigger();
				int maxDistanceSquared = trapData.GetMaxTargetRange() * trapData.GetMaxTargetRange();

				LogicArrayList<LogicGameObject> characters = GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
				LogicArrayList<int> distances = new LogicArrayList<int>();

				for (int i = 0; i < characters.Size(); i++)
				{
					LogicCharacter character = (LogicCharacter)characters[i];
					LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
					LogicCombatComponent combatComponent = character.GetCombatComponent();

					if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || !airAndGround && character.IsFlying() != trapData.GetAirTrigger() ||
						!character.IsAlive() || character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 ||
						combatComponent == null || combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null)
					{
						continue;
					}

					if (trapData.IsSingleTarget() && character.GetCharacterData().GetHousingSpace() < trapData.GetMinTriggerHousingLimit() && !character.IsSiegeMachine())
					{
						continue;
					}

					position.m_x = character.GetX() - GetMidX();
					position.m_y = character.GetY() - GetMidY();

					int distanceSquared = position.GetLengthSquared();

					if (distanceSquared <= maxDistanceSquared)
					{
						int idx = targets.Size();

						while (idx > 0 && distances[idx - 1] > distanceSquared)
						{
							idx -= 1;
						}

						targets.Add(idx, character);
						distances.Add(idx, distanceSquared);
					}
				}

				count = LogicMath.Min(LogicMath.Max(trapData.GetMaxProjectileCount(i_upgLevel), 1), targets.Size());
			}

			for (int i = 0; i < count; i++)
			{
				LogicProjectile projectile = (LogicProjectile)LogicGameObjectFactory.CreateGameObject(data, m_level, m_villageType, m_stage);

				projectile.SetInitialPosition(this, GetMidX(), GetMidY());

				if (trapData.GetPenetratingProjectile())
				{
					if (i < targets.Size())
					{
						position.m_x = targets[i].GetMidX() - GetMidX();
						position.m_y = targets[i].GetMidY() - GetMidY();
					}

					position.Normalize(trapData.GetPenetratingExtraRange());

					projectile.SetTargetPos(position.m_x + GetMidX(), position.m_y + GetMidY(), 0, 1, false);
					projectile.SetPenetratingInfo(trapData.GetPenetratingRadius(), trapData.GetPenetratingExtraRange());
					projectile.SetInitialPosition(this, GetMidX(), GetMidY());
				}
				else
				{
					projectile.SetTarget(GetMidX(), GetMidY(), 0, targets[i], data.GetRandomHitPositionOnCharacters());
					projectile.SetHitEffect(trapData.GetDamageEffect(), null);
					projectile.SetDamageRadius(trapData.GetDamageRadius(i_upgLevel));
					projectile.SetMyTeam(1);
				}

				projectile.SetPushback(trapData.GetPushback(), trapData.GetPushbackTime(), trapData.GetPushbackHousingLimit());
				projectile.SetDamage(trapData.GetDamage(i_upgLevel));

				GetGameObjectManager().AddGameObject(projectile, -1);
			}

			position.Destruct();
		}

		/// <summary>One small enough troop on the trap is enough to push everything around it.</summary>
		public void PushCharacters()
		{
			LogicTrapData data = GetTrapData();
			LogicArrayList<LogicComponent> components = GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

			int ejectHousingSpace = data.GetEjectHousingLimit(i_upgLevel);
			int radius = data.GetTriggerRadius();

			for (int i = 0; i < components.Size(); i++)
			{
				LogicGameObject parent = components[i].GetParent();

				if (parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
				{
					continue;
				}

				LogicCharacter character = (LogicCharacter)parent;
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

				if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || character.GetCharacterData().GetHousingSpace() > ejectHousingSpace)
				{
					continue;
				}

				int distanceX = character.GetX() - GetMidX();
				int distanceY = character.GetY() - GetMidY();

				if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius)
				{
					continue;
				}

				LogicCombatComponent combatComponent = character.GetCombatComponent();

				if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
				{
					continue;
				}

				if (distanceX * distanceX + distanceY * distanceY < (uint)(radius * radius))
				{
					int direction = GetTrapDirection(m_level.GetLayoutIndex(), false);

					m_level.AreaPushThroughAir(0, GetMidX(), GetMidY(), 600, data.GetPushbackTime(), data.GetPushbackHousingLimit(), 1, 1,
													GetThrowDirX(direction), GetThrowDirY(direction), data.GetThrowDistance(), ejectHousingSpace);
					return;
				}
			}
		}

		public void EjectCharacters()
		{
			LogicArrayList<LogicComponent> components = GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);

			int ejectHousingSpace = GetTrapData().GetEjectHousingLimit(i_upgLevel);
			int radius = GetTrapData().GetTriggerRadius();

			for (int i = 0; i < components.Size(); i++)
			{
				LogicGameObject parent = components[i].GetParent();

				if (parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
				{
					continue;
				}

				LogicCharacter character = (LogicCharacter)parent;
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

				if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || character.GetCharacterData().GetHousingSpace() > ejectHousingSpace || !character.IsAlive())
				{
					continue;
				}

				int distanceX = character.GetX() - GetMidX();
				int distanceY = character.GetY() - GetMidY();

				if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius)
				{
					continue;
				}

				LogicCombatComponent combatComponent = character.GetCombatComponent();

				if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
				{
					continue;
				}

				if (distanceX * distanceX + distanceY * distanceY < (uint)(radius * radius))
				{
					character.Eject(null);
					ejectHousingSpace -= character.GetCharacterData().GetHousingSpace();
				}
			}
		}

		public LogicGameObject FindClosestTarget()
		{
			LogicTrapData data = GetTrapData();
			LogicArrayList<LogicGameObject> characters = GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER);
			LogicVector2 position = new LogicVector2();
			LogicGameObject closestGameObject = null;

			int maxDistanceSquared = data.GetMaxTargetRange() * data.GetMaxTargetRange();
			int minDistanceSquared = 0;

			for (int i = 0; i < characters.Size(); i++)
			{
				LogicCharacter character = (LogicCharacter)characters[i];
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

				if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 || !character.IsAlive() || !(character.IsFlying() ? data.GetAirTrigger() : data.GetGroundTrigger()))
				{
					continue;
				}

				if (character.GetCharacterData().GetHousingSpace() < data.GetMinTriggerHousingLimit() && !character.IsSiegeMachine() ||
					character.IsInvisible() || character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0)
				{
					continue;
				}

				LogicCombatComponent combatComponent = character.GetCombatComponent();

				if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null))
				{
					continue;
				}

				position.m_x = character.GetX() - GetMidX();
				position.m_y = character.GetY() - GetMidY();

				int distanceSquared = position.GetLengthSquared();

				if (distanceSquared <= maxDistanceSquared && (minDistanceSquared == 0 || distanceSquared < minDistanceSquared))
				{
					minDistanceSquared = distanceSquared;
					closestGameObject = character;
				}
			}

			position.Destruct();

			return closestGameObject;
		}

		/// <summary>The explosion throws the troops away from its center: ground troops the further, the further away they already are.</summary>
		public void RadialThrow()
		{
			LogicTrapData data = GetTrapData();
			LogicArrayList<LogicComponent> components = GetComponentManager().GetComponents(LogicComponentType.MOVEMENT);
			LogicVector2 direction = new LogicVector2();

			int radius = data.GetDamageRadius(i_upgLevel);
			int throwDistance = (data.GetThrowDistance() << 9) / 100;

			for (int i = 0; i < components.Size(); i++)
			{
				LogicGameObject parent = components[i].GetParent();

				if (parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
				{
					continue;
				}

				LogicCharacter character = (LogicCharacter)parent;
				LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
				LogicCombatComponent combatComponent = character.GetCombatComponent();

				if (hitpointComponent == null || hitpointComponent.GetTeam() != 0 ||
					combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) ||
					character.GetSpawnDelay() > 0 || character.GetSpawnIdleTime() > 0 || !character.IsAlive() || character.IsSiegeMachine())
				{
					continue;
				}

				int distanceX = character.GetX() - GetMidX();
				int distanceY = character.GetY() - GetMidY();
				int distanceSquared = distanceX * distanceX + distanceY * distanceY;

				if (LogicMath.Abs(distanceX) > radius || LogicMath.Abs(distanceY) > radius || distanceSquared >= (uint)(radius * radius))
				{
					continue;
				}

				bool flying = character.IsFlying();
				int distancePercent = 100 * LogicMath.Sqrt(distanceSquared) / radius;
				int distance = flying ? throwDistance : distancePercent * throwDistance / 100;

				direction.m_x = distanceX;
				direction.m_y = distanceY;
				direction.Normalize(distance);

				LogicMovementSystem movementSystem = character.GetMovementComponent().GetMovementSystem();

				movementSystem.ManualPushBack(direction, flying ? distance : 5 * (100 - distancePercent) + 500, m_globalId, true, !flying);
				movementSystem.SetValue77(!flying);
			}

			direction.Destruct();
		}

		public override void FastForwardTime(int secs)
		{
			if (m_constructionTimer != null)
			{
				if (m_constructionTimer.GetEndTimestamp() == -1)
				{
					int remainingTime = m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());

					if (remainingTime > secs)
					{
						base.FastForwardTime(secs);
						m_constructionTimer.StartTimer(remainingTime - secs, m_level.GetLogicTime(), false, -1);
					}
					else
					{
						if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
						{
							base.FastForwardTime(secs);
							m_constructionTimer.StartTimer(0, m_level.GetLogicTime(), false, -1);
						}
						else
						{
							base.FastForwardTime(remainingTime);
							FinishConstruction(true);
							base.FastForwardTime(secs - remainingTime);
						}

						return;
					}
				}
				else
				{
					m_constructionTimer.AdjustEndSubtick(m_level);

					if (m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()) == 0)
					{
						if (LogicDataTables.GetGlobals().CompleteConstructionOnlyHome())
						{
							base.FastForwardTime(secs);
							m_constructionTimer.StartTimer(0, m_level.GetLogicTime(), false, -1);
						}
						else
						{
							base.FastForwardTime(0);
							FinishConstruction(true);
							base.FastForwardTime(secs);
						}

						return;
					}

					base.FastForwardTime(secs);
				}

				LogicGamePlayUtil.ApplyClockTowerBoostToTimerFastForward(m_constructionTimer, secs, m_level, m_data.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderBoostToTimerFastForward(m_constructionTimer, secs, m_level, m_data.GetVillageType());
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimerFastForward(m_constructionTimer, secs, m_level, m_globalId, m_data.GetVillageType(), -1);
			}
			else
			{
				base.FastForwardTime(secs);
			}
		}

		public override bool IsPassable()
		{
			return true;
		}

		public override void Tick()
		{
			base.Tick();

			if (m_constructionTimer != null)
			{
				LogicGamePlayUtil.ApplyClockTowerBoostToTimer(m_constructionTimer, m_level, m_villageType);
				LogicGamePlayUtil.ApplyBuilderBoostToTimer(m_constructionTimer, m_level, m_villageType);
				LogicGamePlayUtil.ApplyBuilderApprenticeBoostToTimer(m_constructionTimer, m_level, m_globalId, m_villageType, -1);

				if (m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime()) <= 0)
				{
					FinishConstruction(false);
				}
			}

			if (b_disarmed)
			{
				if (i_fadeTime >= 0)
				{
					i_fadeTime = LogicMath.Min(i_fadeTime + 64, GetTrapData().GetFadeTimeMS());
				}
			}

			LogicTriggerComponent triggerComponent = GetTriggerComponent();

			if (triggerComponent.IsTriggered() && !b_disarmed && !b_upgrading)
			{
				LogicTrapData data = GetTrapData();

				if (i_numSpawns > 0)
				{
					if (i_spawnInitDelay != 0)
					{
						i_spawnInitDelay -= 1;
					}
					else
					{
						SpawnCreatures(1);
						i_numSpawns -= 1;
						i_spawnInitDelay = GetTrapData().GetTimeBetweenSpawnsMS() / 64;
					}
				}

				if (i_actionTime >= 0)
				{
					i_actionTime += 64;
				}

				if (i_hitTime >= 0)
				{
					i_hitTime += 64;
				}

				if (i_actionTime > data.GetActionFrame())
				{
					i_hitTime = data.GetHitDelayMS();
					i_actionTime = -1;
				}
				else if (i_hitTime > data.GetHitDelayMS())
				{
					if (data.GetSpell() != null)
					{
						LogicSpell spell = (LogicSpell)LogicGameObjectFactory.CreateGameObject(data.GetSpell(), m_level, m_villageType, m_stage);

						spell.SetUpgradeLevel(i_upgLevel);
						spell.SetInitialPosition(GetMidX(), GetMidY());
						spell.SetTeam(1);

						GetGameObjectManager().AddGameObject(spell, -1);
					}
					else if (data.GetProjectile(i_upgLevel) != null)
					{
						CreateProjectile(data.GetProjectile(i_upgLevel));
					}
					else if (data.GetDamageMod() != 0)
					{
						m_level.AreaBoost(GetMidX(), GetMidY(), data.GetDamageRadius(i_upgLevel), -data.GetSpeedMod(), -data.GetSpeedMod(),
											   data.GetDamageMod(), 0, data.GetDurationMS(i_upgLevel) / 16, 0, false, false, 4, -1, null);
					}
					else if (data.GetEjectVictims())
					{
						if (data.GetThrowDistance() <= 0)
						{
							EjectCharacters();
						}
						else
						{
							PushCharacters();
						}
					}
					else if (data.GetDamageRadius(i_upgLevel) != 0)
					{
						int targetType = 1;

						if (data.GetAirTrigger() && data.GetGroundTrigger())
						{
							targetType = 2;
						}
						else if (HasAirMode() && IsAirMode(m_level.GetLayoutIndex(), false))
						{
							targetType = 0;
						}

						m_level.AreaDamage(0, GetMidX(), GetMidY(), data.GetDamageRadius(i_upgLevel), data.GetDamage(i_upgLevel),
												data.GetPreferredTarget(), data.GetPreferredTargetDamageMod(), data.GetDamageEffect(), 1, null, targetType, 0,
												data.GetPushback(), data.GetPushbackTime(), data.GetPushbackHousingLimit(), false, 100, 0, this, 100, 0, 0, 0, false);
						m_listener.PlayEffect(data.GetDamageEffect());

						if (data.GetThrowDistance() >= 1)
						{
							RadialThrow();
						}
					}
					else
					{
						LogicGameObject target = FindClosestTarget();

						if (target != null)
						{
							target.GetHitpointComponent().CauseDamage(data.GetDamage(i_upgLevel), m_globalId, this);

							if (target.GetListener() != null)
							{
								target.GetListener().PlayEffect(data.GetDamageEffect());
							}
						}
					}

					i_hitTime = 0;
					i_hitCount += 1;

					if (i_hitCount >= data.GetHitCount() && i_numSpawns == 0)
					{
						i_fadeTime = 1;
						i_hitTime = -1;
						b_disarmed = true;
						i_numSpawns = data.GetNumSpawns(i_upgLevel);
						i_spawnInitDelay = data.GetSpawnInitialDelayMS() / 64;
					}
				}
			}
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			if (i_upgLevel != 0 || m_constructionTimer == null || b_upgrading)
			{
				jsonObject.Put("lvl", new LogicJSONNumber(i_upgLevel));
			}
			else
			{
				jsonObject.Put("lvl", new LogicJSONNumber(-1));
			}

			if (m_constructionTimer != null)
			{
				jsonObject.Put("const_t", new LogicJSONNumber(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime())));

				if (m_constructionTimer.GetEndTimestamp() != -1)
				{
					jsonObject.Put("const_t_end", new LogicJSONNumber(m_constructionTimer.GetEndTimestamp()));
				}

				if (m_constructionTimer.GetFastForward() >= 1)
				{
					jsonObject.Put("con_ff", new LogicJSONNumber(m_constructionTimer.GetFastForward()));
				}
			}

			if (i_value452 >= 1)
			{
				jsonObject.Put("ccc", new LogicJSONNumber(i_value452));
			}

			if (b_disarmed && m_data.GetVillageType() != -1 && m_data.GetVillageType() != 1)
			{
				jsonObject.Put("needs_repair", new LogicJSONBoolean(true));
			}

			LogicTrapData data = GetTrapData();

			if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
					{
						if (m_level.IsLayoutLocked(i))
						{
							continue;
						}

						jsonObject.Put(layoutComponent.GetLayoutVariableNameAirMode(i, false), new LogicJSONBoolean(m_useAirMode[i]));
						jsonObject.Put(layoutComponent.GetLayoutVariableNameAirMode(i, true), new LogicJSONBoolean(m_draftUseAirMode[i]));
					}
				}
			}

			if (data.GetDirectionCount() > 0)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
					{
						if (m_level.IsLayoutLocked(i))
						{
							continue;
						}

						jsonObject.Put(layoutComponent.GetLayoutVariableNameTrapDirection(i, false), new LogicJSONNumber(m_direction[i]));
						jsonObject.Put(layoutComponent.GetLayoutVariableNameTrapDirection(i, true), new LogicJSONNumber(m_draftDirection[i]));
					}
				}
			}

			base.Save(jsonObject, villageType);
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			if (i_upgLevel != 0 || m_constructionTimer == null || b_upgrading)
			{
				jsonObject.Put("lvl", new LogicJSONNumber(i_upgLevel));
			}
			else
			{
				jsonObject.Put("lvl", new LogicJSONNumber(-1));
			}

			if (m_villageType == 1 && m_constructionTimer != null)
			{
				jsonObject.Put("const_t", new LogicJSONNumber(m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime())));
			}

			LogicTrapData data = GetTrapData();

			if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					jsonObject.Put(layoutComponent.GetLayoutVariableNameAirMode(0, false), new LogicJSONBoolean(IsAirMode(layoutId, false)));
				}
			}

			if (data.GetDirectionCount() > 0)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					jsonObject.Put(layoutComponent.GetLayoutVariableNameTrapDirection(0, false), new LogicJSONNumber(GetTrapDirection(layoutId, false)));
				}
			}

			if (saveState)
			{
				// v17.360.13 LogicTrap::saveSnapShot (0x100B324B8)
				bool triggered = GetTriggerComponent().IsTriggered();
				int triggerCount = triggered ? i_value456 + 1 : i_value456;

				if (triggered && triggerCount >= data.GetCapitalTriggerCount())
				{
					jsonObject.Put("triggered", new LogicJSONBoolean(true));
				}
				else if (triggerCount >= 1)
				{
					jsonObject.Put("triggerc", new LogicJSONNumber(triggerCount));
				}
			}

			base.SaveToSnapshot(jsonObject, layoutId, saveState);
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LoadUpgradeLevel(jsonObject);

			LogicTrapData data = GetTrapData();

			if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
					{
						LogicJSONBoolean airModeObject = jsonObject.GetJSONBoolean(layoutComponent.GetLayoutVariableNameAirMode(i, false));
						m_useAirMode[i] = airModeObject != null && airModeObject.IsTrue();

						LogicJSONBoolean draftAirModeObject = jsonObject.GetJSONBoolean(layoutComponent.GetLayoutVariableNameAirMode(i, true));
						m_draftUseAirMode[i] = draftAirModeObject != null && draftAirModeObject.IsTrue();
					}

					LogicTriggerComponent triggerComponent = GetTriggerComponent();
					bool airMode = m_useAirMode[m_level.GetLayoutIndex()];

					triggerComponent.SetAirTrigger(airMode);
					triggerComponent.SetGroundTrigger(!airMode);
				}
			}

			if (data.GetDirectionCount() > 0)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
					{
						LogicJSONNumber trapDistanceObject = jsonObject.GetJSONNumber(layoutComponent.GetLayoutVariableNameTrapDirection(i, false));

						if (trapDistanceObject != null)
						{
							m_direction[i] = trapDistanceObject.GetIntValue();
						}

						LogicJSONNumber draftTrapDistanceObject = jsonObject.GetJSONNumber(layoutComponent.GetLayoutVariableNameTrapDirection(i, true));

						if (draftTrapDistanceObject != null)
						{
							m_draftDirection[i] = draftTrapDistanceObject.GetIntValue();
						}
					}
				}
			}

			if (LogicDataTables.GetGlobals().UseSmartSpringTraps() && data.GetEjectHousingLimit(0) >= 1)
			{
				GetTriggerComponent().SetValue28(data.GetEjectHousingLimit(i_upgLevel));
			}

			m_level.GetWorkerManagerById(m_data.GetVillageType()).DeallocateWorker(this);

			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			b_upgrading = false;
			i_value452 = 0;

			LogicJSONNumber constTimeObject = jsonObject.GetJSONNumber("const_t");

			if (IsCapitalObject())
			{
				i_value452 = LogicJSONHelper.GetInt(jsonObject, "ccc", 0);
				b_upgrading = i_upgLevel >= 0 && i_value452 > 0;
			}
			else if (constTimeObject != null)
			{
				int constTime = constTimeObject.GetIntValue();

				if (!LogicDataTables.GetGlobals().ClampBuildingTimes())
				{
					if (i_upgLevel < data.GetUpgradeLevelCount() - 1)
					{
						constTime = LogicMath.Min(constTime, data.GetConstructionTime(i_upgLevel + 1, m_level));
					}
				}

				m_constructionTimer = new LogicTimer();
				m_constructionTimer.StartTimer(constTime, m_level.GetLogicTime(), false, -1);

				LogicJSONNumber constTimeEndObject = jsonObject.GetJSONNumber("const_t_end");

				if (constTimeEndObject != null)
				{
					m_constructionTimer.SetEndTimestamp(constTimeEndObject.GetIntValue());
				}

				LogicJSONNumber conffObject = jsonObject.GetJSONNumber("con_ff");

				if (conffObject != null)
				{
					m_constructionTimer.SetFastForward(conffObject.GetIntValue());
				}

				m_workerId = LogicJSONHelper.GetInt(jsonObject, "worker_id", 0);
				m_tempWorker = LogicJSONHelper.GetBool(jsonObject, "temp_worker");
				m_level.GetWorkerManagerById(m_data.GetVillageType()).AllocateWorker(this);
				b_upgrading = i_upgLevel != -1;
			}

			LogicJSONBoolean disarmed = jsonObject.GetJSONBoolean("needs_repair");
			b_disarmed = disarmed != null && disarmed.IsTrue();

			SetUpgradeLevel(i_upgLevel);
			base.Load(jsonObject);
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			if (m_data.GetVillageType() == 1)
			{
				Load(jsonObject);
				return;
			}

			LogicTrapData data = GetTrapData();

			LoadUpgradeLevel(jsonObject);

			if (data.HasAlternativeMode() || data.GetSpawnedCharAir() != null && data.GetSpawnedCharGround() != null)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
					{
						LogicJSONBoolean airModeObject = jsonObject.GetJSONBoolean(layoutComponent.GetLayoutVariableNameAirMode(i, false));
						m_useAirMode[i] = airModeObject != null ? airModeObject.IsTrue() : i > 0 && m_useAirMode[0];
					}
				}

				LogicTriggerComponent triggerComponent = GetTriggerComponent();

				bool airMode = m_useAirMode[m_level.GetWarLayout()];

				triggerComponent.SetAirTrigger(airMode);
				triggerComponent.SetGroundTrigger(!airMode);
			}

			if (data.GetDirectionCount() > 0)
			{
				LogicLayoutComponent layoutComponent = (LogicLayoutComponent)GetComponent(LogicComponentType.LAYOUT);

				if (layoutComponent != null)
				{
					for (int i = 0; i < LogicLevel.LAYOUT_COUNT; i++)
					{
						LogicJSONNumber trapDistanceObject = jsonObject.GetJSONNumber(layoutComponent.GetLayoutVariableNameTrapDirection(i, false));
						m_direction[i] = trapDistanceObject != null ? trapDistanceObject.GetIntValue() : i > 0 ? m_direction[0] : 0;
					}
				}
			}

			if (LogicDataTables.GetGlobals().UseSmartSpringTraps() && data.GetEjectHousingLimit(0) >= 1)
			{
				GetTriggerComponent().SetValue28(data.GetEjectHousingLimit(i_upgLevel));
			}

			m_level.GetWorkerManagerById(m_data.GetVillageType()).DeallocateWorker(this);

			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			b_upgrading = false;
			b_disarmed = false;
			i_value456 = 0;

			if (loadState)
			{
				// v17.360.13 LogicTrap::loadSnapShot (0x100B32C14)
				if (LogicJSONHelper.GetBool(jsonObject, "triggered"))
				{
					b_disarmed = true;
					GetTriggerComponent().SetTriggerToTrue();
					i_value456 = data.GetCapitalTriggerCount();
				}
				else
				{
					i_value456 = LogicJSONHelper.GetInt(jsonObject, "triggerc", 0);
				}
			}

			SetUpgradeLevel(i_upgLevel);
			base.LoadFromSnapshot(jsonObject, loadState);
		}

		public void LoadUpgradeLevel(LogicJSONObject jsonObject)
		{
			LogicJSONNumber lvlObject = jsonObject.GetJSONNumber("lvl");
			LogicTrapData data = GetTrapData();

			i_upgLevel = 0;

			if (lvlObject != null)
			{
				i_upgLevel = lvlObject.GetIntValue();
				int maxLvl = data.GetUpgradeLevelCount();

				if (i_upgLevel >= maxLvl)
				{
					Debugger.Warning(string.Format("LogicTrap::load() - Loaded upgrade level {0} is over max! (max = {1}) id {2} data id {3}",
												   lvlObject.GetIntValue(),
												   maxLvl,
												   m_globalId,
												   data.GetGlobalID()));
					i_upgLevel = maxLvl - 1;
				}
				else
				{
					if (i_upgLevel < -1)
					{
						Debugger.Error("LogicTrap::load() - Loaded an illegal upgrade level!");
					}
				}
			}
		}

		public override void LoadingFinished()
		{
			base.LoadingFinished();

			if (LogicDataTables.GetGlobals().ClampBuildingTimes())
			{
				if (IsCapitalObject())
				{
					if (i_value452 >= 1 && i_value452 >= GetTotalCapitalConstructionCost())
					{
						FinishConstruction(false);
					}
				}
				else if (m_constructionTimer != null)
				{
					int remainingSecs = m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());
					int totalSecs = IsMaxUpgradeLevel() ? 0 : GetTrapData().GetConstructionTime(i_upgLevel + 1, m_level);

					if (remainingSecs > totalSecs)
					{
						m_constructionTimer.StartTimer(totalSecs, m_level.GetLogicTime(), true,
															m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
					}
				}
			}

			if (m_listener != null)
			{
				m_listener.LoadedFromJSON();
			}
		}

		public override LogicGameObjectType GetGameObjectType()
		{
			return LogicGameObjectType.TRAP;
		}

		public override int GetWidthInTiles()
		{
			return GetTrapData().GetWidth();
		}

		public override int GetHeightInTiles()
		{
			return GetTrapData().GetHeight();
		}

		public int GetUpgradeLevel()
		{
			return i_upgLevel;
		}

		public bool IsConstructing()
		{
			return m_constructionTimer != null || i_value452 > 0;
		}

		public bool IsUpgrading()
		{
			return IsConstructing() && b_upgrading;
		}

		public LogicTimer GetConstructionTimer()
		{
			return m_constructionTimer;
		}

		public int GetRemainingConstructionTime()
		{
			if (m_constructionTimer != null)
			{
				return m_constructionTimer.GetRemainingSeconds(m_level.GetLogicTime());
			}

			return 0;
		}

		public int GetRemainingConstructionTimeMS()
		{
			if (m_constructionTimer != null)
			{
				return m_constructionTimer.GetRemainingMS(m_level.GetLogicTime());
			}

			return 0;
		}

		public void StartUpgrading()
		{
			if (m_constructionTimer != null)
			{
				m_constructionTimer.Destruct();
				m_constructionTimer = null;
			}

			LogicTrapData data = GetTrapData();

			b_upgrading = true;

			if (IsCapitalObject())
			{
				i_value452 = 0;
				return;
			}

			int buildTime = data.GetConstructionTime(i_upgLevel + 1, m_level);

			if (buildTime <= 0)
			{
				FinishConstruction(false);
			}
			else
			{
				m_level.GetWorkerManagerById(data.GetVillageType()).AllocateWorker(this);

				m_constructionTimer = new LogicTimer();
				m_constructionTimer.StartTimer(buildTime, m_level.GetLogicTime(), true, m_level.GetHomeOwnerAvatarChangeListener().GetCurrentTimestamp());
			}

			m_level.GetActionsTracker().StartedUpgrade(m_data);
		}

		public void CancelConstruction()
		{
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

			if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
			{
				if (IsConstructing())
				{
					m_constructionTimer?.Destruct();
					m_constructionTimer = null;
					i_value452 = 0;

					int upgLevel = i_upgLevel;

					if (b_upgrading)
					{
						SetUpgradeLevel(i_upgLevel);
						upgLevel += 1;
					}

					if (!IsCapitalObject())
					{
						LogicTrapData data = GetTrapData();
						LogicResourceData buildResourceData = data.GetBuildResource();
						int buildCost = data.GetBuildCost(upgLevel, m_level);
						int refundedCount = LogicMath.Max(LogicDataTables.GetGlobals().GetBuildCancelMultiplier() * buildCost / 100, 0);

						homeOwnerAvatar.CommodityCountChangeHelper(0, buildResourceData, refundedCount);

						m_level.GetWorkerManagerById(m_data.GetVillageType()).DeallocateWorker(this);
					}

					if (upgLevel != 0)
					{
						if (m_listener != null)
						{
							m_listener.RefreshState();
						}
					}
					else
					{
						GetGameObjectManager().RemoveGameObject(this);
					}
				}
			}
		}

		public int GetRequiredTownHallLevelForUpgrade()
		{
			// v17.360.13 LogicTrap::getRequiredTownHallLevelForUpgrade (0x100B33B74)
			int nextLevel = LogicMath.Min(i_upgLevel + 1, GetTrapData().GetUpgradeLevelCount() - 1);

			if (IsCapitalObject() && m_level.GetValue1296().GetInstanceID() == 0)
			{
				return ((LogicCapitalTrapData)m_data).GetRequiredCapitalHallLevel(nextLevel);
			}

			return GetTrapData().GetRequiredTownHallLevel(nextLevel);
		}

		public bool CanUpgrade(bool canCallListener)
		{
			if (!IsConstructing() && !IsMaxUpgradeLevel())
			{
				if (m_level.GetTownHallLevel(m_villageType) >= GetRequiredTownHallLevelForUpgrade())
				{
					return true;
				}

				if (canCallListener)
				{
					m_level.GetGameListener().TownHallLevelTooLow(GetRequiredTownHallLevelForUpgrade());
				}
			}

			return false;
		}

		public bool IsMaxUpgradeLevel()
		{
			return i_upgLevel >= GetTrapData().GetUpgradeLevelCount() - 1;
		}

		public bool SpeedUpConstruction(int costType)
		{
			// v17.360.13 LogicTrap::speedUpConstruction
			if (!IsConstructing())
			{
				return false;
			}

			LogicClientAvatar playerAvatar = m_level.GetPlayerAvatar();
			int speedUpCost = LogicGamePlayUtil.GetSpeedUpCost(GetRemainingConstructionTime(), 0, m_villageType);

			if (costType == 1)
			{
				int boosterCost = LogicMath.Max(speedUpCost / LogicDataTables.GetGlobals().GetBoosterDiamondDivider(), 1);
				LogicBoosterData boosterData = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(m_data, playerAvatar, boosterCost);

				if (boosterData == null)
				{
					return false;
				}

				playerAvatar.CommodityCountChangeHelper(0, boosterData, -boosterCost);
			}
			else
			{
				if (!playerAvatar.HasEnoughDiamonds(speedUpCost, true, m_level))
				{
					return false;
				}

				playerAvatar.UseDiamonds(speedUpCost);
				playerAvatar.GetChangeListener().DiamondPurchaseMade(4, m_data.GetGlobalID(), i_upgLevel + (b_upgrading ? 2 : 1), speedUpCost, m_level.GetVillageType());
			}

			FinishConstruction(false);
			return true;
		}

		/// <summary>What the clan pays for the next level.</summary>
		public int GetTotalCapitalConstructionCost()
		{
			return GetTrapData().GetBuildCost(i_upgLevel + 1, m_level);
		}

		public override bool HasOngoingCapitalUpgrade()
		{
			return i_value452 > 0;
		}

		public override bool CanHaveCapitalUpgrade()
		{
			return IsCapitalObject() && CanUpgrade(false);
		}

		public override AllianceCapitalUpgradeEntry GetCapitalUpgradeEntry()
		{
			// v17.360.13 LogicTrap::getCapitalUpgradeEntry (0x100B3444C)
			return i_value452 > 0 || CanHaveCapitalUpgrade() ?
				new AllianceCapitalUpgradeEntry(this, false, i_upgLevel, i_value452, GetTotalCapitalConstructionCost()) : null;
		}

		public override LogicGameObject ApplyCapitalUpgradeEntry(AllianceCapitalUpgradeEntry entry)
		{
			// v17.360.13 LogicTrap::applyCapitalUpgradeEntry (0x100B34504)
			if (entry.GetValue36() != i_upgLevel)
			{
				Debugger.Print("Level mismatch in LogicTrap::applyCapitalUpgradeEntry");
				return this;
			}

			if (!IsUpgrading())
			{
				StartUpgrading();
			}

			int previousProgress = i_value452;

			i_value452 = LogicMath.Min(entry.GetValue40(), GetTotalCapitalConstructionCost());

			if (i_value452 >= GetTotalCapitalConstructionCost())
			{
				FinishConstruction(false);
			}
			else if (previousProgress <= 0)
			{
				m_listener?.RefreshState();
			}

			return this;
		}

		public bool IsAirMode(int layout, bool draft)
		{
			if (layout >= LogicLevel.LAYOUT_COUNT)
			{
				return false;
			}

			return draft ? m_draftUseAirMode[layout] : m_useAirMode[layout];
		}

		public void ToggleAirMode(int layout, bool draft)
		{
			bool[] array = m_useAirMode;

			if (draft)
			{
				array = m_draftUseAirMode;
			}

			array[layout] ^= true;

			if (m_listener != null)
			{
				m_listener.RefreshState();
			}
		}

		public void ToggleTrapDirection(int layout, bool draft)
		{
			int[] array = draft ? m_draftDirection : m_direction;
			int direction = array[layout] + 1;

			array[layout] = direction < GetTrapData().GetDirectionCount() ? direction : 0;

			m_listener.RefreshState();
		}

		public void SetTrapDirection(int layout, bool draft, int direction)
		{
			int[] array = draft ? m_draftDirection : m_direction;

			array[layout] = direction;

			m_listener.RefreshState();
		}

		public int GetTrapDirection(int layout, bool draft)
		{
			if (layout >= LogicLevel.LAYOUT_COUNT)
			{
				return 0;
			}

			return draft ? m_draftDirection[layout] : m_direction[layout];
		}

		public int GetThrowDirX(int direction)
		{
			return direction == 0 ? 256 : direction == 2 ? -256 : 0;
		}

		public int GetThrowDirY(int direction)
		{
			return direction == 1 ? 256 : direction == 3 ? -256 : 0;
		}

		public int GetAngle(int direction)
		{
			return direction >= 1 && direction <= 3 ? 90 * direction : 0;
		}

		public void ToggleDirection(int layout, bool draft)
		{
			ToggleTrapDirection(layout, draft);
		}

		public void SetDirection(int layout, bool draft, int direction)
		{
			SetTrapDirection(layout, draft, direction);
		}

		public int GetDirection(int layout, bool draft)
		{
			return GetTrapDirection(layout, draft);
		}

		public bool HasAirMode()
		{
			LogicTrapData data = (LogicTrapData)m_data;

			if (data.GetSpawnedCharAir() == null || data.GetSpawnedCharGround() == null)
			{
				return data.HasAlternativeMode();
			}

			return true;
		}
	}
}