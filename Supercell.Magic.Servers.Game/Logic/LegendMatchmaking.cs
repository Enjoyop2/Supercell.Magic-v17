namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Logic.Live;
    using Supercell.Magic.Servers.Game.Network.Message;
    using Supercell.Magic.Servers.Game.Session;
    using Supercell.Magic.Titan.Math;

    internal static class LegendMatchmaking
    {
        private static int s_nextCheck;

        internal static void Enter(GameSession session)
        {
            var failure = new AttackHomeFailedMessage();
            failure.SetReason(AttackHomeFailedMessage.Reason.NO_MATCHES);
            if (ServerStatus.Status == ServerStatusType.NORMAL)
            {
                // Use a restart-safe replay ID. The defense belongs to a saved layout, never a locked village.
                var replay = LiveReplayManager.CreateWar(session);
                try
                {
                    var defender = new LegendDayStore().Reserve(session.GameAvatar, replay, TimeUtil.GetTimestamp(), session.Id);
                    if (defender != null)
                    {
                        session.LoadGameState(new GameMatchedAttackState
                        {
                            PlayerAvatar = session.GameAvatar.LogicClientAvatar,
                            Home = defender.LogicClientHome,
                            HomeOwnerAvatar = defender.LogicClientAvatar,
                            LiveReplayId = replay
                        });
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Logging.Warning("Legend matchmaking failed: " + ex);
                    failure.SetReason(AttackHomeFailedMessage.Reason.GENERIC);
                }
                LiveReplayManager.Remove(replay);
            }
            else
            {
                failure.SetReason(ServerStatus.Status == ServerStatusType.COOLDOWN_AFTER_MAINTENANCE
                    ? AttackHomeFailedMessage.Reason.COOLDOWN_AFTER_MAINTENANCE : AttackHomeFailedMessage.Reason.SHUTDOWN_ATTACK_DISABLED);
            }
            session.SendPiranhaMessage(failure, 1);
            session.LoadGameState(session.GameAvatar.CreateHomeState());
        }

        internal static void Spectate(GameSession session, LogicLong attacker)
        {
            long? replay = new LegendDayStore().FindReplay(attacker, session.AccountId, TimeUtil.GetTimestamp());
            if (replay.HasValue && session.GameState is GameHomeState)
            {
                GameMessageManager.OnGameSpectateLiveReplayMessageReceived(new GameSpectateLiveReplayMessage
                {
                    SessionId = session.Id, LiveReplayId = replay.Value, IsEnemy = true
                });
                return;
            }
            var failed = new LiveReplayFailedMessage();
            failed.SetReason(LiveReplayFailedMessage.Reason.NO_DATA_FOUND);
            session.SendPiranhaMessage(failed, 1);
        }

        // Only the owning Game node mutates a player, on the same thread as Home callbacks.
        internal static void Tick()
        {
            int now = TimeUtil.GetTimestamp();
            if (now < s_nextCheck)
                return;
            s_nextCheck = now + 1;
            try
            {
                var store = new LegendDayStore();
                foreach (var defense in store.Pending())
                {
                    if (ServerManager.GetDocumentSocket(9, defense.Defender) == ServerCore.Socket &&
                        GameAvatarManager.TryGet(defense.Defender, out var avatar))
                        avatar.ReceiveLegendDefense(store, defense.Replay, defense.Score, defense.Won);
                }
            }
            catch (Exception ex)
            {
                Logging.Warning("Legend defense delivery will retry: " + ex);
            }
        }
    }
}
