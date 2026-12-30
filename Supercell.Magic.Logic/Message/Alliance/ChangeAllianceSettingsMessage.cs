using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class ChangeAllianceSettingsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 11206;

		private string m_allianceDescription;
		private string m_value152;
		private int m_allianceBadgeData;
		private int m_allianceType;
		private int m_requiredScore;
		private int m_requiredDuelScore;
		private int m_requiredTownHallLevel;
		private int m_warFrequency;
		private LogicData m_region;
		private LogicData m_chatLocale;
		private bool m_publishWarLog;
		private bool m_allowArrangedWarRequests;
		private bool m_familyFriendly;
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

			m_allianceDescription = m_stream.ReadString(900000);
			m_value152 = m_stream.ReadString(900000);
			m_allianceBadgeData = m_stream.ReadInt();
			m_allianceType = m_stream.ReadInt();
			m_requiredScore = m_stream.ReadInt();
			m_requiredDuelScore = m_stream.ReadInt();
			m_requiredTownHallLevel = m_stream.ReadInt();
			m_warFrequency = m_stream.ReadInt();
			m_region = ByteStreamHelper.ReadDataReference(m_stream);
			m_chatLocale = ByteStreamHelper.ReadDataReference(m_stream);
			m_publishWarLog = m_stream.ReadBoolean();
			m_allowArrangedWarRequests = m_stream.ReadBoolean();
			m_familyFriendly = m_stream.ReadBoolean();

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

			m_stream.WriteString(m_allianceDescription);
			m_stream.WriteString(m_value152);
			m_stream.WriteInt(m_allianceBadgeData);
			m_stream.WriteInt(m_allianceType);
			m_stream.WriteInt(m_requiredScore);
			m_stream.WriteInt(m_requiredDuelScore);
			m_stream.WriteInt(m_requiredTownHallLevel);
			m_stream.WriteInt(m_warFrequency);
			ByteStreamHelper.WriteDataReference(m_stream, m_region);
			ByteStreamHelper.WriteDataReference(m_stream, m_chatLocale);
			m_stream.WriteBoolean(m_publishWarLog);
			m_stream.WriteBoolean(m_allowArrangedWarRequests);
			m_stream.WriteBoolean(m_familyFriendly);

			m_stream.WriteByte((byte)m_tagList.Size());

			for (int i = 0; i < m_tagList.Size(); i++)
			{
				ByteStreamHelper.WriteDataReference(m_stream, m_tagList[i]);
			}
		}

		public override short GetMessageType()
		{
			return ChangeAllianceSettingsMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceDescription = null;
			m_value152 = null;
			m_allianceBadgeData = 0;
			m_allianceType = 0;
			m_requiredScore = 0;
			m_requiredDuelScore = 0;
			m_requiredTownHallLevel = 0;
			m_warFrequency = 0;
			m_region = null;
			m_chatLocale = null;
			m_publishWarLog = false;
			m_allowArrangedWarRequests = false;
			m_familyFriendly = false;
			m_tagList = new LogicArrayList<LogicData>();
		}

		public string GetAllianceDescription()
		{
			return m_allianceDescription;
		}

		public void SetAllianceDescription(string value)
		{
			m_allianceDescription = value;
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			m_allianceBadgeData = value;
		}

		public int GetAllianceType()
		{
			return m_allianceType;
		}

		public void SetAllianceType(int value)
		{
			m_allianceType = value;
		}

		public int GetRequiredScore()
		{
			return m_requiredScore;
		}

		public void SetRequiredScore(int value)
		{
			m_requiredScore = value;
		}

		public int GetRequiredDuelScore()
		{
			return m_requiredDuelScore;
		}

		public void SetRequiredDuelScore(int value)
		{
			m_requiredDuelScore = value;
		}

		public int GetRequiredTownHallLevel()
		{
			return m_requiredTownHallLevel;
		}

		public void SetRequiredTownHallLevel(int value)
		{
			m_requiredTownHallLevel = value;
		}

		public int GetWarFrequency()
		{
			return m_warFrequency;
		}

		public void SetWarFrequency(int value)
		{
			m_warFrequency = value;
		}

		public LogicData GetRegion()
		{
			return m_region;
		}

		public void SetRegion(LogicData value)
		{
			m_region = value;
		}

		public LogicData GetChatLocale()
		{
			return m_chatLocale;
		}

		public void SetChatLocale(LogicData value)
		{
			m_chatLocale = value;
		}

		public bool GetPublishWarLog()
		{
			return m_publishWarLog;
		}

		public void SetPublishWarLog(bool value)
		{
			m_publishWarLog = value;
		}

		public bool GetAllowArrangedWarRequests()
		{
			return m_allowArrangedWarRequests;
		}

		public void SetAllowArrangedWarRequests(bool value)
		{
			m_allowArrangedWarRequests = value;
		}

		public bool GetFamilyFriendly()
		{
			return m_familyFriendly;
		}

		public void SetFamilyFriendly(bool value)
		{
			m_familyFriendly = value;
		}

		public LogicArrayList<LogicData> GetTagList()
		{
			return m_tagList;
		}

		public void SetTagList(LogicArrayList<LogicData> value)
		{
			m_tagList = value;
		}
	}
}