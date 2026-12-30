using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>Game.i64 encode at 0x100de439c.</summary>
	public sealed class WarLeagueScoringEntry : RankingEntry
	{
		private int m_value36;
		private int m_allianceBadgeData = -1;
		private int m_winStars;
		private int m_attackStars;
		private int m_destructionPct;
		private LogicData m_value56;
		private int m_expLevel;
		private int m_value68;
		private int m_bracketPos;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_value36 = stream.ReadInt();
			m_allianceBadgeData = stream.ReadInt();
			m_winStars = stream.ReadInt();
			m_attackStars = stream.ReadInt();
			m_destructionPct = stream.ReadInt();
			m_value56 = ByteStreamHelper.ReadDataReference(stream);
			m_expLevel = stream.ReadInt();
			m_value68 = stream.ReadInt();
			m_bracketPos = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_value36);
			encoder.WriteInt(m_allianceBadgeData);
			encoder.WriteInt(m_winStars);
			encoder.WriteInt(m_attackStars);
			encoder.WriteInt(m_destructionPct);
			ByteStreamHelper.WriteDataReference(encoder, m_value56);
			encoder.WriteInt(m_expLevel);
			encoder.WriteInt(m_value68);
			encoder.WriteInt(m_bracketPos);
		}

		public override void Destruct()
		{
			m_value36 = 0;
			m_allianceBadgeData = -1;
			m_winStars = 0;
			m_attackStars = 0;
			m_destructionPct = 0;
			m_value56 = null;
			m_expLevel = 0;
			m_value68 = 0;
			m_bracketPos = 0;
			base.Destruct();
		}

		public int GetValue36() => m_value36;

		public void SetValue36(int value) => m_value36 = value;

		public int GetAllianceBadgeData() => m_allianceBadgeData;

		public void SetAllianceBadgeData(int value) => m_allianceBadgeData = value;

		public int GetWinStars() => m_winStars;

		public void SetWinStars(int value) => m_winStars = value;

		public int GetAttackStars() => m_attackStars;

		public void SetAttackStars(int value) => m_attackStars = value;

		public int GetDestructionPct() => m_destructionPct;

		public void SetDestructionPct(int value) => m_destructionPct = value;

		public LogicData GetValue56() => m_value56;

		public void SetValue56(LogicData value) => m_value56 = value;

		public int GetExpLevel() => m_expLevel;

		public void SetExpLevel(int value) => m_expLevel = value;

		public int GetValue68() => m_value68;

		public void SetValue68(int value) => m_value68 = value;

		public int GetBracketPos() => m_bracketPos;

		public void SetBracketPos(int value) => m_bracketPos = value;

		public override RankingEntry Clone()
		{
			return new WarLeagueScoringEntry
			{
				m_value36 = m_value36,
				m_allianceBadgeData = m_allianceBadgeData,
				m_winStars = m_winStars,
				m_attackStars = m_attackStars,
				m_destructionPct = m_destructionPct,
				m_value56 = m_value56,
				m_expLevel = m_expLevel,
				m_value68 = m_value68,
				m_bracketPos = m_bracketPos
			};
		}
	}
}