namespace Supercell.Magic.Servers.Stream.Logic
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Stream.Session;
    using Supercell.Magic.Titan.Message;

    public static class ClanGames
    {
        private static readonly ClanGamesStore s_store = new();

        public static AllianceGamesTaskEntry Reservation(long clan, long player, int now)
        {
            return s_store.Reservation(clan, player, now);
        }

        public static void Restore(AllianceSession session, int now)
        {
            var pick = Reservation(session.Alliance.Id, session.AccountId, now);
            if (pick != null && session.GamesTaskId != pick.GetTask().InstanceId)
                Offer(session.AccountId, pick);
        }

        private static void Offer(long player, AllianceGamesTaskEntry pick)
        {
            var reserved = new LogicAllianceGamesTaskReservedCommand();
            reserved.SetTaskEntry(pick);
            Send(player, reserved);
        }

        public static void Request(AllianceSession session, PiranhaMessage request)
        {
            var clan = session.Alliance;
            if (clan == null || !clan.Members.ContainsKey(session.AccountId))
                return;
            int now = TimeUtil.GetTimestamp();
            switch (request)
            {
                case AskForAllianceGamesDataMessage:
                    var games = (LogicCalendarEventAllianceGames)ClanEventCalendar.Active(5, now);
                    Restore(session, now);
                    session.SendPiranhaMessage(s_store.Board(games, clan.Id, now), 1);
                    break;
                case AskForAllianceGamesScoreMessage score:
                    Sync(clan.Id, session.AccountId, score.GetData());
                    break;
                case AskForAllianceGamesResultsMessage results:
                    session.SendPiranhaMessage(s_store.Results(results.GetData(), clan.Id), 1);
                    break;
            }
        }

        public static void Receive(ClanGamesActionMessage request)
        {
            long player = request.Player;
            if (request.Action == LogicCommandType.ALLIANCE_GAMES_FINALISE_ALLIANCE_SCORE)
            {
                Sync(request.AccountId, player, request.Event);
                return;
            }
            if (request.Action is LogicCommandType.CLAIM_ALLIANCE_GAMES_REWARDS or LogicCommandType.CLAIM_GAMES_PERSONAL_REWARD)
            {
                s_store.RecordClaim(request.Event, request.AccountId, player, request.TaskId);
                return;
            }
            if (!AllianceManager.TryGet(request.AccountId, out var clan) || !clan.Members.TryGetValue(player, out var member))
                return;
            int now = TimeUtil.GetTimestamp();
            if (request.Action == LogicCommandType.ALLIANCE_GAMES_TASK_END_CHANGED)
            {
                var changed = s_store.Progress(request.Event, clan.Id, player, request.TaskId, request.Progress, request.Expiration, now);
                if (changed != null)
                {
                    if (clan.GetCurrentOnlineMemberSession(player) is AllianceSession online)
                        online.GamesTaskId = request.TaskId;
                    Updated(clan, member, changed);
                }
                return;
            }
            if (request.Action == LogicCommandType.ALLIANCE_GAMES_TASK_COMPLETED)
            {
                // Before its command was executed, the player's own game took the finished task for the current one.
                var own = s_store.Finished(request.Event, clan.Id, player, request.TaskId);
                if (own != null)
                    clan.GetCurrentOnlineMemberSession(player)?.SendPiranhaMessage(Update(own, member), 1);
                return;
            }
            var games = (LogicCalendarEventAllianceGames)ClanEventCalendar.Active(5, now);
            if (games == null || request.Event != games.GetId())
                return;

            int id = request.TaskId;
            switch (request.Action)
            {
                case LogicCommandType.ALLIANCE_GAMES_START_TASK_RESERVATION:
                    var pick = s_store.Reserve(games, clan.Id, player, member.GetName(), id, now);
                    if (pick != null)
                    {
                        Offer(player, pick);
                        Updated(clan, member, pick);
                    }
                    else if (clan.GetCurrentOnlineMemberSession(player) is AllianceSession active)
                        Restore(active, now);
                    break;
                case LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK:
                case LogicCommandType.ALLIANCE_GAMES_DISCARD_TASK:
                    bool complete = request.Action == LogicCommandType.ALLIANCE_GAMES_COMPLETE_TASK;
                    var finished = s_store.Finish(games, clan.Id, player, id, complete, now);
                    if (finished == null)
                        return;
                    if (complete)
                    {
                        var command = new LogicAllianceGamesTaskCompletedCommand();
                        command.SetTask(finished.GetTask());
                        Send(player, command);
                        Sync(clan.Id, player, request.Event);
                        Updated(clan, member, finished);
                    }
                    else
                    {
                        Send(player, new LogicAllianceGamesTaskReservedCommand());
                        var removed = new AllianceGamesTaskRemovedMessage();
                        removed.SetTaskId(id);
                        clan.SendPiranhaMessage(removed, 1);
                    }
                    break;
                default:
                    return;
            }
            // Never send the whole board again. An open screen would count the finished tasks twice.
            foreach (var added in s_store.Refill(games, clan.Id, now))
                Updated(clan, null, added);
        }

        private static void Updated(Alliance clan, AllianceMemberEntry member, AllianceGamesTaskEntry entry)
        {
            clan.SendPiranhaMessage(Update(entry, member), 1);
        }

        private static AllianceGamesTaskUpdatedMessage Update(AllianceGamesTaskEntry entry, AllianceMemberEntry member)
        {
            var message = new AllianceGamesTaskUpdatedMessage();
            message.SetTaskEntry(entry);
            message.SetMemberEntry(member);
            return message;
        }

        private static void Sync(long clan, long player, int games)
        {
            var results = s_store.Results(games, clan);
            var list = results.GetResultsList();
            for (int i = 0; i < list.Size(); i++)
            {
                if ((long)list[i].GetId() != player || s_store.ScoreEventEnd(games, clan, player) is not int end)
                    continue;
                int score = list[i].GetScore();
                var personal = new LogicAllianceGamesUpdatePlayerScoreCommand();
                personal.SetGamesId(games);
                personal.SetScore(score);
                Send(player, personal);

                // A nonnegative score disables CanFinaliseAllianceScore. The live
                // leaderboard uses 29500 until the score can actually be finalised.
                if (TimeUtil.GetTimestamp() <= end + LogicDataTables.GetGlobals().GetClanGamesDelayAfterEndForScore())
                    break;
                var progress = new LogicAllianceGamesUpdateAllianceProgressCommand();
                progress.SetValue24(games);
                progress.SetAllianceId(clan);
                progress.SetAllianceScore(results.GetValue156());
                progress.SetPersonalScore(score);
                Send(player, progress);
                break;
            }
        }

        private static void Send(long player, LogicServerCommand command)
        {
            ServerMessageManager.SendMessage(new GameAllowServerCommandMessage { AccountId = player, ServerCommand = command }, 9);
        }
    }
}
