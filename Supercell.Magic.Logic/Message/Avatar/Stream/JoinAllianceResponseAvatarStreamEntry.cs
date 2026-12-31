namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class JoinAllianceResponseAvatarStreamEntry : AvatarStreamEntry
    {
        private int m_value80;
        private LogicLong m_allianceId;
        private string m_allianceName;
        private int m_allianceBadgeData;
        private string m_message;
        private LogicLong m_senderHomeId;
        private bool m_accepted;

        public JoinAllianceResponseAvatarStreamEntry()
        {
            this.m_allianceBadgeData = -1;
            this.m_value80 = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_allianceId = stream.ReadLong();
            this.m_allianceName = stream.ReadString(900000);
            this.m_allianceBadgeData = stream.ReadInt();
            this.m_message = stream.ReadString(900000);

            if (stream.ReadBoolean())
            {
                this.m_senderHomeId = stream.ReadLong();
            }
            this.m_value80 = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteLong(this.m_allianceId);
            encoder.WriteString(this.m_allianceName);
            encoder.WriteInt(this.m_allianceBadgeData);
            encoder.WriteString(this.m_message);

            if (this.m_senderHomeId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_senderHomeId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
            encoder.WriteInt(this.m_value80);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
            this.m_allianceName = null;
            this.m_allianceBadgeData = -1;
            this.m_message = null;
            this.m_senderHomeId = null;
            this.m_accepted = false;
            this.m_value80 = -1;
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value)
        {
            this.m_allianceName = value;
        }

        public int GetAllianceBadgeData()
        {
            return this.m_allianceBadgeData;
        }

        public void SetAllianceBadgeData(int value)
        {
            this.m_allianceBadgeData = value;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public LogicLong GetSenderHomeId()
        {
            return this.m_senderHomeId;
        }

        public void SetSenderHomeId(LogicLong value)
        {
            this.m_senderHomeId = value;
        }

        public bool GetAccepted()
        {
            return this.m_accepted;
        }

        public void SetAccepted(bool value)
        {
            this.m_accepted = value;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.JOIN_ALLIANCE_RESPONSE;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("JoinAllianceResponseAvatarStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            LogicJSONNumber allianceIdHighNumber = jsonObject.GetJSONNumber("alli_id_high");
            LogicJSONNumber allianceIdLowNumber = jsonObject.GetJSONNumber("alli_id_low");

            if (allianceIdHighNumber != null && allianceIdLowNumber != null)
            {
                this.m_allianceId = new LogicLong(allianceIdHighNumber.GetIntValue(), allianceIdLowNumber.GetIntValue());
            }

            this.m_allianceName = LogicJSONHelper.GetString(jsonObject, "alli_name");
            this.m_allianceBadgeData = LogicJSONHelper.GetInt(jsonObject, "alli_badge_id");
            this.m_message = LogicJSONHelper.GetString(jsonObject, "message");

            LogicJSONNumber senderIdHighNumber = jsonObject.GetJSONNumber("sender_id_high");
            LogicJSONNumber senderIdLowNumber = jsonObject.GetJSONNumber("sender_id_low");

            if (senderIdHighNumber != null && senderIdLowNumber != null)
            {
                this.m_senderHomeId = new LogicLong(senderIdHighNumber.GetIntValue(), senderIdLowNumber.GetIntValue());
            }
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("alli_id_high", new LogicJSONNumber(this.m_allianceId.GetHigherInt()));
            jsonObject.Put("alli_id_low", new LogicJSONNumber(this.m_allianceId.GetLowerInt()));
            jsonObject.Put("alli_name", new LogicJSONString(this.m_allianceName));
            jsonObject.Put("alli_badge_id", new LogicJSONNumber(this.m_allianceBadgeData));
            jsonObject.Put("message", new LogicJSONString(this.m_message));

            if (this.m_senderHomeId != null)
            {
                jsonObject.Put("sender_id_high", new LogicJSONNumber(this.m_senderHomeId.GetHigherInt()));
                jsonObject.Put("sender_id_low", new LogicJSONNumber(this.m_senderHomeId.GetLowerInt()));
            }
        }

        public int GetValue80() => this.m_value80;
        public void SetValue80(int value) => this.m_value80 = value;
    }
}
