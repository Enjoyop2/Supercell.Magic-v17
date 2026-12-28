namespace Supercell.Magic.Servers.Home.Logic.Mode
{
    using System;
    using System.Text;
    using System.Threading.Tasks;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Message.Battle;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Servers.Core.Database;
    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Json;

    /// <summary>Both stages come from the frozen opponent. Only the stage being fought goes to the client.</summary>
    internal sealed class BuilderBaseAttack
    {
        internal long BattleId { get; }

        /// <summary>The state of a friendly attack, null for one from matchmaking.</summary>
        internal GameBuilderBaseAttackState Challenge { get; }

        private readonly string m_nextStage;

        internal BuilderBaseAttack(GameBuilderBaseAttackState state, int timestamp)
        {
            this.BattleId = state.BattleId;
            this.Challenge = state.ChallengeStreamId != null ? state : null;
            LogicClientHome home = state.Home;
            LogicJSONObject village = Snapshot(state, timestamp);
            LogicJSONObject first = new LogicJSONObject();
            LogicJSONObject second = new LogicJSONObject();
            first.Put("buildings", new LogicJSONArray());
            first.Put("exp_ver", new LogicJSONNumber(LogicLevel.LEVEL_EXPANSION_VERSION));
            first.Put("direct2", new LogicJSONBoolean(true));

            foreach (string key in new[] { "buildings2", "traps2", "decos2", "heroFlags2", "obstacles2" })
            {
                LogicJSONArray objects = village.GetJSONArray(key);
                if (objects == null)
                    continue;

                LogicJSONArray initial = new LogicJSONArray();
                LogicJSONArray next = new LogicJSONArray();
                for (int i = 0; i < objects.Size(); i++)
                {
                    LogicJSONObject item = objects.GetJSONObject(i);
                    if (LogicJSONHelper.GetInt(item, "x", -1) < 0 || LogicJSONHelper.GetInt(item, "y", -1) < 0)
                        continue;

                    switch (LogicJSONHelper.GetInt(item, "s", 0))
                    {
                        case 0: initial.Add(item); break;
                        case 1: next.Add(item); break;
                    }
                }
                first.Put(key, initial);
                second.Put(key, next);
            }

            if (first.GetJSONArray("buildings2")?.Size() is null or 0)
                throw new InvalidOperationException("Builder Base snapshot has no first stage.");

            if (LogicJSONHelper.GetInt(village, "unlocked_stages", 0) > 0 && second.GetJSONArray("buildings2").Size() > 0)
            {
                first.Put("unlocked_stages", new LogicJSONNumber(1));
                this.m_nextStage = LogicJSONParser.CreateJSONString(second);
            }

            home.SetUncompressedHomeJSON(LogicJSONParser.CreateJSONString(first));
            CompressibleStringHelper.Compress(home.GetCompressibleHomeJSON());
        }

        private static LogicJSONObject Snapshot(GameBuilderBaseAttackState state, int timestamp)
        {
            // Loading a village may update the owner's avatar. Keep those changes out of the battle.
            var bytes = new ByteStream(4096);
            state.Encode(bytes);
            bytes.ResetOffset();
            var copy = new GameBuilderBaseAttackState();
            copy.Decode(bytes);
            CompressibleStringHelper.Uncompress(copy.Home.GetCompressibleHomeJSON());
            CompressibleStringHelper.Uncompress(copy.Home.GetEventsJSON());
            CompressibleStringHelper.Uncompress(copy.Home.GetGlobalsJSON());

            // A standalone Builder Base level has no main village, but the visit loader reads both.
            LogicJSONObject village = LogicJSONParser.ParseObject(copy.Home.GetHomeJSON());
            if (village.GetJSONArray("buildings") == null)
            {
                village.Put("buildings", new LogicJSONArray());
                copy.Home.SetUncompressedHomeJSON(LogicJSONParser.CreateJSONString(village));
            }

            var view = new LogicGameMode();
            try
            {
                view.LoadVisitState(copy.Home, copy.HomeOwnerAvatar, copy.PlayerAvatar, 0, 0, timestamp);
                return Snapshot(view.GetLevel(), view.GetLevel().GetDefensiveLayout());
            }
            finally
            {
                view.Destruct();
            }
        }

        internal static LogicJSONObject Snapshot(LogicLevel level, int layout)
        {
            var snapshot = new LogicJSONObject();
            level.GetGameObjectManagerAt(1).SaveToSnapshot(snapshot, layout);
            snapshot.Put("unlocked_stages", new LogicJSONNumber(level.GetMaxUnlockedStage(1)));
            return snapshot;
        }

        /// <summary>Stream puts the result into the clan chat. Without one it opens the challenge again.</summary>
        internal static async Task EndChallenge(GameBuilderBaseAttackState challenge, BuilderBaseResultMessage result, string attacker)
        {
            var report = new AllianceChallengeReportMessage
            {
                AccountId = challenge.ChallengeAllianceId,
                StreamId = challenge.ChallengeStreamId,
                LiveReplayId = challenge.ChallengeAttemptId
            };
            if (result != null)
            {
                report.ReplayJSON = result.ReplayJSON;
                report.BattleLog = result.BattleLog;
                report.AttackerName = attacker;
                report.Stars = result.Stars;
                report.Destruction = result.Destruction;
                await ChallengeResults.SaveAsync(report);
            }
            ServerMessageManager.SendMessage(report, 11);
        }

        internal LogicBuilderBaseBattleNextStageCommand NextStage()
        {
            if (this.m_nextStage == null)
                return null;

            // The native command has no setter for the wire payload. Keep the plain copy for the replay.
            ZLibHelper.CompressInZLibFormat(Encoding.UTF8.GetBytes(this.m_nextStage), out byte[] compressed);
            ByteStream stream = new ByteStream(compressed.Length + 16);
            stream.WriteVInt(-1);
            stream.WriteVInt(0);
            stream.WriteBoolean(true);
            stream.WriteBytes(compressed, compressed.Length);
            stream.WriteVInt(1);
            stream.ResetOffset();

            var command = new LogicBuilderBaseBattleNextStageCommand();
            command.Decode(stream);
            command.SetUncompressedHomeJson(this.m_nextStage);
            return command;
        }

        internal BuilderBaseResultMessage Result(LogicGameMode battle, LogicArrayList<AvatarChange> changes)
        {
            var level = battle.GetLevel();
            var player = level.GetPlayerAvatar();
            var log = level.GetBattleLog();
            var result = new BuilderBaseResultMessage
            {
                AccountId = player.GetId(),
                GamesTaskId = player.GetAllianceGamesTask()?.InstanceId ?? 0,
                GamesTaskProgress = player.GetAllianceGamesTaskProgress()?.GetProgress() ?? 0,
                BattleId = this.BattleId,
                Stars = 3 * log.GetStage() + log.GetStars(),
                Destruction = 100 * log.GetStage() + log.GetDestructionPercentage(),
                BattleLog = LogicJSONParser.CreateJSONString(log.GenerateAttackerJSON()),
                DefenderBattleLog = LogicJSONParser.CreateJSONString(log.GenerateDefenderJSON()),
                ReplayJSON = LogicJSONParser.CreateJSONString(battle.GetReplay().GetJson(), 1536)
            };

            // Commands 7589 and 7906 notify the avatar only when a choice should persist.
            // A hero switch after deployment changes the combat slot alone.
            for (int i = 0; i < changes.Size(); i++)
                if (changes[i] is CommodityCountAvatarChange { Type: 5 or 12 } change && change.Data?.GetDataType() == LogicDataType.BB_UNIT_SLOT)
                    result.ArmySelections.Add(change);
            return result;
        }

        // Village2AttackManager::receiveMessage (0x1007124CC) starts a direct attack with no fast forward.
        internal static BuilderBaseBattleDataMessage CreateBattleData(GameBuilderBaseAttackState state, int timestamp)
        {
            BuilderBaseBattleDataMessage message = new BuilderBaseBattleDataMessage();
            ByteStream stream = message.GetByteStream();
            stream.WriteVInt(timestamp);
            stream.WriteBoolean(true);
            state.PlayerAvatar.Encode(stream);
            stream.WriteVInt(0);
            stream.WriteVInt(0);
            stream.WriteBoolean(true);
            state.Home.Encode(stream);
            stream.WriteBoolean(state.ChallengeStreamId != null); // Friendly.
            stream.WriteBoolean(true);
            state.HomeOwnerAvatar.Encode(stream);
            return message;
        }
    }
}
