namespace Supercell.Magic.Servers.Admin.Logic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Sockets = Supercell.Magic.Servers.Core.Network.ServerManager;

    internal static class Cluster
    {
        internal static Task<AdminResponseMessage> Send(ServerSocket socket, AdminRequestMessage request) =>
            Await(socket, callback => ServerRequestManager.Create(request, socket, 5, callback));

        internal static Task<AdminResponseMessage> Deliver(GameAllowServerCommandMessage message)
        {
            var socket = Sockets.GetDocumentSocket(9, message.AccountId);
            return Await(socket, callback => ServerRequestManager.Deliver(message, socket, callback));
        }

        private static Task<AdminResponseMessage> Await(ServerSocket socket, Action<ServerRequestArgs.CompleteHandler> start)
        {
            if (socket == null) return Task.FromResult<AdminResponseMessage>(null);
            var task = new TaskCompletionSource<AdminResponseMessage>(TaskCreationOptions.RunContinuationsAsynchronously);
            start(args => task.TrySetResult(args.ResponseMessage is AdminResponseMessage reply && reply.Sender == socket ? reply : null));
            return task.Task;
        }

        internal static Task<AdminResponseMessage[]> Games(AdminOperation operation) =>
            Task.WhenAll(Enumerable.Range(0, Sockets.GetServerCount(9))
                .Select(id => Send(Sockets.GetSocket(9, id), new AdminRequestMessage { Operation = operation })));

        internal static async Task<HashSet<long>> Online()
        {
            var replies = await Games(AdminOperation.Presence);
            return replies.Any(r => r?.Success != true) || replies.Length == 0
                ? null : replies.SelectMany(r => r.Players).ToHashSet();
        }
    }
}
