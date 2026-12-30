using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// AllianceSearchOptions getters 0x10014143C..0x100141558, default preferences 0x100C381CC.
	public sealed class AllianceSearchPreferences
	{
		private int i_allianceWarFreq;
		private LogicData m_allianceChatLocale;
		private LogicData m_allianceRegion;
		private int i_minMembers;
		private int i_maxMembers;
		private int i_minTrophies;
		private int i_minTrophiesBuilderBase;
		private int i_minLevel;
		private int i_minTownHallLevel;
		private bool b_onlyJoinable;
		private bool b_familyFriendly;
		private LogicArrayList<LogicData> m_tags;

		public AllianceSearchPreferences()
		{
			i_minMembers = 1;
			i_maxMembers = 50;
			i_minLevel = 1;
			m_tags = new LogicArrayList<LogicData>();
		}

		// 0x100C388AC and decodeCustom at 0x100C38440
		public void Decode(ByteStream stream)
		{
			m_allianceChatLocale = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHAT_LOCALE);
			b_familyFriendly = stream.ReadBoolean();
			b_onlyJoinable = stream.ReadBoolean();
			i_allianceWarFreq = stream.ReadVInt();
			i_minTrophies = stream.ReadVInt();
			i_minTownHallLevel = stream.ReadVInt();
			m_allianceRegion = ByteStreamHelper.ReadDataReference(stream);
			i_minMembers = stream.ReadVInt();
			i_minLevel = stream.ReadVInt();
			i_maxMembers = stream.ReadVInt();
			i_minTrophiesBuilderBase = stream.ReadVInt();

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
			encoder.WriteBoolean(b_familyFriendly);
			encoder.WriteBoolean(b_onlyJoinable);
			encoder.WriteVInt(i_allianceWarFreq);
			encoder.WriteVInt(i_minTrophies);
			encoder.WriteVInt(i_minTownHallLevel);
			ByteStreamHelper.WriteDataReference(encoder, m_allianceRegion);
			encoder.WriteVInt(i_minMembers);
			encoder.WriteVInt(i_minLevel);
			encoder.WriteVInt(i_maxMembers);
			encoder.WriteVInt(i_minTrophiesBuilderBase);

			int count = System.Math.Min(m_tags.Size(), 127);
			encoder.WriteByte((byte)count);
			for (int i = 0; i < count; i++)
				ByteStreamHelper.WriteDataReference(encoder, m_tags[i]);
		}

		public int GetAllianceWarFreq() => i_allianceWarFreq;
		public void SetAllianceWarFreq(int value) => i_allianceWarFreq = value;

		public LogicData GetAllianceChatLocale() => m_allianceChatLocale;
		public void SetAllianceChatLocale(LogicData value) => m_allianceChatLocale = value;

		public LogicData GetAllianceRegion() => m_allianceRegion;
		public void SetAllianceRegion(LogicData value) => m_allianceRegion = value;

		public int GetMinMembers() => i_minMembers;
		public void SetMinMembers(int value) => i_minMembers = value;

		public int GetMaxMembers() => i_maxMembers;
		public void SetMaxMembers(int value) => i_maxMembers = value;

		public int GetMinTrophies() => i_minTrophies;
		public void SetMinTrophies(int value) => i_minTrophies = value;

		public int GetMinTrophiesBuilderBase() => i_minTrophiesBuilderBase;
		public void SetMinTrophiesBuilderBase(int value) => i_minTrophiesBuilderBase = value;

		public int GetMinLevel() => i_minLevel;
		public void SetMinLevel(int value) => i_minLevel = value;

		public int GetMinTownHallLevel() => i_minTownHallLevel;
		public void SetMinTownHallLevel(int value) => i_minTownHallLevel = value;

		public bool GetOnlyJoinable() => b_onlyJoinable;
		public void SetOnlyJoinable(bool value) => b_onlyJoinable = value;

		public bool GetFamilyFriendly() => b_familyFriendly;
		public void SetFamilyFriendly(bool value) => b_familyFriendly = value;

		public LogicArrayList<LogicData> GetTags() => m_tags;
		public void SetTags(LogicArrayList<LogicData> value) => m_tags = value;
	}
}