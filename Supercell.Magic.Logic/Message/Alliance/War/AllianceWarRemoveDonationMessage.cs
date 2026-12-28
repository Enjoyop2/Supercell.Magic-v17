namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100c439b4 / 0x100c439e8.</summary>
    public sealed class AllianceWarRemoveDonationMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16351;

        private LogicCharacterData m_allianceWarUnitCharacterData;
        private int m_allianceWarUnitLevel;

        public AllianceWarRemoveDonationMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceWarUnitCharacterData = (LogicCharacterData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CHARACTER);
            this.m_allianceWarUnitLevel = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();

            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_allianceWarUnitCharacterData);
            this.m_stream.WriteInt(this.m_allianceWarUnitLevel);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarUnitCharacterData = null;
            this.m_allianceWarUnitLevel = 0;
        }

        public LogicCharacterData GetAllianceWarUnitCharacterData() => this.m_allianceWarUnitCharacterData;

        public void SetAllianceWarUnitCharacterData(LogicCharacterData value) => this.m_allianceWarUnitCharacterData = value;

        public int GetAllianceWarUnitLevel() => this.m_allianceWarUnitLevel;

        public void SetAllianceWarUnitLevel(int value) => this.m_allianceWarUnitLevel = value;
    }
}
