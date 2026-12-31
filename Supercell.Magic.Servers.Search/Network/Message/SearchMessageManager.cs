namespace Supercell.Magic.Servers.Search.Network.Message
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Avatar;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Search.Logic;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class SearchMessageManager : ServerMessageManager
    {
        public override void OnReceiveAccountMessage(ServerAccountMessage message)
        {
            throw new NotSupportedException();
        }

        public override void OnReceiveRequestMessage(ServerRequestMessage message)
        {
            throw new NotSupportedException();
        }
        
        public override void OnReceiveSessionMessage(ServerSessionMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.FORWARD_LOGIC_REQUEST_MESSAGE:
                    SearchMessageManager.OnForwardLogicRequestMessageReceived((ForwardLogicRequestMessage) message);
                    break;
                case ServerMessageType.SEND_ALLIANCE_BOOKMARKS_FULL_DATA_TO_CLIENT:
                    SearchMessageManager.OnSendAllianceBookmarksFullDataToClientMessageReceived((SendAllianceBookmarksFullDataToClientMessage) message);
                    break;
            }
        }

        private static void OnForwardLogicRequestMessageReceived(ForwardLogicRequestMessage message)
        {
            PiranhaMessage logicMessage = LogicMagicMessageFactory.Instance.CreateMessageByType(message.MessageType);

            if (logicMessage == null)
                throw new Exception("logicMessage should not be NULL!");

            logicMessage.GetByteStream().SetByteArray(message.MessageBytes, message.MessageLength);
            logicMessage.SetMessageVersion(message.MessageVersion);
            logicMessage.Decode();

            if (!logicMessage.IsServerToClientMessage())
            {
                switch (logicMessage.GetMessageType())
                {
                    case AskForSuggestedAllianceMembersMessage.MESSAGE_TYPE:
                        var suggestions = SearchManager.SuggestMembers(message.AccountId, (AskForSuggestedAllianceMembersMessage)logicMessage);
                        SendMessage(CreateForwardLogicMessage(suggestions, message.SessionId), ServerManager.GetProxySocket(message.SessionId));
                        break;

                    case AskForJoinableAlliancesListMessage.MESSAGE_TYPE:
                        ServerRequestManager.Create(new AvatarRequestMessage
                        {
                            AccountId = message.AccountId
                        }, ServerManager.GetDocumentSocket(9, message.AccountId), 5).OnComplete = args =>
                        {
                            SearchMessageManager.OnAvatarResponseMessageReceivedForJoinableAlliancesList(message, args);
                        };

                        break;

                    case SearchForAllianceByIdMessage.MESSAGE_TYPE:
                        SearchById(((SearchForAllianceByIdMessage)logicMessage).GetAllianceId(), message.SessionId);
                        break;
                    case SearchAlliancesMessage.MESSAGE_TYPE:
                        SearchMessageManager.OnSearchAlliancesMessageReceived((SearchAlliancesMessage) logicMessage, message);
                        break;
                }
            }
        }

        private static async void OnAvatarResponseMessageReceivedForJoinableAlliancesList(ForwardLogicRequestMessage requestMessage, ServerRequestArgs args)
        {
            int score = 0;
            int duelScore = 0;
            int townHallLevel = 1;

            if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
            {
                AvatarResponseMessage responseMessage = (AvatarResponseMessage)args.ResponseMessage;

                score = responseMessage.LogicClientAvatar.GetScore();
                duelScore = responseMessage.LogicClientAvatar.GetBuilderBaseTrophies();
                townHallLevel = responseMessage.LogicClientAvatar.GetTownHallLevel();
            }

            JoinableAllianceListMessage joinableAllianceListMessage = new JoinableAllianceListMessage();
            joinableAllianceListMessage.SetJoinableAlliances(await SearchManager.GetJoinableAlliancesList(score, duelScore, townHallLevel));
            ServerMessageManager.SendMessage(SearchMessageManager.CreateForwardLogicMessage(joinableAllianceListMessage, requestMessage.SessionId),
                                             ServerManager.GetProxySocket(requestMessage.SessionId));
        }

        private static async void SearchById(LogicLong id, long sessionId)
        {
            var ids = new LogicArrayList<LogicLong>();
            if (id != null)
                ids.Add(id);
            var response = new AllianceListMessage();
            response.SetAlliances(await SearchManager.GetAllianceHeaderList(ids));
            response.SetFriendsAllianceIds(new LogicArrayList<LogicLong>());
            response.SetSearchString(string.Empty);
            SendMessage(CreateForwardLogicMessage(response, sessionId), ServerManager.GetProxySocket(sessionId));
        }

        private static async void OnSearchAlliancesMessageReceived(SearchAlliancesMessage message, ForwardLogicRequestMessage requestMessage)
        {
            if (message.GetFindOnlyJoinableClans())
            {
                ServerRequestManager.Create(new AvatarRequestMessage
                {
                    AccountId = requestMessage.AccountId
                }, ServerManager.GetDocumentSocket(9, requestMessage.AccountId), 5).OnComplete = async args =>
                {
                    LogicClientAvatar playerAvatar = null;

                    if (args.ErrorCode == ServerRequestError.Success && args.ResponseMessage.Success)
                        playerAvatar = ((AvatarResponseMessage) args.ResponseMessage).LogicClientAvatar;

                    AllianceListMessage allianceListMessage = new AllianceListMessage();

                    allianceListMessage.SetAlliances(await SearchManager.SearchAlliances(message, playerAvatar));
                    allianceListMessage.SetFriendsAllianceIds(new LogicArrayList<LogicLong>());
                    allianceListMessage.SetSearchString(message.GetSearchString());

                    ServerMessageManager.SendMessage(SearchMessageManager.CreateForwardLogicMessage(allianceListMessage, requestMessage.SessionId),
                                                     ServerManager.GetProxySocket(requestMessage.SessionId));
                };
            }
            else
            {
                AllianceListMessage allianceListMessage = new AllianceListMessage();

                allianceListMessage.SetAlliances(await SearchManager.SearchAlliances(message, null));
                allianceListMessage.SetFriendsAllianceIds(new LogicArrayList<LogicLong>());
                allianceListMessage.SetSearchString(message.GetSearchString());

                ServerMessageManager.SendMessage(SearchMessageManager.CreateForwardLogicMessage(allianceListMessage, requestMessage.SessionId),
                                                 ServerManager.GetProxySocket(requestMessage.SessionId));
            }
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

        private static async void OnSendAllianceBookmarksFullDataToClientMessageReceived(SendAllianceBookmarksFullDataToClientMessage message)
        {
            AllianceBookmarksFullDataMessage allianceBookmarksFullDataMessage = new AllianceBookmarksFullDataMessage();
            allianceBookmarksFullDataMessage.SetBookmarks(await SearchManager.GetAllianceHeaderList(message.AllianceIds));
            ServerMessageManager.SendMessage(SearchMessageManager.CreateForwardLogicMessage(allianceBookmarksFullDataMessage, message.SessionId), ServerManager.GetProxySocket(message.SessionId));
        }

        public override void OnReceiveCoreMessage(ServerCoreMessage message)
        {
            switch (message.GetMessageType())
            {
                case ServerMessageType.SERVER_PERFORMANCE:
                    ServerMessageManager.SendMessage(new ServerPerformanceDataMessage(), message.Sender);
                    break;
            }
        }
    }
}