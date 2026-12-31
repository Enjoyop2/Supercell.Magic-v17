namespace Supercell.Magic.Servers.Game.Session.Message
{
    using System.Data.Common;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Avatar.Attack;
    using Supercell.Magic.Servers.Core.Database;
    using System.Text.Json;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Account;
    using Supercell.Magic.Logic.Message.Avatar;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Logic.Message.League;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Logic;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Message;

    public class LogicMessageManager
    {
        private readonly GameSession m_session;
        private int m_nextNoticeRequest;
        
        public LogicMessageManager(GameSession session)
        {
            this.m_session = session;
        }

        public void ReceiveMessage(PiranhaMessage message)
        {
            if (message is BillingCancelledByClientMessage cancellation)
            {
                Billing.Cancel(this.m_session, cancellation);
                return;
            }

            if (message is BillingRequestMessage purchase)
            {
                Billing.Process(this.m_session, purchase);
                return;
            }

            if (message.GetServiceNodeType() == 26)
            {
                FriendService.Receive(this.m_session, message);
                return;
            }

            switch (message.GetMessageType())
            {
                case AskForLeagueSeasonDataMessage.MESSAGE_TYPE:
                    this.m_session.SendPiranhaMessage(LeagueSeasons.Ranked(this.m_session.GameAvatar.LogicClientAvatar, TimeUtil.GetTimestamp()), 1);
                    break;
                case AskForLegendLeagueSeasonDataMessage.MESSAGE_TYPE:
                    this.m_session.SendPiranhaMessage(LeagueSeasons.Legend(TimeUtil.GetTimestamp()), 1);
                    break;
                case AskForLeagueHistoryMessage.MESSAGE_TYPE:
                    this.m_session.SendPiranhaMessage(LeagueSeasons.History(this.m_session.GameAvatar.LogicClientAvatar), 1);
                    break;
                case AskForLegendLeagueBattleLogMessage.MESSAGE_TYPE:
                    this.m_session.SendPiranhaMessage(LeagueSeasons.BattleLog(this.m_session.AccountId,
                        ((AskForLegendLeagueBattleLogMessage)message).GetSeasonId()), 1);
                    break;
                case RequestAllianceNoticesMessage.MESSAGE_TYPE:
                    this.RequestNotices((RequestAllianceNoticesMessage)message);
                    break;
                case ReportAllianceNoticeMessage.MESSAGE_TYPE:
                    try
                    {
                        AllianceNoticeBoard.Report(this.m_session.AccountId, ((ReportAllianceNoticeMessage)message).GetReportedAllianceId(), TimeUtil.GetTimestamp());
                    }
                    catch (DbException ex)
                    {
                        Logging.Warning($"Could not record clan notice report (database error {ex.ErrorCode}).");
                    }
                    break;
                case CapitalRaidSeenMessage.MESSAGE_TYPE:
                    var seen = ((CapitalRaidSeenMessage)message).GetRaidId();
                    if (seen == null) break;
                    this.m_session.GameAvatar.LogicClientAvatar.MarkCapitalRaidAsSeen(seen);
                    GameAvatarManager.Save(this.m_session.GameAvatar);
                    break;
                case GoOwnAllianceDistrictMessage.MESSAGE_TYPE:
                case HomeUpdateCapitalHousePartsMessage.MESSAGE_TYPE:
                case DonateToAllianceCapitalUpgradeMessage.MESSAGE_TYPE:
                case CapitalRaidAskSeasonResultsMessage.MESSAGE_TYPE:
                    GameAvatarManager.Save(this.m_session.GameAvatar);
                    Core.Capital.CapitalRouting.Forward(this.m_session, message);
                    break;
                case ProgressCapitalTutorialMessage.MESSAGE_TYPE:
                    var mission = ((ProgressCapitalTutorialMessage)message).GetMission();
                    var avatar = this.m_session.GameAvatar.LogicClientAvatar;
                    if (mission != null && mission.IsOpenForAvatar(avatar))
                    {
                        avatar.SetMissionCompleted(mission, true);
                        if (mission.GetLinkedMissionData() is LogicData linked)
                            avatar.SetMissionCompleted(linked, true);
                        GameAvatarManager.Save(this.m_session.GameAvatar);
                    }
                    break;
                case AvatarNameCheckRequestMessage.MESSAGE_TYPE:
                    this.OnAvatarNameCheckRequestMessageReceived((AvatarNameCheckRequestMessage) message);
                    break;
                case BuilderBaseBattleMatchmakeMessage.MESSAGE_TYPE:
                    GameAvatarManager.BuilderBase.Enqueue(this.m_session);
                    break;
                case AskForAllianceCollectionAlbumMessage.MESSAGE_TYPE:
                    this.Album((AskForAllianceCollectionAlbumMessage)message);
                    break;
                case AskForAvatarStreamMessage.MESSAGE_TYPE:
                    this.m_session.SendAvatarStreamMessageToClient();
                    break;
                case AskForBookmarksListMessage.MESSAGE_TYPE:
                    this.m_session.SendBookmarksListMessageToClient();
                    break;
                case AskForSharedLayoutMessage.MESSAGE_TYPE:
                    this.m_session.SendPiranhaMessage(SharedLayouts.Read(((AskForSharedLayoutMessage)message).GetLayoutShareCode()), 1);
                    break;
                case StartFriendlyChallengeAttackByCodeMessage.MESSAGE_TYPE:
                    this.m_session.SendPiranhaMessage(new RespondToChallengeErrorMessage(), 1);
                    break;
                case BuilderBaseBattleStartSpectateMessage.MESSAGE_TYPE:
                    var unavailable = new LiveReplayFailedMessage();
                    unavailable.SetReason(LiveReplayFailedMessage.Reason.NO_DATA_FOUND);
                    this.m_session.SendPiranhaMessage(unavailable, 1);
                    break;
                case StartLeagueBattleSpectateMessage.MESSAGE_TYPE:
                    if (((StartLeagueBattleSpectateMessage)message).GetAttackerId() is { } attacker)
                        LegendMatchmaking.Spectate(this.m_session, attacker);
                    break;
                case StartLegendDefenceLiveSpectateMessage.MESSAGE_TYPE:
                    var stream = new ByteStream(message.GetMessageBytes(), message.GetEncodingLength());
                    LegendMatchmaking.Spectate(this.m_session, stream.ReadLong());
                    break;
                case CancelMatchmakingMessage.MESSAGE_TYPE:
                    // The client waits for its village after a cancel.
                    if (this.m_session.GameState?.GetSimulationServiceNodeType() == SimulationServiceNodeType.HOME)
                    {
                        // The opponent was already found or the search is still on its way from Home. Home settles the attack before reopening the village.
                        this.m_session.SendPiranhaMessage(new GoHomeMessage(), 10);
                        break;
                    }
                    this.m_session.DestructGameState();
                    this.m_session.LoadGameState(this.m_session.GameAvatar.CreateHomeState());
                    break;
                case HomeBattleReplayMessage.MESSAGE_TYPE:
                    this.OnHomeBattleReplayMessageReceived((HomeBattleReplayMessage) message);
                    break;
                case AskForAllianceBookmarksFullDataMessage.MESSAGE_TYPE:
                    this.OnAskForAllianceBookmarksFullDataMessageReceived((AskForAllianceBookmarksFullDataMessage) message);
                    break;
                case AddAllianceBookmarkMessage.MESSAGE_TYPE:
                    this.OnAddAllianceBookmarkMessageReceived((AddAllianceBookmarkMessage) message);
                    break;
                case RemoveAllianceBookmarkMessage.MESSAGE_TYPE:
                    this.OnRemoveAllianceBookmarkMessageReceived((RemoveAllianceBookmarkMessage) message);
                    break;
                case RemoveAvatarStreamEntryMessage.MESSAGE_TYPE:
                    this.OnRemoveAvatarStreamEntryMessageReceived((RemoveAvatarStreamEntryMessage) message);
                    break;
            }
        }

        private void OnAvatarNameCheckRequestMessageReceived(AvatarNameCheckRequestMessage message)
        {
            var player = this.m_session.GameAvatar;
            int lastChange = 0;
            if (player.LogicClientAvatar.GetNameChangeState() >= 0)
            {
                var home = player.LogicClientHome.GetCompressibleHomeJSON();
                using var village = ReadVillage(home);
                if (village.RootElement.TryGetProperty("last_name_change", out var timestamp))
                    lastChange = timestamp.GetInt32();
            }

            var error = PlayerName.Validate(player.LogicClientAvatar, message.GetName(), lastChange, TimeUtil.GetTimestamp(), out string name);
            var reply = new AvatarNameCheckResponseMessage();
            reply.SetInvalid(error != 0);
            reply.SetErrorCode(error);
            reply.SetFilteredName(name);
            this.m_session.SendPiranhaMessage(reply, 1);
        }

        private void Album(AskForAllianceCollectionAlbumMessage request)
        {
            LogicLong target = request.GetAvatarId();
            int season = request.GetSeasonId();
            var shard = target == null ? null : ServerManager.GetDocumentSocket(9, target);
            if (shard == null || !this.m_session.GameAvatar.LogicClientAvatar.IsInAlliance())
                Reply(null);
            else if (shard == ServerCore.Socket)
                Reply(GameAvatarManager.TryGet(target, out var player) ? player : null);
            else
                ServerRequestManager.Create(new GameAvatarRequestMessage { AccountId = target }, shard, 5,
                    onComplete: args => Reply(args.ResponseMessage is GameAvatarResponseMessage { Success: true } found ? found.Document : null));

            void Reply(GameDocument player)
            {
                if (this.m_session.IsDestructed())
                    return;
                var viewer = this.m_session.GameAvatar.LogicClientAvatar;
                if (player != null && viewer.IsInAlliance() && viewer.GetAllianceId().Equals(player.LogicClientAvatar.GetAllianceId()))
                {
                    using var village = ReadVillage(player.LogicClientHome.GetCompressibleHomeJSON());
                    if (village.RootElement.TryGetProperty("collection", out var album) &&
                        album.TryGetProperty("season_data", out var data) &&
                        int.TryParse(data.ToString(), out int seasonData) && // Text, or a number in an older village.
                        LogicDataTables.GetDataById(seasonData) is LogicCollectionItemSeasonData active &&
                        active.GetSeasonId() == season)
                    {
                        var ids = new LogicArrayList<int>();
                        var counts = new LogicArrayList<int>();
                        if (album.TryGetProperty("items", out var items))
                            foreach (var item in items.EnumerateArray())
                            {
                                if (!item.TryGetProperty("id", out var id) || !item.TryGetProperty("cnt", out var count) ||
                                    count.GetInt32() <= 0)
                                    continue;
                                ids.Add(id.GetInt32());
                                counts.Add(count.GetInt32());
                            }
                        var response = new AllianceCollectionAlbumDataMessage();
                        response.SetAvatarId(target);
                        response.SetSeasonId(season);
                        response.SetItemCount(ids.Size());
                        response.SetItemIds(ids);
                        response.SetItemCounts(counts);
                        this.m_session.SendPiranhaMessage(response, 1);
                        return;
                    }
                }
                var failure = new AllianceCollectionAlbumFailedMessage();
                failure.SetAvatarId(target);
                failure.SetSeasonId(season);
                this.m_session.SendPiranhaMessage(failure, 1);
            }
        }

        private static JsonDocument ReadVillage(Supercell.Magic.Logic.Util.LogicCompressibleString home)
        {
            if (!home.IsCompressed())
                return JsonDocument.Parse(home.Get() ?? "{}");

            ZLibHelper.DecompressInMySQLFormat(home.GetCompressed(), out byte[] json);
            return JsonDocument.Parse(json);
        }

        private void OnHomeBattleReplayMessageReceived(HomeBattleReplayMessage message)
        {
            ServerRequestManager.Create(new LoadReplayStreamRequestMessage
            {
                Id = message.GetReplayId()
            }, ServerManager.GetDocumentSocket(11, message.GetReplayId()), 5, onComplete: this.OnHomeBattleReplayLoaded);
        }

        private void OnHomeBattleReplayLoaded(ServerRequestArgs args)
        {
            if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success && !this.m_session.IsDestructed())
            {
                LoadReplayStreamResponseMessage loadReplayStreamResponseMessage = (LoadReplayStreamResponseMessage) args.ResponseMessage;

                if (loadReplayStreamResponseMessage.MajorVersion == LogicVersion.MAJOR_VERSION && loadReplayStreamResponseMessage.BuildVersion == LogicVersion.BUILD_VERSION &&
                    loadReplayStreamResponseMessage.ContentVersion == ResourceManager.GetContentVersion())
                {
                    HomeBattleReplayDataMessage homeBattleReplayDataMessage = new HomeBattleReplayDataMessage();
                    homeBattleReplayDataMessage.SetCompressedReplayDataJSON(loadReplayStreamResponseMessage.StreamData);
                    this.m_session.SendPiranhaMessage(homeBattleReplayDataMessage, 1);
                }
                else
                {
                    this.m_session.SendPiranhaMessage(new HomeBattleReplayFailedMessage(), 1);
                }
            }
            else
            {
                this.m_session.SendPiranhaMessage(new HomeBattleReplayFailedMessage(), 1);
            }
        }

        private void RequestNotices(RequestAllianceNoticesMessage request)
        {
            int now = TimeUtil.GetTimestamp();
            var failure = new RequestAllianceNoticesFailedMessage();
            if (now < this.m_nextNoticeRequest)
                failure.SetErrorCode(2);
            else
            {
                try
                {
                    var reply = new AllianceNoticesMessage();
                    reply.SetNotices(AllianceNoticeBoard.Search(this.m_session.GameAvatar.LogicClientAvatar, request.GetSearchPreferences(), now));
                    this.m_nextNoticeRequest = now + AllianceNoticeBoard.Globals.GetAllianceNoticeRequestCooldownInSeconds();
                    this.m_session.SendPiranhaMessage(reply, 1);
                    return;
                }
                catch (DbException ex)
                {
                    Logging.Warning($"Could not load clan notices (database error {ex.ErrorCode}).");
                    failure.SetErrorCode(1);
                }
            }
            this.m_session.SendPiranhaMessage(failure, 1);
        }

        private void OnAskForAllianceBookmarksFullDataMessageReceived(AskForAllianceBookmarksFullDataMessage message)
        {
            ServerMessageManager.SendMessage(new SendAllianceBookmarksFullDataToClientMessage
            {
                SessionId = this.m_session.Id,
                AllianceIds = this.m_session.GameAvatar.AllianceBookmarksList
            }, ServerManager.GetNextSocket(29));
        }

        private void OnAddAllianceBookmarkMessageReceived(AddAllianceBookmarkMessage message)
        {
            if (this.m_session.GameAvatar.AllianceBookmarksList.Size() < LogicDataTables.GetGlobals().GetBookmarksMaxAlliances())
                this.m_session.GameAvatar.AddAllianceBookmark(message.GetAllianceId());
        }

        private void OnRemoveAllianceBookmarkMessageReceived(RemoveAllianceBookmarkMessage message)
        {
            this.m_session.GameAvatar.RemoveAllianceBookmark(message.GetAllianceId());
        }

        private void OnRemoveAvatarStreamEntryMessageReceived(RemoveAvatarStreamEntryMessage message)
        {
            this.m_session.GameAvatar.RemoveAvatarStreamEntry(message.GetStreamEntryId());
        }
    }
}
