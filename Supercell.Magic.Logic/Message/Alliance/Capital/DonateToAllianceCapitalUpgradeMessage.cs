using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 DonateToAllianceCapitalUpgradeMessage (0x100c55fc0 / 0x100c56030).</summary>
	public sealed class DonateToAllianceCapitalUpgradeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 19583;

		private bool b_value168;
		private int i_value172;
		private LogicCapitalDistrictData m_value144;
		private int i_value152;
		private LogicData m_value160;

		public DonateToAllianceCapitalUpgradeMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public bool GetValue168() => b_value168;

		public void SetValue168(bool value) => b_value168 = value;

		public int GetValue172() => i_value172;

		public void SetValue172(int value) => i_value172 = value;

		public LogicCapitalDistrictData GetValue144() => m_value144;

		public void SetValue144(LogicCapitalDistrictData value) => m_value144 = value;

		public int GetValue152() => i_value152;

		public void SetValue152(int value) => i_value152 = value;

		public LogicData GetValue160() => m_value160;

		public void SetValue160(LogicData value) => m_value160 = value;

		public override void Decode()
		{
			base.Decode();
			b_value168 = m_stream.ReadBoolean();
			i_value172 = m_stream.ReadVInt();
			m_value144 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CAPITAL_DISTRICT);
			i_value152 = m_stream.ReadVInt();
			m_value160 = ByteStreamHelper.ReadDataReference(m_stream);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(b_value168);
			m_stream.WriteVInt(i_value172);
			ByteStreamHelper.WriteDataReference(m_stream, m_value144);
			m_stream.WriteVInt(i_value152);
			ByteStreamHelper.WriteDataReference(m_stream, m_value160);
		}
	}
}