using System;
using System.Diagnostics;
using System.Threading.Tasks;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Avatar.Change;
using Supercell.Magic.Logic.Command;
using Supercell.Magic.Logic.Command.Battle;
using Supercell.Magic.Logic.Command.Server;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Logic.Home.Change;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Message.Home;
using Supercell.Magic.Logic.Mode;
using Supercell.Magic.Logic.Time;
using Supercell.Magic.Servers.Battle.Cluster;
using Supercell.Magic.Servers.Battle.Logic.Mode.Listener;
using Supercell.Magic.Servers.Battle.Session;
using Supercell.Magic.Servers.Battle.Util;
using Supercell.Magic.Servers.Core;
using Supercell.Magic.Servers.Core.Database;
using Supercell.Magic.Servers.Core.Helper;
using Supercell.Magic.Servers.Core.Network.Message;
using Supercell.Magic.Servers.Core.Network.Message.Account;
using Supercell.Magic.Servers.Core.Network.Message.Session;
using Supercell.Magic.Servers.Core.Settings;
using Supercell.Magic.Servers.Core.Util;
using Supercell.Magic.Titan.EXception;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Servers.Battle.Logic.Mode
{
	public class GameMode
	{
		public const long MAX_LOGIC_LOOP_TIME = 750L;

		private readonly BattleSession m_session;
		private readonly LogicGameMode m_logicGameMode;
		private readonly Stopwatch m_logicWatch;
		private readonly ServerCommandStorage m_serverCommandStorage;
		private readonly GameListener m_gameListener;

		private bool m_shouldDestruct;
		private bool m_destructed;

		private LogicLong m_liveReplayId;
		private LogicLong m_challengeStreamId;
		private LogicLong m_challengeAllianceId;
		private AvatarChangeListener m_avatarChangeListener;

		private GameMode(BattleSession session)
		{
			m_session = session;
			m_logicWatch = new Stopwatch();
			m_logicGameMode = new LogicGameMode();
			m_serverCommandStorage = new ServerCommandStorage(this, m_logicGameMode);
			m_gameListener = new GameListener(this);

			m_logicGameMode.GetLevel().SetGameListener(m_gameListener);
			m_logicGameMode.GetCommandManager().SetListener(m_serverCommandStorage);
		}

		public async void Destruct()
		{
			if (m_destructed)
				return;

			// Claim the simulation before handing a disconnected attack to a worker.
			// A second stop must not publish another result or advance the same battle.
			m_destructed = true;
			LogicLevel level = m_logicGameMode.GetLevel();
			string battleLog = null;
			string replay = null;
			try
			{
				if (m_logicGameMode.GetState() == 2 && level.GetBattleLog().GetBattleStarted())
				{
					if (!m_logicGameMode.IsBattleOver())
					{
						await Task.Run(SimulateEndAttackState);
						if (m_avatarChangeListener != null)
							SaveState();
					}

					if (m_challengeStreamId != null)
					{
						battleLog = LogicJSONParser.CreateJSONString(level.GetBattleLog().GenerateAttackerJSON());
						replay = LogicJSONParser.CreateJSONString(m_logicGameMode.GetReplay().GetJson(), 1536);
					}
				}
			}
			catch (Exception exception)
			{
				Logging.Error("GameMode.destruct: failed to finish attack: " + exception);
			}
			finally
			{
				level.GetHome().SetChangeListener(new LogicHomeChangeListener());
				level.GetPlayerAvatar().SetChangeListener(new LogicAvatarChangeListener());
				m_logicGameMode.Destruct();

				if (m_challengeStreamId != null)
					await EndChallenge(m_challengeAllianceId, m_challengeStreamId, m_liveReplayId, battleLog, replay);
			}
		}

		public void OnClientTurnReceived(int subTick, int checksum, LogicArrayList<LogicCommand> commands)
		{
			if (m_destructed || m_logicGameMode.GetState() == 4 || m_logicGameMode.GetState() == 5)
				return;

			int currentTimestamp = TimeUtil.GetTimestamp();
			int logicTimestamp = m_logicGameMode.GetStartTime() + LogicTime.GetTicksInSeconds(subTick);

			if (currentTimestamp + 1 >= logicTimestamp)
			{
				if (commands != null)
				{
					m_serverCommandStorage.CheckExecutableServerCommands(subTick, commands);

					for (int i = 0; i < commands.Size(); i++)
					{
						m_logicGameMode.GetCommandManager().AddCommand(commands[i]);
					}
				}

				int previousSubTick = m_logicGameMode.GetLevel().GetLogicTime().GetTick();

				try
				{
					m_logicWatch.Start();

					for (int i = 0, count = subTick - previousSubTick; i < count; i++)
					{
						m_logicGameMode.UpdateOneSubTick();

						if (m_logicWatch.ElapsedMilliseconds >= GameMode.MAX_LOGIC_LOOP_TIME)
						{
							Logging.Error(string.Format("GameMode.onClientTurnReceived: logic update stopped because it took too long. ({0}ms for {1} updates)",
														m_logicWatch.ElapsedMilliseconds, i));
							break;
						}
					}

					GameModeClusterManager.ReportLogicUpdateSpeed(m_logicWatch.ElapsedMilliseconds);
					m_logicWatch.Reset();
				}
				catch (LogicException exception)
				{
					Logging.Error("GameMode.onClientTurnReceived: logic exception thrown: " + exception + " (acc id: " + (long)m_session.AccountId + ")");
					ServerErrorMessage serverErrorMessage = new ServerErrorMessage();
					serverErrorMessage.SetErrorMessage(exception.Message);
					m_session.SendPiranhaMessage(serverErrorMessage, 1);
					m_session.SendMessage(new StopSessionMessage(), 1);
				}
				catch (Exception exception)
				{
					Logging.Error("GameMode.onClientTurnReceived: exception thrown: " + exception + " (acc id: " + (long)m_session.AccountId + ")");
					m_session.SendMessage(new StopSessionMessage(), 1);
				}

				CheckChecksum(checksum);

				if (m_avatarChangeListener != null)
					SaveState();
				UpdateLiveReplay();
				if (m_logicGameMode.IsBattleOver())
					m_shouldDestruct = true;
				if (m_shouldDestruct)
					m_session.DestructGameMode();
			}
			else
			{
				m_session.SendMessage(new StopSessionMessage(), 1);
			}
		}

		private void SimulateEndAttackState()
		{
			LogicLevel level = m_logicGameMode.GetLevel();
			LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
			LogicArrayList<LogicGameObject> characterList = gameObjectManager.GetGameObjects(LogicGameObjectType.CHARACTER);
			LogicArrayList<LogicGameObject> projectileList = gameObjectManager.GetGameObjects(LogicGameObjectType.PROJECTILE);
			LogicArrayList<LogicGameObject> spellList = gameObjectManager.GetGameObjects(LogicGameObjectType.SPELL);
			LogicArrayList<LogicGameObject> alliancePortalList = gameObjectManager.GetGameObjects(LogicGameObjectType.ALLIANCE_PORTAL);

			m_logicWatch.Start();

			while (!m_logicGameMode.IsBattleOver())
			{
				bool canStopBattle = !m_logicGameMode.GetConfiguration().GetBattleWaitForProjectileDestruction() || projectileList.Size() == 0;

				for (int i = 0; i < characterList.Size(); i++)
				{
					LogicCharacter character = (LogicCharacter)characterList[i];
					LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

					if (hitpointComponent != null && hitpointComponent.GetTeam() == 0)
					{
						LogicAttackerItemData data = character.GetAttackerItemData();

						if (data.GetDamage(0) > 0 &&
							(hitpointComponent.GetHitpoints() > 0 || m_logicGameMode.GetConfiguration().GetBattleWaitForDieDamage() && character.GetWaitDieDamage()))
						{
							canStopBattle = false;
						}
					}
				}

				for (int i = 0; i < spellList.Size(); i++)
				{
					LogicSpell spell = (LogicSpell)spellList[i];

					if (!spell.GetHitsCompleted() && (spell.GetSpellData().IsDamageSpell() || spell.GetSpellData().GetSummonTroop() != null))
						canStopBattle = false;
				}

				for (int i = 0; i < alliancePortalList.Size(); i++)
				{
					LogicAlliancePortal alliancePortal = (LogicAlliancePortal)alliancePortalList[i];

					if (alliancePortal.GetBunkerComponent().GetTeam() == 0 && !alliancePortal.GetBunkerComponent().IsEmpty())
						canStopBattle = false;
				}

				bool isEnded = canStopBattle || m_logicWatch.ElapsedMilliseconds >= 10000;

				if (isEnded)
				{
					LogicEndCombatCommand logicEndCombatCommand = new LogicEndCombatCommand();
					logicEndCombatCommand.SetExecuteSubTick(m_logicGameMode.GetLevel().GetLogicTime().GetTick());
					m_logicGameMode.GetCommandManager().AddCommand(logicEndCombatCommand);
				}

				m_logicGameMode.UpdateOneSubTick();

				if (isEnded)
					break;
			}

			m_logicWatch.Reset();

			if (!m_logicGameMode.IsBattleOver())
				m_logicGameMode.SetBattleOver();
			UpdateLiveReplay();
		}

		private void SaveState()
		{
			if (m_logicGameMode.GetState() == 1)
			{
				LogicJSONObject jsonObject = new LogicJSONObject(64);

				m_logicGameMode.SaveToJSON(jsonObject);

				ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(jsonObject, 1536)), out byte[] homeJSON);
				ServerMessageManager.SendMessage(new GameStateCallbackMessage
				{
					AccountId = m_logicGameMode.GetLevel().GetPlayerAvatar().GetId(),
					SessionId = m_session.Id,
					LogicClientAvatar = m_logicGameMode.GetLevel().GetPlayerAvatar(),
					AvatarChanges = m_avatarChangeListener.RemoveAvatarChanges(),
					ExecutedServerCommands = new LogicArrayList<LogicServerCommand>(),
					HomeJSON = homeJSON,
					RemainingShieldTime = m_logicGameMode.GetShieldRemainingSeconds(),
					RemainingGuardTime = m_logicGameMode.GetVillageGuardRemainingSeconds(),
					NextPersonalBreakTime = m_logicGameMode.GetPersonalBreakRemainingSeconds(),
					SaveTime = TimeUtil.GetTimestamp()
				}, 9);
			}
			else
			{
				ServerMessageManager.SendMessage(new GameStateCallbackMessage
				{
					AccountId = m_logicGameMode.GetLevel().GetPlayerAvatar().GetId(),
					SessionId = m_session.Id,
					LogicClientAvatar = m_logicGameMode.GetLevel().GetPlayerAvatar(),
					AvatarChanges = m_avatarChangeListener.RemoveAvatarChanges()
				}, 9);
			}
		}

		private void CheckChecksum(int clientChecksum)
		{
			LogicJSONObject debugJSON = new LogicJSONObject();
			ChecksumHelper checksum = m_logicGameMode.CalculateChecksum(debugJSON, EnvironmentSettings.Settings.ContentValidationModeEnabled);

			if (checksum.GetChecksum() != clientChecksum)
			{
				if (!GamePlaySettings.StrictChecksum)
				{
					Logging.Warning($"Battle checksum mismatch for {(long)m_session.AccountId} at tick {m_logicGameMode.GetLevel().GetLogicTime().GetTick()}");
					return;
				}

				OutOfSyncMessage outOfSyncMessage = new OutOfSyncMessage();

				outOfSyncMessage.SetSubTick(m_logicGameMode.GetLevel().GetLogicTime().GetTick());
				outOfSyncMessage.SetClientChecksum(clientChecksum);
				outOfSyncMessage.SetServerChecksum(checksum.GetChecksum());
				outOfSyncMessage.SetDebugJSON(debugJSON);

				m_session.SendPiranhaMessage(outOfSyncMessage, 1);
				m_shouldDestruct = true;
			}
		}

		private void UpdateLiveReplay()
		{
			var commands = m_serverCommandStorage.RemoveExecutedCommands();
			if (m_liveReplayId != null)
			{
				ServerMessageManager.SendMessage(new ClientUpdateLiveReplayMessage
				{
					AccountId = m_liveReplayId,
					SubTick = m_logicGameMode.GetLevel().GetLogicTime().GetTick(),
					Commands = commands
				}, 9);
			}
		}

		private static async Task EndChallenge(LogicLong allianceId, LogicLong streamId, LogicLong liveReplayId, string battleLog = null, string replay = null)
		{
			var result = new AllianceChallengeReportMessage
			{
				AccountId = allianceId,
				StreamId = streamId,
				LiveReplayId = liveReplayId,
				ReplayJSON = replay,
				BattleLog = battleLog
			};
			if (replay != null && battleLog != null)
				await ChallengeResults.SaveAsync(result);
			// Once spectators see the end, a restart must recover this attempt.
			ServerMessageManager.SendMessage(new EndLiveReplayMessage { AccountId = liveReplayId }, 9);
			ServerMessageManager.SendMessage(result, 11);
		}

		public void SetShouldDestruct()
		{
			m_shouldDestruct = true;
		}

		public BattleSession GetSession()
		{
			return m_session;
		}

		public LogicGameMode GetLogicGameMode()
		{
			return m_logicGameMode;
		}

		public LogicClientAvatar GetPlayerAvatar()
		{
			return m_logicGameMode.GetLevel().GetPlayerAvatar();
		}

		public AvatarChangeListener GetAvatarChangeListener()
		{
			return m_avatarChangeListener;
		}

		public static GameMode LoadFakeAttackState(BattleSession session, GameFakeAttackState state)
		{
			LogicClientHome home = state.Home;
			LogicClientAvatar homeOwnerAvatar = state.HomeOwnerAvatar;
			LogicClientAvatar playerAvatar = state.PlayerAvatar;

			int currentTimestamp = TimeUtil.GetTimestamp();
			int secondsSinceLastSave = state.SaveTime != -1 ? currentTimestamp - state.SaveTime : 0;
			int secondsSinceLastMaintenance = state.MaintenanceTime != -1 ? currentTimestamp - state.MaintenanceTime : 0;

			EnemyHomeDataMessage enemyHomeDataMessage = new EnemyHomeDataMessage();

			enemyHomeDataMessage.SetCurrentTimeInSecondsSinceEpoch(currentTimestamp);
			enemyHomeDataMessage.SetSecondsSinceLastSave(secondsSinceLastSave);
			enemyHomeDataMessage.SetSecondsToLatestMaintenance(secondsSinceLastMaintenance);
			enemyHomeDataMessage.SetLogicClientHome(home);
			enemyHomeDataMessage.SetOwnerLogicClientAvatar(homeOwnerAvatar);
			enemyHomeDataMessage.SetAttackerLogicClientAvatar(playerAvatar);
			enemyHomeDataMessage.SetAttackSource(1);
			enemyHomeDataMessage.Encode();

			CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
			CompressibleStringHelper.Uncompress(home.GetEventsJSON());
			CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

			try
			{
				GameMode gameMode = new GameMode(session);
				gameMode.m_logicGameMode.LoadDirectAttackState(home, homeOwnerAvatar, playerAvatar, secondsSinceLastSave, 0, currentTimestamp);
				session.SendPiranhaMessage(enemyHomeDataMessage, 1);
				return gameMode;
			}
			catch (Exception exception)
			{
				Logging.Error("GameMode.loadFakeAttackState: exception while the loading of attack state: " + exception);
			}

			return null;
		}

		public static GameMode LoadChallengeAttackState(BattleSession session, GameChallengeAttackState state)
		{
			try
			{
				LogicClientHome home = state.Home;
				LogicClientAvatar owner = GameUtil.LoadHomeOwnerAvatarFromHome(home);
				owner.SetCurrentHomeId(home.GetHomeId());

				int now = TimeUtil.GetTimestamp();
				int elapsed = state.SaveTime != -1 ? now - state.SaveTime : 0;
				int attackType = state.MapId == 1 ? 1 : 0;
				EnemyHomeDataMessage start = new EnemyHomeDataMessage();
				start.SetCurrentTimeInSecondsSinceEpoch(now);
				start.SetSecondsSinceLastSave(elapsed);
				start.SetSecondsToLatestMaintenance(0);
				start.SetLogicClientHome(home);
				start.SetOwnerLogicClientAvatar(owner);
				start.SetAttackerLogicClientAvatar(state.PlayerAvatar);
				// GameMode::updateLoading (0x100619cf0) selects direct attack types 0 and 1 from sources 5 and 6.
				start.SetAttackSource(attackType == 1 ? 6 : 5);
				start.SetLayoutType(state.MapId);
				start.SetBattleModifierData(state.BattleModifier);
				start.Encode();

				CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
				CompressibleStringHelper.Uncompress(home.GetEventsJSON());
				CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

				// Direct attacks use the frozen defender and disposable attacker. They never save either village.
				GameMode gameMode = new GameMode(session);
				gameMode.m_logicGameMode.LoadDirectAttackState(home, owner, state.PlayerAvatar, elapsed, attackType, now, state.BattleModifier);
				gameMode.m_challengeAllianceId = state.AllianceId;
				gameMode.m_challengeStreamId = state.StreamId;
				gameMode.m_liveReplayId = state.LiveReplayId;

				ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(gameMode.m_logicGameMode.GetReplay().GetJson())), out byte[] streamJSON);
				ServerMessageManager.SendMessage(new InitializeLiveReplayMessage
				{
					AccountId = gameMode.m_liveReplayId,
					StreamData = streamJSON
				}, 9);

				session.SendPiranhaMessage(start, 1);
				return gameMode;
			}
			catch (Exception exception)
			{
				Logging.Error("GameMode.loadChallengeAttackState: exception while loading attack: " + exception);
				_ = EndChallenge(state.AllianceId, state.StreamId, state.LiveReplayId);
				session.SendPiranhaMessage(new ChallengeFailedMessage(), 1);
				session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.HOME }, 9);
				return null;
			}
		}
	}
}