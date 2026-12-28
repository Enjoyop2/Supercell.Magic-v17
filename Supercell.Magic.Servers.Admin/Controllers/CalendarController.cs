namespace Supercell.Magic.Servers.Admin.Controllers
{
    using System.Linq;
    using System.Threading;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Supercell.Magic.Servers.Admin.Logic;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Sockets = Supercell.Magic.Servers.Core.Network.ServerManager;

    [ApiController, Route("api/admin/calendar")]
    public sealed class CalendarController : ControllerBase
    {
        private static readonly SemaphoreSlim Gate = new(1);

        [HttpGet]
        public object Get()
        {
            string json = CalendarEditor.Read();
            return new { json, version = CalendarEditor.Version(json), presets = CalendarPresets.All() };
        }

        [HttpPost("validate")]
        public IActionResult Validate(CalendarDraft draft)
        {
            var errors = CalendarEditor.Validate(draft.Json);
            return errors.Count > 0 ? BadRequest(new { errors }) : Ok(new { message = "Calendar is valid" });
        }

        [HttpPost]
        public async Task<IActionResult> Save(CalendarDraft draft)
        {
            var errors = CalendarEditor.Validate(draft.Json);
            if (errors.Count > 0) return BadRequest(new { errors });
            await Gate.WaitAsync();
            try
            {
                if (draft.Version != CalendarEditor.Version(CalendarEditor.Read()))
                    return Conflict(new { error = "The calendar changed. Refresh and merge your edits before saving." });
                CalendarEditor.Save(draft.Json);
                return Ok(new { version = CalendarEditor.Version(draft.Json), message = "Calendar saved" });
            }
            finally { Gate.Release(); }
        }

        [HttpPost("reload")]
        public async Task<IActionResult> Reload()
        {
            await Gate.WaitAsync();
            try
            {
                var errors = CalendarEditor.Validate(CalendarEditor.Read());
                if (errors.Count > 0) return BadRequest(new { errors });
                ResourceManager.ReloadCalendar();
                var peers = new[] { 9, 10, 11, ServerCore.WAR, ServerCore.CAPITAL }
                    .SelectMany(type => Enumerable.Range(0, Sockets.GetServerCount(type)).Select(id => Sockets.GetSocket(type, id))).ToArray();
                var replies = await Task.WhenAll(peers.Select(peer => Cluster.Send(peer,
                    new AdminRequestMessage { Operation = AdminOperation.ReloadCalendar })));
                int count = replies.Sum(r => r?.Count ?? 0);
                if (!peers.Any(p => p.ServerType == 9) || replies.Any(r => r?.Success != true))
                    return StatusCode(503, new { error = $"Sent to {count} players. Some services did not acknowledge the reload." });
                return Ok(new { count, message = $"Calendar reloaded for {count} online players" });
            }
            finally { Gate.Release(); }
        }
    }
}
