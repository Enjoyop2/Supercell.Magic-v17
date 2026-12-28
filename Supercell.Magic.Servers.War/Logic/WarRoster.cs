namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using System.Linq;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Util;

    public static class WarRoster
    {
        public static WarTeam Create(AllianceDocument clan, long[] included, long[] excluded, bool friendly, int leagueSize = 0)
        {
            if (included.Distinct().Count() != included.Length || included.Intersect(excluded).Any() ||
                included.Any(id => !clan.Members.ContainsKey(id)))
                return null;

            var ids = included.Length == 0 ? clan.Members.Keys.Except(excluded).ToArray() : included;
            if (leagueSize > 0 ? ids.Length < leagueSize || ids.Length > 50 : !LogicWarData.IsValidWarSize(ids.Length, false, friendly))
                return null;

            WarTeam team = new WarTeam
            {
                ClanId = clan.Id, Name = clan.Header.GetAllianceName(), Badge = clan.Header.GetAllianceBadgeInfo(),
                Level = Math.Max(1, clan.Header.GetExpLevel())
            };
            DocumentDatabase games = new DocumentDatabase("magic-players", "game");
            foreach (long id in ids)
            {
                var member = clan.Members[id];
                if (leagueSize > 0 ? member.HasWarLeagueCooldown() : friendly ? member.GetFriendlyWarCooldownSecondsLeft() > 0 : member.GetWarCooldownSecondsLeft() > 0)
                    return null;

                var result = games.Get(member.GetAvatarId()).GetAwaiter().GetResult();
                if (!result.Success)
                    return null;
                GameDocument game = ServerDocument.Load<GameDocument>(result.Value);
                LogicClientAvatar avatar = game.LogicClientAvatar;
                if ((long)game.Id != id || !avatar.IsInAlliance() || (long)avatar.GetAllianceId() != team.ClanId)
                    return null;

                team.Members.Add(new WarParticipant
                {
                    AvatarId = id, ClanId = team.ClanId, Name = member.GetName(),
                    TownHallLevel = avatar.GetTownHallLevel(), CastleLevel = avatar.GetAllianceCastleLevel(),
                    CastleCapacity = avatar.GetAllianceCastleTotalCapacity(), Snapshot = result.Value, Strength = Strength(game)
                });
            }
            team.Members = team.Members.OrderByDescending(m => m.Strength).ThenByDescending(m => m.TownHallLevel).ThenBy(m => m.AvatarId).ToList();
            return team;
        }

        private static int Strength(GameDocument game)
        {
            // First-level unlocks come from buildings in the frozen village, not upgrade slots.
            var home = game.LogicClientHome;
            home.GetGlobalsJSON().Set(ResourceManager.SERVER_SAVE_FILE_GLOBAL);
            home.GetEventsJSON().Set(ResourceManager.SERVER_SAVE_FILE_CALENDAR);
            CompressibleStringHelper.Uncompress(home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(home.GetGlobalsJSON());
            CompressibleStringHelper.Uncompress(home.GetEventsJSON());

            var visit = new LogicGameMode();
            try
            {
                // Visiting refreshes the owner's hero states. Keep the roster's saved unlocks
                // while using the visit's buildings and capacities to evaluate them.
                var owner = LogicClientAvatar.GetDefaultAvatar();
                owner.ParseJson(game.LogicClientAvatar.CreateJson());
                visit.LoadVisitState(home, owner, LogicClientAvatar.GetDefaultAvatar(), 0, 0, TimeUtil.GetTimestamp());
                game.LogicClientAvatar.SetLevel(visit.GetLevel());
                return game.LogicClientAvatar.CalculateStrength(0);
            }
            finally
            {
                visit.Destruct();
            }
        }
    }
}
