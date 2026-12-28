namespace Supercell.Magic.Servers.Home.Logic.Mode
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    internal static class LegendDefense
    {
        // Work on the saved copy. A Legend defense never replaces the player's active village.
        internal static (LogicClientHome, LogicClientAvatar) Snapshot(LogicClientHome village, LogicClientAvatar owner, int now)
        {
            var mode = new LogicGameMode();
            owner.SetChangeListener(new ServerTimeAvatarChangeListener(mode));
            mode.LoadHomeState(village, owner, 0, -1, now, 0, 0);
            var snapshot = new LogicJSONObject();
            var level = mode.GetLevel();
            snapshot.Put("legendary", new LogicJSONBoolean(true));
            snapshot.Put("exp_ver", new LogicJSONNumber(level.GetLevelExpansionVersion()));
            level.GetGameObjectManagerAt(0).SaveToSnapshot(snapshot, 12);

            var units = new LogicArrayList<LogicUnitSlot>();
            var castle = LogicJSONParser.ParseObject(village.GetHomeJSON()).GetJSONArray("leg_cc");
            for (int i = 0; i < (castle?.Size() ?? 0); i++)
            {
                var unit = new LogicUnitSlot(null, 0, 0);
                unit.ReadFromJSON(castle.GetJSONObject(i));
                units.Add(unit);
            }
            owner.SaveSnapShot(snapshot, null, units, false);
            var defender = LogicClientAvatar.GetDefaultAvatar();
            defender.LoadForReplay(snapshot);
            defender.SetCurrentHomeId(village.GetHomeId().Clone());
            defender.SetMatchmakingType(1);

            var home = new LogicClientHome();
            home.SetHomeId(village.GetHomeId().Clone());
            home.SetUncompressedHomeJSON(LogicJSONParser.CreateJSONString(snapshot));
            home.SetEventsJSON(village.GetEventsJSON().Get());
            home.SetGlobalsJSON(village.GetGlobalsJSON().Get());
            mode.Destruct();
            return (home, defender);
        }

        // 7070 reveals traps, hidden towers and castle troops after the attack has begun.
        internal static LogicClientHome VisibleHome(LogicClientHome home, LogicGameMode mode)
        {
            var snapshot = LogicJSONParser.ParseObject(home.GetHomeJSON());
            snapshot.Remove("alliance_units");
            snapshot.Remove("friendly_alliance_units");
            snapshot.Remove("buildings");
            snapshot.Remove("traps");
            var objects = mode.GetLevel().GetGameObjectManagerAt(0);
            snapshot.Put("buildings", objects.SaveGameObjects(LogicGameObjectType.BUILDING, 0));
            snapshot.Put("traps", objects.SaveGameObjects(LogicGameObjectType.TRAP, 0));
            return GameMode.CreateVisibleBattleHome(home, snapshot);
        }
    }
}
