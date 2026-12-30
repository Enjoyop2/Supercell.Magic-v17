using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 UpdateAllianceDistrictCapitalInfoMessage (0x100d5d464 / 0x100d5d4bc).</summary>
	public sealed class UpdateAllianceDistrictCapitalInfoMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 24365;

		private CapitalLoadingContext m_capitalLoadingContext;

		public UpdateAllianceDistrictCapitalInfoMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 55;

		public CapitalLoadingContext GetCapitalLoadingContext() => m_capitalLoadingContext;

		public void SetCapitalLoadingContext(CapitalLoadingContext value) => m_capitalLoadingContext = value;

		public override void Decode()
		{
			base.Decode();
			m_capitalLoadingContext = m_stream.ReadBoolean() ? new CapitalLoadingContext() : null;
			m_capitalLoadingContext?.Decode(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_capitalLoadingContext != null);
			m_capitalLoadingContext?.Encode(m_stream);
		}
	}
}