namespace Supercell.Magic.Servers.Game.Logic
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Titan.Util;

    // Only the current simulation needs an in-memory adjustment. Outstanding
    // attacks live in storage under their replay IDs, including across logins.
    internal sealed class LegendAttackResults
    {
        private long? m_currentReplay;
        private (int Score, int Wins, int Losses) m_late;
        private (int Id, int Before, int After)? m_lateTask;

        internal void Begin(GameState state)
        {
            this.m_late = default;
            this.m_lateTask = null;
            this.m_currentReplay = state is GameMatchedAttackState { CapitalContext: null } attack && state.PlayerAvatar.GetMatchmakingType() == 1
                ? (long)attack.LiveReplayId : null;
        }

        // Returning true prevents a late or duplicate turn replacing the village.
        // A current final turn is committed after Game reconciles its other changes.
        internal bool Receive(GameAvatar player, GameStateCallbackMessage turn, bool retired, out long? completed)
        {
            completed = null;
            if (turn.HomeJSON != null || (!turn.LegendReplayId.HasValue && !retired && !this.m_currentReplay.HasValue))
                return retired;

            var store = new LegendDayStore();
            var pending = store.AttackStart(player.Id, turn.SessionId, turn.LegendReplayId);
            if (!pending.HasValue)
                return true;

            var start = pending.Value;
            bool stale = retired || start.Replay != this.m_currentReplay;
            var incoming = turn.LogicClientAvatar;
            int wins = incoming.GetAttackWinCount() - start.Wins;
            int losses = incoming.GetAttackLoseCount() - start.Losses;
            int score = incoming.GetScore() - start.Score;
            if (wins == 0 && losses == 0 && score == 0)
                return stale; // Ordinary in-progress attack turn.
            // Older Home callbacks can report just a score on the active
            // simulation. A delayed credit always needs an explicit win or loss.
            bool scoreOnly = !stale && !turn.LegendReplayId.HasValue && wins == 0 && losses == 0;
            if (score < 0 || score > LegendRules.TrophyChange(3, 100) ||
                (!scoreOnly && (wins, losses) is not ((1, 0) or (0, 1))))
                return true;

            if (!stale)
            {
                completed = start.Replay;
                return false;
            }

            // The queued state still owns its original avatar until the send
            // thread encodes it. Publish the committed copy without mutating it.
            var copy = ServerDocument.Load<GameDocument>(ServerDocument.Save(player));
            var previousLeague = player.LogicClientAvatar.GetLeagueTypeData();
            Add(copy.LogicClientAvatar, score, wins, losses);
            var lateTask = this.m_lateTask;
            if (start.TaskId is int id && incoming.GetAllianceGamesTask()?.InstanceId == id)
            {
                var progress = incoming.GetAllianceGamesTaskProgress().GetProgress();
                if (MergeTask(copy.LogicClientAvatar, id, start.Progress, progress))
                    lateTask = (id, start.Progress, progress);
            }
            if (!store.CommitAttack(copy, start.Replay))
                return true;

            player.LogicClientAvatar = copy.LogicClientAvatar;
            this.m_lateTask = lateTask;
            this.m_late.Score += score;
            this.m_late.Wins += wins;
            this.m_late.Losses += losses;
            if (score != 0 && player.LogicClientAvatar.IsInAlliance())
            {
                var changes = new LogicArrayList<AvatarChange>();
                changes.Add(new ScoreAvatarChange
                {
                    ScoreGain = score, Attacker = true, PrevLeagueData = previousLeague,
                    LeagueData = player.LogicClientAvatar.GetLeagueTypeData()
                });
                ServerMessageManager.SendMessage(new AllianceAvatarChangesMessage
                {
                    AccountId = player.LogicClientAvatar.GetAllianceId(), MemberId = player.Id, AvatarChanges = changes
                }, 11);
            }
            return true;
        }

        internal void IncludeLateResults(LogicClientAvatar incoming)
        {
            if (this.m_late != default)
                Add(incoming, this.m_late.Score, this.m_late.Wins, this.m_late.Losses);
            if (this.m_lateTask is { } task && !MergeTask(incoming, task.Id, task.Before, task.After))
                this.m_lateTask = null;
        }

        // The new simulation still has its original progress until the next reload.
        // A changed streak (including zero) or another task belongs to the newer turn.
        private static bool MergeTask(LogicClientAvatar avatar, int id, int before, int after)
        {
            if (avatar.GetAllianceGamesTask() is not { } task || task.InstanceId != id ||
                avatar.GetAllianceGamesTaskProgress().GetProgress() != before || after < 0 || after > task.Quantity)
                return false;
            avatar.GetAllianceGamesTaskProgress().SetProgress(after);
            return true;
        }

        private static void Add(LogicClientAvatar avatar, int score, int wins, int losses)
        {
            avatar.SetScore(avatar.GetScore() + score);
            avatar.SetAttackWinCount(avatar.GetAttackWinCount() + wins);
            avatar.SetAttackLoseCount(avatar.GetAttackLoseCount() + losses);
            LogicGamePlayUtil.UpdateLeagueRank(avatar, avatar.GetScore(), false);
        }
    }
}
