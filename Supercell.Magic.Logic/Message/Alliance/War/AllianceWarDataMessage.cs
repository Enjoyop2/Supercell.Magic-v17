namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Alliance.War.Event;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public class AllianceWarDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 29499;

        private AllianceWarHeaderData m_allianceWarHeaderData;
        private int m_stateChangeTime;
        private AllianceWarEntry m_ownAllianceWarEntry;
        private AllianceWarEntry m_opponentAllianceWarEntry;
        private int m_amountOfAttacks;
        private LogicArrayList<WarStreamEntry> m_warStreamEntries;
        private LogicData m_battleModifierData;

        public AllianceWarDataMessage() : this(0)
        {
            // AllianceWarDataMessage.
        }

        public AllianceWarDataMessage(short messageVersion) : base(messageVersion)
        {
            // AllianceWarDataMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_allianceWarHeaderData = new AllianceWarHeaderData();
            this.m_allianceWarHeaderData.Decode(this.m_stream);

            this.m_stateChangeTime = this.m_stream.ReadInt();

            this.m_ownAllianceWarEntry = new AllianceWarEntry();
            this.m_ownAllianceWarEntry.Decode(this.m_stream);

            if (this.m_stream.ReadBoolean())
            {
                this.m_opponentAllianceWarEntry = new AllianceWarEntry();
                this.m_opponentAllianceWarEntry.Decode(this.m_stream);
            }

            this.m_amountOfAttacks = this.m_stream.ReadVInt();

            int count = this.m_stream.ReadInt();

            this.m_warStreamEntries = null;

            if (count > -1)
            {
                this.m_warStreamEntries = new LogicArrayList<WarStreamEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    WarStreamEntry warStreamEntry = WarStreamEntryFactory.CreateWarStreamEntryByType(this.m_stream.ReadInt());
                    warStreamEntry.Decode(this.m_stream);
                    this.m_warStreamEntries.Add(warStreamEntry);
                }
            }

            this.m_battleModifierData = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BATTLE_MODIFIER);
        }

        public override void Encode()
        {
            base.Encode();

            this.m_allianceWarHeaderData.Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_stateChangeTime);
            this.m_ownAllianceWarEntry.Encode(this.m_stream);

            if (this.m_opponentAllianceWarEntry != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_opponentAllianceWarEntry.Encode(this.m_stream);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            this.m_stream.WriteVInt(this.m_amountOfAttacks);

            if (this.m_warStreamEntries != null)
            {
                this.m_stream.WriteInt(this.m_warStreamEntries.Size());

                for (int i = 0; i < this.m_warStreamEntries.Size(); i++)
                {
                    this.m_stream.WriteInt(this.m_warStreamEntries[i].GetWarStreamEntryType());
                    this.m_warStreamEntries[i].Encode(this.m_stream);
                }
            }
            else
            {
                this.m_stream.WriteInt(-1);
            }

            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_battleModifierData);
        }

        public override short GetMessageType()
        {
            return AllianceWarDataMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 11;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarHeaderData = null;
            this.m_stateChangeTime = 0;
            this.m_ownAllianceWarEntry = null;
            this.m_opponentAllianceWarEntry = null;
            this.m_amountOfAttacks = 0;
            this.m_warStreamEntries = null;
            this.m_battleModifierData = null;
        }

        public AllianceWarHeaderData RemoveAllianceWarHeaderData()
        {
            AllianceWarHeaderData tmp = this.m_allianceWarHeaderData;
            this.m_allianceWarHeaderData = null;
            return tmp;
        }

        public void SetAllianceWarHeaderData(AllianceWarHeaderData value)
        {
            this.m_allianceWarHeaderData = value;
        }

        public int GetStateChangeTime()
        {
            return this.m_stateChangeTime;
        }

        public void SetStateChangeTime(int value)
        {
            this.m_stateChangeTime = value;
        }

        public AllianceWarEntry RemoveOwnAllianceWarEntry()
        {
            AllianceWarEntry tmp = this.m_ownAllianceWarEntry;
            this.m_ownAllianceWarEntry = null;
            return tmp;
        }

        public void SetOwnAllianceWarEntry(AllianceWarEntry value)
        {
            this.m_ownAllianceWarEntry = value;
        }

        public AllianceWarEntry RemoveOpponentAllianceWarEntry()
        {
            AllianceWarEntry tmp = this.m_opponentAllianceWarEntry;
            this.m_opponentAllianceWarEntry = null;
            return tmp;
        }

        public void SetOpponentAllianceWarEntry(AllianceWarEntry value)
        {
            this.m_opponentAllianceWarEntry = value;
        }

        public int GetAmountOfAttacks()
        {
            return this.m_amountOfAttacks;
        }

        public void SetAmountOfAttacks(int value)
        {
            this.m_amountOfAttacks = value;
        }

        public LogicArrayList<WarStreamEntry> RemoveWarStreamEntries()
        {
            LogicArrayList<WarStreamEntry> tmp = this.m_warStreamEntries;
            this.m_warStreamEntries = null;
            return tmp;
        }

        public void SetWarStreamEntries(LogicArrayList<WarStreamEntry> value)
        {
            this.m_warStreamEntries = value;
        }

        public void SetBattleModifierData(LogicData value)
        {
            this.m_battleModifierData = value;
        }
    }
}