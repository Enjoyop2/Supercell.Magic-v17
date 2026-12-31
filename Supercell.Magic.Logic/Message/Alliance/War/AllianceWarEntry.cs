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
        private bool m_editingLocked;
        private int m_allianceAttackWinExpMultiplier;
        private int m_allianceExpBonusStarsSmall;
        private int m_allianceExpBonusStarsLarge;
        private int m_allianceExpBonusWarWin;
        private int m_allianceExpBonusPercentSmall;
        private int m_allianceExpBonusPercentLarge;
        private int m_winLootMultiplier;
        private int m_drawLootMultiplier;
        private int m_loseLootMultiplier;
        private int m_winOreMultiplier;
        private int m_drawOreMultiplier;
        private int m_loseOreMultiplier;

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
            this.m_editingLocked = stream.ReadBoolean();
            this.m_allianceAttackWinExpMultiplier = stream.ReadVInt();
            this.m_allianceExpBonusStarsSmall = stream.ReadVInt();
            this.m_allianceExpBonusStarsLarge = stream.ReadVInt();
            this.m_allianceExpBonusWarWin = stream.ReadVInt();
            this.m_allianceExpBonusPercentSmall = stream.ReadVInt();
            this.m_allianceExpBonusPercentLarge = stream.ReadVInt();
            this.m_winLootMultiplier = stream.ReadVInt();
            this.m_drawLootMultiplier = stream.ReadVInt();
            this.m_loseLootMultiplier = stream.ReadVInt();
            this.m_winOreMultiplier = stream.ReadVInt();
            this.m_drawOreMultiplier = stream.ReadVInt();
            this.m_loseOreMultiplier = stream.ReadVInt();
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
            stream.WriteBoolean(this.m_editingLocked);
            stream.WriteVInt(this.m_allianceAttackWinExpMultiplier);
            stream.WriteVInt(this.m_allianceExpBonusStarsSmall);
            stream.WriteVInt(this.m_allianceExpBonusStarsLarge);
            stream.WriteVInt(this.m_allianceExpBonusWarWin);
            stream.WriteVInt(this.m_allianceExpBonusPercentSmall);
            stream.WriteVInt(this.m_allianceExpBonusPercentLarge);
            stream.WriteVInt(this.m_winLootMultiplier);
            stream.WriteVInt(this.m_drawLootMultiplier);
            stream.WriteVInt(this.m_loseLootMultiplier);
            stream.WriteVInt(this.m_winOreMultiplier);
            stream.WriteVInt(this.m_drawOreMultiplier);
            stream.WriteVInt(this.m_loseOreMultiplier);
        }

        public void Destruct()
        {
            this.m_allianceWarHeaderEntry = null;
            this.m_allianceWarMemberList = null;
            this.m_allianceExpAvailable = false;
            this.m_editingLocked = false;
            this.m_allianceAttackWinExpMultiplier = 0;
            this.m_allianceExpBonusStarsSmall = 0;
            this.m_allianceExpBonusStarsLarge = 0;
            this.m_allianceExpBonusWarWin = 0;
            this.m_allianceExpBonusPercentSmall = 0;
            this.m_allianceExpBonusPercentLarge = 0;
            this.m_winLootMultiplier = 0;
            this.m_drawLootMultiplier = 0;
            this.m_loseLootMultiplier = 0;
            this.m_winOreMultiplier = 0;
            this.m_drawOreMultiplier = 0;
            this.m_loseOreMultiplier = 0;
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

        public void SetEditingLocked(bool value) => this.m_editingLocked = value;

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

        public void SetWinLootMultiplier(int value) => this.m_winLootMultiplier = value;

        public void SetDrawLootMultiplier(int value) => this.m_drawLootMultiplier = value;

        public void SetLoseLootMultiplier(int value) => this.m_loseLootMultiplier = value;

        public void SetWinOreMultiplier(int value) => this.m_winOreMultiplier = value;

        public void SetDrawOreMultiplier(int value) => this.m_drawOreMultiplier = value;

        public void SetLoseOreMultiplier(int value) => this.m_loseOreMultiplier = value;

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