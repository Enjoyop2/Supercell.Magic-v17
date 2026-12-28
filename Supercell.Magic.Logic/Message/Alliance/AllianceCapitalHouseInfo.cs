namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceCapitalHouseInfo
    {
        private LogicArrayList<AllianceDistrictCapitalHouseData> m_value0;

        public AllianceCapitalHouseInfo()
        {
            this.m_value0 = new LogicArrayList<AllianceDistrictCapitalHouseData>();
        }

        public void Decode(ByteStream stream)
        {
            int count = stream.ReadVInt();

            if (count > 60)
            {
                Debugger.Error("Too many instances of capital house data requested");
            }

            for (int i = 0; i < count; i++)
            {
                AllianceDistrictCapitalHouseData houseData = null;

                if (stream.ReadBoolean())
                {
                    houseData = new AllianceDistrictCapitalHouseData();
                    houseData.Decode(stream);
                }

                this.m_value0.Add(houseData);
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_value0.Size());

            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                encoder.WriteBoolean(this.m_value0[i] != null);

                if (this.m_value0[i] != null)
                {
                    this.m_value0[i].Encode(encoder);
                }
            }
        }

        public void Destruct()
        {
            this.m_value0 = new LogicArrayList<AllianceDistrictCapitalHouseData>();
        }

        public LogicArrayList<AllianceDistrictCapitalHouseData> GetValue0()
        {
            return this.m_value0;
        }

        public bool UpdateCapitalHouseInfo(AllianceDistrictCapitalHouseData houseData)
        {
            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                if (LogicLong.Equals(this.m_value0[i].GetValue32(), houseData.GetValue32()))
                {
                    this.m_value0[i] = houseData.Clone();
                    return true;
                }
            }

            this.m_value0.Add(houseData.Clone());
            return true;
        }

        public bool RemoveCapitalHouseData(LogicLong id)
        {
            for (int i = 0; i < this.m_value0.Size(); i++)
            {
                if (LogicLong.Equals(this.m_value0[i].GetValue32(), id))
                {
                    this.m_value0.Remove(i);
                    return true;
                }
            }

            return false;
        }
    }
}
