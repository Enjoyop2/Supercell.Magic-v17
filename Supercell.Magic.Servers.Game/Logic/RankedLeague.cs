namespace Supercell.Magic.Servers.Game.Logic
{
    using System;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Titan.DataStream;

    internal static class RankedLeague
    {
        internal static void Refresh(GameAvatar player, int now, GameStateCallbackMessage turn = null, bool acknowledged = false)
        {
            var avatar = player.LogicClientAvatar;
            long season = LeagueGroupStore.Start(now);
            long previous = avatar.GetLeagueSeasonId();
            bool expired = previous > 0 && previous < season && avatar.GetLeagueGroupId() != null;
            bool signup = turn?.LeagueSignup == true || player.PendingLeagueSignupSeason == season;
            int first = player.ServerCommands.Size();
            if ((expired || signup) && avatar.GetMatchmakingType() == 0 &&
                !player.HasServerCommandOfType(LogicCommandType.UPDATE_LEAGUE_SEASON_RESULT) &&
                !player.HasServerCommandOfType(LogicCommandType.UPDATE_LEAGUE_GROUP))
            {
                var tiers = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
                int index = avatar.GetLeagueTier();
                if (tiers != null && index >= 0 && index < tiers.GetItemCount() - 1 &&
                    tiers.GetItemAt(index) is LogicLeagueTierData tier && (expired || avatar.GetLeagueGroupId() == null))
                {
                    int next = index;
                    if (expired)
                    {
                        var (rank, count) = LeagueGroupStore.Finish(previous, avatar.GetLeagueGroupId(), player.Id);
                        if (count < 0)
                        {
                            if (signup && player.PendingLeagueSignupSeason != season)
                            {
                                player.PendingLeagueSignupSeason = season;
                                Save(player);
                            }
                            else if (acknowledged)
                                Save(player);
                            return;
                        }
                        player.PendingLeagueSignupSeason = 0;
                        if (rank > 0 && count >= tier.GetGroupSizeMin())
                        {
                            if (tier.GetPromoteEnabled() && rank <= count * tier.GetPromotePercentage() / 100)
                                next++;
                            else if (tier.GetDemoteEnabled() && rank > count - count * tier.GetDemotePercentage() / 100)
                                next--;
                        }
                        signup |= avatar.GetVariableFlag(64);
                    }

                    if (signup && next == 0 && tier.GetPromoteEnabled())
                        next = 1;
                    var target = (LogicLeagueTierData)tiers.GetItemAt(next);
                    int score = Math.Max(0, target.GetTrophyFloor());
                    if (expired || next != index)
                    {
                        // Preserve the previous group on automatic enrollment.
                        player.QueueServerCommand(Create<LogicUpdateLeagueSeasonResultCommand>(stream =>
                        {
                            stream.WriteVInt(0);
                            stream.WriteBoolean(false);
                            stream.WriteVInt(next);
                            stream.WriteVLong(season);
                            stream.WriteBoolean(expired);
                            if (expired)
                                stream.WriteLong(avatar.GetLeagueGroupId());
                            stream.WriteVLong(previous);
                            stream.WriteVInt(score);
                        }));
                    }
                    if (signup && next > 0 && next < tiers.GetItemCount() - 1 && target.GetGroupSizeMax() > 0)
                    {
                        long group = LeagueGroupStore.Join(season, next, player.Id, target.GetGroupSizeMax());
                        player.QueueServerCommand(Create<LogicUpdateLeagueGroupTimestampCommand>(stream => stream.WriteVLong(now)));
                        player.QueueServerCommand(Create<LogicUpdateLeagueGroupCommand>(stream =>
                        {
                            stream.WriteVInt(score);
                            stream.WriteVLong(season);
                            stream.WriteBoolean(true);
                            stream.WriteLong(group);
                        }));
                    }
                }
            }
            if (!acknowledged && player.ServerCommands.Size() == first)
                return;
            Save(player);
            if (turn != null)
                for (int i = first; i < player.ServerCommands.Size(); i++)
                    player.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = player.ServerCommands[i] }, 10);
        }

        private static void Save(GameAvatar player)
        {
            if (!ServerGame.GameDatabase.InsertOrUpdate(player.Id, ServerDocument.Save(player)).GetAwaiter().GetResult().Success)
                throw new InvalidOperationException("Failed to save league membership for " + player.Id);
        }

        private static T Create<T>(Action<ByteStream> encode) where T : LogicServerCommand, new()
        {
            var stream = new ByteStream(64);
            stream.WriteVInt(-1);
            stream.WriteVInt(-1);
            encode(stream);
            stream.ResetOffset();
            var command = new T();
            command.Decode(stream);
            return command;
        }
    }
}
