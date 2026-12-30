using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 VisitedAllianceDistrictDataMessage (0x100d60448 / 0x100d60534).</summary>
	public sealed class VisitedAllianceDistrictDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 26580;

		private LogicClientAvatar m_visitorAvatar;
		private CapitalLoadingContext m_capitalContext;
		private LogicClientHome m_logicClientHome;
		private LogicClientAvatar m_ownerAvatar;

		public VisitedAllianceDistrictDataMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 55;

		public LogicClientAvatar GetVisitorAvatar() => m_visitorAvatar;

		public void SetVisitorAvatar(LogicClientAvatar value) => m_visitorAvatar = value;

		public CapitalLoadingContext GetCapitalContext() => m_capitalContext;

		public void SetCapitalContext(CapitalLoadingContext value) => m_capitalContext = value;

		public LogicClientHome GetLogicClientHome() => m_logicClientHome;

		public void SetLogicClientHome(LogicClientHome value) => m_logicClientHome = value;

		public LogicClientAvatar GetOwnerAvatar() => m_ownerAvatar;

		public void SetOwnerAvatar(LogicClientAvatar value) => m_ownerAvatar = value;

		public override void Decode()
		{
			base.Decode();
			m_visitorAvatar = m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
			m_visitorAvatar?.Decode(m_stream);
			m_capitalContext = m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
			m_capitalContext?.Decode(m_stream);
			m_logicClientHome = m_stream.ReadBoolean() ? new LogicClientHome() : null;
			m_logicClientHome?.Decode(m_stream);
			m_ownerAvatar = m_stream.ReadBoolean() ? new LogicClientAvatar() : null;
			m_ownerAvatar?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_visitorAvatar != null);
			m_visitorAvatar?.Encode(m_stream);
			m_stream.WriteBoolean(m_capitalContext != null);
			m_capitalContext?.Encode(m_stream);
			m_stream.WriteBoolean(m_logicClientHome != null);
			m_logicClientHome?.Encode(m_stream);
			m_stream.WriteBoolean(m_ownerAvatar != null);
			m_ownerAvatar?.Encode(m_stream);
		}
	}
}