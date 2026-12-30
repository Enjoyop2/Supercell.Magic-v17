using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Message.Scoring
{
	public class AllianceRankingEntry : RankingEntry
	{
		public const string JSON_ATTRIBUTE_BADGE_ID = "badgeId";
		public const string JSON_ATTRIBUTE_EXP_LEVEL = "xpLvl";
		public const string JSON_ATTRIBUTE_MEMBER_COUNT = "memberCnt";
		public const string JSON_ATTRIBUTE_ORIGIN = "origin";

		private int m_allianceBadgeData;
		private int m_expLevel;
		private int m_numberOfMembers;

		private LogicData m_region;

		public AllianceRankingEntry()
		{
			m_allianceBadgeData = -1;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_allianceBadgeData);
			encoder.WriteInt(m_numberOfMembers);
			ByteStreamHelper.WriteDataReference(encoder, m_region);
			encoder.WriteInt(m_expLevel);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceBadgeData = stream.ReadInt();
			m_numberOfMembers = stream.ReadInt();
			m_region = ByteStreamHelper.ReadDataReference(stream);
			m_expLevel = stream.ReadInt();
		}

		public override RankingEntry Clone()
		{
			AllianceRankingEntry clone = new AllianceRankingEntry();

			clone.SetId(GetId().Clone());
			clone.SetName(GetName());
			clone.SetOrder(GetOrder());
			clone.SetScore(GetScore());
			clone.SetPreviousOrder(GetPreviousOrder());

			clone.m_allianceBadgeData = m_allianceBadgeData;
			clone.m_numberOfMembers = m_numberOfMembers;
			clone.m_region = m_region;
			clone.m_expLevel = m_expLevel;

			return clone;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceBadgeData = -1;
			m_numberOfMembers = 0;
			m_region = null;
			m_expLevel = 0;
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			m_allianceBadgeData = value;
		}

		public int GetNumberOfMembers()
		{
			return m_numberOfMembers;
		}

		public void SetNumberOfMembers(int value)
		{
			m_numberOfMembers = value;
		}

		public int GetExpLevel()
		{
			return m_expLevel;
		}

		public void SetExpLevel(int value)
		{
			m_expLevel = value;
		}

		public LogicData GetRegion()
		{
			return m_region;
		}

		public void SetRegion(LogicData data)
		{
			m_region = data;
		}

		public override LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = base.Save();

			jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_BADGE_ID, new LogicJSONNumber(m_allianceBadgeData));
			jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL, new LogicJSONNumber(m_expLevel));
			jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_MEMBER_COUNT, new LogicJSONNumber(m_numberOfMembers));

			if (m_region != null)
				jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_ORIGIN, new LogicJSONNumber(m_region.GetGlobalID()));

			return jsonObject;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			m_allianceBadgeData = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_BADGE_ID).GetIntValue();
			m_expLevel = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL).GetIntValue();
			m_numberOfMembers = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_MEMBER_COUNT).GetIntValue();

			LogicJSONNumber originNumber = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_ORIGIN);

			if (originNumber != null)
				m_region = LogicDataTables.GetDataById(originNumber.GetIntValue());
		}
	}
}