namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Message.Home;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Titan.DataStream;

    // Only Game's message thread changes the queue. Home submits the actions
    // that succeeded in a turn along with that turn's saved layout and avatar.
    internal static class LegendLeague
    {
        internal static void Open(GameAvatar player, int now)
        {
            // Timing commands are relative to the current login.
            for (int i = player.ServerCommands.Size() - 1; i >= 0; i--)
                if (player.ServerCommands[i] is LogicSetLegendMatchmakingTimestampsCommand)
                    player.ServerCommands.Remove(i);

            if (new LegendDayStore().CanPlayDay(player, now))
            {
                player.LegendsMatchmakingInfo = Status(player, now);
                player.QueueServerCommand(Times(player.LegendsMatchmakingInfo));
            }
            else
                Exit(player, now);
            if (player.CurrentSession != null)
                GameAvatarManager.Save(player);
        }

        private static void Exit(GameAvatar player, int now)
        {
            player.LegendsMatchmakingInfo = null;
            if (!player.HasServerCommandOfType(LogicCommandType.SET_MATCHMAKING_TYPE))
                player.QueueServerCommand(Matchmaking(0, now + player.GetRemainingShieldTimeSeconds()));
        }

        private static int TournamentId(int now)
        {
            // Seasons end at midnight UTC, independently of the daily attack offset.
            var end = DateTimeOffset.FromUnixTimeSeconds(now).UtcDateTime.AddMonths(1);
            return end.Year * 100 + end.Month;
        }

        private static LegendsMatchmakingInfo Status(GameAvatar player, int now)
        {
            int day = LegendRules.DayStart(now);
            var date = DateTimeOffset.FromUnixTimeSeconds(day).UtcDateTime;
            bool shielded = LegendRules.IsShielded(player, now);
            return new LegendsMatchmakingInfo
            {
                TournamentId = TournamentId(now),
                CurrentTournamentDay = date.Day,
                SecondsToNextMatchmaking = day + LegendRules.DaySeconds - now,
                SecondsToNextMinorMatchmaking = shielded ? -1 : 0,
                TotalCycleLength = LegendRules.DaySeconds,
                TotalMatches = shielded ? 0 : LegendRules.DailyLimit(player.LogicClientAvatar.GetScore()),
                CurrentDayAttacksCompleted = new LegendDayStore().Attacks(player.Id, day)
            };
        }

        internal static void Saved(GameAvatar player, GameStateCallbackMessage turn, bool wasLegend)
        {
            var avatar = player.LogicClientAvatar;
            bool active = avatar.GetMatchmakingType() == 1;
            int now = turn.SaveTime;
            bool notify = wasLegend != active;
            bool save = turn.LegendLayoutChanged;
            for (int i = 0; i < turn.ExecutedServerCommands.Size(); i++)
            {
                var command = turn.ExecutedServerCommands[i];
                if (command is LogicBuyLegendShieldCommand or LogicBreakLegendShieldCommand)
                    notify = true;
                if (command is LogicSetLegendMatchmakingTimestampsCommand or LogicChangeDefenderScoreCommand)
                    save = true;
            }

            int first = player.ServerCommands.Size();
            if (turn.LegendSignup && !active && !player.HasServerCommandOfType(LogicCommandType.SET_MATCHMAKING_TYPE)
                && LogicSignUpLegendaryMatchmakingCommand.CanSignUp(avatar) == 0)
                player.QueueServerCommand(Matchmaking(1));

            if (active)
            {
                var previous = player.LegendsMatchmakingInfo;
                var day = DateTimeOffset.FromUnixTimeSeconds(LegendRules.DayStart(now)).UtcDateTime;
                bool rollover = previous == null || previous.CurrentTournamentDay != day.Day ||
                                previous.TournamentId != TournamentId(now);
                bool shielded = LegendRules.IsShielded(player, now);
                if (rollover && !new LegendDayStore().CanPlayDay(player, now))
                {
                    Exit(player, now);
                    notify = false;
                }
                else if (rollover || notify || shielded != (previous?.SecondsToNextMinorMatchmaking == -1))
                {
                    player.LegendsMatchmakingInfo = Status(player, now);
                    notify = true;
                    if (rollover && !player.HasServerCommandOfType(LogicCommandType.SET_LEGEND_MATCHMAKING_TIMESTAMPS))
                        player.QueueServerCommand(Times(player.LegendsMatchmakingInfo));
                }

                if (player.LegendsMatchmakingInfo != null && turn.LegendShield != 0 && !player.HasServerCommandOfType(LogicCommandType.BUY_LEGEND_SHIELD)
                    && !player.HasServerCommandOfType(LogicCommandType.BREAK_LEGEND_SHIELD))
                {
                    if (turn.LegendShield == -1 && shielded)
                        player.QueueServerCommand(Shield(null, 0));
                    else if (turn.LegendShield > 0 && LogicDataTables.GetDataById(turn.LegendShield, LogicDataType.SHIELD) is LogicShieldData data
                             && data.GetTimeHours() > 0 && avatar.GetDiamonds() >= data.GetDiamondsCost())
                        player.QueueServerCommand(Shield(data, turn.RemainingShieldTime + data.GetTimeHours() * 3600));
                }
            }
            else if (wasLegend)
                player.LegendsMatchmakingInfo = null;

            if (!save && !notify && first == player.ServerCommands.Size())
                return;

            if (!ServerGame.GameDatabase.InsertOrUpdate(player.Id, ServerDocument.Save(player)).GetAwaiter().GetResult().Success)
                throw new InvalidOperationException("Failed to save Legend League turn for " + player.Id);

            if (notify)
            {
                // 0x100dac0cc. The native PiranhaMessage exposes only removeMatchmakingInfo.
                var status = new UpdateLegendaryMatchmakingStatusMessage();
                status.GetByteStream().WriteVInt(active ? 1 : 0);
                status.GetByteStream().WriteBoolean(active);
                player.LegendsMatchmakingInfo?.Encode(status.GetByteStream());
                player.CurrentSession.SendPiranhaMessage(status, 1);
            }
            for (int i = first; i < player.ServerCommands.Size(); i++)
                player.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = player.ServerCommands[i] }, 10);
        }

        private static LogicServerCommand Matchmaking(int type, int shieldEnd = 0)
        {
            var stream = new ByteStream(24);
            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            stream.WriteInt(type);
            stream.WriteInt(shieldEnd);
            stream.WriteInt(0);
            stream.WriteInt(0);
            stream.ResetOffset();
            var command = new LogicSetMatchmakingTypeCommand();
            command.Decode(stream);
            return command;
        }

        private static LogicServerCommand Times(LegendsMatchmakingInfo info)
        {
            var stream = new ByteStream(16);
            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            stream.WriteInt(info.SecondsToNextMatchmaking);
            stream.WriteInt(0);
            stream.ResetOffset();
            var command = new LogicSetLegendMatchmakingTimestampsCommand();
            command.Decode(stream);
            return command;
        }

        private static LogicServerCommand Shield(LogicShieldData data, int seconds)
        {
            var stream = new ByteStream(16);
            if (data != null)
                stream.WriteInt(data.GetGlobalID());
            stream.WriteInt(seconds);
            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            stream.ResetOffset();
            LogicServerCommand command = data == null ? new LogicBreakLegendShieldCommand() : new LogicBuyLegendShieldCommand();
            command.Decode(stream);
            return command;
        }
    }
}
