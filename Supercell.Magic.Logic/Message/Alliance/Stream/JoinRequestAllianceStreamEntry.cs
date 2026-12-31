namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class JoinRequestAllianceStreamEntry : StreamEntry
    {
        private string m_message;
        private string m_responderName;
        private int m_state;
        private int m_value128;
        private LogicLong m_value136;

        public JoinRequestAllianceStreamEntry()
        {
            this.m_responderName = string.Empty;
            this.m_state = 1;
            this.m_value128 = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_message = stream.ReadString(900000);
            this.m_responderName = stream.ReadStringReference(900000);
            this.m_state = stream.ReadInt();
            this.m_value128 = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_value136 = stream.ReadLong();
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_message);
            encoder.WriteStringReference(this.m_responderName);
            encoder.WriteInt(this.m_state);
            encoder.WriteInt(this.m_value128);

            if (this.m_value136 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteLong(this.m_value136);
            }
            else
            {
                encoder.WriteBoolean(false);
            }
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_message = null;
            this.m_responderName = string.Empty;
            this.m_state = 1;
            this.m_value128 = -1;
            this.m_value136 = null;
        }

        public string GetMessage()
        {
            return this.m_message;
        }

        public void SetMessage(string value)
        {
            this.m_message = value;
        }

        public string GetResponderName()
        {
            return this.m_responderName;
        }

        public void SetResponderName(string value)
        {
            this.m_responderName = value;
        }

        public int GetState()
        {
            return this.m_state;
        }

        public void SetState(int value)
        {
            this.m_state = value;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.JOIN_REQUEST;
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("JoinRequestAllianceStreamEntry::load base is NULL");
            }

            base.Load(baseObject);

            this.m_message = jsonObject.GetJSONString("message").GetStringValue();
            this.m_state = jsonObject.GetJSONNumber("state").GetIntValue();

            if (this.m_state != 1)
            {
                this.m_responderName = jsonObject.GetJSONString("responder_name").GetStringValue();
            }

            this.m_value128 = LogicJSONHelper.GetInt(jsonObject, "value128", -1, false);

            LogicJSONNumber value136HighObject = jsonObject.GetJSONNumber("value136_high");

            if (value136HighObject != null)
            {
                this.m_value136 = new LogicLong(value136HighObject.GetIntValue(), jsonObject.GetJSONNumber("value136_low").GetIntValue());
            }
        }

        public override void Save(LogicJSONObject jsonObject)
        {
            LogicJSONObject baseObject = new LogicJSONObject();

            base.Save(baseObject);

            jsonObject.Put("base", baseObject);
            jsonObject.Put("message", new LogicJSONString(this.m_message));
            jsonObject.Put("state", new LogicJSONNumber(this.m_state));

            if (this.m_state != 1)
            {
                jsonObject.Put("responder_name", new LogicJSONString(this.m_responderName));
            }

            jsonObject.Put("value128", new LogicJSONNumber(this.m_value128));

            if (this.m_value136 != null)
            {
                jsonObject.Put("value136_high", new LogicJSONNumber(this.m_value136.GetHigherInt()));
                jsonObject.Put("value136_low", new LogicJSONNumber(this.m_value136.GetLowerInt()));
            }
        }
    }
}