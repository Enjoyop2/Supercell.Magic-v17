using System;
using System.Collections.Generic;

using Supercell.Magic.Servers.Chat.Session;

namespace Supercell.Magic.Servers.Chat.Logic
{
	public class ChatInstance
	{
		private const int CAPACITY = 100;
		private readonly Dictionary<long, ChatSession> m_sessions;

		public ChatInstance()
		{
			m_sessions = new Dictionary<long, ChatSession>(ChatInstance.CAPACITY);
		}

		public void Add(ChatSession session)
		{
			if (IsFull())
				throw new Exception("ChatInstance.add: instance is full");
			m_sessions.Add(session.Id, session);
		}

		public void Remove(ChatSession session)
		{
			if (!m_sessions.Remove(session.Id))
				throw new Exception("ChatInstance.remove: session is not in instance");
		}

		public bool IsFull()
		{
			return m_sessions.Count >= ChatInstance.CAPACITY;
		}
	}
}