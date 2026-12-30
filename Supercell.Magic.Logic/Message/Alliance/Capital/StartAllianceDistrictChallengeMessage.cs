using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 StartAllianceDistrictChallengeMessage (0x100c6a514 / 0x100c6a564).</summary>
	public sealed class StartAllianceDistrictChallengeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15953;

		private int i_value168;

		private string m_value144 = string.Empty;

		private LogicCapitalDistrictData m_value160;

		public StartAllianceDistrictChallengeMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public int GetValue168() => i_value168;

		public void SetValue168(int value) => i_value168 = value;

		public string GetValue144() => m_value144;

		public void SetValue144(string value) => m_value144 = value;

		public LogicCapitalDistrictData GetValue160() => m_value160;

		public void SetValue160(LogicCapitalDistrictData value) => m_value160 = value;

		public override void Decode()
		{
			base.Decode();
			i_value168 = m_stream.ReadVInt();
			m_value144 = m_stream.ReadStringReference(900000);
			m_value160 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CAPITAL_DISTRICT);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value168);
			m_stream.WriteStringReference(m_value144);
			ByteStreamHelper.WriteDataReference(m_stream, m_value160);
		}
	}
}