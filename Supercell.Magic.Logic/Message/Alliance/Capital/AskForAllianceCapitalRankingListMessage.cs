using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 AskForAllianceCapitalRankingListMessage (0x100dce540 / 0x100dce5ac).</summary>
	public sealed class AskForAllianceCapitalRankingListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 13877;

		private bool b_value152;

		private LogicLong m_allianceId;

		public AskForAllianceCapitalRankingListMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 66;

		public bool GetValue152() => b_value152;

		public void SetValue152(bool value) => b_value152 = value;

		public LogicLong GetAllianceId() => m_allianceId;

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public override void Decode()
		{
			base.Decode();
			b_value152 = m_stream.ReadBoolean();
			m_allianceId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(b_value152);
			m_stream.WriteBoolean(m_allianceId != null);
			if (m_allianceId != null)
				m_stream.WriteLong(m_allianceId);
		}
	}
}