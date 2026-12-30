using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Scoring
{
	/// <summary>Game.i64 encode at 0x100de439c.</summary>
	public sealed class WarLeagueScoringEntry : RankingEntry
	{
		private int i_value36;
		private int m_allianceBadgeData = -1;
		private int i_winStars;
		private int i_attackStars;
		private int i_destructionPct;
		private LogicData m_value56;
		private int i_expLevel;
		private int i_value68;
		private int i_bracketPos;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_value36 = stream.ReadInt();
			m_allianceBadgeData = stream.ReadInt();
			i_winStars = stream.ReadInt();
			i_attackStars = stream.ReadInt();
			i_destructionPct = stream.ReadInt();
			m_value56 = ByteStreamHelper.ReadDataReference(stream);
			i_expLevel = stream.ReadInt();
			i_value68 = stream.ReadInt();
			i_bracketPos = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_value36);
			encoder.WriteInt(m_allianceBadgeData);
			encoder.WriteInt(i_winStars);
			encoder.WriteInt(i_attackStars);
			encoder.WriteInt(i_destructionPct);
			ByteStreamHelper.WriteDataReference(encoder, m_value56);
			encoder.WriteInt(i_expLevel);
			encoder.WriteInt(i_value68);
			encoder.WriteInt(i_bracketPos);
		}

		public override void Destruct()
		{
			i_value36 = 0;
			m_allianceBadgeData = -1;
			i_winStars = 0;
			i_attackStars = 0;
			i_destructionPct = 0;
			m_value56 = null;
			i_expLevel = 0;
			i_value68 = 0;
			i_bracketPos = 0;
			base.Destruct();
		}

		public int GetValue36() => i_value36;

		public void SetValue36(int value) => i_value36 = value;

		public int GetAllianceBadgeData() => m_allianceBadgeData;

		public void SetAllianceBadgeData(int value) => m_allianceBadgeData = value;

		public int GetWinStars() => i_winStars;

		public void SetWinStars(int value) => i_winStars = value;

		public int GetAttackStars() => i_attackStars;

		public void SetAttackStars(int value) => i_attackStars = value;

		public int GetDestructionPct() => i_destructionPct;

		public void SetDestructionPct(int value) => i_destructionPct = value;

		public LogicData GetValue56() => m_value56;

		public void SetValue56(LogicData value) => m_value56 = value;

		public int GetExpLevel() => i_expLevel;

		public void SetExpLevel(int value) => i_expLevel = value;

		public int GetValue68() => i_value68;

		public void SetValue68(int value) => i_value68 = value;

		public int GetBracketPos() => i_bracketPos;

		public void SetBracketPos(int value) => i_bracketPos = value;

		public override RankingEntry Clone()
		{
			return new WarLeagueScoringEntry
			{
				i_value36 = i_value36,
				m_allianceBadgeData = m_allianceBadgeData,
				i_winStars = i_winStars,
				i_attackStars = i_attackStars,
				i_destructionPct = i_destructionPct,
				m_value56 = m_value56,
				i_expLevel = i_expLevel,
				i_value68 = i_value68,
				i_bracketPos = i_bracketPos
			};
		}
	}
}