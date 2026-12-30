using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	public class LogicWarStats
	{
		private int
			i_attacks,
			i_attackStars,
			i_defenseStars,
			i_destructionPct;

		private LogicLong m_avatarId;

		public virtual void Destruct()
		{
			m_avatarId = null;
			i_attacks = 0;
			i_attackStars = 0;
			i_defenseStars = 0;
			i_destructionPct = 0;
		}

		/// <summary>LogicWarStats::encode (0x100CD7338).</summary>
		public virtual void Encode(ChecksumEncoder encoder)
		{
			m_avatarId.Encode(encoder);
			encoder.WriteInt(i_attacks);
			encoder.WriteInt(i_attackStars);
			encoder.WriteInt(i_defenseStars);
			encoder.WriteInt(i_destructionPct);
		}

		/// <summary>LogicWarStats::decode (0x100CD73AC).</summary>
		public virtual void Decode(ByteStream stream)
		{
			m_avatarId = new LogicLong();
			m_avatarId.Decode(stream);
			i_attacks = stream.ReadInt();
			i_attackStars = stream.ReadInt();
			i_defenseStars = stream.ReadInt();
			i_destructionPct = stream.ReadInt();
		}

		public LogicLong GetAvatarId() =>
			m_avatarId;

		public int GetAttacks() =>
			i_attacks;

		public int GetAttackStars() =>
			i_attackStars;

		public int GetDefenseStars() =>
			i_defenseStars;

		public int GetDestructionPct() =>
			i_destructionPct;

		public void SetAvatarId(LogicLong value) => m_avatarId = value;

		public void SetAttacks(int value) => i_attacks = value;

		public void SetAttackStars(int value) => i_attackStars = value;

		public void SetDefenseStars(int value) => i_defenseStars = value;

		public void SetDestructionPct(int value) => i_destructionPct = value;
	}
}