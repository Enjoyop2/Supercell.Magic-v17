namespace Supercell.Magic.Servers.Game.Logic
{
    using System.Collections.Generic;
    using System.Linq;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request.Stream;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;

    // The durable list is on the GameDocument. Only the oldest report of a player
    // is in flight, so defenses are acknowledged and awarded in order.
    internal sealed class BuilderBaseReports
    {
        private const int REPLAY_TIMEOUT = 9;

        private readonly Dictionary<GameAvatar, int> m_pending = new();
        // The new reports that wait for the id of their replay, and until when.
        private readonly Dictionary<BuilderBaseBattleReportStreamEntry, int> m_replays = new();

        /// <summary>Saves the replay for the newest report of both players. Without an answer they get the reports without a replay.</summary>
        internal void SaveReplay(string json, GameAvatar attacker, GameAvatar defender)
        {
            ServerSocket stream = ServerManager.GetNextSocket(11);
            if (json == null || stream == null)
                return;

            var reports = new[] { attacker.PendingBuilderBaseReports[^1].Entry, defender.PendingBuilderBaseReports[^1].Entry };
            foreach (var report in reports)
                this.m_replays.Add(report, TimeUtil.GetTimestamp() + REPLAY_TIMEOUT);

            ServerRequestManager.Create(new CreateReplayStreamRequestMessage { JSON = json }, stream, REPLAY_TIMEOUT, args =>
            {
                // A timeout comes from the timer thread and has no message. Tick stops waiting then.
                if (args.ResponseMessage is not CreateReplayStreamResponseMessage response)
                    return;
                foreach (var report in reports)
                {
                    if (!this.m_replays.Remove(report) || !response.Success)
                        continue;
                    report.SetReplayShardId(response.SenderId);
                    report.SetReplayId(response.Id);
                }
            });
        }

        internal void Track(GameAvatar player)
        {
            if (player.PendingBuilderBaseReports.Count != 0)
                this.m_pending.TryAdd(player, 0);
        }

        internal void Tick()
        {
            int now = TimeUtil.GetTimestamp();
            foreach (var (player, next) in this.m_pending.ToArray())
            {
                if (next > now)
                    continue;

                var (entry, elixir) = player.PendingBuilderBaseReports[0];
                if (this.m_replays.TryGetValue(entry, out int deadline) && deadline > now)
                    continue;

                this.m_replays.Remove(entry);
                this.m_pending[player] = now + 10;
                ServerRequestManager.Create(new CreateAvatarStreamRequestMessage { OwnerId = player.Id, Entry = entry },
                    ServerManager.GetDocumentSocket(11, player.Id), 9, args =>
                    {
                        // Only the message thread processes successful replies. A timer-thread
                        // timeout leaves the saved report pending for the next attempt.
                        if (args.ResponseMessage is CreateAvatarStreamResponseMessage { Success: true, Entry: BuilderBaseBattleReportStreamEntry saved }
                            && saved.GetId() != null && saved.GetStreamEntryType() == entry.GetStreamEntryType()
                            && player.PendingBuilderBaseReports.Count != 0 && player.PendingBuilderBaseReports[0].Entry == entry)
                            this.Confirm(player, saved, elixir);
                    });
            }
        }

        private void Confirm(GameAvatar player, BuilderBaseBattleReportStreamEntry report, int elixir)
        {
            var pending = player.PendingBuilderBaseReports[0];
            player.PendingBuilderBaseReports.RemoveAt(0);
            player.AvatarStreamList.Add(report.GetId());
            var reward = report.GetStreamEntryType() == AvatarStreamEntryType.BUILDER_BASE_DEFENDER_BATTLE_REPORT
                ? BuilderBaseRewards.DefenseLoot(report.GetId(), elixir)
                : null;
            if (reward != null)
                player.QueueServerCommand(reward);

            // The command's reward id is the id assigned by Stream. Save the two
            // together before either is advertised to an online player.
            if (!ServerGame.GameDatabase.InsertOrUpdate(player.Id, ServerDocument.Save(player)).GetAwaiter().GetResult().Success)
            {
                if (reward != null)
                    player.ServerCommands.Remove(player.ServerCommands.Size() - 1);
                player.AvatarStreamList.Remove(player.AvatarStreamList.Size() - 1);
                player.PendingBuilderBaseReports.Insert(0, pending);
                return;
            }

            this.m_pending.Remove(player);
            this.Track(player);
            if (player.AvatarStreamList.Size() > 50)
                player.RemoveAvatarStreamEntry(player.AvatarStreamList[0]);

            if (player.CurrentSession != null)
            {
                player.PublishAvatarStreamEntry(report);
                if (reward != null && player.CurrentSession.GameState is GameHomeState)
                    player.CurrentSession.SendMessage(new HomeServerCommandAllowedMessage { ServerCommand = reward }, 10);
            }
        }
    }
}
