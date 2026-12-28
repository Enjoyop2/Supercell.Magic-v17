namespace Supercell.Magic.Servers.Game.Logic
{
    using System.Collections.Generic;
    using System.Threading;

    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Message.Home;

    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Servers.Game.Logic.Live;
    using Supercell.Magic.Servers.Game.Session;

    using Supercell.Magic.Titan.Math;

    public static class GameMatchmakingManager
    {
        private static Dictionary<long, MatchmakingEntry> m_queue;
        private static Dictionary<long, GameAvatar> m_offlinePlayers;
        private static Thread m_thread;
        
        public static void Init()
        {
            GameMatchmakingManager.m_queue = new Dictionary<long, MatchmakingEntry>();
            GameMatchmakingManager.m_offlinePlayers = new Dictionary<long, GameAvatar>();
            GameMatchmakingManager.m_thread = new Thread(GameMatchmakingManager.Update);
            GameMatchmakingManager.m_thread.Start();
        }
        
        private static void Update()
        {
            while (true)
            {
                Dictionary<long, MatchmakingEntry> sessions = new Dictionary<long, MatchmakingEntry>(GameMatchmakingManager.m_queue);
                Dictionary<long, GameAvatar> offlineUsers = new Dictionary<long, GameAvatar>(GameMatchmakingManager.m_offlinePlayers);

                foreach (MatchmakingEntry entry in sessions.Values)
                {
                    if (entry.MatchConfirmation)
                        continue;
                    if (ServerStatus.Status == ServerStatusType.SHUTDOWN_STARTED ||
                        ServerStatus.Status == ServerStatusType.MAINTENANCE ||
                        ServerStatus.Status == ServerStatusType.COOLDOWN_AFTER_MAINTENANCE)
                    {
                        entry.Session.SendMessage(new GameMatchmakingResultMessage(), 9);
                        entry.MatchConfirmation = true;
                        continue;
                    }

                    GameAvatar enemy = GameMatchmakingManager.FindEnemy(entry, offlineUsers);

                    if (enemy != null)
                    {
                        entry.Session.SendMessage(new GameMatchmakingResultMessage
                        {
                            EnemyId = enemy.Id
                        }, 9);
                        entry.MatchConfirmation = true;
                    }
                }

                Thread.Sleep(250);
            }
        }

        private static GameAvatar FindEnemy(MatchmakingEntry entry, Dictionary<long, GameAvatar> documents)
        {
            GameAvatar document = entry.Session.GameAvatar;
            LogicClientAvatar playerAvatar1 = document.LogicClientAvatar;

            int totalSecs = TimeUtil.GetTimestamp() - entry.Timestamp;
            int strength1 = GameMatchmakingManager.CalculateStrength(playerAvatar1);
            int maxStrengthDiff = 50 + LogicMath.Clamp(totalSecs * 150 / 60, 0, 150);

            var preferred = FindReducedDifficultyEnemy(document, documents.Values, entry.Reengagement, maxStrengthDiff);
            if (preferred != null)
                return preferred;

            foreach (GameAvatar enemy in documents.Values)
            {
                LogicClientAvatar playerAvatar2 = enemy.LogicClientAvatar;

                if (!IsAvailable(enemy))
                    continue;

#if DEBUG
                if (ServerCore.Random.Rand(100) <= 95)
                    continue;
#else
                if (IsClanmateOrRecentOpponent(document, enemy))
                    continue;

                int strength2 = GameMatchmakingManager.CalculateStrength(playerAvatar2);

                if (LogicMath.Abs(strength1 - strength2) >= maxStrengthDiff)
                    continue;
#endif
                return enemy;
            }

            return null;
        }

        public static GameAvatar FindReducedDifficultyEnemy(GameAvatar player, IEnumerable<GameAvatar> candidates,
                                                             LogicCalendarEventReengagement calendar, int maxScoreDifference)
        {
            var avatar = player.LogicClientAvatar;
            int left = avatar.GetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT);
            if (left <= 0 || avatar.GetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_SOURCE) != 1)
                return null;

            int reduction = left > LogicDataTables.GetGlobals().GetReengagementPvpEasyAttackCount() ? 2 : 1;
            // The counter counts down, so the final band is one level easier.
            var amounts = calendar?.GetThReducedDifficultyAmount();
            for (int i = 0; amounts != null && i < amounts.Size(); i++)
            {
                var row = amounts[i];
                if (row.GetThLevel() != avatar.GetTownHallLevel())
                    continue;

                // The client exposes the band sizes in the calendar schema and their sum in GetAttackCount.
                var bands = row.Save();
                int one = bands.GetJSONNumber("reduction1Level").GetIntValue();
                int two = one + bands.GetJSONNumber("reduction2Levels").GetIntValue();
                int three = two + bands.GetJSONNumber("reduction3Levels").GetIntValue();
                if (left <= row.GetAttackCount())
                    reduction = left <= one ? 1 : left <= two ? 2 : left <= three ? 3 : 4;
                break;
            }

            int target = avatar.GetTownHallLevel() - reduction;
            foreach (var enemy in candidates)
            {
                var defender = enemy.LogicClientAvatar;
                if (defender.GetTownHallLevel() != target || !IsAvailable(enemy) ||
                    LogicLong.Equals(player.Id, enemy.Id) || IsClanmateOrRecentOpponent(player, enemy))
                    continue;
                if (LogicMath.Abs(avatar.GetScore() - defender.GetScore()) < maxScoreDifference)
                    return enemy;
            }
            return null;
        }

        // Guard time includes the shield that runs before it. Recheck on Game when reserving the village.
        private static bool IsAvailable(GameAvatar enemy)
        {
            return enemy.CurrentHomeLock == null && enemy.LogicClientAvatar.GetMatchmakingType() != 1 &&
                   enemy.GetRemainingGuardTimeSeconds() == 0;
        }

        private static bool IsClanmateOrRecentOpponent(GameAvatar player, GameAvatar enemy)
        {
            var attacker = player.LogicClientAvatar;
            var defender = enemy.LogicClientAvatar;
            return attacker.IsInAlliance() && defender.IsInAlliance() && attacker.GetAllianceId().Equals(defender.GetAllianceId()) ||
                   player.HasRecentlyMatchedWithEnemy(enemy.Id);
        }

        private static int CalculateStrength(LogicClientAvatar playerAvatar)
        {
            return playerAvatar.GetScore() + playerAvatar.GetTownHallLevel() * 75;
        }

        public static void Enqueue(GameSession session)
        {
            if (!session.InMatchmaking)
            {
                if (session.GameAvatar.LogicClientAvatar.GetMatchmakingType() == 1)
                {
                    LegendMatchmaking.Enter(session);
                    return;
                }

                GameMatchmakingManager.m_queue.Add(session.Id, new MatchmakingEntry(session));
                session.InMatchmaking = true;
            }
        }

        public static void Enqueue(GameAvatar document)
        {
            GameMatchmakingManager.m_offlinePlayers.Add(document.Id, document);
        }

        public static void Dequeue(GameSession session)
        {
            if (session.InMatchmaking)
                session.InMatchmaking = !GameMatchmakingManager.m_queue.Remove(session.Id);
        }

        public static void Dequeue(GameAvatar document)
        {
            GameMatchmakingManager.m_offlinePlayers.Remove(document.Id);
        }

        public static void OnGameMatchmakingResultMessageReceived(GameMatchmakingResultMessage message)
        {
            if (GameMatchmakingManager.m_queue.TryGetValue(message.SessionId, out MatchmakingEntry entry))
            {
                GameSession session = entry.Session;

                if (message.EnemyId != null)
                {
                    GameAvatar enemy = GameAvatarManager.Get(message.EnemyId);

                    if (!IsAvailable(enemy))
                    {
                        entry.MatchConfirmation = false; // another player who searched at the same time was faster
                        return;
                    }

                    enemy.CurrentHomeLock = new GameHomeLock { AttackerId = session.AccountId };
                    GameMatchmakingManager.Dequeue(session);

                    entry.Session.GameAvatar.AddRecentlyMatchedEnemy(message.EnemyId);
                    session.LoadGameState(new GameMatchedAttackState
                    {
                        Home = enemy.LogicClientHome,
                        HomeOwnerAvatar = enemy.LogicClientAvatar,
                        PlayerAvatar = session.GameAvatar.LogicClientAvatar,
                        MaintenanceTime = enemy.MaintenanceTime,
                        SaveTime = enemy.SaveTime,
                        GameDefenderLocked = true,

                        LiveReplayId = LiveReplayManager.Create(session, null, null)
                    });
                }
                else
                {
                    AttackHomeFailedMessage attackHomeFailedMessage = new AttackHomeFailedMessage();

                    switch (ServerStatus.Status)
                    {
                        case ServerStatusType.SHUTDOWN_STARTED:
                        case ServerStatusType.MAINTENANCE:
                            attackHomeFailedMessage.SetReason(AttackHomeFailedMessage.Reason.SHUTDOWN_ATTACK_DISABLED);
                            break;
                        case ServerStatusType.COOLDOWN_AFTER_MAINTENANCE:
                            attackHomeFailedMessage.SetReason(AttackHomeFailedMessage.Reason.COOLDOWN_AFTER_MAINTENANCE);
                            break;
                        default:
                            entry.MatchConfirmation = false;
                            return;
                    }

                    session.SendPiranhaMessage(attackHomeFailedMessage, 1);
                    GameMatchmakingManager.Dequeue(session);
                }
            }
        }

        private class MatchmakingEntry
        {
            public readonly GameSession Session;
            public readonly int Timestamp;
            public readonly LogicCalendarEventReengagement Reengagement;
            public bool MatchConfirmation;

            public MatchmakingEntry(GameSession session)
            {
                this.Timestamp = TimeUtil.GetTimestamp();
                this.Session = session;
                if (session.GameAvatar.LogicClientAvatar.GetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT) > 0)
                    this.Reengagement = ClanEventCalendar.Active(LogicCalendarEventReengagement.EVENT_TYPE, this.Timestamp) as LogicCalendarEventReengagement;
            }
        }
    }
}