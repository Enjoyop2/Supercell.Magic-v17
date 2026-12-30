using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	public class SearchAlliancesMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13316;

		private string m_searchString;
		private int m_desiredWarFrequencyType;
		private LogicData m_desiredRegion;
		private int m_minMembers;
		private int m_maxMembers;
		private int m_minTrophies;
		private int m_minTrophiesV2;
		private bool m_findOnlyJoinableClans;
		private int m_value192;
		private int m_value196;
		private int m_value200;
		private int m_minTownHallLevel;
		private int m_minLevel;
		private string m_value208;
		private LogicArrayList<LogicLong> m_value224;
		private LogicArrayList<LogicData> m_tagList;
		private bool m_findOnlyFamilyFriendlyClans;

		public SearchAlliancesMessage() : this(0)
		{
			// SearchAlliancesMessage.
		}

		public SearchAlliancesMessage(short messageVersion) : base(messageVersion)
		{
			m_maxMembers = 50;
			m_value208 = string.Empty;
			m_tagList = new LogicArrayList<LogicData>();
		}

		public override void Decode()
		{
			base.Decode();

			m_searchString = m_stream.ReadString(900000);
			m_desiredWarFrequencyType = m_stream.ReadInt();
			m_desiredRegion = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.REGION);
			m_minMembers = m_stream.ReadInt();
			m_maxMembers = m_stream.ReadInt();
			m_minTrophies = m_stream.ReadInt();
			m_minTrophiesV2 = m_stream.ReadInt();
			m_findOnlyJoinableClans = m_stream.ReadBoolean();
			m_value192 = m_stream.ReadInt();
			m_value196 = m_stream.ReadInt();
			m_value200 = m_stream.ReadInt();
			m_minTownHallLevel = m_stream.ReadInt();
			m_minLevel = m_stream.ReadInt();
			m_value208 = m_stream.ReadStringReference(900000);

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				if (count > 500)
				{
					Debugger.Error("Too many alliances in subset");
				}

				m_value224 = new LogicArrayList<LogicLong>(count);

				for (int i = 0; i < count; i++)
				{
					m_value224.Add(m_stream.ReadLong());
				}
			}

			m_tagList.Clear();

			for (int i = 0, tagCount = (sbyte)m_stream.ReadByte(); i < tagCount; i++)
			{
				LogicData tagData = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CLAN_TAG);

				if (tagData != null)
				{
					m_tagList.Add(tagData);
				}
			}

			m_findOnlyFamilyFriendlyClans = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(m_searchString);
			m_stream.WriteInt(m_desiredWarFrequencyType);
			ByteStreamHelper.WriteDataReference(m_stream, m_desiredRegion);
			m_stream.WriteInt(m_minMembers);
			m_stream.WriteInt(m_maxMembers);
			m_stream.WriteInt(m_minTrophies);
			m_stream.WriteInt(m_minTrophiesV2);
			m_stream.WriteBoolean(m_findOnlyJoinableClans);
			m_stream.WriteInt(m_value192);
			m_stream.WriteInt(m_value196);
			m_stream.WriteInt(m_value200);
			m_stream.WriteInt(m_minTownHallLevel);
			m_stream.WriteInt(m_minLevel);
			m_stream.WriteStringReference(m_value208);

			if (m_value224 != null)
			{
				m_stream.WriteInt(m_value224.Size());

				for (int i = 0; i < m_value224.Size(); i++)
				{
					m_stream.WriteLong(m_value224[i]);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}

			m_stream.WriteByte((byte)m_tagList.Size());

			for (int i = 0; i < m_tagList.Size(); i++)
			{
				ByteStreamHelper.WriteDataReference(m_stream, m_tagList[i]);
			}

			m_stream.WriteBoolean(m_findOnlyFamilyFriendlyClans);
		}

		public override short GetMessageType()
		{
			return SearchAlliancesMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_searchString = null;
			m_desiredWarFrequencyType = 0;
			m_desiredRegion = null;
			m_minMembers = 0;
			m_maxMembers = 50;
			m_minTrophies = 0;
			m_minTrophiesV2 = 0;
			m_findOnlyJoinableClans = false;
			m_value192 = 0;
			m_value196 = 0;
			m_value200 = 0;
			m_minTownHallLevel = 0;
			m_minLevel = 0;
			m_value208 = string.Empty;
			m_value224 = null;
			m_tagList = new LogicArrayList<LogicData>();
			m_findOnlyFamilyFriendlyClans = false;
		}

		public string GetSearchString()
		{
			return m_searchString;
		}

		public void SetSearchString(string value)
		{
			m_searchString = value;
		}

		public int GetDesiredWarFrequencyType()
		{
			return m_desiredWarFrequencyType;
		}

		public void SetDesiredWarFrequencyType(int value)
		{
			m_desiredWarFrequencyType = value;
		}

		public LogicData GetDesiredRegion()
		{
			return m_desiredRegion;
		}

		public void SetDesiredRegion(LogicData value)
		{
			m_desiredRegion = value;
		}

		public int GetMinMembers()
		{
			return m_minMembers;
		}

		public void SetMinMembers(int value)
		{
			m_minMembers = value;
		}

		public int GetMaxMembers()
		{
			return m_maxMembers;
		}

		public void SetMaxMembers(int value)
		{
			m_maxMembers = value;
		}

		public int GetMinTrophies()
		{
			return m_minTrophies;
		}

		public void SetMinTrophies(int value)
		{
			m_minTrophies = value;
		}

		public int GetMinTrophiesV2()
		{
			return m_minTrophiesV2;
		}

		public void SetMinTrophiesV2(int value)
		{
			m_minTrophiesV2 = value;
		}

		public bool GetFindOnlyJoinableClans()
		{
			return m_findOnlyJoinableClans;
		}

		public void SetFindOnlyJoinableClans(bool value)
		{
			m_findOnlyJoinableClans = value;
		}

		public int GetMinTownHallLevel()
		{
			return m_minTownHallLevel;
		}

		public void SetMinTownHallLevel(int value)
		{
			m_minTownHallLevel = value;
		}

		public int GetMinLevel()
		{
			return m_minLevel;
		}

		public void SetMinLevel(int value)
		{
			m_minLevel = value;
		}

		public LogicArrayList<LogicData> GetTagList()
		{
			return m_tagList;
		}

		public void SetTagList(LogicArrayList<LogicData> value)
		{
			m_tagList = value;
		}

		public bool GetFindOnlyFamilyFriendlyClans()
		{
			return m_findOnlyFamilyFriendlyClans;
		}

		public void SetFindOnlyFamilyFriendlyClans(bool value)
		{
			m_findOnlyFamilyFriendlyClans = value;
		}
	}
}