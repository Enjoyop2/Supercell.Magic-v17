namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    public sealed class ProgressCapitalTutorialMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12254;

        private LogicCapitalMissionData m_mission;

        public ProgressCapitalTutorialMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicCapitalMissionData GetMission() => this.m_mission;

        public void SetMission(LogicCapitalMissionData value) => this.m_mission = value;

        public override void Decode()
        {
            base.Decode();
            this.m_mission = (LogicCapitalMissionData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_MISSION);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_mission);
        }
    }
}
