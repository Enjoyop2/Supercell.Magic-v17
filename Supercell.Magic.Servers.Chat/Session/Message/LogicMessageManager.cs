namespace Supercell.Magic.Servers.Chat.Session.Message
{
    using Supercell.Magic.Servers.Chat.Session;
    using Supercell.Magic.Titan.Message;

    public class LogicMessageManager
    {
        private readonly ChatSession m_session;

        public LogicMessageManager(ChatSession session)
        {
            this.m_session = session;
        }

        public void ReceiveMessage(PiranhaMessage message)
        {
            // Global chat messages (SendGlobalChatLineMessage / GlobalChatLineMessage) were removed in v17.360.13.
        }
    }
}
