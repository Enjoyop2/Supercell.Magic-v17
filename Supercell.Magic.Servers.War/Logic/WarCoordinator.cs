namespace Supercell.Magic.Servers.War.Logic
{
    using System;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Core.Database.Document;

    public static class WarCoordinator
    {
        public static void Receive(AllianceWarActionMessage action)
        {
            AllianceDocument clan = ServerWar.GetClan(action.AccountId);
            if (clan == null || !clan.Members.TryGetValue(action.MemberId, out var author))
                return;

            WarStore store = ServerWar.Wars;
            int now = TimeUtil.GetTimestamp();
            bool leader = author.GetRole() is LogicAvatarAllianceRole.LEADER or LogicAvatarAllianceRole.CO_LEADER;
            switch (action.Action)
            {
                case LogicCommandType.JOIN_ALLIANCE_WAR_LEAGUE:
                    var season = (LogicCalendarEventWarLeague)ClanEventCalendar.Active(8, now);
                    var roster = leader && season != null && season.IsSignupPossible(now) && action.WarSize > 0 && clan.Header.GetWarNotAllowedTimer() <= 0
                        ? WarRoster.Create(clan, action.Included, action.Excluded, false, action.WarSize) : null;
                    if (roster == null || !store.JoinLeague(season, roster, action.WarSize, clan.Header.GetWarLeague(), now))
                        ServerMessageManager.SendMessage(action, 11);
                    return;
                case LogicCommandType.SEND_WAR_LEAGUE_BONUSES:
                    if (leader && store.Bonuses(action.EntryId, clan.Id, action.Included, now))
                        WarTicker.SendLeague(clan.Id, now);
                    return;
                case LogicCommandType.CANCEL_ALLIANCE_WAR:
                    if (leader)
                    {
                        WarDocument search = store.Find(clan.Id);
                        if (search != null && store.Cancel(clan.Id) && search.Friendly)
                            WarInvitation.Cancel(search, author.GetName());
                    }
                    return;
                case LogicCommandType.START_ALLIANCE_WAR:
                    WarTeam team = leader && clan.Header.GetWarNotAllowedTimer() <= 0
                        ? WarRoster.Create(clan, action.Included, action.Excluded, false) : null;
                    if (team == null || store.Start(team, now) == null)
                        ServerMessageManager.SendMessage(action, 11);
                    return;
            }

            WarDocument war = store.View(clan.Id, action.MemberId);
            if (war == null)
                return;

            LogicGlobals globals = LogicDataTables.GetGlobals();
            switch (action.Action)
            {
                case LogicCommandType.TAKE_ALLIANCE_WAR_SNAP_SHOT:
                    store.Snapshot(war.Id, clan.Id, action.MemberId, action.Text, now);
                    break;
                case LogicCommandType.SET_WAR_NOTES:
                    bool canEdit = leader || (author.GetRole() == LogicAvatarAllianceRole.ELDER ?
                        globals.CanElderEditWarToolsNotes() : globals.CanMemberEditWarToolsNotes());
                    if (globals.IsWarToolsEnabled() && canEdit)
                        store.Note(war.Id, clan.Id, action.MemberId, action.TargetId, action.Text, now);
                    break;
                case LogicCommandType.WAR_CALL_FOR_TARGET:
                    // TargetNotes::buttonClicked (0x100157970) sends false when reserving a target.
                    if (globals.IsWarToolsEnabled())
                        store.Call(war.Id, clan.Id, action.MemberId, action.TargetId, !action.Selected, now);
                    break;
            }
        }

        public static void RequestDonation(AllianceDocument clan, long donorId, long targetId, LogicCharacterData unit, bool quick)
        {
            WarStore store = ServerWar.Wars;
            WarDocument war = store.Preparation(clan.Id);
            long token = Random.Shared.NextInt64(1, long.MaxValue);
            if (war == null || !clan.Members.ContainsKey(donorId) || quick && !LogicDataTables.GetGlobals().EnableQuickDonateWar() ||
                !store.ReserveDonation(war.Id, clan.Id, donorId, targetId, unit, token, TimeUtil.GetTimestamp()))
                return;

            var donate = new LogicDonateAllianceWarUnitCommand();
            donate.SetUnused24(targetId);
            donate.SetStreamId(token);
            donate.SetUnitData(unit);
            donate.SetQuickDonate(quick);
            ServerMessageManager.SendMessage(new GameAllowServerCommandMessage { AccountId = donorId, ServerCommand = donate }, 9);
        }
    }
}
