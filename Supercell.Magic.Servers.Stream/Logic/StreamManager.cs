namespace Supercell.Magic.Servers.Stream.Logic
{
    using System.Collections.Generic;
    using System.Data.Common;
    using System.Threading.Tasks;

    using Supercell.Magic.Servers.Core.Database;

    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Avatar.Stream;

    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Settings;

    using Supercell.Magic.Titan.Math;
    using ReplayStreamEntry = Supercell.Magic.Servers.Core.Database.Document.ReplayStreamEntry;

    public static class StreamManager
    {
        private static Dictionary<long, StreamDocument> m_allianceStreams;
        private static Dictionary<long, StreamDocument> m_avatarStreams;
        private static Dictionary<long, StreamDocument> m_replayStreams;
        private static int[] m_counters;

        public static void Init()
        {
            StreamManager.m_allianceStreams = new Dictionary<long, StreamDocument>();
            StreamManager.m_avatarStreams = new Dictionary<long, StreamDocument>();
            StreamManager.m_replayStreams = new Dictionary<long, StreamDocument>();
            StreamManager.m_counters = ServerStream.StreamDatabase.GetDocumentHigherIDs();

            object locker = new object();

            for (int i = 0; i < EnvironmentSettings.HigherIdCounterSize; i++)
            {
                int highId = i;
                int higherId = 0;

                Parallel.For(1, StreamManager.m_counters[i] + 1, lowId =>
                {
                    LogicLong id = new LogicLong(highId, lowId);
                    IOperationResult<string> result = ServerStream.StreamDatabase.Get(id).Result;

                    if (result.Success)
                    {
                        StreamDocument document = ServerDocument.Load<StreamDocument>(result.Value);

                        if (ServerManager.GetDocumentSocket(11, document.Type == StreamType.REPLAY ? document.Id : document.OwnerId).ServerId == ServerCore.Id)
                        {
                            lock (locker)
                            {
                                switch (document.Type)
                                {
                                    case StreamType.ALLIANCE:
                                        StreamManager.m_allianceStreams.Add(id, document);
                                        break;
                                    case StreamType.AVATAR:
                                        StreamManager.m_avatarStreams.Add(id, document);
                                        break;
                                    case StreamType.REPLAY:
                                        StreamManager.m_replayStreams.Add(id, document);
                                        break;
                                }

                                if (higherId < lowId)
                                    higherId = lowId;
                            }
                        }
                    }
                });

                StreamManager.m_counters[i] = higherId;
            }
        }

        private static LogicLong GetNextStreamId()
        {
            int highId = -1;
            int lowId = -1;

            for (int i = 0; i < StreamManager.m_counters.Length; i++)
            {
                if (lowId == -1 || StreamManager.m_counters[i] < lowId)
                {
                    lowId = StreamManager.m_counters[i];
                    highId = i;
                }
            }

            if (lowId == 0)
                return new LogicLong(highId, StreamManager.m_counters[highId] = ServerCore.Id + 1);
            return new LogicLong(highId, StreamManager.m_counters[highId] += ServerManager.GetServerCount(11));
        }

        public static StreamEntry GetAllianceStream(LogicLong id)
        {
            if (StreamManager.m_allianceStreams.TryGetValue(id, out StreamDocument document))
            {
                document.Update();
                return (StreamEntry) document.Entry;
            }

            return null;
        }

        public static AvatarStreamEntry GetAvatarStream(LogicLong id)
        {
            if (StreamManager.m_avatarStreams.TryGetValue(id, out StreamDocument document))
            {
                document.Update();
                return (AvatarStreamEntry) document.Entry;
            }

            return null;
        }

        // Only the owning Stream shard mutates a report. Its message loop serializes
        // competing claims and the updated report must be durable before admission.
        public static BattleReportStreamEntry ClaimRevenge(LogicLong owner, LogicLong entryId, LogicLong target, string attemptId, int expiresAt)
        {
            if (!m_avatarStreams.TryGetValue(entryId, out var document))
                return null;

            if (attemptId == null)
            {
                document.Update();
                return document.GetRevengeReport(owner, target, null);
            }

            var claimed = StreamDocument.ResolveRevenge(owner, entryId, target, attemptId, expiresAt);
            if (claimed == null)
                return null;
            m_avatarStreams[entryId] = claimed;
            return (BattleReportStreamEntry)claimed.Entry;
        }

        public static ReplayStreamEntry GetReplayStream(LogicLong id)
        {
            if (StreamManager.m_replayStreams.TryGetValue(id, out StreamDocument document))
                return (ReplayStreamEntry) document.Entry;
            return null;
        }

        internal static byte[] GetChallengeSnapshot(LogicLong id) => m_allianceStreams[id].ChallengeSnapshot;

        public static void Create(LogicLong ownerId, StreamEntry entry, byte[] challengeSnapshot = null)
        {
            StreamDocument streamDocument = new StreamDocument(StreamManager.GetNextStreamId(), ownerId, entry) { ChallengeSnapshot = challengeSnapshot };
            StreamManager.m_allianceStreams.Add(streamDocument.Id, streamDocument);
            StreamManager.Save(streamDocument);
        }

        public static void Create(LogicLong ownerId, AvatarStreamEntry entry)
        {
            StreamDocument streamDocument = new StreamDocument(StreamManager.GetNextStreamId(), ownerId, entry);
            StreamManager.m_avatarStreams.Add(streamDocument.Id, streamDocument);
            StreamManager.Save(streamDocument);
        }

        public static bool TryCreateBuilderBaseReport(LogicLong ownerId, BuilderBaseBattleReportStreamEntry report)
        {
            var document = new StreamDocument(GetNextStreamId(), ownerId, report);
            // Game uses the acknowledged report ID to award defense elixir.
            if (!ServerStream.StreamDatabase.Insert(document.Id, ServerDocument.Save(document)).GetAwaiter().GetResult().Success)
                return false;

            m_avatarStreams.Add(document.Id, document);
            return true;
        }

        private static ChallengeDoneStreamEntry CreateResult(AllianceChallengeReportMessage message, LogicLong replayId)
        {
            var result = new ChallengeDoneStreamEntry();
            result.SetBattleLogJSON(message.BattleLog);
            result.SetMajorVersion(LogicVersion.MAJOR_VERSION);
            result.SetMinorVersion(LogicVersion.MINOR_VERSION);
            result.SetContentVersion(ResourceManager.GetContentVersion());
            result.SetReplayShardId(ServerCore.Id);
            result.SetReplayId(replayId);
            return result;
        }

        private static BuilderBaseChallengeDoneStreamEntry CreateBuilderBaseResult(AllianceChallengeReportMessage message, LogicLong replayId)
        {
            var result = new BuilderBaseChallengeDoneStreamEntry();
            result.SetAttackState(2); // Ended, see StreamItem::refreshInternal (0x100120A44).
            result.SetName2(message.AttackerName);
            result.SetStars(message.Stars);
            result.SetDestructionPercentage(message.Destruction);
            result.SetMajorVersion(LogicVersion.MAJOR_VERSION);
            result.SetMinorVersion(LogicVersion.MINOR_VERSION);
            result.SetContentVersion(ResourceManager.GetContentVersion());
            result.SetReplayShardId(ServerCore.Id);
            result.SetReplayId(replayId);
            return result;
        }

        // Stream owns the clan and serializes these transitions. Publish only after both documents
        // and the new clan chat list commit. Deleting the original entry also consumes the attempt.
        public static bool CompleteChallenge(Alliance alliance, StreamEntry challenge, AllianceChallengeReportMessage message, byte[] replay)
        {
            var savedReplay = new StreamDocument(GetNextStreamId(), new ReplayStreamEntry(replay));
            StreamEntry result = challenge is BuilderBaseChallengeStreamEntry
                ? CreateBuilderBaseResult(message, savedReplay.Id)
                : CreateResult(message, savedReplay.Id);
            result.SetSenderAvatarId(challenge.GetSenderAvatarId());
            result.SetHomeId(challenge.GetHomeId());
            result.SetSenderName(challenge.GetSenderName());
            result.SetSenderLevel(challenge.GetSenderLevel());
            result.SetSenderLeagueType(challenge.GetSenderLeagueType());
            result.SetSenderRole(challenge.GetSenderRole());
            var completed = new StreamDocument(GetNextStreamId(), alliance.Id, result);

            var list = alliance.StreamEntryList;
            int index = list.IndexOf(challenge.GetId());
            try
            {
                using var db = DatabaseStorage.OpenConnection();
                using var tx = db.BeginWrite();
                using var cmd = db.CreateCommand();
                cmd.Transaction = tx;
                cmd.CommandText = "DELETE FROM documents WHERE bucket='magic-streams' AND doc_key=@key";
                cmd.Bind("@key", ServerStream.StreamDatabase.BuildKeyName(challenge.GetId()));
                if (cmd.ExecuteNonQuery() != 1)
                    return false;

                foreach (var document in new[] { savedReplay, completed })
                {
                    cmd.Parameters.Clear();
                    cmd.CommandText = @"INSERT INTO documents(bucket,doc_key,id_hi,id_lo,json)
                        VALUES('magic-streams',@key,@hi,@lo,@json)";
                    cmd.Bind("@key", ServerStream.StreamDatabase.BuildKeyName(document.Id));
                    cmd.Bind("@hi", document.Id.GetHigherInt());
                    cmd.Bind("@lo", document.Id.GetLowerInt());
                    cmd.Bind("@json", ServerDocument.Save(document));
                    cmd.ExecuteNonQuery();
                }

                cmd.Parameters.Clear();
                cmd.CommandText = "UPDATE documents SET json=@json, cas=cas+1 WHERE bucket='magic-alliances' AND doc_key=@key";
                cmd.Bind("@key", ServerStream.AllianceDatabase.BuildKeyName(alliance.Id));
                list.Remove(index);
                list.Add(completed.Id);
                try
                {
                    cmd.Bind("@json", ServerDocument.Save(alliance));
                }
                finally
                {
                    list.Remove(list.Size() - 1);
                    list.Add(index, challenge.GetId());
                }
                if (cmd.ExecuteNonQuery() != 1)
                    return false;
                ChallengeReservations.Remove(db, tx, challenge.GetId());
                ChallengeResults.Remove(db, tx, message);
                tx.Commit();
            }
            catch (DbException exception)
            {
                Logging.Warning(exception.Message);
                return false;
            }

            m_replayStreams.Add(savedReplay.Id, savedReplay);
            m_allianceStreams.Add(completed.Id, completed);
            m_allianceStreams.Remove(challenge.GetId());
            alliance.RemoveStreamEntry(challenge.GetId());
            alliance.AddStreamEntry(result);
            return true;
        }

        public static bool TryCreateReplay(byte[] entry, out LogicLong id)
        {
            StreamDocument document = new StreamDocument(GetNextStreamId(), new ReplayStreamEntry(entry));
            if (!ServerStream.StreamDatabase.Insert(document.Id, ServerDocument.Save(document)).GetAwaiter().GetResult().Success)
            {
                id = null;
                return false;
            }

            m_replayStreams.Add(document.Id, document);
            id = document.Id;
            return true;
        }

        public static bool TryCreateWarReplay(byte[] entry, long warId, long liveReplayId, out LogicLong id)
        {
            id = null;
            if (warId <= 0 || liveReplayId == 0)
                return false;

            // Any Stream shard can receive a retry. Reserve the writer before checking
            // the receipt so concurrent deliveries cannot allocate two replay IDs.
            try
            {
                using var db = DatabaseStorage.OpenConnection();
                using var transaction = db.BeginWrite($"war-replay:{warId}:{liveReplayId}");
                using var command = db.CreateCommand();
                command.Transaction = transaction;
                command.CommandText = "SELECT CAST(value AS BIGINT) FROM kv_store WHERE db_name='war-replay-stream' AND kv_key=@key";
                command.Bind("@key", $"{warId}:{liveReplayId}");
                if (command.ExecuteScalar() is long previous)
                {
                    id = previous;
                    return true;
                }

                var document = new StreamDocument(GetNextStreamId(), new ReplayStreamEntry(entry));
                command.CommandText = @"INSERT INTO documents(bucket,doc_key,id_hi,id_lo,json)
                    VALUES('magic-streams',@doc,@hi,@lo,@json)";
                command.Bind("@doc", ServerStream.StreamDatabase.BuildKeyName(document.Id));
                command.Bind("@hi", document.Id.GetHigherInt());
                command.Bind("@lo", document.Id.GetLowerInt());
                command.Bind("@json", ServerDocument.Save(document));
                if (command.ExecuteNonQuery() != 1)
                    return false;

                command.CommandText = "INSERT INTO kv_store(db_name,kv_key,value) VALUES('war-replay-stream',@key,@id)";
                command.Bind("@id", ((long)document.Id).ToString());
                if (command.ExecuteNonQuery() != 1)
                    return false;

                transaction.Commit();
                m_replayStreams.Add(document.Id, document);
                id = document.Id;
                return true;
            }
            catch (DbException)
            {
                return false;
            }
        }

        private static void Save(StreamDocument document)
        {
            ServerStream.StreamDatabase.InsertOrUpdate(document.Id, ServerDocument.Save(document));
        }
        
        public static void Save(StreamEntry entry)
        {
            StreamDocument document = StreamManager.m_allianceStreams[entry.GetId()];
            ServerStream.StreamDatabase.InsertOrUpdate(document.Id, ServerDocument.Save(document));
        }

        public static void Save(AvatarStreamEntry entry)
        {
            StreamDocument document = StreamManager.m_avatarStreams[entry.GetId()];
            ServerStream.StreamDatabase.InsertOrUpdate(document.Id, ServerDocument.Save(document));
        }

        public static void RemoveAllianceStream(LogicLong id)
        {
            if (StreamManager.m_allianceStreams.Remove(id, out StreamDocument document))
                ServerStream.StreamDatabase.Remove(document.Id);
        }

        public static void RemoveAvatarStream(LogicLong id)
        {
            if (StreamManager.m_avatarStreams.Remove(id, out StreamDocument document))
                ServerStream.StreamDatabase.Remove(document.Id);
        }
    }
}