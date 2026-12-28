namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.War;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class WarBattle
    {
        public static void Receive(ForwardLogicRequestMessage message)
        {
            var action = LogicMagicMessageFactory.Instance.CreateMessageByType(message.MessageType);
            action.GetByteStream().SetByteArray(message.MessageBytes, message.MessageLength);
            action.SetMessageVersion(message.MessageVersion);
            action.Decode();
            var prepare = new PrepareWarBattleMessage
            {
                SessionId = message.SessionId,
                AccountId = message.AccountId,
                Action = message.MessageType
            };
            switch (action)
            {
                case AllianceWarAttackAvatarMessage attack:
                    prepare.TargetId = attack.GetTargetAvatarId();
                    break;
                case AllianceWarVisitMessage visit:
                    prepare.TargetId = visit.GetTargetAvatarId();
                    if (visit.GetWarId() != null)
                        prepare.RequestedWarId = visit.GetWarId();
                    break;
                case AllianceWarRequestLiveReplayMessage watch:
                    prepare.TargetId = watch.GetTargetAvatarId();
                    break;
                case AllianceWarStopLiveReplayMessage:
                    break;
                default:
                    return;
            }

            ServerMessageManager.SendMessage(prepare, ServerManager.GetDocumentSocket(9, message.AccountId));
        }

        public static void Receive(WarBattleRequestMessage request)
        {
            if (request.SenderType != 9 || request.Battle.AccountId != (long)request.Player.GetId())
                return;

            ServerRequestManager.SendResponse(Prepare(request), request);
        }

        private static WarBattleResponseMessage Prepare(WarBattleRequestMessage request)
        {
            LogicClientAvatar player = request.Player;
            long target = request.Battle.TargetId;
            int now = TimeUtil.GetTimestamp();
            WarStore store = ServerWar.Wars;
            WarDocument war = player.IsInAlliance() ? store.View(player.GetAllianceId(), player.GetId()) : null;
            if (request.Battle.Action == AllianceWarRequestLiveReplayMessage.MESSAGE_TYPE)
            {
                WarAttack live = war?.Attacks.FirstOrDefault(a => !a.Finished && a.DefenderId == target);
                if (live == null || live.RevealTime == 0 || now >= live.StartTime + WarStore.ATTACK_TIMEOUT)
                    return new WarBattleResponseMessage();

                return new WarBattleResponseMessage
                {
                    Success = true,
                    SpectateReplayId = live.LiveReplayId,
                    IsEnemy = (long) player.GetAllianceId() != war.Member(live.AttackerId).ClanId
                };
            }

            bool attack = request.Battle.Action == AllianceWarAttackAvatarMessage.MESSAGE_TYPE;
            WarParticipant defender = war?.Member(target);
            if (defender == null || request.Battle.RequestedWarId != 0 && request.Battle.RequestedWarId != war.Id ||
                !attack && (request.Battle.Action != AllianceWarVisitMessage.MESSAGE_TYPE || request.LiveReplayId != 0 ||
                    war.Phase != WarPhase.Battle && !(war.InPreparation(now) && defender.ClanId == (long) player.GetAllianceId())))
                return new WarBattleResponseMessage { FailureCode = attack ? 3 : 1 };

            if (attack)
            {
                int failure = AttackFailure(war, player, target, now);
                if (failure != 0)
                    return new WarBattleResponseMessage { FailureCode = failure };
                if (!store.BeginAttack(war.Id, player.GetAllianceId(), player.GetId(), target, request.LiveReplayId, now))
                    return new WarBattleResponseMessage { FailureCode = 6 };
            }

            try
            {
                LogicLong replay = attack ? (LogicLong) request.LiveReplayId : null;
                return new WarBattleResponseMessage { Success = true, State = CreateState(war, player, target, replay, now) };
            }
            catch (Exception exception)
            {
                Logging.Error("Failed to open war snapshot: " + exception);
                if (attack)
                    store.AbortAttack(war.Id, request.LiveReplayId);
                return new WarBattleResponseMessage { FailureCode = 2 };
            }
        }

        public static void Receive(WarAttackUpdateRequestMessage update)
        {
            if (update.SenderType != 10 && !(update.SenderType == 9 && update.Action == WarAttackUpdateRequestMessage.ABORT))
                return;

            WarStore store = ServerWar.Wars;
            if (update.Action == WarAttackUpdateRequestMessage.ABORT && update.WarId == 0 && update.ClanId != 0)
                update.WarId = store.Find(update.ClanId)?.Id ?? 0;
            bool accepted;
            bool recorded = false;
            if (update.Action == WarAttackUpdateRequestMessage.FINISH && !string.IsNullOrEmpty(update.Replay))
            {
                (accepted, recorded) = store.RecordFinish(update.WarId, update.LiveReplayId, update.Stars,
                    update.Destruction, update.Duration, 0, update.Timestamp, update.Replay);
            }
            else
            {
                accepted = update.Action switch
                {
                    WarAttackUpdateRequestMessage.REVEAL => store.RevealAttack(update.WarId, update.LiveReplayId, update.Timestamp),
                    WarAttackUpdateRequestMessage.ABORT => store.AbortAttack(update.WarId, update.LiveReplayId),
                    _ => false
                };
            }

            // Acknowledge only after the score and pending payload have committed together.
            ServerRequestManager.SendResponse(new WarAttackUpdateResponseMessage { Success = accepted }, update);
            if (recorded)
                WarReplayDelivery.Send(store, update.WarId, update.LiveReplayId, update.Replay);
        }

        // MessageManager::receiveMessage (0x10064B360). BeginAttack repeats all admission checks in storage.
        private static int AttackFailure(WarDocument war, LogicClientAvatar player, long target, int now)
        {
            long attacker = player.GetId();
            long clan = player.GetAllianceId();
            if (war.Phase != WarPhase.Battle || now >= war.EndTime)
                return 14;
            if (war.Member(attacker)?.ClanId != clan || war.Member(target).ClanId == clan)
                return 4;
            if (war.Attacks.Any(a => !a.Finished && a.AttackerId == attacker))
                return 7;
            if (war.Attacks.Count(a => a.AttackerId == attacker) >= war.AttacksPerMember)
                return 5;
            if (war.Attacks.Any(a => a.AttackerId == attacker && a.DefenderId == target))
                return 13;
            return war.Attacks.Any(a => !a.Finished && a.DefenderId == target) ? 6 : 0;
        }

        /// <summary>Flatten the selected layout of the frozen village. A war visit or attack loads a single-layout snapshot.</summary>
        public static GameWarState CreateState(WarDocument war, LogicClientAvatar player, LogicLong target, LogicLong liveReplayId, int now)
        {
            WarParticipant member = war.Member(target);
            GameDocument frozen = ServerDocument.Load<GameDocument>(member.Snapshot);
            LogicClientHome home = frozen.LogicClientHome;
            home.GetGlobalsJSON().Set(ResourceManager.SERVER_SAVE_FILE_GLOBAL);
            home.GetEventsJSON().Set(ResourceManager.SERVER_SAVE_FILE_CALENDAR);
            CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());
            CompressibleStringHelper.Uncompress(home.GetEventsJSON());

            LogicGameMode preview = new LogicGameMode();
            try
            {
                LogicClientAvatar owner = frozen.LogicClientAvatar;
                owner.ClearAllianceUnits();
                preview.LoadVisitState(home, owner, LogicClientAvatar.GetDefaultAvatar(), 0, 0, now);
                LogicLevel level = preview.GetLevel();
                level.SetMatchType(5, null);
                level.SetWarType(war.LeagueId != 0 ? 2 : war.Friendly ? 1 : 0);
                if (liveReplayId == null)
                    level.StripAndStoreHiddenObjects();

                LogicJSONObject snapshot = new LogicJSONObject();
                snapshot.Put("exp_ver", new LogicJSONNumber(level.GetLevelExpansionVersion()));
                level.GetGameObjectManagerAt(0).SaveToSnapshot(snapshot, level.GetLayoutIndex(0));
                owner.SaveSnapShot(snapshot, null, new LogicArrayList<LogicUnitSlot>(), false);

                LogicClientHome village = new LogicClientHome();
                village.SetHomeId(target);
                village.SetUncompressedHomeJSON(LogicJSONParser.CreateJSONString(snapshot));
                CompressibleStringHelper.Compress(village.GetCompressibleHomeJSON());

                LogicClientAvatar defender = LogicClientAvatar.GetDefaultAvatar();
                defender.LoadForReplay(snapshot);
                defender.SetCurrentHomeId(target);
                if (liveReplayId != null)
                {
                    foreach (WarDonation donation in member.Donations)
                    {
                        LogicCharacterData unit = (LogicCharacterData) LogicDataTables.GetDataById(donation.UnitId);
                        defender.SetAllianceUnitCount(unit, donation.Level, defender.GetAllianceUnitCount(unit, donation.Level) + 1);
                    }
                }

                return new GameWarState
                {
                    Home = village,
                    PlayerAvatar = player,
                    HomeOwnerAvatar = defender,
                    VisitType = war.Friendly ? 4 : 1,
                    WarType = level.GetWarType(),
                    WarId = war.Id,
                    BattleModifier = war.ModifierId > 0 ? LogicDataTables.GetDataById(war.ModifierId) as LogicBattleModifierData : null,
                    LiveReplayId = liveReplayId,
                    PreviousStars = war.BestAttack(target)?.Stars ?? 0
                };
            }
            finally
            {
                preview.Destruct();
            }
        }
    }
}
