namespace Supercell.Magic.Servers.Chat.Logic
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Servers.Chat.Session;

    public class ChatInstance
    {
        private const int CAPACITY = 100;
        private readonly Dictionary<long, ChatSession> m_sessions;

        public ChatInstance()
        {
            this.m_sessions = new Dictionary<long, ChatSession>(ChatInstance.CAPACITY);
        }

        public void Add(ChatSession session)
        {
            if (this.IsFull())
                throw new Exception("ChatInstance.add: instance is full");
            this.m_sessions.Add(session.Id, session);
        }

        public void Remove(ChatSession session)
        {
            if (!this.m_sessions.Remove(session.Id))
                throw new Exception("ChatInstance.remove: session is not in instance");
        }

        public bool IsFull()
        {
            return this.m_sessions.Count >= ChatInstance.CAPACITY;
        }
    }
}
