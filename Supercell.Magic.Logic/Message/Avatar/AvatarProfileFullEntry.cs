using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Avatar
{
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
			m_logicClientAvatar = new LogicClientAvatar();
			m_logicClientAvatar.Decode(stream);

			m_compressedHomeJSON = stream.ReadBytes(stream.ReadBytesLength(), 900000);
			m_donations = stream.ReadInt();
			m_donationsReceived = stream.ReadInt();
			m_warCooldownSecondsLeft = stream.ReadInt();
			m_value32 = stream.ReadBoolean();
			m_avatarTournamentRank = stream.ReadInt();
			m_value40 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_capitalHouseData = new AllianceDistrictCapitalHouseData();
				m_capitalHouseData.Decode(stream);
			}
		}

		public void Encode(ByteStream stream)
		{
			m_logicClientAvatar.Encode(stream);
			stream.WriteBytes(m_compressedHomeJSON, GetCompressedHomeJSONLength());
			stream.WriteInt(m_donations);
			stream.WriteInt(m_donationsReceived);
			stream.WriteInt(m_warCooldownSecondsLeft);
			stream.WriteBoolean(m_value32);
			stream.WriteInt(m_avatarTournamentRank);
			stream.WriteInt(m_value40);

			if (m_capitalHouseData != null)
			{
				stream.WriteBoolean(true);
				m_capitalHouseData.Encode(stream);
			}
			else
			{
				stream.WriteBoolean(false);
			}
		}

		public void Destruct()
		{
			m_logicClientAvatar = null;
			m_compressedHomeJSON = null;
			m_donations = 0;
			m_donationsReceived = 0;
			m_warCooldownSecondsLeft = 0;
			m_value32 = false;
			m_avatarTournamentRank = 0;
			m_value40 = 0;
			m_capitalHouseData = null;
		}

		public LogicClientAvatar GetLogicClientAvatar()
		{
			return m_logicClientAvatar;
		}

		public void SetLogicClientAvatar(LogicClientAvatar value)
		{
			m_logicClientAvatar = value;
		}

		public byte[] RemoveCompressedHomeJSON()
		{
			byte[] tmp = m_compressedHomeJSON;
			m_compressedHomeJSON = null;
			return tmp;
		}

		public void SetCompressedHomeJSON(byte[] value)
		{
			m_compressedHomeJSON = value;
		}

		public int GetDonations()
		{
			return m_donations;
		}

		public void SetDonations(int value)
		{
			m_donations = value;
		}

		public int GetDonationsReceived()
		{
			return m_donationsReceived;
		}

		public void SetDonationsReceived(int value)
		{
			m_donationsReceived = value;
		}

		public int GetWarCooldownSecondsLeft()
		{
			return m_warCooldownSecondsLeft;
		}

		public void SetWarCooldownSecondsLeft(int value)
		{
			m_warCooldownSecondsLeft = value;
		}

		public bool GetValue32()
		{
			return m_value32;
		}

		public void SetValue32(bool value)
		{
			m_value32 = value;
		}

		public int GetAvatarTournamentRank()
		{
			return m_avatarTournamentRank;
		}

		public void SetAvatarTournamentRank(int value)
		{
			m_avatarTournamentRank = value;
		}

		public AllianceDistrictCapitalHouseData GetCapitalHouseData()
		{
			return m_capitalHouseData;
		}

		public void SetCapitalHouseData(AllianceDistrictCapitalHouseData value)
		{
			m_capitalHouseData = value;
		}

		public int GetCompressedHomeJSONLength()
		{
			return m_compressedHomeJSON != null ? m_compressedHomeJSON.Length : 0;
		}

		public AvatarProfileFullEntry Clone()
		{
			ByteStream stream = new ByteStream(0);
			Encode(stream);
			stream.ResetOffset();

			AvatarProfileFullEntry clone = new AvatarProfileFullEntry();
			clone.Decode(stream);

			return clone;
		}
	}
}