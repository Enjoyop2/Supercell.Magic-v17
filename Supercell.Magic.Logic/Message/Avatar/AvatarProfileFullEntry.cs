namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;

    public class AvatarProfileFullEntry
    {
        private LogicClientAvatar m_logicClientAvatar;
        private byte[] m_compressedHomeJSON;
        private int m_donations;
        private int m_donationsReceived;
        private int m_warCooldownSecondsLeft;
        private bool m_value32;
        private int m_avatarTournamentRank;
        private int m_value40;
        private AllianceDistrictCapitalHouseData m_capitalHouseData;

        public void Decode(ByteStream stream)
        {
            this.m_logicClientAvatar = new LogicClientAvatar();
            this.m_logicClientAvatar.Decode(stream);

            this.m_compressedHomeJSON = stream.ReadBytes(stream.ReadBytesLength(), 900000);
            this.m_donations = stream.ReadInt();
            this.m_donationsReceived = stream.ReadInt();
            this.m_warCooldownSecondsLeft = stream.ReadInt();
            this.m_value32 = stream.ReadBoolean();
            this.m_avatarTournamentRank = stream.ReadInt();
            this.m_value40 = stream.ReadInt();

            if (stream.ReadBoolean())
            {
                this.m_capitalHouseData = new AllianceDistrictCapitalHouseData();
                this.m_capitalHouseData.Decode(stream);
            }
        }

        public void Encode(ByteStream stream)
        {
            this.m_logicClientAvatar.Encode(stream);
            stream.WriteBytes(this.m_compressedHomeJSON, this.GetCompressedHomeJSONLength());
            stream.WriteInt(this.m_donations);
            stream.WriteInt(this.m_donationsReceived);
            stream.WriteInt(this.m_warCooldownSecondsLeft);
            stream.WriteBoolean(this.m_value32);
            stream.WriteInt(this.m_avatarTournamentRank);
            stream.WriteInt(this.m_value40);

            if (this.m_capitalHouseData != null)
            {
                stream.WriteBoolean(true);
                this.m_capitalHouseData.Encode(stream);
            }
            else
            {
                stream.WriteBoolean(false);
            }
        }

        public void Destruct()
        {
            this.m_logicClientAvatar = null;
            this.m_compressedHomeJSON = null;
            this.m_donations = 0;
            this.m_donationsReceived = 0;
            this.m_warCooldownSecondsLeft = 0;
            this.m_value32 = false;
            this.m_avatarTournamentRank = 0;
            this.m_value40 = 0;
            this.m_capitalHouseData = null;
        }

        public LogicClientAvatar GetLogicClientAvatar()
        {
            return this.m_logicClientAvatar;
        }

        public void SetLogicClientAvatar(LogicClientAvatar value)
        {
            this.m_logicClientAvatar = value;
        }

        public byte[] RemoveCompressedHomeJSON()
        {
            byte[] tmp = this.m_compressedHomeJSON;
            this.m_compressedHomeJSON = null;
            return tmp;
        }

        public void SetCompressedHomeJSON(byte[] value)
        {
            this.m_compressedHomeJSON = value;
        }

        public int GetDonations()
        {
            return this.m_donations;
        }

        public void SetDonations(int value)
        {
            this.m_donations = value;
        }

        public int GetDonationsReceived()
        {
            return this.m_donationsReceived;
        }

        public void SetDonationsReceived(int value)
        {
            this.m_donationsReceived = value;
        }

        public int GetWarCooldownSecondsLeft()
        {
            return this.m_warCooldownSecondsLeft;
        }

        public void SetWarCooldownSecondsLeft(int value)
        {
            this.m_warCooldownSecondsLeft = value;
        }

        public bool GetValue32()
        {
            return this.m_value32;
        }

        public void SetValue32(bool value)
        {
            this.m_value32 = value;
        }

        public int GetAvatarTournamentRank()
        {
            return this.m_avatarTournamentRank;
        }

        public void SetAvatarTournamentRank(int value)
        {
            this.m_avatarTournamentRank = value;
        }

        public AllianceDistrictCapitalHouseData GetCapitalHouseData()
        {
            return this.m_capitalHouseData;
        }

        public void SetCapitalHouseData(AllianceDistrictCapitalHouseData value)
        {
            this.m_capitalHouseData = value;
        }

        public int GetCompressedHomeJSONLength()
        {
            return this.m_compressedHomeJSON != null ? this.m_compressedHomeJSON.Length : 0;
        }

        public AvatarProfileFullEntry Clone()
        {
            ByteStream stream = new ByteStream(0);
            this.Encode(stream);
            stream.ResetOffset();

            AvatarProfileFullEntry clone = new AvatarProfileFullEntry();
            clone.Decode(stream);

            return clone;
        }
    }
}