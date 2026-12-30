using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// AllianceSearchOptions getters 0x10014143C..0x100141558, default preferences 0x100C381CC.
	public sealed class AllianceSearchPreferences
	{
		private int m_allianceWarFreq;
		private LogicData m_allianceChatLocale;
		private LogicData m_allianceRegion;
		private int m_minMembers;
		private int m_maxMembers;
		private int m_minTrophies;
		private int m_minTrophiesBuilderBase;
		private int m_minLevel;
		private int m_minTownHallLevel;
		private bool m_onlyJoinable;
		private bool m_familyFriendly;
		private LogicArrayList<LogicData> m_tags;

		public AllianceSearchPreferences()
		{
			m_minMembers = 1;
			m_maxMembers = 50;
			m_minLevel = 1;
			m_tags = new LogicArrayList<LogicData>();
		}

		// 0x100C388AC and decodeCustom at 0x100C38440
		public void Decode(ByteStream stream)
		{
			m_allianceChatLocale = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHAT_LOCALE);
			m_familyFriendly = stream.ReadBoolean();
			m_onlyJoinable = stream.ReadBoolean();
			m_allianceWarFreq = stream.ReadVInt();
			m_minTrophies = stream.ReadVInt();
			m_minTownHallLevel = stream.ReadVInt();
			m_allianceRegion = ByteStreamHelper.ReadDataReference(stream);
			m_minMembers = stream.ReadVInt();
			m_minLevel = stream.ReadVInt();
			m_maxMembers = stream.ReadVInt();
			m_minTrophiesBuilderBase = stream.ReadVInt();

			m_tags.Clear();
			for (int i = 0, count = (sbyte)stream.ReadByte(); i < count; i++)
			{
				LogicData tag = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CLAN_TAG);
				if (tag != null)
					m_tags.Add(tag);
			}
		}

		// 0x100C38738
		public void Encode(ChecksumEncoder encoder)
		{
			ByteStreamHelper.WriteDataReference(encoder, m_allianceChatLocale);
			encoder.WriteBoolean(m_familyFriendly);
			encoder.WriteBoolean(m_onlyJoinable);
			encoder.WriteVInt(m_allianceWarFreq);
			encoder.WriteVInt(m_minTrophies);
			encoder.WriteVInt(m_minTownHallLevel);
			ByteStreamHelper.WriteDataReference(encoder, m_allianceRegion);
			encoder.WriteVInt(m_minMembers);
			encoder.WriteVInt(m_minLevel);
			encoder.WriteVInt(m_maxMembers);
			encoder.WriteVInt(m_minTrophiesBuilderBase);

			int count = System.Math.Min(m_tags.Size(), 127);
			encoder.WriteByte((byte)count);
			for (int i = 0; i < count; i++)
				ByteStreamHelper.WriteDataReference(encoder, m_tags[i]);
		}

		public int GetAllianceWarFreq() => m_allianceWarFreq;
		public void SetAllianceWarFreq(int value) => m_allianceWarFreq = value;

		public LogicData GetAllianceChatLocale() => m_allianceChatLocale;
		public void SetAllianceChatLocale(LogicData value) => m_allianceChatLocale = value;

		public LogicData GetAllianceRegion() => m_allianceRegion;
		public void SetAllianceRegion(LogicData value) => m_allianceRegion = value;

		public int GetMinMembers() => m_minMembers;
		public void SetMinMembers(int value) => m_minMembers = value;

		public int GetMaxMembers() => m_maxMembers;
		public void SetMaxMembers(int value) => m_maxMembers = value;

		public int GetMinTrophies() => m_minTrophies;
		public void SetMinTrophies(int value) => m_minTrophies = value;

		public int GetMinTrophiesBuilderBase() => m_minTrophiesBuilderBase;
		public void SetMinTrophiesBuilderBase(int value) => m_minTrophiesBuilderBase = value;

		public int GetMinLevel() => m_minLevel;
		public void SetMinLevel(int value) => m_minLevel = value;

		public int GetMinTownHallLevel() => m_minTownHallLevel;
		public void SetMinTownHallLevel(int value) => m_minTownHallLevel = value;

		public bool GetOnlyJoinable() => m_onlyJoinable;
		public void SetOnlyJoinable(bool value) => m_onlyJoinable = value;

		public bool GetFamilyFriendly() => m_familyFriendly;
		public void SetFamilyFriendly(bool value) => m_familyFriendly = value;

		public LogicArrayList<LogicData> GetTags() => m_tags;
		public void SetTags(LogicArrayList<LogicData> value) => m_tags = value;
	}
}