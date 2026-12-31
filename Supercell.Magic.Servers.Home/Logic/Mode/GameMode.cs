namespace Supercell.Magic.Servers.Home.Logic.Mode
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Threading.Tasks;
    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Avatar.Change;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Home.Change;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Offer;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;

    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Settings;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.War;

    using Supercell.Magic.Servers.Home.Cluster;
    using Supercell.Magic.Servers.Home.Logic.Mode.Listener;
    using Supercell.Magic.Servers.Home.Session;

    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Exception;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class GameMode
    {
        public const long MAX_LOGIC_LOOP_TIME = 750L;

        private readonly HomeSession m_session;
        private readonly LogicGameMode m_logicGameMode;
        private readonly Stopwatch m_logicWatch;
        private readonly ServerCommandStorage m_serverCommandStorage;
        private readonly GameListener m_gameListener;

        private bool m_shouldDestruct;
        private bool m_destructed;
        private bool m_gameDefenderLocked;
        private bool m_secondStageOffered;
        private BuilderBaseAttack m_builderBaseAttack;
        internal long LastBuilderBaseAttackId { get; set; }

        private Dictionary<LogicResourceProductionComponent, (int Loot, LogicJSONObject Timer)> m_revengeProducers;
        private byte[] m_villageAtAttackStart;
        private HomeChangeListener m_revengeProtection;
        private LogicLong m_unspentRevengeId;
        private Task<AvatarStreamEntry> m_revengeClaim;
        private LogicLong m_capitalClan;
        private int m_startingCapitalGold;
        private LogicLong m_liveReplayId;
        private LogicLong m_warId;
        private WarDefenderChangeListener m_warDefender;
        private AvatarChangeListener m_avatarChangeListener;
        private LogicNpcData m_npcToAttack;
        private StarBonusDeliveryEntry m_starBonusDelivery;

        private GameMode(HomeSession session)
        {
            this.m_session = session;
            this.m_logicWatch = new Stopwatch();
            this.m_logicGameMode = new LogicGameMode();
            this.m_serverCommandStorage = new ServerCommandStorage(this, this.m_logicGameMode);
            this.m_gameListener = new GameListener(this);

            this.m_logicGameMode.GetLevel().SetGameListener(this.m_gameListener);
            this.m_logicGameMode.GetCommandManager().SetListener(this.m_serverCommandStorage);
        }
        
        public async Task Destruct()
        {
            if (!this.m_destructed)
            {
                LogicLevel logicLevel = this.m_logicGameMode.GetLevel();

                if (this.m_builderBaseAttack != null)
                {
                    // Send the result before returning home on the same socket.
                    if (!this.m_logicGameMode.IsBattleOver())
                        BattleEndHelper.EndBattle(this.m_logicGameMode, true);
                    var result = this.m_builderBaseAttack.Result(this.m_logicGameMode, this.m_avatarChangeListener.RemoveAvatarChanges());
                    if (this.m_builderBaseAttack.Challenge != null)
                        _ = BuilderBaseAttack.EndChallenge(this.m_builderBaseAttack.Challenge, result, logicLevel.GetPlayerAvatar().GetName());
                    else
                        ServerMessageManager.SendMessage(result, this.m_session.GetSocket(9));
                }
                else if (this.m_capitalClan != null)
                    this.FinishCapitalAttack(logicLevel);
                else if (this.m_revengeProtection != null)
                    this.FinishRevenge();
                else if (!logicLevel.IsBorrowedArmyAttack() && this.m_logicGameMode.GetState() == 2 && logicLevel.GetBattleLog().GetBattleStarted())
                {
                    if (!this.m_logicGameMode.IsBattleOver())
                    {
                        if (this.HasPendingNpcStars())
                            this.SimulateEndAttackState();
                        else
                            await Task.Run(() => this.SimulateEndAttackState());
                        this.SaveState();
                    }

                    if (this.m_warId != null)
                        this.FinishWarAttack();
                    else if (logicLevel.GetMatchType() == 1)
                        this.CreateBattleReport();
                }
                else if (this.m_warId != null)
                {
                    WarAttackDelivery.Abort(this.m_warId, this.m_liveReplayId);
                }

                if (this.m_liveReplayId != null && logicLevel.GetMatchType() is 10 or 15)
                {
                    var result = logicLevel.GetBattleLog();
                    new LegendDayStore().Finish(this.m_liveReplayId, logicLevel.GetPlayerAvatar().GetId(),
                        ((LogicClientAvatar)logicLevel.GetHomeOwnerAvatar()).GetId(), result.GetStars(), result.GetDestructionPercentage(),
                        result.GetBattleStarted(), LogicJSONParser.CreateJSONString(this.m_logicGameMode.GetReplay().GetJson()));
                }

                if (this.m_liveReplayId != null)
                {
                    ServerMessageManager.SendMessage(new EndLiveReplayMessage
                    {
                        AccountId = this.m_liveReplayId
                    }, 9);
                }
                
                logicLevel.GetHome().SetChangeListener(new LogicHomeChangeListener());
                logicLevel.GetPlayerAvatar().SetChangeListener(new LogicAvatarChangeListener());

                this.m_logicGameMode.Destruct();
                this.m_destructed = true;
            }
        }
        
        public void OnClientTurnReceived(int subTick, int checksum, LogicArrayList<LogicCommand> commands)
        {
            if (this.m_destructed || this.m_logicGameMode.GetState() == 4 || this.m_logicGameMode.GetState() == 5)
                return;

            int currentTimestamp = TimeUtil.GetTimestamp();
            int logicTimestamp = this.m_logicGameMode.GetStartTime() + LogicTime.GetTicksInSeconds(subTick);

            if (currentTimestamp + 1 >= logicTimestamp)
            {
                if (commands != null)
                {
                    if (!this.m_serverCommandStorage.CheckExecutableServerCommands(subTick, commands))
                    {
                        this.SaveState();
                        this.m_session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.HOME }, 9);
                        this.m_session.DestructGameMode();
                        return;
                    }
                    this.m_warDefender?.CheckCommands(commands, this.m_logicGameMode.GetLevel().GetLogicTime().GetTick(), subTick);

                    for (int i = 0; i < commands.Size(); i++)
                    {
                        this.m_logicGameMode.GetCommandManager().AddCommand(commands[i]);
                    }
                }

                int previousSubTick = this.m_logicGameMode.GetLevel().GetLogicTime().GetTick();

                try
                {
                    this.m_logicWatch.Start();

                    for (int i = 0, count = subTick - previousSubTick; i < count; i++)
                    {
                        this.InsertMissingDefenses(false, ref commands);
                        this.m_logicGameMode.UpdateOneSubTick();

                        if (this.m_logicWatch.ElapsedMilliseconds >= GameMode.MAX_LOGIC_LOOP_TIME)
                        {
                            Logging.Error(string.Format("GameMode.onClientTurnReceived: logic update stopped because it took too long. ({0}ms for {1} updates)",
                                                        this.m_logicWatch.ElapsedMilliseconds, i));
                            break;
                        }
                    }

                    GameModeClusterManager.ReportLogicUpdateSpeed(this.m_logicWatch.ElapsedMilliseconds);
                    this.m_logicWatch.Reset();
                }
                catch (LogicException exception)
                {
                    Logging.Error("GameMode.onClientTurnReceived: logic exception thrown: " + exception + " (acc id: " + (long) this.m_session.AccountId + ")");
                    ServerErrorMessage serverErrorMessage = new ServerErrorMessage();
                    serverErrorMessage.SetErrorMessage(exception.Message);
                    this.m_session.SendPiranhaMessage(serverErrorMessage, 1);
                    this.m_session.SendMessage(new StopSessionMessage(), 1);
                }
                catch (Exception exception)
                {
                    Logging.Error("GameMode.onClientTurnReceived: exception thrown: " + exception + " (acc id: " + (long) this.m_session.AccountId + ")");
                    this.m_session.SendMessage(new StopSessionMessage(), 1);
                }

                if (!this.ConfirmRevenge())
                {
                    this.m_session.DestructGameMode();
                    return;
                }
                bool resync = this.m_serverCommandStorage.RejectedDonations.Count > 0;
                this.SaveState();
                if (resync)
                {
                    this.m_session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.HOME }, 9);
                    this.m_session.DestructGameMode();
                    return;
                }
                this.OfferSecondStage();
                this.CheckChecksum(checksum);
                if (!this.m_shouldDestruct && this.m_logicGameMode.GetLevel().IsBorrowedArmyAttack() &&
                    this.m_logicGameMode.IsBattleOver() && this.m_logicGameMode.GetLevel().GetBattleLog().GetStars() > 0)
                {
                    ServerMessageManager.SendMessage(new GameStateCallbackMessage
                    {
                        AccountId = this.GetPlayerAvatar().GetId(),
                        SessionId = this.m_session.Id,
                        LastBuilderBaseAttackId = this.LastBuilderBaseAttackId,
                        LogicClientAvatar = this.GetPlayerAvatar(),
                        AvatarChanges = new(),
                        ReengagementVictory = true
                    }, this.m_session.GetSocket(9));
                }
                this.SendMessagesOfTurn();
                // Send the checkpoint before the request.
                if (!this.m_shouldDestruct && this.m_gameListener.ReengagementBattleRequested &&
                    this.m_logicGameMode.GetState() == 1 &&
                    this.m_logicGameMode.GetLevel().GetReengagementManager().IsPartActive(LogicReengagementManager.PART_FIRST_ATTACK))
                {
                    this.m_session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.REENGAGEMENT_ATTACK }, 9);
                    this.m_shouldDestruct = true;
                }
                this.StartNpcAttack();

                if (this.m_liveReplayId != null)
                    this.UpdateLiveReplay(subTick, commands);
                if (this.m_logicGameMode.GetState() == 2 && this.m_logicGameMode.IsBattleOver())
                    this.m_shouldDestruct = true;
                if (this.m_shouldDestruct)
                    this.m_session.DestructGameMode();
            }
            else
            {
                this.m_session.SendMessage(new StopSessionMessage(), 1);
            }
        }

        private void SendMessagesOfTurn()
        {
            LogicArrayList<LogicMessageWrapperCommand> messages = this.m_serverCommandStorage.RemoveExecutedMessages();

            if (this.m_shouldDestruct)
                return;

            for (int i = 0; i < messages.Size(); i++)
            {
                ByteStream stream = new ByteStream(64);

                messages[i].Encode(stream);
                stream.ResetOffset();
                stream.ReadVInt();

                short type = (short) stream.ReadVInt();
                int length = stream.ReadBytesLength();

                this.m_session.SendMessage(new ForwardLogicRequestMessage
                {
                    AccountId = this.m_session.AccountId,
                    MessageType = type,
                    MessageLength = length,
                    MessageBytes = stream.ReadBytes(length, 0xFFFFFF)
                }, 1);
            }
        }

        private void StartNpcAttack()
        {
            if (this.m_npcToAttack == null || this.m_shouldDestruct)
                return;

            this.m_session.SendMessage(new ChangeGameStateMessage
            {
                StateType = this.m_npcToAttack.IsSinglePlayer() ? GameStateType.NPC_ATTACK : GameStateType.NPC_DUEL,
                NpcData = this.m_npcToAttack
            }, 9);
            this.m_shouldDestruct = true;
        }

        private void OfferSecondStage()
        {
            LogicLevel level = this.m_logicGameMode.GetLevel();

            if (this.m_logicGameMode.GetState() != 1 || this.m_secondStageOffered || this.GetAwaitingExecutionOfCommandType(LogicCommandType.V2_HOME_DATA) ||
                level.GetMaxUnlockedStage(1) != 0 || LogicGamePlayUtil.GetMaxAllowedStageByBuilderHall(level) == 0)
                return;

            this.m_secondStageOffered = true;

            ByteStream stream = new ByteStream(HomeResourceManager.CompressedSecondStageJSON.Length + 16);

            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            stream.WriteBoolean(true);
            stream.WriteBytes(HomeResourceManager.CompressedSecondStageJSON, HomeResourceManager.CompressedSecondStageJSON.Length);
            stream.WriteVInt(1);
            stream.ResetOffset();

            LogicV2HomeDataCommand command = new LogicV2HomeDataCommand();
            command.Decode(stream);

            ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
            {
                AccountId = level.GetPlayerAvatar().GetId(),
                ServerCommand = command
            }, 9);
        }

        // Wait for Stream to confirm the spend before granting rewards.
        public void ClaimRevenge(LogicLong id)
        {
            if (this.m_unspentRevengeId?.Equals(id) != true || this.m_revengeClaim != null)
                return;

            var target = (LogicClientAvatar)this.m_logicGameMode.GetLevel().GetHomeOwnerAvatar();
            this.m_revengeClaim = RequestRevenge(this.m_session.AccountId, id, target.GetId());
        }

        private static async Task<AvatarStreamEntry> RequestRevenge(LogicLong owner, LogicLong id, LogicLong target)
        {
            const int timeout = 5;
            const int deliveries = 2;
            string attempt = Guid.NewGuid().ToString("N");
            int expiresAt = TimeUtil.GetTimestamp() + deliveries * timeout;
            for (int delivery = 0; delivery < deliveries; delivery++)
            {
                var claimed = new TaskCompletionSource<LoadAvatarStreamResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
                ServerRequestManager.Create(new ClaimRevengeRequestMessage
                {
                    OwnerId = owner, EntryId = id, TargetId = target, AttemptId = attempt, ExpiresAt = expiresAt
                }, ServerManager.GetDocumentSocket(11, owner), timeout,
                    args => claimed.TrySetResult(args.ResponseMessage as LoadAvatarStreamResponseMessage));
                var response = await claimed.Task;
                if (response != null)
                    return response.Success ? response.Entry : null;
            }

            // After the deadline only check the existing receipt.
            return StreamDocument.ResolveRevenge(owner, id, target, attempt, 0)?.Entry as BattleReportStreamEntry;
        }

        private bool ConfirmRevenge()
        {
            // Surrender can precede the first full tick.
            if (this.m_revengeClaim == null)
            {
                if (this.m_unspentRevengeId == null || !this.m_logicGameMode.GetLevel().GetBattleLog().GetBattleStarted())
                    return true;
                this.ClaimRevenge(this.m_unspentRevengeId);
            }

            var result = this.m_revengeClaim.GetAwaiter().GetResult();
            this.m_revengeClaim = null;
            if (result == null)
            {
                this.m_gameDefenderLocked = false;
                this.m_session.SendPiranhaMessage(new AttackHomeFailedMessage(), 1);
                this.m_session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.HOME }, 9);
                return false;
            }

            this.m_unspentRevengeId = null;
            var update = new AvatarStreamEntryMessage();
            update.SetStreamEntry(result);
            this.m_session.SendPiranhaMessage(update, 1);
            return true;
        }

        private void RecordRevengeProducers()
        {
            var saved = new LogicJSONObject();
            this.m_logicGameMode.SaveToJSON(saved);
            ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(saved)), out this.m_villageAtAttackStart);

            this.m_revengeProducers = new();
            var buildings = this.m_logicGameMode.GetLevel().GetGameObjectManagerAt(0).GetGameObjects(LogicGameObjectType.BUILDING);
            for (int i = 0; i < buildings.Size(); i++)
            {
                var producer = buildings[i].GetResourceProductionComponent();
                if (producer == null)
                    continue;

                var timer = new LogicJSONObject();
                producer.Save(timer, 0);
                this.m_revengeProducers.Add(producer, (producer.GetStealableResourceCount(), timer));
            }
        }

        private void SaveRevengeLoot(RevengeDefenseMessage result)
        {
            foreach (var (producer, before) in this.m_revengeProducers)
            {
                int stolen = before.Loot - producer.GetStealableResourceCount();
                if (stolen <= 0)
                    continue;

                // Login advances the timer through combat.
                var building = (LogicBuilding)producer.GetParent();
                var original = new LogicResourceProductionComponent(building, producer.GetResourceData());
                original.SetProduction(building.GetResourcePer100Hours(), building.GetResourceMax(), false);
                original.Load(before.Timer);
                original.DecreaseResources(stolen);
                var timer = new LogicJSONObject();
                original.Save(timer, 0);
                result.ProducerTimers.Add(building.GetGlobalID(), timer.GetJSONNumber("res_time").GetIntValue());
            }

            if (result.ProducerTimers.Count > 0)
            {
                result.VillageAtAttackStart = this.m_villageAtAttackStart;
                result.AttackStartTime = this.m_logicGameMode.GetStartTime();
            }

            var cart = this.m_logicGameMode.GetLevel().GetGameObjectManagerAt(0).GetLootCart();
            if (cart != null)
            {
                var saved = new LogicJSONObject();
                saved.Put("id", new LogicJSONNumber(cart.GetGlobalID()));
                saved.Put("data", new LogicJSONNumber(cart.GetData().GetGlobalID()));
                cart.Save(saved, 0);
                result.LootCartJSON = LogicJSONParser.CreateJSONString(saved);
            }
        }

        private void FinishRevenge()
        {
            LogicLevel level = this.m_logicGameMode.GetLevel();
            var defender = (LogicClientAvatar)level.GetHomeOwnerAvatar();
            var result = new RevengeDefenseMessage { AccountId = defender.GetId(), LiveReplayId = this.m_liveReplayId };
            try
            {
                if (!this.m_gameDefenderLocked || !level.GetBattleLog().GetBattleStarted() || !this.ConfirmRevenge())
                    return;

                if (!this.m_logicGameMode.IsBattleOver())
                {
                    this.SimulateEndAttackState();
                    this.SaveState();
                }

                result.Defender = defender;
                result.RemainingShieldTime = this.m_revengeProtection.ShieldSeconds;
                result.RemainingGuardTime = this.m_revengeProtection.GuardSeconds;
                this.SaveRevengeLoot(result);
                this.CreateBattleReport();
            }
            catch (Exception exception)
            {
                Logging.Error("GameMode.finishRevenge: " + exception);
            }
            finally
            {
                ServerMessageManager.SendMessage(result, 9);
            }
        }

        private void CreateBattleReport()
        {
            LogicClientAvatar attacker = (LogicClientAvatar) this.m_logicGameMode.GetLevel().GetVisitorAvatar();
            LogicClientAvatar defender = (LogicClientAvatar) this.m_logicGameMode.GetLevel().GetHomeOwnerAvatar();

            bool revenge = this.m_logicGameMode.GetLevel().GetMatchType() == 4;
            string attackerBattleLogJSON = LogicJSONParser.CreateJSONString(this.m_logicGameMode.GetLevel().GetBattleLog().GenerateAttackerJSON());
            string defenderBattleLogJSON = LogicJSONParser.CreateJSONString(this.m_logicGameMode.GetLevel().GetBattleLog().GenerateDefenderJSON());

            ServerRequestManager.Create(new CreateReplayStreamRequestMessage
            {
                JSON = LogicJSONParser.CreateJSONString(this.m_logicGameMode.GetReplay().GetJson(), 1536)
            }, ServerManager.GetNextSocket(11), onComplete: args =>
            {
                LogicLong replayId = null;

                if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                    replayId = ((CreateReplayStreamResponseMessage) args.ResponseMessage).Id;

                BattleReportStreamEntry attackerBattleReportStreamEntry = new BattleReportStreamEntry(AvatarStreamEntryType.ATTACKER_BATTLE_REPORT);

                attackerBattleReportStreamEntry.SetSenderAvatarId(defender.GetId());
                attackerBattleReportStreamEntry.SetSenderLevel(defender.GetExpLevel());
                attackerBattleReportStreamEntry.SetSenderLeagueType(defender.GetLeagueTier());
                attackerBattleReportStreamEntry.SetSenderName(defender.GetName());
                attackerBattleReportStreamEntry.SetMajorVersion(LogicVersion.MAJOR_VERSION);
                attackerBattleReportStreamEntry.SetMinorVersion(LogicVersion.MINOR_VERSION);
                attackerBattleReportStreamEntry.SetContentVersion(ResourceManager.GetContentVersion());
                attackerBattleReportStreamEntry.SetBattleLogJSON(attackerBattleLogJSON);
                attackerBattleReportStreamEntry.SetAllianceName(defender.GetAllianceName() ?? string.Empty);
                attackerBattleReportStreamEntry.SetReplayId(replayId);

                ServerMessageManager.SendMessage(new CreateAvatarStreamMessage
                {
                    AccountId = attacker.GetId(),
                    Entry = attackerBattleReportStreamEntry
                }, 9);

                if (this.m_gameDefenderLocked)
                {
                    BattleReportStreamEntry defenderBattleReportStreamEntry = new BattleReportStreamEntry(AvatarStreamEntryType.DEFENDER_BATTLE_REPORT);

                    defenderBattleReportStreamEntry.SetSenderAvatarId(attacker.GetId());
                    defenderBattleReportStreamEntry.SetSenderLevel(attacker.GetExpLevel());
                    defenderBattleReportStreamEntry.SetSenderLeagueType(attacker.GetLeagueTier());
                    defenderBattleReportStreamEntry.SetSenderName(attacker.GetName());
                    defenderBattleReportStreamEntry.SetMajorVersion(LogicVersion.MAJOR_VERSION);
                    defenderBattleReportStreamEntry.SetMinorVersion(LogicVersion.MINOR_VERSION);
                    defenderBattleReportStreamEntry.SetContentVersion(ResourceManager.GetContentVersion());
                    defenderBattleReportStreamEntry.SetBattleLogJSON(defenderBattleLogJSON);
                    defenderBattleReportStreamEntry.SetAllianceName(attacker.GetAllianceName() ?? string.Empty);
                    defenderBattleReportStreamEntry.SetReplayId(replayId);
                    defenderBattleReportStreamEntry.SetRevengeUsed(revenge);

                    ServerMessageManager.SendMessage(new CreateAvatarStreamMessage
                    {
                        AccountId = defender.GetId(),
                        Entry = defenderBattleReportStreamEntry
                    }, 9);
                }
            });
        }

        private void InsertMissingDefenses(bool ends, ref LogicArrayList<LogicCommand> commands)
        {
            if (this.m_warDefender?.OpenReplay(this.m_logicGameMode.GetLevel(), commands) is { } opening)
                commands.Add(0, opening);
            if (this.m_warDefender?.InsertMissingDefenses(this.m_logicGameMode.GetLevel(), ends) is { } insert)
            {
                this.m_logicGameMode.GetCommandManager().AddCommand(insert);
                commands ??= new LogicArrayList<LogicCommand>();
                commands.Add(insert);
            }
        }

        private void SimulateEndAttackState()
        {
            LogicLevel level = this.m_logicGameMode.GetLevel();
            LogicGameObjectManager gameObjectManager = level.GetGameObjectManager();
            LogicArrayList<LogicGameObject> characterList = gameObjectManager.GetGameObjects(LogicGameObjectType.CHARACTER);
            LogicArrayList<LogicGameObject> projectileList = gameObjectManager.GetGameObjects(LogicGameObjectType.PROJECTILE);
            LogicArrayList<LogicGameObject> spellList = gameObjectManager.GetGameObjects(LogicGameObjectType.SPELL);
            LogicArrayList<LogicGameObject> alliancePortalList = gameObjectManager.GetGameObjects(LogicGameObjectType.ALLIANCE_PORTAL);
            LogicArrayList<LogicCommand> commands = null;

            this.InsertMissingDefenses(true, ref commands);
            this.m_logicWatch.Start();

            while (!this.m_logicGameMode.IsBattleOver())
            {
                if (BattleEndHelper.SkipPendingAction(this.m_logicGameMode))
                    continue;

                bool canStopBattle = !this.m_logicGameMode.GetConfiguration().GetBattleWaitForProjectileDestruction() || projectileList.Size() == 0;

                for (int i = 0; i < characterList.Size(); i++)
                {
                    LogicCharacter character = (LogicCharacter) characterList[i];
                    LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();

                    if (hitpointComponent != null && hitpointComponent.GetTeam() == 0)
                    {
                        LogicAttackerItemData data = character.GetAttackerItemData();

                        if (data.GetDamage(0) > 0 &&
                            (hitpointComponent.GetHitpoints() > 0 || this.m_logicGameMode.GetConfiguration().GetBattleWaitForDieDamage() && character.GetWaitDieDamage()))
                        {
                            canStopBattle = false;
                        }
                    }
                }

                for (int i = 0; i < spellList.Size(); i++)
                {
                    LogicSpell spell = (LogicSpell) spellList[i];

                    if (!spell.GetHitsCompleted() && (spell.GetSpellData().IsDamageSpell() || spell.GetSpellData().GetSummonTroop() != null))
                        canStopBattle = false;
                }

                for (int i = 0; i < alliancePortalList.Size(); i++)
                {
                    LogicAlliancePortal alliancePortal = (LogicAlliancePortal) alliancePortalList[i];

                    if (alliancePortal.GetBunkerComponent().GetTeam() == 0 && !alliancePortal.GetBunkerComponent().IsEmpty())
                        canStopBattle = false;
                }

                bool isEnded = canStopBattle || this.m_logicWatch.ElapsedMilliseconds >= 10000;

                if (isEnded)
                {
                    LogicEndCombatCommand logicEndCombatCommand = new LogicEndCombatCommand();
                    logicEndCombatCommand.SetExecuteSubTick(this.m_logicGameMode.GetLevel().GetLogicTime().GetTick());
                    this.m_logicGameMode.GetCommandManager().AddCommand(logicEndCombatCommand);
                }

                this.m_logicGameMode.UpdateOneSubTick();

                if (isEnded)
                    break;
            }
            
            this.m_logicWatch.Reset();

            if (!this.m_logicGameMode.IsBattleOver())
                BattleEndHelper.EndBattle(this.m_logicGameMode, false);
            if (this.m_liveReplayId != null)
                this.UpdateLiveReplay(this.m_logicGameMode.GetLevel().GetLogicTime().GetTick(), commands);
        }

        private void FinishCapitalAttack(LogicLevel level)
        {
            var log = level.GetBattleLog();
            if (!log.GetBattleStarted())
            {
                Core.Capital.CapitalRaid.Finish(this.m_capitalClan, this.m_liveReplayId, null, null, 0, 0);
                return;
            }

            if (!this.m_logicGameMode.IsBattleOver())
                this.SimulateEndAttackState();

            var snapshot = new LogicJSONObject();
            level.SaveClanCapitalToJSON(snapshot, -1);
            string json = LogicJSONParser.CreateJSONString(this.m_logicGameMode.GetReplay().GetJson());
            ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(json), out byte[] data);
            var gold = LogicDataTables.GetCapitalResourceData();
            int credited = level.GetVisitorAvatar().GetResourceCount(gold) - this.m_startingCapitalGold;
            Core.Capital.CapitalRaid.Finish(this.m_capitalClan, this.m_liveReplayId, LogicJSONParser.CreateJSONString(snapshot),
                data, log.GetDestructionPercentage(), log.GetStolenResource(gold), log.GetStars(), credited);
        }

        private void SaveState()
        {
            if (this.m_logicGameMode.GetLevel().IsBorrowedArmyAttack())
                return;

            if (this.m_builderBaseAttack != null)
                return;

            // A district checkpoint must never replace the village avatar.
            if (this.m_capitalClan != null) return;
            if (this.m_logicGameMode.GetState() == 1)
            {
                LogicJSONObject jsonObject = new LogicJSONObject(64);

                this.m_logicGameMode.SaveToJSON(jsonObject);

                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(jsonObject, 1536)), out byte[] homeJSON);
                ServerMessageManager.SendMessage(new GameStateCallbackMessage
                {
                    AccountId = this.m_logicGameMode.GetLevel().GetPlayerAvatar().GetId(),
                    SessionId = this.m_session.Id,
                    LastBuilderBaseAttackId = this.LastBuilderBaseAttackId,
                    LogicClientAvatar = this.m_logicGameMode.GetLevel().GetPlayerAvatar(),
                    AvatarChanges = this.m_avatarChangeListener.RemoveAvatarChanges(),
                    RejectedDonations = this.m_serverCommandStorage.TakeRejectedDonations(),
                    BillingOffer = this.m_gameListener.GetBillingOffer(),
                    NoticePayment = this.m_gameListener.HasNoticePayment,
                    LeagueSignup = this.m_gameListener.LeagueSignup,
                    LegendSignup = this.m_gameListener.LegendSignup,
                    LegendLayoutChanged = this.m_gameListener.LegendLayoutChanged,
                    LegendShield = this.m_gameListener.LegendShield,
                    WarPayments = this.m_avatarChangeListener.CopyWarPayments(),
                    ExecutedServerCommands = this.m_serverCommandStorage.RemoveExecutedServerCommands(),
                    ExecutedDeliveries = new List<long>(this.m_gameListener.ExecutedDeliveries),
                    HomeJSON = homeJSON,
                    RemainingShieldTime = this.m_logicGameMode.GetShieldRemainingSeconds(),
                    RemainingGuardTime = this.m_logicGameMode.GetVillageGuardRemainingSeconds(),
                    NextPersonalBreakTime = this.m_logicGameMode.GetPersonalBreakRemainingSeconds(),
                    SaveTime = TimeUtil.GetTimestamp()
                }, 9);
                this.m_gameListener.SendTrades();
                this.m_gameListener.SendNoticePayments();
                this.m_gameListener.ClearLegendActions();
            }
            else
            {
                ServerMessageManager.SendMessage(new GameStateCallbackMessage
                {
                    AccountId = this.m_logicGameMode.GetLevel().GetPlayerAvatar().GetId(),
                    SessionId = this.m_session.Id,
                    LastBuilderBaseAttackId = this.LastBuilderBaseAttackId,
                    LogicClientAvatar = this.m_logicGameMode.GetLevel().GetPlayerAvatar(),
                    AvatarChanges = this.m_avatarChangeListener.RemoveAvatarChanges(),
                    StarBonusDelivery = this.GetStarBonusDelivery(),
                    LegendReplayId = this.m_logicGameMode.GetLevel().GetMatchType() is 10 or 15 && this.m_liveReplayId != null
                        ? (long)this.m_liveReplayId : null
                }, 9);
            }
        }

        /// <summary>A battle has one entry with one id, no matter how often its result is saved.</summary>
        private StarBonusDeliveryEntry GetStarBonusDelivery()
        {
            StarBonusDeliveryData deliveryData = this.m_logicGameMode.GetStarBonusDeliveryData();

            if (deliveryData != null && this.m_starBonusDelivery == null)
            {
                this.m_starBonusDelivery = new StarBonusDeliveryEntry();
                this.m_starBonusDelivery.SetId(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
                this.m_starBonusDelivery.SetAvatarId(this.GetPlayerAvatar().GetId().Clone());
                this.m_starBonusDelivery.SetDeliveryData(deliveryData);
            }

            return this.m_starBonusDelivery;
        }

        private void SendStarBonusDeliveries()
        {
            const int maxEntries = 100;
            var entries = new LogicArrayList<LogicDeliveryEntry>();

            foreach (StarBonusDeliveryEntry entry in this.m_gameListener.StarBonusDeliveries)
            {
                if (entries.Size() < maxEntries)
                    entries.Add(entry);
            }

            if (entries.Size() > 0)
            {
                var message = new AvatarDeliveryEntryListMessage();
                message.SetEntries(entries);
                this.m_session.SendPiranhaMessage(message, 1);
            }
        }

        private void CheckChecksum(int clientChecksum)
        {
            LogicJSONObject debugJSON = new LogicJSONObject();
            ChecksumHelper checksum = this.m_logicGameMode.CalculateChecksum(debugJSON, EnvironmentSettings.Settings.ContentValidationModeEnabled);

            if (checksum.GetChecksum() != clientChecksum)
            {
                int subTick = this.m_logicGameMode.GetLevel().GetLogicTime().GetTick();

                string message = string.Format("GameMode.checkChecksum: client is out of sync (acc id: {0}, sub tick: {1}, client checksum: {2}, server checksum: {3}): {4}",
                                               (long) this.m_session.AccountId, subTick, clientChecksum, checksum.GetChecksum(), LogicJSONParser.CreateJSONString(debugJSON));

                if (!GamePlaySettings.StrictChecksum)
                {
                    Logging.Warning(message);
                    return;
                }

                Logging.Error(message);

                OutOfSyncMessage outOfSyncMessage = new OutOfSyncMessage();

                outOfSyncMessage.SetSubTick(subTick);
                outOfSyncMessage.SetClientChecksum(clientChecksum);
                outOfSyncMessage.SetServerChecksum(checksum.GetChecksum());
                outOfSyncMessage.SetDebugJSON(debugJSON);

                this.m_session.SendPiranhaMessage(outOfSyncMessage, 1);
                this.m_shouldDestruct = true;
            }
        }

        private void UpdateLiveReplay(int clientSubTick, LogicArrayList<LogicCommand> commands)
        {
            ServerMessageManager.SendMessage(new ClientUpdateLiveReplayMessage
            {
                AccountId = this.m_liveReplayId,
                SubTick = clientSubTick,
                Commands = commands
            }, 9);
        }

        public void SetNpcToAttack(LogicNpcData data)
        {
            this.m_npcToAttack = data;
        }

        public void SetShouldDestruct()
        {
            this.m_shouldDestruct = true;
        }
        
        public HomeSession GetSession()
        {
            return this.m_session;
        }

        public bool IsBuilderBaseAttack() => this.m_builderBaseAttack != null;

        public bool HasUnfinishedAttack() => this.m_logicGameMode.GetState() == 2 && !this.m_logicGameMode.IsBattleOver() &&
                                             this.m_logicGameMode.GetLevel().GetBattleLog().GetBattleStarted();

        public LogicGameMode GetLogicGameMode()
        {
            return this.m_logicGameMode;
        }

        public LogicClientAvatar GetPlayerAvatar()
        {
            return this.m_logicGameMode.GetLevel().GetPlayerAvatar();
        }

        public AvatarChangeListener GetAvatarChangeListener()
        {
            return this.m_avatarChangeListener;
        }

        public bool GetAwaitingExecutionOfCommandType(LogicCommandType type)
        {
            return this.m_serverCommandStorage.GetAwaitingExecutionOfCommandType(type);
        }

        internal void OfferBuilderBaseAttackStage()
        {
            if (this.m_builderBaseAttack == null || this.m_logicGameMode.GetNextStageDelayMillis() != 0 ||
                this.GetAwaitingExecutionOfCommandType(LogicCommandType.BUILDER_BASE_BATTLE_NEXT_STAGE))
                return;

            LogicBuilderBaseBattleNextStageCommand command = this.m_builderBaseAttack.NextStage();
            if (command == null)
                return;

            this.m_serverCommandStorage.AddServerCommand(command);
            var available = new AvailableServerCommandMessage();
            available.SetServerCommand(command);
            available.Encode();
            this.m_session.SendPiranhaMessage(available, 1);
        }

        public void AddServerCommand(LogicServerCommand serverCommand)
        {
            if (this.m_logicGameMode.GetState() != 1)
                throw new Exception("GameMode.addServerCommand: Method called in invalid game state.");

            if (serverCommand is LogicUpdateCalendarEventsCommand update)
                this.SelectLiveEvents(update);

            if (!this.m_serverCommandStorage.AddServerCommand(serverCommand))
            {
                this.SaveState();
                return;
            }

            AvailableServerCommandMessage availableServerCommandMessage = new AvailableServerCommandMessage();
            availableServerCommandMessage.SetServerCommand(serverCommand);
            this.m_session.SendPiranhaMessage(availableServerCommandMessage, 1);
        }

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_friendlyChallengeClanCastleUnits")]
        private static extern ref LogicArrayList<LogicUnitSlot> ChallengeDefenders(LogicLevel level);

        public byte[] CreateChallengeSnapshot()
        {
            if (this.m_logicGameMode.GetState() != 1)
                throw new Exception("GameMode.createChallengeSnapshot called in invalid logic state.");

            LogicLevel logicLevel = this.m_logicGameMode.GetLevel();
            LogicJSONObject jsonObject = new LogicJSONObject(64);

            jsonObject.Put("exp_ver", new LogicJSONNumber(logicLevel.GetLevelExpansionVersion()));
            logicLevel.GetGameObjectManagerAt(0).SaveToSnapshot(jsonObject, 6);
            
            logicLevel.GetHomeOwnerAvatar().SaveSnapShot(jsonObject, null, GameMode.ChallengeDefenders(logicLevel), true);

            ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(jsonObject, 1536)), out byte[] homeJSON);

            return homeJSON;
        }

        internal byte[] CreateBuilderBaseChallengeSnapshot(int layout)
        {
            LogicLevel level = this.m_logicGameMode.GetLevel();
            return BuilderBaseChallengeSnapshot.Create(BuilderBaseAttack.Snapshot(level, layout), (LogicClientAvatar)level.GetHomeOwnerAvatar());
        }

        private void SelectLiveEvents(LogicUpdateCalendarEventsCommand command)
        {
            var root = LogicJSONParser.ParseObject(CalendarCommand.Read(command));
            var events = root.GetJSONArray("events");
            var level = this.m_logicGameMode.GetLevel();
            int count = events.Size();
            for (int i = count - 1; i >= 0; i--)
            {
                var entry = events.GetJSONObject(i);
                int type = LogicJSONHelper.GetInt(entry, "type", 0);
                if (type == LogicChallengeCampaignEvent.EVENT_TYPE && !CampaignDeploySteps.IsValid(entry) ||
                    type == LogicCalendarEvent.EVENT_TYPE_OFFER && !OfferVisible(entry, this.GetPlayerAvatar(), level))
                    events.Remove(i);
            }
            if (events.Size() != count)
            {
                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(root)), out var bytes);
                CalendarCommand.Set(command, bytes);
            }
        }

        private static bool OfferVisible(LogicJSONObject entry, LogicClientAvatar avatar, LogicLevel level)
        {
            var targeting = entry.GetJSONObject("targeting");
            int group = LogicJSONHelper.GetInt(entry, "linkedPackageId", 0);
            return (targeting == null || new LogicCalendarTargeting(targeting).Test(avatar)) &&
                   (group == 0 || !level.GetOfferManager().GetLinkedPackagesBoughtOut(group));
        }

        // Apply offline progress to a copy for targeting.
        private static void SelectCalendarEvents(LogicClientHome home, LogicClientAvatar player, int secondsAway, int now,
                                                 int maintenance, int reengagement)
        {
            LogicCompressibleString calendar = home.GetEventsJSON();
            byte[] original = calendar.GetCompressed();
            CompressibleStringHelper.Uncompress(calendar);
            string json = calendar.Get();
            LogicJSONObject root = string.IsNullOrEmpty(json) ? null : LogicJSONParser.ParseObject(json);
            LogicJSONArray events = root?.GetJSONArray("events");
            int count = events?.Size() ?? 0;
            bool targeted = false;

            for (int i = count - 1; i >= 0; i--)
            {
                LogicJSONObject entry = events.GetJSONObject(i);
                int type = LogicJSONHelper.GetInt(entry, "type", 0);
                if (type == LogicChallengeCampaignEvent.EVENT_TYPE && !CampaignDeploySteps.IsValid(entry))
                    events.Remove(i);
                else if (type == LogicCalendarEvent.EVENT_TYPE_OFFER && entry.GetJSONObject("targeting") != null)
                    targeted = true;
            }

            if (targeted)
            {
                var preview = new LogicGameMode();
                try
                {
                    var avatar = new LogicClientAvatar();
                    avatar.ParseJson(player.CreateJson());
                    avatar.SetChangeListener(new ServerTimeAvatarChangeListener(preview));
                    var village = new LogicClientHome();
                    village.SetHomeId(home.GetHomeId());
                    village.Load(home.Save());
                    village.GetGlobalsJSON().Set(home.GetGlobalsJSON().Get(), home.GetGlobalsJSON().GetCompressed());
                    village.SetEventsJSON(events.Size() == count ? json : LogicJSONParser.CreateJSONString(root));
                    CompressibleStringHelper.Uncompress(village.GetCompressibleHomeJSON());
                    CompressibleStringHelper.Uncompress(village.GetGlobalsJSON());
                    preview.LoadHomeState(village, avatar, secondsAway, -1, now, maintenance, reengagement);

                    for (int i = events.Size() - 1; i >= 0; i--)
                    {
                        LogicJSONObject entry = events.GetJSONObject(i);
                        if (LogicJSONHelper.GetInt(entry, "type", 0) != LogicCalendarEvent.EVENT_TYPE_OFFER)
                            continue;

                        if (!OfferVisible(entry, avatar, preview.GetLevel()))
                            events.Remove(i);
                    }
                }
                finally
                {
                    preview.Destruct();
                }
            }

            if (count > 0 && events.Size() != count)
            {
                home.SetEventsJSON(LogicJSONParser.CreateJSONString(root));
                if (original != null)
                    CompressibleStringHelper.Compress(calendar);
            }
            else if (original != null)
                calendar.Set(original);
        }

        public static GameMode LoadHomeState(HomeSession session, GameHomeState state)
        {
            LogicClientHome home = state.Home;
            LogicClientAvatar homeOwnerAvatar = state.PlayerAvatar;

            int currentTimestamp = TimeUtil.GetTimestamp();
            int secondsSinceLastSave = state.SaveTime != -1 ? currentTimestamp - state.SaveTime : 0;
            int secondsSinceLastMaintenance = state.MaintenanceTime != -1 ? currentTimestamp - state.MaintenanceTime : 0;

            // Guard time starts at shield expiry.
            int elapsed = Math.Max(0, secondsSinceLastSave);
            int shield = Math.Max(0, home.GetShieldDurationSeconds());
            home.SetShieldDurationSeconds(Math.Max(0, shield - elapsed));
            home.SetGuardDurationSeconds(Math.Max(0, home.GetGuardDurationSeconds() - Math.Max(0, elapsed - shield)));
            home.SetPersonalBreakSeconds(Math.Max(0, home.GetPersonalBreakSeconds() - elapsed));

            int reengagementSeconds = state.LastPlayerSaveTime >= 0 ? Math.Max(0, currentTimestamp - state.LastPlayerSaveTime) : secondsSinceLastSave;
            try
            {
                SelectCalendarEvents(home, homeOwnerAvatar, secondsSinceLastSave, currentTimestamp, secondsSinceLastMaintenance, reengagementSeconds);
                OwnHomeDataMessage ownHomeDataMessage = new OwnHomeDataMessage();

                ownHomeDataMessage.SetCurrentTimestamp(currentTimestamp);
                ownHomeDataMessage.SetReengagementSeconds(reengagementSeconds);
                ownHomeDataMessage.SetSecondsSinceLastSave(secondsSinceLastSave);
                ownHomeDataMessage.SetSecondsSinceLastMaintenance(secondsSinceLastMaintenance);
                ownHomeDataMessage.SetLogicClientHome(home);
                ownHomeDataMessage.SetLogicClientAvatar(homeOwnerAvatar);
                if (homeOwnerAvatar.GetMatchmakingType() == 1)
                    ownHomeDataMessage.SetLegendsMatchmakingInfo(state.LegendsMatchmakingInfo ?? new LegendsMatchmakingInfo());
                ownHomeDataMessage.SetLayoutId(state.LayoutId);
                ownHomeDataMessage.SetMapId(state.MapId);
                ownHomeDataMessage.Encode();

                CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
                CompressibleStringHelper.Uncompress(home.GetEventsJSON());
                CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

                GameMode gameMode = new GameMode(session);

                gameMode.m_avatarChangeListener = new AvatarChangeListener(gameMode, homeOwnerAvatar);

                var homeChanges = new HomeChangeListener(gameMode);
                home.SetChangeListener(homeChanges);
                homeOwnerAvatar.SetChangeListener(gameMode.m_avatarChangeListener);
                
                gameMode.m_logicGameMode.LoadHomeState(home, homeOwnerAvatar, secondsSinceLastSave, -1, currentTimestamp, secondsSinceLastMaintenance, reengagementSeconds);

                if (homeChanges.GuardSeconds > 0)
                {
                    var stream = ownHomeDataMessage.GetByteStream();
                    stream.SetByteArray(ownHomeDataMessage.GetMessageBytes(), ownHomeDataMessage.GetEncodingLength());
                    ownHomeDataMessage.Decode();
                    var snapshot = ownHomeDataMessage.RemoveLogicClientHome();
                    snapshot.SetGuardDurationSeconds(home.GetGuardDurationSeconds());
                    snapshot.SetPersonalBreakSeconds(home.GetPersonalBreakSeconds());
                    ownHomeDataMessage.SetLogicClientHome(snapshot);
                    stream.ResetOffset();
                    ownHomeDataMessage.Encode();
                }
                session.SendPiranhaMessage(ownHomeDataMessage, 1);
                gameMode.m_gameListener.StarBonusDeliveries.AddRange(state.StarBonusDeliveries);
                gameMode.SendStarBonusDeliveries();

                for (int i = 0; i < state.ServerCommands.Size(); i++)
                {
                    gameMode.AddServerCommand(state.ServerCommands[i]);
                }

                if (!gameMode.GetAwaitingExecutionOfCommandType(LogicCommandType.INITIALIZE_OFFER_STATES))
                {
                    var initialize = new LogicInitializeOfferStatesCommand();
                    initialize.SetId(-2);
                    gameMode.AddServerCommand(initialize);
                }

                gameMode.OfferSecondStage();
                
                return gameMode;
            }
            catch (Exception exception)
            {
                Logging.Error("GameMode.loadHomeState: exception while the loading of attack state: " + exception);
            }

            return null;
        }

        public bool HasPendingNpcStars()
        {
            if (!this.HasUnfinishedAttack() || this.m_logicGameMode.GetLevel().GetHomeOwnerAvatar() is not LogicNpcAvatar npc)
                return false;

            LogicNpcData slot = npc.GetNpcData() is LogicCalendarEventNpcData challenge ? challenge.GetEventSlot() : npc.GetNpcData();
            return slot?.IsSinglePlayer() == true;
        }

        public void AttackNpcChallenge(int eventId, int index, bool duel)
        {
            if (this.m_logicGameMode.GetState() != 1 || index < 0)
                return;

            var calendarEvent = this.m_logicGameMode.GetCalendar().GetCalendarEventById(eventId);
            int now = this.m_logicGameMode.GetCurrentTime();
            if (calendarEvent == null || !calendarEvent.IsActive(now) || now >= calendarEvent.GetEndTime())
                return;

            LogicClientAvatar player = this.GetPlayerAvatar();
            if (calendarEvent is LogicAnniversaryEvent anniversary)
            {
                if (index >= anniversary.GetLevels().Size())
                    return;

                LogicNpcData level = anniversary.GetLevels()[index];
                if (level == null || level.GetVillageType() != (duel ? 1 : 0) || string.IsNullOrEmpty(level.GetLevelFile()) ||
                    !anniversary.IsLevelTimeRequirementMet(level, now) || !anniversary.IsLevelPriorRequirementMet(level, player))
                    return;

                this.SaveState();
                this.m_session.SendMessage(new ChangeGameStateMessage
                {
                    StateType = duel ? GameStateType.NPC_DUEL : GameStateType.NPC_ATTACK,
                    NpcData = level
                }, 9);
                return;
            }

            LogicCalendarEventNpcData npc;
            string map;
            if (calendarEvent is LogicChallengeCampaignEvent campaign)
            {
                if (duel || !campaign.IsShownForPlayer(player.GetTownHallLevel()) || index >= campaign.GetLevels().Size())
                    return;

                LogicCampaignChallengeData challenge = campaign.GetLevels()[index];
                if (!campaign.IsLevelTimeRequirementMet(challenge, now) || !campaign.IsLevelPriorRequirementMet(challenge, player))
                    return;

                npc = challenge.GetNpcData();
                map = challenge.GetLevelJSON()?.GetContent();
            }
            else if (calendarEvent is LogicCalendarEventTaskNpcChallenge task && index == 0 &&
                     task.GetVillageType() == (duel ? 1 : 0) && task.GetEventSlot()?.GetNpcType() == LogicNpcData.TYPE_EVENT_SLOT)
            {
                npc = LogicCampaignChallengeData.GetNpcDataFromCsv(task.GetChallengeData()?.GetContent());
                npc?.SetEventId(eventId);
                npc?.SetEventSlot(task.GetEventSlot());
                map = task.GetLevelJSON()?.GetContent();
            }
            else
            {
                return;
            }

            if (npc?.GetEventSlot() == null || npc.GetVillageType() != (duel ? 1 : 0) || string.IsNullOrWhiteSpace(map))
                return;

            ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(map), out byte[] compressed);
            this.SaveState();
            this.m_session.SendMessage(new ChangeGameStateMessage
            {
                StateType = duel ? GameStateType.NPC_DUEL : GameStateType.NPC_ATTACK,
                NpcData = npc.GetEventSlot(),
                EventNpc = LogicNpcAvatar.GetNpcAvatar(npc, player.GetTownHallLevel()),
                ChallengeHomeJSON = compressed
            }, 9);
        }

        public static GameMode LoadNpcAttackState(HomeSession session, GameNpcAttackState state)
        {
            LogicClientHome home = state.Home;
            LogicNpcAvatar homeOwnerAvatar = state.NpcAvatar;
            LogicClientAvatar visitorAvatar = state.PlayerAvatar;

            int currentTimestamp = TimeUtil.GetTimestamp();
            int secondsSinceLastSave = state.SaveTime != -1 ? currentTimestamp - state.SaveTime : 0;

            NpcDataMessage npcDataMessage = new NpcDataMessage();

            npcDataMessage.SetCurrentTimestamp(currentTimestamp);
            npcDataMessage.SetLogicClientHome(home);
            npcDataMessage.SetLogicClientAvatar(visitorAvatar);
            npcDataMessage.SetLogicNpcAvatar(homeOwnerAvatar);
            npcDataMessage.SetSecondsSinceLastSave(secondsSinceLastSave);
            npcDataMessage.SetNpcDuel(false);
            npcDataMessage.Encode();

            CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(home.GetEventsJSON());
            CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

            try
            {
                GameMode gameMode = new GameMode(session);
                
                gameMode.m_avatarChangeListener = new AvatarChangeListener(gameMode, visitorAvatar);
                visitorAvatar.SetChangeListener(gameMode.m_avatarChangeListener);
                homeOwnerAvatar.SetChangeListener(new ServerTimeAvatarChangeListener(gameMode.m_logicGameMode));
                
                gameMode.m_logicGameMode.LoadNpcAttackState(home, homeOwnerAvatar, visitorAvatar, secondsSinceLastSave, currentTimestamp);

                session.SendPiranhaMessage(npcDataMessage, 1);

                return gameMode;
            }
            catch (Exception exception)
            {
                Logging.Error("GameMode.loadNpcAttackState: exception while the loading of attack state: " + exception);
            }

            return null;
        }

        public static GameMode LoadNpcDuelState(HomeSession session, GameNpcDuelState state)
        {
            LogicClientHome home = state.Home;
            LogicNpcAvatar homeOwnerAvatar = state.NpcAvatar;
            LogicClientAvatar visitorAvatar = state.PlayerAvatar;

            int currentTimestamp = TimeUtil.GetTimestamp();
            int secondsSinceLastSave = state.SaveTime != -1 ? currentTimestamp - state.SaveTime : 0;

            NpcDataMessage npcDataMessage = new NpcDataMessage();

            npcDataMessage.SetCurrentTimestamp(currentTimestamp);
            npcDataMessage.SetLogicClientHome(home);
            npcDataMessage.SetLogicClientAvatar(visitorAvatar);
            npcDataMessage.SetLogicNpcAvatar(homeOwnerAvatar);
            npcDataMessage.SetSecondsSinceLastSave(secondsSinceLastSave);
            npcDataMessage.SetNpcDuel(true);
            npcDataMessage.Encode();

            CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(home.GetEventsJSON());
            CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

            try
            {
                GameMode gameMode = new GameMode(session);

                gameMode.m_avatarChangeListener = new AvatarChangeListener(gameMode, visitorAvatar);
                visitorAvatar.SetChangeListener(gameMode.m_avatarChangeListener);
                homeOwnerAvatar.SetChangeListener(new ServerTimeAvatarChangeListener(gameMode.m_logicGameMode));

                gameMode.m_logicGameMode.LoadNpcDuelState(home, homeOwnerAvatar, visitorAvatar, secondsSinceLastSave, currentTimestamp);

                session.SendPiranhaMessage(npcDataMessage, 1);

                return gameMode;
            }
            catch (Exception exception)
            {
                Logging.Error("GameMode.loadNpcDuelState: exception while the loading of attack state: " + exception);
            }

            return null;
        }

        public static GameMode LoadBuilderBaseAttackState(HomeSession session, GameBuilderBaseAttackState state)
        {
            try
            {
                int now = TimeUtil.GetTimestamp();
                GameMode mode = new GameMode(session) { m_builderBaseAttack = new BuilderBaseAttack(state, now) };
                BuilderBaseBattleDataMessage data = BuilderBaseAttack.CreateBattleData(state, now);
                CompressibleStringHelper.Uncompress(state.Home.GetCompressibleHomeJSON());
                CompressibleStringHelper.Uncompress(state.Home.GetEventsJSON());
                CompressibleStringHelper.Uncompress(state.Home.GetGlobalsJSON());

                mode.m_avatarChangeListener = new AvatarChangeListener(mode, state.PlayerAvatar);
                state.PlayerAvatar.SetChangeListener(mode.m_avatarChangeListener);
                state.HomeOwnerAvatar.SetChangeListener(new ServerTimeAvatarChangeListener(mode.m_logicGameMode));
                mode.m_logicGameMode.LoadDirectAttackState(state.Home, state.HomeOwnerAvatar, state.PlayerAvatar, 0,
                    state.ChallengeStreamId != null ? 4 : 3, now);
                if (state.ChallengeAttemptId != null)
                {
                    mode.m_liveReplayId = state.ChallengeAttemptId;
                    ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(
                        LogicJSONParser.CreateJSONString(mode.m_logicGameMode.GetReplay().GetJson())), out byte[] header);
                    ServerMessageManager.SendMessage(new InitializeLiveReplayMessage
                    {
                        AccountId = state.ChallengeAttemptId, StreamData = header
                    }, 9);
                }
                session.SendPiranhaMessage(data, 1);
                return mode;
            }
            catch (Exception exception)
            {
                if (state.ChallengeAttemptId != null)
                    ServerMessageManager.SendMessage(new EndLiveReplayMessage { AccountId = state.ChallengeAttemptId }, 9);
                Logging.Error("GameMode.loadBuilderBaseAttackState: " + exception);
                if (state.ChallengeStreamId != null)
                    _ = BuilderBaseAttack.EndChallenge(state, null, null);
                ServerMessageManager.SendMessage(new BuilderBaseResultMessage
                {
                    BattleId = state.BattleId, AccountId = session.AccountId, Stars = -1
                }, session.GetSocket(9));
                var failure = new Village2AttackAvatarFailedMessage();
                failure.GetByteStream().WriteInt(1);
                session.SendPiranhaMessage(failure, 1);
                return null;
            }
        }

        public static GameMode LoadReengagementAttackState(HomeSession session, GameReengagementAttackState state)
        {
            var home = RemoveIntermediateStorage(state.Home);
            int now = TimeUtil.GetTimestamp();
            int elapsed = Math.Max(0, now - state.SaveTime);
            var message = new EnemyHomeDataMessage();
            message.SetAttackSource(11);
            message.SetCurrentTimeInSecondsSinceEpoch(now);
            message.SetSecondsSinceLastSave(elapsed);
            message.SetLogicClientHome(home);
            message.SetOwnerLogicClientAvatar(state.HomeOwnerAvatar);
            message.SetAttackerLogicClientAvatar(state.PlayerAvatar);
            message.Encode();

            CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(home.GetEventsJSON());
            CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());
            var mode = new GameMode(session);
            var logic = mode.m_logicGameMode;
            mode.m_avatarChangeListener = new AvatarChangeListener(mode, state.PlayerAvatar);
            state.PlayerAvatar.SetChangeListener(mode.m_avatarChangeListener);
            state.HomeOwnerAvatar.SetChangeListener(new ServerTimeAvatarChangeListener(logic));
            logic.LoadDirectAttackState(home, state.HomeOwnerAvatar, state.PlayerAvatar, elapsed, 2, now);
            session.SendPiranhaMessage(message, 1);
            return mode;
        }

        public static GameMode LoadMatchedAttackState(HomeSession session, GameMatchedAttackState state)
        {
            try
            {
                LogicClientHome home = GameMode.RemoveIntermediateStorage(state.Home);
                LogicClientAvatar homeOwnerAvatar = state.HomeOwnerAvatar;
                LogicClientAvatar attackerLogicClientAvatar = state.PlayerAvatar;

                if (state.CapitalContext != null)
                {
                    attackerLogicClientAvatar.SetResourceCap(LogicDataTables.GetCapitalResourceData(),
                        LogicDataTables.GetGlobals().GetCapitalResourceCaps()[LogicGamePlayUtil.GetCapitalEstateLevel(attackerLogicClientAvatar)]);
                    var info = state.CapitalContext.GetCapitalInfo();
                    var items = LogicDataTables.GetAllCapitalCombatItems();
                    for (int i = 0; i < items.Size(); i++)
                    {
                        int level = info.GetCombatItemLevel(items[i]);
                        if (level >= 0)
                            attackerLogicClientAvatar.SetUnitUpgradeLevel(items[i], level);
                    }
                }

                int currentTimestamp = TimeUtil.GetTimestamp();
                int secondsSinceLastSave = state.SaveTime != -1 ? currentTimestamp - state.SaveTime : 0;
                int secondsSinceLastMaintenance = state.MaintenanceTime != -1 ? currentTimestamp - state.MaintenanceTime : 0;

                EnemyHomeDataMessage enemyHomeDataMessage = new EnemyHomeDataMessage();

                enemyHomeDataMessage.SetCurrentTimeInSecondsSinceEpoch(currentTimestamp);
                enemyHomeDataMessage.SetSecondsSinceLastSave(secondsSinceLastSave);
                enemyHomeDataMessage.SetSecondsToLatestMaintenance(secondsSinceLastMaintenance);
                enemyHomeDataMessage.SetLogicClientHome(home);
                enemyHomeDataMessage.SetOwnerLogicClientAvatar(homeOwnerAvatar);
                enemyHomeDataMessage.SetAttackerLogicClientAvatar(attackerLogicClientAvatar);
                const int revengeSource = 2;
                const int matchedSource = 3;
                const int legendSource = 10;
                const int capitalRaidSource = 12;
                bool ranked = state.Ranked && state.CapitalContext == null && state.RevengeId == null;
                bool legend = !ranked && state.CapitalContext == null && state.RevengeId == null && attackerLogicClientAvatar.GetMatchmakingType() == 1;
                bool snapshot = legend || ranked;
                var tier = snapshot ? LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER)?.GetItemAt(attackerLogicClientAvatar.GetLeagueTier()) as LogicLeagueTierData : null;
                var modifier = tier?.GetBattleModifier();
                enemyHomeDataMessage.SetBattleModifierData(modifier);
                enemyHomeDataMessage.SetCapitalContext(state.CapitalContext);
                enemyHomeDataMessage.SetAttackSource(state.CapitalContext != null ? capitalRaidSource :
                                                     state.RevengeId != null ? revengeSource : ranked ? 15 : legend ? legendSource : matchedSource);
                enemyHomeDataMessage.SetAvatarStreamEntryId(state.RevengeId);
                if (snapshot)
                    enemyHomeDataMessage.SetAttackerLogicClientAvatar(CopyAvatar(attackerLogicClientAvatar));
                else
                    enemyHomeDataMessage.Encode();

                CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
                CompressibleStringHelper.Uncompress(home.GetEventsJSON());
                CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

                GameMode gameMode = new GameMode(session);

                gameMode.m_avatarChangeListener = new AvatarChangeListener(gameMode, attackerLogicClientAvatar);
                attackerLogicClientAvatar.SetChangeListener(gameMode.m_avatarChangeListener);
                if (snapshot)
                {
                    (home, homeOwnerAvatar) = LegendDefense.Snapshot(home, homeOwnerAvatar, currentTimestamp, ranked);
                    gameMode.m_warDefender = new WarDefenderChangeListener(session, gameMode.m_logicGameMode, 0, state.LiveReplayId);
                    homeOwnerAvatar.SetChangeListener(gameMode.m_warDefender);
                }
                else
                {
                    homeOwnerAvatar.SetChangeListener(new ServerTimeAvatarChangeListener(gameMode.m_logicGameMode));
                }

                if (state.RevengeId != null)
                {
                    gameMode.m_unspentRevengeId = state.RevengeId;
                    gameMode.m_revengeProtection = new HomeChangeListener(gameMode);
                    home.SetChangeListener(gameMode.m_revengeProtection);
                    gameMode.m_logicGameMode.LoadRevengeAttackState(home, homeOwnerAvatar, attackerLogicClientAvatar, secondsSinceLastSave, state.RevengeId, secondsSinceLastMaintenance, currentTimestamp);
                    gameMode.RecordRevengeProducers();
                }
                else
                {
                    gameMode.m_logicGameMode.LoadMatchedAttackState(home, homeOwnerAvatar, attackerLogicClientAvatar, secondsSinceLastSave, secondsSinceLastMaintenance, currentTimestamp,
                        ranked ? 2 : legend ? 1 : 0, state.CapitalContext, false, modifier);
                    if (state.CapitalContext != null)
                    {
                        gameMode.m_capitalClan = attackerLogicClientAvatar.GetAllianceId();
                        gameMode.m_startingCapitalGold = attackerLogicClientAvatar.GetCapitalResources();
                        var district = gameMode.m_logicGameMode.GetLevel().GetCapitalDistrict();
                        var level = gameMode.m_logicGameMode.GetReplay().GetJson().GetJSONObject("level");
                        level.Put("capital_district", new LogicJSONNumber(district.GetGlobalID()));
                    }
                    if (snapshot)
                    {
                        enemyHomeDataMessage.SetLogicClientHome(LegendDefense.VisibleHome(home, gameMode.m_logicGameMode));
                        enemyHomeDataMessage.SetOwnerLogicClientAvatar(homeOwnerAvatar);
                        enemyHomeDataMessage.Encode();
                    }
                }
                gameMode.m_gameDefenderLocked = state.GameDefenderLocked;
                gameMode.m_liveReplayId = state.LiveReplayId;

                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(gameMode.m_logicGameMode.GetReplay().GetJson())), out byte[] streamJSON);
                ServerMessageManager.SendMessage(new InitializeLiveReplayMessage
                {
                    AccountId = gameMode.m_liveReplayId,
                    StreamData = streamJSON
                }, 9);

                session.SendPiranhaMessage(enemyHomeDataMessage, 1);

                return gameMode;
            }
            catch (Exception exception)
            {
                if (state.CapitalContext != null)
                {
                    Core.Capital.CapitalRaid.Finish(state.PlayerAvatar.GetAllianceId(), state.LiveReplayId, null, null, 0, 0);
                    ServerMessageManager.SendMessage(new EndLiveReplayMessage { AccountId = state.LiveReplayId }, 9);
                    session.SendPiranhaMessage(new Supercell.Magic.Logic.Message.Alliance.Capital.CapitalRaidAttackDistrictFailedMessage(), 1);
                    session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.HOME }, 9);
                }
                if (state.RevengeId != null)
                {
                    ServerMessageManager.SendMessage(new RevengeDefenseMessage { AccountId = state.HomeOwnerAvatar.GetId(), LiveReplayId = state.LiveReplayId }, 9);
                    ServerMessageManager.SendMessage(new EndLiveReplayMessage { AccountId = state.LiveReplayId }, 9);
                    session.SendPiranhaMessage(new AttackHomeFailedMessage(), 1);
                    session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.HOME }, 9);
                }
                Logging.Error("GameMode.loadMatchedAttackState: exception while the loading of attack state: " + exception);
            }

            return null;
        }

        // Loading a battle changes the avatar of the attacker. The client gets it unchanged and loads the battle itself.
        private static LogicClientAvatar CopyAvatar(LogicClientAvatar avatar)
        {
            ByteStream stream = new ByteStream(256);
            avatar.Encode(stream);
            stream.ResetOffset();
            LogicClientAvatar copy = new LogicClientAvatar();
            copy.Decode(stream);
            return copy;
        }

        internal static LogicClientHome CreateVisibleBattleHome(LogicClientHome home, LogicJSONObject snapshot)
        {
            LogicClientHome visible = new LogicClientHome();
            visible.SetHomeId(home.GetHomeId());
            visible.SetUncompressedHomeJSON(LogicJSONParser.CreateJSONString(snapshot));
            CompressibleStringHelper.Compress(visible.GetCompressibleHomeJSON());
            visible.GetGlobalsJSON().Set(ResourceManager.SERVER_SAVE_FILE_GLOBAL);
            // Calendar IDs and versions affect the battle checksum.
            visible.SetEventsJSON(home.GetEventsJSON().Get());
            CompressibleStringHelper.Compress(visible.GetEventsJSON());
            return visible;
        }

        public static GameMode LoadWarState(HomeSession session, GameWarState state)
        {
            int now = TimeUtil.GetTimestamp();
            GameMode game = new GameMode(session);
            LogicGameMode mode = game.m_logicGameMode;
            LogicClientHome home = state.Home;
            LogicClientAvatar player = state.PlayerAvatar;
            LogicClientAvatar owner = state.HomeOwnerAvatar;
            try
            {
                game.m_avatarChangeListener = new AvatarChangeListener(game, player);
                player.SetChangeListener(game.m_avatarChangeListener);
                if (state.LiveReplayId == null)
                {
                    AllianceWarVisitDataMessage visit = new AllianceWarVisitDataMessage();
                    visit.SetCurrentTime(now);
                    visit.SetVisitedAvatarId(owner.GetId());
                    visit.SetVisitedClientHome(home);
                    visit.SetVisitType(state.WarType);
                    visit.SetVisitorAvatar(player);
                    visit.SetBattleModifier(state.BattleModifier);
                    visit.Encode();

                    CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
                    CompressibleStringHelper.Uncompress(home.GetEventsJSON());
                    CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());
                    mode.LoadVisitState(home, owner, player, 0, state.VisitType, now, state.BattleModifier);
                    session.SendPiranhaMessage(visit, 1);
                    return game;
                }

                game.m_warDefender = new WarDefenderChangeListener(session, mode, state.WarId, state.LiveReplayId);
                owner.SetChangeListener(game.m_warDefender);
                game.m_warId = state.WarId;
                game.m_liveReplayId = state.LiveReplayId;
                CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
                CompressibleStringHelper.Uncompress(home.GetEventsJSON());
                CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());
                LogicClientAvatar attacker = CopyAvatar(player);
                mode.LoadClanWarsAttackState(home, owner, player, 0, state.PreviousStars, state.WarType, now, state.BattleModifier);
                // The client gets no slots for the hidden castle troops.
                owner.GetAllianceUnits().Clear();

                LogicJSONObject snapshot = LogicJSONParser.ParseObject(home.GetHomeJSON());
                snapshot.Remove("buildings");
                snapshot.Remove("traps");
                snapshot.Put("buildings", mode.GetLevel().GetGameObjectManagerAt(0).SaveGameObjects(LogicGameObjectType.BUILDING, 0));
                snapshot.Put("traps", mode.GetLevel().GetGameObjectManagerAt(0).SaveGameObjects(LogicGameObjectType.TRAP, 0));
                var visible = CreateVisibleBattleHome(home, snapshot);
                LogicClientAvatar defender = LogicClientAvatar.GetDefaultAvatar();
                defender.LoadForReplay(snapshot);
                defender.SetCurrentHomeId(home.GetHomeId());

                AllianceWarAttackDataMessage start = new AllianceWarAttackDataMessage();
                start.SetAttackerAvatar(attacker);
                start.SetDefenderClientHome(visible);
                start.SetDefenderAvatar(defender);
                start.SetCurrentTimeSecondsSinceEpoch(now);
                start.SetWarType(state.WarType);
                start.SetBattleModifier(state.BattleModifier);
                start.Encode();

                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(LogicJSONParser.CreateJSONString(mode.GetReplay().GetJson())), out byte[] replay);
                ServerMessageManager.SendMessage(new InitializeLiveReplayMessage { AccountId = state.LiveReplayId, StreamData = replay }, 9);
                session.SendPiranhaMessage(start, 1);
                return game;
            }
            catch (Exception exception)
            {
                Logging.Error("GameMode.loadWarState: " + exception);
                if (state.LiveReplayId != null)
                {
                    WarAttackDelivery.Abort(state.WarId, state.LiveReplayId);
                    ServerMessageManager.SendMessage(new EndLiveReplayMessage { AccountId = state.LiveReplayId }, 9);
                    AllianceWarAttackAvatarFailedMessage failed = new AllianceWarAttackAvatarFailedMessage();
                    failed.SetDefenderId(owner.GetId());
                    failed.SetFailureCode(1);
                    session.SendPiranhaMessage(failed, 1);
                }
                else
                {
                    AllianceWarVisitFailedMessage failed = new AllianceWarVisitFailedMessage();
                    failed.SetFailureCode(2);
                    failed.SetDefenderId(owner.GetId());
                    session.SendPiranhaMessage(failed, 1);
                }

                session.SendMessage(new ChangeGameStateMessage { StateType = GameStateType.HOME }, 9);
                return null;
            }
        }

        private void FinishWarAttack()
        {
            var log = this.m_logicGameMode.GetLevel().GetBattleLog();
            int stars = log.GetStars();
            int destruction = log.GetDestructionPercentage();
            int duration = log.GenerateAttackerJSON().GetJSONObject("stats").GetJSONNumber("battleTime").GetIntValue();
            long war = this.m_warId;
            long liveReplay = this.m_liveReplayId;
            int now = TimeUtil.GetTimestamp();
            string json = LogicJSONParser.CreateJSONString(this.m_logicGameMode.GetReplay().GetJson(), 1536);
            WarResultOutbox.Enqueue(new WarAttackUpdateRequestMessage
            {
                Action = WarAttackUpdateRequestMessage.FINISH, WarId = war, LiveReplayId = liveReplay, Timestamp = now,
                Stars = stars, Destruction = destruction, Duration = duration, Replay = json
            });
        }

        public static GameMode LoadVisitAttackState(HomeSession session, GameVisitState state)
        {
            LogicClientHome home = GameMode.RemoveIntermediateStorage(state.Home);
            LogicClientAvatar homeOwnerAvatar = state.HomeOwnerAvatar;
            LogicClientAvatar visitorAvatar = state.PlayerAvatar;

            int currentTimestamp = TimeUtil.GetTimestamp();
            int secondsSinceLastSave = state.SaveTime != -1 ? currentTimestamp - state.SaveTime : 0;

            VisitedHomeDataMessage visitedHomeDataMessage = new VisitedHomeDataMessage();

            visitedHomeDataMessage.SetCurrentTimestamp(currentTimestamp);
            visitedHomeDataMessage.SetSecondsSinceLastSave(secondsSinceLastSave);
            visitedHomeDataMessage.SetLogicClientHome(home);
            visitedHomeDataMessage.SetOwnerLogicClientAvatar(homeOwnerAvatar);
            visitedHomeDataMessage.SetVisitType(state.VisitType);
            visitedHomeDataMessage.SetVisitorLogicClientAvatar(visitorAvatar);
            visitedHomeDataMessage.Encode();

            CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(home.GetEventsJSON());
            CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());

            try
            {
                GameMode gameMode = new GameMode(session);

                gameMode.m_avatarChangeListener = new AvatarChangeListener(gameMode, visitorAvatar);
                visitorAvatar.SetChangeListener(gameMode.m_avatarChangeListener);

                gameMode.m_logicGameMode.LoadVisitState(home, homeOwnerAvatar, visitorAvatar, secondsSinceLastSave, 0, currentTimestamp);

                session.SendPiranhaMessage(visitedHomeDataMessage, 1);

                return gameMode;
            }
            catch (Exception exception)
            {
                Logging.Error("GameMode.loadVisitAttackState: exception while the loading of visit state: " + exception);
            }

            return null;
        }

        private static LogicClientHome RemoveIntermediateStorage(LogicClientHome home)
        {
            LogicCompressibleString homeJSON = home.GetCompressibleHomeJSON();
            CompressibleStringHelper.Uncompress(homeJSON);

            LogicJSONObject jsonObject = LogicJSONParser.ParseObject(homeJSON.Get());
            jsonObject.Remove("intermediate_storage");

            homeJSON.Set(LogicJSONParser.CreateJSONString(jsonObject, 1536));
            CompressibleStringHelper.Compress(homeJSON);

            return home;
        }
    }
}
