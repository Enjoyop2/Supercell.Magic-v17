namespace Supercell.Magic.Servers.Game.Logic
{
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.War;
    using Supercell.Magic.Servers.Game.Logic.Live;
    using Supercell.Magic.Servers.Game.Network.Message;
    using Supercell.Magic.Servers.Game.Session;
    using Supercell.Magic.Titan.Math;

    internal static class WarBattleSession
    {
        public static void Prepare(PrepareWarBattleMessage battle)
        {
            if (battle.SenderType != ServerCore.WAR || !GameSessionManager.TryGet(battle.SessionId, out GameSession session) ||
                (long)session.AccountId != battle.AccountId)
                return;

            if (battle.Action == AllianceWarStopLiveReplayMessage.MESSAGE_TYPE)
            {
                session.PendingWarWatch = null;
                if (session.SpectateLiveReplayId != -1)
                {
                    session.DestructGameState();
                    session.LoadGameState(session.GameAvatar.CreateHomeState());
                }
                return;
            }

            bool attack = battle.Action == AllianceWarAttackAvatarMessage.MESSAGE_TYPE;
            GameState previous = session.GameState;
            if (previous is not (GameHomeState or GameWarState { LiveReplayId: null }))
            {
                Fail(session, battle, attack ? 7 : 1);
                return;
            }

            bool watch = battle.Action == AllianceWarRequestLiveReplayMessage.MESSAGE_TYPE;
            if (watch)
                session.PendingWarWatch = battle;

            var player = session.GameAvatar.LogicClientAvatar;
            LogicLong clan = player.GetAllianceId();
            LogicLong replay = attack ? LiveReplayManager.CreateWar(session) : null;
            ServerRequestManager.Create(new WarBattleRequestMessage
            {
                Battle = battle, Player = player, LiveReplayId = attack ? (long)replay : 0
            }, battle.Sender, 10, args =>
            {
                // A stop or newer watch invalidates an approval still in flight.
                if (watch && session.PendingWarWatch != battle)
                    return;

                var response = args.ResponseMessage as WarBattleResponseMessage;
                if (response?.Success != true || session.IsDestructed() || session.GameState != previous ||
                    !LogicLong.Equals(clan, session.GameAvatar.LogicClientAvatar.GetAllianceId()))
                {
                    if (watch)
                        session.PendingWarWatch = null;
                    if (attack)
                    {
                        LiveReplayManager.Remove(replay);
                        if (response == null || response.Success)
                            WarAttackDelivery.Abort(response?.State == null ? 0 : (long)response.State.WarId, replay, clan == null ? 0 : (long)clan);
                    }
                    if (!session.IsDestructed())
                        Fail(session, battle, response is { FailureCode: > 0 } ? response.FailureCode : 2);
                    return;
                }

                if (watch)
                {
                    GameMessageManager.OnGameSpectateLiveReplayMessageReceived(new GameSpectateLiveReplayMessage
                    {
                        SessionId = session.Id, LiveReplayId = response.SpectateReplayId, IsEnemy = response.IsEnemy
                    }, battle);
                    return;
                }

                // Leaving a scout can settle a pending Builder Base result and replace the avatar.
                session.DestructGameState();
                response.State.PlayerAvatar = session.GameAvatar.LogicClientAvatar;
                session.LoadGameState(response.State);
            });
        }

        private static void Fail(GameSession session, PrepareWarBattleMessage battle, int reason)
        {
            if (battle.Action == AllianceWarAttackAvatarMessage.MESSAGE_TYPE)
            {
                AllianceWarAttackAvatarFailedMessage failure = new AllianceWarAttackAvatarFailedMessage();
                failure.SetFailureCode(reason);
                failure.SetValue152(battle.TargetId);
                session.SendPiranhaMessage(failure, 1);
            }
            else if (battle.Action == AllianceWarVisitMessage.MESSAGE_TYPE)
            {
                AllianceWarVisitFailedMessage failure = new AllianceWarVisitFailedMessage();
                failure.SetFailureCode(reason);
                failure.SetValue152(battle.TargetId);
                session.SendPiranhaMessage(failure, 1);
            }
            else
            {
                LiveReplayFailedMessage failure = new LiveReplayFailedMessage();
                failure.SetReason(LiveReplayFailedMessage.Reason.NO_DATA_FOUND);
                session.SendPiranhaMessage(failure, 1);
            }
        }
    }
}
