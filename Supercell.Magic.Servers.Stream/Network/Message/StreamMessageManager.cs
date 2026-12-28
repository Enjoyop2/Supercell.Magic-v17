namespace Supercell.Magic.Servers.Stream.Network.Message
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Stream.Logic;
    using Supercell.Magic.Servers.Stream.Session;
    using Supercell.Magic.Servers.Stream.Util;

    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Servers.Core.Network.Request;

    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class StreamMessageManager : ServerMessageManager
    {
        public override void OnReceiveAccountMessage(ServerAccountMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.WAR_LEAGUE_UPDATE:
                    if (message.SenderType == ServerCore.WAR)
                        WarClanUpdates.League((WarLeagueUpdateMessage)message);
                    break;
                case ServerMessageType.CLAN_GAMES_ACTION:
                    if (message.SenderType == 10)
                        ClanGames.Receive((ClanGamesActionMessage)message);
                    break;
                case ServerMessageType.ALLIANCE_WAR_ACTION:
                    var action = (AllianceWarActionMessage)message;
                    if (message.SenderType == ServerCore.WAR)
                    {
                        if (AllianceManager.TryGet(action.AccountId, out Alliance clan))
                        {
                            var failed = new AllianceWarDataFailedMessage();
                            failed.SetReason(1);
                            clan.GetCurrentOnlineMemberSession(action.MemberId)?.SendPiranhaMessage(failed, 1);
                        }
                    }
                    else if (action.Action is LogicCommandType.CREATE_WAR_SIGNUP_ENTRY or LogicCommandType.REMOVE_CURRENT_WAR_SIGNUP_ENTRY
                              or LogicCommandType.SEND_ARRANGED_WAR_REQUEST or LogicCommandType.ACCEPT_ARRANGED_WAR)
                        WarChatBridge.Receive(action);
                    else
                        SendMessage(action, ServerManager.GetWarSocket());
                    break;
                case ServerMessageType.CAPITAL_CHANGED:
                    if (message.SenderType is ServerCore.CAPITAL or 9 or 10 && AllianceManager.TryGet(message.AccountId, out var capital))
                        capital.SendCapitalUpdate();
                    break;
                case ServerMessageType.WAR_CLAN_UPDATE:
                    WarClanUpdates.Receive((WarClanUpdateMessage)message);
                    break;
                case ServerMessageType.WAR_INVITATION:
                    WarChatBridge.Receive((WarInvitationMessage)message);
                    break;
                case ServerMessageType.LEAVE_ALLIANCE_MEMBER:
                    StreamMessageManager.OnLeaveAllianceMemberMessageReceived((LeaveAllianceMemberMessage) message);
                    break;
                case ServerMessageType.KICK_ALLIANCE_MEMBER:
                    StreamMessageManager.OnKickAllianceMemberMessageReceived((KickAllianceMemberMessage) message);
                    break;
                case ServerMessageType.AVATAR_STREAM_SEEN:
                    StreamMessageManager.OnAvatarStreamSeenMessageReceived((AvatarStreamSeenMessage) message);
                    break;
                case ServerMessageType.REMOVE_AVATAR_STREAM:
                    StreamMessageManager.OnRemoveAvatarStreamMessageReceived((RemoveAvatarStreamMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_AVATAR_CHANGES:
                    StreamMessageManager.OnAllianceUpdateAvatarDataMessageReceived((AllianceAvatarChangesMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_CREATE_MAIL:
                    StreamMessageManager.OnAllianceCreateMailMessageReceived((AllianceCreateMailMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_SHARE_REPLAY:
                    StreamMessageManager.OnAllianceShareReplayMessageReceivedReceived((AllianceShareReplayMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_REQUEST_ALLIANCE_UNITS:
                    StreamMessageManager.OnAllianceRequestAllianceUnitsMessageReceived((AllianceRequestAllianceUnitsMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_UNIT_DONATE_RESPONSE:
                    StreamMessageManager.OnAllianceUnitDonateResponseMessageReceived((AllianceUnitDonateResponseMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_CHALLENGE_REQUEST:
                    StreamMessageManager.OnAllianceChallengeRequestMessageReceived((AllianceChallengeRequestMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_CHALLENGE_REPORT:
                    StreamMessageManager.OnAllianceChallengeReportMessageReceived((AllianceChallengeReportMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_CHALLENGE_LIVE_REPLAY_ID:
                    StreamMessageManager.OnAllianceChallengeLiveReplayIdMessageReceived((AllianceChallengeLiveReplayIdMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_CHALLENGE_SPECTATOR_COUNT:
                    StreamMessageManager.OnAllianceChallengeSpectatorCountMessageReceived((AllianceChallengeSpectatorCountMessage) message);
                    break;
            }
        }

        private static void OnRemoveAvatarStreamMessageReceived(RemoveAvatarStreamMessage message)
        {
            StreamManager.RemoveAvatarStream(message.AccountId);
        }

        private static void OnLeaveAllianceMemberMessageReceived(LeaveAllianceMemberMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance) && alliance.Members.TryGetValue(message.MemberId, out AllianceMemberEntry memberEntry))
            {
                alliance.RemoveMember(memberEntry, AllianceEventStreamEntryType.LEFT, memberEntry);
                AllianceManager.Save(alliance);
            }
            else
            {
                ServerMessageManager.SendMessage(new AllianceLeavedMessage
                {
                    AccountId = message.MemberId,
                    AllianceId = message.AccountId
                }, 9);
            }
        }

        private static void OnKickAllianceMemberMessageReceived(KickAllianceMemberMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance) &&
                alliance.Members.TryGetValue(message.MemberId, out AllianceMemberEntry memberEntry) &&
                alliance.Members.TryGetValue(message.KickedMemberId, out AllianceMemberEntry kickedMemberEntry) &&
                kickedMemberEntry.HasLowerRoleThan(memberEntry.GetRole()))
            {
                alliance.KickedMembersTimes[message.KickedMemberId] = DateTime.UtcNow;
                alliance.RemoveMember(kickedMemberEntry, AllianceEventStreamEntryType.KICKED, memberEntry);
                AllianceManager.Save(alliance);

                AllianceKickOutStreamEntry allianceKickOutStreamEntry = new AllianceKickOutStreamEntry();

                allianceKickOutStreamEntry.SetSenderAvatarId(memberEntry.GetAvatarId());
                allianceKickOutStreamEntry.SetSenderHomeId(memberEntry.GetHomeId());
                allianceKickOutStreamEntry.SetSenderName(memberEntry.GetName());
                allianceKickOutStreamEntry.SetSenderLevel(memberEntry.GetExpLevel());
                allianceKickOutStreamEntry.SetSenderLeagueType(memberEntry.GetLeagueType());

                allianceKickOutStreamEntry.SetMessage(message.Message ?? string.Empty);
                allianceKickOutStreamEntry.SetAllianceId(alliance.Id);
                allianceKickOutStreamEntry.SetAllianceName(alliance.Header.GetAllianceName());
                allianceKickOutStreamEntry.SetAllianceBadgeData(alliance.Header.GetAllianceBadgeInfo());

                ServerMessageManager.SendMessage(new CreateAvatarStreamMessage
                {
                    AccountId = message.KickedMemberId,
                    Entry = allianceKickOutStreamEntry
                }, 9);
            }
        }

        private static void OnAllianceUpdateAvatarDataMessageReceived(AllianceAvatarChangesMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance) && alliance.Members.TryGetValue(message.MemberId, out AllianceMemberEntry memberEntry))
            {
                bool updateScoring = false;
                DonateStreamEntry request = null;
                string previousName = memberEntry.GetName();

                for (int i = 0; i < message.AvatarChanges.Size(); i++)
                {
                    AvatarChange avatarChange = message.AvatarChanges[i];
                    
                    avatarChange.ApplyAvatarChange(memberEntry);

                    if (avatarChange is SelfDonatedUnitAvatarChange unit)
                    {
                        request ??= FindTroopRequest(alliance, message.MemberId);
                        request?.AddDonation(message.MemberId, unit.Data, unit.UpgradeLevel);
                    }

                    if (avatarChange.GetAvatarChangeType() == AvatarChangeType.SCORE || avatarChange.GetAvatarChangeType() == AvatarChangeType.DUEL_SCORE)
                        updateScoring = true;
                }

                AllianceSession currentSession = alliance.GetCurrentOnlineMemberSession(message.MemberId);

                if (currentSession != null && currentSession.LogicClientAvatar != null)
                {
                    for (int i = 0; i < message.AvatarChanges.Size(); i++)
                    {
                        message.AvatarChanges[i].ApplyAvatarChange(currentSession.LogicClientAvatar);
                    }
                }

                if (request != null)
                    PublishRequest(alliance, request);

                if (memberEntry.GetName() != previousName)
                {
                    var update = new AllianceMemberMessage();
                    update.SetAllianceMemberEntry(memberEntry);
                    alliance.SendPiranhaMessage(update, 1);
                }

                if (updateScoring)
                    alliance.UpdateScoring();

                AllianceManager.Save(alliance);
            }
        }

        private static void PublishRequest(Alliance alliance, DonateStreamEntry request)
        {
            if (request.IsCastleFull() && request.GetDonationPendingRequestCount() <= 0)
            {
                alliance.RemoveStreamEntry(request.GetId());
                AllianceManager.Save(alliance);
            }
            else
            {
                StreamManager.Save(request);
                alliance.UpdateStreamEntry(request);
            }
        }

        private static DonateStreamEntry FindTroopRequest(Alliance alliance, LogicLong member)
        {
            for (int i = alliance.StreamEntryList.Size() - 1; i >= 0; i--)
            {
                if (StreamManager.GetAllianceStream(alliance.StreamEntryList[i]) is DonateStreamEntry request &&
                    request.GetSenderAvatarId().Equals(member))
                    return request;
            }
            return null;
        }

        private static void OnAllianceCreateMailMessageReceived(AllianceCreateMailMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance) && alliance.Members.TryGetValue(message.MemberId, out AllianceMemberEntry senderMemberEntry))
            {
                AllianceMailAvatarStreamEntry allianceMailAvatarStreamEntry = new AllianceMailAvatarStreamEntry();

                allianceMailAvatarStreamEntry.SetSenderAvatarId(senderMemberEntry.GetAvatarId());
                allianceMailAvatarStreamEntry.SetSenderHomeId(senderMemberEntry.GetHomeId());
                allianceMailAvatarStreamEntry.SetSenderName(senderMemberEntry.GetName());
                allianceMailAvatarStreamEntry.SetSenderLevel(senderMemberEntry.GetExpLevel());
                allianceMailAvatarStreamEntry.SetSenderLeagueType(senderMemberEntry.GetLeagueType());

                allianceMailAvatarStreamEntry.SetMessage(message.Message);
                allianceMailAvatarStreamEntry.SetAllianceId(alliance.Id);
                allianceMailAvatarStreamEntry.SetAllianceName(alliance.Header.GetAllianceName());
                allianceMailAvatarStreamEntry.SetAllianceBadgeData(alliance.Header.GetAllianceBadgeInfo());
                
                foreach (AllianceMemberEntry memberEntry in alliance.Members.Values)
                {
                    ServerMessageManager.SendMessage(new CreateAvatarStreamMessage
                    {
                        AccountId = memberEntry.GetAvatarId(),
                        Entry = allianceMailAvatarStreamEntry
                    }, 9);
                }
            }
        }

        private static void OnAvatarStreamSeenMessageReceived(AvatarStreamSeenMessage message)
        {
            AvatarStreamEntry entry = StreamManager.GetAvatarStream(message.AccountId);

            if (entry != null && entry.IsNew())
            {
                entry.SetIsNew(false);
                StreamManager.Save(entry);
            }
        }

        private static void OnAllianceShareReplayMessageReceivedReceived(AllianceShareReplayMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance) && alliance.Members.TryGetValue(message.MemberId, out AllianceMemberEntry memberEntry))
            {
                ServerRequestManager.Create(new LoadAvatarStreamRequestMessage
                {
                    Id = message.ReplayId
                }, ServerManager.GetDocumentSocket(11, message.ReplayId)).OnComplete = args =>
                {
                    if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                    {
                        LoadAvatarStreamResponseMessage responseMessage = (LoadAvatarStreamResponseMessage) args.ResponseMessage;
                        string replayMessage = message.Message;

                        if (replayMessage != null && replayMessage.Length > 128)
                            replayMessage = replayMessage.Substring(0, 128);

                        if (responseMessage.Entry is BuilderBaseBattleReportStreamEntry builderBaseReport)
                        {
                            StreamEntry sharedEntry = SharedBuilderBaseReplay.Create(builderBaseReport, memberEntry, replayMessage);
                            StreamManager.Create(alliance.Id, sharedEntry);
                            alliance.AddStreamEntry(sharedEntry);
                            AllianceManager.Save(alliance);
                        }
                        else if (responseMessage.Entry.GetStreamEntryType() == AvatarStreamEntryType.ATTACKER_BATTLE_REPORT ||
                            responseMessage.Entry.GetStreamEntryType() == AvatarStreamEntryType.DEFENDER_BATTLE_REPORT)
                        {
                            BattleReportStreamEntry battleReportStreamEntry = (BattleReportStreamEntry) responseMessage.Entry;
                            ReplayStreamEntry replayStreamEntry = new ReplayStreamEntry();
                            AllianceStreamEntryUtil.SetSenderInfo(replayStreamEntry, memberEntry);

                            replayStreamEntry.SetAttack(responseMessage.Entry.GetStreamEntryType() == AvatarStreamEntryType.ATTACKER_BATTLE_REPORT);
                            replayStreamEntry.SetBattleJSON(battleReportStreamEntry.GetBattleLogJSON());
                            replayStreamEntry.SetMajorVersion(battleReportStreamEntry.GetMajorVersion());
                            replayStreamEntry.SetMinorVersion(battleReportStreamEntry.GetMinorVersion());
                            replayStreamEntry.SetContentVersion(battleReportStreamEntry.GetContentVersion());
                            replayStreamEntry.SetReplayId(battleReportStreamEntry.GetReplayId());
                            replayStreamEntry.SetReplayShardId(battleReportStreamEntry.GetReplayShardId());
                            replayStreamEntry.SetOpponentName(battleReportStreamEntry.GetSenderName());

                            replayStreamEntry.SetMessage(replayMessage);

                            StreamManager.Create(alliance.Id, replayStreamEntry);

                            alliance.AddStreamEntry(replayStreamEntry);

                            AllianceManager.Save(alliance);
                        }
                    }
                };
            }
        }

        private static void OnAllianceRequestAllianceUnitsMessageReceived(AllianceRequestAllianceUnitsMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance) && alliance.Members.TryGetValue(message.MemberId, out AllianceMemberEntry memberEntry))
            {
                for (int i = 0; i < alliance.StreamEntryList.Size(); i++)
                {
                    StreamEntry streamEntry = StreamManager.GetAllianceStream(alliance.StreamEntryList[i]);

                    if (streamEntry != null && streamEntry.GetStreamEntryType() == StreamEntryType.DONATE && streamEntry.GetSenderAvatarId().Equals(memberEntry.GetAvatarId()))
                        alliance.RemoveStreamEntry(streamEntry.GetId());
                }

                DonateStreamEntry donateStreamEntry = new DonateStreamEntry();
                AllianceStreamEntryUtil.SetSenderInfo(donateStreamEntry, memberEntry);

                string donateMessage = message.Message;

                if (donateMessage.Length > 128)
                    donateMessage = donateMessage.Substring(0, 128);

                donateStreamEntry.SetMessage(donateMessage);
                donateStreamEntry.SetCastleLevel(message.CastleUpgradeLevel, message.CastleUsedCapacity, message.CastleTotalCapacity, message.CastleSpellUsedCapacity,
                                                 message.CastleSpellTotalCapacity, message.CastleSiegeMachineUsedCapacity, message.CastleSiegeMachineTotalCapacity);
                donateStreamEntry.SetAllianceUnits(message.AllianceUnits);

                if (message.RequiredUnits.Size() != 0)
                    donateStreamEntry.SetRequiredAllianceUnits(message.RequiredUnits, message.RequiredUnitsMaxLevel);

                StreamManager.Create(alliance.Id, donateStreamEntry);

                alliance.AddStreamEntry(donateStreamEntry);

                AllianceManager.Save(alliance);
            }
        }

        private static void OnAllianceUnitDonateResponseMessageReceived(AllianceUnitDonateResponseMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance))
            {
                StreamEntry streamEntry = StreamManager.GetAllianceStream(message.StreamId);

                if (streamEntry != null)
                {
                    DonateStreamEntry donateStreamEntry = (DonateStreamEntry) streamEntry;
                    if (donateStreamEntry.GetDonationPendingRequestCount() <= 0 || donateStreamEntry.GetDonateCount(message.MemberId, message.Data) <= 0)
                        return;

                    if (message.DeliveryComplete)
                    {
                        if (!message.Success)
                            donateStreamEntry.RemoveDonation(message.MemberId, message.Data);
                        donateStreamEntry.SetDonationPendingRequestCount(donateStreamEntry.GetDonationPendingRequestCount() - 1);
                        PublishRequest(alliance, donateStreamEntry);
                        return;
                    }

                    // Used capacity includes the donor's reservation. Self-fill can occupy it
                    // between approval and the donor's Home confirming payment.
                    int type = message.Data.GetCombatItemType();
                    if (message.Success && donateStreamEntry.GetCastleUsedCapacity(type) <= donateStreamEntry.GetCastleTotalCapacity(type))
                    {
                        LogicAllianceLevelData allianceLevel = LogicDataTables.GetAllianceLevel(alliance.Header.GetExpLevel());
                        LogicAllianceUnitReceivedCommand logicAllianceUnitReceivedCommand = new LogicAllianceUnitReceivedCommand();
                        message.UpgradeLevel = LogicMath.Clamp(message.UpgradeLevel + allianceLevel.GetTroopDonationUpgrade(), 0, message.Data.GetUpgradeLevelCount() - 1);
                        logicAllianceUnitReceivedCommand.SetData(message.MemberName, message.Data, message.UpgradeLevel);
                        ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
                        {
                            AccountId = donateStreamEntry.GetSenderAvatarId(),
                            Donation = message,
                            ServerCommand = logicAllianceUnitReceivedCommand
                        }, 9);
                        // A paid unit remains reserved until the recipient actually takes it.
                        return;
                    }

                    donateStreamEntry.RemoveDonation(message.MemberId, message.Data);
                    if (message.Success)
                        RefundDonor(message);

                    donateStreamEntry.SetDonationPendingRequestCount(donateStreamEntry.GetDonationPendingRequestCount() - 1);
                    PublishRequest(alliance, donateStreamEntry);
                }
                else if (message.Success && !message.DeliveryComplete)
                {
                    // The request was removed between the donor's tap and the payment.
                    RefundDonor(message);
                }
            }
        }

        private static void RefundDonor(AllianceUnitDonateResponseMessage message)
        {
            message.AccountId = message.MemberId;
            ServerMessageManager.SendMessage(message, 9);
        }

        private static void OnAllianceChallengeRequestMessageReceived(AllianceChallengeRequestMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance) && alliance.Members.TryGetValue(message.MemberId, out AllianceMemberEntry memberEntry))
            {
                bool builderBase = message.VillageType == 1;
                StreamEntryType challengeType = builderBase ? StreamEntryType.BUILDER_BASE_CHALLENGE : StreamEntryType.CHALLENGE;

                for (int i = 0; i < alliance.StreamEntryList.Size(); i++)
                {
                    StreamEntry streamEntry = StreamManager.GetAllianceStream(alliance.StreamEntryList[i]);

                    if (streamEntry != null && streamEntry.GetStreamEntryType() == challengeType && streamEntry.GetSenderAvatarId().Equals(memberEntry.GetAvatarId()))
                    {
                        if (ChallengeReservations.IsClosed(streamEntry))
                            return;

                        alliance.RemoveStreamEntry(streamEntry.GetId());
                        if (message.HomeJSON == null)
                            AllianceManager.Save(alliance);
                        break;
                    }
                }

                if (message.HomeJSON == null)
                    return;

                string challengeMessage = message.Message ?? string.Empty;

                if (challengeMessage.Length > 128)
                    challengeMessage = challengeMessage.Substring(0, 128);

                if (builderBase)
                {
                    BuilderBaseChallengeStreamEntry builderBaseEntry = new BuilderBaseChallengeStreamEntry();
                    AllianceStreamEntryUtil.SetSenderInfo(builderBaseEntry, memberEntry);
                    builderBaseEntry.SetMessage(challengeMessage);
                    StreamManager.Create(alliance.Id, builderBaseEntry, message.HomeJSON);
                    alliance.AddStreamEntry(builderBaseEntry);
                    AllianceManager.Save(alliance);
                    return;
                }

                ChallengeStreamEntry challengeStreamEntry = new ChallengeStreamEntry();
                AllianceStreamEntryUtil.SetSenderInfo(challengeStreamEntry, memberEntry);
                challengeStreamEntry.SetMessage(challengeMessage);
                challengeStreamEntry.SetSnapshotHomeJSON(message.HomeJSON);
                challengeStreamEntry.SetWarLayout(message.WarLayout);
                challengeStreamEntry.SetBattleModifierData(message.BattleModifier);

                StreamManager.Create(alliance.Id, challengeStreamEntry);

                alliance.AddStreamEntry(challengeStreamEntry);

                AllianceManager.Save(alliance);
            }
        }

        // Drain before the first clan login, then retry interrupted writes on the
        // same message loop as accepts, withdrawals and normal Battle notifications.
        public StreamMessageManager()
        {
            ChallengeReservations.Restore();
            RecoverChallengeResults();
        }

        public override Action Tick => RecoverChallengeResults;

        private static void RecoverChallengeResults()
        {
            var pending = ChallengeResults.Pending();
            foreach (var result in pending)
            {
                if (!OnAllianceChallengeReportMessageReceived(result))
                {
                    // A duplicate or an expired attempt cannot claim a later reservation.
                    using var db = DatabaseStorage.OpenConnection();
                    ChallengeResults.Remove(db, null, result);
                }
            }
            ChallengeReservations.Expire(pending);
        }

        private static bool OnAllianceChallengeReportMessageReceived(AllianceChallengeReportMessage message)
        {
            if (!AllianceManager.TryGet(message.AccountId, out var alliance) || alliance.StreamEntryList.IndexOf(message.StreamId) < 0 ||
                StreamManager.GetAllianceStream(message.StreamId) is not StreamEntry challenge ||
                !ChallengeReservations.Owns(challenge, message.LiveReplayId))
                return false;

            if (message.ReplayJSON != null && message.BattleLog != null)
            {
                ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(message.ReplayJSON), out byte[] replay);
                if (!StreamManager.CompleteChallenge(alliance, challenge, message, replay))
                    Logging.Warning("Could not save challenge result for " + message.StreamId);
                return true;
            }

            // Binding or loading failed before Battle could start.
            ChallengeReservations.Release(alliance.Id, challenge.GetId());
            return true;
        }

        private static void OnAllianceChallengeLiveReplayIdMessageReceived(AllianceChallengeLiveReplayIdMessage message)
        {
            if (StreamManager.GetAllianceStream(message.AccountId) is ChallengeStreamEntry streamEntry &&
                streamEntry.GetClosed() && streamEntry.GetLiveReplayId() == null)
            {
                ChallengeReservations.Bind(streamEntry, message.LiveReplayId);
            }
        }

        private static void OnAllianceChallengeSpectatorCountMessageReceived(AllianceChallengeSpectatorCountMessage message)
        {
            if (AllianceManager.TryGet(message.AccountId, out Alliance alliance))
            {
                if (StreamManager.GetAllianceStream(message.StreamId) is ChallengeStreamEntry streamEntry &&
                    LogicLong.Equals(streamEntry.GetLiveReplayId(), message.LiveReplayId) && streamEntry.GetLiveViewers() != message.Count)
                {
                    streamEntry.SetLiveViewers(message.Count);
                    alliance.UpdateStreamEntry(streamEntry);
                }
            }
        }

        public override void OnReceiveRequestMessage(ServerRequestMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.ADMIN_REQUEST when message.SenderType == 0:
                    AdminClanProgress.Apply((AdminRequestMessage)message);
                    break;
                case ServerMessageType.PUBLISH_ALLIANCE_NOTICE_REQUEST:
                {
                    var request = (PublishAllianceNoticeRequestMessage)message;
                    int error = message.SenderType == 10 ? ClanNotices.Publish(request) : 2;
                    ServerRequestManager.SendResponse(new PublishAllianceNoticeResponseMessage { Success = error == 0, ErrorCode = error }, request);
                    break;
                }
                case ServerMessageType.CREATE_ALLIANCE_REQUEST:
                    StreamMessageManager.OnCreateAllianceRequestMessageReceived((CreateAllianceRequestMessage) message);
                    break;
                case ServerMessageType.ALLIANCE_JOIN_REQUEST:
                    StreamMessageManager.OnAllianceJoinRequestMessageReceived((AllianceJoinRequestMessage) message);
                    break;

                case ServerMessageType.CLAIM_REVENGE_REQUEST:
                {
                    var claim = (ClaimRevengeRequestMessage)message;
                    var entry = message.SenderType == (claim.AttemptId == null ? 9 : 10)
                        ? StreamManager.ClaimRevenge(claim.OwnerId, claim.EntryId, claim.TargetId, claim.AttemptId, claim.ExpiresAt)
                        : null;
                    ServerRequestManager.SendResponse(new LoadAvatarStreamResponseMessage { Success = entry != null, Entry = entry }, message);
                    break;
                }
                case ServerMessageType.CREATE_AVATAR_STREAM_REQUEST:
                    StreamMessageManager.OnCreateAvatarStreamRequestMessageReceived((CreateAvatarStreamRequestMessage) message);
                    break;
                case ServerMessageType.CREATE_REPLAY_STREAM_REQUEST:
                    StreamMessageManager.OnCreateReplayStreamRequestMessageReceived((CreateReplayStreamRequestMessage) message);
                    break;
                case ServerMessageType.LOAD_REPLAY_STREAM_REQUEST:
                    StreamMessageManager.OnLoadReplayStreamRequestMessageReceived((LoadReplayStreamRequestMessage) message);
                    break;
                case ServerMessageType.LOAD_AVATAR_STREAM_REQUEST:
                    StreamMessageManager.OnLoadAvatarStreamRequestMessageReceived((LoadAvatarStreamRequestMessage) message);
                    break;
                case ServerMessageType.LOAD_AVATAR_STREAM_OF_TYPE_REQUEST:
                    StreamMessageManager.OnLoadAvatarStreamOfTypeRequestMessageReceived((LoadAvatarStreamOfTypeRequestMessage) message);
                    break;
                case ServerMessageType.REQUEST_ALLIANCE_JOIN_REQUEST:
                    StreamMessageManager.OnRequestAllianceJoinRequestMessageReceived((RequestAllianceJoinRequestMessage) message);
                    break;
            }
        }

        private static void OnCreateAllianceRequestMessageReceived(CreateAllianceRequestMessage message)
        {
            CreateAllianceResponseMessage createAllianceResponseMessage = new CreateAllianceResponseMessage();

            string allianceName = message.AllianceName;

            if (allianceName == null || allianceName.Length < 2)
            {
                createAllianceResponseMessage.ErrorReason = CreateAllianceResponseMessage.Reason.NAME_TOO_SHORT;
                ServerRequestManager.SendResponse(createAllianceResponseMessage, message);
                return;
            }

            if (allianceName.Length > 15)
            {
                createAllianceResponseMessage.ErrorReason = CreateAllianceResponseMessage.Reason.NAME_TOO_LONG;
                ServerRequestManager.SendResponse(createAllianceResponseMessage, message);
                return;
            }
            
            Alliance alliance = AllianceManager.Create();

            alliance.Header.SetAllianceName(allianceName);
            alliance.SetAllianceSettings(message.AllianceDescription, message.AllianceType, message.AllianceBadgeId, message.RequiredScore, message.RequiredDuelScore, message.RequiredTownHallLevel,
                                         message.WarFrequency, message.OriginData, message.ChatLocale, message.PublicWarLog, message.ArrangedWarEnabled, message.FamilyFriendly, message.TagList);

            createAllianceResponseMessage.Success = true;
            createAllianceResponseMessage.AllianceId = alliance.Id;

            AllianceManager.Save(alliance);
            ServerRequestManager.SendResponse(createAllianceResponseMessage, message);
        }

        private static void OnAllianceJoinRequestMessageReceived(AllianceJoinRequestMessage message)
        {
            AllianceJoinResponseMessage joinAllianceResponseMessage = new AllianceJoinResponseMessage();

            if (!AllianceManager.TryGet(message.AllianceId, out Alliance alliance))
            {
                joinAllianceResponseMessage.ErrorReason = AllianceJoinResponseMessage.Reason.GENERIC;
                ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                return;
            }

            if (!message.Created)
            {
                if (alliance.IsFull())
                {
                    joinAllianceResponseMessage.ErrorReason = AllianceJoinResponseMessage.Reason.FULL;
                    ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                    return;
                }

                if (!message.Invited)
                {
                    bool viaNotice = !string.IsNullOrEmpty(message.NoticeId);
                    if (viaNotice && (alliance.Notice?.Id != message.NoticeId || !alliance.Notice.IsActive(TimeUtil.GetTimestamp())))
                    {
                        joinAllianceResponseMessage.ErrorReason = AllianceJoinResponseMessage.Reason.NOTICE_EXPIRED;
                        ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                        return;
                    }

                    if ((!viaNotice && alliance.Header.GetAllianceType() != AllianceType.OPEN) || alliance.Header.GetNumberOfMembers() == 0)
                    {
                        joinAllianceResponseMessage.ErrorReason =
                            alliance.Header.GetAllianceType() == AllianceType.CLOSED ? AllianceJoinResponseMessage.Reason.CLOSED : AllianceJoinResponseMessage.Reason.GENERIC;
                        ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                        return;
                    }

                    if (alliance.IsBanned(message.Avatar.GetId()))
                    {
                        joinAllianceResponseMessage.ErrorReason = AllianceJoinResponseMessage.Reason.BANNED;
                        ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                        return;
                    }

                    if (alliance.Header.GetRequiredScore() > message.Avatar.GetScore())
                    {
                        joinAllianceResponseMessage.ErrorReason = AllianceJoinResponseMessage.Reason.SCORE;
                        ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                        return;
                    }

                    if (alliance.Header.GetRequiredDuelScore() > message.Avatar.GetBuilderBaseTrophies())
                    {
                        joinAllianceResponseMessage.ErrorReason = AllianceJoinResponseMessage.Reason.NO_DUEL_SCORE;
                        ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                        return;
                    }

                    if (alliance.Header.GetRequiredTownHallLevel() > message.Avatar.GetTownHallLevel())
                    {
                        // The client has no text for this one, as it checks the level itself before it asks.
                        joinAllianceResponseMessage.ErrorReason = AllianceJoinResponseMessage.Reason.GENERIC;
                        ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
                        return;
                    }
                }
            }
            else
            {
                if (alliance.Header.GetNumberOfMembers() != 0)
                    throw new Exception("StreamMessageManager.joinAllianceRequestMessageReceived: A new alliance must be empty!");
            }

            AllianceMemberEntry memberEntry = AllianceMemberUtil.GetAllianceMemberEntryFromAvatar(message.Avatar);
            memberEntry.SetRole(message.Created ? LogicAvatarAllianceRole.LEADER : LogicAvatarAllianceRole.MEMBER);
            alliance.AddMember(memberEntry);

            if (!message.Created)
                alliance.AddEvent(memberEntry, AllianceEventStreamEntryType.JOINED, memberEntry);
            
            joinAllianceResponseMessage.Success = true;
            joinAllianceResponseMessage.AllianceId = alliance.Id;
            joinAllianceResponseMessage.AllianceName = alliance.Header.GetAllianceName();
            joinAllianceResponseMessage.AllianceBadgeId = alliance.Header.GetAllianceBadgeInfo();
            joinAllianceResponseMessage.AllianceLevel = alliance.Header.GetExpLevel();
            joinAllianceResponseMessage.Created = message.Created;
            joinAllianceResponseMessage.GamesTask = ClanGames.Reservation(alliance.Id, message.Avatar.GetId(), TimeUtil.GetTimestamp());

            AllianceManager.Save(alliance);
            ServerRequestManager.SendResponse(joinAllianceResponseMessage, message);
        }

        private static void OnCreateAvatarStreamRequestMessageReceived(CreateAvatarStreamRequestMessage message)
        {
            bool saved = true;
            if (message.Entry is BuilderBaseBattleReportStreamEntry report)
                saved = StreamManager.TryCreateBuilderBaseReport(message.OwnerId, report);
            else
                StreamManager.Create(message.OwnerId, message.Entry);

            ServerRequestManager.SendResponse(new CreateAvatarStreamResponseMessage
            {
                Success = saved,
                Entry = saved ? message.Entry : null
            }, message);
        }

        private static void OnCreateReplayStreamRequestMessageReceived(CreateReplayStreamRequestMessage message)
        {
            ZLibHelper.CompressInZLibFormat(LogicStringUtil.GetBytes(message.JSON), out byte[] entry);
            bool saved = message.SenderType == ServerCore.WAR
                ? StreamManager.TryCreateWarReplay(entry, message.WarId, message.LiveReplayId, out LogicLong id)
                : StreamManager.TryCreateReplay(entry, out id);
            ServerRequestManager.SendResponse(new CreateReplayStreamResponseMessage
            {
                Success = saved,
                Id = id
            }, message);
        }

        private static void OnLoadReplayStreamRequestMessageReceived(LoadReplayStreamRequestMessage message)
        {
            Core.Database.Document.ReplayStreamEntry entry = StreamManager.GetReplayStream(message.Id);

            if (entry != null)
            {
                ServerRequestManager.SendResponse(new LoadReplayStreamResponseMessage
                {
                    StreamData = entry.GetStreamData(),
                    MajorVersion = entry.GetMajorVersion(),
                    BuildVersion = entry.GetBuildVersion(),
                    ContentVersion = entry.GetContentVersion(),
                    Success = true
                }, message);
            }
            else
            {
                ServerRequestManager.SendResponse(new LoadReplayStreamResponseMessage(), message);
            }
        }

        private static void OnLoadAvatarStreamRequestMessageReceived(LoadAvatarStreamRequestMessage message)
        {
            AvatarStreamEntry entry = StreamManager.GetAvatarStream(message.Id);

            if (entry != null)
            {
                ServerRequestManager.SendResponse(new LoadAvatarStreamResponseMessage
                {
                    Entry = entry,
                    Success = true
                }, message);
            }
            else
            {
                ServerRequestManager.SendResponse(new LoadAvatarStreamResponseMessage(), message);
            }
        }

        private static void OnLoadAvatarStreamOfTypeRequestMessageReceived(LoadAvatarStreamOfTypeRequestMessage message)
        {
            LoadAvatarStreamOfTypeResponseMessage loadAvatarStreamOfTypeResponseMessage = new LoadAvatarStreamOfTypeResponseMessage();
            LogicArrayList<AvatarStreamEntry> streamEntryList = new LogicArrayList<AvatarStreamEntry>(message.StreamIds.Size());

            for (int i = 0; i < message.StreamIds.Size(); i++)
            {
                AvatarStreamEntry entry = StreamManager.GetAvatarStream(message.StreamIds[i]);

                if (entry != null && entry.GetStreamEntryType() == message.Type)
                {
                    if (message.SenderAvatarId != null && !entry.GetSenderAvatarId().Equals(message.SenderAvatarId))
                        continue;

                    streamEntryList.Add(entry);
                }
            }

            loadAvatarStreamOfTypeResponseMessage.Success = true;
            loadAvatarStreamOfTypeResponseMessage.StreamList = streamEntryList;

            ServerRequestManager.SendResponse(loadAvatarStreamOfTypeResponseMessage, message);
        }

        private static void OnRequestAllianceJoinRequestMessageReceived(RequestAllianceJoinRequestMessage message)
        {
            if (AllianceManager.TryGet(message.AllianceId, out Alliance alliance))
            {
                LogicLong avatarId = message.Avatar.GetId();

                if (alliance.Members.ContainsKey(avatarId) || alliance.Header.GetAllianceType() == AllianceType.OPEN)
                {
                    ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                    {
                        ErrorReason = RequestAllianceJoinResponseMessage.Reason.GENERIC
                    }, message);
                    return;
                }

                if (alliance.Header.GetAllianceType() == AllianceType.CLOSED)
                {
                    ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                    {
                        ErrorReason = RequestAllianceJoinResponseMessage.Reason.CLOSED
                    }, message);
                    return;
                }

                if (alliance.IsBanned(avatarId))
                {
                    ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                    {
                        ErrorReason = RequestAllianceJoinResponseMessage.Reason.BANNED
                    }, message);
                    return;
                }

                int pendingRequestCount = 0;

                for (int i = 0; i < alliance.StreamEntryList.Size(); i++)
                {
                    StreamEntry streamEntry = StreamManager.GetAllianceStream(alliance.StreamEntryList[i]);

                    if (streamEntry != null && streamEntry.GetStreamEntryType() == StreamEntryType.JOIN_REQUEST)
                    {
                        JoinRequestAllianceStreamEntry prevJoinRequestStreamEntry = (JoinRequestAllianceStreamEntry) streamEntry;

                        if (prevJoinRequestStreamEntry.GetState() == 1)
                        {
                            pendingRequestCount += 1;

                            if (prevJoinRequestStreamEntry.GetSenderAvatarId().Equals(avatarId))
                            {
                                ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                                {
                                    ErrorReason = RequestAllianceJoinResponseMessage.Reason.ALREADY_SENT
                                }, message);
                                return;
                            }
                        }
                        else if (prevJoinRequestStreamEntry.GetState() == 0 && prevJoinRequestStreamEntry.GetAgeSeconds() < 3600 &&
                                 prevJoinRequestStreamEntry.GetSenderAvatarId().Equals(avatarId))
                        {
                            ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                            {
                                ErrorReason = RequestAllianceJoinResponseMessage.Reason.ALREADY_SENT
                            }, message);
                            return;
                        }
                    }
                }

                if (pendingRequestCount >= 10)
                {
                    ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                    {
                        ErrorReason = RequestAllianceJoinResponseMessage.Reason.TOO_MANY_PENDING_REQUESTS
                    }, message);
                    return;
                }

                if (message.Avatar.GetScore() < alliance.Header.GetRequiredScore())
                {
                    ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                    {
                        ErrorReason = RequestAllianceJoinResponseMessage.Reason.NO_SCORE
                    }, message);
                    return;
                }

                if (message.Avatar.GetBuilderBaseTrophies() < alliance.Header.GetRequiredDuelScore())
                {
                    ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                    {
                        ErrorReason = RequestAllianceJoinResponseMessage.Reason.NO_DUEL_SCORE
                    }, message);
                    return;
                }

                if (message.Avatar.GetTownHallLevel() < alliance.Header.GetRequiredTownHallLevel())
                {
                    ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                    {
                        ErrorReason = RequestAllianceJoinResponseMessage.Reason.NO_TOWN_HALL_LEVEL
                    }, message);
                    return;
                }

                JoinRequestAllianceStreamEntry joinRequestAllianceStreamEntry = new JoinRequestAllianceStreamEntry();
                AllianceStreamEntryUtil.SetSenderInfo(joinRequestAllianceStreamEntry, message.Avatar);

                string requestMessage = message.Message;

                if (requestMessage != null && requestMessage.Length >= 128)
                    requestMessage = requestMessage.Substring(0, 128);

                joinRequestAllianceStreamEntry.SetMessage(requestMessage);

                StreamManager.Create(alliance.Id, joinRequestAllianceStreamEntry);
                
                alliance.AddStreamEntry(joinRequestAllianceStreamEntry);

                AllianceManager.Save(alliance);
                ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                {
                    Success = true
                }, message);
            }
            else
            {
                ServerRequestManager.SendResponse(new RequestAllianceJoinResponseMessage
                {
                    ErrorReason = RequestAllianceJoinResponseMessage.Reason.GENERIC
                }, message);
            }
        }

        public override void OnReceiveSessionMessage(ServerSessionMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.START_SERVER_SESSION:
                    AllianceSessionManager.OnStartServerSessionMessageReceived((StartServerSessionMessage) message);
                    break;
                case ServerMessageType.STOP_SERVER_SESSION:
                    AllianceSessionManager.OnStopServerSessionMessageReceived((StopServerSessionMessage) message);
                    break;
                case ServerMessageType.UPDATE_SOCKET_SERVER_SESSION:
                    StreamMessageManager.OnUpdateSocketServerSessionMessageReceived((UpdateSocketServerSessionMessage) message);
                    break;
                case ServerMessageType.FORWARD_LOGIC_MESSAGE:
                    StreamMessageManager.OnForwardLogicMessageReceived((ForwardLogicMessage) message);
                    break;
                case ServerMessageType.FORWARD_LOGIC_REQUEST_MESSAGE:
                    StreamMessageManager.OnForwardLogicMessageRequestMessageReceived((ForwardLogicRequestMessage)message);
                    break;

                case ServerMessageType.SEND_AVATAR_STREAMS_TO_CLIENT:
                    StreamMessageManager.OnSendAvatarStreamsToClientMessageReceived((SendAvatarStreamsToClientMessage) message);
                    break;
            }
        }

        private static void OnUpdateSocketServerSessionMessageReceived(UpdateSocketServerSessionMessage message)
        {
            if (AllianceSessionManager.TryGet(message.SessionId, out AllianceSession session))
            {
                session.UpdateSocketServerSessionMessageReceived(message);
            }
        }

        private static void OnForwardLogicMessageReceived(ForwardLogicMessage message)
        {
            if (AllianceSessionManager.TryGet(message.SessionId, out AllianceSession session))
            {
                PiranhaMessage logicMessage = LogicMagicMessageFactory.Instance.CreateMessageByType(message.MessageType);

                if (logicMessage == null)
                    throw new Exception("logicMessage should not be NULL!");

                logicMessage.GetByteStream().SetByteArray(message.MessageBytes, message.MessageLength);
                logicMessage.SetMessageVersion(message.MessageVersion);
                logicMessage.Decode();

                if (!logicMessage.IsServerToClientMessage())
                {
                    session.LogicMessageManager.ReceiveMessage(logicMessage);
                }
            }
        }

        private static void OnForwardLogicMessageRequestMessageReceived(ForwardLogicRequestMessage message)
        {
            PiranhaMessage logicMessage = LogicMagicMessageFactory.Instance.CreateMessageByType(message.MessageType);

            if (logicMessage == null)
                throw new Exception("logicMessage should not be NULL!");

            logicMessage.GetByteStream().SetByteArray(message.MessageBytes, message.MessageLength);
            logicMessage.SetMessageVersion(message.MessageVersion);
            logicMessage.Decode();

            if (!logicMessage.IsServerToClientMessage())
            {
                switch (logicMessage.GetMessageType())
                {
                    case AskForAllianceDataMessage.MESSAGE_TYPE:
                        AskForAllianceDataMessage askForAllianceDataMessage = (AskForAllianceDataMessage)logicMessage;
                        LogicLong allianceId = askForAllianceDataMessage.RemoveAllianceId();

                        if (AllianceManager.TryGet(allianceId, out Alliance alliance))
                        {
                            ServerMessageManager.SendMessage(StreamMessageManager.CreateForwardLogicMessage(alliance.GetAllianceDataMessage(message.AccountId), message.SessionId),
                                                             ServerManager.GetProxySocket(message.SessionId));
                        }

                        break;
                }
            }
        }

        private static ForwardLogicMessage CreateForwardLogicMessage(PiranhaMessage piranhaMessage, long sessionId)
        {
            if (piranhaMessage.GetEncodingLength() == 0)
                piranhaMessage.Encode();

            return new ForwardLogicMessage
            {
                SessionId = sessionId,
                MessageType = piranhaMessage.GetMessageType(),
                MessageVersion = (short)piranhaMessage.GetMessageVersion(),
                MessageLength = piranhaMessage.GetEncodingLength(),
                MessageBytes = piranhaMessage.GetMessageBytes()
            };
        }

        private static void OnSendAvatarStreamsToClientMessageReceived(SendAvatarStreamsToClientMessage message)
        {
            AvatarStreamMessage avatarStreamMessage = new AvatarStreamMessage();
            LogicArrayList<LogicLong> ids = message.StreamIds;
            LogicArrayList<AvatarStreamEntry> avatarStreamList = new LogicArrayList<AvatarStreamEntry>(ids.Size());

            for (int i = 0; i < ids.Size(); i++)
            {
                AvatarStreamEntry avatarStreamEntry = StreamManager.GetAvatarStream(ids[i]);

                if (avatarStreamEntry != null)
                    avatarStreamList.Add(avatarStreamEntry);
            }

            avatarStreamMessage.SetStreamEntries(avatarStreamList);
            avatarStreamMessage.Encode();

            ServerMessageManager.SendMessage(StreamMessageManager.CreateForwardLogicMessage(avatarStreamMessage, message.SessionId), ServerManager.GetProxySocket(message.SessionId));

            for (int i = 0; i < avatarStreamList.Size(); i++)
            {
                AvatarStreamEntry avatarStreamEntry = avatarStreamList[i];

                if (avatarStreamEntry.IsNew())
                {
                    avatarStreamEntry.SetIsNew(false);
                    StreamManager.Save(avatarStreamEntry);
                }
            }
        }
        
        public override void OnReceiveCoreMessage(ServerCoreMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.SERVER_PERFORMANCE:
                    ServerMessageManager.SendMessage(new ServerPerformanceDataMessage
                    {
                        SessionCount = AllianceSessionManager.Count
                    }, message.Sender);
                    break;
            }
        }
    }
}