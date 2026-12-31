namespace Supercell.Magic.Servers.Stream.Session.Message
{
    using System;
    using System.Runtime.CompilerServices;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Avatar.Attack;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Stream.Logic;
    using Supercell.Magic.Servers.Stream.Session;
    using Supercell.Magic.Servers.Stream.Util;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class LogicMessageManager
    {
        private readonly AllianceSession m_session;
        private readonly FriendlyChallenges m_challenges;
        private DateTime m_previousEmoteTime;

        public LogicMessageManager(AllianceSession session)
        {
            this.m_session = session;
            this.m_challenges = new FriendlyChallenges(session);
        }

        public void ReceiveMessage(PiranhaMessage message)
        {
            switch (message.GetMessageType())
            {
                case SaveAllianceNoticeMessage.MESSAGE_TYPE:
                    ClanNotices.Save(this.m_session, (SaveAllianceNoticeMessage)message);
                    break;
                case UnpublishAllianceNoticeMessage.MESSAGE_TYPE:
                    ClanNotices.Unpublish(this.m_session);
                    break;
                case AskForAllianceGamesDataMessage.MESSAGE_TYPE:
                case AskForAllianceGamesScoreMessage.MESSAGE_TYPE:
                case AskForAllianceGamesResultsMessage.MESSAGE_TYPE:
                    ClanGames.Request(this.m_session, message);
                    break;
                case SaveCapitalArmyMessage.MESSAGE_TYPE:
                case PrioritizeAllianceCapitalUpgradeMessage.MESSAGE_TYPE:
                case CapitalRaidSignupMessage.MESSAGE_TYPE:
                case CapitalRaidAttackDistrictMessage.MESSAGE_TYPE:
                case CapitalRaidVisitMessage.MESSAGE_TYPE:
                case AllianceDistrictBattleReplayMessage.MESSAGE_TYPE:
                case StartAllianceDistrictChallengeMessage.MESSAGE_TYPE:
                    if (this.m_session.Alliance != null && this.m_session.Alliance.Members.ContainsKey(this.m_session.AccountId))
                        Core.Capital.CapitalRouting.Forward(this.m_session, message);
                    break;
                case LeaveAllianceMessage.MESSAGE_TYPE:
                    this.OnLeaveAllianceMessageReceived((LeaveAllianceMessage) message);
                    break;
                case GetAllianceEventProgressMessage.MESSAGE_TYPE:
                    if (this.m_session.Alliance is { } clan && clan.Members.ContainsKey(this.m_session.AccountId))
                    {
                        var progress = new AllianceEventProgressUpdateMessage();
                        progress.SetProgress(clan.EventProgress());
                        this.m_session.SendPiranhaMessage(progress, 1);
                    }
                    break;
                case CancelCardCollectionTradeOfferMessage.MESSAGE_TYPE:
                    AllianceTrades.Cancel(this.m_session.Alliance, this.m_session.AccountId,
                        ((CancelCardCollectionTradeOfferMessage)message).GetTradeId(), true);
                    break;
                case CancelCraftingTradeOfferMessage.MESSAGE_TYPE:
                    AllianceTrades.Cancel(this.m_session.Alliance, this.m_session.AccountId,
                        ((CancelCraftingTradeOfferMessage)message).GetTradeId(), false);
                    break;
                case SendAllianceChatEmoteMessage.MESSAGE_TYPE:
                    this.SendEmote(((SendAllianceChatEmoteMessage)message).GetEmoteId());
                    break;
                case PinAllianceStreamEntryMessage.MESSAGE_TYPE:
                    this.Pin(((PinAllianceStreamEntryMessage)message).GetStreamEntryId(), true);
                    break;
                case UnpinAllianceStreamEntryMessage.MESSAGE_TYPE:
                    this.Pin(((UnpinAllianceStreamEntryMessage)message).GetStreamEntryId(), false);
                    break;
                case ChatToAllianceStreamMessage.MESSAGE_TYPE:
                    this.OnChatToAllianceStreamMessageReceived((ChatToAllianceStreamMessage) message);
                    break;
                case ReactToAllianceStreamEntryMessage.MESSAGE_TYPE:
                    ChatReactions.Set(this.m_session, (ReactToAllianceStreamEntryMessage) message);
                    break;
                case RemoveReactionToAllianceStreamEntryMessage.MESSAGE_TYPE:
                    ChatReactions.Remove(this.m_session, (RemoveReactionToAllianceStreamEntryMessage) message);
                    break;
                case ChangeAllianceSettingsMessage.MESSAGE_TYPE:
                    this.OnChangeAllianceSettingsMessageReceived((ChangeAllianceSettingsMessage) message);
                    break;
                case ChangeAllianceMemberRoleMessage.MESSAGE_TYPE:
                    this.OnChangeAllianceMemberRoleMessageReceived((ChangeAllianceMemberRoleMessage) message);
                    break;
                case DonateAllianceUnitMessage.MESSAGE_TYPE:
                    this.OnDonateAllianceUnitMessageReceived((DonateAllianceUnitMessage) message);
                    break;
                case RemoveAllianceDonateStreamEntryMessage.MESSAGE_TYPE:
                    this.OnRemoveAllianceDonateStreamEntryMessageReceived((RemoveAllianceDonateStreamEntryMessage) message);
                    break;
                case CancelChallengeMessage.MESSAGE_TYPE:
                    this.OnCancelChallengeMessageReceived((CancelChallengeMessage) message);
                    break;
                case StartFriendlyScoutMessage.MESSAGE_TYPE:
                    this.m_challenges.Scout((StartFriendlyScoutMessage)message);
                    break;
                case AcceptChallengeMessage.MESSAGE_TYPE:
                    this.m_challenges.Accept((AcceptChallengeMessage)message);
                    break;
                case BuilderBaseBattleStartSpectateMessage.MESSAGE_TYPE:
                    this.m_challenges.Watch((BuilderBaseBattleStartSpectateMessage)message);
                    break;
                case StartFriendlyChallengeAttackByCodeMessage.MESSAGE_TYPE:
                    var byCode = (StartFriendlyChallengeAttackByCodeMessage)message;
                    this.m_challenges.AcceptCode(byCode.GetAllianceId(), byCode.GetStreamEntryId());
                    break;
                case UseChallengeCodeMessage.MESSAGE_TYPE:
                    this.m_challenges.Accept((UseChallengeCodeMessage)message);
                    break;
                case StartFriendlySpectateMessage.MESSAGE_TYPE:
                    this.m_challenges.Watch((StartFriendlySpectateMessage)message);
                    break;
                case StartFriendlyChallengeSpectateMessage.MESSAGE_TYPE:
                    this.m_challenges.Watch((StartFriendlyChallengeSpectateMessage)message);
                    break;
                case AllianceStartMemberLiveSpectateMessage.MESSAGE_TYPE:
                    this.m_challenges.Watch((AllianceStartMemberLiveSpectateMessage)message);
                    break;
                case RespondToAllianceJoinRequestMessage.MESSAGE_TYPE:
                    this.OnRespondToAllianceJoinRequestMessageReceived((RespondToAllianceJoinRequestMessage) message);
                    break;
                case SendAllianceInvitationMessage.MESSAGE_TYPE:
                    this.OnSendAllianceInvitationMessageReceived((SendAllianceInvitationMessage) message);
                    break;
                default:
                    PiranhaMessage reply = WarChatBridge.Handle(this.m_session.Alliance, this.m_session.AccountId, message);
                    if (reply != null)
                        this.m_session.SendPiranhaMessage(reply, 1);
                    break;
            }
        }

        private void OnLeaveAllianceMessageReceived(LeaveAllianceMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                Alliance alliance = this.m_session.Alliance;
                AllianceMemberEntry memberEntry = alliance.Members[this.m_session.AccountId];

                alliance.RemoveMember(memberEntry, AllianceEventStreamEntryType.LEFT, memberEntry);
                AllianceManager.Save(alliance);
            }
        }

        private void SendEmote(int id)
        {
            var clan = this.m_session.Alliance;
            if (clan == null || !clan.Members.TryGetValue(this.m_session.AccountId, out var member) ||
                DateTime.UtcNow - this.m_previousEmoteTime < TimeSpan.FromSeconds(4) || // The client waits 5, the network can shorten it.
                LogicDataTables.GetDataById(id) is not LogicEmoteData emote || emote.GetDisabled() ||
                (!emote.GetDefaultSet() && !this.m_session.LogicClientAvatar.HasEmote(emote)))
                return;

            this.m_previousEmoteTime = DateTime.UtcNow;
            var entry = new ChatEmoteStreamEntry();
            AllianceStreamEntryUtil.SetSenderInfo(entry, member);
            entry.SetEmoteId(id);
            StreamManager.Create(clan.Id, entry);
            clan.AddStreamEntry(entry);
            AllianceManager.Save(clan);
        }

        private void Pin(LogicLong id, bool pinned)
        {
            var clan = this.m_session.Alliance;
            if (clan == null || id == null || !clan.Members.TryGetValue(this.m_session.AccountId, out var member) ||
                member.GetRole() is not (LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER) ||
                clan.StreamEntryList.IndexOf(id) == -1)
                return;

            var entry = StreamManager.GetAllianceStream(id);
            if (entry == null || entry.IsRemoved() || (pinned && !clan.CanPinStreamEntry()))
                return;
            if (!pinned && entry.GetPinState() == Alliance.PIN_STATE_PINNED_ONLY)
            {
                clan.RemoveStreamEntry(id);
                AllianceManager.Save(clan);
                return;
            }
            int state = pinned ? Alliance.PIN_STATE_PINNED : 0;
            if (entry.GetPinState() == state)
                return;
            entry.SetPinState(state);
            StreamManager.Save(entry);
            clan.UpdateStreamEntry(entry);
        }

        public void OnChatToAllianceStreamMessageReceived(ChatToAllianceStreamMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                string chatMessage = message.RemoveMessage();

                if (string.IsNullOrEmpty(chatMessage))
                    return;
                if (chatMessage.Length > 128)
                    chatMessage = chatMessage.Substring(0, 128);

                AllianceMemberEntry memberEntry = this.m_session.Alliance.Members[this.m_session.AccountId];
                ChatStreamEntry chatStreamEntry = new ChatStreamEntry();
                AllianceStreamEntryUtil.SetSenderInfo(chatStreamEntry, memberEntry);

                chatStreamEntry.SetMessage(WordCensorUtil.FilterMessage(chatMessage));
                chatStreamEntry.SetChatTags(message.RemoveChatTags());

                bool isLeader = memberEntry.GetRole() == LogicAvatarAllianceRole.LEADER || memberEntry.GetRole() == LogicAvatarAllianceRole.CO_LEADER;

                if (message.IsPinned() && isLeader && this.m_session.Alliance.CanPinStreamEntry())
                    chatStreamEntry.SetPinState(Alliance.PIN_STATE_PINNED);

                StreamManager.Create(this.m_session.Alliance.Id, chatStreamEntry);
                this.m_session.Alliance.AddStreamEntry(chatStreamEntry);
                AllianceManager.Save(this.m_session.Alliance);
            }
        }

        private void OnChangeAllianceSettingsMessageReceived(ChangeAllianceSettingsMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                AllianceMemberEntry memberEntry = this.m_session.Alliance.Members[this.m_session.AccountId];

                if (memberEntry.GetRole() != LogicAvatarAllianceRole.LEADER && memberEntry.GetRole() != LogicAvatarAllianceRole.CO_LEADER)
                    return;

                this.m_session.Alliance.SetAllianceSettings(message.GetAllianceDescription(), (AllianceType) message.GetAllianceType(), message.GetAllianceBadgeData(), message.GetRequiredScore(),
                                                            message.GetRequiredDuelScore(), message.GetRequiredTownHallLevel(), message.GetWarFrequency(), message.GetRegion(), message.GetChatLocale(),
                                                            message.GetPublishWarLog(), message.GetAllowArrangedWarRequests(), message.GetFamilyFriendly(), message.GetTagList());

                this.m_session.Alliance.AddEvent(memberEntry, AllianceEventStreamEntryType.CHANGED_SETTINGS, memberEntry);
                AllianceManager.Save(this.m_session.Alliance);
            }
        }

        private void OnChangeAllianceMemberRoleMessageReceived(ChangeAllianceMemberRoleMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                LogicLong memberId = message.RemoveMemberAvatarId();

                if (!this.m_session.Alliance.Members.TryGetValue(memberId, out AllianceMemberEntry memberEntry))
                    return;

                AllianceMemberEntry eventMemberEntry = this.m_session.Alliance.Members[this.m_session.AccountId];

                if (message.GetNewRole() == LogicAvatarAllianceRole.MEMBER ||
                    message.GetNewRole() == LogicAvatarAllianceRole.LEADER ||
                    message.GetNewRole() == LogicAvatarAllianceRole.ELDER ||
                    message.GetNewRole() == LogicAvatarAllianceRole.CO_LEADER)
                {
                    if (memberEntry.HasLowerRoleThan(eventMemberEntry.GetRole()) &&
                        !eventMemberEntry.HasLowerRoleThan(message.GetNewRole()))
                    {
                        if (message.GetNewRole() == LogicAvatarAllianceRole.LEADER)
                            this.m_session.Alliance.ChangeMemberRole(eventMemberEntry, LogicAvatarAllianceRole.CO_LEADER, eventMemberEntry);
                        this.m_session.Alliance.ChangeMemberRole(memberEntry, message.GetNewRole(), eventMemberEntry);

                        AllianceManager.Save(this.m_session.Alliance);
                    }
                }
            }
        }

        private void OnDonateAllianceUnitMessageReceived(DonateAllianceUnitMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                Alliance alliance = this.m_session.Alliance;
                LogicCombatItemData unitData = message.GetAllianceUnitCharacterData();

                if (unitData.GetVillageType() == 0 && unitData.CanBeDonated())
                {
                    if (message.GetQuickDonate() && (!LogicDataTables.GetGlobals().EnableQuickDonate() || this.m_session.LogicClientAvatar.GetDiamonds() <= 0))
                        return;

                    if (alliance.StreamEntryList.IndexOf(message.GetStreamId()) != -1)
                    {
                        StreamEntry streamEntry = StreamManager.GetAllianceStream(message.GetStreamId());

                        if (streamEntry.GetStreamEntryType() == StreamEntryType.DONATE)
                        {
                            DonateStreamEntry donateStreamEntry = (DonateStreamEntry) streamEntry;

                            if (donateStreamEntry.CanAddDonation(this.m_session.AccountId, unitData, alliance.Header.GetExpLevel(),
                                                                 this.m_session.LogicClientAvatar.GetUnitUpgradeLevel(unitData)))
                            {
                                donateStreamEntry.AddDonation(this.m_session.AccountId, unitData, this.m_session.LogicClientAvatar.GetUnitUpgradeLevel(unitData));
                                donateStreamEntry.SetDonationPendingRequestCount(donateStreamEntry.GetDonationPendingRequestCount() + 1);

                                StreamManager.Save(donateStreamEntry);

                                alliance.UpdateStreamEntry(donateStreamEntry);

                                LogicDonateAllianceUnitCommand logicDonateAllianceUnitCommand = new LogicDonateAllianceUnitCommand();
                                logicDonateAllianceUnitCommand.SetData(unitData, streamEntry.GetId(), message.GetQuickDonate());
                                ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
                                {
                                    AccountId = this.m_session.AccountId,
                                    ServerCommand = logicDonateAllianceUnitCommand
                                }, 9);
                            }
                        }
                    }
                }
            }
        }

        [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "m_streamEntryId")]
        private static extern ref LogicLong EntryId(RemoveAllianceDonateStreamEntryMessage message);

        private void OnRemoveAllianceDonateStreamEntryMessageReceived(RemoveAllianceDonateStreamEntryMessage message)
        {
            Alliance alliance = this.m_session.Alliance;
            LogicLong id = EntryId(message);

            if (id == null || alliance == null || alliance.StreamEntryList.IndexOf(id) == -1)
                return;

            if (StreamManager.GetAllianceStream(id) is DonateStreamEntry request && request.GetSenderAvatarId().Equals(this.m_session.AccountId))
            {
                alliance.RemoveStreamEntry(id);
                AllianceManager.Save(alliance);
            }
        }

        private void OnCancelChallengeMessageReceived(CancelChallengeMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                Alliance alliance = this.m_session.Alliance;
                AllianceMemberEntry memberEntry = alliance.Members[this.m_session.AccountId];

                for (int i = 0; i < alliance.StreamEntryList.Size(); i++)
                {
                    StreamEntry streamEntry = StreamManager.GetAllianceStream(alliance.StreamEntryList[i]);

                    if (streamEntry is ChallengeStreamEntry or BuilderBaseChallengeStreamEntry && streamEntry.GetSenderAvatarId().Equals(memberEntry.GetAvatarId()) &&
                        (message.GetChallengeId() == null || message.GetChallengeId().Equals(streamEntry.GetId())))
                    {
                        if (ChallengeReservations.IsClosed(streamEntry))
                            return;

                        alliance.RemoveStreamEntry(streamEntry.GetId());
                        AllianceManager.Save(alliance);
                        return;
                    }
                }
            }
        }

        private void OnRespondToAllianceJoinRequestMessageReceived(RespondToAllianceJoinRequestMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                Alliance alliance = this.m_session.Alliance;
                AllianceMemberEntry memberEntry = alliance.Members[this.m_session.AccountId];

                if (memberEntry.GetRole() == LogicAvatarAllianceRole.MEMBER)
                {
                    this.SendInvitationFailed(AllianceInvitationFailure.NO_RIGHTS);
                    return;
                }

                LogicLong streamId = message.GetStreamId();

                if (alliance.StreamEntryList.IndexOf(streamId) != -1)
                {
                    StreamEntry streamEntry = StreamManager.GetAllianceStream(message.GetStreamId());

                    if (streamEntry.GetStreamEntryType() == StreamEntryType.JOIN_REQUEST)
                    {
                        JoinRequestAllianceStreamEntry joinRequestAllianceStreamEntry = (JoinRequestAllianceStreamEntry) streamEntry;

                        if (joinRequestAllianceStreamEntry.GetState() == 1)
                        {
                            if (message.IsAccepted())
                            {
                                ServerRequestManager.Create(new GameJoinAllianceRequestMessage
                                {
                                    AccountId = joinRequestAllianceStreamEntry.GetSenderAvatarId(),
                                    AllianceId = alliance.Id,
                                    Invited = true
                                }, ServerManager.GetDocumentSocket(9, joinRequestAllianceStreamEntry.GetSenderAvatarId())).OnComplete = args =>
                                {
                                    if (this.m_session.IsDestructed())
                                        return;

                                    if (args.ErrorCode == ServerRequestError.Success)
                                    {
                                        if (args.ResponseMessage.Success)
                                        {
                                            joinRequestAllianceStreamEntry.SetState(2);
                                            joinRequestAllianceStreamEntry.SetResponderName(memberEntry.GetName());
                                            alliance.UpdateStreamEntry(joinRequestAllianceStreamEntry);

                                            StreamManager.Save(joinRequestAllianceStreamEntry);
                                        }
                                        else
                                        {
                                            GameJoinAllianceResponseMessage gameJoinAllianceResponseMessage = (GameJoinAllianceResponseMessage)args.ResponseMessage;
                                            AllianceInvitationFailure failure = AllianceInvitationFailure.GENERIC;

                                            switch (gameJoinAllianceResponseMessage.ErrorReason)
                                            {
                                                case GameJoinAllianceResponseMessage.Reason.NO_CASTLE:
                                                    failure = AllianceInvitationFailure.NO_CASTLE;

                                                    if (joinRequestAllianceStreamEntry.GetState() == 1)
                                                    {
                                                        alliance.RemoveStreamEntry(joinRequestAllianceStreamEntry.GetId());
                                                        AllianceManager.Save(alliance);
                                                    }

                                                    break;
                                                case GameJoinAllianceResponseMessage.Reason.ALREADY_IN_ALLIANCE:
                                                    failure = AllianceInvitationFailure.ALREADY_IN_ALLIANCE;

                                                    if (joinRequestAllianceStreamEntry.GetState() == 1)
                                                    {
                                                        alliance.RemoveStreamEntry(joinRequestAllianceStreamEntry.GetId());
                                                        AllianceManager.Save(alliance);
                                                    }

                                                    break;
                                            }

                                            this.SendInvitationFailed(failure);
                                        }
                                    }
                                    else
                                    {
                                        this.SendInvitationFailed(AllianceInvitationFailure.GENERIC);
                                    }
                                };
                            }
                            else
                            {
                                joinRequestAllianceStreamEntry.SetState(0);
                                joinRequestAllianceStreamEntry.SetResponderName(memberEntry.GetName());
                                alliance.UpdateStreamEntry(joinRequestAllianceStreamEntry);

                                StreamManager.Save(joinRequestAllianceStreamEntry);

                                JoinAllianceResponseAvatarStreamEntry joinAllianceResponseAvatarStreamEntry = new JoinAllianceResponseAvatarStreamEntry();

                                joinAllianceResponseAvatarStreamEntry.SetSenderAvatarId(memberEntry.GetAvatarId());
                                joinAllianceResponseAvatarStreamEntry.SetSenderHomeId(memberEntry.GetHomeId());
                                joinAllianceResponseAvatarStreamEntry.SetSenderName(memberEntry.GetName());
                                joinAllianceResponseAvatarStreamEntry.SetSenderLevel(memberEntry.GetExpLevel());
                                joinAllianceResponseAvatarStreamEntry.SetSenderLeagueType(memberEntry.GetLeagueType());

                                joinAllianceResponseAvatarStreamEntry.SetAllianceId(alliance.Id);
                                joinAllianceResponseAvatarStreamEntry.SetAllianceName(alliance.Header.GetAllianceName());
                                joinAllianceResponseAvatarStreamEntry.SetAllianceBadgeData(alliance.Header.GetAllianceBadgeInfo());
                               
                                ServerMessageManager.SendMessage(new CreateAvatarStreamMessage
                                {
                                    AccountId = joinRequestAllianceStreamEntry.GetSenderAvatarId(),
                                    Entry = joinAllianceResponseAvatarStreamEntry
                                }, 9);
                            }
                        }
                    }
                }
            }
        }

        private void OnSendAllianceInvitationMessageReceived(SendAllianceInvitationMessage message)
        {
            if (this.m_session.Alliance != null)
            {
                Alliance alliance = this.m_session.Alliance;
                AllianceMemberEntry memberEntry = alliance.Members[this.m_session.AccountId];

                if (memberEntry.GetRole() == LogicAvatarAllianceRole.MEMBER)
                {
                    this.SendInvitationFailed(AllianceInvitationFailure.NO_RIGHTS);
                    return;
                }

                AllianceInvitationAvatarStreamEntry allianceInvitationAvatarStreamEntry = new AllianceInvitationAvatarStreamEntry();

                allianceInvitationAvatarStreamEntry.SetSenderAvatarId(memberEntry.GetAvatarId());
                allianceInvitationAvatarStreamEntry.SetSenderHomeId(memberEntry.GetHomeId());
                allianceInvitationAvatarStreamEntry.SetSenderName(memberEntry.GetName());
                allianceInvitationAvatarStreamEntry.SetSenderLevel(memberEntry.GetExpLevel());
                allianceInvitationAvatarStreamEntry.SetSenderLeagueType(memberEntry.GetLeagueType());

                allianceInvitationAvatarStreamEntry.SetAllianceId(alliance.Id);
                allianceInvitationAvatarStreamEntry.SetAllianceName(alliance.Header.GetAllianceName());
                allianceInvitationAvatarStreamEntry.SetAllianceBadgeData(alliance.Header.GetAllianceBadgeInfo());
                allianceInvitationAvatarStreamEntry.SetAllianceExpLevel(alliance.Header.GetExpLevel());

                allianceInvitationAvatarStreamEntry.SetFriendRequest(true);

                ServerRequestManager.Create(new GameCreateAllianceInvitationRequestMessage
                {
                    AccountId = message.GetAvatarId(),
                    Entry = allianceInvitationAvatarStreamEntry
                }, ServerManager.GetDocumentSocket(9, message.GetAvatarId())).OnComplete = args =>
                {
                    if (this.m_session.IsDestructed())
                        return;

                    if (args.ErrorCode == ServerRequestError.Success)
                    {
                        GameCreateAllianceInvitationResponseMessage responseMessage = (GameCreateAllianceInvitationResponseMessage) args.ResponseMessage;

                        if (responseMessage.Success)
                        {
                            this.m_session.SendPiranhaMessage(new AllianceInvitationSentOkMessage(), 1);
                        }
                        else
                        {
                            AllianceInvitationFailure failure = AllianceInvitationFailure.GENERIC;

                            switch (responseMessage.ErrorReason)
                            {
                                case GameCreateAllianceInvitationResponseMessage.Reason.NO_CASTLE:
                                    failure = AllianceInvitationFailure.NO_CASTLE;
                                    break;
                                case GameCreateAllianceInvitationResponseMessage.Reason.ALREADY_IN_ALLIANCE:
                                    failure = AllianceInvitationFailure.ALREADY_IN_ALLIANCE;
                                    break;
                                case GameCreateAllianceInvitationResponseMessage.Reason.ALREADY_HAS_AN_INVITE:
                                    failure = AllianceInvitationFailure.ALREADY_HAS_AN_INVITE;
                                    break;
                                case GameCreateAllianceInvitationResponseMessage.Reason.HAS_TOO_MANY_INVITES:
                                    failure = AllianceInvitationFailure.HAS_TOO_MANY_INVITES;
                                    break;
                            }

                            this.SendInvitationFailed(failure);
                        }
                    }
                    else
                    {
                        this.SendInvitationFailed(AllianceInvitationFailure.GENERIC);
                    }
                };
            }
        }

        private void SendInvitationFailed(AllianceInvitationFailure failure)
        {
            AllianceInvitationSendFailedMessage allianceInvitationSendFailedMessage = new AllianceInvitationSendFailedMessage();
            allianceInvitationSendFailedMessage.SetReason((AllianceInvitationSendFailedMessage.Reason) failure);
            this.m_session.SendPiranhaMessage(allianceInvitationSendFailedMessage, 1);
        }
    }
}