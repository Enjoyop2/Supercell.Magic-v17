using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
	/// <summary>v17.360.13 AllianceDistrictBattleReplayMessage (0x100c20650 / 0x100c206d4).</summary>
	public sealed class AllianceDistrictBattleReplayMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 17420;

		private LogicLong m_entryId;
		private LogicLong m_raidId;

		public AllianceDistrictBattleReplayMessage() : base(0) { }

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 11;

		public LogicLong GetEntryId() => m_entryId;

		public void SetEntryId(LogicLong value) => m_entryId = value;

		public LogicLong GetRaidId() => m_raidId;

		public void SetRaidId(LogicLong value) => m_raidId = value;

		public override void Decode()
		{
			base.Decode();
			m_entryId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
			m_raidId = m_stream.ReadBoolean() ? m_stream.ReadLong() : null;
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBoolean(m_entryId != null);
			if (m_entryId != null)
				m_stream.WriteLong(m_entryId);
			m_stream.WriteBoolean(m_raidId != null);
			if (m_raidId != null)
				m_stream.WriteLong(m_raidId);
		}
	}
}