namespace Supercell.Magic.Servers.Game.Logic
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;

    // Owned by Game's message thread. Only a persisted village can release a troop.
    internal static class WarDonationDelivery
    {
        private static readonly Dictionary<GameAvatar, int> s_pending = new();

        internal static void Track(GameAvatar player)
        {
            if (player.WarPayments.Count > 0)
                s_pending[player] = 0;
        }

        internal static void Receive(GameAvatar player, GameStateCallbackMessage message)
        {
            foreach (var payment in message.WarPayments)
            {
                if (payment.AvatarId != (long)player.Id || payment.Level < 0 || payment.Token <= 0)
                    continue;

                // The first callback may have been lost along with its executed command IDs.
                // A repeated receipt can retire only the command bearing this reservation.
                for (int i = player.ServerCommands.Size() - 1; i >= 0; i--)
                {
                    if (player.ServerCommands[i] is LogicDonateAllianceWarUnitCommand command && (long)command.GetStreamId() == payment.Token)
                        player.ServerCommands.Remove(i);
                }

                if (player.RefundedWarDonations.Contains(payment.Token))
                {
                    // This fresh Home snapshot predates the reload and still includes the debit.
                    ApplyRefund(player.LogicClientAvatar, payment, 1);
                }
                else if (!player.WarPayments.Exists(p => p.Token == payment.Token))
                {
                    player.WarPayments.Add(payment);
                    Track(player);
                }
            }
        }

        private static void ApplyRefund(LogicClientAvatar avatar, WarDonationRequestMessage payment, int sign)
        {
            avatar.SetDiamonds(avatar.GetDiamonds() + sign * payment.Diamonds);
            avatar.SetFreeDiamonds(avatar.GetFreeDiamonds() + sign * payment.FreeDiamonds);
            if (payment.ResourceAmount != 0)
            {
                var resource = (LogicResourceData)LogicDataTables.GetDataById(payment.ResourceId);
                avatar.SetResourceCount(resource, avatar.GetResourceCount(resource) + sign * payment.ResourceAmount);
            }
            if (payment.Units != 0)
            {
                var unit = (LogicCharacterData)LogicDataTables.GetDataById(payment.UnitId);
                avatar.SetUnitCount(unit, avatar.GetUnitCount(unit) + sign * payment.Units);
            }
        }

        private static bool Save(GameAvatar player)
        {
            return ServerGame.GameDatabase.InsertOrUpdate(player.Id, ServerDocument.Save(player)).GetAwaiter().GetResult().Success;
        }

        private static void Complete(GameAvatar player, WarDonationRequestMessage payment, bool accepted)
        {
            if (!player.WarPayments.Remove(payment))
                return;

            if (!accepted)
            {
                ApplyRefund(player.LogicClientAvatar, payment, 1);
                player.RefundedWarDonations.Add(payment.Token);
            }
            if (!Save(player))
            {
                if (!accepted)
                {
                    ApplyRefund(player.LogicClientAvatar, payment, -1);
                    player.RefundedWarDonations.Remove(payment.Token);
                }
                player.WarPayments.Add(payment);
                return;
            }

            if (player.WarPayments.Count == 0)
                s_pending.Remove(player);

            var session = player.CurrentSession;
            if (session?.GameState is not GameHomeState)
                return;
            if (accepted)
                session.SendMessage(new WarPaymentAckMessage { Token = payment.Token }, 10);
            else
            {
                // Reload the saved balance on both Home and the native client.
                session.DestructGameState();
                session.LoadGameState(player.CreateHomeState());
            }
        }

        internal static void Tick()
        {
            if (s_pending.Count == 0)
                return;

            int now = TimeUtil.GetTimestamp();
            foreach (var (player, next) in s_pending.ToArray())
            {
                if (now < next)
                    continue;

                if (!Save(player))
                    continue;

                s_pending[player] = now + 4;
                foreach (var payment in player.WarPayments)
                {
                    ServerRequestManager.Create(payment, ServerManager.GetWarSocket(), 3, args =>
                    {
                        // A timeout leaves the persisted receipt queued. A definitive reply
                        // either accepted this token or found that its war is already closed.
                        if (args.ResponseMessage is not WarDonationResponseMessage reply || reply.SenderType != ServerCore.WAR)
                            return;
                        Complete(player, payment, reply.Success);
                    });
                }
            }
        }
    }
}
