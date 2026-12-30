using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class ChangeAllianceSettingsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11206;

		private bool
			b_publishWarLog,
			b_allowArrangedWarRequests,
			b_familyFriendly;

		private int
			i_allianceBadgeData,
			i_allianceType,
			i_requiredScore,
			i_requiredDuelScore,
			i_requiredTownHallLevel,
			i_warFrequency;

		private string
			s_allianceDescription,
			s_value152;

		private LogicData m_region;
		private LogicData m_chatLocale;
		private LogicArrayList<LogicData> m_tagList;

		public ChangeAllianceSettingsMessage() : this(0)
		{
			// ChangeAllianceSettingsMessage.
		}

		public ChangeAllianceSettingsMessage(short messageVersion) : base(messageVersion)
		{
			m_tagList = new LogicArrayList<LogicData>();
		}

		public override void Decode()
		{
			base.Decode();

			s_allianceDescription = m_stream.ReadString(900000);
			s_value152 = m_stream.ReadString(900000);
			i_allianceBadgeData = m_stream.ReadInt();
			i_allianceType = m_stream.ReadInt();
			i_requiredScore = m_stream.ReadInt();
			i_requiredDuelScore = m_stream.ReadInt();
			i_requiredTownHallLevel = m_stream.ReadInt();
			i_warFrequency = m_stream.ReadInt();
			m_region = ByteStreamHelper.ReadDataReference(m_stream);
			m_chatLocale = ByteStreamHelper.ReadDataReference(m_stream);
			b_publishWarLog = m_stream.ReadBoolean();
			b_allowArrangedWarRequests = m_stream.ReadBoolean();
			b_familyFriendly = m_stream.ReadBoolean();

			m_tagList.Clear();

			for (int i = 0, tagCount = (sbyte)m_stream.ReadByte(); i < tagCount; i++)
			{
				LogicData tagData = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CLAN_TAG);

				if (tagData != null)
				{
					m_tagList.Add(tagData);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(s_allianceDescription);
			m_stream.WriteString(s_value152);
			m_stream.WriteInt(i_allianceBadgeData);
			m_stream.WriteInt(i_allianceType);
			m_stream.WriteInt(i_requiredScore);
			m_stream.WriteInt(i_requiredDuelScore);
			m_stream.WriteInt(i_requiredTownHallLevel);
			m_stream.WriteInt(i_warFrequency);
			ByteStreamHelper.WriteDataReference(m_stream, m_region);
			ByteStreamHelper.WriteDataReference(m_stream, m_chatLocale);
			m_stream.WriteBoolean(b_publishWarLog);
			m_stream.WriteBoolean(b_allowArrangedWarRequests);
			m_stream.WriteBoolean(b_familyFriendly);

			m_stream.WriteByte((byte)m_tagList.Size());

			for (int i = 0; i < m_tagList.Size(); i++)
			{
				ByteStreamHelper.WriteDataReference(m_stream, m_tagList[i]);
			}
		}

		public override short GetMessageType() =>
			ChangeAllianceSettingsMessage.MESSAGE_TYPE;

		public override int GetServiceNodeType() =>
			11;

		public override void Destruct()
		{
			base.Destruct();

			s_allianceDescription = null;
			s_value152 = null;
			i_allianceBadgeData = 0;
			i_allianceType = 0;
			i_requiredScore = 0;
			i_requiredDuelScore = 0;
			i_requiredTownHallLevel = 0;
			i_warFrequency = 0;
			m_region = null;
			m_chatLocale = null;
			b_publishWarLog = false;
			b_allowArrangedWarRequests = false;
			b_familyFriendly = false;
			m_tagList = new LogicArrayList<LogicData>();
		}

		public string GetAllianceDescription() =>
			s_allianceDescription;

		public void SetAllianceDescription(string value)
		{
			s_allianceDescription = value;
		}

		public int GetAllianceBadgeData() =>
			i_allianceBadgeData;

		public void SetAllianceBadgeData(int value)
		{
			i_allianceBadgeData = value;
		}

		public int GetAllianceType() =>
			i_allianceType;

		public void SetAllianceType(int value)
		{
			i_allianceType = value;
		}

		public int GetRequiredScore() =>
			i_requiredScore;

		public void SetRequiredScore(int value)
		{
			i_requiredScore = value;
		}

		public int GetRequiredDuelScore() =>
			i_requiredDuelScore;

		public void SetRequiredDuelScore(int value)
		{
			i_requiredDuelScore = value;
		}

		public int GetRequiredTownHallLevel() =>
			i_requiredTownHallLevel;

		public void SetRequiredTownHallLevel(int value)
		{
			i_requiredTownHallLevel = value;
		}

		public int GetWarFrequency() =>
			i_warFrequency;

		public void SetWarFrequency(int value)
		{
			i_warFrequency = value;
		}

		public LogicData GetRegion() =>
			m_region;

		public void SetRegion(LogicData value)
		{
			m_region = value;
		}

		public LogicData GetChatLocale() =>
			m_chatLocale;

		public void SetChatLocale(LogicData value)
		{
			m_chatLocale = value;
		}

		public bool GetPublishWarLog() =>
			b_publishWarLog;

		public void SetPublishWarLog(bool value)
		{
			b_publishWarLog = value;
		}

		public bool GetAllowArrangedWarRequests() =>
			b_allowArrangedWarRequests;

		public void SetAllowArrangedWarRequests(bool value)
		{
			b_allowArrangedWarRequests = value;
		}

		public bool GetFamilyFriendly() =>
			b_familyFriendly;

		public void SetFamilyFriendly(bool value)
		{
			b_familyFriendly = value;
		}

		public LogicArrayList<LogicData> GetTagList() =>
			m_tagList;

		public void SetTagList(LogicArrayList<LogicData> value)
		{
			m_tagList = value;
		}
	}
}