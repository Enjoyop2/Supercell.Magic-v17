using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 OwnAllianceDistrictDataMessage (0x100d5a224 / 0x100d5a364).</summary>
	public sealed class OwnAllianceDistrictDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23371;

		private bool b_value176;

		private int i_value192;

		private LogicClientAvatar m_ownerAvatar;
		private LogicLong m_lockedForEditingByAvatarId;
		private CapitalLoadingContext m_capitalContext;
		private LogicClientHome m_logicClientHome;
		private LogicClientAvatar m_playerAvatar;

		public OwnAllianceDistrictDataMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 55;

		public int GetValue192() => i_value192;

		public void SetValue192(int value) => i_value192 = value;

		public LogicClientAvatar GetOwnerAvatar() => m_ownerAvatar;

		public void SetOwnerAvatar(LogicClientAvatar value) => m_ownerAvatar = value;

		public LogicLong GetLockedForEditingByAvatarId() => m_lockedForEditingByAvatarId;

		public void SetLockedForEditingByAvatarId(LogicLong value) => m_lockedForEditingByAvatarId = value;

		public CapitalLoadingContext GetCapitalContext() => m_capitalContext;

		public void SetCapitalContext(CapitalLoadingContext value) => m_capitalContext = value;

		public LogicClientHome GetLogicClientHome() => m_logicClientHome;

		public void SetLogicClientHome(LogicClientHome value) => m_logicClientHome = value;

		public bool GetValue176() => b_value176;

		public void SetValue176(bool value) => b_value176 = value;

		public LogicClientAvatar GetPlayerAvatar() => m_playerAvatar;

		public void SetPlayerAvatar(LogicClientAvatar value) => m_playerAvatar = value;

		public override void Decode()
		{
			base.Decode();
			i_value192 = m_stream.ReadVInt();
			m_ownerAvatar = m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
			m_ownerAvatar?.Decode(m_stream);
			m_lockedForEditingByAvatarId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
			m_capitalContext = m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
			m_capitalContext?.Decode(m_stream);
			m_logicClientHome = m_stream.ReadBoolean() ? new LogicClientHome() : null;
			m_logicClientHome?.Decode(m_stream);
			b_value176 = m_stream.ReadBoolean();
			m_playerAvatar = m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
			m_playerAvatar?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value192);
			m_stream.WriteBoolean(m_ownerAvatar != null);
			m_ownerAvatar?.Encode(m_stream);
			m_stream.WriteBoolean(m_lockedForEditingByAvatarId != null);
			if (m_lockedForEditingByAvatarId != null)
				m_stream.WriteLong(m_lockedForEditingByAvatarId);
			m_stream.WriteBoolean(m_capitalContext != null);
			m_capitalContext?.Encode(m_stream);
			m_stream.WriteBoolean(m_logicClientHome != null);
			m_logicClientHome?.Encode(m_stream);
			m_stream.WriteBoolean(b_value176);
			m_stream.WriteBoolean(m_playerAvatar != null);
			m_playerAvatar?.Encode(m_stream);
		}
	}
}