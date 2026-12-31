namespace Supercell.Magic.Servers.Core.Network.Request
{
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.Threading;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;

    public static class ServerRequestManager
    {
        private static ConcurrentDictionary<long, ServerRequestArgs> m_requests;
        private static Thread m_thread;

        private static bool m_started;
        private static long m_counters;

        public static void Init()
        {
            ServerRequestManager.m_started = true;
            ServerRequestManager.m_requests = new ConcurrentDictionary<long, ServerRequestArgs>();
            ServerRequestManager.m_thread = new Thread(ServerRequestManager.Update);
            ServerRequestManager.m_thread.Start();
        }

        private static void Update()
        {
            while (ServerRequestManager.m_started)
            {
                DateTime timeUtc = DateTime.UtcNow;

                foreach (KeyValuePair<long, ServerRequestArgs> request in ServerRequestManager.m_requests)
                {
                    if (timeUtc > request.Value.ExpireTime && ServerRequestManager.m_requests.TryRemove(request.Key, out _))
                        request.Value.Abort();
                }

                Thread.Sleep(500);
            }
        }

        public static ServerRequestArgs Create(ServerRequestMessage message, ServerSocket socket, int timeout = 30, ServerRequestArgs.CompleteHandler onComplete = null)
        {
            return Register(message, socket, timeout, onComplete, id => message.RequestId = id);
        }

        public static void Deliver(GameAllowServerCommandMessage message, ServerSocket socket, ServerRequestArgs.CompleteHandler onComplete)
        {
            Register(message, socket, 5, onComplete, id => message.AdminRequestId = id);
        }

        public static void Acknowledge(GameAllowServerCommandMessage message, AdminResponseMessage response)
        {
            response.RequestId = message.AdminRequestId;
            ServerMessaging.Send(response, message.Sender);
        }

        private static ServerRequestArgs Register(ServerMessage message, ServerSocket socket, int timeout,
            ServerRequestArgs.CompleteHandler onComplete, Action<long> assignId)
        {
            ServerRequestArgs request = new ServerRequestArgs(timeout);
            if (onComplete != null)
                request.OnComplete = onComplete;
            long requestId = Interlocked.Increment(ref ServerRequestManager.m_counters);
            assignId(requestId);

            if (!ServerRequestManager.m_requests.TryAdd(requestId, request))
                throw new Exception("Unable to add new message");
            ServerMessaging.Send(message, socket);

            return request;
        }

        public static void SendResponse(ServerResponseMessage response, ServerRequestMessage request)
        {
            response.RequestId = request.RequestId;
            ServerMessaging.Send(response, ServerManager.GetSocket(request.SenderType, request.SenderId));
        }

        internal static void ResponseReceived(ServerResponseMessage response)
        {
            if (ServerRequestManager.m_requests.TryRemove(response.RequestId, out ServerRequestArgs request))
            {
                request.SetResponseMessage(response);
            }
        }
    }
}