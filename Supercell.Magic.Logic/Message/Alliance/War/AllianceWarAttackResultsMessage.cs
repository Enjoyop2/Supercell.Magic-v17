using Supercell.Magic.Logic.Message.Alliance.War.Event;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
	/// <summary>Game.i64 encode/decode at 0x100cc5364 / 0x100cc5414.</summary>
	public sealed class AllianceWarAttackResultsMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 27675;

		private bool b_value176;

		private int i_value180;

		private AllianceWarMemberEntry m_attackerEntry;
		private AllianceWarMemberEntry m_defenderEntry;
		private AllianceWarHeaderEntry m_attackerTeam;
		private AllianceWarHeaderEntry m_defenderTeam;
		private BattleReportWarStreamEntry m_battleReportWarStreamEntry;

		public AllianceWarAttackResultsMessage() : base(0)
		{
		}

		public override void Decode()
		{
			base.Decode();

			b_value176 = m_stream.ReadBoolean();
			i_value180 = m_stream.ReadInt();
			m_attackerEntry = new AllianceWarMemberEntry();
			m_attackerEntry.Decode(m_stream);
			m_defenderEntry = new AllianceWarMemberEntry();
			m_defenderEntry.Decode(m_stream);
			m_attackerTeam = new AllianceWarHeaderEntry();
			m_attackerTeam.Decode(m_stream);
			m_defenderTeam = new AllianceWarHeaderEntry();
			m_defenderTeam.Decode(m_stream);
			m_battleReportWarStreamEntry = null;

			if (m_stream.ReadBoolean())
			{
				m_battleReportWarStreamEntry = new BattleReportWarStreamEntry();
				m_battleReportWarStreamEntry.Decode(m_stream);
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteBoolean(b_value176);
			m_stream.WriteInt(i_value180);
			m_attackerEntry.Encode(m_stream);
			m_defenderEntry.Encode(m_stream);
			m_attackerTeam.Encode(m_stream);
			m_defenderTeam.Encode(m_stream);
			m_stream.WriteBoolean(m_battleReportWarStreamEntry != null);

			if (m_battleReportWarStreamEntry != null)
			{
				m_battleReportWarStreamEntry.Encode(m_stream);
			}
		}

		public override short GetMessageType() => MESSAGE_TYPE;

		public override int GetServiceNodeType() => 25;

		public override void Destruct()
		{
			base.Destruct();

			b_value176 = false;
			i_value180 = 0;
			m_attackerEntry = null;
			m_defenderEntry = null;
			m_attackerTeam = null;
			m_defenderTeam = null;
			m_battleReportWarStreamEntry = null;
		}

		public LogicLong GetWarId() => m_attackerEntry?.GetWarId();

		public bool GetValue176() => b_value176;

		public void SetValue176(bool value) => b_value176 = value;

		public int GetValue180() => i_value180;

		public void SetValue180(int value) => i_value180 = value;

		public AllianceWarMemberEntry RemoveAttackerEntry()
		{
			AllianceWarMemberEntry value = m_attackerEntry;
			m_attackerEntry = null;
			return value;
		}

		public void SetAttackerEntry(AllianceWarMemberEntry value) => m_attackerEntry = value;

		public AllianceWarMemberEntry RemoveDefenderEntry()
		{
			AllianceWarMemberEntry value = m_defenderEntry;
			m_defenderEntry = null;
			return value;
		}

		public void SetDefenderEntry(AllianceWarMemberEntry value) => m_defenderEntry = value;

		public AllianceWarHeaderEntry RemoveAttackerTeam()
		{
			AllianceWarHeaderEntry value = m_attackerTeam;
			m_attackerTeam = null;
			return value;
		}

		public void SetAttackerTeam(AllianceWarHeaderEntry value) => m_attackerTeam = value;

		public AllianceWarHeaderEntry RemoveDefenderTeam()
		{
			AllianceWarHeaderEntry value = m_defenderTeam;
			m_defenderTeam = null;
			return value;
		}

		public void SetDefenderTeam(AllianceWarHeaderEntry value) => m_defenderTeam = value;

		public BattleReportWarStreamEntry RemoveBattleReportWarStreamEntry()
		{
			BattleReportWarStreamEntry value = m_battleReportWarStreamEntry;
			m_battleReportWarStreamEntry = null;
			return value;
		}

		public void SetBattleReportWarStreamEntry(BattleReportWarStreamEntry value) => m_battleReportWarStreamEntry = value;
	}
}