namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    /// <summary>v17.360.13 ProgressCapitalTutorialMessage (0x100cf70cc / 0x100cf70f4).</summary>
    public sealed class ProgressCapitalTutorialMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16052;

        private LogicCapitalMissionData m_value144;

        public ProgressCapitalTutorialMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicCapitalMissionData GetValue144() => this.m_value144;

        public void SetValue144(LogicCapitalMissionData value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = (LogicCapitalMissionData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CAPITAL_MISSION);
        }

        public override void Encode()
        {
            base.Encode();
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value144);
        }
    }
}
