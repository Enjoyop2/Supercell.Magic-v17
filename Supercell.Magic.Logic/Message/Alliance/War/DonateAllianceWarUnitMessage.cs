namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode/decode at 0x100cd5370 / 0x100cd53b0.</summary>
    public sealed class DonateAllianceWarUnitMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19025;

        private LogicCharacterData m_allianceWarUnitCharacterData;
        private LogicLong m_avatarId;
        private bool m_quickDonate;

        public DonateAllianceWarUnitMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceWarUnitCharacterData = (LogicCharacterData) ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.CHARACTER);
            this.m_avatarId = this.m_stream.ReadLong();
            this.m_quickDonate = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();

            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_allianceWarUnitCharacterData);
            this.m_stream.WriteLong(this.m_avatarId);
            this.m_stream.WriteBoolean(this.m_quickDonate);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarUnitCharacterData = null;
            this.m_avatarId = null;
            this.m_quickDonate = false;
        }

        public LogicCharacterData GetAllianceWarUnitCharacterData() => this.m_allianceWarUnitCharacterData;

        public void SetAllianceWarUnitCharacterData(LogicCharacterData value) => this.m_allianceWarUnitCharacterData = value;

        public LogicLong GetAvatarId() => this.m_avatarId;

        public void SetAvatarId(LogicLong value) => this.m_avatarId = value;

        public bool GetQuickDonate() => this.m_quickDonate;

        public void SetQuickDonate(bool value) => this.m_quickDonate = value;
    }
}
