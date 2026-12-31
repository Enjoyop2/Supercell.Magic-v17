namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceDistrictCapitalHouseData
    {
        private LogicLong m_avatarId;
        private string m_avatarName;
        private LogicArrayList<LogicData> m_houseParts;

        public AllianceDistrictCapitalHouseData()
        {
            this.m_houseParts = new LogicArrayList<LogicData>();
        }

        public void SetAvatarName(string value) => this.m_avatarName = value;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public void Decode(ByteStream stream)
        {
            this.m_avatarId = stream.ReadLong();
            this.m_avatarName = stream.ReadString(900000);

            int count = stream.ReadVInt();

            if (count > 16)
            {
                Debugger.Error("Too many items in array decode.");
            }

            this.m_houseParts.Clear();

            for (int i = 0; i < count; i++)
            {
                this.m_houseParts.Add(ByteStreamHelper.ReadDataReference(stream, LogicDataType.BUILDING_PART));
            }
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteLong(this.m_avatarId);
            encoder.WriteString(this.m_avatarName);

            encoder.WriteVInt(this.m_houseParts.Size());

            for (int i = 0; i < this.m_houseParts.Size(); i++)
            {
                ByteStreamHelper.WriteDataReference(encoder, this.m_houseParts[i]);
            }
        }

        public void Destruct()
        {
            this.m_avatarId = null;
            this.m_avatarName = null;
            this.m_houseParts = new LogicArrayList<LogicData>();
        }

        public string GetAvatarName()
        {
            return this.m_avatarName;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public AllianceDistrictCapitalHouseData Clone()
        {
            ByteStream stream = new ByteStream(0);
            this.Encode(stream);
            stream.ResetOffset();

            AllianceDistrictCapitalHouseData clone = new AllianceDistrictCapitalHouseData();
            clone.Decode(stream);

            return clone;
        }

        public LogicArrayList<LogicData> GetHouseParts()
        {
            return this.m_houseParts;
        }
    }
}
