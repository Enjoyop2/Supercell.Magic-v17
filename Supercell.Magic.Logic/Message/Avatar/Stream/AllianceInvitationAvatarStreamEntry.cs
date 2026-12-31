namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class AllianceInvitationAvatarStreamEntry : AvatarStreamEntry
    {
        private int m_value84;
        private LogicLong m_allianceId;
        private string m_allianceName;
        private int m_allianceBadgeData;
        private LogicLong m_senderHomeId;
        private int m_allianceExpLevel;
        private bool m_friendRequest;

        public AllianceInvitationAvatarStreamEntry()
        {
            this.m_allianceBadgeData = -1;
            this.m_value84 = -1;
            this.m_allianceExpLevel = 1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_allianceId = stream.ReadLong();
            this.m_allianceName = stream.ReadString(900000);
            this.m_allianceBadgeData = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_senderHomeId = stream.ReadLong();
            }

            this.m_allianceExpLevel = stream.ReadInt();
            this.m_friendRequest = stream.ReadBoolean();
            this.m_value84 = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteLong(this.m_allianceId);
            encoder.WriteString(this.m_allianceName);
            encoder.WriteInt(this.m_allianceBadgeData);

            if (this.m_senderHomeId != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_senderHomeId);
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteInt(this.m_allianceExpLevel);
            encoder.WriteBoolean(this.m_friendRequest);
            encoder.WriteInt(this.m_value84);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
            this.m_allianceName = null;
            this.m_allianceBadgeData = -1;
            this.m_senderHomeId = null;
            this.m_allianceExpLevel = 1;
            this.m_friendRequest = false;
            this.m_value84 = -1;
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

        public LogicLong GetSenderHomeId()
        {
            return this.m_senderHomeId;
        }

        public void SetSenderHomeId(LogicLong value)
        {
            this.m_senderHomeId = value;
        }

        public int GetAllianceExpLevel()
        {
            return this.m_allianceExpLevel;
        }

        public void SetAllianceExpLevel(int value)
        {
            this.m_allianceExpLevel = value;
        }

        public bool IsFriendRequest()
        {
            return this.m_friendRequest;
        }

        public void SetFriendRequest(bool value)
        {
            this.m_friendRequest = value;
        }

        public override AvatarStreamEntryType GetStreamEntryType()
        {
            return AvatarStreamEntryType.ALLIANCE_INVITATION;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("AllianceInvitationAvatarStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            LogicJSONNumber allianceIdHighNumber = jsonObject.GetJSONNumber("alli_id_high");
            LogicJSONNumber allianceIdLowNumber = jsonObject.GetJSONNumber("alli_id_low");

            if (allianceIdHighNumber != null && allianceIdLowNumber != null)
            {
                this.m_allianceId = new LogicLong(allianceIdHighNumber.GetIntValue(), allianceIdLowNumber.GetIntValue());
            }

            this.m_allianceName = jsonObject.GetJSONString("alli_name").GetStringValue();
            this.m_allianceBadgeData = jsonObject.GetJSONNumber("alli_badge_id").GetIntValue();
            this.m_allianceExpLevel = jsonObject.GetJSONNumber("alli_level").GetIntValue();

            LogicJSONBoolean friendRequestBoolean = jsonObject.GetJSONBoolean("friend_request");

            // Older saves imply true.
            this.m_friendRequest = friendRequestBoolean == null || friendRequestBoolean.IsTrue();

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
            jsonObject.Put("alli_level", new LogicJSONNumber(this.m_allianceExpLevel));
            jsonObject.Put("friend_request", new LogicJSONBoolean(this.m_friendRequest));

            if (this.m_senderHomeId != null)
            {
                jsonObject.Put("sender_id_high", new LogicJSONNumber(this.m_senderHomeId.GetHigherInt()));
                jsonObject.Put("sender_id_low", new LogicJSONNumber(this.m_senderHomeId.GetLowerInt()));
            }
        }

        public int GetValue84() => this.m_value84;
        public void SetValue84(int value) => this.m_value84 = value;
    }
}
