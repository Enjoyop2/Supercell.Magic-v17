using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Message.Alliance.Stream;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.War
{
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
		private int m_value144;
		private int m_value148;
		private int m_value152;
		private int m_lootGold;
		private int m_lootElixir;
		private int m_lootDarkElixir;
		private int m_value168;
		private int m_value172;
		private int m_value176;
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
		private int m_value216;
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
			m_name = string.Empty;
			m_state = -1;
			m_townHallLevel = -1;
			m_attackerName = string.Empty;
			m_attackerMapPosition = -1;
			m_underAttackDurationSeconds = -1;
			m_donationMessage = string.Empty;
			m_donations = new LogicArrayList<DonationContainer>();
			m_calledForAvatars = new LogicArrayList<LogicLong>();
			m_notes = string.Empty;
			m_selectedForWar = true;
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			m_avatarId = stream.ReadLong();
			m_homeId = stream.ReadLong();
			m_name = stream.ReadStringReference(900000);
			m_stars = stream.ReadVInt();
			m_destructionPercentage = stream.ReadVInt();
			m_duration = stream.ReadVInt();
			m_numberOfAttacks = stream.ReadVInt();
			m_numberOfDefences = stream.ReadVInt();
			m_awardedGold = stream.ReadVInt();
			m_awardedElixir = stream.ReadVInt();
			m_awardedDarkElixir = stream.ReadVInt();
			m_value144 = stream.ReadVInt();
			m_value148 = stream.ReadVInt();
			m_value152 = stream.ReadVInt();
			m_lootGold = stream.ReadVInt();
			m_lootElixir = stream.ReadVInt();
			m_lootDarkElixir = stream.ReadVInt();
			m_value168 = stream.ReadVInt();
			m_value172 = stream.ReadVInt();
			m_value176 = stream.ReadVInt();
			m_clanExpReward = stream.ReadVInt();
			m_attackStrength = stream.ReadVInt();
			m_defenseStrength = stream.ReadVInt();
			m_state = stream.ReadVInt();
			m_townHallLevel = stream.ReadVInt();
			m_mapPosition = stream.ReadVInt();
			m_underAttack = stream.ReadBoolean();

			if (m_underAttack)
			{
				m_attackerName = stream.ReadStringReference(900000);
				m_attackerMapPosition = stream.ReadVInt();
				m_underAttackStars = stream.ReadVInt();
				m_value216 = stream.ReadVInt();
				m_underAttackDurationSeconds = stream.ReadVInt();
			}
			else
			{
				m_attackerName = string.Empty;
				m_underAttackStars = 0;
				m_value216 = 0;
			}

			if (stream.ReadBoolean())
			{
				m_warId = stream.ReadLong();
			}

			if (stream.ReadBoolean())
			{
				m_snapshotId = stream.ReadLong();
			}

			if (stream.ReadBoolean())
			{
				m_bestAttackWarStreamId = stream.ReadLong();
			}

			m_value204 = stream.ReadVInt();
			m_castleLevel = stream.ReadVInt();
			m_castleTotalCapacity = stream.ReadVInt();
			m_donationMessage = stream.ReadStringReference(900000);
			m_castleUsedCapacity = stream.ReadVInt();

			m_donations.Clear();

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
					m_donations.Add(donationContainer);
				}

				m_castleUsedCapacity = LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
			}

			int calledForAvatarCount = stream.ReadVInt();

			if (calledForAvatarCount >= 1000)
			{
				Debugger.Error("Too large amount of call for ids AllianceWarMemberEntry");
			}

			m_calledForAvatars.Clear();

			for (int i = 0; i < calledForAvatarCount; i++)
			{
				m_calledForAvatars.Add(stream.ReadLong());
			}

			if (stream.ReadBoolean())
			{
				m_lastNotesEditorAvatar = stream.ReadLong();
				m_notes = stream.ReadStringReference(900000);
			}

			m_selectedForWar = stream.ReadBoolean();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_allianceId);
			stream.WriteLong(m_avatarId);
			stream.WriteLong(m_homeId);
			stream.WriteStringReference(m_name);
			stream.WriteVInt(m_stars);
			stream.WriteVInt(m_destructionPercentage);
			stream.WriteVInt(m_duration);
			stream.WriteVInt(m_numberOfAttacks);
			stream.WriteVInt(m_numberOfDefences);
			stream.WriteVInt(m_awardedGold);
			stream.WriteVInt(m_awardedElixir);
			stream.WriteVInt(m_awardedDarkElixir);
			stream.WriteVInt(m_value144);
			stream.WriteVInt(m_value148);
			stream.WriteVInt(m_value152);
			stream.WriteVInt(m_lootGold);
			stream.WriteVInt(m_lootElixir);
			stream.WriteVInt(m_lootDarkElixir);
			stream.WriteVInt(m_value168);
			stream.WriteVInt(m_value172);
			stream.WriteVInt(m_value176);
			stream.WriteVInt(m_clanExpReward);
			stream.WriteVInt(m_attackStrength);
			stream.WriteVInt(m_defenseStrength);
			stream.WriteVInt(m_state);
			stream.WriteVInt(m_townHallLevel);
			stream.WriteVInt(m_mapPosition);
			stream.WriteBoolean(m_underAttack);

			if (m_underAttack)
			{
				stream.WriteStringReference(m_attackerName);
				stream.WriteVInt(m_attackerMapPosition);
				stream.WriteVInt(m_underAttackStars);
				stream.WriteVInt(m_value216);
				stream.WriteVInt(m_underAttackDurationSeconds);
			}

			if (m_warId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_warId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			if (m_snapshotId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_snapshotId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			if (m_bestAttackWarStreamId != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_bestAttackWarStreamId);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteVInt(m_value204);
			stream.WriteVInt(m_castleLevel);
			stream.WriteVInt(m_castleTotalCapacity);
			stream.WriteStringReference(m_donationMessage);
			stream.WriteVInt(m_castleUsedCapacity);

			stream.WriteVInt(m_donations.Size());

			for (int i = 0; i < m_donations.Size(); i++)
			{
				m_donations[i].Encode(stream);
			}

			stream.WriteVInt(m_calledForAvatars.Size());

			for (int i = 0; i < m_calledForAvatars.Size(); i++)
			{
				stream.WriteLong(m_calledForAvatars[i]);
			}

			if (m_lastNotesEditorAvatar != null)
			{
				stream.WriteBoolean(true);
				stream.WriteLong(m_lastNotesEditorAvatar);
				stream.WriteStringReference(m_notes);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteBoolean(m_selectedForWar);
		}

		public void Destruct()
		{
			m_allianceId = null;
			m_avatarId = null;
			m_homeId = null;
			m_name = string.Empty;
			m_stars = 0;
			m_destructionPercentage = 0;
			m_duration = 0;
			m_numberOfAttacks = 0;
			m_numberOfDefences = 0;
			m_awardedGold = 0;
			m_awardedElixir = 0;
			m_awardedDarkElixir = 0;
			m_value144 = 0;
			m_value148 = 0;
			m_value152 = 0;
			m_lootGold = 0;
			m_lootElixir = 0;
			m_lootDarkElixir = 0;
			m_value168 = 0;
			m_value172 = 0;
			m_value176 = 0;
			m_clanExpReward = 0;
			m_attackStrength = 0;
			m_defenseStrength = 0;
			m_state = -1;
			m_townHallLevel = -1;
			m_mapPosition = 0;
			m_underAttack = false;
			m_attackerName = string.Empty;
			m_attackerMapPosition = -1;
			m_underAttackStars = 0;
			m_value216 = 0;
			m_underAttackDurationSeconds = -1;
			m_warId = null;
			m_snapshotId = null;
			m_bestAttackWarStreamId = null;
			m_value204 = 0;
			m_castleLevel = 0;
			m_castleTotalCapacity = 0;
			m_donationMessage = string.Empty;
			m_castleUsedCapacity = 0;
			m_donations = new LogicArrayList<DonationContainer>();
			m_calledForAvatars = new LogicArrayList<LogicLong>();
			m_lastNotesEditorAvatar = null;
			m_notes = string.Empty;
			m_selectedForWar = true;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public LogicLong GetHomeId()
		{
			return m_homeId;
		}

		public void SetHomeId(LogicLong value)
		{
			m_homeId = value;
		}

		public string GetName()
		{
			return m_name;
		}

		public void SetName(string value)
		{
			m_name = value;
		}

		public int GetStars()
		{
			return m_stars;
		}

		public void SetStars(int value)
		{
			m_stars = value;
		}

		public int GetDestructionPercentage()
		{
			return m_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			m_destructionPercentage = value;
		}

		public int GetDuration()
		{
			return m_duration;
		}

		public void SetDuration(int value)
		{
			m_duration = value;
		}

		public int GetNumberOfAttacks()
		{
			return m_numberOfAttacks;
		}

		public void SetNumberOfAttacks(int value)
		{
			m_numberOfAttacks = value;
		}

		public int GetNumberOfDefences()
		{
			return m_numberOfDefences;
		}

		public void SetNumberOfDefences(int value)
		{
			m_numberOfDefences = value;
		}

		public int GetAwardedGold()
		{
			return m_awardedGold;
		}

		public void SetAwardedGold(int value)
		{
			m_awardedGold = value;
		}

		public int GetAwardedElixir()
		{
			return m_awardedElixir;
		}

		public void SetAwardedElixir(int value)
		{
			m_awardedElixir = value;
		}

		public int GetAwardedDarkElixir()
		{
			return m_awardedDarkElixir;
		}

		public void SetAwardedDarkElixir(int value)
		{
			m_awardedDarkElixir = value;
		}

		public void SetValue144(int value) => m_value144 = value;

		public void SetValue148(int value) => m_value148 = value;

		public void SetValue152(int value) => m_value152 = value;

		public int GetLootGold()
		{
			return m_lootGold;
		}

		public void SetLootGold(int value)
		{
			m_lootGold = value;
		}

		public int GetLootElixir()
		{
			return m_lootElixir;
		}

		public void SetLootElixir(int value)
		{
			m_lootElixir = value;
		}

		public int GetLootDarkElixir()
		{
			return m_lootDarkElixir;
		}

		public void SetLootDarkElixir(int value)
		{
			m_lootDarkElixir = value;
		}

		public void SetValue168(int value) => m_value168 = value;

		public void SetValue172(int value) => m_value172 = value;

		public void SetValue176(int value) => m_value176 = value;

		public int GetClanExpReward()
		{
			return m_clanExpReward;
		}

		public void SetClanExpReward(int value)
		{
			m_clanExpReward = value;
		}

		public int GetAttackStrength()
		{
			return m_attackStrength;
		}

		public void SetAttackStrength(int value)
		{
			m_attackStrength = value;
		}

		public int GetDefenseStrength()
		{
			return m_defenseStrength;
		}

		public void SetDefenseStrength(int value)
		{
			m_defenseStrength = value;
		}

		public int GetState()
		{
			return m_state;
		}

		public void SetState(int value)
		{
			m_state = value;
		}

		public int GetTownHallLevel()
		{
			return m_townHallLevel;
		}

		public void SetTownHallLevel(int value)
		{
			m_townHallLevel = value;
		}

		public int GetMapPosition()
		{
			return m_mapPosition;
		}

		public void SetMapPosition(int value)
		{
			m_mapPosition = value;
		}

		public bool IsUnderAttack()
		{
			return m_underAttack;
		}

		public void SetUnderAttack(bool value)
		{
			m_underAttack = value;
		}

		public string GetAttackerName()
		{
			return m_attackerName;
		}

		public void SetAttackerName(string value)
		{
			m_attackerName = value;
		}

		public int GetAttackerMapPosition()
		{
			return m_attackerMapPosition;
		}

		public void SetAttackerMapPosition(int value)
		{
			m_attackerMapPosition = value;
		}

		public int GetUnderAttackStars()
		{
			return m_underAttackStars;
		}

		public void SetUnderAttackStars(int value)
		{
			m_underAttackStars = value;
		}

		public void SetValue216(int value) => m_value216 = value;

		public int GetUnderAttackDurationSeconds()
		{
			return m_underAttackDurationSeconds;
		}

		public void SetUnderAttackDurationSeconds(int value)
		{
			m_underAttackDurationSeconds = value;
		}

		public LogicLong GetWarId()
		{
			return m_warId;
		}

		public void SetWarId(LogicLong value)
		{
			m_warId = value;
		}

		public LogicLong GetSnapshotId()
		{
			return m_snapshotId;
		}

		public void SetSnapshotId(LogicLong value)
		{
			m_snapshotId = value;
		}

		public LogicLong GetBestAttackWarStreamId()
		{
			return m_bestAttackWarStreamId;
		}

		public void SetBestAttackWarStreamId(LogicLong value)
		{
			m_bestAttackWarStreamId = value;
		}

		public void SetValue204(int value) => m_value204 = value;

		public int GetCastleLevel()
		{
			return m_castleLevel;
		}

		public void SetCastleLevel(int value)
		{
			m_castleLevel = value;
		}

		public int GetCastleTotalCapacity()
		{
			return m_castleTotalCapacity;
		}

		public void SetCastleTotalCapacity(int value)
		{
			m_castleTotalCapacity = value;
		}

		public string GetDonationMessage()
		{
			return m_donationMessage;
		}

		public void SetDonationMessage(string value)
		{
			m_donationMessage = value;
		}

		public int GetCastleUsedCapacity()
		{
			return m_castleUsedCapacity;
		}

		public void SetCastleUsedCapacity(int value) => m_castleUsedCapacity = value;

		public LogicLong GetLastNotesEditorAvatar()
		{
			return m_lastNotesEditorAvatar;
		}

		public void SetLastNotesEditorAvatar(LogicLong value)
		{
			m_lastNotesEditorAvatar = value;
		}

		public string GetNotes()
		{
			return m_notes;
		}

		public void SetNotes(string value)
		{
			m_notes = value;
		}

		public bool IsSelectedForWar()
		{
			return m_selectedForWar;
		}

		public void SetSelectedForWar(bool value)
		{
			m_selectedForWar = value;
		}

		public AllianceWarMemberEntry Clone()
		{
			ByteStream stream = new ByteStream(0);
			Encode(stream);
			stream.ResetOffset();

			AllianceWarMemberEntry clone = new AllianceWarMemberEntry();
			clone.Decode(stream);

			return clone;
		}

		public int GetCalledForAvatarCount()
		{
			return m_calledForAvatars.Size();
		}

		public LogicLong GetCalledForAvatar(int idx)
		{
			return m_calledForAvatars[idx];
		}

		public void AddCalledForAvatar(LogicLong avatarId)
		{
			m_calledForAvatars.Add(avatarId);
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
			m_castleUsedCapacity += LogicDonationHelper.AddDonation(m_donations, avatarId, data, upgLevel);
		}

		public void RemoveDonation(LogicLong avatarId, LogicCharacterData data)
		{
			m_castleUsedCapacity -= LogicDonationHelper.RemoveDonation(m_donations, avatarId, data);
		}

		public void SetUnitLevel(LogicLong avatarId, LogicCharacterData data, int upgLevel)
		{
			LogicDonationHelper.SetUnitLevel(m_donations, avatarId, data, upgLevel);
		}

		public bool CanAddDonation(LogicLong avatarId, LogicCharacterData data, int allianceLevel)
		{
			return GetDonationStatus(avatarId, data, allianceLevel) == 0;
		}

		public int GetDonationStatus(LogicLong avatarId, LogicCharacterData data, int allianceLevel)
		{
			if (data.DisallowDonation(0, m_castleLevel))
			{
				return 5;
			}

			if (m_avatarId == null)
			{
				return 6;
			}

			if (LogicLong.Equals(avatarId, m_avatarId))
			{
				return 1;
			}

			if (data.GetProductionQueueType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
			{
				return 2;
			}

			if (!LogicDonationHelper.CanAddDonation(m_donations, avatarId, data, allianceLevel))
			{
				return 3;
			}

			int freeCapacity = m_castleTotalCapacity - LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);

			return data.GetHousingSpace() > freeCapacity ? 2 : 0;
		}

		public bool CanDonateAnything(LogicLong avatarId, int allianceLevel)
		{
			return !LogicLong.Equals(avatarId, m_avatarId) && !IsCastleFull() &&
				   LogicDonationHelper.CanDonateAnything(m_donations, avatarId, allianceLevel, false, false);
		}

		public bool IsCastleFull()
		{
			return LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) >= m_castleTotalCapacity;
		}

		public bool DiscardDonation(LogicCharacterData data, int upgLevel)
		{
			bool discarded = false;

			for (int i = 0; i < m_donations.Size(); i++)
			{
				discarded |= m_donations[i].DiscardUnit(data, upgLevel);
			}

			m_castleUsedCapacity = LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);

			return discarded;
		}

		public int GetTotalDonateCount(LogicLong avatarId)
		{
			return LogicDonationHelper.GetTotalDonateCount(m_donations, avatarId, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
		}

		public int GetDonateCount(LogicLong avatarId, LogicCharacterData data)
		{
			return LogicDonationHelper.GetDonateCount(m_donations, avatarId, data);
		}

		public bool AreTroopsDeployed()
		{
			return m_underAttackDurationSeconds >= 0;
		}
	}
}