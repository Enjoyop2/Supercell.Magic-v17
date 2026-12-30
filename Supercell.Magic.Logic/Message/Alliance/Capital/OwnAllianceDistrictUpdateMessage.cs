using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 OwnAllianceDistrictUpdateMessage (0x100d5b4b0 / 0x100d5b510).</summary>
	public sealed class OwnAllianceDistrictUpdateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23268;

		private LogicLong m_lockedForEditingByAvatarId;
		private int m_value144;

		public OwnAllianceDistrictUpdateMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 55;

		public LogicLong GetLockedForEditingByAvatarId() => m_lockedForEditingByAvatarId;

		public void SetLockedForEditingByAvatarId(LogicLong value) => m_lockedForEditingByAvatarId = value;

		public int GetValue144() => m_value144;

		public void SetValue144(int value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_lockedForEditingByAvatarId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
			m_value144 = m_stream.ReadVInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_lockedForEditingByAvatarId != null);
			if (m_lockedForEditingByAvatarId != null)
				m_stream.WriteLong(m_lockedForEditingByAvatarId);
			m_stream.WriteVInt(m_value144);
		}
	}
}