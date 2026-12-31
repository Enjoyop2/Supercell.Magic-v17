namespace Supercell.Magic.Servers.War.Logic
{
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Request;

    public static class WarReplayDelivery
    {
        public const int REQUEST_TIMEOUT = 5;

        public static void Send(WarStore store, long warId, long liveReplayId, string json)
        {
            ServerSocket stream = ServerManager.GetNextSocket(11);
            if (stream == null)
                return;

            ServerRequestManager.Create(new CreateReplayStreamRequestMessage
            {
                WarId = warId, LiveReplayId = liveReplayId, JSON = json
            }, stream, REQUEST_TIMEOUT, args =>
            {
                if (args.ResponseMessage is CreateReplayStreamResponseMessage { Success: true } response)
                    store.AttachReplay(warId, liveReplayId, response.Id);
            });
        }

        public static void Retry(WarStore store, int now)
        {
            foreach (var pending in store.PendingReplays(now))
                Send(store, pending.WarId, pending.LiveReplayId, pending.Json);
        }
    }
}
