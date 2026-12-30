using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 ProgressCapitalTutorialMessage (0x100cf70cc / 0x100cf70f4).</summary>
	public sealed class ProgressCapitalTutorialMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 16052;

		private LogicCapitalMissionData m_value144;

		public ProgressCapitalTutorialMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 9;

		public LogicCapitalMissionData GetValue144() => m_value144;

		public void SetValue144(LogicCapitalMissionData value) => m_value144 = value;

		public override void Decode()
		{
			base.Decode();
			m_value144 = (LogicCapitalMissionData)ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.CAPITAL_MISSION);
		}

		public override void Encode()
		{
			base.Encode();
			ByteStreamHelper.WriteDataReference(m_stream, m_value144);
		}
	}
}