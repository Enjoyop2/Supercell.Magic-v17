namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceWarEntry
    {
        private AllianceWarHeaderEntry m_allianceWarHeaderEntry;
        private LogicArrayList<AllianceWarMemberEntry> m_allianceWarMemberList;
        private bool m_allianceExpAvailable;
        private bool m_value1;
        private int m_allianceAttackWinExpMultiplier;
        private int m_allianceExpBonusStarsSmall;
        private int m_allianceExpBonusStarsLarge;
        private int m_allianceExpBonusWarWin;
        private int m_allianceExpBonusPercentSmall;
        private int m_allianceExpBonusPercentLarge;
        private int m_value28;
        private int m_value32;
        private int m_value36;
        private int m_value40;
        private int m_value44;
        private int m_value48;

        public void Decode(ByteStream stream)
        {
            this.m_allianceWarHeaderEntry = new AllianceWarHeaderEntry();
            this.m_allianceWarHeaderEntry.Decode(stream);

            int count = stream.ReadVInt();

            if (count >= 1000)
            {
                Debugger.Error("Too many alliance war member entries in AllianceWarEntry");
            }

            this.m_allianceWarMemberList = null;

            if (count > -1)
            {
                this.m_allianceWarMemberList = new LogicArrayList<AllianceWarMemberEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AllianceWarMemberEntry allianceWarMemberEntry = new AllianceWarMemberEntry();
                    allianceWarMemberEntry.Decode(stream);
                    this.m_allianceWarMemberList.Add(allianceWarMemberEntry);
                }
            }

            this.m_allianceExpAvailable = stream.ReadBoolean();
            this.m_value1 = stream.ReadBoolean();
            this.m_allianceAttackWinExpMultiplier = stream.ReadVInt();
            this.m_allianceExpBonusStarsSmall = stream.ReadVInt();
            this.m_allianceExpBonusStarsLarge = stream.ReadVInt();
            this.m_allianceExpBonusWarWin = stream.ReadVInt();
            this.m_allianceExpBonusPercentSmall = stream.ReadVInt();
            this.m_allianceExpBonusPercentLarge = stream.ReadVInt();
            this.m_value28 = stream.ReadVInt();
            this.m_value32 = stream.ReadVInt();
            this.m_value36 = stream.ReadVInt();
            this.m_value40 = stream.ReadVInt();
            this.m_value44 = stream.ReadVInt();
            this.m_value48 = stream.ReadVInt();
        }

        public void Encode(ByteStream stream)
        {
            this.m_allianceWarHeaderEntry.Encode(stream);

            if (this.m_allianceWarMemberList != null)
            {
                stream.WriteVInt(this.m_allianceWarMemberList.Size());

                for (int i = 0; i < this.m_allianceWarMemberList.Size(); i++)
                {
                    this.m_allianceWarMemberList[i].Encode(stream);
                }
            }
            else
            {
                stream.WriteVInt(-1);
            }

            stream.WriteBoolean(this.m_allianceExpAvailable);
            stream.WriteBoolean(this.m_value1);
            stream.WriteVInt(this.m_allianceAttackWinExpMultiplier);
            stream.WriteVInt(this.m_allianceExpBonusStarsSmall);
            stream.WriteVInt(this.m_allianceExpBonusStarsLarge);
            stream.WriteVInt(this.m_allianceExpBonusWarWin);
            stream.WriteVInt(this.m_allianceExpBonusPercentSmall);
            stream.WriteVInt(this.m_allianceExpBonusPercentLarge);
            stream.WriteVInt(this.m_value28);
            stream.WriteVInt(this.m_value32);
            stream.WriteVInt(this.m_value36);
            stream.WriteVInt(this.m_value40);
            stream.WriteVInt(this.m_value44);
            stream.WriteVInt(this.m_value48);
        }

        public void Destruct()
        {
            this.m_allianceWarHeaderEntry = null;
            this.m_allianceWarMemberList = null;
            this.m_allianceExpAvailable = false;
            this.m_value1 = false;
            this.m_allianceAttackWinExpMultiplier = 0;
            this.m_allianceExpBonusStarsSmall = 0;
            this.m_allianceExpBonusStarsLarge = 0;
            this.m_allianceExpBonusWarWin = 0;
            this.m_allianceExpBonusPercentSmall = 0;
            this.m_allianceExpBonusPercentLarge = 0;
            this.m_value28 = 0;
            this.m_value32 = 0;
            this.m_value36 = 0;
            this.m_value40 = 0;
            this.m_value44 = 0;
            this.m_value48 = 0;
        }

        public AllianceWarHeaderEntry GetAllianceWarHeaderEntry()
        {
            return this.m_allianceWarHeaderEntry;
        }

        public void SetAllianceWarHeaderEntry(AllianceWarHeaderEntry value)
        {
            this.m_allianceWarHeaderEntry = value;
        }

        public LogicArrayList<AllianceWarMemberEntry> GetAllianceWarMemberList()
        {
            return this.m_allianceWarMemberList;
        }

        public void SetAllianceWarMemberList(LogicArrayList<AllianceWarMemberEntry> value)
        {
            this.m_allianceWarMemberList = value;
        }

        public bool GetAllianceExpAvailable()
        {
            return this.m_allianceExpAvailable;
        }

        public void SetAllianceExpAvailable(bool value)
        {
            this.m_allianceExpAvailable = value;
        }

        public void SetValue1(bool value) => this.m_value1 = value;

        public int GetAllianceAttackWinExpMultiplier()
        {
            return this.m_allianceAttackWinExpMultiplier;
        }

        public void SetAllianceAttackWinExpMultiplier(int value)
        {
            this.m_allianceAttackWinExpMultiplier = value;
        }

        public int GetAllianceExpBonusStarsSmall()
        {
            return this.m_allianceExpBonusStarsSmall;
        }

        public void SetAllianceExpBonusStarsSmall(int value)
        {
            this.m_allianceExpBonusStarsSmall = value;
        }

        public int GetAllianceExpBonusStarsLarge()
        {
            return this.m_allianceExpBonusStarsLarge;
        }

        public void SetAllianceExpBonusStarsLarge(int value)
        {
            this.m_allianceExpBonusStarsLarge = value;
        }

        public int GetAllianceExpBonusWarWin()
        {
            return this.m_allianceExpBonusWarWin;
        }

        public void SetAllianceExpBonusWarWin(int value)
        {
            this.m_allianceExpBonusWarWin = value;
        }

        public int GetAllianceExpBonusPercentSmall()
        {
            return this.m_allianceExpBonusPercentSmall;
        }

        public void SetAllianceExpBonusPercentSmall(int value)
        {
            this.m_allianceExpBonusPercentSmall = value;
        }

        public int GetAllianceExpBonusPercentLarge()
        {
            return this.m_allianceExpBonusPercentLarge;
        }

        public void SetAllianceExpBonusPercentLarge(int value)
        {
            this.m_allianceExpBonusPercentLarge = value;
        }

        public void SetValue28(int value) => this.m_value28 = value;

        public void SetValue32(int value) => this.m_value32 = value;

        public void SetValue36(int value) => this.m_value36 = value;

        public void SetValue40(int value) => this.m_value40 = value;

        public void SetValue44(int value) => this.m_value44 = value;

        public void SetValue48(int value) => this.m_value48 = value;

        public LogicLong GetAllianceId()
        {
            return this.m_allianceWarHeaderEntry.GetAllianceId();
        }

        public string GetAllianceName()
        {
            return this.m_allianceWarHeaderEntry.GetAllianceName();
        }

        public int GetAllianceBadgeData()
        {
            return this.m_allianceWarHeaderEntry.GetAllianceBadgeInfo();
        }

        public int GetAllianceExpLevel()
        {
            return this.m_allianceWarHeaderEntry.GetAllianceExpLevel();
        }

        public int GetSelectedMemberCount()
        {
            return AllianceWarMemberEntry.GetSelectedMemberCount(this.m_allianceWarMemberList);
        }
    }
}