namespace Supercell.Magic.Servers.Game.Logic
{
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core.Capital;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Logic.Live;
    using Supercell.Magic.Servers.Game.Network.Message;
    using Supercell.Magic.Servers.Game.Session;
    using Supercell.Magic.Titan.Message;

    internal static class CapitalBattleSession
    {
        internal static void Prepare(ForwardLogicRequestMessage request, PiranhaMessage input)
        {
            if (!GameSessionManager.TryGet(request.SessionId, out var session) || (long)session.AccountId != request.AccountId)
                return;
            if (input is CapitalRaidStopLiveReplayMessage)
            {
                session.CapitalWatch++;
                if (session.SpectateLiveReplayId != -1)
                {
                    session.DestructGameState();
                    session.LoadGameState(session.GameAvatar.CreateHomeState());
                }
                return;
            }

            var player = session.GameAvatar.LogicClientAvatar;
            var clan = player.GetAllianceId();
            if (input is CapitalRaidRequestLiveReplayMessage watch)
            {
                var pending = clan == null ? null : CapitalStore.Read(clan).Raid?.Pending.Find(a =>
                    a.District == watch.GetValue144()?.GetGlobalID() && !a.IsExpired(TimeUtil.GetTimestamp()));
                if (session.GameState is GameHomeState && pending != null && pending.Player != (long)player.GetId())
                {
                    GameMessageManager.OnGameSpectateLiveReplayMessageReceived(new GameSpectateLiveReplayMessage
                    {
                        SessionId = session.Id, LiveReplayId = pending.Replay
                    }, capitalWatch: ++session.CapitalWatch);
                }
                else
                {
                    var failure = new LiveReplayFailedMessage();
                    failure.SetReason(LiveReplayFailedMessage.Reason.NO_DATA_FOUND);
                    session.SendPiranhaMessage(failure, 1);
                }
                return;
            }

            if (input is not CapitalRaidAttackDistrictMessage attack) return;
            var district = attack.GetValue144();
            if (session.GameState is GameHomeState && clan != null && district != null)
            {
                var replay = LiveReplayManager.CreateWar(session);
                var state = CapitalStore.Write<GameMatchedAttackState>(clan, (capital, command) =>
                {
                    var raid = capital.Raid;
                    if (!capital.Armies.ContainsKey(player.GetId()) ||
                        raid?.Reserve(district.GetGlobalID(), player.GetId(), player.GetName(), replay) != true) return null;
                    var enemy = ServerDocument.Load<AllianceDocument>(raid.Defender);
                    // A village turn can still arrive while the attack opens.
                    // Only the returning Home state may consume wallet receipts.
                    var battle = ServerDocument.Load<GameDocument>(ServerDocument.Save(session.GameAvatar));
                    CapitalBalance.Apply(command, battle);
                    capital.ApplyArmy(battle.LogicClientAvatar);
                    return new GameMatchedAttackState
                    {
                        PlayerAvatar = battle.LogicClientAvatar, HomeOwnerAvatar = CapitalClan.Owner(enemy),
                        Home = CapitalClan.Home(raid.Target.Id, raid.Target.Maps[district.GetGlobalID()]),
                        CapitalContext = capital.Context(district, null), RaidId = raid.Id,
                        LiveReplayId = replay, MaintenanceTime = -1
                    };
                });
                if (state != null)
                {
                    if (LiveReplayManager.TryGet(replay, out var live))
                    {
                        live.CapitalContext = state.CapitalContext;
                        live.RaidId = state.RaidId;
                    }
                    session.DestructGameState();
                    session.LoadGameState(state);
                    CapitalRouting.Notify(clan);
                    return;
                }
                LiveReplayManager.Remove(replay);
            }
            session.SendPiranhaMessage(new CapitalRaidAttackDistrictFailedMessage(), 1);
        }
    }
}
