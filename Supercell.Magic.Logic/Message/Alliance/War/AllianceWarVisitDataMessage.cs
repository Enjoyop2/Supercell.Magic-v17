using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cd2298 / 0x100cd2338.</summary>
	public sealed class AllianceWarVisitDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29784;

		private int m_value164 = -1;
		private LogicLong m_visitedAvatarId;
		private LogicClientHome m_visitedClientHome;
		private int m_visitType;
		private LogicClientAvatar m_visitorAvatar;
		private LogicData m_value176;

		public AllianceWarVisitDataMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_value164 = m_stream.ReadInt();
			m_visitedAvatarId = m_stream.ReadLong();
			m_visitedClientHome = new LogicClientHome();
			m_visitedClientHome.Decode(m_stream);
			m_visitType = m_stream.ReadInt();
			m_visitorAvatar = null;

			if (m_stream.ReadBoolean())
			{
				m_visitorAvatar = new LogicClientAvatar();
				m_visitorAvatar.Decode(m_stream);
			}

			m_value176 = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.BATTLE_MODIFIER);
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_value164);
			m_stream.WriteLong(m_visitedAvatarId);
			m_visitedClientHome.Encode(m_stream);
			m_stream.WriteInt(m_visitType);
			m_stream.WriteBoolean(m_visitorAvatar != null);

			if (m_visitorAvatar != null)
			{
				m_visitorAvatar.Encode(m_stream);
			}

			ByteStreamHelper.WriteDataReference(m_stream, m_value176);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 10;

		public override void Destruct()
		{
			base.Destruct();

			m_value164 = -1;
			m_visitedAvatarId = null;
			m_visitedClientHome = null;
			m_visitType = 0;
			m_visitorAvatar = null;
			m_value176 = null;
		}

		public int GetValue164() => m_value164;

		public void SetValue164(int value) => m_value164 = value;

		public LogicLong RemoveVisitedAvatarId()
		{
			LogicLong value = m_visitedAvatarId;
			m_visitedAvatarId = null;
			return value;
		}

		public void SetVisitedAvatarId(LogicLong value) => m_visitedAvatarId = value;

		public LogicClientHome RemoveVisitedClientHome()
		{
			LogicClientHome value = m_visitedClientHome;
			m_visitedClientHome = null;
			return value;
		}

		public void SetVisitedClientHome(LogicClientHome value) => m_visitedClientHome = value;

		public int GetVisitType() => m_visitType;

		public void SetVisitType(int value) => m_visitType = value;

		public LogicClientAvatar RemoveVisitorAvatar()
		{
			LogicClientAvatar value = m_visitorAvatar;
			m_visitorAvatar = null;
			return value;
		}

		public void SetVisitorAvatar(LogicClientAvatar value) => m_visitorAvatar = value;

		public LogicData GetValue176() => m_value176;

		public void SetValue176(LogicData value) => m_value176 = value;
	}
}