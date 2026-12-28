namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Message.Alliance.War.Event;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cc5364 / 0x100cc5414.</summary>
    public sealed class AllianceWarAttackResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27675;

        private bool m_value176;
        private int m_value180;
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

            this.m_value176 = this.m_stream.ReadBoolean();
            this.m_value180 = this.m_stream.ReadInt();
            this.m_attackerEntry = new AllianceWarMemberEntry();
            this.m_attackerEntry.Decode(this.m_stream);
            this.m_defenderEntry = new AllianceWarMemberEntry();
            this.m_defenderEntry.Decode(this.m_stream);
            this.m_attackerTeam = new AllianceWarHeaderEntry();
            this.m_attackerTeam.Decode(this.m_stream);
            this.m_defenderTeam = new AllianceWarHeaderEntry();
            this.m_defenderTeam.Decode(this.m_stream);
            this.m_battleReportWarStreamEntry = null;

            if (this.m_stream.ReadBoolean())
            {
                this.m_battleReportWarStreamEntry = new BattleReportWarStreamEntry();
                this.m_battleReportWarStreamEntry.Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteBoolean(this.m_value176);
            this.m_stream.WriteInt(this.m_value180);
            this.m_attackerEntry.Encode(this.m_stream);
            this.m_defenderEntry.Encode(this.m_stream);
            this.m_attackerTeam.Encode(this.m_stream);
            this.m_defenderTeam.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_battleReportWarStreamEntry != null);

            if (this.m_battleReportWarStreamEntry != null)
            {
                this.m_battleReportWarStreamEntry.Encode(this.m_stream);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_value176 = false;
            this.m_value180 = 0;
            this.m_attackerEntry = null;
            this.m_defenderEntry = null;
            this.m_attackerTeam = null;
            this.m_defenderTeam = null;
            this.m_battleReportWarStreamEntry = null;
        }

        public LogicLong GetWarId() => this.m_attackerEntry?.GetWarId();

        public bool GetValue176() => this.m_value176;

        public void SetValue176(bool value) => this.m_value176 = value;

        public int GetValue180() => this.m_value180;

        public void SetValue180(int value) => this.m_value180 = value;

        public AllianceWarMemberEntry RemoveAttackerEntry()
        {
            AllianceWarMemberEntry value = this.m_attackerEntry;
            this.m_attackerEntry = null;
            return value;
        }

        public void SetAttackerEntry(AllianceWarMemberEntry value) => this.m_attackerEntry = value;

        public AllianceWarMemberEntry RemoveDefenderEntry()
        {
            AllianceWarMemberEntry value = this.m_defenderEntry;
            this.m_defenderEntry = null;
            return value;
        }

        public void SetDefenderEntry(AllianceWarMemberEntry value) => this.m_defenderEntry = value;

        public AllianceWarHeaderEntry RemoveAttackerTeam()
        {
            AllianceWarHeaderEntry value = this.m_attackerTeam;
            this.m_attackerTeam = null;
            return value;
        }

        public void SetAttackerTeam(AllianceWarHeaderEntry value) => this.m_attackerTeam = value;

        public AllianceWarHeaderEntry RemoveDefenderTeam()
        {
            AllianceWarHeaderEntry value = this.m_defenderTeam;
            this.m_defenderTeam = null;
            return value;
        }

        public void SetDefenderTeam(AllianceWarHeaderEntry value) => this.m_defenderTeam = value;

        public BattleReportWarStreamEntry RemoveBattleReportWarStreamEntry()
        {
            BattleReportWarStreamEntry value = this.m_battleReportWarStreamEntry;
            this.m_battleReportWarStreamEntry = null;
            return value;
        }

        public void SetBattleReportWarStreamEntry(BattleReportWarStreamEntry value) => this.m_battleReportWarStreamEntry = value;
    }
}
