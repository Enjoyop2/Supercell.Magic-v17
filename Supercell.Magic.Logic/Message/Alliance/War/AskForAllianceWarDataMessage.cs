using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100c4a570 / 0x100c4a5b0.</summary>
	public sealed class AskForAllianceWarDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16833;

		private int i_value160;

		private LogicLong m_allianceId;
		private LogicLong m_warId;

		public AskForAllianceWarDataMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_allianceId = m_stream.ReadLong();
			m_warId = m_stream.ReadLong();
			i_value160 = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteLong(m_allianceId);
			m_stream.WriteLong(m_warId);
			m_stream.WriteInt(i_value160);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			m_warId = null;
			i_value160 = 0;
		}

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public LogicLong GetWarId() => m_warId;

		public void SetWarId(LogicLong value) => m_warId = value;

		public int GetValue160() => i_value160;

		public void SetValue160(int value) => i_value160 = value;
	}
}