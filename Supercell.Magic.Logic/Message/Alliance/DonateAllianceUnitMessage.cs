namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public class DonateAllianceUnitMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17037;

        private LogicCombatItemData m_allianceUnitCharacterData;
        private LogicLong m_streamId;
        private bool m_quickDonate;

        public DonateAllianceUnitMessage() : this(0)
        {
            // DonateAllianceUnitMessage.
        }

        public DonateAllianceUnitMessage(short messageVersion) : base(messageVersion)
        {
            // DonateAllianceUnitMessage.
        }

        public override void Decode()
        {
            base.Decode();

            int combatItemType = this.m_stream.ReadInt();
            this.m_allianceUnitCharacterData = (LogicCombatItemData) ByteStreamHelper.ReadDataReference(
                this.m_stream, combatItemType == 0 || combatItemType == 3 ? LogicDataType.CHARACTER : LogicDataType.SPELL);

            this.m_streamId = this.m_stream.ReadLong();
            this.m_quickDonate = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_allianceUnitCharacterData.GetCombatItemType());
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_allianceUnitCharacterData);

            this.m_stream.WriteLong(this.m_streamId);
            this.m_stream.WriteBoolean(this.m_quickDonate);
        }

        public override short GetMessageType()
        {
            return DonateAllianceUnitMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceUnitCharacterData = null;
            this.m_streamId = null;
            this.m_quickDonate = false;
        }

        public LogicCombatItemData GetAllianceUnitCharacterData()
        {
            return this.m_allianceUnitCharacterData;
        }

        public void SetAllianceUnitCharacterData(LogicCombatItemData value)
        {
            this.m_allianceUnitCharacterData = value;
        }

        public LogicLong GetStreamId()
        {
            return this.m_streamId;
        }

        public void SetStreamId(LogicLong value)
        {
            this.m_streamId = value;
        }

        public bool GetQuickDonate()
        {
            return this.m_quickDonate;
        }

        public void SetQuickDonate(bool value)
        {
            this.m_quickDonate = value;
        }
    }
}