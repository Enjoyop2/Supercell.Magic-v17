using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class CreateAllianceMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19044;

		private string m_allianceName;
		private string m_allianceDescription;
		private int m_allianceBadgeInfo;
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

			m_allianceName = m_stream.ReadString(900000);
			m_allianceDescription = m_stream.ReadString(900000);
			m_allianceBadgeInfo = m_stream.ReadInt();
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

			m_stream.WriteString(m_allianceName);
			m_stream.WriteString(m_allianceDescription);
			m_stream.WriteInt(m_allianceBadgeInfo);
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
			return CreateAllianceMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceName = null;
			m_allianceDescription = null;
			m_allianceBadgeInfo = 0;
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

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public void SetAllianceName(string value)
		{
			m_allianceName = value;
		}

		public string GetAllianceDescription()
		{
			return m_allianceDescription;
		}

		public void SetAllianceDescription(string value)
		{
			m_allianceDescription = value;
		}

		public int GetAllianceBadgeInfo()
		{
			return m_allianceBadgeInfo;
		}

		public void SetAllianceBadgeInfo(int value)
		{
			m_allianceBadgeInfo = value;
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