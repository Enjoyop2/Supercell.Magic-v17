namespace Supercell.Magic.Servers.Core.Capital
{
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Session;
    using Supercell.Magic.Titan.Message;

    public static class CapitalRouting
    {
        public static void Notify(long clan)
        {
            ServerMessageManager.SendMessage(new Network.Message.Account.CapitalChangedMessage { AccountId = clan }, 11);
        }

        public static void Forward(ServerSession session, PiranhaMessage message)
        {
            ServerMessageManager.SendMessage(new ForwardLogicRequestMessage
            {
                SessionId = session.Id, AccountId = session.AccountId,
                MessageType = message.GetMessageType(), MessageVersion = (short)message.GetMessageVersion(),
                MessageLength = message.GetEncodingLength(), MessageBytes = message.GetMessageBytes()
            }, ServerManager.GetCapitalSocket());
        }
    }
}
