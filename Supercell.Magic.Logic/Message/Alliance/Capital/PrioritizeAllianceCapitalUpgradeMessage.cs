using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 PrioritizeAllianceCapitalUpgradeMessage (0x100c601a4 / 0x100c601f4).</summary>
	public sealed class PrioritizeAllianceCapitalUpgradeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 15476;

		private int i_value152;
		private int i_value156;
		private LogicCapitalDistrictData m_value144;

		public PrioritizeAllianceCapitalUpgradeMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public int GetValue152() => i_value152;

		public void SetValue152(int value) => i_value152 = value;

		public int GetValue156() => i_value156;

		public void SetValue156(int value) => i_value156 = value;

		public LogicCapitalDistrictData GetValue144() => m_value144;

		public void SetValue144(LogicCapitalDistrictData value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			i_value152 = m_stream.ReadVInt();
			i_value156 = m_stream.ReadVInt();
			m_value144 = (LogicCapitalDistrictData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CAPITAL_DISTRICT);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteVInt(i_value152);
			m_stream.WriteVInt(i_value156);
			ByteStreamHelper.WriteDataReference(m_stream, m_value144);
		}
	}
}