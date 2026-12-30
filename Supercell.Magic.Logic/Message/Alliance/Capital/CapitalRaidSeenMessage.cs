using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidSeenMessage (0x100d3e48c / 0x100d3e4e4).</summary>
	public sealed class CapitalRaidSeenMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16463;

		private LogicLong m_raidId;

		public CapitalRaidSeenMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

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