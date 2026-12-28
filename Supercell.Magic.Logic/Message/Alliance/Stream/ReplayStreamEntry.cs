namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class ReplayStreamEntry : StreamEntry
    {
        private int m_replayShardId;
        private LogicLong m_replayId;
        private bool m_attack;
        private string m_message;
        private string m_opponentName;
        private string m_battleJSON;
        private int m_majorVersion;
        private int m_minorVersion;
        private int m_contentVersion;

        public ReplayStreamEntry()
        {
            this.m_opponentName = string.Empty;
            this.m_battleJSON = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_replayShardId = stream.ReadInt();
            this.m_replayId = stream.ReadLong();
            this.m_attack = stream.ReadBoolean();
            this.m_message = stream.ReadString(900000);
            this.m_opponentName = stream.ReadStringReference(900000);
            this.m_battleJSON = stream.ReadString(900000) ?? string.Empty;
            this.m_majorVersion = stream.ReadInt();
            this.m_minorVersion = stream.ReadInt();
            this.m_contentVersion = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_replayShardId);
            encoder.WriteLong(this.m_replayId);
            encoder.WriteBoolean(this.m_attack);
            encoder.WriteString(this.m_message);
            encoder.WriteStringReference(this.m_opponentName);
            encoder.WriteString(this.m_battleJSON);
            encoder.WriteInt(this.m_majorVersion);
            encoder.WriteInt(this.m_minorVersion);
            encoder.WriteInt(this.m_contentVersion);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_replayShardId = 0;
            this.m_replayId = null;
            this.m_attack = false;
            this.m_message = null;
            this.m_opponentName = string.Empty;
            this.m_battleJSON = string.Empty;
            this.m_majorVersion = 0;
            this.m_minorVersion = 0;
            this.m_contentVersion = 0;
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

        public bool IsAttack()
        {
            return this.m_attack;
        }

        public void SetAttack(bool value)
        {
            this.m_attack = value;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public string GetOpponentName()
        {
            return this.m_opponentName;
        }

        public void SetOpponentName(string value)
        {
            this.m_opponentName = value;
        }

        public string GetBattleJSON()
        {
            return this.m_battleJSON;
        }

        public void SetBattleJSON(string value)
        {
            this.m_battleJSON = value;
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

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.REPLAY;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("ReplayStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_battleJSON = jsonObject.GetJSONString("battleLog").GetStringValue();
            this.m_message = jsonObject.GetJSONString("message").GetStringValue();
            this.m_opponentName = jsonObject.GetJSONString("opponent_name").GetStringValue();
            this.m_attack = jsonObject.GetJSONBoolean("attack").IsTrue();
            this.m_majorVersion = jsonObject.GetJSONNumber("replay_major_v").GetIntValue();
            this.m_minorVersion = jsonObject.GetJSONNumber("replay_build_v").GetIntValue();
            this.m_contentVersion = jsonObject.GetJSONNumber("replay_content_v").GetIntValue();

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
            jsonObject.Put("battleLog", new LogicJSONString(this.m_battleJSON));
            jsonObject.Put("message", new LogicJSONString(this.m_message));
            jsonObject.Put("opponent_name", new LogicJSONString(this.m_opponentName));
            jsonObject.Put("attack", new LogicJSONBoolean(this.m_attack));
            jsonObject.Put("replay_major_v", new LogicJSONNumber(this.m_majorVersion));
            jsonObject.Put("replay_build_v", new LogicJSONNumber(this.m_minorVersion));
            jsonObject.Put("replay_content_v", new LogicJSONNumber(this.m_contentVersion));

            if (this.m_replayId != null)
            {
                jsonObject.Put("replay_shard_id", new LogicJSONNumber(this.m_replayShardId));
                jsonObject.Put("replay_id_hi", new LogicJSONNumber(this.m_replayId.GetHigherInt()));
                jsonObject.Put("replay_id_lo", new LogicJSONNumber(this.m_replayId.GetLowerInt()));
            }
        }
    }
}