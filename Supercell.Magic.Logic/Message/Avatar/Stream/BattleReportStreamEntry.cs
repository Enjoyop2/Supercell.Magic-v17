namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class BattleReportStreamEntry : AvatarStreamEntry
    {
        private int m_value124;
        private string m_battleLogJSON;
        private string m_replayJSON;
        private bool m_revengeUsed;
        private int m_value76;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;
        private string m_allianceName;
        private int m_replayShardId;
        private LogicLong m_replayId;
        private bool m_value128;
        private readonly AvatarStreamEntryType m_streamEntryType;

        public BattleReportStreamEntry(AvatarStreamEntryType streamEntryType)
        {
            this.m_streamEntryType = streamEntryType;
            this.m_allianceName = string.Empty;
            this.m_replayShardId = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_battleLogJSON = stream.ReadString(900000);
            this.m_revengeUsed = stream.ReadBoolean();
            this.m_value76 = stream.ReadInt();
            this.m_majorVersion = stream.ReadInt();
            this.m_minorVersion = stream.ReadInt();
            this.m_contentVersion = stream.ReadInt();
            this.m_allianceName = stream.ReadStringReference(900000);

            this.m_replayId = null;
            if (stream.ReadBoolean())
            {
                this.m_replayShardId = stream.ReadInt();
                this.m_replayId = stream.ReadLong();
            }

            this.m_value128 = stream.ReadBoolean();
            this.m_value124 = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_battleLogJSON);
            encoder.WriteBoolean(this.m_revengeUsed);
            encoder.WriteInt(this.m_value76);
            encoder.WriteInt(this.m_majorVersion);
            encoder.WriteInt(this.m_minorVersion);
            encoder.WriteInt(this.m_contentVersion);
            encoder.WriteStringReference(this.m_allianceName);

            if (this.m_replayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteInt(this.m_replayShardId);
                encoder.WriteLong(this.m_replayId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteBoolean(this.m_value128);
            encoder.WriteInt(this.m_value124);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_battleLogJSON = null;
            this.m_replayJSON = null;
            this.m_revengeUsed = false;
            this.m_value76 = 0;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
            this.m_allianceName = string.Empty;
            this.m_replayShardId = -1;
            this.m_replayId = null;
            this.m_value128 = false;
            this.m_value124 = 0;
        }

        public string GetBattleLogJSON()
        {
            return this.m_battleLogJSON;
        }

        public void SetBattleLogJSON(string value)
        {
            this.m_battleLogJSON = value;
        }

        public string GetReplayJSON()
        {
            return this.m_replayJSON;
        }

        public bool IsRevengeUsed()
        {
            return this.m_revengeUsed;
        }

        public void SetRevengeUsed(bool value)
        {
            this.m_revengeUsed = value;
        }

        public int GetMajorVersion()
        {
            return this.m_majorVersion;
        }

        public void SetMajorVersion(int value)
        {
            this.m_majorVersion = value;
        }

        public int GetMinorVersion()
        {
            return this.m_minorVersion;
        }

        public void SetMinorVersion(int value)
        {
            this.m_minorVersion = value;
        }

        public int GetContentVersion()
        {
            return this.m_contentVersion;
        }

        public void SetContentVersion(int value)
        {
            this.m_contentVersion = value;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public int GetReplayShardId()
        {
            return this.m_replayShardId;
        }

        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public LogicLong GetReplayId()
        {
            return this.m_replayId;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return this.m_streamEntryType;
        }

        public override void UpdateStateFrom(AvatarStreamEntry entry)
        {
            if (entry.GetStreamEntryType() == AvatarStreamEntryType.DEFENDER_BATTLE_REPORT ||
                entry.GetStreamEntryType() == AvatarStreamEntryType.ATTACKER_BATTLE_REPORT)
            {
                BattleReportStreamEntry battleReportEntry = (BattleReportStreamEntry) entry;

                this.m_revengeUsed = battleReportEntry.m_revengeUsed;
                this.m_replayShardId = battleReportEntry.m_replayId != null ? battleReportEntry.m_replayShardId : -1;
                this.m_replayId = battleReportEntry.m_replayId?.Clone();
            }
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("BattleReportStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_battleLogJSON = jsonObject.GetJSONString("battle_log").GetStringValue();
            this.m_majorVersion = jsonObject.GetJSONNumber("major_v").GetIntValue();
            this.m_minorVersion = jsonObject.GetJSONNumber("build_v").GetIntValue();
            this.m_contentVersion = jsonObject.GetJSONNumber("content_v").GetIntValue();
            this.m_replayShardId = jsonObject.GetJSONNumber("replay_shard_id").GetIntValue();
            this.m_revengeUsed = jsonObject.GetJSONBoolean("revenge_used").IsTrue();
            this.m_allianceName = LogicJSONHelper.GetString(jsonObject, "alli_name", string.Empty, false);
            this.m_value76 = LogicJSONHelper.GetInt(jsonObject, "value76", 0);
            this.m_value128 = LogicJSONHelper.GetBool(jsonObject, "value124");

            LogicJSONNumber replayIdHigh = jsonObject.GetJSONNumber("replay_id_hi");

            if (replayIdHigh != null)
            {
                this.m_replayId = new LogicLong(replayIdHigh.GetIntValue(), jsonObject.GetJSONNumber("replay_id_lo").GetIntValue());
            }
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("battle_log", new LogicJSONString(this.m_battleLogJSON));
            jsonObject.Put("major_v", new LogicJSONNumber(this.m_majorVersion));
            jsonObject.Put("build_v", new LogicJSONNumber(this.m_minorVersion));
            jsonObject.Put("content_v", new LogicJSONNumber(this.m_contentVersion));
            jsonObject.Put("replay_shard_id", new LogicJSONNumber(this.m_replayShardId));
            jsonObject.Put("revenge_used", new LogicJSONBoolean(this.m_revengeUsed));
            jsonObject.Put("alli_name", new LogicJSONString(this.m_allianceName));
            jsonObject.Put("value76", new LogicJSONNumber(this.m_value76));
            jsonObject.Put("value124", new LogicJSONBoolean(this.m_value128));

            if (this.m_replayId != null)
            {
                jsonObject.Put("replay_id_hi", new LogicJSONNumber(this.m_replayId.GetHigherInt()));
                jsonObject.Put("replay_id_lo", new LogicJSONNumber(this.m_replayId.GetLowerInt()));
            }
        }

        public int GetValue124() => this.m_value124;
        public void SetValue124(int value) => this.m_value124 = value;
    }
}
