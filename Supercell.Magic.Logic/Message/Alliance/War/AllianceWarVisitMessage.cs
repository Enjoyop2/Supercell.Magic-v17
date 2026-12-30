using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cd4370 / 0x100cd43d8.</summary>
	public sealed class AllianceWarVisitMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19269;

		private int i_visitType;

		private LogicLong m_targetAvatarId;
		private LogicLong m_warId;

		public AllianceWarVisitMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_targetAvatarId = m_stream.ReadLong();
			i_visitType = m_stream.ReadInt();
			m_warId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_targetAvatarId);
			m_stream.WriteInt(i_visitType);
			m_stream.WriteBoolean(m_warId != null);

			if (m_warId != null)
			{
				m_stream.WriteLong(m_warId);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public override void Destruct()
		{
			base.Destruct();

			m_targetAvatarId = null;
			i_visitType = 0;
			m_warId = null;
		}

		public LogicLong GetTargetAvatarId() => m_targetAvatarId;

		public void SetTargetAvatarId(LogicLong value) => m_targetAvatarId = value;

		public int GetVisitType() => i_visitType;

		public void SetVisitType(int value) => i_visitType = value;

		public LogicLong GetWarId() => m_warId;

		public void SetWarId(LogicLong value) => m_warId = value;
	}
}