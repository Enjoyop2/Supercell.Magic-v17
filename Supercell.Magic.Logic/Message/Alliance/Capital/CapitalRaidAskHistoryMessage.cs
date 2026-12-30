using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidAskHistoryMessage (0x100d22e18 / 0x100d22e70).</summary>
	public sealed class CapitalRaidAskHistoryMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 12762;

		private LogicLong m_allianceId;

		public CapitalRaidAskHistoryMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 64;

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public override void Decode()
		{
			base.Decode();
			m_allianceId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_allianceId != null);
			if (m_allianceId != null)
				m_stream.WriteLong(m_allianceId);
		}
	}
}