namespace Supercell.Magic.Servers.Scoring.Network.Message
{
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Alliance.Capital;
    using Supercell.Magic.Logic.Message.League;
    using Supercell.Magic.Logic.Message.Scoring;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Scoring.Logic;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class ScoringMessageManager : ServerMessageManager
    {
        public override void OnReceiveAccountMessage(ServerAccountMessage message)
        {
            Logging.Warning("Scoring ignored misrouted " + message.GetMessageType());
        }

        public override void OnReceiveRequestMessage(ServerRequestMessage message)
        {
            Logging.Warning("Scoring ignored misrouted " + message.GetMessageType());
        }
        
        public override void OnReceiveSessionMessage(ServerSessionMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.FORWARD_LOGIC_REQUEST_MESSAGE:
                    ScoringMessageManager.OnForwardLogicRequestMessageReceived((ForwardLogicRequestMessage) message);
                    break;
            }
        }

        private static void OnForwardLogicRequestMessageReceived(ForwardLogicRequestMessage message)
        {
            PiranhaMessage logicMessage = LogicMagicMessageFactory.Instance.CreateMessageByType(message.MessageType);

            if (logicMessage == null || logicMessage.IsServerToClientMessage())
                return;

            logicMessage.GetByteStream().SetByteArray(message.MessageBytes, message.MessageLength);
            logicMessage.SetMessageVersion(message.MessageVersion);
            logicMessage.Decode();

            PiranhaMessage response = null;
            ScoringManager.ReadSnapshot(() => response = ScoringMessageManager.GetResponse(logicMessage, message.AccountId));

            if (response != null)
                ServerMessageManager.SendMessage(ScoringMessageManager.CreateForwardLogicMessage(response, message.SessionId),
                                                 ServerManager.GetProxySocket(message.SessionId));
        }

        private static PiranhaMessage GetResponse(PiranhaMessage message, LogicLong accountId)
        {
            switch (message)
            {
                case AskForWarLeagueRankingListMessage leagueRanking:
                    return WarLeagueRankings.Read(leagueRanking);
                case AskForAllianceCapitalRankingListMessage capital:
                    var board = new AllianceCapitalRankingListMessage();
                    board.SetValue152(capital.GetValue152());
                    board.SetAllianceCapitalRankingList(ScoringManager.GetCapitalRankings(accountId, capital.GetAllianceId(), capital.GetValue152()));
                    return board;
                case AskForAllianceRankingListMessage clans:
                    return ScoringMessageManager.GetAllianceRankings(clans, accountId);
                case AskForAvatarRankingListMessage players:
                    return ScoringMessageManager.GetAvatarRankings(players);
                case AskForAvatarLocalRankingListMessage local:
                    return ScoringMessageManager.GetLocalAvatarRankings(local.GetVillageType(), accountId);
                case AskForLastAvatarTournamentResultsMessage:
                    return ScoringMessageManager.LastResults(new LastAvatarTournamentResultsMessage(), ScoringManager.GetLastSeasonAvatarRankingList(TournamentPlayer(message, accountId)));
                case AskForLastAvatarDuelTournamentResultsMessage:
                    return ScoringMessageManager.LastResults(new LastAvatarDuelTournamentResultsMessage(), ScoringManager.GetLastSeasonAvatarDuelRankingList(TournamentPlayer(message, accountId)));
                case AskForLeagueMemberListMessage league:
                    LeagueMemberListMessage members = new LeagueMemberListMessage();
                    members.SetLeagueMemberList(ScoringManager.GetLeagueMemberList(accountId, league.GetLeagueInstanceId()));
                    members.SetNextEndTimeSeconds(ScoringManager.GetNextEndTimeSeconds());
                    return members;
                default:
                    return null;
            }
        }

        private static LogicLong TournamentPlayer(PiranhaMessage request, LogicLong fallback)
        {
            // Both native requests have setAvatarId, but no accessor for the server.
            var stream = request.GetByteStream();
            stream.ResetOffset();
            return stream.ReadBoolean() ? stream.ReadLong() : fallback;
        }

        private static PiranhaMessage LastResults<T>(PiranhaMessage response, LogicArrayList<T> results) where T : TournamentResultEntry
        {
            // The client only has getters for these replies. Write the server payload in the native order.
            ByteStream stream = response.GetByteStream();
            stream.WriteInt(results.Size());
            for (int i = 0; i < results.Size(); i++)
                results[i].Encode(stream);

            stream.WriteInt(ScoringManager.GetLastSeasonMonth());
            stream.WriteInt(ScoringManager.GetLastSeasonYear());
            return response;
        }

        private static PiranhaMessage GetAllianceRankings(AskForAllianceRankingListMessage message, LogicLong accountId)
        {
            int villageType = message.GetVillageType();
            LogicLong allianceId = message.RemoveAllianceId();

            if (message.GetLocalRankings())
            {
                AllianceLocalRankingListMessage local = new AllianceLocalRankingListMessage();
                local.SetAllianceRankingList(ScoringManager.GetLocalAllianceRankingList(villageType, accountId, allianceId));
                local.SetVillageType(villageType);
                return local;
            }

            AllianceRankingListMessage global = new AllianceRankingListMessage();
            global.SetAllianceRankingList(ScoringManager.GetAllianceRankingList(villageType, allianceId));
            global.SetDiamondPrizes(ScoringManager.GetDiamondPrizes());
            global.SetNextEndTimeSeconds(ScoringManager.GetNextEndTimeSeconds());
            global.SetVillageType(villageType);
            return global;
        }

        private static PiranhaMessage GetAvatarRankings(AskForAvatarRankingListMessage message)
        {
            LogicLong avatarId = message.RemoveAvatarId();
            if (message.GetVillageType() == 1)
            {
                AvatarDuelRankingListMessage builder = new AvatarDuelRankingListMessage();
                builder.SetAvatarDuelRankingList(ScoringManager.GetAvatarDuelRankingList(avatarId));
                builder.SetTournamentEndTimeSeconds(ScoringManager.GetNextEndTimeSeconds());
                builder.SetSeasonMonth(ScoringManager.GetSeasonMonth());
                builder.SetSeasonYear(ScoringManager.GetSeasonYear());
                builder.SetPreviousSeasonTopPlayers(ScoringManager.GetLastSeasonAvatarDuelRankingList(avatarId));
                builder.SetPrevSeasonMonth(ScoringManager.GetLastSeasonMonth());
                builder.SetPrevSeasonYear(ScoringManager.GetLastSeasonYear());
                return builder;
            }

            AvatarRankingListMessage home = new AvatarRankingListMessage();
            home.SetAvatarRankingList(ScoringManager.GetAvatarRankingList(avatarId));
            home.SetTournamentEndTimeSeconds(ScoringManager.GetNextEndTimeSeconds());
            home.SetSeasonMonth(ScoringManager.GetSeasonMonth());
            home.SetSeasonYear(ScoringManager.GetSeasonYear());
            home.SetPreviousSeasonTopPlayers(ScoringManager.GetLastSeasonAvatarRankingList(avatarId));
            home.SetPrevSeasonMonth(ScoringManager.GetLastSeasonMonth());
            home.SetPrevSeasonYear(ScoringManager.GetLastSeasonYear());
            return home;
        }

        private static PiranhaMessage GetLocalAvatarRankings(int villageType, LogicLong accountId)
        {
            if (villageType == 1)
            {
                AvatarDuelLocalRankingListMessage builder = new AvatarDuelLocalRankingListMessage();
                builder.SetAvatarRankingList(ScoringManager.GetLocalAvatarDuelRankingList(accountId));
                return builder;
            }

            AvatarLocalRankingListMessage home = new AvatarLocalRankingListMessage();
            home.SetAvatarRankingList(ScoringManager.GetLocalAvatarRankingList(accountId));
            return home;
        }

        private static ForwardLogicMessage CreateForwardLogicMessage(PiranhaMessage piranhaMessage, long sessionId)
        {
            if (piranhaMessage.GetEncodingLength() == 0)
                piranhaMessage.Encode();

            return new ForwardLogicMessage
            {
                SessionId = sessionId,
                MessageType = piranhaMessage.GetMessageType(),
                MessageVersion = (short)piranhaMessage.GetMessageVersion(),
                MessageLength = piranhaMessage.GetEncodingLength(),
                MessageBytes = piranhaMessage.GetMessageBytes()
            };
        }

        public override void OnReceiveCoreMessage(ServerCoreMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.SERVER_PERFORMANCE:
                    ServerMessageManager.SendMessage(new ServerPerformanceDataMessage(), message.Sender);
                    break;
                case ServerMessageType.SCORING_SYNC:
                    ScoringManager.OnScoringSyncMessageReceived((ScoringSyncMessage) message);
                    break;
            }
        }
    }
}