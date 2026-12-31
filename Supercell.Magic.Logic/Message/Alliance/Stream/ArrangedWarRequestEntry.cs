namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class ArrangedWarRequestEntry : StreamEntry
    {
        private LogicLong m_allianceId;
        private int m_allianceBadgeData;
        private int m_allianceExpLevel;
        private int m_state;
        private int m_cwSize;
        private int m_warDuration;
        private int m_prepDuration;
        private int m_numberOfAttacks;
        private string m_allianceName;
        private string m_message;
        private string m_responderName;
        private LogicData m_battleModifier;

        public ArrangedWarRequestEntry()
        {
            this.m_state = 1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_allianceId = stream.ReadLong();
            this.m_allianceBadgeData = stream.ReadVInt();
            this.m_allianceExpLevel = stream.ReadVInt();
            this.m_state = stream.ReadVInt();
            this.m_cwSize = stream.ReadVInt();
            this.m_warDuration = stream.ReadVInt();
            this.m_prepDuration = stream.ReadVInt();
            this.m_numberOfAttacks = stream.ReadVInt();
            this.m_allianceName = stream.ReadString(900000);
            this.m_message = stream.ReadString(900000);
            this.m_responderName = stream.ReadString(900000);

            if (!stream.IsAtEnd())
            {
                this.m_battleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteLong(this.m_allianceId);
            encoder.WriteVInt(this.m_allianceBadgeData);
            encoder.WriteVInt(this.m_allianceExpLevel);
            encoder.WriteVInt(this.m_state);
            encoder.WriteVInt(this.m_cwSize);
            encoder.WriteVInt(this.m_warDuration);
            encoder.WriteVInt(this.m_prepDuration);
            encoder.WriteVInt(this.m_numberOfAttacks);
            encoder.WriteString(this.m_allianceName);
            encoder.WriteString(this.m_message);
            encoder.WriteString(this.m_responderName);
            ByteStreamHelper.WriteDataReference(encoder, this.m_battleModifier);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceId = null;
            this.m_allianceBadgeData = 0;
            this.m_allianceExpLevel = 0;
            this.m_state = 1;
            this.m_cwSize = 0;
            this.m_warDuration = 0;
            this.m_prepDuration = 0;
            this.m_numberOfAttacks = 0;
            this.m_allianceName = null;
            this.m_message = null;
            this.m_responderName = null;
            this.m_battleModifier = null;
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value) => this.m_allianceId = value;

        public int GetAllianceBadgeData()
        {
            return this.m_allianceBadgeData;
        }

        public void SetAllianceBadgeData(int value) => this.m_allianceBadgeData = value;

        public int GetAllianceExpLevel()
        {
            return this.m_allianceExpLevel;
        }

        public void SetAllianceExpLevel(int value) => this.m_allianceExpLevel = value;

        public int GetState()
        {
            return this.m_state;
        }

        public void SetState(int value)
        {
            this.m_state = value;
        }

        public int GetCwSize()
        {
            return this.m_cwSize;
        }

        public void SetCwSize(int value) => this.m_cwSize = value;

        public int GetWarDuration()
        {
            return this.m_warDuration;
        }

        public void SetWarDuration(int value) => this.m_warDuration = value;

        public int GetPrepDuration()
        {
            return this.m_prepDuration;
        }

        public void SetPrepDuration(int value) => this.m_prepDuration = value;

        public string GetAllianceName()
        {
            return this.m_allianceName;
        }

        public void SetAllianceName(string value) => this.m_allianceName = value;

        public void SetMessage(string value) => this.m_message = value;

        public string GetResponderName()
        {
            return this.m_responderName;
        }

        public void SetResponderName(string value)
        {
            this.m_responderName = value;
        }

        public int GetNumberOfAttacks()
        {
            return this.m_numberOfAttacks != 0 ? this.m_numberOfAttacks : LogicDataTables.GetGlobals().GetAllianceWarNumAttacks();
        }

        public void SetNumberOfAttacks(int value) => this.m_numberOfAttacks = value;

        public void SetBattleModifier(LogicData value) => this.m_battleModifier = value;

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.ARRANGED_WAR_REQUEST;
        }
    }
}
