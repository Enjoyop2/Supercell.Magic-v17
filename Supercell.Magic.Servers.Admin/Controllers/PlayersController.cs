namespace Supercell.Magic.Servers.Admin.Controllers
{
    using System;
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Supercell.Magic.Servers.Admin.Logic;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Sockets = Supercell.Magic.Servers.Core.Network.ServerManager;

    [ApiController, Route("api/admin")]
    public sealed class PlayersController : ControllerBase
    {
        [HttpGet("catalog")]
        public object Catalog() => NativeDelivery.Catalog();

        [HttpGet("players")]
        public async Task<object> Players(string q = "", int offset = 0)
        {
            var online = await Cluster.Online();
            var rows = DirectoryStore.Search<GameDocument>(q, offset).ToList();
            return new { items = rows.Take(50).Select(p => DirectoryStore.Player(p, online)), more = rows.Count > 50 };
        }

        [HttpGet("players/{id:long}")]
        public async Task<IActionResult> Player(long id)
        {
            var row = DirectoryStore.Search<GameDocument>(null, 0, id).SingleOrDefault();
            if (row == null) return NotFound(new { error = "Player not found." });
            var account = await ServerAdmin.AccountDatabase.Get(id);
            return Ok(new
            {
                player = DirectoryStore.Player(row, await Cluster.Online(), true),
                banned = account.Success && ServerDocument.Load<AccountDocument>(account.Value).State == AccountState.BANNED
            });
        }

        [HttpPost("players/{id:long}/deliver")]
        public async Task<IActionResult> Deliver(long id, Delivery delivery)
        {
            if (id <= 0) return BadRequest(new { error = "Invalid player ID." });
            AdminResponseMessage reply;
            if (delivery.Kind == "kick")
            {
                reply = await Cluster.Send(Sockets.GetDocumentSocket(9, id), new AdminRequestMessage
                    { Operation = AdminOperation.Kick, Player = id });
                if (reply?.Success == true)
                    return reply.Count == 1 ? Ok(new { message = "Session disconnected" }) : Conflict(new { error = "Player is offline." });
            }
            else
            {
                try
                {
                    reply = await Cluster.Deliver(new GameAllowServerCommandMessage
                        { AccountId = id, ServerCommand = NativeDelivery.Create(delivery) });
                }
                catch (ArgumentException e) { return BadRequest(new { error = e.Message }); }
            }

            if (reply == null) return StatusCode(503, new { error = "No Game acknowledgement. Check the player before retrying." });
            if (!reply.Success) return Conflict(new { error = "Check the player, account state and balance limits. No change was saved." });
            return Ok(new
            {
                live = reply.Live, gemDelta = reply.Count,
                message = reply.Live ? "Delivered live to online player" : "Queued for next login"
            });
        }
    }
}
