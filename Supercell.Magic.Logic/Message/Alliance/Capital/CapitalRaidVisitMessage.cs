using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidVisitMessage (0x100d448dc / 0x100d44934).</summary>
	public sealed class CapitalRaidVisitMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16114;

		private LogicLong m_raidId;

		public CapitalRaidVisitMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public LogicLong GetRaidId() => m_raidId;

		public void SetRaidId(LogicLong value) => m_raidId = value;

		public override void Decode()
		{
			base.Decode();
			m_raidId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_raidId != null);
			if (m_raidId != null)
				m_stream.WriteLong(m_raidId);
		}
	}
}