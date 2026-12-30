using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 GoOwnAllianceDistrictMessage (0x100d591ec / 0x100d59228).</summary>
	public sealed class GoOwnAllianceDistrictMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13261;

		private bool b_value152;

		private LogicCapitalDistrictData m_value144;

		public GoOwnAllianceDistrictMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public bool GetValue152() => b_value152;

		public void SetValue152(bool value) => b_value152 = value;

		public LogicCapitalDistrictData GetValue144() => m_value144;

		public void SetValue144(LogicCapitalDistrictData value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			b_value152 = m_stream.ReadBoolean();
			m_value144 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CAPITAL_DISTRICT);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(b_value152);
			ByteStreamHelper.WriteDataReference(m_stream, m_value144);
		}
	}
}