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

		private int i_allianceBadgeData;
		private int i_expLevel;
		private int i_numberOfMembers;

		private LogicData m_region;

		public AllianceRankingEntry()
		{
			i_allianceBadgeData = -1;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_allianceBadgeData);
			encoder.WriteInt(i_numberOfMembers);
			ByteStreamHelper.WriteDataReference(encoder, m_region);
			encoder.WriteInt(i_expLevel);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_allianceBadgeData = stream.ReadInt();
			i_numberOfMembers = stream.ReadInt();
			m_region = ByteStreamHelper.ReadDataReference(stream);
			i_expLevel = stream.ReadInt();
		}

		public override RankingEntry Clone()
		{
			AllianceRankingEntry clone = new AllianceRankingEntry();

			clone.SetId(GetId().Clone());
			clone.SetName(GetName());
			clone.SetOrder(GetOrder());
			clone.SetScore(GetScore());
			clone.SetPreviousOrder(GetPreviousOrder());

			clone.i_allianceBadgeData = i_allianceBadgeData;
			clone.i_numberOfMembers = i_numberOfMembers;
			clone.m_region = m_region;
			clone.i_expLevel = i_expLevel;

			return clone;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_allianceBadgeData = -1;
			i_numberOfMembers = 0;
			m_region = null;
			i_expLevel = 0;
		}

		public int GetAllianceBadgeData()
		{
			return i_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			i_allianceBadgeData = value;
		}

		public int GetNumberOfMembers()
		{
			return i_numberOfMembers;
		}

		public void SetNumberOfMembers(int value)
		{
			i_numberOfMembers = value;
		}

		public int GetExpLevel()
		{
			return i_expLevel;
		}

		public void SetExpLevel(int value)
		{
			i_expLevel = value;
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

			jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_BADGE_ID, new LogicJSONNumber(i_allianceBadgeData));
			jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL, new LogicJSONNumber(i_expLevel));
			jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_MEMBER_COUNT, new LogicJSONNumber(i_numberOfMembers));

			if (m_region != null)
				jsonObject.Put(AllianceRankingEntry.JSON_ATTRIBUTE_ORIGIN, new LogicJSONNumber(m_region.GetGlobalID()));

			return jsonObject;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			base.Load(jsonObject);

			i_allianceBadgeData = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_BADGE_ID).GetIntValue();
			i_expLevel = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_EXP_LEVEL).GetIntValue();
			i_numberOfMembers = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_MEMBER_COUNT).GetIntValue();

			LogicJSONNumber originNumber = jsonObject.GetJSONNumber(AllianceRankingEntry.JSON_ATTRIBUTE_ORIGIN);

			if (originNumber != null)
				m_region = LogicDataTables.GetDataById(originNumber.GetIntValue());
		}
	}
}