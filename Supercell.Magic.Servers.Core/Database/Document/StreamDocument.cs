namespace Supercell.Magic.Servers.Core.Database.Document
{
    using System;
    using Supercell.Magic.Logic;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class StreamDocument : ServerDocument
    {
        private const string JSON_ATTRIBUTE_OWNER_ID = "ownerId";
        private const string JSON_ATTRIBUTE_TYPE = "type";
        private const string JSON_ATTRIBUTE_CREATE_TIME = "createT";
        private const string JSON_ATTRIBUTE_ENTRY = "entry";
        private const string JSON_ATTRIBUTE_ENTRY_TYPE = "entryT";
        private const string JSON_ATTRIBUTE_REVENGE_ATTEMPT = "revengeAttempt";
        private const string JSON_ATTRIBUTE_WAR_WIRE = "warWire";
        private const string JSON_ATTRIBUTE_BUILDER_BASE_WIRE = "builderBaseWire";
        private const string JSON_ATTRIBUTE_CHALLENGE_SNAPSHOT = "challengeSnapshot";

        public DateTime CreateTime { get; set; }
        public StreamType Type { get; set; }
        public LogicLong OwnerId { get; set; }

        public object Entry { get; set; }

        // The posted Builder Base, see BuilderBaseChallengeSnapshot. The native entry has no field for it.
        public byte[] ChallengeSnapshot { get; set; }
        private string RevengeAttemptId { get; set; }

        // A spent report is a receipt only for the deployment that spent it.
        public BattleReportStreamEntry GetRevengeReport(LogicLong owner, LogicLong target, string attemptId)
        {
            if (!owner.Equals(this.OwnerId) || this.Entry is not BattleReportStreamEntry report || report.IsRemoved() ||
                report.GetStreamEntryType() != AvatarStreamEntryType.DEFENDER_BATTLE_REPORT || !target.Equals(report.GetSenderAvatarId()) ||
                (report.IsRevengeUsed() && (attemptId == null || attemptId != this.RevengeAttemptId)))
                return null;

            return report;
        }

        // Stream spends before the deadline. Home only reads the receipt after it.
        public static StreamDocument ResolveRevenge(LogicLong owner, LogicLong id, LogicLong target, string attemptId, int expiresAt)
        {
            try
            {
                using var db = DatabaseStorage.OpenConnection();
                using var command = db.CreateCommand();
                command.CommandText = "SELECT json FROM documents WHERE bucket='magic-streams' AND doc_key=@key";
                command.Bind("@key", $"stream-{(long)id}");
                StreamDocument ReadReport() => command.ExecuteScalar() is string json ? ServerDocument.Load<StreamDocument>(json) : null;

                // A committed spend is final. WAL readers can confirm it even while
                // another service is writing an unrelated document.
                var document = ReadReport();
                if (document?.GetRevengeReport(owner, target, attemptId)?.IsRevengeUsed() == true)
                {
                    document.Update();
                    return document;
                }

                // Recheck under the writer lock before spending or concluding absence.
                // The deadline is checked by the UPDATE after any wait for the lock.
                using var tx = db.BeginWrite();
                command.Transaction = tx;
                command.CommandText += DatabaseStorage.Dialect.ForUpdate;
                document = ReadReport();
                var report = document?.GetRevengeReport(owner, target, attemptId);
                if (report == null)
                    return null;
                if (!report.IsRevengeUsed())
                {
                    if (expiresAt == 0)
                        return null;
                    document.RevengeAttemptId = attemptId;
                    report.SetRevengeUsed(true);
                    var d = DatabaseStorage.Dialect;
                    command.CommandText = $@"UPDATE documents SET json=@json, cas=cas+1
                        WHERE bucket='magic-streams' AND doc_key=@key AND {d.Now} < @expires";
                    command.Bind("@expires", expiresAt);
                    command.Bind("@json", ServerDocument.Save(document));
                    if (command.ExecuteNonQuery() != 1)
                        return null;
                    tx.Commit();
                }
                document.Update();
                return document;
            }
            catch (Exception exception)
            {
                Logging.Warning("StreamDocument.resolveRevenge: " + exception);
                return null;
            }
        }

        public StreamDocument()
        {
        }

        public StreamDocument(LogicLong id, LogicLong ownerId, StreamEntry entry) : base(id)
        {
            this.CreateTime = DateTime.UtcNow;
            this.OwnerId = ownerId;
            this.Type = StreamType.ALLIANCE;
            this.Entry = entry;

            entry.SetId(id);
        }

        public StreamDocument(LogicLong id, LogicLong ownerId, AvatarStreamEntry entry) : base(id)
        {
            this.CreateTime = DateTime.UtcNow;
            this.OwnerId = ownerId;
            this.Type = StreamType.AVATAR;
            this.Entry = entry;

            entry.SetId(id);
        }

        public StreamDocument(LogicLong id, ReplayStreamEntry entry) : base(id)
        {
            this.CreateTime = DateTime.UtcNow;
            this.OwnerId = new LogicLong();
            this.Type = StreamType.REPLAY;
            this.Entry = entry;
        }

        protected sealed override void Encode(ByteStream stream)
        {
        }

        protected sealed override void Decode(ByteStream stream)
        {
        }

        // These entries inherit StreamEntry.Save, which stores only the common fields.
        private static string GetWireAttribute(StreamEntry entry) => entry switch
        {
            WarSignupStreamEntry or ArrangedWarRequestEntry or ArrangedWarRequestSentEntry => JSON_ATTRIBUTE_WAR_WIRE,
            BuilderBaseReplayStreamEntry or BuilderBaseChallengeStreamEntry or BuilderBaseChallengeDoneStreamEntry => JSON_ATTRIBUTE_BUILDER_BASE_WIRE,
            _ => null
        };

        protected sealed override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONArray ownerIdArray = new LogicJSONArray(2);

            ownerIdArray.Add(new LogicJSONNumber(this.OwnerId.GetHigherInt()));
            ownerIdArray.Add(new LogicJSONNumber(this.OwnerId.GetLowerInt()));

            jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_OWNER_ID, ownerIdArray);
            jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_CREATE_TIME, new LogicJSONString(this.CreateTime.ToString("O")));
            jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_TYPE, new LogicJSONNumber((int) this.Type));

            switch (this.Type)
            {
                case StreamType.ALLIANCE:
                {
                    LogicJSONObject entryObject = new LogicJSONObject();
                    StreamEntry entry = (StreamEntry) this.Entry;

                    jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_ENTRY_TYPE, new LogicJSONNumber((int) entry.GetStreamEntryType()));
                    jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_ENTRY, entryObject);

                    if (this.ChallengeSnapshot != null)
                        jsonObject.Put(JSON_ATTRIBUTE_CHALLENGE_SNAPSHOT, new LogicJSONString(Convert.ToBase64String(this.ChallengeSnapshot)));

                    if (GetWireAttribute(entry) is string wireAttribute)
                    {
                        ByteStream stream = new ByteStream(256);
                        entry.Encode(stream);
                        entryObject.Put(wireAttribute, new LogicJSONString(Convert.ToBase64String(stream.GetByteArray(), 0, stream.GetLength())));
                    }
                    else
                    {
                        entry.Save(entryObject);
                        // Native donation JSON saves the reserved units, but not the outstanding confirmations.
                        if (entry is DonateStreamEntry request && request.GetDonationPendingRequestCount() > 0)
                            jsonObject.Put("pendingDonations", new LogicJSONNumber(request.GetDonationPendingRequestCount()));
                    }
                    break;
                }
                case StreamType.AVATAR:
                {
                    LogicJSONObject entryObject = new LogicJSONObject();
                    AvatarStreamEntry entry = (AvatarStreamEntry) this.Entry;
                    if (this.RevengeAttemptId != null)
                        jsonObject.Put(JSON_ATTRIBUTE_REVENGE_ATTEMPT, new LogicJSONString(this.RevengeAttemptId));

                    jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_ENTRY_TYPE, new LogicJSONNumber((int) entry.GetStreamEntryType()));
                    jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_ENTRY, entryObject);

                    // Builder Base has a complete wire format, but inherits the sender-only JSON format.
                    if (entry is BuilderBaseBattleReportStreamEntry)
                    {
                        var stream = new ByteStream(256);
                        entry.Encode(stream);
                        entryObject.Put(JSON_ATTRIBUTE_BUILDER_BASE_WIRE, new LogicJSONString(Convert.ToBase64String(stream.GetByteArray(), 0, stream.GetLength())));
                    }
                    else
                    {
                        entry.Save(entryObject);
                    }
                    break;
                }
                case StreamType.REPLAY:
                {
                    LogicJSONObject entryObject = new LogicJSONObject();
                    ReplayStreamEntry entry = (ReplayStreamEntry) this.Entry;

                    jsonObject.Put(StreamDocument.JSON_ATTRIBUTE_ENTRY, entryObject);

                    entry.Save(entryObject);

                    break;
                }
            }
        }

        protected sealed override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONArray ownerIdArray = jsonObject.GetJSONArray(StreamDocument.JSON_ATTRIBUTE_OWNER_ID);

            this.OwnerId = new LogicLong(ownerIdArray.GetJSONNumber(0).GetIntValue(), ownerIdArray.GetJSONNumber(1).GetIntValue());
            this.CreateTime = TimeUtil.ParseUtc(jsonObject.GetJSONString(StreamDocument.JSON_ATTRIBUTE_CREATE_TIME).GetStringValue());
            this.Type = (StreamType) jsonObject.GetJSONNumber(StreamDocument.JSON_ATTRIBUTE_TYPE).GetIntValue();

            switch (this.Type)
            {
                case StreamType.ALLIANCE:
                {
                    StreamEntry entry = StreamEntryFactory.CreateStreamEntryByType((StreamEntryType) jsonObject.GetJSONNumber(StreamDocument.JSON_ATTRIBUTE_ENTRY_TYPE).GetIntValue());
                    LogicJSONObject entryObject = jsonObject.GetJSONObject(StreamDocument.JSON_ATTRIBUTE_ENTRY);
                    if (jsonObject.GetJSONString(JSON_ATTRIBUTE_CHALLENGE_SNAPSHOT) is LogicJSONString snapshot)
                        this.ChallengeSnapshot = Convert.FromBase64String(snapshot.GetStringValue());

                    if (GetWireAttribute(entry) is string wireAttribute && entryObject.GetJSONString(wireAttribute) is LogicJSONString wire)
                    {
                        byte[] bytes = Convert.FromBase64String(wire.GetStringValue());
                        entry.Decode(new ByteStream(bytes, bytes.Length));
                        // Stream closes the accepted ones again from its reservations, as it does for the main village.
                        if (entry is BuilderBaseChallengeStreamEntry challenge)
                            challenge.SetClosed(false);
                    }
                    else
                    {
                        entry.Load(entryObject);
                        if (entry is DonateStreamEntry request)
                            request.SetDonationPendingRequestCount(jsonObject.GetJSONNumber("pendingDonations")?.GetIntValue() ?? 0);
                    }

                    entry.SetId(this.Id);
                    this.Entry = entry;
                    break;
                }
                case StreamType.AVATAR:
                {
                    this.RevengeAttemptId = jsonObject.GetJSONString(JSON_ATTRIBUTE_REVENGE_ATTEMPT)?.GetStringValue();
                    AvatarStreamEntry entry =
                        AvatarStreamEntryFactory.CreateStreamEntryByType((AvatarStreamEntryType) jsonObject.GetJSONNumber(StreamDocument.JSON_ATTRIBUTE_ENTRY_TYPE).GetIntValue());
                    var saved = jsonObject.GetJSONObject(StreamDocument.JSON_ATTRIBUTE_ENTRY);
                    if (entry is BuilderBaseBattleReportStreamEntry && saved.GetJSONString(JSON_ATTRIBUTE_BUILDER_BASE_WIRE) is LogicJSONString wire)
                    {
                        byte[] bytes = Convert.FromBase64String(wire.GetStringValue());
                        entry.Decode(new ByteStream(bytes, bytes.Length));
                    }
                    else
                    {
                        entry.Load(saved);
                    }
                    entry.SetId(this.Id);
                    this.Entry = entry;
                    break;
                }
                case StreamType.REPLAY:
                {
                    ReplayStreamEntry entry = new ReplayStreamEntry();
                    entry.Load(jsonObject.GetJSONObject(StreamDocument.JSON_ATTRIBUTE_ENTRY));
                    this.Entry = entry;
                    break;
                }
            }
        }

        public void Update()
        {
            switch (this.Type)
            {
                case StreamType.ALLIANCE:
                    ((StreamEntry) this.Entry).SetAgeSeconds((int) DateTime.UtcNow.Subtract(this.CreateTime).TotalSeconds);
                    break;
                case StreamType.AVATAR:
                    ((AvatarStreamEntry) this.Entry).SetAgeSeconds((int) DateTime.UtcNow.Subtract(this.CreateTime).TotalSeconds);
                    break;
            }
        }
    }

    public class ReplayStreamEntry
    {
        public const string JSON_ATTRIBUTE_STREAM_DATA = "data";
        public const string JSON_ATTRIBUTE_STREAM_VERSION = "version";

        private byte[] m_streamData;
        private int m_majorVersion;
        private int m_buildVersion;
        private int m_contentVersion;

        public ReplayStreamEntry()
        {
        }

        public ReplayStreamEntry(byte[] streamData)
        {
            this.m_streamData = streamData;
            this.m_majorVersion = LogicVersion.MAJOR_VERSION;
            this.m_buildVersion = LogicVersion.BUILD_VERSION;
            this.m_contentVersion = ResourceManager.GetContentVersion();
        }

        public byte[] GetStreamData()
        {
            return this.m_streamData;
        }

        public int GetMajorVersion()
        {
            return this.m_majorVersion;
        }

        public int GetBuildVersion()
        {
            return this.m_buildVersion;
        }

        public int GetContentVersion()
        {
            return this.m_contentVersion;
        }

        public void Save(LogicJSONObject jsonObject)
        {
            jsonObject.Put(ReplayStreamEntry.JSON_ATTRIBUTE_STREAM_DATA, new LogicJSONString(Convert.ToBase64String(this.m_streamData)));

            LogicJSONArray versionArray = new LogicJSONArray(3);

            versionArray.Add(new LogicJSONNumber(this.m_majorVersion));
            versionArray.Add(new LogicJSONNumber(this.m_buildVersion));
            versionArray.Add(new LogicJSONNumber(this.m_contentVersion));

            jsonObject.Put(ReplayStreamEntry.JSON_ATTRIBUTE_STREAM_VERSION, versionArray);
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_streamData = Convert.FromBase64String(jsonObject.GetJSONString(ReplayStreamEntry.JSON_ATTRIBUTE_STREAM_DATA).GetStringValue());

            LogicJSONArray versionArray = jsonObject.GetJSONArray(ReplayStreamEntry.JSON_ATTRIBUTE_STREAM_VERSION);

            this.m_majorVersion = versionArray.GetJSONNumber(0).GetIntValue();
            this.m_buildVersion = versionArray.GetJSONNumber(1).GetIntValue();
            this.m_contentVersion = versionArray.GetJSONNumber(2).GetIntValue();
        }
    }

    public enum StreamType
    {
        ALLIANCE,
        AVATAR,
        REPLAY
    }
}