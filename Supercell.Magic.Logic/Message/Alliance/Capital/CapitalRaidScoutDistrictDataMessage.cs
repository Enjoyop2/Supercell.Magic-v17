using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 CapitalRaidScoutDistrictDataMessage (0x100d3609c / 0x100d36194).</summary>
	public sealed class CapitalRaidScoutDistrictDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23717;

		private int i_value176;

		private CapitalRaidAllianceEntry m_visitedAllianceEntry;
		private CapitalLoadingContext m_visitedCapitalContext;
		private LogicClientHome m_visitedClientHome;
		private LogicClientAvatar m_visitorAvatar;

		public CapitalRaidScoutDistrictDataMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 63;

		public int GetValue176() => i_value176;

		public void SetValue176(int value) => i_value176 = value;

		public CapitalRaidAllianceEntry GetVisitedAllianceEntry() => m_visitedAllianceEntry;

		public void SetVisitedAllianceEntry(CapitalRaidAllianceEntry value) => m_visitedAllianceEntry = value;

		public CapitalLoadingContext GetVisitedCapitalContext() => m_visitedCapitalContext;

		public void SetVisitedCapitalContext(CapitalLoadingContext value) => m_visitedCapitalContext = value;

		public LogicClientHome GetVisitedClientHome() => m_visitedClientHome;

		public void SetVisitedClientHome(LogicClientHome value) => m_visitedClientHome = value;

		public LogicClientAvatar GetVisitorAvatar() => m_visitorAvatar;

		public void SetVisitorAvatar(LogicClientAvatar value) => m_visitorAvatar = value;

		public override void Decode()
		{
			base.Decode();
			i_value176 = m_stream.ReadVInt();
			m_visitedAllianceEntry = m_stream.ReadBoolean() ? new CapitalRaidAllianceEntry() : null;
			m_visitedAllianceEntry?.Decode(m_stream);
			m_visitedCapitalContext = m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
			m_visitedCapitalContext?.Decode(m_stream);
			m_visitedClientHome = m_stream.ReadBoolean() ? new LogicClientHome() : null;
			m_visitedClientHome?.Decode(m_stream);
			m_visitorAvatar = m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
			m_visitorAvatar?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value176);
			m_stream.WriteBoolean(m_visitedAllianceEntry != null);
			m_visitedAllianceEntry?.Encode(m_stream);
			m_stream.WriteBoolean(m_visitedCapitalContext != null);
			m_visitedCapitalContext?.Encode(m_stream);
			m_stream.WriteBoolean(m_visitedClientHome != null);
			m_visitedClientHome?.Encode(m_stream);
			m_stream.WriteBoolean(m_visitorAvatar != null);
			m_visitorAvatar?.Encode(m_stream);
		}
	}
}