using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100c1a764 / 0x100c1a798.</summary>
	public sealed class AllianceDataFailedForFriendlyWarMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24407;

		private int m_reason;
		private LogicLong m_allianceId;

		public AllianceDataFailedForFriendlyWarMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			m_reason = m_stream.ReadInt();
			m_allianceId = m_stream.ReadLong();
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(m_reason);
			m_stream.WriteLong(m_allianceId);
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public override void Destruct()
		{
			base.Destruct();

			m_reason = 0;
			m_allianceId = null;
		}

		public int GetReason() => m_reason;

		public void SetReason(int value) => m_reason = value;

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;
	}
}