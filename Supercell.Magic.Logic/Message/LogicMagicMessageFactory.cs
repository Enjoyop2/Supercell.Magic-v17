namespace Supercell.Magic.Logic.Message
{
    using Supercell.Magic.Logic.Message.Account;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Message.Avatar;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Logic.Message.Facebook;
    using Supercell.Magic.Logic.Message.Friend;
    using Supercell.Magic.Logic.Message.Google;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Logic.Message.League;
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Message.Account;
    using Supercell.Magic.Titan.Message.Security;

    public class LogicMagicMessageFactory : LogicMessageFactory
    {
        public static readonly LogicMessageFactory Instance;

        static LogicMagicMessageFactory()
        {
            LogicMagicMessageFactory.Instance = new LogicMagicMessageFactory();
        }

        public override PiranhaMessage CreateMessageByType(int type)
        {
            PiranhaMessage message = null;

            if (type < 20000)
            {
                switch (type)
                {
                    case MidasBillingRequestMessage.MESSAGE_TYPE:
                        return new MidasBillingRequestMessage();

                    case TencentBillingRequestMessage.MESSAGE_TYPE:
                        return new TencentBillingRequestMessage();

                    case KunlunBillingRequestMessage.MESSAGE_TYPE:
                        return new KunlunBillingRequestMessage();

                    case CafeBazaarBillingRequestMessage.MESSAGE_TYPE:
                        return new CafeBazaarBillingRequestMessage();

                    case AmazonBillingRequestMessage.MESSAGE_TYPE:
                        return new AmazonBillingRequestMessage();

                    case SCIDBillingRequestMessage.MESSAGE_TYPE:
                        return new SCIDBillingRequestMessage();

                    case GoogleBillingRequestMessage.MESSAGE_TYPE:
                        return new GoogleBillingRequestMessage();

                    case BillingCancelledByClientMessage.MESSAGE_TYPE:
                        return new BillingCancelledByClientMessage();

                    case AskForPlayingTencentFriendsMessage.MESSAGE_TYPE:
                        return new AskForPlayingTencentFriendsMessage();

                    case AskForPlayingGamecenterFriendsMessage.MESSAGE_TYPE:
                        return new AskForPlayingGamecenterFriendsMessage();

                    case AskForPlayingFacebookFriendsMessage.MESSAGE_TYPE:
                        return new AskForPlayingFacebookFriendsMessage();

                    case AskForPlayingSupercellFriendsMessage.MESSAGE_TYPE:
                        return new AskForPlayingSupercellFriendsMessage();

                    case SendAllianceInvitationToFriendMessage.MESSAGE_TYPE:
                        return new SendAllianceInvitationToFriendMessage();

                    case AskForAllianceGamesDataMessage.MESSAGE_TYPE:
                        return new AskForAllianceGamesDataMessage();

                    case AskForWarLeagueRankingListMessage.MESSAGE_TYPE:
                        return new AskForWarLeagueRankingListMessage();

                    case WarLeagueSelectActiveWarMessage.MESSAGE_TYPE:
                        return new WarLeagueSelectActiveWarMessage();

                    case AskForAllianceGamesScoreMessage.MESSAGE_TYPE:
                        return new AskForAllianceGamesScoreMessage();

                    case AskForAllianceGamesResultsMessage.MESSAGE_TYPE:
                        return new AskForAllianceGamesResultsMessage();

                    case CapitalRaidAskSeasonResultsMessage.MESSAGE_TYPE:
                        return new CapitalRaidAskSeasonResultsMessage();

                    case SaveCapitalArmyMessage.MESSAGE_TYPE:
                        return new SaveCapitalArmyMessage();

                    case ResetAllianceDistrictDebugMessage.MESSAGE_TYPE:
                        return new ResetAllianceDistrictDebugMessage();

                    case CapitalRaidAskHistoryMessage.MESSAGE_TYPE:
                        return new CapitalRaidAskHistoryMessage();

                    case CapitalRaidSignupMessage.MESSAGE_TYPE:
                        return new CapitalRaidSignupMessage();

                    case GoOwnAllianceDistrictMessage.MESSAGE_TYPE:
                        return new GoOwnAllianceDistrictMessage();

                    case AskForAllianceCapitalRankingListMessage.MESSAGE_TYPE:
                        return new AskForAllianceCapitalRankingListMessage();

                    case CapitalRaidAttackDistrictMessage.MESSAGE_TYPE:
                        return new CapitalRaidAttackDistrictMessage();

                    case PrioritizeAllianceCapitalUpgradeMessage.MESSAGE_TYPE:
                        return new PrioritizeAllianceCapitalUpgradeMessage();

                    case ChangeAllianceCapitalScoreDebugMessage.MESSAGE_TYPE:
                        return new ChangeAllianceCapitalScoreDebugMessage();

                    case EditModeEndClientTurnMessage.MESSAGE_TYPE:
                        return new EditModeEndClientTurnMessage();

                    case StartAllianceDistrictChallengeMessage.MESSAGE_TYPE:
                        return new StartAllianceDistrictChallengeMessage();

                    case ProgressCapitalTutorialMessage.MESSAGE_TYPE:
                        return new ProgressCapitalTutorialMessage();

                    case CapitalRaidVisitMessage.MESSAGE_TYPE:
                        return new CapitalRaidVisitMessage();

                    case CapitalRaidSeenMessage.MESSAGE_TYPE:
                        return new CapitalRaidSeenMessage();

                    case CapitalRaidScoutDistrictMessage.MESSAGE_TYPE:
                        return new CapitalRaidScoutDistrictMessage();

                    case CapitalRaidEndRaidDebugMessage.MESSAGE_TYPE:
                        return new CapitalRaidEndRaidDebugMessage();

                    case AllianceDistrictBattleReplayMessage.MESSAGE_TYPE:
                        return new AllianceDistrictBattleReplayMessage();

                    case CapitalRaidRequestLiveReplayMessage.MESSAGE_TYPE:
                        return new CapitalRaidRequestLiveReplayMessage();

                    case CapitalRaidStopLiveReplayMessage.MESSAGE_TYPE:
                        return new CapitalRaidStopLiveReplayMessage();

                    case VisitAllianceDistrictMessage.MESSAGE_TYPE:
                        return new VisitAllianceDistrictMessage();

                    case DonateToAllianceCapitalUpgradeMessage.MESSAGE_TYPE:
                        return new DonateToAllianceCapitalUpgradeMessage();

                    case HomeUpdateCapitalHousePartsMessage.MESSAGE_TYPE:
                        return new HomeUpdateCapitalHousePartsMessage();

                    case UpgradeAllianceDistrictDebugMessage.MESSAGE_TYPE:
                        return new UpgradeAllianceDistrictDebugMessage();

                    case ClientHelloMessage.MESSAGE_TYPE:
                    {
                        message = new ClientHelloMessage();
                        break;
                    }

                    case LoginMessage.MESSAGE_TYPE:
                    {
                        message = new LoginMessage();
                        break;
                    }

                    case KeepAliveMessage.MESSAGE_TYPE:
                    {
                        message = new KeepAliveMessage();
                        break;
                    }

                    case GoHomeMessage.MESSAGE_TYPE:
                    {
                        message = new GoHomeMessage();
                        break;
                    }

                    case AskForAllianceDataMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAllianceDataMessage();
                        break;
                    }

                    case ChangeAllianceSettingsMessage.MESSAGE_TYPE:
                    {
                        message = new ChangeAllianceSettingsMessage();
                        break;
                    }

                    case AskForLastAvatarDuelTournamentResultsMessage.MESSAGE_TYPE:
                    {
                        message = new AskForLastAvatarDuelTournamentResultsMessage();
                        break;
                    }

                    case AskForAllianceBookmarksFullDataMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAllianceBookmarksFullDataMessage();
                        break;
                    }

                    case AllianceWarAttackAvatarMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarAttackAvatarMessage();
                        break;
                    }

                    case WarSignupViaAllianceStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new WarSignupViaAllianceStreamEntryMessage();
                        break;
                    }

                    case SendAllianceInvitationMessage.MESSAGE_TYPE:
                    {
                        message = new SendAllianceInvitationMessage();
                        break;
                    }

                    case AskForAvatarProfileMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAvatarProfileMessage();
                        break;
                    }

                    case AskForAllianceDataForFriendlyWarMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAllianceDataForFriendlyWarMessage();
                        break;
                    }

                    case BuilderBaseBattleMatchmakeMessage.MESSAGE_TYPE:
                    {
                        message = new BuilderBaseBattleMatchmakeMessage();
                        break;
                    }

                    case BuilderBaseBattleStartSpectateMessage.MESSAGE_TYPE:
                    {
                        message = new BuilderBaseBattleStartSpectateMessage();
                        break;
                    }

                    case BattleEndClientTurnMessage.MESSAGE_TYPE:
                    {
                        message = new BattleEndClientTurnMessage();
                        break;
                    }

                    case ReportUserMessage.MESSAGE_TYPE:
                    {
                        message = new ReportUserMessage();
                        break;
                    }

                    case AskForLastAvatarTournamentResultsMessage.MESSAGE_TYPE:
                    {
                        message = new AskForLastAvatarTournamentResultsMessage();
                        break;
                    }

                    case BindGoogleServiceAccountMessage.MESSAGE_TYPE:
                    {
                        message = new BindGoogleServiceAccountMessage();
                        break;
                    }

                    case DeclineArrangedWarMessage.MESSAGE_TYPE:
                    {
                        message = new DeclineArrangedWarMessage();
                        break;
                    }

                    case RequestAllianceNoticesMessage.MESSAGE_TYPE:
                    {
                        message = new RequestAllianceNoticesMessage();
                        break;
                    }

                    case UnpublishAllianceNoticeMessage.MESSAGE_TYPE:
                    {
                        message = new UnpublishAllianceNoticeMessage();
                        break;
                    }

                    case SaveAllianceNoticeMessage.MESSAGE_TYPE:
                    {
                        message = new SaveAllianceNoticeMessage();
                        break;
                    }

                    case ReportAllianceNoticeMessage.MESSAGE_TYPE:
                    {
                        message = new ReportAllianceNoticeMessage();
                        break;
                    }

                    case JoinAllianceMessage.MESSAGE_TYPE:
                    {
                        message = new JoinAllianceMessage();
                        break;
                    }

                    case AppleBillingRequestMessage.MESSAGE_TYPE:
                    {
                        message = new AppleBillingRequestMessage();
                        break;
                    }

                    case AskForAllianceRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAllianceRankingListMessage();
                        break;
                    }

                    case AcceptChallengeMessage.MESSAGE_TYPE:
                    {
                        message = new AcceptChallengeMessage();
                        break;
                    }

                    case StartFriendlyScoutMessage.MESSAGE_TYPE:
                    {
                        message = new StartFriendlyScoutMessage();
                        break;
                    }

                    case StartFriendlySpectateMessage.MESSAGE_TYPE:
                    {
                        message = new StartFriendlySpectateMessage();
                        break;
                    }

                    case AllianceStartMemberLiveSpectateMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceStartMemberLiveSpectateMessage();
                        break;
                    }

                    case UseChallengeCodeMessage.MESSAGE_TYPE:
                    {
                        message = new UseChallengeCodeMessage();
                        break;
                    }

                    case CancelChallengeMessage.MESSAGE_TYPE:
                    {
                        message = new CancelChallengeMessage();
                        break;
                    }

                    case SearchAlliancesMessage.MESSAGE_TYPE:
                    {
                        message = new SearchAlliancesMessage();
                        break;
                    }

                    case LeaveAllianceMessage.MESSAGE_TYPE:
                    {
                        message = new LeaveAllianceMessage();
                        break;
                    }

                    case AskForLeagueMemberListMessage.MESSAGE_TYPE:
                    {
                        message = new AskForLeagueMemberListMessage();
                        break;
                    }

                    case HomeBattleReplayMessage.MESSAGE_TYPE:
                    {
                        message = new HomeBattleReplayMessage();
                        break;
                    }

                    case SetDeviceTokenMessage.MESSAGE_TYPE:
                    {
                        message = new SetDeviceTokenMessage();
                        break;
                    }

                    case AskForAvatarLocalRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAvatarLocalRankingListMessage();
                        break;
                    }

                    case AddFriendMessage.MESSAGE_TYPE:
                    {
                        message = new AddFriendMessage();
                        break;
                    }

                    case CancelMatchmakingMessage.MESSAGE_TYPE:
                    {
                        message = new CancelMatchmakingMessage();
                        break;
                    }

                    case EndClientTurnMessage.MESSAGE_TYPE:
                    {
                        message = new EndClientTurnMessage();
                        break;
                    }

                    case RespondToAllianceJoinRequestMessage.MESSAGE_TYPE:
                    {
                        message = new RespondToAllianceJoinRequestMessage();
                        break;
                    }

                    case AllianceWarStopLiveReplayMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarStopLiveReplayMessage();
                        break;
                    }

                    case ResetAllianceMembersWarEligibilityDebugMessage.MESSAGE_TYPE:
                    {
                        message = new ResetAllianceMembersWarEligibilityDebugMessage();
                        break;
                    }

                    case VisitHomeMessage.MESSAGE_TYPE:
                    {
                        message = new VisitHomeMessage();
                        break;
                    }

                    case AskForAvatarRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAvatarRankingListMessage();
                        break;
                    }

                    case ReactToAllianceStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new ReactToAllianceStreamEntryMessage();
                        break;
                    }

                    case RemoveReactionToAllianceStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new RemoveReactionToAllianceStreamEntryMessage();
                        break;
                    }

                    case RemoveAllianceDonateStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new RemoveAllianceDonateStreamEntryMessage();
                        break;
                    }

                    case ChatToAllianceStreamMessage.MESSAGE_TYPE:
                    {
                        message = new ChatToAllianceStreamMessage();
                        break;
                    }

                    case AskForFriendListMessage.MESSAGE_TYPE:
                    {
                        message = new AskForFriendListMessage();
                        break;
                    }

                    case AttackHomeMessage.MESSAGE_TYPE:
                    {
                        message = new AttackHomeMessage();
                        break;
                    }

                    case AttackNpcChallengeEventMessage.MESSAGE_TYPE:
                    {
                        message = new AttackNpcChallengeEventMessage();
                        break;
                    }

                    case AttackNpcDuelChallengeEventMessage.MESSAGE_TYPE:
                    {
                        message = new AttackNpcDuelChallengeEventMessage();
                        break;
                    }

                    case AttackNpcMessage.MESSAGE_TYPE:
                    {
                        message = new AttackNpcMessage();
                        break;
                    }

                    case RemoveFriendMessage.MESSAGE_TYPE:
                    {
                        message = new RemoveFriendMessage();
                        break;
                    }

                    case AskForJoinableAlliancesListMessage.MESSAGE_TYPE:
                    {
                        message = new AskForJoinableAlliancesListMessage();
                        break;
                    }

                    case AcceptFriendMessage.MESSAGE_TYPE:
                    {
                        message = new AcceptFriendMessage();
                        break;
                    }

                    case RequestJoinAllianceMessage.MESSAGE_TYPE:
                    {
                        message = new RequestJoinAllianceMessage();
                        break;
                    }

                    case UnlockAccountMessage.MESSAGE_TYPE:
                    {
                        message = new UnlockAccountMessage();
                        break;
                    }

                    case AllianceWarRemoveDonationMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarRemoveDonationMessage();
                        break;
                    }

                    case AllianceWarRemoveOthersDonationMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarRemoveOthersDonationMessage();
                        break;
                    }

                    case RemoveAvatarStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new RemoveAvatarStreamEntryMessage();
                        break;
                    }

                    case AskForAllianceWarDataMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAllianceWarDataMessage();
                        break;
                    }

                    case DonateAllianceUnitMessage.MESSAGE_TYPE:
                    {
                        message = new DonateAllianceUnitMessage();
                        break;
                    }

                    case BindFacebookAccountMessage.MESSAGE_TYPE:
                    {
                        message = new BindFacebookAccountMessage();
                        break;
                    }

                    case AvatarNameCheckRequestMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarNameCheckRequestMessage();
                        break;
                    }

                    case RemoveWarSignupSelectionInAllianceStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new RemoveWarSignupSelectionInAllianceStreamEntryMessage();
                        break;
                    }

                    case ResetAccountMessage.MESSAGE_TYPE:
                    {
                        message = new ResetAccountMessage();
                        break;
                    }

                    case AttackMatchedHomeMessage.MESSAGE_TYPE:
                    {
                        message = new AttackMatchedHomeMessage();
                        break;
                    }

                    case AllianceWarSetWarParticipantsMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarSetWarParticipantsMessage();
                        break;
                    }

                    case AllianceWarLockWarParticipantsMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarLockWarParticipantsMessage();
                        break;
                    }

                    case AccountSwitchedMessage.MESSAGE_TYPE:
                    {
                        message = new AccountSwitchedMessage();
                        break;
                    }

                    case AskForAllianceWarHistoryMessage.MESSAGE_TYPE:
                    {
                        message = new AskForAllianceWarHistoryMessage();
                        break;
                    }

                    case AllianceWarRequestLiveReplayMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarRequestLiveReplayMessage();
                        break;
                    }

                    case StartFriendLiveSpectateMessage.MESSAGE_TYPE:
                    {
                        message = new StartFriendLiveSpectateMessage();
                        break;
                    }

                    case StartLegendDefenceLiveSpectateMessage.MESSAGE_TYPE:
                    {
                        message = new StartLegendDefenceLiveSpectateMessage();
                        break;
                    }

                    case StartFriendlyChallengeSpectateMessage.MESSAGE_TYPE:
                    {
                        message = new StartFriendlyChallengeSpectateMessage();
                        break;
                    }

                    case DonateAllianceWarUnitMessage.MESSAGE_TYPE:
                    {
                        message = new DonateAllianceWarUnitMessage();
                        break;
                    }

                    case ChangeAllianceMemberRoleMessage.MESSAGE_TYPE:
                    {
                        message = new ChangeAllianceMemberRoleMessage();
                        break;
                    }

                    case CreateAllianceMessage.MESSAGE_TYPE:
                    {
                        message = new CreateAllianceMessage();
                        break;
                    }

                    case AllianceWarVisitMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarVisitMessage();
                        break;
                    }

                    case RemoveAllianceBookmarkMessage.MESSAGE_TYPE:
                    {
                        message = new RemoveAllianceBookmarkMessage();
                        break;
                    }

                    case JoinAllianceUsingInvitationMessage.MESSAGE_TYPE:
                    {
                        message = new JoinAllianceUsingInvitationMessage();
                        break;
                    }

                    case AddAllianceBookmarkMessage.MESSAGE_TYPE:
                    {
                        message = new AddAllianceBookmarkMessage();
                        break;
                    }
                }
            }
            else
            {
                switch (type)
                {
                    case MidasBillingProcessedByServerMessage.MESSAGE_TYPE:
                        return new MidasBillingProcessedByServerMessage();

                    case TencentBillingProcessedByServerMessage.MESSAGE_TYPE:
                        return new TencentBillingProcessedByServerMessage();

                    case KunlunBillingProcessedByServerMessage.MESSAGE_TYPE:
                        return new KunlunBillingProcessedByServerMessage();

                    case CafeBazaarBillingProcessedByServerMessage.MESSAGE_TYPE:
                        return new CafeBazaarBillingProcessedByServerMessage();

                    case AmazonBillingProcessedByServerMessage.MESSAGE_TYPE:
                        return new AmazonBillingProcessedByServerMessage();

                    case SCIDBillingProcessedByServerMessage.MESSAGE_TYPE:
                        return new SCIDBillingProcessedByServerMessage();

                    case GoogleBillingProcessedByServerMessage.MESSAGE_TYPE:
                        return new GoogleBillingProcessedByServerMessage();

                    case BillingRequestFailedMessage.MESSAGE_TYPE:
                        return new BillingRequestFailedMessage();

                    case AcceptFriendFailedMessage.MESSAGE_TYPE:
                        return new AcceptFriendFailedMessage();

                    case AddFriendFailedMessage.MESSAGE_TYPE:
                        return new AddFriendFailedMessage();

                    case AllianceGamesTaskRemovedMessage.MESSAGE_TYPE:
                        return new AllianceGamesTaskRemovedMessage();

                    case WarLeagueRankingListMessage.MESSAGE_TYPE:
                        return new WarLeagueRankingListMessage();

                    case AllianceGamesDataMessage.MESSAGE_TYPE:
                        return new AllianceGamesDataMessage();

                    case AllianceGamesTaskUpdatedMessage.MESSAGE_TYPE:
                        return new AllianceGamesTaskUpdatedMessage();

                    case WarLeagueDataMessage.MESSAGE_TYPE:
                        return new WarLeagueDataMessage();

                    case WarLeagueWarEntryUpdatedMessage.MESSAGE_TYPE:
                        return new WarLeagueWarEntryUpdatedMessage();

                    case WarLeagueWarHeaderUpdatedMessage.MESSAGE_TYPE:
                        return new WarLeagueWarHeaderUpdatedMessage();

                    case AllianceGamesResultsMessage.MESSAGE_TYPE:
                        return new AllianceGamesResultsMessage();

                    case StartAllianceDistrictChallengeFailedMessage.MESSAGE_TYPE:
                        return new StartAllianceDistrictChallengeFailedMessage();

                    case SaveCapitalArmyFailedMessage.MESSAGE_TYPE:
                        return new SaveCapitalArmyFailedMessage();

                    case UpdateAllianceDistrictCapitalHousePartsMessage.MESSAGE_TYPE:
                        return new UpdateAllianceDistrictCapitalHousePartsMessage();

                    case AllianceDistrictMemberLeaveMessage.MESSAGE_TYPE:
                        return new AllianceDistrictMemberLeaveMessage();

                    case CapitalRaidVisitFailedMessage.MESSAGE_TYPE:
                        return new CapitalRaidVisitFailedMessage();

                    case CapitalRaidDataMessage.MESSAGE_TYPE:
                        return new CapitalRaidDataMessage();

                    case VisitAllianceDistrictFailedMessage.MESSAGE_TYPE:
                        return new VisitAllianceDistrictFailedMessage();

                    case AllianceDistrictBattleReplayDataMessage.MESSAGE_TYPE:
                        return new AllianceDistrictBattleReplayDataMessage();

                    case CapitalRaidMemberMessage.MESSAGE_TYPE:
                        return new CapitalRaidMemberMessage();

                    case UpdateAllianceCapitalUpgradeMessage.MESSAGE_TYPE:
                        return new UpdateAllianceCapitalUpgradeMessage();

                    case OwnAllianceDistrictUpdateMessage.MESSAGE_TYPE:
                        return new OwnAllianceDistrictUpdateMessage();

                    case OwnAllianceDistrictDataMessage.MESSAGE_TYPE:
                        return new OwnAllianceDistrictDataMessage();

                    case CapitalRaidScoutDistrictFailedMessage.MESSAGE_TYPE:
                        return new CapitalRaidScoutDistrictFailedMessage();

                    case CapitalRaidScoutDistrictDataMessage.MESSAGE_TYPE:
                        return new CapitalRaidScoutDistrictDataMessage();

                    case AllianceCapitalRankingListMessage.MESSAGE_TYPE:
                        return new AllianceCapitalRankingListMessage();

                    case CapitalRaidSeasonDataMessage.MESSAGE_TYPE:
                        return new CapitalRaidSeasonDataMessage();

                    case AllianceDistrictBattleReplayFailedMessage.MESSAGE_TYPE:
                        return new AllianceDistrictBattleReplayFailedMessage();

                    case UpdateAllianceDistrictCapitalInfoMessage.MESSAGE_TYPE:
                        return new UpdateAllianceDistrictCapitalInfoMessage();

                    case SaveCapitalArmyOkMessage.MESSAGE_TYPE:
                        return new SaveCapitalArmyOkMessage();

                    case CapitalRaidSeasonUpdateMessage.MESSAGE_TYPE:
                        return new CapitalRaidSeasonUpdateMessage();

                    case CapitalRaidDistrictUpdateMessage.MESSAGE_TYPE:
                        return new CapitalRaidDistrictUpdateMessage();

                    case CapitalRaidMemberEntryListMessage.MESSAGE_TYPE:
                        return new CapitalRaidMemberEntryListMessage();

                    case CapitalRaidAttackDistrictFailedMessage.MESSAGE_TYPE:
                        return new CapitalRaidAttackDistrictFailedMessage();

                    case VisitedAllianceDistrictDataMessage.MESSAGE_TYPE:
                        return new VisitedAllianceDistrictDataMessage();

                    case DonateToAllianceCapitalUpgradeResultMessage.MESSAGE_TYPE:
                        return new DonateToAllianceCapitalUpgradeResultMessage();

                    case CapitalRaidSignupFailedMessage.MESSAGE_TYPE:
                        return new CapitalRaidSignupFailedMessage();

                    case CapitalRaidHistoryMessage.MESSAGE_TYPE:
                        return new CapitalRaidHistoryMessage();

                    case AllianceCapitalUpgradesMessage.MESSAGE_TYPE:
                        return new AllianceCapitalUpgradesMessage();

                    case CapitalRaidSeasonResultsMessage.MESSAGE_TYPE:
                        return new CapitalRaidSeasonResultsMessage();

                    case CapitalRaidAskSeasonResultsFailedMessage.MESSAGE_TYPE:
                        return new CapitalRaidAskSeasonResultsFailedMessage();

                    case ExitOwnAllianceDistrictMessage.MESSAGE_TYPE:
                        return new ExitOwnAllianceDistrictMessage();

                    case GoOwnAllianceDistrictFailedMessage.MESSAGE_TYPE:
                        return new GoOwnAllianceDistrictFailedMessage();

                    case PrioritizeAllianceCapitalUpgradeFailedMessage.MESSAGE_TYPE:
                        return new PrioritizeAllianceCapitalUpgradeFailedMessage();

                    case ServerHelloMessage.MESSAGE_TYPE:
                    {
                        message = new ServerHelloMessage();
                        break;
                    }

                    case LoginFailedMessage.MESSAGE_TYPE:
                    {
                        message = new LoginFailedMessage();
                        break;
                    }

                    case KeepAliveServerMessage.MESSAGE_TYPE:
                    {
                        message = new KeepAliveServerMessage();
                        break;
                    }

                    case AvatarOnlineStatusUpdated.MESSAGE_TYPE:
                    {
                        message = new AvatarOnlineStatusUpdated();
                        break;
                    }

                    case HomeBattleReplayDataMessage.MESSAGE_TYPE:
                    {
                        message = new HomeBattleReplayDataMessage();
                        break;
                    }

                    case BookmarksListMessage.MESSAGE_TYPE:
                    {
                        message = new BookmarksListMessage();
                        break;
                    }

                    case AllianceLocalRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceLocalRankingListMessage();
                        break;
                    }

                    case WaitingToGoHomeMessage.MESSAGE_TYPE:
                    {
                        message = new WaitingToGoHomeMessage();
                        break;
                    }

                    case AvatarStreamEntryRemovedMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarStreamEntryRemovedMessage();
                        break;
                    }

                    case ReportUserStatusMessage.MESSAGE_TYPE:
                    {
                        message = new ReportUserStatusMessage();
                        break;
                    }

                    case AllianceWarAttackEventNotificationMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarAttackEventNotificationMessage();
                        break;
                    }

                    case LegendMatchmakingDebugInfoMessage.MESSAGE_TYPE:
                    {
                        message = new LegendMatchmakingDebugInfoMessage();
                        break;
                    }

                    case AppleBillingProcessedByServerMessage.MESSAGE_TYPE:
                    {
                        message = new AppleBillingProcessedByServerMessage();
                        break;
                    }

                    case AvatarNameCheckResponseMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarNameCheckResponseMessage();
                        break;
                    }

                    case AllianceJoinFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceJoinFailedMessage();
                        break;
                    }

                    case AllianceWarVisitFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarVisitFailedMessage();
                        break;
                    }

                    case HomeBattleReplayFailedMessage.MESSAGE_TYPE:
                    {
                        message = new HomeBattleReplayFailedMessage();
                        break;
                    }

                    case AvatarLocalRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarLocalRankingListMessage();
                        break;
                    }

                    case FriendListUpdateMessage.MESSAGE_TYPE:
                    {
                        message = new FriendListUpdateMessage();
                        break;
                    }

                    case BuilderBaseBattleMatchmakeFailedMessage.MESSAGE_TYPE:
                    {
                        message = new BuilderBaseBattleMatchmakeFailedMessage();
                        break;
                    }

                    case Village2AttackAvatarFailedMessage.MESSAGE_TYPE:
                    {
                        message = new Village2AttackAvatarFailedMessage();
                        break;
                    }

                    case BuilderBaseBattleDataMessage.MESSAGE_TYPE:
                    {
                        message = new BuilderBaseBattleDataMessage();
                        break;
                    }

                    case EnemyHomeDataMessage.MESSAGE_TYPE:
                    {
                        message = new EnemyHomeDataMessage();
                        break;
                    }

                    case ServerErrorMessage.MESSAGE_TYPE:
                    {
                        message = new ServerErrorMessage();
                        break;
                    }

                    case PersonalBreakStartedMessage.MESSAGE_TYPE:
                    {
                        message = new PersonalBreakStartedMessage();
                        break;
                    }

                    case AllianceWarMemberMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarMemberMessage();
                        break;
                    }

                    case AvatarOnlineStatusListMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarOnlineStatusListMessage();
                        break;
                    }

                    case GoogleServiceAccountBoundMessage.MESSAGE_TYPE:
                    {
                        message = new GoogleServiceAccountBoundMessage();
                        break;
                    }

                    case WarSignupViaAllianceStreamEntrySuccessMessage.MESSAGE_TYPE:
                    {
                        message = new WarSignupViaAllianceStreamEntrySuccessMessage();
                        break;
                    }

                    case AllianceNoticesMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceNoticesMessage();
                        break;
                    }

                    case RequestAllianceNoticesFailedMessage.MESSAGE_TYPE:
                    {
                        message = new RequestAllianceNoticesFailedMessage();
                        break;
                    }

                    case SaveAllianceNoticeFailedMessage.MESSAGE_TYPE:
                    {
                        message = new SaveAllianceNoticeFailedMessage();
                        break;
                    }

                    case UnpublishAllianceNoticeFailedMessage.MESSAGE_TYPE:
                    {
                        message = new UnpublishAllianceNoticeFailedMessage();
                        break;
                    }

                    case AllianceFullEntryUpdateMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceFullEntryUpdateMessage();
                        break;
                    }

                    case AllianceWarAttackVillageHiddenObjectDataMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarAttackVillageHiddenObjectDataMessage();
                        break;
                    }

                    case AllianceWarAttackDataMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarAttackDataMessage();
                        break;
                    }

                    case ChatAccountBanStatusMessage.MESSAGE_TYPE:
                    {
                        message = new ChatAccountBanStatusMessage();
                        break;
                    }

                    case AllianceMemberRemovedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceMemberRemovedMessage();
                        break;
                    }

                    case AttackHomeFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AttackHomeFailedMessage();
                        break;
                    }

                    case LastAvatarDuelTournamentResultsMessage.MESSAGE_TYPE:
                    {
                        message = new LastAvatarDuelTournamentResultsMessage();
                        break;
                    }

                    case JoinableAllianceListMessage.MESSAGE_TYPE:
                    {
                        message = new JoinableAllianceListMessage();
                        break;
                    }

                    case AllianceCreateFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceCreateFailedMessage();
                        break;
                    }

                    case GoogleServiceAccountAlreadyBoundMessage.MESSAGE_TYPE:
                    {
                        message = new GoogleServiceAccountAlreadyBoundMessage();
                        break;
                    }

                    case FacebookAccountBoundMessage.MESSAGE_TYPE:
                    {
                        message = new FacebookAccountBoundMessage();
                        break;
                    }

                    case AvatarDuelLocalRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarDuelLocalRankingListMessage();
                        break;
                    }

                    case ShutdownStartedMessage.MESSAGE_TYPE:
                    {
                        message = new ShutdownStartedMessage();
                        break;
                    }

                    case LoginOkMessage.MESSAGE_TYPE:
                    {
                        message = new LoginOkMessage();
                        break;
                    }

                    case LiveReplayHeaderMessage.MESSAGE_TYPE:
                    {
                        message = new LiveReplayHeaderMessage();
                        break;
                    }

                    case RemoveWarSignupSelectionInAllianceStreamEntrySuccessMessage.MESSAGE_TYPE:
                    {
                        message = new RemoveWarSignupSelectionInAllianceStreamEntrySuccessMessage();
                        break;
                    }

                    case LeagueMemberListMessage.MESSAGE_TYPE:
                    {
                        message = new LeagueMemberListMessage();
                        break;
                    }

                    case AllianceStreamMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceStreamMessage();
                        break;
                    }

                    case AllianceDataForFriendlyWarMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceDataForFriendlyWarMessage();
                        break;
                    }

                    case AllianceJoinRequestFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceJoinRequestFailedMessage();
                        break;
                    }

                    case NpcDataMessage.MESSAGE_TYPE:
                    {
                        message = new NpcDataMessage();
                        break;
                    }

                    case AllianceDataFailedForFriendlyWarMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceDataFailedForFriendlyWarMessage();
                        break;
                    }

                    case AllianceRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceRankingListMessage();
                        break;
                    }

                    case AllianceMemberMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceMemberMessage();
                        break;
                    }

                    case OwnHomeDataMessage.MESSAGE_TYPE:
                    {
                        message = new OwnHomeDataMessage();
                        break;
                    }

                    case AllianceWarAttackEventMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarAttackEventMessage();
                        break;
                    }

                    case AllianceDataMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceDataMessage();
                        break;
                    }

                    case AvatarStreamMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarStreamMessage();
                        break;
                    }

                    case AllianceWarMemberEntryListMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarMemberEntryListMessage();
                        break;
                    }

                    case VisitedHomeDataMessage.MESSAGE_TYPE:
                    {
                        message = new VisitedHomeDataMessage();
                        break;
                    }

                    case UnlockAccountOkMessage.MESSAGE_TYPE:
                    {
                        message = new UnlockAccountOkMessage();
                        break;
                    }

                    case TitanDisconnectedMessage.MESSAGE_TYPE:
                    {
                        message = new DisconnectedMessage();
                        break;
                    }

                    case AvatarProfileMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarProfileMessage();
                        break;
                    }

                    case AvatarDuelRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarDuelRankingListMessage();
                        break;
                    }

                    case FriendlyScoutHomeDataMessage.MESSAGE_TYPE:
                    {
                        message = new FriendlyScoutHomeDataMessage();
                        break;
                    }

                    case UpdateLegendaryMatchmakingStatusMessage.MESSAGE_TYPE:
                    {
                        message = new UpdateLegendaryMatchmakingStatusMessage();
                        break;
                    }

                    case AvatarStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarStreamEntryMessage();
                        break;
                    }

                    case AvatarRankingListMessage.MESSAGE_TYPE:
                    {
                        message = new AvatarRankingListMessage();
                        break;
                    }

                    case UnlockAccountFailedMessage.MESSAGE_TYPE:
                    {
                        message = new UnlockAccountFailedMessage();
                        break;
                    }

                    case LastAvatarTournamentResultsMessage.MESSAGE_TYPE:
                    {
                        message = new LastAvatarTournamentResultsMessage();
                        break;
                    }

                    case LiveReplayFailedMessage.MESSAGE_TYPE:
                    {
                        message = new LiveReplayFailedMessage();
                        break;
                    }

                    case AllianceInvitationSentOkMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceInvitationSentOkMessage();
                        break;
                    }

                    case AllianceOnlineStatusUpdatedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceOnlineStatusUpdatedMessage();
                        break;
                    }

                    case WarSignupViaAllianceStreamEntryFailedMessage.MESSAGE_TYPE:
                    {
                        message = new WarSignupViaAllianceStreamEntryFailedMessage();
                        break;
                    }

                    case AvailableServerCommandMessage.MESSAGE_TYPE:
                    {
                        message = new AvailableServerCommandMessage();
                        break;
                    }

                    case AllianceWarAttackResultsMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarAttackResultsMessage();
                        break;
                    }

                    case AllianceWarParticipantsResultsMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarParticipantsResultsMessage();
                        break;
                    }

                    case AllianceStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceStreamEntryMessage();
                        break;
                    }

                    case AllianceJoinRequestOkMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceJoinRequestOkMessage();
                        break;
                    }

                    case AllianceInvitationSendFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceInvitationSendFailedMessage();
                        break;
                    }

                    case LiveReplayDataMessage.MESSAGE_TYPE:
                    {
                        message = new LiveReplayDataMessage();
                        break;
                    }

                    case CreateWarSignupStreamEntryFailedMessage.MESSAGE_TYPE:
                    {
                        message = new CreateWarSignupStreamEntryFailedMessage();
                        break;
                    }

                    case RespondToChallengeErrorMessage.MESSAGE_TYPE:
                    {
                        message = new RespondToChallengeErrorMessage();
                        break;
                    }

                    case StartFriendlyScoutFailedMessage.MESSAGE_TYPE:
                    {
                        message = new StartFriendlyScoutFailedMessage();
                        break;
                    }

                    case LiveReplaySpectatorCountMessage.MESSAGE_TYPE:
                    {
                        message = new LiveReplaySpectatorCountMessage();
                        break;
                    }

                    case LiveReplayEndedMessage.MESSAGE_TYPE:
                    {
                        message = new LiveReplayEndedMessage();
                        break;
                    }

                    case ChallengeFailedMessage.MESSAGE_TYPE:
                    {
                        message = new ChallengeFailedMessage();
                        break;
                    }

                    case AllianceWarHistoryMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarHistoryMessage();
                        break;
                    }

                    case AllianceWarAttackAvatarFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarAttackAvatarFailedMessage();
                        break;
                    }

                    case ReactionToAllianceStreamEntryMessage.MESSAGE_TYPE:
                    {
                        message = new ReactionToAllianceStreamEntryMessage();
                        break;
                    }

                    case ReactionToAllianceStreamEntryRemovedMessage.MESSAGE_TYPE:
                    {
                        message = new ReactionToAllianceStreamEntryRemovedMessage();
                        break;
                    }

                    case AllianceStreamEntryRemovedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceStreamEntryRemovedMessage();
                        break;
                    }

                    case AllianceBookmarksFullDataMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceBookmarksFullDataMessage();
                        break;
                    }

                    case OutOfSyncMessage.MESSAGE_TYPE:
                    {
                        message = new OutOfSyncMessage();
                        break;
                    }

                    case AllianceWarDataMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarDataMessage();
                        break;
                    }

                    case AllianceListMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceListMessage();
                        break;
                    }

                    case AllianceWarDataFailedMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarDataFailedMessage();
                        break;
                    }

                    case AllianceWarVisitDataMessage.MESSAGE_TYPE:
                    {
                        message = new AllianceWarVisitDataMessage();
                        break;
                    }

                    case FriendListMessage.MESSAGE_TYPE:
                    {
                        message = new FriendListMessage();
                        break;
                    }
                }
            }

            return message;
        }
    }
}
