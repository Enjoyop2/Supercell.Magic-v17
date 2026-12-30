using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Battle;
using Supercell.Magic.Logic.Calendar;
using Supercell.Magic.Logic.Command;
using Supercell.Magic.Logic.Command.Battle;
using Supercell.Magic.Logic.Command.Server;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Mode
{
	public class LogicGameMode
	{
		private const int REPLAY_LEAD_IN_SUB_TICKS = 187;

		private bool b_battleOver;
		private bool b_liveReplayMode;
		private bool b_value14; // the live replay has all commands of the attack
		private bool b_value116;

		private int i_state;
		private int i_visitType;
		private int i_currentTimestamp;
		private int i_debugFastForwardSecs;
		private int i_shieldTime;
		private int i_guardTime;
		private int i_personalBreakTime;
		private int i_startGuardTime;
		private int i_secondsSinceLastMaintenance;
		private int i_reengagementSeconds;
		private int i_value80; // sub tick up to which the commands of a replay are known
		private int m_value84 = -1; // milliseconds until the next stage of the battle, -1 when no stage change is going on
		private int i_value88; // remaining attack seconds while waiting for the next stage
		private int i_villageType;
		private int i_legendMatchmakingStartTimestamp;
		private int i_legendMatchmakingEndTimestamp;

		private readonly LogicLevel m_level;
		private readonly LogicCommandManager m_commandManager;
		private readonly LogicCalendar m_calendar;
		private readonly LogicConfiguration m_configuration;

		private LogicTimer m_battleTimer;
		private LogicReplay m_replay;
		private LogicBattleModifierData m_battleModifierData;

		public LogicGameMode()
		{
			m_level = new LogicLevel(this);
			m_commandManager = new LogicCommandManager(m_level);
			m_calendar = new LogicCalendar();
			m_calendar.SetLevel(m_level);
			m_configuration = new LogicConfiguration();
			i_currentTimestamp = -1;
		}

		public int GetValue84()
		{
			return m_value84;
		}

		public void Destruct()
		{
			m_level.Destruct();
			m_commandManager.Destruct();
			m_calendar.Destruct();

			if (m_battleTimer != null)
			{
				m_battleTimer.Destruct();
				m_battleTimer = null;
			}

			if (m_replay != null)
			{
				m_replay.Destruct();
				m_replay = null;
			}
		}

		public ChecksumHelper CalculateChecksum(LogicJSONObject root, bool includeGameObjects, bool includeAvatars = true)
		{
			ChecksumHelper checksum = new ChecksumHelper(root);

			checksum.StartObject("LogicGameMode");

			checksum.WriteValue("subtick", m_level.GetLogicTime().GetTick());
			checksum.WriteValue("m_currentTimestamp", i_currentTimestamp);

			if (includeAvatars)
			{
				if (m_level.GetHomeOwnerAvatar() != null)
				{
					checksum.StartObject("homeOwner");
					m_level.GetHomeOwnerAvatar().GetChecksum(checksum);
					checksum.EndObject();
				}

				if (m_level.GetVisitorAvatar() != null)
				{
					checksum.StartObject("visitor");
					m_level.GetVisitorAvatar().GetChecksum(checksum);
					checksum.EndObject();
				}
			}

			m_level.GetGameObjectManager().GetChecksum(checksum, includeGameObjects);

			if (m_calendar != null)
			{
				checksum.StartObject("calendar");
				m_calendar.GetChecksum(checksum);
				checksum.EndObject();
			}

			checksum.WriteValue("checksum", checksum.GetChecksum());
			checksum.EndObject();

			return checksum;
		}

		public LogicBattleModifierData GetBattleModifierData()
		{
			return m_battleModifierData;
		}

		private void SetBattleModifierData(LogicBattleModifierData data)
		{
			m_battleModifierData = data;

			if (data != null && m_level.GetBattleLog() != null)
			{
				m_level.GetBattleLog().SetBattleModifier(data.GetGlobalID());
			}
		}

		public LogicCommandManager GetCommandManager()
		{
			return m_commandManager;
		}

		public LogicLevel GetLevel()
		{
			return m_level;
		}

		public LogicConfiguration GetConfiguration()
		{
			return m_configuration;
		}

		public LogicCalendar GetCalendar()
		{
			return m_calendar;
		}

		public LogicReplay GetReplay()
		{
			return m_replay;
		}

		public int GetCurrentTime()
		{
			return 16 * m_level.GetLogicTime().GetTick() / 1000 + i_currentTimestamp + i_debugFastForwardSecs;
		}

		public int GetStartTime()
		{
			return i_currentTimestamp;
		}

		public int GetDebugFastForwardSecs()
		{
			return i_debugFastForwardSecs;
		}

		public void SetDebugFastForwardSecs(int secs)
		{
			i_debugFastForwardSecs = secs;
		}

		public int GetSecondsSinceLastMaintenance()
		{
			return i_secondsSinceLastMaintenance;
		}

		public int GetReengagementSeconds()
		{
			return i_reengagementSeconds;
		}

		/// <returns>true in a friendly challenge and in a friendly versus battle</returns>
		public bool GetValue116()
		{
			return b_value116;
		}

		public int GetVisitType()
		{
			if (i_state == 4)
			{
				return i_visitType;
			}

			return -1;
		}

		public int GetVillageType()
		{
			if (i_state == 1)
			{
				return i_villageType;
			}

			return -1;
		}

		/// <summary>The defender gets a part of what the attacker took, as long as it fits into the loot cart.</summary>
		private void AddLootToCart()
		{
			LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
			LogicSafeResourceStorageComponent lootCart = m_level.GetGameObjectManagerAt(0).GetLootCart()?.GetSafeResourceStorageComponent();

			if (lootCart != null)
			{
				for (int i = 0; i < resourceTable.GetItemCount(); i++)
				{
					LogicResourceData data = (LogicResourceData)resourceTable.GetItemAt(i);

					if (data.IsNormalResource())
					{
						int loot = m_level.GetBattleLog().GetStolenResource(data) * LogicDataTables.GetGlobals().GetLootCartDefensePercentage() / 100;
						int count = LogicMath.Min(LogicMath.Max(lootCart.GetCount(i), loot), lootCart.GetMax(i));

						if (count > lootCart.GetCount(i))
						{
							lootCart.SetCount(i, count);
						}
					}
				}
			}
		}

		/// <summary>
		///     Heroes use the ability that they still have. v17.360.13 LogicGameMode::setBattleOver (0x100DFEB6C).
		/// </summary>
		public void SetBattleOver(bool byPlayer = false)
		{
			if (b_battleOver)
			{
				return;
			}

			LogicBattleLog battleLog = m_level.GetBattleLog();

			battleLog.SetBattleEnded(LogicMath.Max(GetBattleSeconds(), 0));

			if (m_level.GetVillageType() == 1)
			{
				if (!byPlayer && battleLog.GetDestructionPercentage() == 100 && m_level.IsStageUnlocked(1, m_level.GetStage() + 1))
				{
					i_value88 = GetRemainingAttackSeconds(false);
					m_value84 = LogicMath.Max(1, LogicDataTables.GetGlobals().GetDelayBetweenStages());
					m_level.SetReadyForAttack(false);
					m_level.GetGameObjectManager().StageCompleted();
					m_level.GetGameListener().StageCompleted();
					return;
				}

				if (m_level.GetStage() > 0)
				{
					m_level.CombineStackedBattleLogs();
					battleLog = m_level.GetBattleLog();
				}
			}

			m_level.GetMissionManager().Tick();

			LogicArrayList<LogicComponent> components = m_level.GetComponentManager().GetComponents(LogicComponentType.COMBAT);

			for (int i = 0; i < components.Size(); i++)
			{
				LogicCombatComponent combatComponent = (LogicCombatComponent)components[i];

				if (combatComponent.GetParent().IsHero())
				{
					LogicTriggerHeroAbility.TryUseHeroAbility((LogicCharacter)combatComponent.GetParent(), m_level);
				}

				combatComponent.ClearBoosts();
			}

			if (i_state == 3)
			{
				i_state = 1;
				m_level.DefenseStateEnded();
			}
			else if (battleLog.GetBattleStarted())
			{
				LogicAvatar visitorAvatar = m_level.GetVisitorAvatar();
				LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();

				if (visitorAvatar.IsClientAvatar())
				{
					if (homeOwnerAvatar.IsClientAvatar())
					{
						HandlePlayerBattleResult((LogicClientAvatar)visitorAvatar, (LogicClientAvatar)homeOwnerAvatar);
					}
					else if (homeOwnerAvatar.IsNpcAvatar())
					{
						HandleNpcBattleResult((LogicClientAvatar)visitorAvatar, ((LogicNpcAvatar)homeOwnerAvatar).GetNpcData());
					}

					if (m_level.GetVillageType() == 0 && m_level.GetValue1296() == null && LogicNpcAvatar.GetTrainerAvatar(homeOwnerAvatar) == null && !m_level.GetValue1216())
					{
						((LogicClientAvatar)visitorAvatar).SaveUsedArmyToLastUsed(battleLog.GetCastedUnits(), battleLog.GetCastedSpells());

						if (i_state == 2 && !b_value116 && m_level.GetMissionManager().IsTutorialCompleted() &&
							LogicDataTables.GetGlobals().EnableAutomaticTraining())
						{
							visitorAvatar.SetVariableFlag(2, true);
						}
					}
				}
			}

			b_battleOver = true;
		}

		private int GetBattleSeconds()
		{
			if (m_battleTimer == null)
			{
				return 16 * m_level.GetLogicTime().GetTick() / 1000;
			}

			int npcLevelAttackTime = m_level.GetNpcLevelAttackTime();
			int attackLength = npcLevelAttackTime > 0 ? npcLevelAttackTime : LogicDataTables.GetGlobals().GetAttackLength(m_level.GetVillageType());

			return attackLength - GetRemainingAttackSeconds(true);
		}

		private void HandlePlayerBattleResult(LogicClientAvatar attacker, LogicClientAvatar defender)
		{
			LogicBattleLog battleLog = m_level.GetBattleLog();
			LogicArrayList<LogicDataSlot> deployedUnits = GetAllDeployedUnits();

			int originalAttackerScore = attacker.GetScore();
			int originalDefenderScore = defender.GetScore();
			int matchType = m_level.GetMatchType();
			int stars = 3 * battleLog.GetStage() + battleLog.GetStars();

			attacker.ResetEventBonusUnits();

			if (m_level.IsHomePvpBattle())
			{
				LogicGamePlayUtil.CalculateCombatScore(attacker, defender, stars, false, matchType == 4, battleLog.GetDestructionPercentage(),
													   m_calendar.GetStarBonusMultiplier(attacker), false, matchType == 10);

				if (defender.GetTownHallLevel() >= LogicDataTables.GetGlobals().GetLootCartEnabledTownHall())
				{
					AddLootToCart();
				}

				m_level.CheckShield(false);
				CheckTroopEventsProgress(attacker, deployedUnits, stars);

				int reducedDifficultyAttacksLeft = attacker.GetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT);

				if (reducedDifficultyAttacksLeft >= 1)
				{
					attacker.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT, reducedDifficultyAttacksLeft - 1);

					if (reducedDifficultyAttacksLeft == 1)
					{
						attacker.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_SOURCE, 0);
					}
				}

				if (i_state != 5 && matchType != 10 && battleLog.GetDestructionPercentage() >= 1 && !m_level.GetValue456())
				{
					StartVillageGuardOfDefender(defender);
				}

				LogicProgressTrackEventUtil.HandleLootForBattleEnd(m_level, i_currentTimestamp);
			}

			battleLog.SetAttackerScore(attacker.GetScore() - originalAttackerScore);
			battleLog.SetDefenderScore(defender.GetScore() - originalDefenderScore);
			battleLog.SetOriginalAttackerScore(originalAttackerScore);
			battleLog.SetOriginalDefenderScore(originalDefenderScore);

			if (i_state != 5)
			{
				TrackPlayerBattleResult(stars, deployedUnits);

				if (m_level.GetValue1216() && stars >= 1)
				{
					m_level.GetReengagementManager().FinishPart(LogicReengagementManager.PART_FIRST_ATTACK);
				}
			}
		}

		private void TrackPlayerBattleResult(int stars, LogicArrayList<LogicDataSlot> deployedUnits)
		{
			LogicBattleLog battleLog = m_level.GetBattleLog();
			LogicActionsTracker actionsTracker = m_level.GetActionsTracker();

			switch (m_level.GetMatchType())
			{
				case 1:
				case 4:
				case 10:
					actionsTracker.PvpHomeAttackResult(stars, battleLog.GetDestructionPercentage(), deployedUnits, battleLog.GetStolenResources());
					break;
				case 3:
				case 7:
					actionsTracker.FriendlyHomeAttackResult(stars, battleLog.GetDestructionPercentage(), deployedUnits);
					break;
				case 5:
					if (!m_level.GetArrangedWar() && stars > m_level.GetValue736())
					{
						actionsTracker.WarAttackWon(stars);

						if (m_level.GetWarType() == 2)
						{
							actionsTracker.LeagueWarStars(stars);
						}
					}

					break;
				case 8:
					if (m_level.IsBuilderPvpBattle())
					{
						actionsTracker.PvpBuilderAttackResult(stars, battleLog.GetDestructionPercentage() + 100 * battleLog.GetStage(), deployedUnits);
					}
					else
					{
						actionsTracker.FriendlyBuilderAttackResult(stars, battleLog.GetDestructionPercentage() + 100 * battleLog.GetStage(), deployedUnits);
					}

					break;
				case 13:
					if (!b_value116)
					{
						actionsTracker.CapitalRaidAttackResult(battleLog.GetStars() - battleLog.GetStartStars(),
															   battleLog.GetDestructionPercentage() - battleLog.GetStartDestructionPercentage(), deployedUnits,
															   battleLog.GetStolenResources());
						AddCapitalAttackBonus();
					}

					break;
			}
		}

		private void AddCapitalAttackBonus()
		{
			int bonus = LogicGamePlayUtil.GetCapitalAttackBonus(m_level);

			if (bonus >= 1)
			{
				LogicResourceData capitalResourceData = LogicDataTables.GetCapitalResourceData();
				LogicClientAvatar attacker = (LogicClientAvatar)m_level.GetVisitorAvatar();

				m_level.GetBattleLog().SetCapitalAttackBonus(bonus);

				int freeSpace = attacker.GetUnusedResourceCap(capitalResourceData);

				if (freeSpace >= 1)
				{
					attacker.AddCapitalResource(LogicMath.Min(freeSpace, bonus));
				}
			}
		}

		private void HandleNpcBattleResult(LogicClientAvatar attacker, LogicNpcData npcData)
		{
			LogicBattleLog battleLog = m_level.GetBattleLog();
			int stars = 3 * battleLog.GetStage() + battleLog.GetStars();

			LogicNpcData slot = npcData is LogicNpcData.LogicCalendarEventNpcData challenge ? challenge.GetEventSlot() : npcData;
			if (slot != null && slot.IsSinglePlayer() && stars > attacker.GetNpcStars(slot))
			{
				attacker.SetNpcStars(slot, stars);
				attacker.GetChangeListener().CommodityCountChanged(0, slot, stars);
			}

			m_level.GetActionsTracker().NpcStarsWon(stars, npcData, battleLog.GetStolenResources());
		}

		/// <summary>Every third defense without a shield brings the guard of the league.</summary>
		private void StartVillageGuardOfDefender(LogicClientAvatar defender)
		{
			int defenseCount = defender.GetCurrentDefenseCountSinceShield() + 1;

			defender.SetCurrentDefenseCountSinceShield(defenseCount);
			defender.GetChangeListener().DefenseVillageGuardCounterChanged(defenseCount);

			int villageGuardMins = (defenseCount & 0xFFFFFF) % 3 == 0
				? defender.GetLeagueTypeData().GetVillageGuardInMins()
				: LogicDataTables.GetGlobals().GetDefaultDefenseVillageGuard();

			m_level.GetHome().GetChangeListener().GuardActivated(60 * villageGuardMins);

			Debugger.HudPrint(string.Format("Battle end. No Shield, Village Guard for defender: {0}", villageGuardMins));
		}

		/// <summary>Troops, heroes and spells of the attacker together with those of the clan.</summary>
		public LogicArrayList<LogicDataSlot> GetAllDeployedUnits()
		{
			LogicBattleLog battleLog = m_level.GetBattleLog();
			LogicArrayList<LogicUnitSlot> allianceUnits = battleLog.GetCastedAllianceUnits();
			LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

			for (int i = 0; i < battleLog.GetCastedUnits().Size(); i++)
			{
				LogicDataSlot.AddCount(units, battleLog.GetCastedUnits()[i].GetData(), battleLog.GetCastedUnits()[i].GetCount());
			}

			for (int i = 0; i < allianceUnits.Size(); i++)
			{
				LogicDataSlot.AddCount(units, allianceUnits[i].GetData(), allianceUnits[i].GetCount());
			}

			for (int i = 0; i < battleLog.GetCastedSpells().Size(); i++)
			{
				LogicDataSlot.AddCount(units, battleLog.GetCastedSpells()[i].GetData(), battleLog.GetCastedSpells()[i].GetCount());
			}

			return units;
		}

		/// <summary>An attack with a star counts for the troop events whose units were used often enough in it.</summary>
		public void CheckTroopEventsProgress(LogicClientAvatar attacker, LogicArrayList<LogicDataSlot> units, int stars)
		{
			for (int i = 0; i < units.Size() && stars >= 1; i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)units[i].GetData();
				LogicCalendarUseTroop calendarUseTroopEvent = m_calendar.GetUseTroopEvents(data);

				if (calendarUseTroopEvent != null)
				{
					int count = attacker.GetUnitCounterForEvent(data);

					if (units[i].GetCount() >= count >> 16 && (ushort)count < calendarUseTroopEvent.GetParameter(0))
					{
						attacker.SetCommodityCount(6, data, count + 1);
						attacker.GetChangeListener().CommodityCountChanged(6, data, count + 1);
					}
				}
			}
		}

		public int GetState()
		{
			return i_state;
		}

		public int GetShieldRemainingSeconds()
		{
			return LogicMath.Max(LogicTime.GetTicksInSeconds(i_shieldTime - m_level.GetLogicTime().GetTick()), 0);
		}

		public void SetShieldRemainingSeconds(int secs)
		{
			i_shieldTime = LogicTime.GetSecondsInTicks(secs) + m_level.GetLogicTime().GetTick();

			int logicTime = m_level.GetLogicTime().GetTick();
			int startGuardTime = i_shieldTime;

			if (i_shieldTime < logicTime)
			{
				startGuardTime = logicTime;
			}

			i_startGuardTime = startGuardTime;
		}

		public int GetVillageGuardRemainingSeconds()
		{
			int startTime = i_startGuardTime - m_level.GetLogicTime().GetTick();

			if (startTime > 0)
			{
				startTime = 0;
			}

			return LogicMath.Max(LogicTime.GetTicksInSeconds(i_guardTime + startTime), 0);
		}

		public void SetVillageGuardRemainingSeconds(int secs)
		{
			i_guardTime = LogicTime.GetSecondsInTicks(secs);

			int logicTime = m_level.GetLogicTime().GetTick();
			int startGuardTime = logicTime;

			if (i_shieldTime >= logicTime)
			{
				startGuardTime = i_shieldTime;
			}

			i_startGuardTime = startGuardTime;
		}

		public int GetPersonalBreakRemainingSeconds()
		{
			return LogicMath.Max(LogicTime.GetTicksInSeconds(i_personalBreakTime - m_level.GetLogicTime().GetTick()), 0);
		}

		public void SetPersonalBreakRemainingSeconds(int secs)
		{
			i_personalBreakTime = LogicTime.GetSecondsInTicks(secs) + m_level.GetLogicTime().GetTick();
		}

		public void SaveToJSON(LogicJSONObject jsonObject)
		{
			m_level.SaveToJSON(jsonObject);
		}

		public void SubTick()
		{
			if (i_state == 1)
			{
				m_calendar.Update(GetCurrentTime(), m_level.GetHomeOwnerAvatar(), m_level);
			}

			m_commandManager.SubTick();
			m_level.SubTick();

			if (m_replay != null)
			{
				m_replay.SubTick();
			}

			if (m_value84 > 0)
			{
				m_value84 = LogicMath.Max(0, m_value84 - 16);
				if (m_value84 == 0 && i_state == 2)
				{
					if (m_level.GetMatchType() == 9)
					{
						LogicJSONObject next = m_level.GetBuilderBaseChallengeNextStage();
						if (next != null)
						{
							// LogicGameMode::subTick (0x100DFE9C0) executes 1628 locally for the trainer.
							LogicBuilderBaseBattleNextStageCommand command = new LogicBuilderBaseBattleNextStageCommand();
							LogicJSONObject json = new LogicJSONObject();
							json.Put("t", new LogicJSONNumber(-1));
							json.Put("s", new LogicJSONNumber(m_level.GetStage() + 1));
							json.Put("data", new LogicJSONString(LogicJSONParser.CreateJSONString(next)));
							command.LoadFromJSON(json);
							command.Execute(m_level);
							command.Destruct();
						}
					}
					else
						m_level.GetGameListener().ReadyForNextStageAttack();
				}
			}
		}

		/// <returns>true once the battle is over</returns>
		public bool UpdateOneSubTick()
		{
			LogicTime time = m_level.GetLogicTime();

			if (i_state != 2 || !b_battleOver)
			{
				SubTick();

				if (time.IsFullTick())
				{
					m_level.Tick();
				}
			}

			if (m_level.IsInCombatState() && m_value84 == -1)
			{
				if (m_battleTimer != null && m_battleTimer.GetRemainingSeconds(time) == 0 || m_level.GetBattleEndPending())
				{
					SetBattleOver(m_level.GetBattleEndPending() && m_level.GetValue666());
				}
			}

			m_level.IncreaseSubTick();

			return b_battleOver;
		}

		public void StartDefendState(LogicAvatar avatar)
		{
			if (i_state == 1 || i_state == 3)
			{
				i_state = 3;
				b_battleOver = false;
				m_level.DefenseStateStarted(avatar);
			}
			else
			{
				Debugger.Error("startDefendState called from invalid state");
			}
		}

		/// <summary>The clock of a goblin village with an attack time starts now, any other clock goes on from the length of the attack.</summary>
		public void EndAttackPreparation()
		{
			int npcLevelAttackTime = m_level.GetNpcLevelAttackTime();

			if (npcLevelAttackTime >= 1)
			{
				if (m_battleTimer == null)
				{
					m_battleTimer = new LogicTimer();
					m_battleTimer.StartTimer(npcLevelAttackTime, m_level.GetLogicTime(), false, -1);
				}
			}
			else if (m_battleTimer != null)
			{
				LogicGlobals globals = LogicDataTables.GetGlobals();

				int attackLength = globals.GetAttackLength(m_level.GetVillageType());
				int remainingPrepSecs = m_battleTimer.GetRemainingSeconds(m_level.GetLogicTime()) - attackLength;

				m_level.GetBattleLog().SetPrepTime(globals.GetAttackPreparationLengthForVillage(m_level.GetVillageType()) - remainingPrepSecs);

				if (remainingPrepSecs >= 1)
				{
					m_battleTimer.StartTimer(attackLength, m_level.GetLogicTime(), false, -1);
				}

				m_level.GetPlayerAvatar()?.GetChangeListener()?.BattleFeedback(5, 0);
			}
		}

		public bool IsInAttackPreparationMode()
		{
			if ((i_state == 2 || i_state == 5) && (m_level.GetHomeOwnerAvatar().IsClientAvatar() || m_level.GetValue1216()))
			{
				return GetRemainingAttackSeconds(false) > LogicDataTables.GetGlobals().GetAttackLength(m_level.GetVillageType());
			}

			int npcLevelAttackTime = m_level.GetNpcLevelAttackTime();

			return npcLevelAttackTime >= 1 && GetRemainingAttackSeconds(false) == npcLevelAttackTime;
		}

		public bool IsBattleOver()
		{
			return b_battleOver;
		}

		/// <param name="noMinimum">false: a running battle has at least 1 second left</param>
		public int GetRemainingAttackSeconds(bool noMinimum)
		{
			if (i_state != 2 && i_state != 5 || b_battleOver)
			{
				return 0;
			}

			if (m_level.GetValue923())
			{
				return 1;
			}

			if (m_value84 >= 0)
				return i_value88;

			int remainingSecs = m_battleTimer != null
				? m_battleTimer.GetRemainingSeconds(m_level.GetLogicTime())
				: m_level.GetNpcLevelAttackTime();

			return LogicMath.Max(remainingSecs, noMinimum ? 0 : 1);
		}

		public int GetAttackTimerSecondsRemaining()
		{
			return m_battleTimer != null ? m_battleTimer.GetRemainingSeconds(m_level.GetLogicTime()) : 0;
		}

		/// <param name="previousAttackStars">the stars that the clan already has on this home</param>
		/// <param name="warType">1 a friendly war, 2 a war of the clan war league</param>
		public void LoadClanWarsAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
											int previousAttackStars, int warType, int currentTimestamp, LogicBattleModifierData battleModifierData = null)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadAttackState called from invalid state");
			}
			else
			{
				i_state = 2;
				i_currentTimestamp = currentTimestamp;
				LoadGlobalsAndEvents(home);
				StartPreparation(0);

				if (homeOwnerAvatar.IsClientAvatar())
				{
					m_level.SetMatchType(5, null);
					m_level.SetWarType(warType);
					m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
					SetBattleModifierData(battleModifierData);
					homeOwnerAvatar.SetSnapShotHeroes();
					m_level.SetValue736(previousAttackStars);
					m_level.FastForwardTime(secondsSinceLastSave);
					m_level.StripAndStoreHiddenObjects();
					m_level.LoadingFinished();
					m_replay = new LogicReplay(m_level, m_battleModifierData);
				}
				else
				{
					Debugger.Error("loadSnapSHotAttack called and home owner is not client avatar");
				}
			}
		}

		private void LoadGlobalsAndEvents(LogicClientHome home)
		{
			m_configuration.Load(LogicJSONParser.ParseObject(home.GetGlobalsJSON().Get()));
			m_calendar.Load(home.GetEventsJSON().Get(), i_currentTimestamp);
		}

		private void ApplyCapitalContext(CapitalLoadingContext capitalContext)
		{
			if (capitalContext != null)
			{
				m_level.ApplyContext(capitalContext);
			}
		}

		/// <summary>The clock of an attack starts with the preparation.</summary>
		private void StartPreparation(int villageType)
		{
			LogicGlobals globals = LogicDataTables.GetGlobals();

			m_battleTimer = new LogicTimer();
			m_battleTimer.StartTimer(globals.GetAttackLength(villageType) + globals.GetAttackPreparationLengthForVillage(villageType),
										  m_level.GetLogicTime(), false, -1);
		}

		/// <param name="skipPreSimulation">true: the replay starts with the preparation, false: shortly before the first command</param>
		public void LoadReplay(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, LogicArrayList<LogicCommand> commands, int endSubTick,
							   int currentTimestamp, int matchType, bool shadow, bool skipPreSimulation, LogicBattleModifierData battleModifierData = null,
							   CapitalLoadingContext capitalContext = null)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadReplay called from invalid state");
			}
			else
			{
				b_liveReplayMode = false;
				b_value14 = false;
				i_state = 5;
				i_currentTimestamp = currentTimestamp;

				if (home.GetGlobalsJSON().Get() != null)
				{
					m_configuration.Load((LogicJSONObject)LogicJSONParser.Parse(home.GetGlobalsJSON().Get()));
				}

				if (home.GetEventsJSON().Get() != null)
				{
					m_calendar.Load(home.GetEventsJSON().Get(), currentTimestamp);
				}

				StartPreparation(0);
				m_level.SetMatchType(matchType, null);
				m_level.SetShadow(shadow);
				SetBattleModifierData(battleModifierData);
				ApplyCapitalContext(capitalContext);
				m_level.SetHome(home, true, homeOwnerAvatar, visitorAvatar);
				m_level.LoadingFinished();
				i_value80 = endSubTick;

				for (int i = 0; i < commands.Size(); i++)
				{
					m_commandManager.AddCommand(commands[i]);
				}

				if (!skipPreSimulation)
				{
					PreSimulateUntilFirstCommand();
				}
			}
		}

		/// <summary>Plays everything up to 3 seconds before the first command of the player, or before the end without one. The progress of a mission is no command of the player.</summary>
		private void PreSimulateUntilFirstCommand()
		{
			LogicArrayList<LogicCommand> commands = m_commandManager.GetCommandList();
			int startSubTick = -1;

			for (int i = 0; i < commands.Size(); i++)
			{
				if (commands[i].GetCommandType() != LogicCommandType.MISSION_PROGRESS)
				{
					startSubTick = startSubTick == -1 ? commands[i].GetExecuteSubTick() : LogicMath.Min(startSubTick, commands[i].GetExecuteSubTick());
				}
			}

			if (startSubTick == -1)
			{
				startSubTick = i_value80;
			}

			while (startSubTick > m_level.GetLogicTime().GetTick() + REPLAY_LEAD_IN_SUB_TICKS)
			{
				UpdateOneSubTick();
			}
		}

		public void LoadLiveReplay(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int currentTimestamp, bool village2, int matchType,
								   LogicBattleModifierData battleModifierData = null, CapitalLoadingContext capitalContext = null)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadLiveReplay called from invalid state");
			}
			else
			{
				i_state = 5;
				i_currentTimestamp = currentTimestamp;
				LoadGlobalsAndEvents(home);
				StartPreparation(village2 ? 1 : 0);
				m_level.SetMatchType(matchType, null);
				SetBattleModifierData(battleModifierData);
				ApplyCapitalContext(capitalContext);
				m_level.SetHome(home, true, homeOwnerAvatar, visitorAvatar);
				m_level.LoadingFinished();
				i_value80 = 0;
				b_liveReplayMode = true;
				b_value14 = false;
			}
		}

		/// <param name="subTick">how far the attack is</param>
		/// <param name="preSimulate">true for a spectator who joins later</param>
		/// <param name="ignoreBattleEnd">false: the end of the battle ends the live replay at once</param>
		public void AppendLiveReplayCommands(LogicArrayList<LogicCommand> commands, int subTick, bool preSimulate, bool ignoreBattleEnd)
		{
			if (b_liveReplayMode)
			{
				i_value80 = subTick;

				for (int i = 0; commands != null && i < commands.Size(); i++)
				{
					m_commandManager.AddCommand(commands[i]);

					if (!ignoreBattleEnd && commands[i].GetCommandType() == LogicCommandType.END_COMBAT)
					{
						SetBattleOver();
						b_value14 = true;
					}
				}

				if (preSimulate)
				{
					PreSimulateUntilFirstCommand();
				}
			}
		}

		public void PreSimulateForLiveReplay(int subTicks)
		{
			for (int i = 0; i < subTicks; i++)
			{
				UpdateOneSubTick();
			}
		}

		public int GetSubticksBehindLiveReplayFeed()
		{
			return b_liveReplayMode ? i_value80 - m_level.GetLogicTime().GetTick() : 0;
		}

		public bool IsLiveReplayFullyPlayed()
		{
			return b_liveReplayMode && b_value14 && i_value80 <= m_level.GetLogicTime().GetTick();
		}

		/// <summary>A live replay shows the clock of the attack, any other one the time until its end.</summary>
		public int GetRemainingReplaySeconds()
		{
			if (i_state != 5)
			{
				return 0;
			}

			if (b_liveReplayMode)
			{
				return GetRemainingAttackSeconds(false);
			}

			return LogicMath.Max((16 * (i_value80 - m_level.GetLogicTime().GetTick()) + 999) / 1000, 0);
		}

		/// <summary>The player looks at a home that they or their clan may attack.</summary>
		public bool IsScouting()
		{
			return i_state == 4 && (i_visitType > 9 || i_visitType >= 1 && i_visitType <= 5);
		}

		public bool IsWarScout()
		{
			return i_state == 4 && (i_visitType == 1 || i_visitType == 4 || i_visitType == 5);
		}

		/// <summary>War layouts do not show the obstacles of the home.</summary>
		public bool GetHideObstacles()
		{
			if (IsWarScout() || i_state == 4 && i_visitType == 3)
			{
				return true;
			}

			return m_level.GetMatchType() == 5 || m_level.GetMatchType() == 7 || i_state == 1 && i_villageType == 1;
		}

		/// <summary>Days since 1970.</summary>
		public int GetCurrentDayIndex()
		{
			return GetCurrentTime() / 86400;
		}

		public LogicAvatar GetClonedHomeOwner()
		{
			LogicAvatar homeOwnerAvatar = m_level.GetHomeOwnerAvatar();
			ByteStream stream = new ByteStream(0);

			if (homeOwnerAvatar.IsClientAvatar())
			{
				LogicClientAvatar clientAvatar = new LogicClientAvatar();

				((LogicClientAvatar)homeOwnerAvatar).Encode(stream);
				stream.ResetOffset();
				clientAvatar.Decode(stream);

				return clientAvatar;
			}

			LogicNpcAvatar npcAvatar = new LogicNpcAvatar();

			((LogicNpcAvatar)homeOwnerAvatar).Encode(stream);
			stream.ResetOffset();
			npcAvatar.Decode(stream);

			return npcAvatar;
		}

		/// <summary>The guard starts when the shield ends.</summary>
		public bool IsVillageGuardActive()
		{
			return GetShieldRemainingSeconds() == 0 && GetVillageGuardRemainingSeconds() > 0;
		}

		public int GetTimeUntilVillageGuardEndSeconds()
		{
			return GetShieldRemainingSeconds() + GetVillageGuardRemainingSeconds();
		}

		/// <param name="secondsUntilStart">0: the search starts when it ends</param>
		public void SetLegendMatchmakingTimestamps(int secondsUntilEnd, int secondsUntilStart)
		{
			int currentTime = GetCurrentTime();

			i_legendMatchmakingEndTimestamp = currentTime + secondsUntilEnd;
			i_legendMatchmakingStartTimestamp = currentTime + (secondsUntilStart != 0 ? secondsUntilStart : secondsUntilEnd);
		}

		/// <summary>How long the layout for the Legend League (12) stays as it is. It can change at once as long as a building has no place in it.</summary>
		public int GetLegendLayoutCooldownTicks(int cooldownTicks)
		{
			if (cooldownTicks < 1)
			{
				return 0;
			}

			LogicGameObjectManager gameObjectManager = m_level.GetGameObjectManagerAt(0);
			LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

			for (int i = 0; i < buildingTable.GetItemCount(); i++)
			{
				LogicData data = buildingTable.GetItemAt(i);

				if (LogicGamePlayUtil.TriggersCooldown(data))
				{
					int count = gameObjectManager.GetGameObjectCountByData(data);

					if (count >= 1 && gameObjectManager.GetBuildingTypeCountByLayout(data, 12) != count)
					{
						return 0;
					}
				}
			}

			if (i_legendMatchmakingEndTimestamp < 1)
			{
				return cooldownTicks;
			}

			int currentTime = GetCurrentTime();
			int remainingSecs = i_legendMatchmakingEndTimestamp - currentTime;

			if (currentTime < i_legendMatchmakingStartTimestamp)
			{
				if (currentTime + cooldownTicks / 15 < i_legendMatchmakingStartTimestamp)
				{
					return 0;
				}
			}
			else if (remainingSecs <= 0)
			{
				return cooldownTicks;
			}

			return LogicMath.Min(15 * remainingSecs, cooldownTicks);
		}

		public void LoadHomeState(LogicClientHome home, LogicAvatar homeOwnerAvatar, int secondsSinceLastSave, int villageType, int currentTimestamp,
								  int secondsSinceLastMaintenance, int reengagementSeconds, CapitalLoadingContext capitalContext = null)
		{
			if (villageType == 2)
			{
				m_level.SetCurrentVillageType(1);
			}

			if (home != null)
			{
				bool villageChanged = false;

				i_state = 1;
				i_villageType = villageType;

				if (LogicDataTables.GetGlobals().StartInLastUsedVillage())
				{
					int lastUsedVillage = homeOwnerAvatar.GetVillageToGoTo() & 0xF;
					int lastUsedStage = homeOwnerAvatar.GetVillageToGoTo() >> 4;
					int startVillage = m_level.GetMissionManager().GetIsTravelMissionComplete(homeOwnerAvatar) ? lastUsedVillage : 0;

					if (startVillage > 1)
					{
						Debugger.Warning("VillageToGoTo too big");
					}

					// A player who was away for long starts in the main village.
					startVillage = startVillage != 0 && reengagementSeconds <= LogicDataTables.GetGlobals().GetAutoReturnMainVillageSeconds() ? 1 : 0;

					m_level.SetCurrentStage(startVillage != 0 ? lastUsedStage : 0);
					m_level.SetValue944(lastUsedStage);
					m_level.SetCurrentVillageType(startVillage);

					villageChanged = startVillage != lastUsedVillage;
				}

				i_secondsSinceLastMaintenance = secondsSinceLastMaintenance;
				i_reengagementSeconds = reengagementSeconds;
				i_currentTimestamp = currentTimestamp;
				LoadGlobalsAndEvents(home);
				ApplyCapitalContext(capitalContext);
				m_level.SetHome(home, false, homeOwnerAvatar, null);
				m_level.FastForwardTime(secondsSinceLastSave);

				if (LogicDataTables.GetGlobals().UseVillageObjects())
				{
					m_level.AddVillageObjects();
				}

				homeOwnerAvatar.DeliverWarLoot(m_level);
				homeOwnerAvatar.ChangeHeroModesToPrevious();
				homeOwnerAvatar.InvalidatePreviousHeroModes();

				m_level.LoadingFinished();

				if (villageChanged)
				{
					m_level.SaveCurrentVillageType();
				}

				i_shieldTime = LogicTime.GetSecondsInTicks(home.GetShieldDurationSeconds());
				i_guardTime = LogicTime.GetSecondsInTicks(home.GetGuardDurationSeconds());
				i_personalBreakTime = LogicTime.GetSecondsInTicks(home.GetPersonalBreakSeconds());

				int logicTime = m_level.GetLogicTime().GetTick();
				int startGuardTime = logicTime;

				if (i_shieldTime >= logicTime)
				{
					startGuardTime = i_shieldTime;
				}

				i_startGuardTime = startGuardTime;

				if (homeOwnerAvatar.IsClientAvatar())
				{
					LogicCalendar.InitPrizeShopItemDeliverables(m_level, (LogicClientAvatar)homeOwnerAvatar);
				}
			}
		}

		public void LoadNpcAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int currentTimestamp)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadAttackState called from invalid state");
			}
			else
			{
				i_state = 2;
				i_currentTimestamp = currentTimestamp;
				LoadGlobalsAndEvents(home);

				if (homeOwnerAvatar.IsNpcAvatar())
				{
					LogicNpcData npcData = ((LogicNpcAvatar)homeOwnerAvatar).GetNpcData();
					LogicResourceData goldData = LogicDataTables.GetGoldData();
					LogicResourceData elixirData = LogicDataTables.GetElixirData();
					LogicResourceData darkElixirData = LogicDataTables.GetDarkElixirData();

					homeOwnerAvatar.SetResourceCount(goldData, LogicMath.Max(homeOwnerAvatar.GetResourceCount(goldData) - visitorAvatar.GetLootedNpcGold(npcData), 0));
					homeOwnerAvatar.SetResourceCount(elixirData, LogicMath.Max(homeOwnerAvatar.GetResourceCount(elixirData) - visitorAvatar.GetLootedNpcElixir(npcData), 0));
					homeOwnerAvatar.SetResourceCount(darkElixirData,
													 LogicMath.Max(homeOwnerAvatar.GetResourceCount(darkElixirData) - visitorAvatar.GetLootedNpcDarkElixir(npcData), 0));

					m_level.SetNpcData(npcData);
					m_level.SetMatchType(npcData != null ? npcData.GetMatchType() : 2, null);
					m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
					m_level.FastForwardTime(secondsSinceLastSave);
					m_level.LoadingFinished();

					if (m_level.RecordNpcReplay())
					{
						m_replay = new LogicReplay(m_level, null);
					}
				}
				else
				{
					Debugger.Error("loadNpcAttackState called and home owner is not npc avatar");
				}
			}
		}

		public void LoadNpcDuelState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int currentTimestamp)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadNpcDuelState called from invalid state");
			}
			else
			{
				i_state = 2;
				i_currentTimestamp = currentTimestamp;
				LoadGlobalsAndEvents(home);

				m_level.SetMatchType(9, null);
				m_level.SetCurrentVillageType(1);

				if (homeOwnerAvatar.IsNpcAvatar())
				{
					m_level.SetNpcData(((LogicNpcAvatar)homeOwnerAvatar).GetNpcData());
				}

				m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
				m_level.FastForwardTime(secondsSinceLastSave);
				m_level.LoadingFinished();
			}
		}

		public void LoadVisitState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int visitType, int currentTimestamp,
								   LogicBattleModifierData battleModifierData = null, CapitalLoadingContext capitalContext = null)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadVisitState called from invalid state");
			}
			else
			{
				i_state = 4;
				i_currentTimestamp = currentTimestamp;
				LoadGlobalsAndEvents(home);
				i_visitType = visitType;

				if (visitType != 0)
				{
					homeOwnerAvatar.SetSnapShotHeroes();

					if (visitType == 4 || visitType == 5)
					{
						m_level.SetWarType(1);
					}
					else if (visitType == 6)
					{
						m_level.SetCurrentVillageType(1);
					}
				}

				m_level.SetNpcVillage(homeOwnerAvatar.IsNpcAvatar());
				ApplyCapitalContext(capitalContext);
				m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
				SetBattleModifierData(battleModifierData);
				m_level.FastForwardTime(secondsSinceLastSave);

				homeOwnerAvatar.DeliverWarLoot(m_level);

				m_level.LoadingFinished();
			}
		}

		public void LoadMatchedAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
										   int secondsSinceLastMaintenance, int currentTimestamp, bool legendLeague, bool shadow, CapitalLoadingContext capitalContext = null)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadAttackState called from invalid state");
			}
			else
			{
				i_state = 2;
				i_currentTimestamp = currentTimestamp;
				i_secondsSinceLastMaintenance = secondsSinceLastMaintenance;
				LoadGlobalsAndEvents(home);
				StartPreparation(0);

				if (homeOwnerAvatar.IsClientAvatar())
				{
					if (capitalContext != null)
					{
						m_level.ApplyContext(capitalContext);
						m_level.SetMatchType(13, null);
						m_level.StripAndStoreHiddenObjects();
					}
					else
					{
						m_level.SetMatchType(legendLeague ? 10 : 1, null);
					}

					m_level.SetShadow(shadow);
					m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
					m_level.FastForwardTime(secondsSinceLastSave);

					if (legendLeague)
					{
						m_level.StripAndStoreHiddenObjects();
						m_level.GetBattleLog().SetLegendaryMatch(true);
						homeOwnerAvatar.SetSnapShotHeroes();
					}
					else
					{
						homeOwnerAvatar.DeliverWarLoot(m_level);
					}

					m_level.LoadingFinished();
					m_replay = new LogicReplay(m_level, m_battleModifierData);
				}
				else
				{
					Debugger.Error("loadDirectAttackState called and home owner is not client avatar");
				}
			}
		}

		public void LoadRevengeAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
										   LogicLong revengeId, int secondsSinceLastMaintenance, int currentTimestamp)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadAttackState called from invalid state");
			}
			else
			{
				i_state = 2;
				i_currentTimestamp = currentTimestamp;
				i_secondsSinceLastMaintenance = secondsSinceLastMaintenance;
				LoadGlobalsAndEvents(home);
				StartPreparation(0);

				if (homeOwnerAvatar.IsClientAvatar())
				{
					m_level.SetMatchType(4, revengeId);
					m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
					m_level.FastForwardTime(secondsSinceLastSave);

					homeOwnerAvatar.DeliverWarLoot(m_level);

					m_level.LoadingFinished();
					m_replay = new LogicReplay(m_level, m_battleModifierData);
				}
				else
				{
					Debugger.Error("loadRevengeAttackState called and home owner is not client avatar");
				}
			}
		}

		// v17.360.13 LogicGameMode::loadNextStageAttack (0x100E014DC)
		public void LoadNextStageAttack(LogicJSONObject home)
		{
			m_battleTimer?.Destruct();
			m_battleTimer = null;
			if (m_level.GetNpcData() == null)
				StartPreparation(1);

			m_level.SetNextStageAttack(home);
			m_value84 = -1;
			i_value88 = 0;
			if (i_state == 5 && !b_liveReplayMode)
				PreSimulateUntilFirstCommand();
		}

		/// <param name="attackType">0 a friendly challenge, 1 one in the war layout, 2 an attack with a borrowed army, 3 a Builder Base battle, 4 a friendly one, 5 a Capital challenge</param>
		public void LoadDirectAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int attackType,
										  int currentTimestamp, LogicBattleModifierData battleModifierData = null, CapitalLoadingContext capitalContext = null)
		{
			if (i_state != 0)
			{
				Debugger.Error("loadAttackState called from invalid state");
			}
			else
			{
				bool builderBase = attackType == 3 || attackType == 4;

				i_state = 2;
				i_currentTimestamp = currentTimestamp;
				LoadGlobalsAndEvents(home);

				// LogicGameMode::loadDirectAttackState (0x100E00F0C). Only types 0, 1, 3 and 4 write this flag.
				if (builderBase)
				{
					b_value116 = attackType == 4;
				}

				if (attackType == 2)
				{
					m_level.SetValue1216(true);
				}
				else
				{
					StartPreparation(builderBase ? 1 : 0);

					if ((uint)attackType <= 1)
					{
						b_value116 = true;
					}
				}

				if (homeOwnerAvatar.IsClientAvatar())
				{
					m_level.SetMatchType(builderBase ? 8 : attackType == 1 ? 7 : 3, null);

					if (builderBase)
					{
						m_level.SetCurrentVillageType(1);
					}

					if (capitalContext != null)
					{
						m_level.ApplyContext(capitalContext);
						m_level.SetMatchType(11, null);
					}

					m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
					homeOwnerAvatar.SetSnapShotHeroes();
					SetBattleModifierData(battleModifierData);
					m_level.FastForwardTime(secondsSinceLastSave);
					m_level.LoadingFinished();
					m_replay = new LogicReplay(m_level, m_battleModifierData);
				}
				else
				{
					Debugger.Error("loadDirectAttackState called and home owner is not client avatar");
				}
			}
		}
	}
}