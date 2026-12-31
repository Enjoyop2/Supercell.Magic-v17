namespace Supercell.Magic.Logic.Unit
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Home;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicArmyLoadout
    {
        public const int TYPE_ACTIVE = 1;
        public const int TYPE_SAVED = 2;
        public const int TYPE_FRIENDLY = 3;
        public const int TYPE_CREATOR = 4;
        public const int TYPE_EVENT = 5;
        public const int TYPE_SUGGESTED = 6;

        private int m_type;
        private string m_customName;

        private readonly LogicArrayList<LogicArmySlot>[] m_slots;

        public LogicArmyLoadout(int type)
        {
            this.m_type = type;
            this.m_customName = string.Empty;
            this.m_slots = new LogicArrayList<LogicArmySlot>[LogicArmySlotType.COUNT];

            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                this.m_slots[i] = new LogicArrayList<LogicArmySlot>();
            }
        }

        public LogicArmyLoadout(LogicArmyLoadout loadout) : this(loadout.m_type)
        {
            this.m_customName = loadout.m_customName;

            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                this.SetSlots(i, loadout.m_slots[i]);
            }
        }

        public static LogicArmyLoadout CreateFrom(LogicCookbookArmyData data)
        {
            if (data == null)
            {
                return null;
            }

            int type = data.GetArmyType() == LogicCookbookArmyData.ARMY_TYPE_CREATOR ? LogicArmyLoadout.TYPE_CREATOR :
                       data.GetArmyType() == LogicCookbookArmyData.ARMY_TYPE_EVENT ? LogicArmyLoadout.TYPE_EVENT : LogicArmyLoadout.TYPE_SUGGESTED;
            LogicArmyLoadout loadout = new LogicArmyLoadout(type);

            if (!ArmyShareUtil.ParseArmyCode(data.GetArmyCode(), loadout))
            {
                return null;
            }

            loadout.m_customName = data.GetArmyName();
            return loadout;
        }

        public int GetLoadoutType()
        {
            return this.m_type;
        }

        public void SetType(int type)
        {
            this.m_type = type;
        }

        public string GetCustomName()
        {
            return this.m_customName;
        }

        public void SetCustomName(string name)
        {
            this.m_customName = name;
        }

        public LogicArrayList<LogicArmySlot> GetSlots(int slotType)
        {
            return this.m_slots[slotType];
        }

        public void SetSlots(int slotType, LogicArrayList<LogicArmySlot> slots)
        {
            this.ClearSlots(slotType);

            for (int i = 0; i < slots.Size(); i++)
            {
                this.m_slots[slotType].Add(slots[i].Clone());
            }
        }

        public void ClearSlots(int slotType)
        {
            this.m_slots[slotType].Clear();
        }

        public int GetSlotsCount(int slotType)
        {
            return this.m_slots[slotType].Size();
        }

        public LogicArmySlot GetSlotAt(int slotType, int index)
        {
            return this.m_slots[slotType][index];
        }

        public LogicClanCastleArmySlot GetClanCastleSlotAt(int index)
        {
            return (LogicClanCastleArmySlot) this.m_slots[LogicArmySlotType.CLAN_CASTLE][index];
        }

        public LogicHeroArmySlot GetHeroSlotAt(int index)
        {
            return (LogicHeroArmySlot) this.m_slots[LogicArmySlotType.HERO][index];
        }

        public int GetStateHash(int slotType)
        {
            LogicArrayList<LogicArmySlot> slots = this.m_slots[slotType];
            uint stateHash = 0;

            for (int i = 0; i < slots.Size(); i++)
            {
                int slotHash = slots[i].GetHashCode();

                slotHash = slotHash != 0 ? slotHash * (i + 1) : i + 14 + slots[i].GetCount() + 71 * slotType;
                stateHash ^= (stateHash << 6) + (stateHash >> 2) - 1640531527 + (uint) slotHash;
            }

            return (int) stateHash;
        }

        public int GetItemIndex(int slotType, LogicCombatItemData data)
        {
            for (int i = 0; i < this.m_slots[slotType].Size(); i++)
            {
                if (this.m_slots[slotType][i].GetCombatItemData() == data)
                {
                    return i;
                }
            }

            return -1;
        }

        public bool TryAddSlot(LogicArmySlot slot)
        {
            if (this.GetItemIndex(slot.GetSlotType(), slot.GetCombatItemData()) != -1)
            {
                return false;
            }

            this.m_slots[slot.GetSlotType()].Add(slot);
            return true;
        }

        public void TryInsertEmptyHeroSlots(int index)
        {
            while (this.m_slots[LogicArmySlotType.HERO].Size() <= index)
            {
                this.m_slots[LogicArmySlotType.HERO].Add(new LogicHeroArmySlot());
            }
        }

        public bool TryChangeCount(int slotType, int index, int delta)
        {
            if (index < 0 || index >= this.m_slots[slotType].Size())
            {
                return false;
            }

            LogicArmySlot slot = this.m_slots[slotType][index];

            if (!slot.TrySetCount(slot.GetCount() + delta))
            {
                return false;
            }

            if (slot.GetCount() <= 0)
            {
                this.m_slots[slotType].Remove(index);
            }

            return true;
        }

        public void ReorderSlot(int slotType, int fromIndex, int toIndex)
        {
            LogicArmySlot slot = this.m_slots[slotType][fromIndex];

            this.m_slots[slotType].Remove(fromIndex);
            this.m_slots[slotType].Add(toIndex, slot);
        }

        public void SwapSlots(int slotType, int index1, int index2)
        {
            LogicArmySlot slot = this.m_slots[slotType][index1];

            this.m_slots[slotType][index1] = this.m_slots[slotType][index2];
            this.m_slots[slotType][index2] = slot;
        }

        public int GetSlotsFilledCapacity(int slotType, LogicAvatar avatar)
        {
            int capacity = 0;

            for (int i = 0; i < this.m_slots[slotType].Size(); i++)
            {
                LogicArmySlot slot = this.m_slots[slotType][i];
                LogicCombatItemData data = slot.GetCombatItemData();
                int upgradeLevel = avatar != null && slotType != LogicArmySlotType.CLAN_CASTLE ? avatar.GetUnitUpgradeLevel(data) : 0;

                capacity += LogicGamePlayUtil.GetHousingSpace(data, upgradeLevel) * slot.GetCount();
            }

            return capacity;
        }

        public int GetSlotsItemCount(int slotType, LogicCombatItemData data)
        {
            int count = 0;

            for (int i = 0; i < this.m_slots[slotType].Size(); i++)
            {
                if (this.m_slots[slotType][i].GetCombatItemData() == data)
                {
                    count += this.m_slots[slotType][i].GetCount();
                }
            }

            return count;
        }

        public int GetCCFilledCapacity(int queueType)
        {
            LogicArrayList<LogicArmySlot> slots = this.m_slots[LogicArmySlotType.CLAN_CASTLE];
            int capacity = 0;

            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetCombatItemData().GetProductionQueueType() == queueType)
                {
                    capacity += slots[i].GetCombatItemData().GetHousingSpace() * slots[i].GetCount();
                }
            }

            return capacity;
        }

        public bool IsEmpty()
        {
            for (int i = 0; i < LogicArmySlotType.HERO; i++)
            {
                if (this.m_slots[i].Size() > 0)
                {
                    return false;
                }
            }

            for (int i = 0; i < this.m_slots[LogicArmySlotType.HERO].Size(); i++)
            {
                if (this.m_slots[LogicArmySlotType.HERO][i].GetCombatItemData() != null)
                {
                    return false;
                }
            }

            return true;
        }

        public int GetCanAddItemCount(int slotType, LogicCombatItemData data, LogicLevel level)
        {
            if (data.IsEnableByCalendar() && level.GetCalendar().IsCombatItemLockedByCalendarEvent(data, level))
            {
                return -6;
            }

            if (data.IsEnableByCalendar() && !level.GetCalendar().IsProductionEnabled(data))
            {
                return -7;
            }

            int unlockByTownHall = data.GetUnlockByTownHall();

            if (unlockByTownHall >= 0)
            {
                if (level.GetTownHallLevel(data.GetVillageType()) < unlockByTownHall)
                {
                    return -5;
                }
            }
            else if (!LogicArmySlotType.IsDonation(slotType) && !LogicSaveFriendlyArmyCommand.IsUnlocked(level, data))
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int queueType = data.GetProductionQueueType();
            int freeCapacity;
            int housingSpace;

            if (LogicArmySlotType.IsDonation(slotType))
            {
                if (data.DisallowDonation(0, playerAvatar.GetAllianceCastleLevel()))
                {
                    return -4;
                }

                freeCapacity = playerAvatar.GetAllianceCastleTotalCapacity(queueType) - this.GetCCFilledCapacity(queueType);
                housingSpace = data.GetHousingSpace();
            }
            else
            {
                LogicDataTable licenceTable = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
                int licenceCount = 0;

                for (int i = 0; i < licenceTable.GetItemCount(); i++)
                {
                    LogicSuperLicenceData licence = (LogicSuperLicenceData) licenceTable.GetItemAt(i);
                    LogicCombatItemData replacement = licence.GetReplacement();

                    if (replacement.IsEnabledByEvent(playerAvatar))
                    {
                        continue;
                    }

                    if (replacement == data)
                    {
                        if (playerAvatar.GetTownHallLevel() < LogicDataTables.GetGlobals().GetMinTownHallLevelForSuperLicences() ||
                            playerAvatar.GetUnitUpgradeLevel(licence.GetOriginal()) < licence.GetMinOriginalLevel())
                        {
                            return -1;
                        }

                        licenceCount += 1;
                    }
                    else if (this.GetSlotsItemCount(LogicArmySlotType.GetUnitSlotType(replacement.GetProductionQueueType()), replacement) > 0)
                    {
                        licenceCount += 1;
                    }
                }

                if (licenceCount > LogicSuperLicencesManager.GetMaxActiveLicences(playerAvatar.GetTownHallLevel()))
                {
                    return -2;
                }

                freeCapacity = level.GetComponentManagerById(0).GetTotalMaxHousing(queueType) - this.GetSlotsFilledCapacity(slotType, playerAvatar);
                housingSpace = LogicGamePlayUtil.GetHousingSpace(data, playerAvatar.GetUnitUpgradeLevel(data));
            }

            return LogicMath.Max(0, freeCapacity / housingSpace);
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteStringReference(this.m_customName);
            encoder.WriteVInt(this.m_type);

            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                LogicArrayList<LogicArmySlot> slots = this.m_slots[i];

                int count = 0;

                for (int j = 0; j < slots.Size(); j++)
                {
                    count += slots[j].GetCombatItemData() != null ? 1 : 0;
                }

                encoder.WriteShort((short) count);

                for (int j = 0; j < slots.Size(); j++)
                {
                    if (slots[j].GetCombatItemData() != null)
                    {
                        slots[j].Encode(encoder);
                    }
                }
            }
        }

        public void Decode(ByteStream stream)
        {
            this.m_customName = stream.ReadStringReference(64);
            this.m_type = stream.ReadVInt();

            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                for (int j = 0, count = stream.ReadShort(); j < count; j++)
                {
                    LogicArmySlot slot = LogicArmySlot.Create(i);
                    slot.Decode(stream);
                    this.TryAddSlot(slot);
                }
            }
        }

        public void Load(LogicJSONObject jsonObject)
        {
            this.m_type = LogicJSONHelper.GetInt(jsonObject, "m_type", 0);
            this.m_customName = LogicJSONHelper.GetString(jsonObject, "m_customName", string.Empty, false);

            if (this.m_customName.Length == 0)
            {
                this.m_customName = LogicJSONHelper.GetString(jsonObject, "m_name", string.Empty, false);
            }

            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                this.m_slots[i].Clear();
            }

            LogicJSONArray typeArray = jsonObject.GetJSONArray("slots_by_type");

            for (int i = 0; typeArray != null && i < LogicMath.Min(typeArray.Size(), LogicArmySlotType.COUNT); i++)
            {
                LogicJSONArray slotArray = typeArray.GetJSONArray(i);

                for (int j = 0; slotArray != null && j < slotArray.Size(); j++)
                {
                    LogicArmySlot slot = LogicArmySlot.TryCreateFromJSON(i, slotArray.GetJSONObject(j));

                    if (slot != null)
                    {
                        this.m_slots[i].Add(slot);
                    }
                }
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("m_type", new LogicJSONNumber(this.m_type));
            jsonObject.Put("m_customName", new LogicJSONString(this.m_customName));

            LogicJSONArray typeArray = new LogicJSONArray(LogicArmySlotType.COUNT);

            for (int i = 0; i < LogicArmySlotType.COUNT; i++)
            {
                LogicJSONArray slotArray = new LogicJSONArray(this.m_slots[i].Size());

                for (int j = 0; j < this.m_slots[i].Size(); j++)
                {
                    slotArray.Add(this.m_slots[i][j].Save());
                }

                typeArray.Add(slotArray);
            }

            jsonObject.Put("slots_by_type", typeArray);
            return jsonObject;
        }
    }
}
