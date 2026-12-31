namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class ChallengeDoneStreamEntry : StreamEntry
    {
        private string m_battleLogJSON;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;
        private int m_value128;
        private bool m_value132;
        private LogicLong m_replayId;
        private int m_replayShardId;

        public ChallengeDoneStreamEntry()
        {
            this.m_replayShardId = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_battleLogJSON = stream.ReadString(900000);
            this.m_majorVersion = stream.ReadVInt();
            this.m_minorVersion = stream.ReadVInt();
            this.m_contentVersion = stream.ReadVInt();
            this.m_value128 = stream.ReadVInt();
            this.m_value132 = stream.ReadBoolean();

            this.m_replayId = null;
            if (stream.ReadBoolean())
            {
                this.m_replayShardId = stream.ReadVInt();
                this.m_replayId = stream.ReadLong();
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_battleLogJSON);
            encoder.WriteVInt(this.m_majorVersion);
            encoder.WriteVInt(this.m_minorVersion);
            encoder.WriteVInt(this.m_contentVersion);
            encoder.WriteVInt(this.m_value128);
            encoder.WriteBoolean(this.m_value132);

            if (this.m_replayId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteVInt(this.m_replayShardId);
                encoder.WriteLong(this.m_replayId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_battleLogJSON = null;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
            this.m_value128 = 0;
            this.m_value132 = false;
            this.m_replayId = null;
            this.m_replayShardId = -1;
        }

        public string GetBattleLogJSON()
        {
            return this.m_battleLogJSON;
        }

        public void SetBattleLogJSON(string value)
        {
            this.m_battleLogJSON = value;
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

        public LogicLong GetReplayId()
        {
            return this.m_replayId;
        }

        public void SetReplayId(LogicLong value)
        {
            this.m_replayId = value;
        }

        public int GetReplayShardId()
        {
            return this.m_replayShardId;
        }

        public void SetReplayShardId(int value)
        {
            this.m_replayShardId = value;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.CHALLENGE_DONE;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("ChallengeDoneStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_battleLogJSON = jsonObject.GetJSONString("battleLog").GetStringValue();
            this.m_majorVersion = jsonObject.GetJSONNumber("replay_major_v").GetIntValue();
            this.m_minorVersion = jsonObject.GetJSONNumber("replay_build_v").GetIntValue();
            this.m_contentVersion = jsonObject.GetJSONNumber("replay_content_v").GetIntValue();

            this.m_value128 = LogicJSONHelper.GetInt(jsonObject, "value128", 0, false);
            this.m_value132 = LogicJSONHelper.GetBool(jsonObject, "value132");

            LogicJSONNumber replayShardId = jsonObject.GetJSONNumber("replay_shard_id");

            if (replayShardId != null)
            {
                this.m_replayShardId = replayShardId.GetIntValue();
                this.m_replayId = new LogicLong(jsonObject.GetJSONNumber("replay_id_hi").GetIntValue(), jsonObject.GetJSONNumber("replay_id_lo").GetIntValue());
            }
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("battleLog", new LogicJSONString(this.m_battleLogJSON));
            jsonObject.Put("replay_major_v", new LogicJSONNumber(this.m_majorVersion));
            jsonObject.Put("replay_build_v", new LogicJSONNumber(this.m_minorVersion));
            jsonObject.Put("replay_content_v", new LogicJSONNumber(this.m_contentVersion));
            jsonObject.Put("value128", new LogicJSONNumber(this.m_value128));
            jsonObject.Put("value132", new LogicJSONBoolean(this.m_value132));

            if (this.m_replayId != null)
            {
                jsonObject.Put("replay_shard_id", new LogicJSONNumber(this.m_replayShardId));
                jsonObject.Put("replay_id_hi", new LogicJSONNumber(this.m_replayId.GetHigherInt()));
                jsonObject.Put("replay_id_lo", new LogicJSONNumber(this.m_replayId.GetLowerInt()));
            }
        }
    }
}