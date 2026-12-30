using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class DonateStreamEntry : StreamEntry
	{
		private int i_castleLevel;
		private int i_castleTotalCapacity;
		private int i_castleTotalSpellCapacity;
		private int i_castleUsedCapacity;
		private int i_castleUsedSpellCapacity;
		private int i_castleTotalSiegeMachineCapacity;
		private int i_castleUsedSiegeMachineCapacity;
		private LogicArrayList<DonationContainer> m_donationContainerList;
		private string s_message;
		private LogicArrayList<LogicUnitSlot> m_allianceUnits;
		private bool b_requiredUnitsMaxLevel;
		private LogicArrayList<LogicDataSlot> m_requiredAllianceUnits;
		private int i_donationPendingRequestCount;

		public DonateStreamEntry()
		{
			m_donationContainerList = new LogicArrayList<DonationContainer>();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_castleLevel = stream.ReadInt();
			i_castleTotalCapacity = stream.ReadInt();
			i_castleTotalSpellCapacity = stream.ReadInt();
			i_castleUsedCapacity = stream.ReadInt();
			i_castleUsedSpellCapacity = stream.ReadInt();
			i_castleTotalSiegeMachineCapacity = stream.ReadInt();
			i_castleUsedSiegeMachineCapacity = stream.ReadInt();

			m_donationContainerList.Clear();

			for (int i = 0, size = stream.ReadInt(); i < size; i++)
			{
				DonationContainer donationContainer = new DonationContainer();
				donationContainer.Decode(stream);
				m_donationContainerList.Add(donationContainer);
			}

			if (stream.ReadBoolean())
			{
				s_message = stream.ReadString(900000);
			}

			int allianceUnitCount = stream.ReadInt();

			if (allianceUnitCount > -1)
			{
				m_allianceUnits = new LogicArrayList<LogicUnitSlot>(allianceUnitCount);

				for (int i = 0; i < allianceUnitCount; i++)
				{
					LogicUnitSlot unitSlot = new LogicUnitSlot(null, -1, 0);
					unitSlot.Decode(stream);
					m_allianceUnits.Add(unitSlot);
				}
			}

			b_requiredUnitsMaxLevel = stream.ReadBoolean();

			int requiredAllianceUnitCount = stream.ReadInt();

			if (requiredAllianceUnitCount > -1)
			{
				m_requiredAllianceUnits = new LogicArrayList<LogicDataSlot>(requiredAllianceUnitCount);

				for (int i = 0; i < requiredAllianceUnitCount; i++)
				{
					LogicDataSlot dataSlot = new LogicDataSlot(null, 0);
					dataSlot.Decode(stream);
					m_requiredAllianceUnits.Add(dataSlot);
				}
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(i_castleLevel);
			encoder.WriteInt(i_castleTotalCapacity);
			encoder.WriteInt(i_castleTotalSpellCapacity);
			encoder.WriteInt(i_castleUsedCapacity);
			encoder.WriteInt(i_castleUsedSpellCapacity);
			encoder.WriteInt(i_castleTotalSiegeMachineCapacity);
			encoder.WriteInt(i_castleUsedSiegeMachineCapacity);

			encoder.WriteInt(m_donationContainerList.Size());

			for (int i = 0; i < m_donationContainerList.Size(); i++)
			{
				m_donationContainerList[i].Encode(encoder);
			}

			if (s_message != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteString(s_message);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			if (m_allianceUnits != null)
			{
				encoder.WriteInt(m_allianceUnits.Size());

				for (int i = 0; i < m_allianceUnits.Size(); i++)
				{
					m_allianceUnits[i].Encode(encoder);
				}
			}
			else
			{
				encoder.WriteInt(-1);
			}

			encoder.WriteBoolean(b_requiredUnitsMaxLevel);

			if (m_requiredAllianceUnits != null)
			{
				encoder.WriteInt(m_requiredAllianceUnits.Size());

				for (int i = 0; i < m_requiredAllianceUnits.Size(); i++)
				{
					m_requiredAllianceUnits[i].Encode(encoder);
				}
			}
			else
			{
				encoder.WriteInt(-1);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			i_castleLevel = 0;
			i_castleTotalCapacity = 0;
			i_castleTotalSpellCapacity = 0;
			i_castleUsedCapacity = 0;
			i_castleUsedSpellCapacity = 0;
			i_castleTotalSiegeMachineCapacity = 0;
			i_castleUsedSiegeMachineCapacity = 0;
			m_donationContainerList = new LogicArrayList<DonationContainer>();
			s_message = null;
			m_allianceUnits = null;
			b_requiredUnitsMaxLevel = false;
			m_requiredAllianceUnits = null;
			i_donationPendingRequestCount = 0;
		}

		public int GetCastleLevel()
		{
			return i_castleLevel;
		}

		public string GetMessage()
		{
			return s_message;
		}

		public void SetMessage(string value)
		{
			s_message = value;
		}

		public void SetAllianceUnits(LogicArrayList<LogicUnitSlot> value)
		{
			m_allianceUnits = value;
		}

		public bool GetRequiredUnitsMaxLevel()
		{
			return b_requiredUnitsMaxLevel;
		}

		public int GetDonationPendingRequestCount()
		{
			return i_donationPendingRequestCount;
		}

		public void SetDonationPendingRequestCount(int value)
		{
			i_donationPendingRequestCount = value;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.DONATE;
		}


		public void SetCastleLevel(int castleLevel, int castleUsedCapacity, int castleTotalCapacity, int castleUsedSpellCapacity, int castleTotalSpellCapacity,
								   int castleUsedSiegeMachineCapacity, int castleTotalSiegeMachineCapacity)
		{
			i_castleLevel = castleLevel;
			i_castleUsedCapacity = castleUsedCapacity;
			i_castleTotalCapacity = castleTotalCapacity;
			i_castleUsedSpellCapacity = castleUsedSpellCapacity;
			i_castleTotalSpellCapacity = castleTotalSpellCapacity;
			i_castleUsedSiegeMachineCapacity = castleUsedSiegeMachineCapacity;
			i_castleTotalSiegeMachineCapacity = castleTotalSiegeMachineCapacity;
		}

		public void SetRequiredAllianceUnits(LogicArrayList<LogicDataSlot> requiredAllianceUnits, bool maxLevel)
		{
			m_requiredAllianceUnits = requiredAllianceUnits;
			b_requiredUnitsMaxLevel = maxLevel;
		}

		public int GetCastleTotalCapacity(int combatItemType)
		{
			switch (combatItemType)
			{
				case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
					return i_castleTotalCapacity;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
					return i_castleTotalSiegeMachineCapacity;
				default:
					return i_castleTotalSpellCapacity;
			}
		}

		public int GetCastleUsedCapacity(int combatItemType)
		{
			int usedCapacity;

			switch (combatItemType)
			{
				case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
					usedCapacity = i_castleUsedCapacity;
					break;
				case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
					usedCapacity = i_castleUsedSiegeMachineCapacity;
					break;
				default:
					usedCapacity = i_castleUsedSpellCapacity;
					break;
			}

			return usedCapacity + LogicDonationHelper.GetTotalDonationCapacity(m_donationContainerList, combatItemType);
		}

		public bool IsCastleFull()
		{
			return GetCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) >= i_castleTotalCapacity &&
				   GetCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) >= i_castleTotalSpellCapacity &&
				   GetCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) >= i_castleTotalSiegeMachineCapacity;
		}

		public int GetTotalDonateCount(LogicLong avatarId, int combatItemType)
		{
			return LogicDonationHelper.GetTotalDonateCount(m_donationContainerList, avatarId, combatItemType);
		}

		public int GetDonateCount(LogicLong avatarId, LogicCombatItemData data)
		{
			return LogicDonationHelper.GetDonateCount(m_donationContainerList, avatarId, data);
		}

		public int GetDonateCountAll(LogicCombatItemData data, int upgLevel)
		{
			return LogicDonationHelper.GetDonateCountAll(m_donationContainerList, data, upgLevel);
		}

		public int GetDonateCountAllMinLevel(LogicCombatItemData data, int upgLevel)
		{
			return LogicDonationHelper.GetDonateCountAllMinLevel(m_donationContainerList, data, upgLevel);
		}

		public int GetDonateCountAllAnyLevel(LogicCombatItemData data)
		{
			return LogicDonationHelper.GetDonateCountAllAnyLevel(m_donationContainerList, data);
		}

		public bool CanAddDonation(LogicLong avatarId, LogicCombatItemData data, int allianceLevel, int upgLevel)
		{
			return GetDonationStatus(avatarId, data, allianceLevel, upgLevel) == 0;
		}

		public int GetDonationStatus(LogicLong avatarId, LogicCombatItemData data, int allianceLevel, int upgLevel)
		{
			if (LogicLong.Equals(avatarId, GetSenderAvatarId()))
			{
				return 1;
			}

			int combatItemType = data.GetProductionQueueType();

			if (data.GetHousingSpace() > GetCastleTotalCapacity(combatItemType) - GetCastleUsedCapacity(combatItemType))
			{
				return 2;
			}

			if (!LogicDonationHelper.CanAddDonation(m_donationContainerList, avatarId, data, allianceLevel))
			{
				return 3;
			}

			if (!CanDonateByRestrictions(data, upgLevel, allianceLevel))
			{
				return 4;
			}

			if (data.DisallowDonation(0, i_castleLevel))
			{
				return 5;
			}

			return 0;
		}

		/// <summary>The space left for other units has to stay free for the units that the request asks for.</summary>
		public bool CanDonateByRestrictions(LogicCombatItemData data, int upgLevel, int allianceLevel)
		{
			if (data == null)
			{
				return false;
			}

			if (m_requiredAllianceUnits == null)
			{
				return true;
			}

			int combatItemType = data.GetProductionQueueType();

			LogicArrayList<LogicCombatItemData> items = new LogicArrayList<LogicCombatItemData>();
			LogicArrayList<int> counts = new LogicArrayList<int>();

			DonateStreamEntry.CreateCombatItemDataArrayForDonations(m_requiredAllianceUnits, combatItemType, items, counts);

			int housingSpaceLimit = LogicDonationHelper.GetRestrictedUnitHousingSpaceLimit(items, counts);

			if (housingSpaceLimit < 1)
			{
				return true;
			}

			for (int i = 0; i < items.Size(); i++)
			{
				if (LogicDonationHelper.IsMatchingDonation(items[i].GetGlobalID(), data, upgLevel, b_requiredUnitsMaxLevel, allianceLevel, i_castleLevel) &&
					data.GetHousingSpace() * counts[i] >= data.GetHousingSpace() +
					LogicDonationHelper.GetTotalDonationCapacity(m_donationContainerList, data, b_requiredUnitsMaxLevel, i_castleLevel))
				{
					return true;
				}
			}

			int restrictedCapacityUsed = LogicDonationHelper.GetRestrictedUnitDonationCapacityUsed(m_donationContainerList, items, counts,
																								   b_requiredUnitsMaxLevel, i_castleLevel);
			int freeCapacity = LogicMath.Max(GetCastleTotalCapacity(combatItemType) - housingSpaceLimit, 0) -
							   LogicMath.Max(GetCastleUsedCapacity(combatItemType) - restrictedCapacityUsed, 0);

			return freeCapacity >= data.GetHousingSpace();
		}

		public bool CanDonateAnythingWithRestrictions(int combatItemType, LogicArrayList<LogicCombatItemData> combatItems, int allianceLevel, int housingSpace)
		{
			if (m_requiredAllianceUnits == null)
			{
				return true;
			}

			LogicArrayList<LogicCombatItemData> items = new LogicArrayList<LogicCombatItemData>();
			LogicArrayList<int> counts = new LogicArrayList<int>();

			DonateStreamEntry.CreateCombatItemDataArrayForDonations(m_requiredAllianceUnits, combatItemType, items, counts);

			int housingSpaceLimit = LogicDonationHelper.GetRestrictedUnitHousingSpaceLimit(items, counts);

			if (housingSpaceLimit < 1)
			{
				return true;
			}

			for (int i = 0; i < items.Size(); i++)
			{
				for (int j = 0; j < combatItems.Size(); j++)
				{
					if (LogicDonationHelper.IsMatchingDonation(combatItems[j].GetGlobalID(), items[i], combatItems[j].GetUpgradeLevelCount() - 1, b_requiredUnitsMaxLevel,
															   allianceLevel, i_castleLevel) &&
						items[i].GetHousingSpace() * counts[i] >= items[i].GetHousingSpace() +
						LogicDonationHelper.GetTotalDonationCapacity(m_donationContainerList, items[i], b_requiredUnitsMaxLevel, i_castleLevel))
					{
						return true;
					}
				}
			}

			int restrictedCapacityUsed = LogicDonationHelper.GetRestrictedUnitDonationCapacityUsed(m_donationContainerList, items, counts,
																								   b_requiredUnitsMaxLevel, i_castleLevel);
			int freeCapacity = LogicMath.Max(GetCastleTotalCapacity(combatItemType) - housingSpaceLimit, 0) -
							   LogicMath.Max(GetCastleUsedCapacity(combatItemType) - restrictedCapacityUsed, 0);

			return freeCapacity >= housingSpace;
		}

		public static void CreateCombatItemDataArrayForDonations(LogicArrayList<LogicDataSlot> requiredAllianceUnits, int combatItemType, LogicArrayList<LogicCombatItemData> items,
																 LogicArrayList<int> counts)
		{
			if (requiredAllianceUnits != null)
			{
				for (int i = 0; i < requiredAllianceUnits.Size(); i++)
				{
					LogicData data = requiredAllianceUnits[i].GetData();
					int count = requiredAllianceUnits[i].GetCount();

					if (data != null && count > 0 && (data.GetDataType() == LogicDataType.CHARACTER || data.GetDataType() == LogicDataType.SPELL))
					{
						LogicCombatItemData combatItemData = (LogicCombatItemData)data;

						if (combatItemData.GetProductionQueueType() == combatItemType)
						{
							items.Add(combatItemData);
							counts.Add(count);
						}
					}
				}
			}
		}

		public void AddDonation(LogicLong avatarId, LogicCombatItemData data, int upgLevel)
		{
			LogicDonationHelper.AddDonation(m_donationContainerList, avatarId, data, upgLevel);
		}

		public int RemoveDonation(LogicLong avatarId, LogicCombatItemData data)
		{
			return LogicDonationHelper.RemoveDonation(m_donationContainerList, avatarId, data);
		}

		public int GetAllianceUnitCount()
		{
			return m_allianceUnits != null ? m_allianceUnits.Size() : 0;
		}

		public LogicUnitSlot GetAllianceUnit(int idx)
		{
			return m_allianceUnits[idx];
		}

		public int GetRequiredAllianceUnitCount()
		{
			return m_requiredAllianceUnits != null ? m_requiredAllianceUnits.Size() : 0;
		}

		public LogicDataSlot GetRequiredAllianceUnit(int idx)
		{
			return m_requiredAllianceUnits[idx];
		}

		public bool IsUnfulfilledRequiredUnit(LogicCombatItemData data, int upgLevel)
		{
			for (int i = 0; i < GetRequiredAllianceUnitCount(); i++)
			{
				if (m_requiredAllianceUnits[i].GetData() == data)
				{
					int count = m_requiredAllianceUnits[i].GetCount();

					if (b_requiredUnitsMaxLevel)
					{
						int maxDonationLevel = data.GetMaxDonationLevel(i_castleLevel);
						return maxDonationLevel <= upgLevel && GetDonateCountAllMinLevel(data, maxDonationLevel) < count;
					}

					return GetDonateCountAllAnyLevel(data) < count;
				}
			}

			return false;
		}

		public bool HasAnyUnfulfilledRequiredUnits()
		{
			for (int i = 0; i < GetRequiredAllianceUnitCount(); i++)
			{
				LogicCombatItemData data = (LogicCombatItemData)m_requiredAllianceUnits[i].GetData();

				int donateCount = b_requiredUnitsMaxLevel
					? GetDonateCountAllMinLevel(data, data.GetMaxDonationLevel(i_castleLevel))
					: GetDonateCountAllAnyLevel(data);

				if (donateCount < m_requiredAllianceUnits[i].GetCount())
				{
					return true;
				}
			}

			return false;
		}

		public int GetXPReward(LogicLong avatarId)
		{
			for (int i = 0; i < m_donationContainerList.Size(); i++)
			{
				if (LogicLong.Equals(m_donationContainerList[i].GetAvatarId(), avatarId))
				{
					return m_donationContainerList[i].GetXPReward();
				}
			}

			return 0;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("DonateStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			i_castleLevel = LogicJSONHelper.GetInt(jsonObject, "castle_level");
			i_castleUsedCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_used");
			i_castleUsedSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_sp_used");
			i_castleUsedSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_siege_used", 0, false);
			i_castleTotalCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_total");
			i_castleTotalSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_sp_total");
			i_castleTotalSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "castle_siege_total", 0, false);

			LogicJSONString messageObject = jsonObject.GetJSONString("message");

			if (messageObject != null)
			{
				s_message = messageObject.GetStringValue();
			}

			LogicJSONArray donationArray = jsonObject.GetJSONArray("donators");

			if (donationArray != null)
			{
				for (int i = 0; i < donationArray.Size(); i++)
				{
					DonationContainer donationContainer = new DonationContainer();
					donationContainer.Load(donationArray.GetJSONObject(i));
					m_donationContainerList.Add(donationContainer);
				}
			}

			LogicJSONArray unitArray = jsonObject.GetJSONArray("units");

			if (unitArray != null)
			{
				m_allianceUnits = new LogicArrayList<LogicUnitSlot>();

				for (int i = 0; i < unitArray.Size(); i++)
				{
					LogicUnitSlot unitSlot = new LogicUnitSlot(null, -1, 0);
					unitSlot.ReadFromJSON(unitArray.GetJSONObject(i));
					m_allianceUnits.Add(unitSlot);
				}
			}

			LogicJSONArray requiredUnitArray = jsonObject.GetJSONArray("required_units");

			if (requiredUnitArray != null)
			{
				m_requiredAllianceUnits = new LogicArrayList<LogicDataSlot>();
				LogicDataSlot.ReadFromJSON(requiredUnitArray, m_requiredAllianceUnits);
			}

			b_requiredUnitsMaxLevel = LogicJSONHelper.GetBool(jsonObject, "required_units_max_level");
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("castle_level", new LogicJSONNumber(i_castleLevel));
			jsonObject.Put("castle_used", new LogicJSONNumber(i_castleUsedCapacity));
			jsonObject.Put("castle_sp_used", new LogicJSONNumber(i_castleUsedSpellCapacity));
			jsonObject.Put("castle_siege_used", new LogicJSONNumber(i_castleUsedSiegeMachineCapacity));
			jsonObject.Put("castle_total", new LogicJSONNumber(i_castleTotalCapacity));
			jsonObject.Put("castle_sp_total", new LogicJSONNumber(i_castleTotalSpellCapacity));
			jsonObject.Put("castle_siege_total", new LogicJSONNumber(i_castleTotalSiegeMachineCapacity));

			if (s_message != null)
			{
				jsonObject.Put("message", new LogicJSONString(s_message));
			}

			LogicJSONArray donationArray = new LogicJSONArray();

			for (int i = 0; i < m_donationContainerList.Size(); i++)
			{
				donationArray.Add(m_donationContainerList[i].Save());
			}

			jsonObject.Put("donators", donationArray);

			if (m_allianceUnits != null)
			{
				LogicJSONArray unitArray = new LogicJSONArray();

				for (int i = 0; i < m_allianceUnits.Size(); i++)
				{
					LogicJSONObject obj = new LogicJSONObject();
					m_allianceUnits[i].WriteToJSON(obj);
					unitArray.Add(obj);
				}

				jsonObject.Put("units", unitArray);
			}

			if (m_requiredAllianceUnits != null)
			{
				jsonObject.Put("required_units", LogicDataSlot.WriteToJSON(m_requiredAllianceUnits, false));
			}

			jsonObject.Put("required_units_max_level", new LogicJSONBoolean(b_requiredUnitsMaxLevel));
		}
	}
}