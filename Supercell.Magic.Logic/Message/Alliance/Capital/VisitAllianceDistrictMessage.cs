using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 VisitAllianceDistrictMessage (0x100d5f3a0 / 0x100d5f400).</summary>
	public sealed class VisitAllianceDistrictMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 18424;

		private LogicCapitalDistrictData m_value152;
		private LogicLong m_allianceId;

		public VisitAllianceDistrictMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 55;

		public LogicCapitalDistrictData GetValue152() => m_value152;

		public void SetValue152(LogicCapitalDistrictData value) => m_value152 = value;

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public override void Decode()
		{
			base.Decode();
			m_value152 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CAPITAL_DISTRICT);
			m_allianceId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			ByteStreamHelper.WriteDataReference(m_stream, m_value152);
			m_stream.WriteBoolean(m_allianceId != null);
			if (m_allianceId != null)
				m_stream.WriteLong(m_allianceId);
		}
	}
}