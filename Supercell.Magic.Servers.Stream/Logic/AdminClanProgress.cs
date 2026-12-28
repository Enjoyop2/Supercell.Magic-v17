namespace Supercell.Magic.Servers.Stream.Logic
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;

    internal static class AdminClanProgress
    {
        internal static void Apply(AdminRequestMessage request)
        {
            var response = new AdminResponseMessage();
            void Reply() => ServerRequestManager.SendResponse(response, request);
            int maximum = LogicDataTables.GetAllianceLevelCount();
            if (request.Operation != AdminOperation.ClanProgress || request.Level < 0 || request.Level > maximum ||
                request.Experience < 0 || !AllianceManager.TryGet(request.Clan, out var clan))
            {
                Reply();
                return;
            }

            var header = clan.Header;
            int previous = header.GetExpLevel(), points = header.GetExpPoints();
            int level = request.Level == 0 ? Math.Max(1, previous) : request.Level;
            long xp = (level == previous ? points : 0L) + request.Experience;
            while (level < maximum)
            {
                int cost = LogicDataTables.GetAllianceLevel(level).GetExpPoints();
                if (cost <= 0 || xp < cost) break;
                xp -= cost;
                level++;
            }
            header.SetExpPoints((int)Math.Min(int.MaxValue, xp));
            header.SetExpLevel(level);
            if (!ServerStream.AllianceDatabase.InsertOrUpdate(clan.Id, ServerDocument.Save(clan)).GetAwaiter().GetResult().Success)
            {
                header.SetExpLevel(previous);
                header.SetExpPoints(points);
                Reply();
                return;
            }

            clan.SendPiranhaMessage(clan.GetAllianceFulEntryUpdateMessage(), 1);
            response.Count = level;
            response.Success = true;
            int remaining = clan.Members.Count;
            if (remaining == 0) Reply();
            // Reapplying the same level can repair an interrupted member sync without awarding XP twice.
            foreach (long member in clan.Members.Keys)
            {
                var game = ServerManager.GetDocumentSocket(9, member);
                ServerRequestManager.Create(new AdminRequestMessage
                {
                    Operation = AdminOperation.MemberLevel, Player = member, Clan = request.Clan, Level = level
                }, game, 3, args =>
                {
                    lock (response)
                    {
                        response.Success &= args.ResponseMessage is AdminResponseMessage { Success: true } ack && ack.Sender == game;
                        if (--remaining == 0) Reply();
                    }
                });
            }
        }
    }
}
