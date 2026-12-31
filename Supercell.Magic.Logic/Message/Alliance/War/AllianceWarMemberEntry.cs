namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Message.Alliance.Stream;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceWarMemberEntry
    {
        private LogicLong m_allianceId;
        private LogicLong m_avatarId;
        private LogicLong m_homeId;
        private string m_name;
        private int m_stars;
        private int m_destructionPercentage;
        private int m_duration;
        private int m_numberOfAttacks;
        private int m_numberOfDefences;
        private int m_awardedGold;
        private int m_awardedElixir;
        private int m_awardedDarkElixir;
        private int m_awardedCommonOre;
        private int m_awardedRareOre;
        private int m_awardedEpicOre;
        private int m_lootGold;
        private int m_lootElixir;
        private int m_lootDarkElixir;
        private int m_prizeCommonOre;
        private int m_prizeRareOre;
        private int m_prizeEpicOre;
        private int m_clanExpReward;
        private int m_attackStrength;
        private int m_defenseStrength;
        private int m_state;
        private int m_townHallLevel;
        private int m_mapPosition;
        private bool m_underAttack;
        private string m_attackerName;
        private int m_attackerMapPosition;
        private int m_underAttackStars;
        private int m_liveDestructionPercentage;
        private int m_underAttackDurationSeconds;
        private LogicLong m_warId;
        private LogicLong m_snapshotId;
        private LogicLong m_bestAttackWarStreamId;
        private int m_value204;
        private int m_castleLevel;
        private int m_castleTotalCapacity;
        private string m_donationMessage;
        private int m_castleUsedCapacity;
        private LogicArrayList<DonationContainer> m_donations;
        private LogicArrayList<LogicLong> m_calledForAvatars;
        private LogicLong m_lastNotesEditorAvatar;
        private string m_notes;
        private bool m_selectedForWar;

        public AllianceWarMemberEntry()
        {
            this.m_name = string.Empty;
            this.m_state = -1;
            this.m_townHallLevel = -1;
            this.m_attackerName = string.Empty;
            this.m_attackerMapPosition = -1;
            this.m_underAttackDurationSeconds = -1;
            this.m_donationMessage = string.Empty;
            this.m_donations = new LogicArrayList<DonationContainer>();
            this.m_calledForAvatars = new LogicArrayList<LogicLong>();
            this.m_notes = string.Empty;
            this.m_selectedForWar = true;
        }

        public void Decode(ByteStream stream)
        {
            this.m_allianceId = stream.ReadLong();
            this.m_avatarId = stream.ReadLong();
            this.m_homeId = stream.ReadLong();
            this.m_name = stream.ReadStringReference(900000);
            this.m_stars = stream.ReadVInt();
            this.m_destructionPercentage = stream.ReadVInt();
            this.m_duration = stream.ReadVInt();
            this.m_numberOfAttacks = stream.ReadVInt();
            this.m_numberOfDefences = stream.ReadVInt();
            this.m_awardedGold = stream.ReadVInt();
            this.m_awardedElixir = stream.ReadVInt();
            this.m_awardedDarkElixir = stream.ReadVInt();
            this.m_awardedCommonOre = stream.ReadVInt();
            this.m_awardedRareOre = stream.ReadVInt();
            this.m_awardedEpicOre = stream.ReadVInt();
            this.m_lootGold = stream.ReadVInt();
            this.m_lootElixir = stream.ReadVInt();
            this.m_lootDarkElixir = stream.ReadVInt();
            this.m_prizeCommonOre = stream.ReadVInt();
            this.m_prizeRareOre = stream.ReadVInt();
            this.m_prizeEpicOre = stream.ReadVInt();
            this.m_clanExpReward = stream.ReadVInt();
            this.m_attackStrength = stream.ReadVInt();
            this.m_defenseStrength = stream.ReadVInt();
            this.m_state = stream.ReadVInt();
            this.m_townHallLevel = stream.ReadVInt();
            this.m_mapPosition = stream.ReadVInt();
            this.m_underAttack = stream.ReadBoolean();

            if (this.m_underAttack)
            {
                this.m_attackerName = stream.ReadStringReference(900000);
                this.m_attackerMapPosition = stream.ReadVInt();
                this.m_underAttackStars = stream.ReadVInt();
                this.m_liveDestructionPercentage = stream.ReadVInt();
                this.m_underAttackDurationSeconds = stream.ReadVInt();
            }
            else
            {
                this.m_attackerName = string.Empty;
                this.m_underAttackStars = 0;
                this.m_liveDestructionPercentage = 0;
            }

            this.m_warId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_snapshotId = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_bestAttackWarStreamId = stream.ReadBoolean() ? stream.ReadLong() : null;

            this.m_value204 = stream.ReadVInt();
            this.m_castleLevel = stream.ReadVInt();
            this.m_castleTotalCapacity = stream.ReadVInt();
            this.m_donationMessage = stream.ReadStringReference(900000);
            this.m_castleUsedCapacity = stream.ReadVInt();

            this.m_donations.Clear();

            int donationCount = stream.ReadVInt();

            if (donationCount >= 10000)
            {
                Debugger.Error("Too large amount of donations in AllianceWarMemberEntry");
            }

            if (donationCount > 0)
            {
                for (int i = 0; i < donationCount; i++)
                {
                    DonationContainer donationContainer = new DonationContainer();
                    donationContainer.Decode(stream);
                    this.m_donations.Add(donationContainer);
                }

                this.m_castleUsedCapacity = LogicDonationHelper.GetTotalDonationCapacity(this.m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
            }

            int calledForAvatarCount = stream.ReadVInt();

            if (calledForAvatarCount >= 1000)
            {
                Debugger.Error("Too large amount of call for ids AllianceWarMemberEntry");
            }

            this.m_calledForAvatars.Clear();

            for (int i = 0; i < calledForAvatarCount; i++)
            {
                this.m_calledForAvatars.Add(stream.ReadLong());
            }

            this.m_lastNotesEditorAvatar = null;
            if (stream.ReadBoolean())
            {
                this.m_lastNotesEditorAvatar = stream.ReadLong();
                this.m_notes = stream.ReadStringReference(900000);
            }

            this.m_selectedForWar = stream.ReadBoolean();
        }

        public void Encode(ByteStream stream)
        {
            stream.WriteLong(this.m_allianceId);
            stream.WriteLong(this.m_avatarId);
            stream.WriteLong(this.m_homeId);
            stream.WriteStringReference(this.m_name);
            stream.WriteVInt(this.m_stars);
            stream.WriteVInt(this.m_destructionPercentage);
            stream.WriteVInt(this.m_duration);
            stream.WriteVInt(this.m_numberOfAttacks);
            stream.WriteVInt(this.m_numberOfDefences);
            stream.WriteVInt(this.m_awardedGold);
            stream.WriteVInt(this.m_awardedElixir);
            stream.WriteVInt(this.m_awardedDarkElixir);
            stream.WriteVInt(this.m_awardedCommonOre);
            stream.WriteVInt(this.m_awardedRareOre);
            stream.WriteVInt(this.m_awardedEpicOre);
            stream.WriteVInt(this.m_lootGold);
            stream.WriteVInt(this.m_lootElixir);
            stream.WriteVInt(this.m_lootDarkElixir);
            stream.WriteVInt(this.m_prizeCommonOre);
            stream.WriteVInt(this.m_prizeRareOre);
            stream.WriteVInt(this.m_prizeEpicOre);
            stream.WriteVInt(this.m_clanExpReward);
            stream.WriteVInt(this.m_attackStrength);
            stream.WriteVInt(this.m_defenseStrength);
            stream.WriteVInt(this.m_state);
            stream.WriteVInt(this.m_townHallLevel);
            stream.WriteVInt(this.m_mapPosition);
            stream.WriteBoolean(this.m_underAttack);

            if (this.m_underAttack)
            {
                stream.WriteStringReference(this.m_attackerName);
                stream.WriteVInt(this.m_attackerMapPosition);
                stream.WriteVInt(this.m_underAttackStars);
                stream.WriteVInt(this.m_liveDestructionPercentage);
                stream.WriteVInt(this.m_underAttackDurationSeconds);
            }

            if (this.m_warId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_warId);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            if (this.m_snapshotId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_snapshotId);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            if (this.m_bestAttackWarStreamId != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_bestAttackWarStreamId);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            stream.WriteVInt(this.m_value204);
            stream.WriteVInt(this.m_castleLevel);
            stream.WriteVInt(this.m_castleTotalCapacity);
            stream.WriteStringReference(this.m_donationMessage);
            stream.WriteVInt(this.m_castleUsedCapacity);

            stream.WriteVInt(this.m_donations.Size());

            for (int i = 0; i < this.m_donations.Size(); i++)
            {
                this.m_donations[i].Encode(stream);
            }

            stream.WriteVInt(this.m_calledForAvatars.Size());

            for (int i = 0; i < this.m_calledForAvatars.Size(); i++)
            {
                stream.WriteLong(this.m_calledForAvatars[i]);
            }

            if (this.m_lastNotesEditorAvatar != null)
            {
                stream.WriteBoolean(true);
                stream.WriteLong(this.m_lastNotesEditorAvatar);
                stream.WriteStringReference(this.m_notes);
            }
            else
            {
                stream.WriteBoolean(false);
            }

            stream.WriteBoolean(this.m_selectedForWar);
        }

        public void Destruct()
        {
            this.m_allianceId = null;
            this.m_avatarId = null;
            this.m_homeId = null;
            this.m_name = string.Empty;
            this.m_stars = 0;
            this.m_destructionPercentage = 0;
            this.m_duration = 0;
            this.m_numberOfAttacks = 0;
            this.m_numberOfDefences = 0;
            this.m_awardedGold = 0;
            this.m_awardedElixir = 0;
            this.m_awardedDarkElixir = 0;
            this.m_awardedCommonOre = 0;
            this.m_awardedRareOre = 0;
            this.m_awardedEpicOre = 0;
            this.m_lootGold = 0;
            this.m_lootElixir = 0;
            this.m_lootDarkElixir = 0;
            this.m_prizeCommonOre = 0;
            this.m_prizeRareOre = 0;
            this.m_prizeEpicOre = 0;
            this.m_clanExpReward = 0;
            this.m_attackStrength = 0;
            this.m_defenseStrength = 0;
            this.m_state = -1;
            this.m_townHallLevel = -1;
            this.m_mapPosition = 0;
            this.m_underAttack = false;
            this.m_attackerName = string.Empty;
            this.m_attackerMapPosition = -1;
            this.m_underAttackStars = 0;
            this.m_liveDestructionPercentage = 0;
            this.m_underAttackDurationSeconds = -1;
            this.m_warId = null;
            this.m_snapshotId = null;
            this.m_bestAttackWarStreamId = null;
            this.m_value204 = 0;
            this.m_castleLevel = 0;
            this.m_castleTotalCapacity = 0;
            this.m_donationMessage = string.Empty;
            this.m_castleUsedCapacity = 0;
            this.m_donations = new LogicArrayList<DonationContainer>();
            this.m_calledForAvatars = new LogicArrayList<LogicLong>();
            this.m_lastNotesEditorAvatar = null;
            this.m_notes = string.Empty;
            this.m_selectedForWar = true;
        }

        public LogicLong GetAllianceId()
        {
            return this.m_allianceId;
        }

        public void SetAllianceId(LogicLong value)
        {
            this.m_allianceId = value;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public void SetAvatarId(LogicLong value)
        {
            this.m_avatarId = value;
        }

        public LogicLong GetHomeId()
        {
            return this.m_homeId;
        }

        public void SetHomeId(LogicLong value)
        {
            this.m_homeId = value;
        }

        public string GetName()
        {
            return this.m_name;
        }

        public void SetName(string value)
        {
            this.m_name = value;
        }

        public int GetStars()
        {
            return this.m_stars;
        }

        public void SetStars(int value)
        {
            this.m_stars = value;
        }

        public int GetDestructionPercentage()
        {
            return this.m_destructionPercentage;
        }

        public void SetDestructionPercentage(int value)
        {
            this.m_destructionPercentage = value;
        }

        public int GetDuration()
        {
            return this.m_duration;
        }

        public void SetDuration(int value)
        {
            this.m_duration = value;
        }

        public int GetNumberOfAttacks()
        {
            return this.m_numberOfAttacks;
        }

        public void SetNumberOfAttacks(int value)
        {
            this.m_numberOfAttacks = value;
        }

        public int GetNumberOfDefences()
        {
            return this.m_numberOfDefences;
        }

        public void SetNumberOfDefences(int value)
        {
            this.m_numberOfDefences = value;
        }

        public int GetAwardedGold()
        {
            return this.m_awardedGold;
        }

        public void SetAwardedGold(int value)
        {
            this.m_awardedGold = value;
        }

        public int GetAwardedElixir()
        {
            return this.m_awardedElixir;
        }

        public void SetAwardedElixir(int value)
        {
            this.m_awardedElixir = value;
        }

        public int GetAwardedDarkElixir()
        {
            return this.m_awardedDarkElixir;
        }

        public void SetAwardedDarkElixir(int value)
        {
            this.m_awardedDarkElixir = value;
        }

        public void SetAwardedCommonOre(int value) => this.m_awardedCommonOre = value;

        public void SetAwardedRareOre(int value) => this.m_awardedRareOre = value;

        public void SetAwardedEpicOre(int value) => this.m_awardedEpicOre = value;

        public int GetLootGold()
        {
            return this.m_lootGold;
        }

        public void SetLootGold(int value)
        {
            this.m_lootGold = value;
        }

        public int GetLootElixir()
        {
            return this.m_lootElixir;
        }

        public void SetLootElixir(int value)
        {
            this.m_lootElixir = value;
        }

        public int GetLootDarkElixir()
        {
            return this.m_lootDarkElixir;
        }

        public void SetLootDarkElixir(int value)
        {
            this.m_lootDarkElixir = value;
        }

        public void SetPrizeCommonOre(int value) => this.m_prizeCommonOre = value;

        public void SetPrizeRareOre(int value) => this.m_prizeRareOre = value;

        public void SetPrizeEpicOre(int value) => this.m_prizeEpicOre = value;

        public int GetClanExpReward()
        {
            return this.m_clanExpReward;
        }

        public void SetClanExpReward(int value)
        {
            this.m_clanExpReward = value;
        }

        public int GetAttackStrength()
        {
            return this.m_attackStrength;
        }

        public void SetAttackStrength(int value)
        {
            this.m_attackStrength = value;
        }

        public int GetDefenseStrength()
        {
            return this.m_defenseStrength;
        }

        public void SetDefenseStrength(int value)
        {
            this.m_defenseStrength = value;
        }

        public int GetState()
        {
            return this.m_state;
        }

        public void SetState(int value)
        {
            this.m_state = value;
        }

        public int GetTownHallLevel()
        {
            return this.m_townHallLevel;
        }

        public void SetTownHallLevel(int value)
        {
            this.m_townHallLevel = value;
        }

        public int GetMapPosition()
        {
            return this.m_mapPosition;
        }

        public void SetMapPosition(int value)
        {
            this.m_mapPosition = value;
        }

        public bool IsUnderAttack()
        {
            return this.m_underAttack;
        }

        public void SetUnderAttack(bool value)
        {
            this.m_underAttack = value;
        }

        public string GetAttackerName()
        {
            return this.m_attackerName;
        }

        public void SetAttackerName(string value)
        {
            this.m_attackerName = value;
        }

        public int GetAttackerMapPosition()
        {
            return this.m_attackerMapPosition;
        }

        public void SetAttackerMapPosition(int value)
        {
            this.m_attackerMapPosition = value;
        }

        public int GetUnderAttackStars()
        {
            return this.m_underAttackStars;
        }

        public void SetUnderAttackStars(int value)
        {
            this.m_underAttackStars = value;
        }

        public void SetLiveDestructionPercentage(int value) => this.m_liveDestructionPercentage = value;

        public int GetUnderAttackDurationSeconds()
        {
            return this.m_underAttackDurationSeconds;
        }

        public void SetUnderAttackDurationSeconds(int value)
        {
            this.m_underAttackDurationSeconds = value;
        }

        public LogicLong GetWarId()
        {
            return this.m_warId;
        }

        public void SetWarId(LogicLong value)
        {
            this.m_warId = value;
        }

        public LogicLong GetSnapshotId()
        {
            return this.m_snapshotId;
        }

        public void SetSnapshotId(LogicLong value)
        {
            this.m_snapshotId = value;
        }

        public LogicLong GetBestAttackWarStreamId()
        {
            return this.m_bestAttackWarStreamId;
        }

        public void SetBestAttackWarStreamId(LogicLong value)
        {
            this.m_bestAttackWarStreamId = value;
        }

        public void SetValue204(int value) => this.m_value204 = value;

        public int GetCastleLevel()
        {
            return this.m_castleLevel;
        }

        public void SetCastleLevel(int value)
        {
            this.m_castleLevel = value;
        }

        public int GetCastleTotalCapacity()
        {
            return this.m_castleTotalCapacity;
        }

        public void SetCastleTotalCapacity(int value)
        {
            this.m_castleTotalCapacity = value;
        }

        public string GetDonationMessage()
        {
            return this.m_donationMessage;
        }

        public void SetDonationMessage(string value)
        {
            this.m_donationMessage = value;
        }

        public int GetCastleUsedCapacity()
        {
            return this.m_castleUsedCapacity;
        }

        public void SetCastleUsedCapacity(int value) => this.m_castleUsedCapacity = value;

        public LogicLong GetLastNotesEditorAvatar()
        {
            return this.m_lastNotesEditorAvatar;
        }

        public void SetLastNotesEditorAvatar(LogicLong value)
        {
            this.m_lastNotesEditorAvatar = value;
        }

        public string GetNotes()
        {
            return this.m_notes;
        }

        public void SetNotes(string value)
        {
            this.m_notes = value;
        }

        public bool IsSelectedForWar()
        {
            return this.m_selectedForWar;
        }

        public void SetSelectedForWar(bool value)
        {
            this.m_selectedForWar = value;
        }

        public AllianceWarMemberEntry Clone()
        {
            ByteStream stream = new ByteStream(0);
            this.Encode(stream);
            stream.ResetOffset();

            AllianceWarMemberEntry clone = new AllianceWarMemberEntry();
            clone.Decode(stream);

            return clone;
        }

        public int GetCalledForAvatarCount()
        {
            return this.m_calledForAvatars.Size();
        }

        public LogicLong GetCalledForAvatar(int idx)
        {
            return this.m_calledForAvatars[idx];
        }

        public void AddCalledForAvatar(LogicLong avatarId)
        {
            this.m_calledForAvatars.Add(avatarId);
        }

        public static int GetSelectedMemberCount(LogicArrayList<AllianceWarMemberEntry> memberList)
        {
            int count = 0;

            if (memberList != null)
            {
                for (int i = 0; i < memberList.Size(); i++)
                {
                    if (memberList[i].IsSelectedForWar())
                    {
                        count += 1;
                    }
                }
            }

            return count;
        }

        public void AddDonation(LogicLong avatarId, LogicCharacterData data, int upgLevel)
        {
            this.m_castleUsedCapacity += LogicDonationHelper.AddDonation(this.m_donations, avatarId, data, upgLevel);
        }

        public void RemoveDonation(LogicLong avatarId, LogicCharacterData data)
        {
            this.m_castleUsedCapacity -= LogicDonationHelper.RemoveDonation(this.m_donations, avatarId, data);
        }

        public void SetUnitLevel(LogicLong avatarId, LogicCharacterData data, int upgLevel)
        {
            LogicDonationHelper.SetUnitLevel(this.m_donations, avatarId, data, upgLevel);
        }

        public bool CanAddDonation(LogicLong avatarId, LogicCharacterData data, int allianceLevel)
        {
            return this.GetDonationStatus(avatarId, data, allianceLevel) == 0;
        }

        public int GetDonationStatus(LogicLong avatarId, LogicCharacterData data, int allianceLevel)
        {
            if (data.DisallowDonation(0, this.m_castleLevel))
            {
                return 5;
            }

            if (this.m_avatarId == null)
            {
                return 6;
            }

            if (LogicLong.Equals(avatarId, this.m_avatarId))
            {
                return 1;
            }

            if (data.GetProductionQueueType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
            {
                return 2;
            }

            if (!LogicDonationHelper.CanAddDonation(this.m_donations, avatarId, data, allianceLevel))
            {
                return 3;
            }

            int freeCapacity = this.m_castleTotalCapacity - LogicDonationHelper.GetTotalDonationCapacity(this.m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);

            return data.GetHousingSpace() > freeCapacity ? 2 : 0;
        }

        public bool CanDonateAnything(LogicLong avatarId, int allianceLevel)
        {
            return !LogicLong.Equals(avatarId, this.m_avatarId) && !this.IsCastleFull() &&
                   LogicDonationHelper.CanDonateAnything(this.m_donations, avatarId, allianceLevel, false, false);
        }

        public bool IsCastleFull()
        {
            return LogicDonationHelper.GetTotalDonationCapacity(this.m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) >= this.m_castleTotalCapacity;
        }

        public bool DiscardDonation(LogicCharacterData data, int upgLevel)
        {
            bool discarded = false;

            for (int i = 0; i < this.m_donations.Size(); i++)
            {
                discarded |= this.m_donations[i].DiscardUnit(data, upgLevel);
            }

            this.m_castleUsedCapacity = LogicDonationHelper.GetTotalDonationCapacity(this.m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);

            return discarded;
        }

        public int GetTotalDonateCount(LogicLong avatarId)
        {
            return LogicDonationHelper.GetTotalDonateCount(this.m_donations, avatarId, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
        }

        public int GetDonateCount(LogicLong avatarId, LogicCharacterData data)
        {
            return LogicDonationHelper.GetDonateCount(this.m_donations, avatarId, data);
        }

        public bool AreTroopsDeployed()
        {
            return this.m_underAttackDurationSeconds >= 0;
        }
    }
}