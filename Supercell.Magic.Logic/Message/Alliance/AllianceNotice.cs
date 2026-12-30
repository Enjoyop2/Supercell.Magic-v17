using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// 0x100CB62AC / 0x100CB63BC. The editor selects +16 or +24 using +32.
	// The unpublish button (0x1000A2C48) compares now - publishTime (+44) to the cooldown.
	// updatePublishTimer reads +48 as absolute expiry. +40/+64/+72 have no proven names.
	public class AllianceNotice
	{
		private int i_expireTime;
		private string s_allianceDescription;
		private int i_value64;
		private int i_background;
		private AllianceHeaderEntry m_allianceHeaderEntry;
		private int i_publishTime;
		private bool b_useCustomDescription;
		private string s_noticeId;
		private string s_customDescription;
		private long m_value72;
		private int i_value40;

		public void Decode(ByteStream stream)
		{
			i_expireTime = stream.ReadVInt();
			s_allianceDescription = stream.ReadString(900000);
			i_value64 = stream.ReadVInt();
			i_background = stream.ReadVInt();

			m_allianceHeaderEntry = null;
			if (stream.ReadBoolean())
			{
				m_allianceHeaderEntry = new AllianceHeaderEntry();
				m_allianceHeaderEntry.Decode(stream);
			}

			i_publishTime = stream.ReadVInt();
			b_useCustomDescription = stream.ReadBoolean();
			s_noticeId = stream.ReadString(36);
			s_customDescription = stream.ReadString(16000);
			m_value72 = stream.ReadVLong();
			i_value40 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_expireTime);
			encoder.WriteString(s_allianceDescription);
			encoder.WriteVInt(i_value64);
			encoder.WriteVInt(i_background);

			if (m_allianceHeaderEntry != null)
			{
				encoder.WriteBoolean(true);
				m_allianceHeaderEntry.Encode(encoder);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(i_publishTime);
			encoder.WriteBoolean(b_useCustomDescription);
			encoder.WriteString(s_noticeId);
			encoder.WriteString(s_customDescription);
			encoder.WriteVLong(m_value72);
			encoder.WriteVInt(i_value40);
		}

		public void Destruct()
		{
			i_expireTime = 0;
			s_allianceDescription = null;
			i_value64 = 0;
			i_background = 0;
			m_allianceHeaderEntry = null;
			i_publishTime = 0;
			b_useCustomDescription = false;
			s_noticeId = null;
			s_customDescription = null;
			m_value72 = 0;
			i_value40 = 0;
		}

		public string GetDescription()
		{
			return b_useCustomDescription ? s_customDescription : s_allianceDescription;
		}

		public int GetExpireTime() => i_expireTime;
		public void SetExpireTime(int value) => i_expireTime = value;

		public string GetAllianceDescription() => s_allianceDescription;
		public void SetAllianceDescription(string value) => s_allianceDescription = value;

		public int GetValue64() => i_value64;
		public void SetValue64(int value) => i_value64 = value;

		public int GetBackground() => i_background;
		public void SetBackground(int value) => i_background = value;

		public AllianceHeaderEntry GetAllianceHeaderEntry() => m_allianceHeaderEntry;
		public void SetAllianceHeaderEntry(AllianceHeaderEntry value) => m_allianceHeaderEntry = value;

		public int GetPublishTime() => i_publishTime;
		public void SetPublishTime(int value) => i_publishTime = value;

		public bool GetUseCustomDescription() => b_useCustomDescription;
		public void SetUseCustomDescription(bool value) => b_useCustomDescription = value;

		public string GetNoticeId() => s_noticeId;
		public void SetNoticeId(string value) => s_noticeId = value;

		public string GetCustomDescription() => s_customDescription;
		public void SetCustomDescription(string value) => s_customDescription = value;

		public long GetValue72() => m_value72;
		public void SetValue72(long value) => m_value72 = value;

		public int GetValue40() => i_value40;
		public void SetValue40(int value) => i_value40 = value;

		public AllianceNotice Clone()
		{
			AllianceNotice clone = (AllianceNotice)MemberwiseClone();
			AllianceHeaderEntry source = m_allianceHeaderEntry;
			if (source != null)
			{
				AllianceHeaderEntry header = new AllianceHeaderEntry();
				header.SetAllianceId(source.GetAllianceId()?.Clone());
				header.SetAllianceName(source.GetAllianceName());
				header.SetAllianceBadgeInfo(source.GetAllianceBadgeInfo());
				header.SetAllianceType(source.GetAllianceType());
				header.SetNumberOfMembers(source.GetNumberOfMembers());
				header.SetScore(source.GetScore());
				header.SetDuelScore(source.GetDuelScore());
				header.SetRequiredScore(source.GetRequiredScore());
				header.SetRequiredDuelScore(source.GetRequiredDuelScore());
				header.SetRequiredTownHallLevel(source.GetRequiredTownHallLevel());
				header.SetWarWinCount(source.GetWarWinCount());
				header.SetWarLostCount(source.GetWarLostCount());
				header.SetWarTieCount(source.GetWarTieCount());
				header.SetLocaleData(source.GetLocaleData());
				header.SetChatLanguage(source.GetChatLanguage());
				header.SetAllianceWarFrequency(source.GetAllianceWarFrequency());
				header.SetRegion(source.GetRegion());
				header.SetExpPoints(source.GetExpPoints());
				header.SetExpLevel(source.GetExpLevel());
				header.SetWarWinStreak(source.GetWarWinStreak());
				header.SetPublishWarLog(source.GetPublishWarLog());
				header.SetWarNotAllowedTimer(source.GetWarNotAllowedTimer());
				header.SetAllowWarChallenges(source.GetAllowWarChallenges());
				header.SetDistrictsEnabled(source.GetDistrictsEnabled());
				header.SetCapitalScore(source.GetCapitalScore());
				header.SetFamilyFriendly(source.GetFamilyFriendly());
				header.SetWarLeague(source.GetWarLeague());
				header.GetTagList().AddAll(source.GetTagList());
				clone.SetAllianceHeaderEntry(header);
			}
			return clone;
		}
	}
}