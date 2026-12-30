using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Battle
{
	public sealed class BuilderBaseBattleDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21850;

		private LogicClientHome m_home;
		private LogicClientAvatar m_defenderAvatar;
		private LogicClientAvatar m_attackerAvatar;
		private int i_value168;
		private int i_value172;
		private int i_value176;
		private bool b_value180;

		// v17.360.13 BuilderBaseBattleDataMessage::decode (0x100D1DF8C)
		public override void Decode()
		{
			i_value168 = m_stream.ReadVInt();
			m_attackerAvatar = m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
			m_attackerAvatar?.Decode(m_stream);
			i_value172 = m_stream.ReadVInt();
			i_value176 = m_stream.ReadVInt();
			m_home = m_stream.ReadBoolean() ? new LogicClientHome() : null;
			m_home?.Decode(m_stream);
			b_value180 = m_stream.ReadBoolean();
			m_defenderAvatar = m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
			m_defenderAvatar?.Decode(m_stream);
		}

		// v17.360.13 BuilderBaseBattleDataMessage::encode (0x100D1DE7C)
		public override void Encode()
		{
			m_stream.WriteVInt(i_value168);
			m_stream.WriteBoolean(m_attackerAvatar != null);
			m_attackerAvatar?.Encode(m_stream);
			m_stream.WriteVInt(i_value172);
			m_stream.WriteVInt(i_value176);
			m_stream.WriteBoolean(m_home != null);
			m_home?.Encode(m_stream);
			m_stream.WriteBoolean(b_value180);
			m_stream.WriteBoolean(m_defenderAvatar != null);
			m_defenderAvatar?.Encode(m_stream);
		}

		public LogicClientHome RemoveHome()
		{
			LogicClientHome home = m_home;
			m_home = null;
			return home;
		}

		public LogicClientAvatar RemoveDefenderAvatar()
		{
			LogicClientAvatar avatar = m_defenderAvatar;
			m_defenderAvatar = null;
			return avatar;
		}

		public LogicClientAvatar RemoveAttackerAvatar()
		{
			LogicClientAvatar avatar = m_attackerAvatar;
			m_attackerAvatar = null;
			return avatar;
		}

		public override void Destruct()
		{
			RemoveHome()?.Destruct();
			RemoveDefenderAvatar()?.Destruct();
			RemoveAttackerAvatar()?.Destruct();
			base.Destruct();
		}

		public BuilderBaseBattleDataMessage() : base(0)
		{
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 27;
	}
}