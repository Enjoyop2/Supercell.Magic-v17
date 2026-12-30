using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidMemberMessage (0x100d3311c / 0x100d33174).</summary>
	public sealed class CapitalRaidMemberMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22154;

		private CapitalRaidMemberEntry m_memberEntry;

		public CapitalRaidMemberMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public CapitalRaidMemberEntry GetMemberEntry() => m_memberEntry;

		public void SetMemberEntry(CapitalRaidMemberEntry value) => m_memberEntry = value;

		public override void Decode()
		{
			base.Decode();
			m_memberEntry = m_stream.ReadBoolean() ? new CapitalRaidMemberEntry() : null;
			m_memberEntry?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_memberEntry != null);
			m_memberEntry?.Encode(m_stream);
		}
	}
}