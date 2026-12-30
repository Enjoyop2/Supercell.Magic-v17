using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cc2300 / 0x100cc2374.</summary>
	public sealed class AllianceWarAttackDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22908;

		private LogicClientAvatar m_attackerAvatar;
		private LogicClientHome m_defenderClientHome;
		private LogicClientAvatar m_defenderAvatar;
		private int i_currentTimeSecondsSinceEpoch;
		private int i_warType;
		private LogicData m_value176;

		public AllianceWarAttackDataMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_attackerAvatar = new LogicClientAvatar();
			m_attackerAvatar.Decode(m_stream);
			m_defenderClientHome = new LogicClientHome();
			m_defenderClientHome.Decode(m_stream);
			m_defenderAvatar = new LogicClientAvatar();
			m_defenderAvatar.Decode(m_stream);
			i_currentTimeSecondsSinceEpoch = m_stream.ReadInt();
			i_warType = m_stream.ReadInt();
			m_value176 = m_stream.IsAtEnd() ? null : ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.BATTLE_MODIFIER);
		}

		public override void Encode()
		{
			base.Encode();

			m_attackerAvatar.Encode(m_stream);
			m_defenderClientHome.Encode(m_stream);
			m_defenderAvatar.Encode(m_stream);
			m_stream.WriteInt(i_currentTimeSecondsSinceEpoch);
			m_stream.WriteInt(i_warType);
			ByteStreamHelper.WriteDataReference(m_stream, m_value176);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 10;

		public override void Destruct()
		{
			base.Destruct();

			m_attackerAvatar = null;
			m_defenderClientHome = null;
			m_defenderAvatar = null;
			i_currentTimeSecondsSinceEpoch = 0;
			i_warType = 0;
			m_value176 = null;
		}

		public LogicClientAvatar RemoveAttackerAvatar()
		{
			LogicClientAvatar value = m_attackerAvatar;
			m_attackerAvatar = null;
			return value;
		}

		public void SetAttackerAvatar(LogicClientAvatar value) => m_attackerAvatar = value;

		public LogicClientHome RemoveDefenderClientHome()
		{
			LogicClientHome value = m_defenderClientHome;
			m_defenderClientHome = null;
			return value;
		}

		public void SetDefenderClientHome(LogicClientHome value) => m_defenderClientHome = value;

		public LogicClientAvatar RemoveDefenderAvatar()
		{
			LogicClientAvatar value = m_defenderAvatar;
			m_defenderAvatar = null;
			return value;
		}

		public void SetDefenderAvatar(LogicClientAvatar value) => m_defenderAvatar = value;

		public int GetCurrentTimeSecondsSinceEpoch() => i_currentTimeSecondsSinceEpoch;

		public void SetCurrentTimeSecondsSinceEpoch(int value) => i_currentTimeSecondsSinceEpoch = value;

		public int GetWarType() => i_warType;

		public void SetWarType(int value) => i_warType = value;

		public LogicData GetValue176() => m_value176;

		public void SetValue176(LogicData value) => m_value176 = value;
	}
}