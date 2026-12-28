namespace Supercell.Magic.Servers.Core.War
{
    using System;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;

    /// <summary>Keep retrying unacknowledged updates across a War restart. Retries keep their original event time.</summary>
    public static class WarAttackDelivery
    {
        public static void Abort(long warId, long replayId, long clanId = 0)
        {
            Send(new WarAttackUpdateRequestMessage
            {
                Action = WarAttackUpdateRequestMessage.ABORT, WarId = warId, LiveReplayId = replayId,
                ClanId = clanId, Timestamp = TimeUtil.GetTimestamp()
            });
        }

        public static void Send(WarAttackUpdateRequestMessage update, Action<bool> onReply = null)
        {
            ServerRequestManager.Create(update, ServerManager.GetWarSocket(), 3, args =>
            {
                if (args.ResponseMessage is WarAttackUpdateResponseMessage reply && reply.SenderType == ServerCore.WAR)
                {
                    if (!reply.Success)
                        Logging.Warning($"War {update.WarId} rejected attack update {update.Action} for {update.LiveReplayId}.");
                    onReply?.Invoke(reply.Success);
                }
                else if (update.Action == WarAttackUpdateRequestMessage.FINISH || TimeUtil.GetTimestamp() - update.Timestamp < 300)
                    Send(update, onReply);
                else
                    Logging.Warning($"War {update.WarId} did not acknowledge attack update {update.Action} for {update.LiveReplayId}.");
            });
        }
    }
}
