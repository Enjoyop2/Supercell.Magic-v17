namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Session;
    using Supercell.Magic.Titan.DataStream;

    // Game's message thread owns both the search and the active attack. A defender never
    // leaves their session, acquires a home lock or needs a reciprocal matchmaking request.
    public sealed class GameDuelMatchmakingManager
    {
        private readonly IReadOnlyDictionary<long, GameAvatar> m_players;
        private readonly HashSet<GameSession> m_searches = new();
        private readonly Dictionary<long, (GameBuilderBaseAttackState Match, int Deadline)> m_attacks = new();
        private readonly Dictionary<long, (BuilderBaseResultMessage Result, long LastFailure)> m_retry = new();
        private readonly BuilderBaseReports m_reports = new();
        private long m_nextWrite;

        public GameDuelMatchmakingManager(IReadOnlyDictionary<long, GameAvatar> players)
        {
            this.m_players = players;
        }

        private static bool HasBuilderBase(GameAvatar player)
        {
            int hall = player.LogicClientAvatar.GetVillage2TownHallLevel();
            return hall > 0 && LogicDataTables.GetBuilderBaseTrophiesByBHLevel(hall) != null;
        }

        public GameBuilderBaseAttackState Match(long playerId)
        {
            if (!this.m_players.TryGetValue(playerId, out var player) || this.m_attacks.ContainsKey(playerId) ||
                !HasBuilderBase(player) || player.LogicClientAvatar.GetBuilderBaseUnitCount(0) <= 0)
                return null;

            int trophies = player.LogicClientAvatar.GetBuilderBaseTrophies();
            var opponent = this.m_players.Values
                .Where(other => (long)other.Id != playerId && HasBuilderBase(other) &&
                                (other.LogicClientHome.GetHomeJSON() != null || other.LogicClientHome.GetCompressibleHomeJSON().IsCompressed()))
                .MinBy(other => (Math.Abs((long)other.LogicClientAvatar.GetBuilderBaseTrophies() - trophies), (long)other.Id));
            if (opponent == null)
                return null;

            var state = new GameBuilderBaseAttackState
            {
                BattleId = Random.Shared.NextInt64(1, long.MaxValue),
                PlayerAvatar = player.LogicClientAvatar,
                HomeOwnerAvatar = opponent.LogicClientAvatar,
                Home = opponent.LogicClientHome,
                SaveTime = opponent.SaveTime
            };

            // Freeze both villages' ratings and the defender's two layouts before another
            // home callback or defense can change either document.
            var bytes = new ByteStream(4096);
            state.Encode(bytes);
            bytes.ResetOffset();
            state.Decode(bytes);
            this.m_attacks.Add(playerId, (state, TimeUtil.GetTimestamp() + 600));
            return state;
        }

        /// <summary>Attacks a Builder Base from the clan chat. There is nothing to settle, so Home reports to the clan.</summary>
        internal void StartChallenge(GameSession session, ChangeGameStateMessage challenge)
        {
            var player = session.GameAvatar;
            if (!HasBuilderBase(player) || player.LogicClientAvatar.GetBuilderBaseUnitCount(0) <= 0)
            {
                ServerMessageManager.SendMessage(new AllianceChallengeReportMessage
                {
                    AccountId = challenge.ChallengeAllianceId, StreamId = challenge.ChallengeStreamId, LiveReplayId = challenge.ChallengeLiveReplayId
                }, 11);
                var failure = new Village2AttackAvatarFailedMessage();
                failure.SetFailureCode(1);
                session.SendPiranhaMessage(failure, 1);
                return;
            }

            var home = new LogicClientHome();
            home.SetHomeId(challenge.ChallengeHomeId);
            var state = new GameBuilderBaseAttackState
            {
                BattleId = Random.Shared.NextInt64(1, long.MaxValue),
                PlayerAvatar = player.LogicClientAvatar,
                HomeOwnerAvatar = BuilderBaseChallengeSnapshot.Read(challenge.ChallengeHomeJSON, home),
                Home = home,
                SaveTime = -1,
                ChallengeStreamId = challenge.ChallengeStreamId,
                ChallengeAllianceId = challenge.ChallengeAllianceId,
                ChallengeAttemptId = challenge.ChallengeLiveReplayId
            };
            session.DestructGameState();
            session.LoadGameState(state);
        }

        internal void Enqueue(GameSession session)
        {
            if (session.GameState is GameHomeState && this.m_searches.Add(session))
                session.InDuelMatchmaking = true;
        }

        internal void Dequeue(GameSession session)
        {
            this.m_searches.Remove(session);
            session.InDuelMatchmaking = false;
        }

        internal void TrackReports(GameAvatar player) => this.m_reports.Track(player);

        internal void Receive(BuilderBaseResultMessage result)
        {
            if (result.Stars == -1 && this.m_players.TryGetValue(result.AccountId, out var player) &&
                player.CurrentSession is { GameState: GameBuilderBaseAttackState { ChallengeStreamId: not null } challenge } opened &&
                challenge.BattleId == result.BattleId)
            {
                opened.DestructGameState();
                opened.LoadGameState(player.CreateHomeState());
                return;
            }

            if (!this.m_attacks.TryGetValue(result.AccountId, out var pending) || pending.Match.BattleId != result.BattleId ||
                this.m_retry.ContainsKey(result.AccountId))
                return;

            var attacker = this.m_players[result.AccountId];
            var session = attacker.CurrentSession;
            if (result.Stars == -1)
            {
                this.m_attacks.Remove(result.AccountId);
                if (session?.GameState is GameBuilderBaseAttackState state && state.BattleId == result.BattleId)
                {
                    session.DestructGameState();
                    session.LoadGameState(attacker.CreateHomeState());
                }
                return;
            }

            if (result.Stars is < 0 or > 6 || result.Destruction is < 0 or > 200 || result.BattleLog == null || result.DefenderBattleLog == null)
                return;

            this.m_retry.Add(result.AccountId, (result, 0));
            this.Settle(result.AccountId);
        }

        internal void Settle(long playerId)
        {
            if (!this.m_retry.TryGetValue(playerId, out var pending) || Environment.TickCount64 < this.m_nextWrite)
                return;

            // A new simulation opened after reconnect has the pre-credit avatar.
            // Let its callbacks finish before advancing the saved revision.
            var attacker = this.m_players[playerId];
            var session = attacker.CurrentSession;
            if (session?.GameState is not (null or GameHomeState or GameBuilderBaseAttackState))
                return;

            var result = pending.Result;
            var match = this.m_attacks[playerId].Match;
            GameAvatar defender = this.m_players[match.HomeOwnerAvatar.GetId()];
            if (!BuilderBaseSettlement.Commit(attacker, defender, match, result))
            {
                // Settlements can contend for the same players. Leave receive windows
                // between attempts even when several results are waiting.
                long now = Environment.TickCount64;
                this.m_retry[playerId] = (result, now);
                this.m_nextWrite = now + 5000;
                return;
            }

            this.m_attacks.Remove(result.AccountId);
            this.m_retry.Remove(result.AccountId);
            this.m_reports.SaveReplay(result.ReplayJSON, attacker, defender);
            this.TrackReports(attacker);
            this.TrackReports(defender);

            if (defender.CurrentSession?.GameState is GameHomeState)
                defender.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage
                {
                    ServerCommand = defender.ServerCommands[defender.ServerCommands.Size() - 1]
                }, 10);

            // A player who reconnected before Home finished the attack already has
            // an older village open. Reload it with the newly persisted gold.
            if (session?.GameState is GameHomeState)
            {
                session.DestructGameState();
                session.LoadGameState(attacker.CreateHomeState());
            }
        }

        internal void Tick()
        {
            int now = TimeUtil.GetTimestamp();
            foreach (var (id, pending) in this.m_attacks.ToArray())
                if (pending.Deadline < now && !this.m_retry.ContainsKey(id))
                    this.m_attacks.Remove(id);
            // A recurring failure for one player must not monopolize the next attempt.
            foreach (long id in this.m_retry.OrderBy(pair => pair.Value.LastFailure).Select(pair => pair.Key).ToArray())
            {
                if (Environment.TickCount64 < this.m_nextWrite)
                    break;
                this.Settle(id);
            }
            this.m_reports.Tick();

            foreach (GameSession session in this.m_searches.ToArray())
            {
                this.Dequeue(session);
                if (session.GameState is not GameHomeState)
                    continue;

                if (ServerStatus.Status != ServerStatusType.NORMAL)
                {
                    var unavailable = new Village2AttackAvatarFailedMessage();
                    unavailable.GetByteStream().WriteInt(4);
                    unavailable.GetByteStream().ResetOffset();
                    unavailable.Decode();
                    session.SendPiranhaMessage(unavailable, 1);
                    continue;
                }

                var state = this.Match(session.AccountId);
                if (state == null)
                {
                    session.SendPiranhaMessage(new BuilderBaseBattleMatchmakeFailedMessage(), 1);
                    continue;
                }

                session.DestructGameState();
                session.LoadGameState(state);
            }
        }
    }
}
