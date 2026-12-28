namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Avatar;
    using Supercell.Magic.Logic.Message.Friend;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Game.Network.Message;
    using Supercell.Magic.Servers.Game.Session;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    internal static class FriendService
    {
        internal static void Receive(GameSession session, PiranhaMessage message)
        {
            switch (message)
            {
                case StartFriendLiveSpectateMessage watch:
                    Spectate(session, watch.GetAvatarId());
                    break;
                case SendAllianceInvitationToFriendMessage invite:
                    Invite(session, invite.GetAvatarId());
                    break;
                case AskForFriendListMessage:
                    SendList(session);
                    break;
                case FriendAvatarBaseMessage request:
                    Find(request.GetAvatarId(), profile => Change(session, request, profile));
                    break;
                case AskForPlayingGamecenterFriendsMessage gamecenter:
                    Playing(session, 2, "gamecenterId", gamecenter.GetGamecenterIds());
                    break;
                case AskForPlayingSupercellFriendsMessage scid:
                    Playing(session, 5, "supercellId", scid.GetSupercellIds());
                    break;
                case AskForPlayingFacebookFriendsMessage facebook:
                    Playing(session, 1, "facebookId", facebook.GetValue144());
                    break;
                case AskForPlayingTencentFriendsMessage tencent:
                    Playing(session, 3, "openId", tencent.GetValue144());
                    break;
            }
        }

        /// <summary>FriendsManager::refreshFriends (0x10021B53C) of the client asks for the list only when it already has friends, so the first one has to come at login.</summary>
        internal static void SendList(GameSession session) => List(session, 0, Friendships.List(session.AccountId));

        // FriendItem::setOnlineStatus distinguishes a friendly battle from a matched attack.
        internal static int Activity(GameAvatar player) => player.CurrentSession?.GameState switch
        {
            GameChallengeAttackState { LiveReplayId: not null } => 16,
            GameMatchedAttackState { LiveReplayId: not null } => 2,
            _ => player.CurrentSession == null ? 0 : 1
        };

        internal static LogicLong LiveReplay(GameAvatar player) => player.CurrentSession?.GameState switch
        {
            GameChallengeAttackState challenge => challenge.LiveReplayId,
            GameMatchedAttackState match => match.LiveReplayId,
            _ => null
        };

        private static void Find(LogicLong id, Action<AvatarResponseMessage> found)
        {
            var socket = ServerManager.GetDocumentSocket(9, id);
            if (socket == null)
                found(null);
            else if (socket == ServerCore.Socket)
                found(GameAvatarManager.TryGet(id, out var player) ? new AvatarResponseMessage
                {
                    LogicClientAvatar = player.LogicClientAvatar, Activity = Activity(player),
                    LiveReplayId = LiveReplay(player), Success = true
                } : null);
            else
                ServerRequestManager.Create(new AvatarRequestMessage { AccountId = id }, socket, 5,
                    onComplete: args => found(args.ResponseMessage is AvatarResponseMessage { Success: true } reply ? reply : null));
        }

        private static FriendEntry Entry(LogicClientAvatar avatar, int state, LogicLong replay)
        {
            var entry = new FriendEntry();
            entry.SetAvatarId(avatar.GetId());
            entry.SetHomeId(avatar.GetCurrentHomeId());
            entry.SetName(avatar.GetName());
            entry.SetExpLevel(avatar.GetExpLevel());
            entry.SetLeagueType(avatar.GetLeagueType());
            entry.SetScore(avatar.GetScore());
            entry.SetDuelScore(avatar.GetBuilderBaseTrophies());
            entry.SetFriendState(state);
            if (state == Friendships.FRIEND)
                entry.SetLiveReplayId(replay);
            if (avatar.IsInAlliance())
            {
                entry.SetAllianceId(avatar.GetAllianceId());
                entry.SetAllianceBadgeId(avatar.GetAllianceBadgeInfo());
                entry.SetAllianceName(avatar.GetAllianceName());
                entry.SetAllianceRole((int)avatar.GetAllianceRole());
                entry.SetAllianceLevel(avatar.GetAllianceExpLevel());
            }
            return entry;
        }

        private static void Change(GameSession session, FriendAvatarBaseMessage request, AvatarResponseMessage profile)
        {
            if (session.IsDestructed())
                return;
            LogicLong player = session.AccountId;
            LogicLong other = request.GetAvatarId();
            int state = Friendships.NONE;
            int reverse = Friendships.NONE;
            switch (request)
            {
                case AddFriendMessage:
                    if (profile == null || !Friendships.Request(player, other))
                    {
                        var failure = new AddFriendFailedMessage();
                        failure.SetErrorCode(0);
                        session.SendPiranhaMessage(failure, 1);
                        return;
                    }
                    state = Friendships.SENT;
                    reverse = Friendships.RECEIVED;
                    break;
                case AcceptFriendMessage:
                    if (profile == null || !Friendships.Accept(player, other))
                    {
                        var failure = new AcceptFriendFailedMessage();
                        failure.SetAvatarId(other);
                        failure.SetErrorCode(0);
                        session.SendPiranhaMessage(failure, 1);
                        return;
                    }
                    state = reverse = Friendships.FRIEND;
                    break;
                case RemoveFriendMessage:
                    if (profile == null || !Friendships.Remove(player, other))
                        return;
                    break;
                default:
                    return;
            }

            Send(session, Entry(profile.LogicClientAvatar, state, profile.LiveReplayId), profile.Activity);
            Push(session.GameAvatar, other, reverse);
        }

        private static void Playing(GameSession session, int type, string field, LogicArrayList<string> ids)
        {
            var matches = Friendships.Playing(session.AccountId, field, ids);
            var states = new Dictionary<long, int>();
            foreach (long id in matches.Keys)
                states[id] = Friendships.NONE;
            List(session, type, states, matches);
        }

        private static void List(GameSession session, int type, Dictionary<long, int> players, Dictionary<long, string> external = null)
        {
            var entries = new LogicArrayList<FriendEntry>();
            var statuses = new AvatarOnlineStatusListMessage();
            statuses.SetListType(type);
            int remaining = players.Count;

            void Reply()
            {
                var list = new FriendListMessage();
                list.SetListType(type);
                list.SetFriendEntries(entries);
                session.SendPiranhaMessage(list, 1);
                session.SendPiranhaMessage(statuses, 1);
            }

            if (remaining == 0)
                Reply();
            foreach (var (id, state) in players)
            {
                Find(id, profile =>
                {
                    // Timeouts on remote Game shards can finish on a different thread.
                    lock (entries)
                    {
                        if (session.IsDestructed())
                            return;
                        if (profile != null)
                        {
                            var entry = Entry(profile.LogicClientAvatar, state, profile.LiveReplayId);
                            if (type == 2) entry.SetGamecenterId(external[id]);
                            if (type == 5) entry.SetSupercellId(external[id]);
                            entries.Add(entry);
                            if (state == Friendships.FRIEND || external != null)
                            {
                                statuses.GetAvatarIdList().Add(id);
                                statuses.GetStatusList().Add(profile.Activity);
                            }
                        }
                        if (--remaining == 0)
                            Reply();
                    }
                });
            }
        }

        private static void Invite(GameSession session, LogicLong target)
        {
            var player = session.GameAvatar.LogicClientAvatar;
            if (!player.IsInAlliance() || !Friendships.AreFriends(session.AccountId, target))
            {
                session.SendPiranhaMessage(new AllianceInvitationSendFailedMessage(), 1);
                return;
            }

            // Stream owns membership, role checks, and the invitation result.
            var invitation = new SendAllianceInvitationMessage();
            invitation.SetAvatarId(target);
            invitation.SetInviteSource("friend");
            ServerMessageManager.SendMessage(GameMessageManager.CreateForwardLogicMessage(invitation, session.Id),
                ServerManager.GetDocumentSocket(11, player.GetAllianceId()));
        }

        private static void Spectate(GameSession session, LogicLong target)
        {
            Find(target, profile =>
            {
                if (session.IsDestructed())
                    return;
                if (profile?.LiveReplayId == null || !Friendships.AreFriends(session.AccountId, target))
                {
                    var failed = new LiveReplayFailedMessage();
                    failed.SetReason(LiveReplayFailedMessage.Reason.NO_DATA_FOUND);
                    session.SendPiranhaMessage(failed, 1);
                    return;
                }
                GameMessageManager.OnGameSpectateLiveReplayMessageReceived(new GameSpectateLiveReplayMessage
                {
                    SessionId = session.Id, LiveReplayId = profile.LiveReplayId
                });
            });
        }

        internal static void PresenceChanged(GameAvatar player)
        {
            foreach (var (other, state) in Friendships.List(player.Id))
                if (state == Friendships.FRIEND)
                    Push(player, other, state);
        }

        private static void Push(GameAvatar source, LogicLong recipient, int state)
        {
            var change = new FriendChangedMessage
            {
                AccountId = recipient, Entry = Entry(source.LogicClientAvatar, state, LiveReplay(source)),
                Activity = Activity(source)
            };
            if (ServerManager.GetDocumentSocket(9, recipient) == ServerCore.Socket)
                Notify(change);
            else
                ServerMessageManager.SendMessage(change, 9);
        }

        internal static void Notify(FriendChangedMessage message)
        {
            if (GameAvatarManager.TryGet(message.AccountId, out var player) && player.CurrentSession != null)
                Send(player.CurrentSession, message.Entry, message.Activity);
        }

        private static void Send(GameSession session, FriendEntry entry, int activity)
        {
            var update = new FriendListUpdateMessage();
            update.SetFriendEntry(entry);
            session.SendPiranhaMessage(update, 1);
            if (entry.GetFriendState() == Friendships.FRIEND)
            {
                var presence = new AvatarOnlineStatusUpdated();
                presence.SetAvatarId(entry.GetAvatarId());
                presence.SetStatus(activity);
                session.SendPiranhaMessage(presence, 1);
            }
        }
    }
}
