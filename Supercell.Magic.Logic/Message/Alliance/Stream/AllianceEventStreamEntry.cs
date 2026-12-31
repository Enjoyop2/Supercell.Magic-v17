namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class AllianceEventStreamEntry : StreamEntry
    {
        private AllianceEventStreamEntryType m_eventType;
        private LogicLong m_eventAvatarId;
        private string m_eventAvatarName;

        public AllianceEventStreamEntry()
        {
            this.m_eventAvatarId = new LogicLong();
            this.m_eventAvatarName = string.Empty;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_eventType = (AllianceEventStreamEntryType) stream.ReadInt();
            this.m_eventAvatarId = stream.ReadLong();
            this.m_eventAvatarName = stream.ReadStringReference(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt((int) this.m_eventType);
            encoder.WriteLong(this.m_eventAvatarId);
            encoder.WriteStringReference(this.m_eventAvatarName);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_eventType = 0;
            this.m_eventAvatarId = new LogicLong();
            this.m_eventAvatarName = string.Empty;
        }

        public AllianceEventStreamEntryType GetEventType()
        {
            return this.m_eventType;
        }

        public void SetEventType(AllianceEventStreamEntryType value)
        {
            this.m_eventType = value;
        }

        public LogicLong GetEventAvatarId()
        {
            return this.m_eventAvatarId;
        }

        public void SetEventAvatarId(LogicLong value)
        {
            this.m_eventAvatarId = value;
        }

        public string GetEventAvatarName()
        {
            return this.m_eventAvatarName;
        }

        public void SetEventAvatarName(string value)
        {
            this.m_eventAvatarName = value;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.ALLIANCE_EVENT;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("AllianceEventStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_eventType = (AllianceEventStreamEntryType) jsonObject.GetJSONNumber("event_type").GetIntValue();

            LogicJSONNumber eventAvatarIdHighObject = jsonObject.GetJSONNumber("event_avatar_id_high");
            LogicJSONNumber eventAvatarIdLowObject = jsonObject.GetJSONNumber("event_avatar_id_low");

            if (eventAvatarIdHighObject != null && eventAvatarIdLowObject != null)
            {
                this.m_eventAvatarId = new LogicLong(eventAvatarIdHighObject.GetIntValue(), eventAvatarIdLowObject.GetIntValue());
                LogicJSONString eventAvatarNameObject = jsonObject.GetJSONString("event_avatar_name");

                if (eventAvatarNameObject != null)
                {
                    this.m_eventAvatarName = eventAvatarNameObject.GetStringValue();
                }
            }
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("event_type", new LogicJSONNumber((int) this.m_eventType));

            if (!this.m_eventAvatarId.IsZero())
            {
                jsonObject.Put("event_avatar_id_high", new LogicJSONNumber(this.m_eventAvatarId.GetHigherInt()));
                jsonObject.Put("event_avatar_id_low", new LogicJSONNumber(this.m_eventAvatarId.GetLowerInt()));
                jsonObject.Put("event_avatar_name", new LogicJSONString(this.m_eventAvatarName));
            }
        }
    }
}