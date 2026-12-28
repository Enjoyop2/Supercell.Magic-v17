namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class ChatTagMeta
    {
        private int m_value0;
        private bool m_value16;
        private LogicLong m_avatarId;

        public void Decode(ByteStream stream)
        {
            this.m_value0 = stream.ReadVInt();
            this.m_value16 = stream.ReadBoolean();

            this.m_avatarId = null;

            if (this.m_value0 == 0)
            {
                if (stream.ReadBoolean())
                {
                    this.m_avatarId = stream.ReadLong();
                }
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value0);
            encoder.WriteBoolean(this.m_value16);

            if (this.m_value0 == 0)
            {
                encoder.WriteBoolean(this.m_avatarId != null);

                if (this.m_avatarId != null)
                {
                    encoder.WriteLong(this.m_avatarId);
                }
            }
        }

        public void Destruct()
        {
            this.m_value0 = 0;
            this.m_value16 = false;
            this.m_avatarId = null;
        }

        public int GetValue0()
        {
            return this.m_value0;
        }

        public void SetValue0(int value)
        {
            this.m_value0 = value;
        }

        public bool GetValue16()
        {
            return this.m_value16;
        }

        public void SetValue16(bool value)
        {
            this.m_value16 = value;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("value0", new LogicJSONNumber(this.m_value0));
            jsonObject.Put("value16", new LogicJSONBoolean(this.m_value16));

            if (this.m_avatarId != null)
            {
                jsonObject.Put("avatar_id_high", new LogicJSONNumber(this.m_avatarId.GetHigherInt()));
                jsonObject.Put("avatar_id_low", new LogicJSONNumber(this.m_avatarId.GetLowerInt()));
            }

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_value0 = LogicJSONHelper.GetInt(jsonObject, "value0");
            this.m_value16 = LogicJSONHelper.GetBool(jsonObject, "value16");

            LogicJSONNumber avatarIdHighObject = jsonObject.GetJSONNumber("avatar_id_high");
            LogicJSONNumber avatarIdLowObject = jsonObject.GetJSONNumber("avatar_id_low");

            if (avatarIdHighObject != null && avatarIdLowObject != null)
            {
                this.m_avatarId = new LogicLong(avatarIdHighObject.GetIntValue(), avatarIdLowObject.GetIntValue());
            }
        }
    }
}
