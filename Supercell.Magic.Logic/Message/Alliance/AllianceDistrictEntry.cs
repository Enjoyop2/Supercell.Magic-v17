namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class AllianceDistrictEntry
    {
        private LogicData m_value8;
        private int m_value16;
        private int m_value20;
        private int m_value24;
        private int m_value28;
        private LogicArrayList<LogicDataSlot> m_value32;
        private LogicArrayList<int> m_value40;

        public void SetValue16(int value) => this.m_value16 = value;

        public void SetValue32(LogicArrayList<LogicDataSlot> value) => this.m_value32 = value;

        public void SetValue40(LogicArrayList<int> value) => this.m_value40 = value;

        public void Decode(ByteStream stream)
        {
            this.m_value32 = null;
            this.m_value40 = null;

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > 100)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__6");
                }

                this.m_value32 = new LogicArrayList<LogicDataSlot>();

                for (int i = 0; i < count; i++)
                {
                    LogicDataSlot slot = null;

                    if (stream.ReadBoolean())
                    {
                        slot = new LogicDataSlot(null, 0);
                        slot.Decode(stream);
                    }

                    this.m_value32.Add(slot);
                }
            }

            this.m_value28 = stream.ReadVInt();
            this.m_value8 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
            this.m_value16 = stream.ReadVInt();
            this.m_value20 = stream.ReadVInt();

            if (stream.ReadBoolean())
            {
                int count = stream.ReadVInt();

                if (count > 3)
                {
                    Debugger.Error("Too many items in array decode, var:tmpvar__13");
                }

                this.m_value40 = new LogicArrayList<int>();

                for (int i = 0; i < count; i++)
                {
                    this.m_value40.Add(stream.ReadVInt());
                }
            }

            this.m_value24 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            if (this.m_value32 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteVInt(this.m_value32.Size());

                for (int i = 0; i < this.m_value32.Size(); i++)
                {
                    encoder.WriteBoolean(this.m_value32[i] != null);
                    this.m_value32[i]?.Encode(encoder);
                }
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_value28);
            ByteStreamHelper.WriteDataReference(encoder, this.m_value8);
            encoder.WriteVInt(this.m_value16);
            encoder.WriteVInt(this.m_value20);

            if (this.m_value40 != null)
            {
                encoder.WriteBoolean(true);
                encoder.WriteVInt(this.m_value40.Size());

                for (int i = 0; i < this.m_value40.Size(); i++)
                {
                    encoder.WriteVInt(this.m_value40[i]);
                }
            }
            else
            {
                encoder.WriteBoolean(false);
            }

            encoder.WriteVInt(this.m_value24);
        }

        public void Destruct()
        {
            this.m_value32 = null;
            this.m_value40 = null;
        }

        public AllianceDistrictEntry Clone()
        {
            ByteStream stream = new ByteStream(256);
            this.Encode(stream);
            stream.ResetOffset();

            AllianceDistrictEntry clone = new AllianceDistrictEntry();
            clone.Decode(stream);
            return clone;
        }

        public LogicData GetValue8()
        {
            return this.m_value8;
        }

        public void SetValue8(LogicData value)
        {
            this.m_value8 = value;
        }

        public int GetValue16()
        {
            return this.m_value16;
        }

        /// <summary>What the buildings of the district are worth in a raid.</summary>
        public int GetValue28()
        {
            return this.m_value28;
        }

        public void SetValue28(int value)
        {
            this.m_value28 = value;
        }

        /// <summary>The number of upgrades that the clan has finished in the district.</summary>
        public int GetValue24()
        {
            return this.m_value24;
        }

        public void SetValue24(int value)
        {
            this.m_value24 = value;
        }

        public LogicArrayList<LogicDataSlot> GetValue32()
        {
            return this.m_value32;
        }

        public LogicArrayList<int> GetValue40()
        {
            return this.m_value40;
        }
    }
}
