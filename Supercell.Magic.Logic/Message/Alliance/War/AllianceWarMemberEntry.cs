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
		private string s_name;
		private int i_stars;
		private int i_destructionPercentage;
		private int i_duration;
		private int i_numberOfAttacks;
		private int i_numberOfDefences;
		private int i_awardedGold;
		private int i_awardedElixir;
		private int i_awardedDarkElixir;
		private int i_value144;
		private int i_value148;
		private int i_value152;
		private int i_lootGold;
		private int i_lootElixir;
		private int i_lootDarkElixir;
		private int i_value168;
		private int i_value172;
		private int i_value176;
		private int i_clanExpReward;
		private int i_attackStrength;
		private int i_defenseStrength;
		private int i_state;
		private int i_townHallLevel;
		private int i_mapPosition;
		private bool b_underAttack;
		private string s_attackerName;
		private int i_attackerMapPosition;
		private int i_underAttackStars;
		private int i_value216;
		private int i_underAttackDurationSeconds;
		private LogicLong m_warId;
		private LogicLong m_snapshotId;
		private LogicLong m_bestAttackWarStreamId;
		private int i_value204;
		private int i_castleLevel;
		private int i_castleTotalCapacity;
		private string s_donationMessage;
		private int i_castleUsedCapacity;
		private LogicArrayList<DonationContainer> m_donations;
		private LogicArrayList<LogicLong> m_calledForAvatars;
		private LogicLong m_lastNotesEditorAvatar;
		private string s_notes;
		private bool b_selectedForWar;

		public AllianceWarMemberEntry()
		{
			s_name = string.Empty;
			i_state = -1;
			i_townHallLevel = -1;
			s_attackerName = string.Empty;
			i_attackerMapPosition = -1;
			i_underAttackDurationSeconds = -1;
			s_donationMessage = string.Empty;
			m_donations = new LogicArrayList<DonationContainer>();
			m_calledForAvatars = new LogicArrayList<LogicLong>();
			s_notes = string.Empty;
			b_selectedForWar = true;
		}

		public void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			m_avatarId = stream.ReadLong();
			m_homeId = stream.ReadLong();
			s_name = stream.ReadStringReference(900000);
			i_stars = stream.ReadVInt();
			i_destructionPercentage = stream.ReadVInt();
			i_duration = stream.ReadVInt();
			i_numberOfAttacks = stream.ReadVInt();
			i_numberOfDefences = stream.ReadVInt();
			i_awardedGold = stream.ReadVInt();
			i_awardedElixir = stream.ReadVInt();
			i_awardedDarkElixir = stream.ReadVInt();
			i_value144 = stream.ReadVInt();
			i_value148 = stream.ReadVInt();
			i_value152 = stream.ReadVInt();
			i_lootGold = stream.ReadVInt();
			i_lootElixir = stream.ReadVInt();
			i_lootDarkElixir = stream.ReadVInt();
			i_value168 = stream.ReadVInt();
			i_value172 = stream.ReadVInt();
			i_value176 = stream.ReadVInt();
			i_clanExpReward = stream.ReadVInt();
			i_attackStrength = stream.ReadVInt();
			i_defenseStrength = stream.ReadVInt();
			i_state = stream.ReadVInt();
			i_townHallLevel = stream.ReadVInt();
			i_mapPosition = stream.ReadVInt();
			b_underAttack = stream.ReadBoolean();

			if (b_underAttack)
			{
				s_attackerName = stream.ReadStringReference(900000);
				i_attackerMapPosition = stream.ReadVInt();
				i_underAttackStars = stream.ReadVInt();
				i_value216 = stream.ReadVInt();
				i_underAttackDurationSeconds = stream.ReadVInt();
			}
			else
			{
				s_attackerName = string.Empty;
				i_underAttackStars = 0;
				i_value216 = 0;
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

			i_value204 = stream.ReadVInt();
			i_castleLevel = stream.ReadVInt();
			i_castleTotalCapacity = stream.ReadVInt();
			s_donationMessage = stream.ReadStringReference(900000);
			i_castleUsedCapacity = stream.ReadVInt();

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

				i_castleUsedCapacity = LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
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
				s_notes = stream.ReadStringReference(900000);
			}

			b_selectedForWar = stream.ReadBoolean();
		}

		public void Encode(ByteStream stream)
		{
			stream.WriteLong(m_allianceId);
			stream.WriteLong(m_avatarId);
			stream.WriteLong(m_homeId);
			stream.WriteStringReference(s_name);
			stream.WriteVInt(i_stars);
			stream.WriteVInt(i_destructionPercentage);
			stream.WriteVInt(i_duration);
			stream.WriteVInt(i_numberOfAttacks);
			stream.WriteVInt(i_numberOfDefences);
			stream.WriteVInt(i_awardedGold);
			stream.WriteVInt(i_awardedElixir);
			stream.WriteVInt(i_awardedDarkElixir);
			stream.WriteVInt(i_value144);
			stream.WriteVInt(i_value148);
			stream.WriteVInt(i_value152);
			stream.WriteVInt(i_lootGold);
			stream.WriteVInt(i_lootElixir);
			stream.WriteVInt(i_lootDarkElixir);
			stream.WriteVInt(i_value168);
			stream.WriteVInt(i_value172);
			stream.WriteVInt(i_value176);
			stream.WriteVInt(i_clanExpReward);
			stream.WriteVInt(i_attackStrength);
			stream.WriteVInt(i_defenseStrength);
			stream.WriteVInt(i_state);
			stream.WriteVInt(i_townHallLevel);
			stream.WriteVInt(i_mapPosition);
			stream.WriteBoolean(b_underAttack);

			if (b_underAttack)
			{
				stream.WriteStringReference(s_attackerName);
				stream.WriteVInt(i_attackerMapPosition);
				stream.WriteVInt(i_underAttackStars);
				stream.WriteVInt(i_value216);
				stream.WriteVInt(i_underAttackDurationSeconds);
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

			stream.WriteVInt(i_value204);
			stream.WriteVInt(i_castleLevel);
			stream.WriteVInt(i_castleTotalCapacity);
			stream.WriteStringReference(s_donationMessage);
			stream.WriteVInt(i_castleUsedCapacity);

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
				stream.WriteStringReference(s_notes);
			}
			else
			{
				stream.WriteBoolean(false);
			}

			stream.WriteBoolean(b_selectedForWar);
		}

		public void Destruct()
		{
			m_allianceId = null;
			m_avatarId = null;
			m_homeId = null;
			s_name = string.Empty;
			i_stars = 0;
			i_destructionPercentage = 0;
			i_duration = 0;
			i_numberOfAttacks = 0;
			i_numberOfDefences = 0;
			i_awardedGold = 0;
			i_awardedElixir = 0;
			i_awardedDarkElixir = 0;
			i_value144 = 0;
			i_value148 = 0;
			i_value152 = 0;
			i_lootGold = 0;
			i_lootElixir = 0;
			i_lootDarkElixir = 0;
			i_value168 = 0;
			i_value172 = 0;
			i_value176 = 0;
			i_clanExpReward = 0;
			i_attackStrength = 0;
			i_defenseStrength = 0;
			i_state = -1;
			i_townHallLevel = -1;
			i_mapPosition = 0;
			b_underAttack = false;
			s_attackerName = string.Empty;
			i_attackerMapPosition = -1;
			i_underAttackStars = 0;
			i_value216 = 0;
			i_underAttackDurationSeconds = -1;
			m_warId = null;
			m_snapshotId = null;
			m_bestAttackWarStreamId = null;
			i_value204 = 0;
			i_castleLevel = 0;
			i_castleTotalCapacity = 0;
			s_donationMessage = string.Empty;
			i_castleUsedCapacity = 0;
			m_donations = new LogicArrayList<DonationContainer>();
			m_calledForAvatars = new LogicArrayList<LogicLong>();
			m_lastNotesEditorAvatar = null;
			s_notes = string.Empty;
			b_selectedForWar = true;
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
			return s_name;
		}

		public void SetName(string value)
		{
			s_name = value;
		}

		public int GetStars()
		{
			return i_stars;
		}

		public void SetStars(int value)
		{
			i_stars = value;
		}

		public int GetDestructionPercentage()
		{
			return i_destructionPercentage;
		}

		public void SetDestructionPercentage(int value)
		{
			i_destructionPercentage = value;
		}

		public int GetDuration()
		{
			return i_duration;
		}

		public void SetDuration(int value)
		{
			i_duration = value;
		}

		public int GetNumberOfAttacks()
		{
			return i_numberOfAttacks;
		}

		public void SetNumberOfAttacks(int value)
		{
			i_numberOfAttacks = value;
		}

		public int GetNumberOfDefences()
		{
			return i_numberOfDefences;
		}

		public void SetNumberOfDefences(int value)
		{
			i_numberOfDefences = value;
		}

		public int GetAwardedGold()
		{
			return i_awardedGold;
		}

		public void SetAwardedGold(int value)
		{
			i_awardedGold = value;
		}

		public int GetAwardedElixir()
		{
			return i_awardedElixir;
		}

		public void SetAwardedElixir(int value)
		{
			i_awardedElixir = value;
		}

		public int GetAwardedDarkElixir()
		{
			return i_awardedDarkElixir;
		}

		public void SetAwardedDarkElixir(int value)
		{
			i_awardedDarkElixir = value;
		}

		public void SetValue144(int value) => i_value144 = value;

		public void SetValue148(int value) => i_value148 = value;

		public void SetValue152(int value) => i_value152 = value;

		public int GetLootGold()
		{
			return i_lootGold;
		}

		public void SetLootGold(int value)
		{
			i_lootGold = value;
		}

		public int GetLootElixir()
		{
			return i_lootElixir;
		}

		public void SetLootElixir(int value)
		{
			i_lootElixir = value;
		}

		public int GetLootDarkElixir()
		{
			return i_lootDarkElixir;
		}

		public void SetLootDarkElixir(int value)
		{
			i_lootDarkElixir = value;
		}

		public void SetValue168(int value) => i_value168 = value;

		public void SetValue172(int value) => i_value172 = value;

		public void SetValue176(int value) => i_value176 = value;

		public int GetClanExpReward()
		{
			return i_clanExpReward;
		}

		public void SetClanExpReward(int value)
		{
			i_clanExpReward = value;
		}

		public int GetAttackStrength()
		{
			return i_attackStrength;
		}

		public void SetAttackStrength(int value)
		{
			i_attackStrength = value;
		}

		public int GetDefenseStrength()
		{
			return i_defenseStrength;
		}

		public void SetDefenseStrength(int value)
		{
			i_defenseStrength = value;
		}

		public int GetState()
		{
			return i_state;
		}

		public void SetState(int value)
		{
			i_state = value;
		}

		public int GetTownHallLevel()
		{
			return i_townHallLevel;
		}

		public void SetTownHallLevel(int value)
		{
			i_townHallLevel = value;
		}

		public int GetMapPosition()
		{
			return i_mapPosition;
		}

		public void SetMapPosition(int value)
		{
			i_mapPosition = value;
		}

		public bool IsUnderAttack()
		{
			return b_underAttack;
		}

		public void SetUnderAttack(bool value)
		{
			b_underAttack = value;
		}

		public string GetAttackerName()
		{
			return s_attackerName;
		}

		public void SetAttackerName(string value)
		{
			s_attackerName = value;
		}

		public int GetAttackerMapPosition()
		{
			return i_attackerMapPosition;
		}

		public void SetAttackerMapPosition(int value)
		{
			i_attackerMapPosition = value;
		}

		public int GetUnderAttackStars()
		{
			return i_underAttackStars;
		}

		public void SetUnderAttackStars(int value)
		{
			i_underAttackStars = value;
		}

		public void SetValue216(int value) => i_value216 = value;

		public int GetUnderAttackDurationSeconds()
		{
			return i_underAttackDurationSeconds;
		}

		public void SetUnderAttackDurationSeconds(int value)
		{
			i_underAttackDurationSeconds = value;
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

		public void SetValue204(int value) => i_value204 = value;

		public int GetCastleLevel()
		{
			return i_castleLevel;
		}

		public void SetCastleLevel(int value)
		{
			i_castleLevel = value;
		}

		public int GetCastleTotalCapacity()
		{
			return i_castleTotalCapacity;
		}

		public void SetCastleTotalCapacity(int value)
		{
			i_castleTotalCapacity = value;
		}

		public string GetDonationMessage()
		{
			return s_donationMessage;
		}

		public void SetDonationMessage(string value)
		{
			s_donationMessage = value;
		}

		public int GetCastleUsedCapacity()
		{
			return i_castleUsedCapacity;
		}

		public void SetCastleUsedCapacity(int value) => i_castleUsedCapacity = value;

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
			return s_notes;
		}

		public void SetNotes(string value)
		{
			s_notes = value;
		}

		public bool IsSelectedForWar()
		{
			return b_selectedForWar;
		}

		public void SetSelectedForWar(bool value)
		{
			b_selectedForWar = value;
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
			i_castleUsedCapacity += LogicDonationHelper.AddDonation(m_donations, avatarId, data, upgLevel);
		}

		public void RemoveDonation(LogicLong avatarId, LogicCharacterData data)
		{
			i_castleUsedCapacity -= LogicDonationHelper.RemoveDonation(m_donations, avatarId, data);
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
			if (data.DisallowDonation(0, i_castleLevel))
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

			int freeCapacity = i_castleTotalCapacity - LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);

			return data.GetHousingSpace() > freeCapacity ? 2 : 0;
		}

		public bool CanDonateAnything(LogicLong avatarId, int allianceLevel)
		{
			return !LogicLong.Equals(avatarId, m_avatarId) && !IsCastleFull() &&
				   LogicDonationHelper.CanDonateAnything(m_donations, avatarId, allianceLevel, false, false);
		}

		public bool IsCastleFull()
		{
			return LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) >= i_castleTotalCapacity;
		}

		public bool DiscardDonation(LogicCharacterData data, int upgLevel)
		{
			bool discarded = false;

			for (int i = 0; i < m_donations.Size(); i++)
			{
				discarded |= m_donations[i].DiscardUnit(data, upgLevel);
			}

			i_castleUsedCapacity = LogicDonationHelper.GetTotalDonationCapacity(m_donations, LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);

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
			return i_underAttackDurationSeconds >= 0;
		}
	}
}