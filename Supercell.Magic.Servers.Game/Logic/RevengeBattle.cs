namespace Supercell.Magic.Servers.Game.Logic
{
    using System.Linq;
    using System.Text.Json.Nodes;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Logic.Live;
    using Supercell.Magic.Servers.Game.Session;

    internal static class RevengeBattle
    {
        public static void Start(GameSession session, ChangeGameStateMessage attack)
        {
            var home = session.GameState;
            if (attack.SenderType != 10 || session.GetSocket(10)?.ServerId != attack.SenderId ||
                home is not GameHomeState || session.AccountId.Equals(attack.HomeId) ||
                session.GameAvatar.AvatarStreamList.IndexOf(attack.RevengeId) < 0 ||
                ServerManager.GetDocumentSocket(9, attack.HomeId) != ServerCore.Socket ||
                !GameAvatarManager.TryGet(attack.HomeId, out var target))
            {
                Fail(session);
                return;
            }

            // The sender, recipient and unused flag are authoritative in Stream.
            // Check them before revealing the target's presence or protection.
            ServerRequestManager.Create(new ClaimRevengeRequestMessage
            {
                OwnerId = session.AccountId, EntryId = attack.RevengeId, TargetId = target.Id
            }, ServerManager.GetDocumentSocket(11, session.AccountId), onComplete: args =>
            {
                if (session.IsDestructed() || session.GameState != home)
                    return;

                // Responses run on the Game message loop. Validate and reserve there,
                // after the asynchronous lookup, so concurrent attacks cannot both win.
                if (args.ResponseMessage?.Success != true || session.GameAvatar.AvatarStreamList.IndexOf(attack.RevengeId) < 0)
                    Fail(session);
                else if (target.CurrentSession != null)
                    Fail(session, AttackHomeFailedMessage.Reason.TARGET_ONLINE);
                else if (target.CurrentHomeLock != null)
                    Fail(session, AttackHomeFailedMessage.Reason.ALREADY_UNDER_ATTACK);
                else if (target.GetRemainingShieldTimeSeconds() > 0)
                    Fail(session, AttackHomeFailedMessage.Reason.SHIELD, target.GetRemainingShieldTimeSeconds());
                else if (target.GetRemainingGuardTimeSeconds() > 0)
                    Fail(session, AttackHomeFailedMessage.Reason.TARGET_HAS_GUARD, target.GetRemainingGuardTimeSeconds());
                else
                    Enter(session, target, attack);
            });
        }

        private static void Enter(GameSession session, GameAvatar target, ChangeGameStateMessage attack)
        {
            var liveReplay = LiveReplayManager.Create(session, null, null);
            target.CurrentHomeLock = new GameHomeLock
            {
                AttackerId = session.AccountId,
                RevengeReplayId = liveReplay,
                Defender = new RevengeDefenderSnapshot(target.LogicClientAvatar),
                HomeServerId = attack.SenderId
            };
            session.DestructGameState();
            session.LoadGameState(new GameMatchedAttackState
            {
                Home = target.LogicClientHome,
                HomeOwnerAvatar = target.LogicClientAvatar,
                PlayerAvatar = session.GameAvatar.LogicClientAvatar,
                MaintenanceTime = target.MaintenanceTime,
                SaveTime = target.SaveTime,
                GameDefenderLocked = true,
                LiveReplayId = liveReplay,
                RevengeId = attack.RevengeId
            });
        }

        public static void Finish(RevengeDefenseMessage result)
        {
            if (result.SenderType != 10 || !GameAvatarManager.TryGet(result.AccountId, out var target) ||
                target.CurrentHomeLock is not { } reservation || result.SenderId != reservation.HomeServerId ||
                !result.LiveReplayId.Equals(reservation.RevengeReplayId))
                return;

            target.CurrentHomeLock = null;
            if (result.Defender != null && result.AccountId.Equals(result.Defender.GetId()))
            {
                reservation.Defender.Apply(target.LogicClientAvatar, result.Defender, result.VillageAtAttackStart != null);
                MergeLoot(target, result);
                int now = TimeUtil.GetTimestamp();
                if (target.SaveTime == -1)
                    target.SaveTime = now;
                int elapsed = System.Math.Max(0, now - target.SaveTime);
                target.LogicClientHome.SetShieldDurationSeconds(result.RemainingShieldTime + elapsed);
                target.LogicClientHome.SetGuardDurationSeconds(result.RemainingGuardTime);
                GameAvatarManager.Save(target);
            }
        }

        private static void MergeLoot(GameAvatar target, RevengeDefenseMessage result)
        {
            if (result.ProducerTimers.Count == 0 && result.LootCartJSON == null)
                return;

            var home = target.LogicClientHome.GetCompressibleHomeJSON();
            CompressibleStringHelper.Uncompress(home);
            var village = JsonNode.Parse(home.Get());
            if (result.VillageAtAttackStart != null)
            {
                // A timer cannot exceed one production cycle. Save the advanced village
                // and its timestamp together so login never applies the old interval twice.
                // Only the original, private save contains the owner's pending rewards.
                var rewards = village["intermediate_storage"];
                ZLibHelper.DecompressInMySQLFormat(result.VillageAtAttackStart, out byte[] json);
                village = JsonNode.Parse(json);
                if (rewards != null)
                    village["intermediate_storage"] = rewards.DeepClone();

                foreach (var building in village["buildings"].AsArray())
                    if (building?["id"] is JsonValue id && result.ProducerTimers.TryGetValue((int)id, out int remaining))
                        building["res_time"] = remaining;
                if (target.LastPlayerSaveTime < 0)
                    target.LastPlayerSaveTime = target.SaveTime;
                target.SaveTime = result.AttackStartTime;
            }

            if (result.LootCartJSON != null)
            {
                var cart = JsonNode.Parse(result.LootCartJSON);
                var objects = (village["vobjs"] ??= new JsonArray()).AsArray();
                var existing = objects.FirstOrDefault(item => (int?)item?["data"] == (int)cart["data"]);
                if (existing == null)
                    objects.Add(cart);
                else
                    foreach (var item in cart.AsObject())
                        if (item.Key is "defg" or "defe" or "defde")
                            existing[item.Key] = item.Value.DeepClone();
            }

            home.Set(village.ToJsonString());
            CompressibleStringHelper.Compress(home);
        }

        private static void Fail(GameSession session, AttackHomeFailedMessage.Reason reason = AttackHomeFailedMessage.Reason.GENERIC, int seconds = 0)
        {
            var error = new AttackHomeFailedMessage();
            error.SetReason(reason);
            error.SetProtectionEndSeconds(seconds);
            session.SendPiranhaMessage(error, 1);
        }
    }
}
