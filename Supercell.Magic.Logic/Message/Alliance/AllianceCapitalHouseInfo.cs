namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceCapitalHouseInfo
    {
        private LogicArrayList<AllianceDistrictCapitalHouseData> m_houses;

        public AllianceCapitalHouseInfo()
        {
            this.m_houses = new LogicArrayList<AllianceDistrictCapitalHouseData>();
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

                this.m_houses.Add(houseData);
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_houses.Size());

            for (int i = 0; i < this.m_houses.Size(); i++)
            {
                encoder.WriteBoolean(this.m_houses[i] != null);

                if (this.m_houses[i] != null)
                {
                    this.m_houses[i].Encode(encoder);
                }
            }
        }

        public void Destruct()
        {
            this.m_houses = new LogicArrayList<AllianceDistrictCapitalHouseData>();
        }

        public LogicArrayList<AllianceDistrictCapitalHouseData> GetHouses()
        {
            return this.m_houses;
        }

        public bool UpdateCapitalHouseInfo(AllianceDistrictCapitalHouseData houseData)
        {
            for (int i = 0; i < this.m_houses.Size(); i++)
            {
                if (LogicLong.Equals(this.m_houses[i].GetAvatarId(), houseData.GetAvatarId()))
                {
                    this.m_houses[i] = houseData.Clone();
                    return true;
                }
            }

            this.m_houses.Add(houseData.Clone());
            return true;
        }

        public bool RemoveCapitalHouseData(LogicLong id)
        {
            for (int i = 0; i < this.m_houses.Size(); i++)
            {
                if (LogicLong.Equals(this.m_houses[i].GetAvatarId(), id))
                {
                    this.m_houses.Remove(i);
                    return true;
                }
            }

            return false;
        }
    }
}
