using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidDistrictUpdateMessage (0x100d2c364 / 0x100d2c3e8).</summary>
	public sealed class CapitalRaidDistrictUpdateMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24903;

		private CapitalRaidStreamEntry m_streamEntry;
		private CapitalRaidDistrictEntry m_districtEntry;

		public CapitalRaidDistrictUpdateMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 63;

		public CapitalRaidStreamEntry GetStreamEntry() => m_streamEntry;

		public void SetStreamEntry(CapitalRaidStreamEntry value) => m_streamEntry = value;

		public CapitalRaidDistrictEntry GetDistrictEntry() => m_districtEntry;

		public void SetDistrictEntry(CapitalRaidDistrictEntry value) => m_districtEntry = value;

		public override void Decode()
		{
			base.Decode();
			m_streamEntry = m_stream.ReadBoolean() ? new CapitalRaidStreamEntry() : null;
			m_streamEntry?.Decode(m_stream);
			m_districtEntry = m_stream.ReadBoolean() ? new CapitalRaidDistrictEntry() : null;
			m_districtEntry?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_streamEntry != null);
			m_streamEntry?.Encode(m_stream);
			m_stream.WriteBoolean(m_districtEntry != null);
			m_districtEntry?.Encode(m_stream);
		}
	}
}