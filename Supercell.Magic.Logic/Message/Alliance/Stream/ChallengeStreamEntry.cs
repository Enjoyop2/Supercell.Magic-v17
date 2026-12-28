namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using System;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class ChallengeStreamEntry : StreamEntry
    {
        private string m_message;
        private string m_value104;
        private int m_value120;
        private int m_liveViewers;
        private bool m_closed;
        private int m_validityInSeconds;
        private LogicData m_battleModifierData;
        private bool m_warLayout;
        private byte[] m_snapshotHomeJSON;
        private LogicLong m_liveReplayId;

        public ChallengeStreamEntry()
        {
            this.m_value104 = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_message = stream.ReadString(900000);
            this.m_value104 = stream.ReadStringReference(900000);
            this.m_value120 = stream.ReadVInt();
            this.m_liveViewers = stream.ReadVInt();
            this.m_closed = stream.ReadBoolean();
            this.m_validityInSeconds = stream.ReadVInt();

            if (!stream.IsAtEnd())
            {
                this.m_battleModifierData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_message);
            encoder.WriteStringReference(this.m_value104);
            encoder.WriteVInt(this.m_value120);
            encoder.WriteVInt(this.m_liveViewers);
            encoder.WriteBoolean(this.m_closed);
            encoder.WriteVInt(this.m_validityInSeconds);
            ByteStreamHelper.WriteDataReference(encoder, this.m_battleModifierData);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_message = null;
            this.m_value104 = string.Empty;
            this.m_value120 = 0;
            this.m_liveViewers = 0;
            this.m_closed = false;
            this.m_validityInSeconds = 0;
            this.m_battleModifierData = null;
            this.m_warLayout = false;
            this.m_snapshotHomeJSON = null;
            this.m_liveReplayId = null;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public int GetLiveViewers()
        {
            return this.m_liveViewers;
        }

        public void SetLiveViewers(int value)
        {
            this.m_liveViewers = value;
        }

        public bool GetClosed()
        {
            return this.m_closed;
        }

        public void SetClosed(bool value)
        {
            this.m_closed = value;
        }

        public int GetValidityInSeconds()
        {
            return this.m_validityInSeconds;
        }

        public void SetValidityInSeconds(int value)
        {
            this.m_validityInSeconds = value;
        }

        public LogicData GetBattleModifierData()
        {
            return this.m_battleModifierData;
        }

        public void SetBattleModifierData(LogicData value)
        {
            this.m_battleModifierData = value;
        }

        public bool IsWarLayout()
        {
            return this.m_warLayout;
        }

        public void SetWarLayout(bool value)
        {
            this.m_warLayout = value;
        }

        public byte[] GetSnapshotHomeJSON()
        {
            return this.m_snapshotHomeJSON;
        }

        public void SetSnapshotHomeJSON(byte[] value)
        {
            this.m_snapshotHomeJSON = value;
        }

        public LogicLong GetLiveReplayId()
        {
            return this.m_liveReplayId;
        }

        public void SetLiveReplayId(LogicLong value)
        {
            this.m_liveReplayId = value;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.CHALLENGE;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("ChallengeStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_message = jsonObject.GetJSONString("message").GetStringValue();
            this.m_snapshotHomeJSON = Convert.FromBase64String(jsonObject.GetJSONString("snapshot_home").GetStringValue());
            this.m_warLayout = jsonObject.GetJSONBoolean("war_layout").IsTrue();
            this.m_battleModifierData = LogicJSONHelper.GetLogicData(jsonObject, "battle_modifier", null);
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("message", new LogicJSONString(this.m_message));
            jsonObject.Put("snapshot_home", new LogicJSONString(Convert.ToBase64String(this.m_snapshotHomeJSON)));
            jsonObject.Put("war_layout", new LogicJSONBoolean(this.m_warLayout));

            if (this.m_battleModifierData != null)
            {
                jsonObject.Put("battle_modifier", new LogicJSONNumber(this.m_battleModifierData.GetGlobalID()));
            }
        }
    }
}