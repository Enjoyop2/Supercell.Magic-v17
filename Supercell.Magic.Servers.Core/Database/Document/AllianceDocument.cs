namespace Supercell.Magic.Servers.Core.Database.Document
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Servers.Core.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceDocument : ServerDocument
    {
        private const string JSON_ATTRIBUTE_DESCRIPTION = "description";
        private const string JSON_ATTRIBUTE_MEMBERS = "members";
        private const string JSON_ATTRIBUTE_MEMBER_JOIN_TIME = "joinTime";
        private const string JSON_ATTRIBUTE_KICKED_MEMBER_TIMES = "kickedMembers";
        private const string JSON_ATTRIBUTE_KICKED_MEMBER_TIMES_ID = "id";
        private const string JSON_ATTRIBUTE_KICKED_MEMBER_TIMES_TIME = "t";
        private const string JSON_ATTRIBUTE_STREAM_ENTRY_LIST = "streams";
        private const string JSON_ATTRIBUTE_STREAM_ENTRY_TYPE = "type";
        private const string JSON_ATTRIBUTE_STREAM_ENTRY_ID = "id";
        private const string JSON_ATTRIBUTE_STREAM_ENTRY_SENDER_ID = "sId";

        // A promotion can still be retrying after another war ends. Remember each result
        // with its counters so a delayed delivery cannot award the same win or XP again.
        public HashSet<long> SettledWars { get; } = new();
        public long LastSettledWar { get; set; }
        public AllianceWarHeaderData WarHeader { get; set; }
        public long WarVersion { get; set; }
        public string Description { get; set; }
        public AllianceNoticeState Notice { get; set; }
        public AllianceHeaderEntry Header { get; }
        public Dictionary<long, AllianceMemberEntry> Members { get; }
        public Dictionary<long, DateTime> MemberJoinTimes { get; }
        public Dictionary<long, DateTime> KickedMembersTimes { get; }
        public LogicArrayList<LogicLong> StreamEntryList { get; }

        public AllianceDocument()
        {
            this.Description = string.Empty;
            this.Header = new AllianceHeaderEntry();
            this.Members = new Dictionary<long, AllianceMemberEntry>();
            this.MemberJoinTimes = new Dictionary<long, DateTime>();
            this.KickedMembersTimes = new Dictionary<long, DateTime>();
            this.StreamEntryList = new LogicArrayList<LogicLong>();
        }

        public AllianceDocument(LogicLong id) : base(id)
        {
            this.Description = string.Empty;
            this.Header = new AllianceHeaderEntry();
            this.Header.SetAllianceId(id);
            this.Members = new Dictionary<long, AllianceMemberEntry>();
            this.MemberJoinTimes = new Dictionary<long, DateTime>();
            this.KickedMembersTimes = new Dictionary<long, DateTime>();
            this.StreamEntryList = new LogicArrayList<LogicLong>();
        }

        public bool IsFull()
        {
            return this.Header.GetNumberOfMembers() >= 50;
        }
        
        public int GetMemberAgeInSeconds(LogicLong avatarId)
        {
            return (int) DateTime.UtcNow.Subtract(this.MemberJoinTimes[avatarId]).TotalSeconds;
        }

        protected sealed override void Encode(ByteStream stream)
        {
            throw new NotSupportedException();
        }

        protected sealed override void Decode(ByteStream stream)
        {
            throw new NotSupportedException();
        }

        protected sealed override void Save(LogicJSONObject jsonObject)
        {
            if (this.SettledWars.Count > 0)
            {
                var settled = new LogicJSONArray(this.SettledWars.Count);
                foreach (long warId in this.SettledWars)
                    settled.Add(new LogicJSONNumber(warId));
                jsonObject.Put("settledWars", settled);
            }
            if (this.LastSettledWar != 0)
                jsonObject.Put("lastSettledWar", new LogicJSONNumber(this.LastSettledWar));
            if (this.WarHeader != null)
            {
                var bytes = new ByteStream(48);
                this.WarHeader.Encode(bytes);
                jsonObject.Put("warHeader", new LogicJSONString(Convert.ToBase64String(bytes.GetByteArray(), 0, bytes.GetLength())));
                jsonObject.Put("warVersion", new LogicJSONNumber(this.WarVersion));
            }
            this.Header.Save(jsonObject);
            if (this.Notice != null)
                jsonObject.Put("notice", this.Notice.Save());

            jsonObject.Put(AllianceDocument.JSON_ATTRIBUTE_DESCRIPTION, new LogicJSONString(this.Description));

            LogicJSONArray memberArray = new LogicJSONArray(this.Members.Count);

            foreach (AllianceMemberEntry entry in this.Members.Values)
            {
                LogicJSONObject memberObject = entry.Save();

                if (this.MemberJoinTimes.TryGetValue(entry.GetAvatarId(), out DateTime joinTime))
                    memberObject.Put(AllianceDocument.JSON_ATTRIBUTE_MEMBER_JOIN_TIME, new LogicJSONString(joinTime.ToString("O")));

                memberArray.Add(memberObject);
            }

            jsonObject.Put(AllianceDocument.JSON_ATTRIBUTE_MEMBERS, memberArray);

            LogicJSONArray kickedMemberTimeArray = new LogicJSONArray(this.KickedMembersTimes.Count);

            foreach (KeyValuePair<long, DateTime> entry in this.KickedMembersTimes)
            {
                LogicJSONObject entryObject = new LogicJSONObject();
                LogicJSONArray idArray = new LogicJSONArray(2);

                idArray.Add(new LogicJSONNumber((int) (entry.Key >> 32)));
                idArray.Add(new LogicJSONNumber((int) (entry.Key)));

                entryObject.Put(AllianceDocument.JSON_ATTRIBUTE_KICKED_MEMBER_TIMES_ID, idArray);
                entryObject.Put(AllianceDocument.JSON_ATTRIBUTE_KICKED_MEMBER_TIMES_TIME, new LogicJSONString(entry.Value.ToString("O")));

                kickedMemberTimeArray.Add(entryObject);
            }

            jsonObject.Put(AllianceDocument.JSON_ATTRIBUTE_KICKED_MEMBER_TIMES, kickedMemberTimeArray);

            LogicJSONArray streamArray = new LogicJSONArray(this.StreamEntryList.Size());

            for (int i = 0; i < this.StreamEntryList.Size(); i++)
            {
                LogicLong id = this.StreamEntryList[i];
                LogicJSONArray idArray = new LogicJSONArray(2);

                idArray.Add(new LogicJSONNumber(id.GetHigherInt()));
                idArray.Add(new LogicJSONNumber(id.GetLowerInt()));

                streamArray.Add(idArray);
            }

            jsonObject.Put(AllianceDocument.JSON_ATTRIBUTE_STREAM_ENTRY_LIST, streamArray);
        }

        protected sealed override void Load(LogicJSONObject jsonObject)
        {
            this.LastSettledWar = jsonObject.GetJSONNumber("lastSettledWar")?.GetLongValue() ?? 0;
            this.SettledWars.Clear();
            if (this.LastSettledWar != 0)
                this.SettledWars.Add(this.LastSettledWar);
            if (jsonObject.GetJSONArray("settledWars") is LogicJSONArray settled)
            {
                for (int i = 0; i < settled.Size(); i++)
                    this.SettledWars.Add(settled.GetJSONNumber(i).GetLongValue());
            }
            if (jsonObject.GetJSONString("warHeader") is LogicJSONString encoded)
            {
                byte[] bytes = Convert.FromBase64String(encoded.GetStringValue());
                this.WarHeader = new AllianceWarHeaderData();
                this.WarHeader.Decode(new ByteStream(bytes, bytes.Length));
                this.WarVersion = jsonObject.GetJSONNumber("warVersion")?.GetLongValue() ?? 0;
            }
            this.Header.Load(jsonObject);
            if (jsonObject.GetJSONObject("notice") is LogicJSONObject notice)
                this.Notice = AllianceNoticeState.Load(notice);
            this.Header.SetAllianceId(this.Id);
            this.Description = jsonObject.GetJSONString(AllianceDocument.JSON_ATTRIBUTE_DESCRIPTION).GetStringValue();

            LogicJSONArray memberArray = jsonObject.GetJSONArray(AllianceDocument.JSON_ATTRIBUTE_MEMBERS);

            for (int i = 0; i < memberArray.Size(); i++)
            {
                AllianceMemberEntry allianceMemberEntry = new AllianceMemberEntry();
                allianceMemberEntry.Load(memberArray.GetJSONObject(i));
                this.Members.Add(allianceMemberEntry.GetAvatarId(), allianceMemberEntry);

                LogicJSONString joinTime = memberArray.GetJSONObject(i).GetJSONString(AllianceDocument.JSON_ATTRIBUTE_MEMBER_JOIN_TIME);

                // Nobody knows when a member joined before the time was saved. Three days ago is the latest time at which the client does not call them new.
                this.MemberJoinTimes.Add(allianceMemberEntry.GetAvatarId(), joinTime != null
                                             ? TimeUtil.ParseUtc(joinTime.GetStringValue())
                                             : DateTime.UtcNow.AddDays(-3));
            }

            LogicJSONArray kickedMemberTimeArray = jsonObject.GetJSONArray(AllianceDocument.JSON_ATTRIBUTE_KICKED_MEMBER_TIMES);

            for (int i = 0; i < kickedMemberTimeArray.Size(); i++)
            {
                LogicJSONObject obj = kickedMemberTimeArray.GetJSONObject(i);
                LogicJSONArray avatarIdArray = obj.GetJSONArray(AllianceDocument.JSON_ATTRIBUTE_KICKED_MEMBER_TIMES_ID);
                LogicLong avatarId = new LogicLong(avatarIdArray.GetJSONNumber(0).GetIntValue(), avatarIdArray.GetJSONNumber(1).GetIntValue());
                DateTime kickTime = TimeUtil.ParseUtc(obj.GetJSONString(AllianceDocument.JSON_ATTRIBUTE_KICKED_MEMBER_TIMES_TIME).GetStringValue());

                this.KickedMembersTimes.Add(avatarId, kickTime);
            }

            LogicJSONArray streamArray = jsonObject.GetJSONArray(AllianceDocument.JSON_ATTRIBUTE_STREAM_ENTRY_LIST);

            for (int i = 0; i < streamArray.Size(); i++)
            {
                LogicJSONArray avatarIdArray = streamArray.GetJSONArray(i);
                LogicLong id = new LogicLong(avatarIdArray.GetJSONNumber(0).GetIntValue(), avatarIdArray.GetJSONNumber(1).GetIntValue());

                this.StreamEntryList.Add(id);
            }
        }
    }
}