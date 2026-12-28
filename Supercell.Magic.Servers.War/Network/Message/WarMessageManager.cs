namespace Supercell.Magic.Servers.War.Network.Message
{
    using System;
    using System.Linq;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.War.Logic;
    using Supercell.Magic.Titan.Message;

    public sealed class WarMessageManager : ServerMessageManager
    {
        public override Action Tick => WarTicker.Tick;

        public override void OnReceiveCoreMessage(ServerCoreMessage message)
        {
        }

        public override void OnReceiveAccountMessage(ServerAccountMessage message)
        {
            switch (message)
            {
                case WarLeagueUpdateMessage league when league.SenderType == 11 && league.Player != 0:
                    WarTicker.SendLeague(league.AccountId, TimeUtil.GetTimestamp(), league.Player);
                    break;
                case WarLeagueUpdateMessage receipt when receipt.SenderType == 11 && receipt.Version > 0:
                    WarTicker.Acknowledge(receipt);
                    break;
                case AllianceWarActionMessage action when action.SenderType == 11:
                    WarCoordinator.Receive(action);
                    break;
                case WarInvitationMessage invitation:
                    WarInvitation.Receive(invitation);
                    break;
                case WarClanUpdateAckMessage update:
                    WarTicker.Acknowledge(update);
                    break;
                case WarRewardAckMessage reward:
                    WarTicker.Acknowledge(reward);
                    break;
            }
        }

        public override void OnReceiveRequestMessage(ServerRequestMessage message)
        {
            switch (message)
            {
                case WarBattleRequestMessage battle:
                    WarBattle.Receive(battle);
                    break;
                case WarAttackUpdateRequestMessage attack:
                    WarBattle.Receive(attack);
                    break;
                case WarDonationRequestMessage payment:
                    var store = ServerWar.Wars;
                    var war = store.Preparation(payment.ClanId) ?? store.Find(payment.ClanId);
                    var result = new WarDonationResponseMessage();
                    if (war != null && payment.SenderType == 10 && payment.Level == WarDonationRequestMessage.CHECK)
                    {
                        // Checking before advertising a command never grants the troop.
                        int now = TimeUtil.GetTimestamp();
                        var target = war.Teams.FirstOrDefault(t => t.ClanId == payment.ClanId);
                        var pending = target?.Members.SelectMany(m => m.Reservations).FirstOrDefault(d =>
                            d.DonorId == payment.AvatarId && d.Token == payment.Token && d.UnitId == payment.UnitId);
                        if (war.InPreparation(now) && pending != null && pending.Expires > now)
                        {
                            result.Expires = Math.Min(pending.Expires, war.BattleTime);
                            result.Success = true;
                        }
                    }
                    else if (war != null && payment.SenderType == 10 && payment.Level == WarDonationRequestMessage.CANCEL)
                        result.Success = store.ConfirmDonation(war.Id, payment.ClanId, payment.AvatarId, payment.Token, payment.UnitId, null);
                    else if (payment.SenderType == 9 && payment.Level >= 0 && payment.PaidAt > 0)
                    {
                        result.Success = store.WasDelivered(payment.ClanId, payment.AvatarId, payment.Token, payment.UnitId);
                        if (!result.Success && war != null)
                        {
                            // Wars created before the receipt table still carry the token in their castle.
                            result.Success = war.Teams.Where(t => t.ClanId == payment.ClanId).SelectMany(t => t.Members)
                                .SelectMany(m => m.Donations).Any(d => d.DonorId == payment.AvatarId && d.Token == payment.Token && d.UnitId == payment.UnitId)
                                || store.ConfirmDonation(war.Id, payment.ClanId, payment.AvatarId, payment.Token, payment.UnitId, payment.Level, payment.PaidAt);
                        }
                    }
                    ServerRequestManager.SendResponse(result, payment);
                    break;
            }
        }

        public override void OnReceiveSessionMessage(ServerSessionMessage message)
        {
            if (message is not ForwardLogicRequestMessage request || request.SenderType != 1 || request.AccountId == null)
                return;

            switch (request.MessageType)
            {
                case AllianceWarVisitMessage.MESSAGE_TYPE:
                case AllianceWarAttackAvatarMessage.MESSAGE_TYPE:
                case AllianceWarRequestLiveReplayMessage.MESSAGE_TYPE:
                case AllianceWarStopLiveReplayMessage.MESSAGE_TYPE:
                    WarBattle.Receive(request);
                    return;
            }

            PiranhaMessage input = LogicMagicMessageFactory.Instance.CreateMessageByType(request.MessageType);
            if (input == null || input.IsServerToClientMessage())
                return;

            input.GetByteStream().SetByteArray(request.MessageBytes, request.MessageLength);
            input.SetMessageVersion(request.MessageVersion);
            input.Decode();
            var clan = input is AskForAllianceWarHistoryMessage ? null : ServerWar.GetPlayerClan(request.AccountId);
            var reply = WarRequests.Handle(ServerWar.Wars, clan, request.AccountId, input, TimeUtil.GetTimestamp());
            if (reply == null)
                return;

            reply.Encode();
            SendMessage(new ForwardLogicMessage
            {
                SessionId = request.SessionId,
                MessageType = reply.GetMessageType(),
                MessageVersion = (short)reply.GetMessageVersion(),
                MessageLength = reply.GetEncodingLength(),
                MessageBytes = reply.GetMessageBytes()
            }, ServerManager.GetProxySocket(request.SessionId));
        }
    }
}
