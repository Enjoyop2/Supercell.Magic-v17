namespace Supercell.Magic.Servers.Capital.Network.Message
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Servers.Capital.Logic;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Capital;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Titan.Message;

    public sealed class CapitalMessageManager : ServerMessageManager
    {
        // A debug fixture can isolate request-driven settlement from the timer.
        public override Action Tick => Core.Settings.GamePlaySettings.CapitalRaidDebug &&
            Environment.GetEnvironmentVariable("MAGIC_TEST_MANUAL_RAID_SETTLEMENT") == "1" ? null : RaidWeekend.Tick;

        public override void OnReceiveCoreMessage(ServerCoreMessage message) { }
        public override void OnReceiveAccountMessage(ServerAccountMessage message) { }
        public override void OnReceiveRequestMessage(ServerRequestMessage message) { }

        public override void OnReceiveSessionMessage(ServerSessionMessage message)
        {
            if (message is not ForwardLogicRequestMessage request || request.AccountId == null)
                return;
            var input = LogicMagicMessageFactory.Instance.CreateMessageByType(request.MessageType);
            if (input == null || input.IsServerToClientMessage()) return;
            int sender = input.GetServiceNodeType() switch { 55 or 63 or 64 => 1, 9 => 9, 11 => 11, _ => -1 };
            if (request.SenderType != sender) return;
            try
            {
                input.GetByteStream().SetByteArray(request.MessageBytes, request.MessageLength);
                input.SetMessageVersion(request.MessageVersion);
                input.Decode();
                if (input.GetByteStream().GetOffset() != request.MessageLength) return;
                var updates = new List<PiranhaMessage>();
                var reply = Handle(request, input, updates);
                foreach (var update in updates) Reply(request.SessionId, update);
                if (reply != null) Reply(request.SessionId, reply);
            }
            catch (Exception error)
            {
                Logging.Warning($"Capital request {request.MessageType} failed: {error}");
                if (input is EditModeEndClientTurnMessage) Reply(request.SessionId, new ExitOwnAllianceDistrictMessage());
            }
        }

        private static PiranhaMessage Handle(ForwardLogicRequestMessage request, PiranhaMessage input, List<PiranhaMessage> updates)
        {
            var document = ServerCapital.Player(request.AccountId);
            var player = document?.LogicClientAvatar;
            if (player == null) return null;
            if (input is CapitalRaidAskSeasonResultsMessage && RaidWeekend.AwardedResults(player) is { } results)
                return results;
            var id = input switch
            {
                VisitAllianceDistrictMessage visit => visit.GetAllianceId(),
                CapitalRaidAskHistoryMessage history => history.GetAllianceId(),
                _ => player.GetAllianceId()
            };
            var clan = id == null ? null : ServerCapital.Clan(id);
            if (input is CapitalRaidAskSeasonResultsMessage && (clan == null || !clan.Members.ContainsKey(request.AccountId)))
                return new CapitalRaidAskSeasonResultsFailedMessage();
            if (clan == null)
                return input is VisitAllianceDistrictMessage ? new VisitAllianceDistrictFailedMessage() : new GoOwnAllianceDistrictFailedMessage();
            if (input is not (VisitAllianceDistrictMessage or CapitalRaidAskHistoryMessage))
            {
                if (!clan.Members.TryGetValue(request.AccountId, out var member))
                    return new GoOwnAllianceDistrictFailedMessage();
                player.SetAllianceRole(member.GetRole());
                player.SetAllianceExpLevel(clan.Header.GetExpLevel());
                if (!player.CanPlayCapital()) return new GoOwnAllianceDistrictFailedMessage();
            }

            if (input is CapitalRaidAttackDistrictMessage or CapitalRaidRequestLiveReplayMessage or CapitalRaidStopLiveReplayMessage)
            {
                SendMessage(request, ServerManager.GetDocumentSocket(9, request.AccountId));
                return null;
            }

            long opponent = 0;
            var result = CapitalStore.Write<PiranhaMessage>(id, (state, command) =>
            {
                state.UnlockDistricts();
                CapitalBalance.Apply(command, document);
                state.ApplyArmy(player);
                if (input is CapitalRaidSignupMessage)
                {
                    var response = RaidWeekend.Handle(state, command, clan, player, input, updates);
                    opponent = state.Raid?.Target?.Id ?? 0;
                    return response;
                }
                return input switch
                {
                    VisitAllianceDistrictMessage visit => DistrictSession.Visit(state, clan, player, visit.GetValue152()),
                    GoOwnAllianceDistrictMessage open => DistrictSession.Open(request.SessionId, state, clan, player, open),
                    EditModeEndClientTurnMessage turn => DistrictSession.Turn(request.SessionId, state, clan, player, turn),
                    PrioritizeAllianceCapitalUpgradeMessage priority => CapitalUpgrades.Prioritize(state, clan, player, priority),
                    DonateToAllianceCapitalUpgradeMessage donation => CapitalUpgrades.Donate(state, command, clan, player, donation, updates),
                    SaveCapitalArmyMessage save => CapitalUpgrades.SaveArmy(state, player, save),
                    HomeUpdateCapitalHousePartsMessage parts => CapitalUpgrades.Parts(state, clan, player, parts),
                    StartAllianceDistrictChallengeMessage => new StartAllianceDistrictChallengeFailedMessage(),
                    _ => RaidWeekend.Handle(state, command, clan, player, input, updates)
                };
            });
            if (result is CapitalRaidSeasonDataMessage or UpdateAllianceDistrictCapitalInfoMessage or UpdateAllianceDistrictCapitalHousePartsMessage ||
                result is DonateToAllianceCapitalUpgradeResultMessage donation && donation.GetValue168() == 0)
            {
                CapitalRouting.Notify(id);
                if (opponent != 0) CapitalRouting.Notify(opponent);
            }
            return result;
        }

        private static void Reply(long sessionId, PiranhaMessage reply)
        {
            reply.Encode();
            SendMessage(new ForwardLogicMessage
            {
                SessionId = sessionId, MessageType = reply.GetMessageType(), MessageVersion = (short)reply.GetMessageVersion(),
                MessageLength = reply.GetEncodingLength(), MessageBytes = reply.GetMessageBytes()
            }, ServerManager.GetProxySocket(sessionId));
        }
    }
}
