using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class LogicWarStats
	{
		private LogicLong m_avatarId;
		private int m_attacks;
		private int m_attackStars;
		private int m_defenseStars;
		private int m_destructionPct;

		public virtual void Destruct()
		{
			m_avatarId = null;
			m_attacks = 0;
			m_attackStars = 0;
			m_defenseStars = 0;
			m_destructionPct = 0;
		}

		/// <summary>LogicWarStats::encode (0x100CD7338).</summary>
		public virtual void Encode(ChecksumEncoder encoder)
		{
			m_avatarId.Encode(encoder);
			encoder.WriteInt(m_attacks);
			encoder.WriteInt(m_attackStars);
			encoder.WriteInt(m_defenseStars);
			encoder.WriteInt(m_destructionPct);
		}

		/// <summary>LogicWarStats::decode (0x100CD73AC).</summary>
		public virtual void Decode(ByteStream stream)
		{
			m_avatarId = new LogicLong();
			m_avatarId.Decode(stream);
			m_attacks = stream.ReadInt();
			m_attackStars = stream.ReadInt();
			m_defenseStars = stream.ReadInt();
			m_destructionPct = stream.ReadInt();
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public int GetAttacks()
		{
			return m_attacks;
		}

		public int GetAttackStars()
		{
			return m_attackStars;
		}

		public int GetDefenseStars()
		{
			return m_defenseStars;
		}

		public int GetDestructionPct()
		{
			return m_destructionPct;
		}

		public void SetAvatarId(LogicLong value) => m_avatarId = value;

		public void SetAttacks(int value) => m_attacks = value;

		public void SetAttackStars(int value) => m_attackStars = value;

		public void SetDefenseStars(int value) => m_defenseStars = value;

		public void SetDestructionPct(int value) => m_destructionPct = value;
	}
}