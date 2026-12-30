using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// 0x100CB62AC / 0x100CB63BC. The editor selects +16 or +24 using +32.
	// The unpublish button (0x1000A2C48) compares now - publishTime (+44) to the cooldown.
	// updatePublishTimer reads +48 as absolute expiry. +40/+64/+72 have no proven names.
	public class AllianceNotice
	{
		private int m_expireTime;
		private string m_allianceDescription;
		private int m_value64;
		private int m_background;
		private AllianceHeaderEntry m_allianceHeaderEntry;
		private int m_publishTime;
		private bool m_useCustomDescription;
		private string m_noticeId;
		private string m_customDescription;
		private long m_value72;
		private int m_value40;

		public void Decode(ByteStream stream)
		{
			m_expireTime = stream.ReadVInt();
			m_allianceDescription = stream.ReadString(900000);
			m_value64 = stream.ReadVInt();
			m_background = stream.ReadVInt();

			m_allianceHeaderEntry = null;
			if (stream.ReadBoolean())
			{
				m_allianceHeaderEntry = new AllianceHeaderEntry();
				m_allianceHeaderEntry.Decode(stream);
			}

			m_publishTime = stream.ReadVInt();
			m_useCustomDescription = stream.ReadBoolean();
			m_noticeId = stream.ReadString(36);
			m_customDescription = stream.ReadString(16000);
			m_value72 = stream.ReadVLong();
			m_value40 = stream.ReadVInt();
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_expireTime);
			encoder.WriteString(m_allianceDescription);
			encoder.WriteVInt(m_value64);
			encoder.WriteVInt(m_background);

			if (m_allianceHeaderEntry != null)
			{
				encoder.WriteBoolean(true);
				m_allianceHeaderEntry.Encode(encoder);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteVInt(m_publishTime);
			encoder.WriteBoolean(m_useCustomDescription);
			encoder.WriteString(m_noticeId);
			encoder.WriteString(m_customDescription);
			encoder.WriteVLong(m_value72);
			encoder.WriteVInt(m_value40);
		}

		public void Destruct()
		{
			m_expireTime = 0;
			m_allianceDescription = null;
			m_value64 = 0;
			m_background = 0;
			m_allianceHeaderEntry = null;
			m_publishTime = 0;
			m_useCustomDescription = false;
			m_noticeId = null;
			m_customDescription = null;
			m_value72 = 0;
			m_value40 = 0;
		}

		public string GetDescription()
		{
			return m_useCustomDescription ? m_customDescription : m_allianceDescription;
		}

		public int GetExpireTime() => m_expireTime;
		public void SetExpireTime(int value) => m_expireTime = value;

		public string GetAllianceDescription() => m_allianceDescription;
		public void SetAllianceDescription(string value) => m_allianceDescription = value;

		public int GetValue64() => m_value64;
		public void SetValue64(int value) => m_value64 = value;

		public int GetBackground() => m_background;
		public void SetBackground(int value) => m_background = value;

		public AllianceHeaderEntry GetAllianceHeaderEntry() => m_allianceHeaderEntry;
		public void SetAllianceHeaderEntry(AllianceHeaderEntry value) => m_allianceHeaderEntry = value;

		public int GetPublishTime() => m_publishTime;
		public void SetPublishTime(int value) => m_publishTime = value;

		public bool GetUseCustomDescription() => m_useCustomDescription;
		public void SetUseCustomDescription(bool value) => m_useCustomDescription = value;

		public string GetNoticeId() => m_noticeId;
		public void SetNoticeId(string value) => m_noticeId = value;

		public string GetCustomDescription() => m_customDescription;
		public void SetCustomDescription(string value) => m_customDescription = value;

		public long GetValue72() => m_value72;
		public void SetValue72(long value) => m_value72 = value;

		public int GetValue40() => m_value40;
		public void SetValue40(int value) => m_value40 = value;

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