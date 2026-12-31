namespace Supercell.Magic.Logic.Home
{
    using System;
    using Supercell.Magic.Logic.Home.Change;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public class LogicClientHome
    {
        private LogicLong m_homeId;
        private LogicHomeChangeListener m_listener;

        private int m_shieldDurationSeconds;
        private int m_guardDurationSeconds;
        private int m_personalBreakSeconds;
        private int m_legendShieldDurationSeconds;

        private LogicCompressibleString m_compressibleHomeJson;
        private LogicCompressibleString m_compressibleGlobalJson;
        private LogicCompressibleString m_compressibleCalendarJson;
        // A present container can hold a null array.
        private (byte[] Data, int Length)? m_value104;
        private LogicJSONObject m_globalsJsonObject;

        public LogicClientHome()
        {
            this.m_compressibleHomeJson = new LogicCompressibleString();
            this.m_compressibleGlobalJson = new LogicCompressibleString();
            this.m_compressibleCalendarJson = new LogicCompressibleString();

            this.Init();
        }

        public void Destruct()
        {
            if (this.m_compressibleGlobalJson != null)
            {
                this.m_compressibleGlobalJson.Destruct();
                this.m_compressibleGlobalJson = null;
            }

            if (this.m_compressibleCalendarJson != null)
            {
                this.m_compressibleCalendarJson.Destruct();
                this.m_compressibleCalendarJson = null;
            }

            if (this.m_compressibleHomeJson != null)
            {
                this.m_compressibleHomeJson.Destruct();
                this.m_compressibleHomeJson = null;
            }

            if (this.m_listener != null)
            {
                this.m_listener.Destruct();
                this.m_listener = null;
            }

            this.m_homeId = null;
            this.m_value104 = null;
            this.m_globalsJsonObject = null;
        }

        public void Init()
        {
            this.m_homeId = new LogicLong();
            this.m_listener = new LogicHomeChangeListener();
        }

        public virtual void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_homeId);

            encoder.WriteInt(this.m_shieldDurationSeconds);
            encoder.WriteInt(this.m_legendShieldDurationSeconds);
            encoder.WriteInt(this.m_guardDurationSeconds);
            encoder.WriteInt(this.m_personalBreakSeconds);

            this.m_compressibleHomeJson.Encode(encoder);
            this.m_compressibleCalendarJson.Encode(encoder);
            this.m_compressibleGlobalJson.Encode(encoder);
            encoder.WriteBoolean(this.m_value104.HasValue);
            if (this.m_value104 is { } buffer)
                encoder.WriteBytes(buffer.Data, buffer.Length);
        }

        public void Decode(ByteStream stream)
        {
            this.m_homeId = stream.ReadLong();
            this.m_shieldDurationSeconds = stream.ReadInt();
            this.m_legendShieldDurationSeconds = stream.ReadInt();
            this.m_guardDurationSeconds = stream.ReadInt();
            this.m_personalBreakSeconds = stream.ReadInt();

            this.m_compressibleHomeJson.Decode(stream);
            this.m_compressibleCalendarJson.Decode(stream);
            this.m_compressibleGlobalJson.Decode(stream);

            this.m_value104 = null;
            if (stream.ReadBoolean())
            {
                int length = stream.ReadBytesLength();
                this.m_value104 = (stream.ReadBytes(length, 900000), length);
            }
        }

        public LogicLong GetHomeId()
        {
            return this.m_homeId;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        internal int GetLegendShieldDurationSeconds() => this.m_legendShieldDurationSeconds;

        public int GetShieldDurationSeconds()
        {
            return this.m_shieldDurationSeconds;
        }

        public int GetGuardDurationSeconds()
        {
            return this.m_guardDurationSeconds;
        }

        public int GetPersonalBreakSeconds()
        {
            return this.m_personalBreakSeconds;
        }

        public LogicCompressibleString GetEventsJSON()
        {
            return this.m_compressibleCalendarJson;
        }

        public LogicCompressibleString GetGlobalsJSON()
        {
            return this.m_compressibleGlobalJson;
        }

        public LogicCompressibleString GetCompressibleHomeJSON()
        {
            return this.m_compressibleHomeJson;
        }

        public string GetHomeJSON()
        {
            return this.m_compressibleHomeJson.Get();
        }

        public void SetUncompressedHomeJSON(string json)
        {
            this.m_compressibleHomeJson.Set(json);
        }

        public void SetEventsJSON(string json)
        {
            this.m_compressibleCalendarJson.Set(json);
        }

        public void SetGlobalsJSON(string json)
        {
            this.m_compressibleGlobalJson.Set(json);
        }

        public void SetEmptyHomeJSON()
        {
            this.m_compressibleHomeJson.Set("{\"buildings\": []}");
        }

        public byte[] RemoveCompressedHomeJson()
        {
            return this.m_compressibleHomeJson.RemoveCompressed();
        }

        public LogicJSONObject GetGlobalsJsonObject()
        {
            return this.m_globalsJsonObject;
        }

        public void SetGlobalsJsonObject(LogicJSONObject value)
        {
            this.m_globalsJsonObject = value;
        }

        public void SetShieldDurationSeconds(int secs)
        {
            this.m_shieldDurationSeconds = secs;
        }

        public void SetLegendShieldDurationSeconds(int secs)
        {
            this.m_legendShieldDurationSeconds = secs;
        }

        public void SetGuardDurationSeconds(int secs)
        {
            this.m_guardDurationSeconds = secs;
        }

        public void SetPersonalBreakSeconds(int secs)
        {
            this.m_personalBreakSeconds = secs;
        }

        public LogicHomeChangeListener GetChangeListener()
        {
            return this.m_listener;
        }

        public void SetChangeListener(LogicHomeChangeListener listener)
        {
            this.m_listener = listener;
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_homeId != null)
                jsonObject.Put("homeId", new LogicJSONNumber((long) this.m_homeId));
            jsonObject.Put("homeJSON", this.m_compressibleHomeJson.Save());
            LogicJSONObject events = this.m_compressibleCalendarJson.Save();
            if (events.GetObjectCount() > 0)
                jsonObject.Put("eventsJSON", events);
            LogicJSONObject globals = this.m_compressibleGlobalJson.Save();
            if (globals.GetObjectCount() > 0)
                jsonObject.Put("globalsJSON", globals);
            jsonObject.Put("shield_t", new LogicJSONNumber(this.m_shieldDurationSeconds));
            jsonObject.Put("guard_t", new LogicJSONNumber(this.m_guardDurationSeconds));
            jsonObject.Put("personal_break_t", new LogicJSONNumber(this.m_personalBreakSeconds));

            if (this.m_legendShieldDurationSeconds != 0)
                jsonObject.Put("value28", new LogicJSONNumber(this.m_legendShieldDurationSeconds));
            if (this.m_value104 is { } buffer)
                jsonObject.Put("value104", buffer.Data == null ? new LogicJSONNull() : new LogicJSONString(Convert.ToBase64String(buffer.Data)));

            return jsonObject;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_homeId = jsonObject.GetJSONNumber("homeId")?.GetLongValue() ?? 0;
            this.m_compressibleHomeJson.Set(null, null);
            this.m_compressibleCalendarJson.Set(null, null);
            this.m_compressibleGlobalJson.Set(null, null);
            this.m_compressibleHomeJson.Load(jsonObject.GetJSONObject("homeJSON"));
            if (jsonObject.GetJSONObject("eventsJSON") is LogicJSONObject events)
                this.m_compressibleCalendarJson.Load(events);
            if (jsonObject.GetJSONObject("globalsJSON") is LogicJSONObject globals)
                this.m_compressibleGlobalJson.Load(globals);

            this.m_shieldDurationSeconds = jsonObject.GetJSONNumber("shield_t").GetIntValue();
            this.m_guardDurationSeconds = jsonObject.GetJSONNumber("guard_t").GetIntValue();
            this.m_personalBreakSeconds = jsonObject.GetJSONNumber("personal_break_t").GetIntValue();
            this.m_legendShieldDurationSeconds = jsonObject.GetJSONNumber("value28")?.GetIntValue() ?? 0;
            this.m_value104 = null;
            if (jsonObject.Get("value104") is LogicJSONNode node)
            {
                byte[] data = node is LogicJSONString value ? Convert.FromBase64String(value.GetStringValue()) : null;
                this.m_value104 = (data, data?.Length ?? -1);
            }
        }
    }
}