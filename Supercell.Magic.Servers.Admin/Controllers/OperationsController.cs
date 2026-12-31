namespace Supercell.Magic.Servers.Admin.Controllers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Supercell.Magic.Servers.Admin.Logic;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Util;

    [ApiController, Route("api/admin")]
    public sealed class OperationsController : ControllerBase
    {
        private static string reason;

        [HttpGet("dashboard")]
        public async Task<object> Dashboard()
        {
            var online = await Cluster.Online();
            return new
            {
                status = ServerStatus.Status == ServerStatusType.SHUTDOWN_STARTED ? "SHUTDOWN" : ServerStatus.Status.ToString(),
                reason = ServerStatus.Status == ServerStatusType.NORMAL ? null : reason,
                seconds = Math.Max(0, ServerStatus.Time - TimeUtil.GetTimestamp()),
                nodes = ServerManager.Nodes(), online = online?.Count,
                players = DirectoryStore.Count("magic-players", "account"), clans = DirectoryStore.Count("magic-alliances", "data"),
                connected = online?.Select(id => DirectoryStore.Search<GameDocument>(null, 0, id).SingleOrDefault())
                    .Where(p => p != null).Select(p => DirectoryStore.Player(p, online))
            };
        }

        [HttpGet("logs")]
        public object Logs(string service = "", string severity = "", string q = "") =>
            ServiceLogs.Tail(service ?? "", severity ?? "", q ?? "");

        [HttpPost("maintenance")]
        public async Task<IActionResult> Maintenance(MaintenanceAction input)
        {
            switch (input.Action)
            {
                case "start" when input.Seconds is >= 0 and <= 86400 && input.Reason?.Length <= 200 &&
                                       !string.IsNullOrWhiteSpace(input.Reason) && !input.Reason.Any(char.IsControl):
                    if (ServerStatus.Status != ServerStatusType.NORMAL)
                        return Conflict(new { error = "Maintenance already scheduled." });
                    reason = input.Reason.Trim();
                    if (input.Seconds == 0) ServerStatus.SetStatus(ServerStatusType.MAINTENANCE, 0, 0);
                    else ServerStatus.SetStatus(ServerStatusType.SHUTDOWN_STARTED, TimeUtil.GetTimestamp() + input.Seconds, 0);
                    Console.WriteLine($"[Info] Maintenance in {input.Seconds}s — {reason}");
                    return Ok(new { message = input.Seconds == 0 ? "Maintenance started" : "Shutdown scheduled" });
                case "end":
                    ServerStatus.SetStatus(ServerStatusType.NORMAL, 0, 0);
                    Console.WriteLine("[Info] Maintenance ended");
                    return Ok(new { message = "Normal service restored" });
                case "kickAll":
                    var replies = await Cluster.Games(AdminOperation.KickAll);
                    if (replies.Length == 0 || replies.Any(r => r?.Success != true))
                        return StatusCode(503, new { error = "Some Game nodes did not acknowledge. Refresh the online list." });
                    return Ok(new { message = $"Disconnected {replies.Sum(r => r.Count)} players" });
                default:
                    return BadRequest(new { error = "Check the action, reason (1–200 characters) and countdown (0–86400 seconds)." });
            }
        }
    }
}
