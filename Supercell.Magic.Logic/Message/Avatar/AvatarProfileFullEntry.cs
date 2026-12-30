using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AvatarProfileFullEntry
	{
		private LogicClientAvatar m_logicClientAvatar;
		private byte[] m_compressedHomeJSON;
		private int i_donations;
		private int i_donationsReceived;
		private int i_warCooldownSecondsLeft;
		private bool b_value32;
		private int i_avatarTournamentRank;
		private int i_value40;
		private AllianceDistrictCapitalHouseData m_capitalHouseData;

		public void Decode(ByteStream stream)
		{
			m_logicClientAvatar = new LogicClientAvatar();
			m_logicClientAvatar.Decode(stream);

			m_compressedHomeJSON = stream.ReadBytes(stream.ReadBytesLength(), 900000);
			i_donations = stream.ReadInt();
			i_donationsReceived = stream.ReadInt();
			i_warCooldownSecondsLeft = stream.ReadInt();
			b_value32 = stream.ReadBoolean();
			i_avatarTournamentRank = stream.ReadInt();
			i_value40 = stream.ReadInt();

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
			stream.WriteInt(i_donations);
			stream.WriteInt(i_donationsReceived);
			stream.WriteInt(i_warCooldownSecondsLeft);
			stream.WriteBoolean(b_value32);
			stream.WriteInt(i_avatarTournamentRank);
			stream.WriteInt(i_value40);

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
			i_donations = 0;
			i_donationsReceived = 0;
			i_warCooldownSecondsLeft = 0;
			b_value32 = false;
			i_avatarTournamentRank = 0;
			i_value40 = 0;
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
			return i_donations;
		}

		public void SetDonations(int value)
		{
			i_donations = value;
		}

		public int GetDonationsReceived()
		{
			return i_donationsReceived;
		}

		public void SetDonationsReceived(int value)
		{
			i_donationsReceived = value;
		}

		public int GetWarCooldownSecondsLeft()
		{
			return i_warCooldownSecondsLeft;
		}

		public void SetWarCooldownSecondsLeft(int value)
		{
			i_warCooldownSecondsLeft = value;
		}

		public bool GetValue32()
		{
			return b_value32;
		}

		public void SetValue32(bool value)
		{
			b_value32 = value;
		}

		public int GetAvatarTournamentRank()
		{
			return i_avatarTournamentRank;
		}

		public void SetAvatarTournamentRank(int value)
		{
			i_avatarTournamentRank = value;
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