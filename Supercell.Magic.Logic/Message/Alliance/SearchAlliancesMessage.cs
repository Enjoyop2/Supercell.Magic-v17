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

		private string s_searchString;
		private int i_desiredWarFrequencyType;
		private LogicData m_desiredRegion;
		private int i_minMembers;
		private int i_maxMembers;
		private int i_minTrophies;
		private int i_minTrophiesV2;
		private bool b_findOnlyJoinableClans;
		private int i_value192;
		private int i_value196;
		private int i_value200;
		private int i_minTownHallLevel;
		private int i_minLevel;
		private string s_value208;
		private LogicArrayList<LogicLong> m_value224;
		private LogicArrayList<LogicData> m_tagList;
		private bool b_findOnlyFamilyFriendlyClans;

		public SearchAlliancesMessage() : this(0)
		{
			// SearchAlliancesMessage.
		}

		public SearchAlliancesMessage(short messageVersion) : base(messageVersion)
		{
			i_maxMembers = 50;
			s_value208 = string.Empty;
			m_tagList = new LogicArrayList<LogicData>();
		}

		public override void Decode()
		{
			base.Decode();

			s_searchString = m_stream.ReadString(900000);
			i_desiredWarFrequencyType = m_stream.ReadInt();
			m_desiredRegion = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.REGION);
			i_minMembers = m_stream.ReadInt();
			i_maxMembers = m_stream.ReadInt();
			i_minTrophies = m_stream.ReadInt();
			i_minTrophiesV2 = m_stream.ReadInt();
			b_findOnlyJoinableClans = m_stream.ReadBoolean();
			i_value192 = m_stream.ReadInt();
			i_value196 = m_stream.ReadInt();
			i_value200 = m_stream.ReadInt();
			i_minTownHallLevel = m_stream.ReadInt();
			i_minLevel = m_stream.ReadInt();
			s_value208 = m_stream.ReadStringReference(900000);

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

			b_findOnlyFamilyFriendlyClans = m_stream.ReadBoolean();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(s_searchString);
			m_stream.WriteInt(i_desiredWarFrequencyType);
			ByteStreamHelper.WriteDataReference(m_stream, m_desiredRegion);
			m_stream.WriteInt(i_minMembers);
			m_stream.WriteInt(i_maxMembers);
			m_stream.WriteInt(i_minTrophies);
			m_stream.WriteInt(i_minTrophiesV2);
			m_stream.WriteBoolean(b_findOnlyJoinableClans);
			m_stream.WriteInt(i_value192);
			m_stream.WriteInt(i_value196);
			m_stream.WriteInt(i_value200);
			m_stream.WriteInt(i_minTownHallLevel);
			m_stream.WriteInt(i_minLevel);
			m_stream.WriteStringReference(s_value208);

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

			m_stream.WriteBoolean(b_findOnlyFamilyFriendlyClans);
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

			s_searchString = null;
			i_desiredWarFrequencyType = 0;
			m_desiredRegion = null;
			i_minMembers = 0;
			i_maxMembers = 50;
			i_minTrophies = 0;
			i_minTrophiesV2 = 0;
			b_findOnlyJoinableClans = false;
			i_value192 = 0;
			i_value196 = 0;
			i_value200 = 0;
			i_minTownHallLevel = 0;
			i_minLevel = 0;
			s_value208 = string.Empty;
			m_value224 = null;
			m_tagList = new LogicArrayList<LogicData>();
			b_findOnlyFamilyFriendlyClans = false;
		}

		public string GetSearchString()
		{
			return s_searchString;
		}

		public void SetSearchString(string value)
		{
			s_searchString = value;
		}

		public int GetDesiredWarFrequencyType()
		{
			return i_desiredWarFrequencyType;
		}

		public void SetDesiredWarFrequencyType(int value)
		{
			i_desiredWarFrequencyType = value;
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
			return i_minMembers;
		}

		public void SetMinMembers(int value)
		{
			i_minMembers = value;
		}

		public int GetMaxMembers()
		{
			return i_maxMembers;
		}

		public void SetMaxMembers(int value)
		{
			i_maxMembers = value;
		}

		public int GetMinTrophies()
		{
			return i_minTrophies;
		}

		public void SetMinTrophies(int value)
		{
			i_minTrophies = value;
		}

		public int GetMinTrophiesV2()
		{
			return i_minTrophiesV2;
		}

		public void SetMinTrophiesV2(int value)
		{
			i_minTrophiesV2 = value;
		}

		public bool GetFindOnlyJoinableClans()
		{
			return b_findOnlyJoinableClans;
		}

		public void SetFindOnlyJoinableClans(bool value)
		{
			b_findOnlyJoinableClans = value;
		}

		public int GetMinTownHallLevel()
		{
			return i_minTownHallLevel;
		}

		public void SetMinTownHallLevel(int value)
		{
			i_minTownHallLevel = value;
		}

		public int GetMinLevel()
		{
			return i_minLevel;
		}

		public void SetMinLevel(int value)
		{
			i_minLevel = value;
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
			return b_findOnlyFamilyFriendlyClans;
		}

		public void SetFindOnlyFamilyFriendlyClans(bool value)
		{
			b_findOnlyFamilyFriendlyClans = value;
		}
	}
}