using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance
{
	// v17.360.13 0x100CBB694 / 0x100CBB6EC
	public sealed class RequestAllianceNoticesMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15292;

		private AllianceSearchPreferences m_searchPreferences;

		public RequestAllianceNoticesMessage() : this(0) { }
		public RequestAllianceNoticesMessage(short messageVersion) : base(messageVersion) { }

		public override void Decode()
		{
			base.Decode();
			m_searchPreferences = null;
			if (m_stream.ReadBoolean())
			{
				m_searchPreferences = new AllianceSearchPreferences();
				m_searchPreferences.Decode(m_stream);
			}
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_searchPreferences != null);
			m_searchPreferences?.Encode(m_stream);
		}

		public override short GetMessageType() => MESSAGE_TYPE;
		public override int GetServiceNodeType() => 9;

		public override void Destruct()
		{
			base.Destruct();
			m_searchPreferences = null;
		}

		public AllianceSearchPreferences GetSearchPreferences() => m_searchPreferences;
		public void SetSearchPreferences(AllianceSearchPreferences value) => m_searchPreferences = value;
	}
}