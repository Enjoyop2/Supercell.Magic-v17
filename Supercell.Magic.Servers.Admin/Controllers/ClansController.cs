namespace Supercell.Magic.Servers.Admin.Controllers
{
    using System.Linq;
    using System.Threading.Tasks;
    using Microsoft.AspNetCore.Mvc;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Admin.Logic;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Sockets = Supercell.Magic.Servers.Core.Network.ServerManager;

    [ApiController, Route("api/admin/clans")]
    public sealed class ClansController : ControllerBase
    {
        [HttpGet]
        public object List(string q = "", int offset = 0)
        {
            var rows = DirectoryStore.Search<AllianceDocument>(q, offset).ToList();
            return new { items = rows.Take(50).Select(c => DirectoryStore.Clan(c)), more = rows.Count > 50 };
        }

        [HttpGet("{id:long}")]
        public IActionResult Detail(long id)
        {
            var clan = DirectoryStore.Search<AllianceDocument>(null, 0, id).SingleOrDefault();
            return clan == null ? NotFound(new { error = "Clan not found." }) : Ok(DirectoryStore.Clan(clan, true));
        }

        [HttpPost("{id:long}")]
        public async Task<IActionResult> Edit(long id, ClanEdit edit)
        {
            if (id <= 0 || edit.Level < 0 || edit.Level > LogicDataTables.GetAllianceLevelCount() ||
                edit.Xp < 0 || edit.Level == 0 && edit.Xp == 0)
                return BadRequest(new { error = "Choose a valid level or award positive clan XP." });
            var reply = await Cluster.Send(Sockets.GetDocumentSocket(11, id), new AdminRequestMessage
                { Operation = AdminOperation.ClanProgress, Clan = id, Level = edit.Level, Experience = edit.Xp });
            if (reply == null) return StatusCode(503, new { error = "Stream did not respond. Refresh before retrying." });
            if (!reply.Success) return Conflict(new { error = reply.Count == 0 ? "Clan could not be saved." :
                "Clan saved. Reapply its level without XP to retry member sync." });
            return Ok(new { message = $"Clan synced at level {reply.Count}" });
        }
    }
}
