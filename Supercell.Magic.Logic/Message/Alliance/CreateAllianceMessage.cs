using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class CreateAllianceMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19044;

		private string s_allianceName;
		private string s_allianceDescription;
		private int i_allianceBadgeInfo;
		private int i_allianceType;
		private int i_requiredScore;
		private int i_requiredDuelScore;
		private int i_requiredTownHallLevel;
		private int i_warFrequency;
		private LogicData m_region;
		private LogicData m_chatLocale;
		private bool b_publishWarLog;
		private bool b_allowArrangedWarRequests;
		private bool b_familyFriendly;
		private LogicArrayList<LogicData> m_tagList;

		public CreateAllianceMessage() : this(0)
		{
			// CreateAllianceMessage.
		}

		public CreateAllianceMessage(short messageVersion) : base(messageVersion)
		{
			m_tagList = new LogicArrayList<LogicData>();
		}

		public override void Decode()
		{
			base.Decode();

			s_allianceName = m_stream.ReadString(900000);
			s_allianceDescription = m_stream.ReadString(900000);
			i_allianceBadgeInfo = m_stream.ReadInt();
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

			m_stream.WriteString(s_allianceName);
			m_stream.WriteString(s_allianceDescription);
			m_stream.WriteInt(i_allianceBadgeInfo);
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

		public override short GetMessageType()
		{
			return CreateAllianceMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			s_allianceName = null;
			s_allianceDescription = null;
			i_allianceBadgeInfo = 0;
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

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public string GetAllianceDescription()
		{
			return s_allianceDescription;
		}

		public void SetAllianceDescription(string value)
		{
			s_allianceDescription = value;
		}

		public int GetAllianceBadgeInfo()
		{
			return i_allianceBadgeInfo;
		}

		public void SetAllianceBadgeInfo(int value)
		{
			i_allianceBadgeInfo = value;
		}

		public int GetAllianceType()
		{
			return i_allianceType;
		}

		public void SetAllianceType(int value)
		{
			i_allianceType = value;
		}

		public int GetRequiredScore()
		{
			return i_requiredScore;
		}

		public void SetRequiredScore(int value)
		{
			i_requiredScore = value;
		}

		public int GetRequiredDuelScore()
		{
			return i_requiredDuelScore;
		}

		public void SetRequiredDuelScore(int value)
		{
			i_requiredDuelScore = value;
		}

		public int GetRequiredTownHallLevel()
		{
			return i_requiredTownHallLevel;
		}

		public void SetRequiredTownHallLevel(int value)
		{
			i_requiredTownHallLevel = value;
		}

		public int GetWarFrequency()
		{
			return i_warFrequency;
		}

		public void SetWarFrequency(int value)
		{
			i_warFrequency = value;
		}

		// LocalAllianceSettings +48 feeds both create (+176) and change (0x1000E78D8 / 0x1000E77F4).
		public LogicData GetChatLocale() => m_chatLocale;
		public void SetChatLocale(LogicData value) => m_chatLocale = value;

		public LogicData GetRegion()
		{
			return m_region;
		}

		public void SetRegion(LogicData value)
		{
			m_region = value;
		}

		public bool GetPublishWarLog()
		{
			return b_publishWarLog;
		}

		public void SetPublishWarLog(bool value)
		{
			b_publishWarLog = value;
		}

		public bool GetAllowArrangedWarRequests()
		{
			return b_allowArrangedWarRequests;
		}

		public void SetAllowArrangedWarRequests(bool value)
		{
			b_allowArrangedWarRequests = value;
		}

		public bool GetFamilyFriendly()
		{
			return b_familyFriendly;
		}

		public void SetFamilyFriendly(bool value)
		{
			b_familyFriendly = value;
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