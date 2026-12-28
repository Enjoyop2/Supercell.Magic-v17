namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Avatar.Change;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    public abstract class LogicAvatar
    {
        public const int ACCOUNT_BOUND_SUPERCELL_ID = 16;
        public const int ACCOUNT_BOUND_LOST_SUPERCELL_ID = 32;

        protected LogicAvatarChangeListener m_listener;

        protected int m_townHallLevel;
        protected int m_townHallLevelVillage2;
        protected int m_allianceCastleLevel;
        protected int m_allianceCastleTotalCapacity;
        protected int m_allianceCastleUsedCapacity;
        protected int m_allianceCastleTotalSpellCapacity;
        protected int m_allianceCastleUsedSpellCapacity;

        protected LogicLevel m_level;

        protected LogicArrayList<LogicDataSlot> m_resourceCount;
        protected LogicArrayList<LogicDataSlot> m_resourceCap;
        protected LogicArrayList<LogicDataSlot> m_heroRegenTime;
        protected LogicArrayList<LogicDataSlot> m_heroState;
        protected LogicArrayList<LogicDataSlot> m_heroMode;
        protected LogicArrayList<LogicDataSlot> m_unitCountVillage2;
        protected LogicArrayList<LogicDataSlot> m_unitCountNewVillage2;
        protected LogicArrayList<LogicDataSlot> m_achievementProgress;
        protected LogicArrayList<LogicDataSlot> m_lootedNpcGold;
        protected LogicArrayList<LogicDataSlot> m_lootedNpcElixir;
        protected LogicArrayList<LogicDataSlot> m_npcStars;
        protected LogicArrayList<int> m_variables;
        protected LogicArrayList<LogicDataSlot> m_previousArmy;
        protected LogicArrayList<LogicDataSlot> m_friendlyArmy;
        protected LogicArrayList<LogicDataSlot> m_capitalFriendlyArmy;
        protected LogicArrayList<LogicDataSlot> m_unitCounterForEvent;

        protected LogicArrayList<LogicDataSlot>[] m_combatItemCount;
        protected LogicArrayList<LogicDataSlot>[] m_combatItemUpgrade;

        protected LogicArrayList<LogicUnitSlot> m_allianceUnitCount;

        protected LogicArrayList<LogicData> m_achievementRewardClaimed;
        protected LogicBitList m_completedMissions;

        protected int m_allianceCastleTotalSiegeMachineCapacity;
        protected int m_allianceCastleUsedSiegeMachineCapacity;
        protected int m_laboratoryLevel;
        protected int m_laboratoryLevelVillage2;
        protected int m_petShopLevel;
        protected int m_recoveryBuildingLevel;
        protected int m_barrackLevel;
        protected int m_darkBarrackLevel;
        protected int m_spellFactoryLevel;
        protected int m_darkSpellFactoryLevel;
        protected int m_workshopLevel;
        protected int m_blacksmithLevel;
        protected int m_heroTavernLevel;
        protected LogicArrayList<LogicDataSlot> m_heroRegenTimeSecondary;
        protected LogicArrayList<LogicDataSlot> m_lootedNpcDarkElixir;
        protected LogicArrayList<LogicDataSlot> m_deployStepDisable;
        protected LogicArrayList<LogicDataSlot> m_previousHeroMode;
        protected LogicArrayList<LogicDataSlot> m_freeUnitCount;
        protected LogicArrayList<LogicDataSlot> m_boosterCount;
        protected LogicArrayList<LogicDataSlot> m_selectedSkin;
        protected LogicArrayList<LogicDataSlot> m_characterItemUpgrade;
        protected LogicArrayList<LogicDataSlot> m_characterItemEquippedSlot;
        protected LogicArrayList<LogicDataSlot> m_characterItemInteractionState;
        protected LogicArrayList<LogicData> m_homeVillageHeroLineUp;
        protected int m_numHeroSlots;
        protected LogicArrayList<LogicData> m_ownedBuildingParts;
        protected LogicArrayList<LogicData> m_characterItemClaimed;
        protected LogicArrayList<LogicDataPair> m_selectedPet;
        protected LogicArrayList<LogicDataPair> m_builderBaseChangedUnitSlots;
        protected LogicArrayList<LogicDataPair> m_characterItemEquippedCharacter;
        protected LogicBitList m_completedCapitalMissions;
        protected LogicArrayList<LogicBuilderBaseUnitSlot> m_builderBaseUnitSlots;
        protected LogicArrayList<LogicUnitSlot> m_battleAllianceUnitCount;
        protected LogicArrayList<LogicUnitSlot> m_friendlyAllianceUnitCount;
        protected LogicHeroData m_selectedBuilderBaseHero;
        protected LogicData m_upgradingPet;
        protected bool m_consumableMaxOutTroops;
        protected bool m_consumableMaxOutSpells;
        protected int m_starBonusMultiplier;
        protected bool m_consumableMaxOutHeroes;
        protected bool m_consumableMaxOutPets;
        protected bool m_consumableMaxOutEquipment;
        protected bool m_allowDirectHeroControlWhenAttacked;
        // The boosts that run on a timer. They are not saved: LogicLevel switches them on again while there is time left.
        // The second one has no name in Game.i64 but the replay key "booster_hp".
        protected bool m_maxedOutArmy;
        protected bool m_boosterHp;

        public LogicAvatar()
        {
            this.m_allianceCastleLevel = -1;
            this.m_petShopLevel = -1;
            this.m_recoveryBuildingLevel = -1;
            this.m_barrackLevel = -1;
            this.m_darkBarrackLevel = -1;
            this.m_spellFactoryLevel = -1;
            this.m_darkSpellFactoryLevel = -1;
            this.m_workshopLevel = -1;
            this.m_blacksmithLevel = -1;
            this.m_heroTavernLevel = -1;
        }

        public virtual void InitBase()
        {
            this.m_listener = new LogicAvatarChangeListener();
            this.m_resourceCount = new LogicArrayList<LogicDataSlot>();
            this.m_resourceCap = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemCount = new LogicArrayList<LogicDataSlot>[5];
            this.m_combatItemUpgrade = new LogicArrayList<LogicDataSlot>[5];
            this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL] = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL] = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO] = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE] = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE] = new LogicArrayList<LogicDataSlot>();
            this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET] = new LogicArrayList<LogicDataSlot>();
            this.m_heroRegenTime = new LogicArrayList<LogicDataSlot>();
            this.m_heroState = new LogicArrayList<LogicDataSlot>();
            this.m_heroMode = new LogicArrayList<LogicDataSlot>();
            this.m_unitCountVillage2 = new LogicArrayList<LogicDataSlot>();
            this.m_unitCountNewVillage2 = new LogicArrayList<LogicDataSlot>();
            this.m_achievementProgress = new LogicArrayList<LogicDataSlot>();
            this.m_lootedNpcGold = new LogicArrayList<LogicDataSlot>();
            this.m_lootedNpcElixir = new LogicArrayList<LogicDataSlot>();
            this.m_npcStars = new LogicArrayList<LogicDataSlot>();
            this.m_previousArmy = new LogicArrayList<LogicDataSlot>();
            this.m_friendlyArmy = new LogicArrayList<LogicDataSlot>();
            this.m_capitalFriendlyArmy = new LogicArrayList<LogicDataSlot>();
            this.m_unitCounterForEvent = new LogicArrayList<LogicDataSlot>();
            this.m_allianceUnitCount = new LogicArrayList<LogicUnitSlot>();
            this.m_achievementRewardClaimed = new LogicArrayList<LogicData>();
            this.m_completedMissions = new LogicBitList(LogicDataTables.GetTable(LogicDataType.MISSION).GetItemCount());
            this.m_heroRegenTimeSecondary = new LogicArrayList<LogicDataSlot>();
            this.m_lootedNpcDarkElixir = new LogicArrayList<LogicDataSlot>();
            this.m_deployStepDisable = new LogicArrayList<LogicDataSlot>();
            this.m_previousHeroMode = new LogicArrayList<LogicDataSlot>();
            this.m_freeUnitCount = new LogicArrayList<LogicDataSlot>();
            this.m_boosterCount = new LogicArrayList<LogicDataSlot>();
            this.m_selectedSkin = new LogicArrayList<LogicDataSlot>();
            this.m_characterItemUpgrade = new LogicArrayList<LogicDataSlot>();
            this.m_characterItemEquippedSlot = new LogicArrayList<LogicDataSlot>();
            this.m_characterItemInteractionState = new LogicArrayList<LogicDataSlot>();
            this.m_homeVillageHeroLineUp = new LogicArrayList<LogicData>();
            this.m_ownedBuildingParts = new LogicArrayList<LogicData>();
            this.m_characterItemClaimed = new LogicArrayList<LogicData>();
            this.m_selectedPet = new LogicArrayList<LogicDataPair>();
            this.m_builderBaseChangedUnitSlots = new LogicArrayList<LogicDataPair>();
            this.m_characterItemEquippedCharacter = new LogicArrayList<LogicDataPair>();
            this.m_completedCapitalMissions = new LogicBitList(LogicDataTables.GetTable(LogicDataType.CAPITAL_MISSION).GetItemCount());
            this.m_builderBaseUnitSlots = new LogicArrayList<LogicBuilderBaseUnitSlot>();
            this.m_battleAllianceUnitCount = new LogicArrayList<LogicUnitSlot>();
            this.m_friendlyAllianceUnitCount = new LogicArrayList<LogicUnitSlot>();

            LogicDataTable variableTable = LogicDataTables.GetTable(LogicDataType.VARIABLE);
            this.m_variables = new LogicArrayList<int>(variableTable.GetItemCount());

            for (int i = 0; i < variableTable.GetItemCount(); i++)
            {
                this.m_variables.Add(((LogicVariableData) variableTable.GetItemAt(i)).GetDefaultValue());
            }
        }

        public virtual void Destruct()
        {
            if (this.m_listener != null)
            {
                this.m_listener.Destruct();
                this.m_listener = null;
            }

            if (this.m_resourceCap != null)
            {
                this.ClearDataSlotArray(this.m_resourceCap);
                this.m_resourceCap = null;
            }

            if (this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] != null)
            {
                this.ClearDataSlotArray(this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER]);
                this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] = null;
            }

            if (this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL] != null)
            {
                this.ClearDataSlotArray(this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL]);
                this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL] = null;
            }

            if (this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] != null)
            {
                this.ClearDataSlotArray(this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER]);
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] = null;
            }

            if (this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL] != null)
            {
                this.ClearDataSlotArray(this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL]);
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL] = null;
            }

            if (this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO] != null)
            {
                this.ClearDataSlotArray(this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO]);
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO] = null;
            }

            if (this.m_heroRegenTime != null)
            {
                this.ClearDataSlotArray(this.m_heroRegenTime);
                this.m_heroRegenTime = null;
            }

            if (this.m_heroState != null)
            {
                this.ClearDataSlotArray(this.m_heroState);
                this.m_heroState = null;
            }

            if (this.m_allianceUnitCount != null)
            {
                this.ClearUnitSlotArray(this.m_allianceUnitCount);
                this.m_allianceUnitCount = null;
            }

            if (this.m_achievementProgress != null)
            {
                this.ClearDataSlotArray(this.m_achievementProgress);
                this.m_achievementProgress = null;
            }

            if (this.m_npcStars != null)
            {
                this.ClearDataSlotArray(this.m_npcStars);
                this.m_npcStars = null;
            }

            if (this.m_lootedNpcGold != null)
            {
                this.ClearDataSlotArray(this.m_lootedNpcGold);
                this.m_lootedNpcGold = null;
            }

            if (this.m_lootedNpcElixir != null)
            {
                this.ClearDataSlotArray(this.m_lootedNpcElixir);
                this.m_lootedNpcElixir = null;
            }

            if (this.m_heroMode != null)
            {
                this.ClearDataSlotArray(this.m_heroMode);
                this.m_heroMode = null;
            }

            this.m_variables = null;

            if (this.m_previousArmy != null)
            {
                this.ClearDataSlotArray(this.m_previousArmy);
                this.m_previousArmy = null;
            }

            if (this.m_friendlyArmy != null)
            {
                this.ClearDataSlotArray(this.m_friendlyArmy);
                this.m_friendlyArmy = null;
            }

            if (this.m_capitalFriendlyArmy != null)
            {
                this.ClearDataSlotArray(this.m_capitalFriendlyArmy);
                this.m_capitalFriendlyArmy = null;
            }

            if (this.m_unitCounterForEvent != null)
            {
                this.ClearDataSlotArray(this.m_unitCounterForEvent);
                this.m_unitCounterForEvent = null;
            }

            if (this.m_unitCountVillage2 != null)
            {
                this.ClearDataSlotArray(this.m_unitCountVillage2);
                this.m_unitCountVillage2 = null;
            }

            if (this.m_unitCountNewVillage2 != null)
            {
                this.ClearDataSlotArray(this.m_unitCountNewVillage2);
                this.m_unitCountNewVillage2 = null;
            }
        }

        public LogicAvatarChangeListener GetChangeListener()
        {
            return this.m_listener;
        }

        public void SetChangeListener(LogicAvatarChangeListener listener)
        {
            this.m_listener = listener;
        }

        public LogicLevel GetLevel()
        {
            return this.m_level;
        }

        public void SetLevel(LogicLevel level)
        {
            this.m_level = level;
        }

        public virtual bool IsClientAvatar()
        {
            return false;
        }

        public virtual bool IsNpcAvatar()
        {
            return false;
        }

        public virtual void GetChecksum(ChecksumHelper checksumHelper)
        {
            // v17.360.13 LogicAvatar::getChecksum (0x100744b08).
            checksumHelper.StartObject("LogicAvatar");
            checksumHelper.StartArray("m_pResourceCount");
            for (int i = 0; i < this.m_resourceCount.Size(); i++)
                this.m_resourceCount[i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pResourceCap");
            for (int i = 0; i < this.m_resourceCap.Size(); i++)
                this.m_resourceCap[i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemCount 0");
            for (int i = 0; i < this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER].Size(); i++)
                this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemUpgrade 0");
            for (int i = 0; i < this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER].Size(); i++)
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemCount 1");
            for (int i = 0; i < this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL].Size(); i++)
                this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemUpgrade 1");
            for (int i = 0; i < this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL].Size(); i++)
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemUpgrade 2");
            for (int i = 0; i < this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO].Size(); i++)
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemCount 3");
            for (int i = 0; i < this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE].Size(); i++)
                this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemUpgrade 3");
            for (int i = 0; i < this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE].Size(); i++)
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pCombatItemUpgrade 4");
            for (int i = 0; i < this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET].Size(); i++)
                this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET][i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();

            checksumHelper.StartArray("m_pHomeVillageHeroLineUp");
            for (int i = 0; i < this.m_homeVillageHeroLineUp.Size(); i++)
                checksumHelper.WriteValue($"m_pHomeVillageHeroLineUp {i}", this.m_homeVillageHeroLineUp[i].GetGlobalID());
            checksumHelper.EndArray();

            checksumHelper.StartArray("m_pAllianceUnitCount");
            for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
                this.m_allianceUnitCount[i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();

            checksumHelper.StartArray("m_builderBaseUnitSlots");
            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
                this.m_builderBaseUnitSlots[i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();
            checksumHelper.StartArray("m_pBoosterCount");
            for (int i = 0; i < this.m_boosterCount.Size(); i++)
                this.m_boosterCount[i].GetChecksum(checksumHelper);
            checksumHelper.EndArray();

            checksumHelper.WriteValue("m_townHallLevel", this.m_townHallLevel);
            checksumHelper.WriteValue("m_townHallLevelVillage2", this.m_townHallLevelVillage2);
            checksumHelper.WriteValue("m_laboratoryLevel", this.m_laboratoryLevel);
            checksumHelper.WriteValue("m_laboratoryLevelVillage2", this.m_laboratoryLevelVillage2);
            checksumHelper.WriteValue("m_petShopLevel", this.m_petShopLevel);
            checksumHelper.WriteValue("m_recoveryBuildingLevel", this.m_recoveryBuildingLevel);
            checksumHelper.WriteValue("m_barrackLevel", this.m_barrackLevel);
            checksumHelper.WriteValue("m_darkBarrackLevel", this.m_darkBarrackLevel);
            checksumHelper.WriteValue("m_spellFactoryLevel", this.m_spellFactoryLevel);
            checksumHelper.WriteValue("m_darkSpellFactoryLevel", this.m_darkSpellFactoryLevel);
            checksumHelper.WriteValue("m_workshopLevel", this.m_workshopLevel);
            checksumHelper.WriteValue("m_blacksmithLevel", this.m_blacksmithLevel);
            checksumHelper.WriteValue("m_heroTavernLevel", this.m_heroTavernLevel);

            if (!this.IsNpcAvatar())
            {
                checksumHelper.StartArray("m_pCharacterItemClaimed");
                for (int i = 0; i < this.m_characterItemClaimed.Size(); i++)
                    checksumHelper.WriteValue("itemID", this.m_characterItemClaimed[i].GetGlobalID());
                checksumHelper.EndArray();

                checksumHelper.StartArray("m_pCharacterItemUpgrade");
                for (int i = 0; i < this.m_characterItemUpgrade.Size(); i++)
                    this.m_characterItemUpgrade[i].GetChecksum(checksumHelper);
                checksumHelper.EndArray();
                checksumHelper.StartArray("m_pCharacterItemEquippedCharacter");
                for (int i = 0; i < this.m_characterItemEquippedCharacter.Size(); i++)
                    this.m_characterItemEquippedCharacter[i].GetChecksum(checksumHelper);
                checksumHelper.EndArray();

                checksumHelper.StartArray("m_pCharacterItemEquippedSlot");
                for (int i = 0; i < this.m_characterItemEquippedSlot.Size(); i++)
                    this.m_characterItemEquippedSlot[i].GetChecksum(checksumHelper);
                checksumHelper.EndArray();
                checksumHelper.StartArray("m_pCharacterItemInteractionState");
                for (int i = 0; i < this.m_characterItemInteractionState.Size(); i++)
                    this.m_characterItemInteractionState[i].GetChecksum(checksumHelper);
                checksumHelper.EndArray();
            }

            checksumHelper.EndObject();
        }

        /// <summary>Changes a count within its limits. Returns the change that fitted.</summary>
        public int CommodityCountChangeHelper(int commodityType, LogicData data, int count, bool ignoreCap = false)
        {
            switch (data.GetDataType())
            {
                case LogicDataType.RESOURCE:
                {
                    switch (commodityType)
                    {
                        case 0:
                        {
                            int resourceCount = this.GetResourceCount((LogicResourceData) data);
                            int newResourceCount = LogicMath.Max(resourceCount + count, 0);

                            if (data == LogicDataTables.GetMedalsData())
                            {
                                int maxMedals = LogicDataTables.GetGlobals().GetMaxMedals();

                                if (newResourceCount > maxMedals)
                                {
                                    this.HandleOverflowMedals(newResourceCount - maxMedals);
                                    newResourceCount = maxMedals;
                                }
                            }
                            else if (data == LogicDataTables.GetCapitalRewardData())
                            {
                                int maxCapitalReward = LogicDataTables.GetGlobals().GetMaxCapitalReward();

                                if (newResourceCount > maxCapitalReward)
                                {
                                    this.HandleOverflowCapitalReward(newResourceCount - maxCapitalReward);
                                    newResourceCount = maxCapitalReward;
                                }
                            }
                            else if (count > 0)
                            {
                                int resourceCap = int.MaxValue;

                                if (data == LogicDataTables.GetEventTokenData())
                                {
                                    resourceCap = LogicDataTables.GetGlobals().GetProgressTrackEventTokenMaxAmount();
                                }
                                else if (data == LogicDataTables.GetSourElixirData())
                                {
                                    resourceCap = LogicDataTables.GetGlobals().GetProgressTrackEventResourceMaxAmount();
                                }
                                else if (!ignoreCap && !((LogicResourceData) data).IsUncapped())
                                {
                                    resourceCap = this.GetResourceCap((LogicResourceData) data);
                                }

                                if (resourceCount >= resourceCap)
                                {
                                    return 0;
                                }

                                newResourceCount = LogicMath.Min(newResourceCount, resourceCap);
                            }

                            this.SetResourceCount((LogicResourceData) data, newResourceCount);
                            this.m_listener.CommodityCountChanged(0, data, newResourceCount);
                            return newResourceCount - resourceCount;
                        }
                        case 1:
                        {
                            int newCount = this.GetResourceCap((LogicResourceData) data) + count;

                            this.SetResourceCap((LogicResourceData) data, newCount);
                            this.m_listener.CommodityCountChanged(1, data, newCount);
                            break;
                        }
                    }

                    break;
                }

                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                case LogicDataType.PET:
                case LogicDataType.CAPITAL_CHARACTER:
                case LogicDataType.CAPITAL_SPELL:
                    switch (commodityType)
                    {
                        case 0:
                        {
                            int currentCount = this.GetUnitCount((LogicCombatItemData) data);
                            int newCount = LogicMath.Max(currentCount + count, 0);

                            this.SetUnitCount((LogicCombatItemData) data, newCount);
                            this.m_listener.CommodityCountChanged(0, data, newCount);
                            return newCount - currentCount;
                        }
                        case 1:
                        {
                            LogicCombatItemData combatItemData = (LogicCombatItemData) data;

                            int currentCount = this.GetUnitUpgradeLevel((LogicCombatItemData) data);
                            int newCount = LogicMath.Clamp(currentCount + count, 0, combatItemData.GetUpgradeLevelCount() - 1);

                            this.SetUnitUpgradeLevel((LogicCombatItemData) data, newCount);
                            this.m_listener.CommodityCountChanged(1, data, newCount);
                            return newCount - currentCount;
                        }
                        case 2:
                        case 10:
                        case 11:
                        {
                            int presetType = commodityType == 2 ? 0 : commodityType - 9;
                            int newCount = LogicMath.Max(this.GetPresetUnitCount((LogicCombatItemData) data, presetType) + count, 0);

                            this.SetPresetUnitCount((LogicCombatItemData) data, presetType, newCount);
                            this.m_listener.CommodityCountChanged(commodityType, data, newCount);
                            break;
                        }
                        case 7:
                        {
                            int currentCount = this.GetUnitCountVillage2((LogicCombatItemData) data);
                            int newCount = LogicMath.Max(currentCount + count, 0);

                            this.SetUnitCountVillage2((LogicCombatItemData) data, newCount);
                            this.m_listener.CommodityCountChanged(7, data, newCount);
                            return newCount - currentCount;
                        }
                        case 8:
                        {
                            int currentCount = this.GetUnitCountNewVillage2((LogicCombatItemData) data);
                            int newCount = LogicMath.Max(currentCount + count, 0);

                            this.SetUnitCountNewVillage2((LogicCombatItemData) data, newCount);
                            this.m_listener.CommodityCountChanged(8, data, newCount);
                            return newCount - currentCount;
                        }
                        case 9:
                        {
                            int currentCount = this.GetFreeUnitCount(data);
                            int newCount = LogicMath.Max(currentCount + count, 0);

                            this.SetFreeUnitCount(data, newCount);
                            this.m_listener.CommodityCountChanged(9, data, newCount);
                            return newCount - currentCount;
                        }
                    }

                    break;

                case LogicDataType.BOOSTER:
                    if (commodityType == 0)
                    {
                        LogicBoosterData boosterData = (LogicBoosterData) data;

                        int boosterCount = this.GetBoosterCount(boosterData);
                        int newBoosterCount = LogicMath.Max(boosterCount + count, 0);

                        if (count > 0 && !ignoreCap)
                        {
                            newBoosterCount = LogicMath.Min(newBoosterCount, boosterData.GetMaxItems());

                            if (newBoosterCount <= boosterCount)
                            {
                                return 0;
                            }
                        }

                        this.SetBoosterCount(boosterData, newBoosterCount);

                        if (newBoosterCount < boosterCount)
                        {
                            this.m_level?.GetIntermediateStorageManager().UseFromIntermediateStorage(
                                data, boosterCount - newBoosterCount, newBoosterCount > boosterData.GetMaxItems());
                        }

                        this.m_listener.CommodityCountChanged(0, data, this.GetBoosterCount(boosterData));
                        return newBoosterCount - boosterCount;
                    }

                    break;

                case LogicDataType.BUILDING_PART:
                    if (commodityType == 0)
                    {
                        LogicBuildingPartData buildingPartData = (LogicBuildingPartData) data;

                        bool wasOwned = this.IsBuildingPartOwned(buildingPartData);
                        bool owned = count > 0 || count == 0 && wasOwned;

                        this.SetBuildingPartOwned(buildingPartData, owned);
                        this.m_listener.CommodityCountChanged(0, data, owned ? 1 : 0);
                        return wasOwned != owned ? (owned ? 1 : -1) : 0;
                    }

                    break;

                case LogicDataType.CHARACTER_ITEM:
                    if (commodityType == 0)
                    {
                        LogicCharacterItemData characterItemData = (LogicCharacterItemData) data;

                        if (!characterItemData.IsClaimable())
                        {
                            return 0;
                        }

                        bool wasClaimed = this.IsCharacterItemClaimed(characterItemData);
                        bool claimed = count > 0 || count == 0 && wasClaimed;

                        this.SetCharacterItemClaimed(characterItemData, claimed);
                        this.m_listener.CommodityCountChanged(0, data, claimed ? 1 : 0);
                        return wasClaimed != claimed ? (claimed ? 1 : -1) : 0;
                    }

                    if (commodityType == 1)
                    {
                        LogicCharacterItemData characterItemData = (LogicCharacterItemData) data;

                        int currentCount = this.GetCharacterItemUpgradeLevel(characterItemData);
                        int newCount = LogicMath.Clamp(currentCount + count, 0, characterItemData.GetUpgradeLevelCount() - 1);

                        this.SetCharacterItemUpgradeLevel(characterItemData, newCount);
                        this.m_listener.CommodityCountChanged(1, data, newCount);
                        return newCount - currentCount;
                    }

                    if (commodityType == 4)
                    {
                        // v17.360.13 LogicAvatar::commodityCountChangeHelper (0x100740B84).
                        LogicCharacterItemData item = (LogicCharacterItemData) data;
                        int previous = this.GetCharacterItemInteractionState(item);
                        int state = LogicMath.Clamp(previous + count, 0, 2);
                        this.SetCharacterItemInteractionState(item, state);
                        this.m_listener.CommodityCountChanged(4, item, state);
                        return state - previous;
                    }

                    break;

                case LogicDataType.NPC:
                    switch (commodityType)
                    {
                        case 0:
                        {
                            int newCount = this.GetNpcStars((LogicNpcData) data) + count;

                            this.SetNpcStars((LogicNpcData) data, newCount);
                            this.m_listener.CommodityCountChanged(0, data, newCount);
                            break;
                        }
                        case 1:
                        {
                            int newCount = this.GetLootedNpcGold((LogicNpcData) data) + count;

                            this.SetLootedNpcGold((LogicNpcData) data, newCount);
                            this.m_listener.CommodityCountChanged(1, data, newCount);
                            break;
                        }
                        case 2:
                        {
                            int newCount = this.GetLootedNpcElixir((LogicNpcData) data) + count;

                            this.SetLootedNpcElixir((LogicNpcData) data, newCount);
                            this.m_listener.CommodityCountChanged(2, data, newCount);
                            break;
                        }
                        case 3:
                        {
                            int newCount = this.GetLootedNpcDarkElixir((LogicNpcData) data) + count;

                            this.SetLootedNpcDarkElixir((LogicNpcData) data, newCount);
                            this.m_listener.CommodityCountChanged(3, data, newCount);
                            break;
                        }
                    }

                    break;
                case LogicDataType.ACHIEVEMENT:
                    int tmp = LogicMath.Max(this.GetAchievementProgress((LogicAchievementData) data) + count, 0);

                    this.SetAchievementProgress((LogicAchievementData) data, tmp);
                    this.m_listener.CommodityCountChanged(0, data, tmp);
                    break;
                case LogicDataType.HERO:
                    LogicHeroData heroData = (LogicHeroData) data;

                    switch (commodityType)
                    {
                        case 0:
                        {
                            int currentCount = this.GetHeroHealth(heroData);
                            int newCount = LogicMath.Clamp(currentCount + count, 0, heroData.GetFullRegenerationTimeSec(this.GetUnitUpgradeLevel(heroData)));

                            this.SetHeroHealth(heroData, newCount);
                            this.GetChangeListener().CommodityCountChanged(0, data, newCount);
                            return newCount - currentCount;
                        }
                        case 1:
                        {
                            int currentCount = this.GetUnitUpgradeLevel(heroData);
                            int newCount = LogicMath.Clamp(currentCount + count, 0, heroData.GetUpgradeLevelCount() - 1);

                            this.SetUnitUpgradeLevel((LogicCombatItemData) data, newCount);
                            this.m_listener.CommodityCountChanged(1, data, newCount);
                            return newCount - currentCount;
                        }
                    }

                    break;
            }

            return count;
        }

        public void SetCommodityCount(int commodityType, LogicData data, int count)
        {
            switch (data.GetDataType())
            {
                case LogicDataType.RESOURCE:
                    switch (commodityType)
                    {
                        case 0:
                            this.SetResourceCount((LogicResourceData) data, count);
                            break;
                        case 1:
                            this.SetResourceCap((LogicResourceData) data, count);
                            break;
                        default:
                            Debugger.Error("setCommodityCount - Unknown resource commodity");
                            break;
                    }

                    break;
                case LogicDataType.CHARACTER:
                case LogicDataType.SPELL:
                case LogicDataType.PET:
                case LogicDataType.CAPITAL_CHARACTER:
                case LogicDataType.CAPITAL_SPELL:
                    switch (commodityType)
                    {
                        case 0:
                            this.SetUnitCount((LogicCombatItemData) data, count);
                            break;
                        case 1:
                            this.SetUnitUpgradeLevel((LogicCombatItemData) data, count);
                            break;
                        case 2:
                            this.SetPresetUnitCount((LogicCombatItemData) data, 0, count);
                            break;
                        case 3:
                        case 4:
                        case 5:
                            break;
                        case 6:
                            this.SetUnitCounterForEvent((LogicCombatItemData) data, count);
                            break;
                        case 7:
                            this.SetUnitCountVillage2((LogicCombatItemData) data, count);
                            break;
                        case 8:
                            this.SetUnitCountNewVillage2((LogicCombatItemData) data, count);
                            break;
                        case 9:
                            this.SetFreeUnitCount(data, count);
                            break;
                        case 10:
                            this.SetPresetUnitCount((LogicCombatItemData) data, 1, count);
                            break;
                        case 11:
                            this.SetPresetUnitCount((LogicCombatItemData) data, 2, count);
                            break;
                        case 111:
                            this.SetSkin((LogicCharacterData) data, count);
                            break;
                        default:
                            Debugger.Error("setCommodityCount - Unknown resource commodity");
                            break;
                    }

                    break;
                case LogicDataType.BOOSTER:
                    if (commodityType == 0)
                    {
                        this.SetBoosterCount((LogicBoosterData) data, count);
                    }

                    break;

                case LogicDataType.NPC:
                    switch (commodityType)
                    {
                        case 0:
                            this.SetNpcStars((LogicNpcData) data, count);
                            break;
                        case 1:
                            this.SetLootedNpcGold((LogicNpcData) data, count);
                            break;
                        case 2:
                            this.SetLootedNpcElixir((LogicNpcData) data, count);
                            break;
                        case 3:
                            this.SetLootedNpcDarkElixir((LogicNpcData) data, count);
                            break;
                        case 4:
                            this.SetDeployStepDisable((LogicNpcData) data, count);
                            break;
                    }

                    break;
                case LogicDataType.MISSION:
                case LogicDataType.CAPITAL_MISSION:
                    if (commodityType == 0)
                    {
                        this.SetMissionCompleted(data, count != 0);
                    }

                    break;
                case LogicDataType.ACHIEVEMENT:
                    switch (commodityType)
                    {
                        case 0:
                            this.SetAchievementProgress((LogicAchievementData) data, count);
                            break;
                        case 1:
                            this.SetAchievementRewardClaimed((LogicAchievementData) data, count != 0);
                            break;
                    }

                    break;
                case LogicDataType.HERO:
                    switch (commodityType)
                    {
                        case 0:
                            this.SetHeroHealth((LogicHeroData) data, count);
                            break;
                        case 1:
                            this.SetUnitUpgradeLevel((LogicHeroData) data, count);
                            break;
                        case 2:
                            this.SetHeroState((LogicHeroData) data, count);
                            break;
                        case 3:
                            this.SetHeroMode((LogicHeroData) data, count);
                            break;
                        case 4:
                            this.SetHeroRegenerationSecondsLeft((LogicHeroData) data, count, false);
                            break;
                        case 6:
                            this.SetPreviousHeroMode((LogicHeroData) data, count);
                            break;
                        case 9:
                            this.SetFreeUnitCount(data, count);
                            break;
                        case 111:
                            this.SetSkin((LogicHeroData) data, count);
                            break;
                        case 112:
                            this.SetPet((LogicHeroData) data, count);
                            break;
                    }

                    break;
                case LogicDataType.CHARACTER_ITEM:
                    LogicCharacterItemData itemData = (LogicCharacterItemData) data;

                    switch (commodityType)
                    {
                        case 0:
                            this.SetCharacterItemClaimed(itemData, count > 0);
                            break;
                        case 1:
                            this.SetCharacterItemUpgradeLevel(itemData, count);
                            break;
                        case 2:
                            this.SetCharacterItemEquippedCharacter(itemData, count > 0 ? (LogicCharacterData) LogicDataTables.GetDataById(count) : null);
                            break;
                        case 3:
                            this.SetCharacterItemEquippedSlot(itemData, count);
                            break;
                        case 4:
                            LogicDataSlot.SetCount(this.m_characterItemInteractionState, data, count);
                            break;
                    }

                    break;
                case LogicDataType.BUILDING_PART:
                    if (commodityType == 0)
                    {
                        this.SetBuildingPartOwned((LogicBuildingPartData) data, count > 0);
                    }

                    break;
                case LogicDataType.VARIABLE:
                    if (commodityType == 0)
                    {
                        this.SetVariable((LogicVariableData) data, count);
                    }

                    break;
                case LogicDataType.BB_UNIT_SLOT:
                    if (commodityType == 12)
                    {
                        this.SetBuilderBaseChangedUnitSlot(data, count);
                    }

                    break;
            }
        }

        public void ClearDataSlotArray(LogicArrayList<LogicDataSlot> dataSlotArray)
        {
            for (int i = 0; i < dataSlotArray.Size(); i++)
                dataSlotArray[i].Destruct();
            dataSlotArray.Clear();
        }

        public void ClearUnitSlotArray(LogicArrayList<LogicUnitSlot> unitSlotArray)
        {
            for (int i = 0; i < unitSlotArray.Size(); i++)
                unitSlotArray[i].Destruct();
            unitSlotArray.Clear();
        }

        public virtual bool DeliverBuilderBaseAttackReward(int goldCount, int elixirCount, int bonusGoldCount, int bonusElixirCount, int stars, int requiredStars)
        {
            return false;
        }

        public virtual bool DeliverStarBonus(LogicArrayList<LogicDataSlot> resources)
        {
            return false;
        }

        public virtual bool AwardWarLoot(int gold, int elixir, int darkElixir, int commonOre, int rareOre, int epicOre, int arrangedWar, LogicLong warInstanceId)
        {
            return false;
        }

        public virtual bool DeliverWarLoot(LogicLevel level)
        {
            return false;
        }

        public bool GetHasBeenInArrangedWar()
        {
            return this.GetVariableByName("BeenInArrangedWar") != 0;
        }

        public virtual void HandleOverflowMedals(int count)
        {
            // HandleOverflowMedals.
        }

        public virtual void HandleOverflowCapitalReward(int count)
        {
            // HandleOverflowCapitalReward.
        }

        public virtual bool GetHasUnlockedStarBonus()
        {
            return false;
        }

        public virtual void MaxArmyTickSecond()
        {
            // MaxArmyTickSecond.
        }

        public virtual void HeroPotionTickSecond()
        {
            // HeroPotionTickSecond.
        }

        public virtual void StarBonusMultiplierTickSecond()
        {
            // StarBonusMultiplierTickSecond.
        }

        public virtual void BuilderBaseStarBonusTickSecond()
        {
            // BuilderBaseStarBonusTickSecond.
        }

        public virtual void StarBonusTickSecond()
        {
            // StarBonusTickSecond.
        }

        public virtual void FastForwardBuilderBaseStarBonusTimerSeconds(int secs)
        {
            // FastForwardBuilderBaseStarBonusTimerSeconds.
        }

        public virtual void FastForwardStarBonusTimerSeconds(int secs)
        {
            // FastForwardStarBonusTimerSeconds.
        }

        public virtual bool IsInAlliance()
        {
            return false;
        }

        public virtual LogicLong GetAllianceId()
        {
            return 0;
        }

        public virtual int GetAllianceBadgeInfo()
        {
            return 0;
        }

        public virtual LogicAvatarAllianceRole GetAllianceRole()
        {
            return LogicAvatarAllianceRole.MEMBER;
        }

        public virtual string GetAllianceName()
        {
            return null;
        }

        public virtual int GetExpLevel()
        {
            return 1;
        }

        public virtual string GetName()
        {
            return null;
        }

        public bool IsInExpLevelCap()
        {
            return this.GetExpLevel() >= LogicDataTables.GetExperienceLevelCount();
        }

        public bool IsHeroAvailableForAttack(LogicHeroData data)
        {
            if (this.GetHeroState(data) < 2)
            {
                return false;
            }

            if (this.m_homeVillageHeroLineUp.Size() == 0 && this.m_level != null && this.m_level.GetValue1216())
            {
                return true;
            }

            if (data.GetVillageType() == 0 && !this.IsHeroInLineup(data))
            {
                return false;
            }

            return this.HasHeroEnoughHealthForAttack(data);
        }

        public bool HasHeroEnoughHealthForAttack(LogicHeroData data)
        {
            int heroUpgLevel = this.GetUnitUpgradeLevel(data);
            return data.GetHitpoints(heroUpgLevel) == data.GetHeroHitpoints(this.GetHeroHealth(data), heroUpgLevel);
        }

        /// <summary>Only a hero that is on guard (state 3) and healthy defends.</summary>
        public bool IsHeroAvailableForDefense(LogicHeroData data)
        {
            if (this.m_level.GetValue1216() || this.GetHeroState(data) != 3)
            {
                return false;
            }

            int heroUpgLevel = this.GetUnitUpgradeLevel(data);
            return data.HasEnoughHealthForDefence(data.GetHeroHitpoints(this.GetHeroHealth(data), heroUpgLevel), heroUpgLevel);
        }

        public int GetHeroHealth(LogicHeroData data)
        {
            return this.GetHeroRegenerationSecondsLeft(data, true);
        }

        /// <summary>
        ///     Heroes have two recovery times: one for attacking and one for defending. The first one runs out first.
        /// </summary>
        public int GetHeroRegenerationSecondsLeft(LogicHeroData data, bool attack)
        {
            LogicArrayList<LogicDataSlot> slots = attack ? this.m_heroRegenTime : this.m_heroRegenTimeSecondary;

            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() == data)
                {
                    return slots[i].GetCount();
                }
            }

            return 0;
        }

        public void SetHeroRegenerationSecondsLeft(LogicHeroData data, int count, bool attack)
        {
            LogicArrayList<LogicDataSlot> slots = attack ? this.m_heroRegenTime : this.m_heroRegenTimeSecondary;

            for (int i = 0; i < slots.Size(); i++)
            {
                if (slots[i].GetData() == data)
                {
                    slots[i].SetCount(count);
                    return;
                }
            }

            slots.Add(new LogicDataSlot(data, count));
        }

        public void SetHeroToFullHealth(LogicHeroData data, bool defence)
        {
            this.SetHeroRegenerationSecondsLeft(data, 0, true);
            this.GetChangeListener().CommodityCountChanged(0, data, 0);

            if (defence)
            {
                this.SetHeroRegenerationSecondsLeft(data, 0, false);
                this.GetChangeListener().CommodityCountChanged(4, data, 0);
            }
        }

        // LogicAvatar::setHeroToZeroHealth (0x100743f98)
        public void SetHeroToZeroHealth(LogicHeroData data, bool defence)
        {
            int seconds = data.GetSecondsToFullHealth(0, this.GetUnitUpgradeLevel(data), this.m_level.GetLiveGlobalManager().IsArmyLoadoutsEnabled());
            this.SetHeroRegenerationSecondsLeft(data, seconds, true);
            this.GetChangeListener().CommodityCountChanged(0, data, seconds);

            if (defence)
            {
                this.SetHeroRegenerationSecondsLeft(data, seconds, false);
                this.GetChangeListener().CommodityCountChanged(4, data, seconds);
            }
        }

        public void SetHeroHealth(LogicHeroData data, int count)
        {
            this.SetHeroRegenerationSecondsLeft(data, count, true);
        }

        /// <summary>The unlocked heroes defend with full health, whatever the player has set.</summary>
        public void SetSnapShotHeroes()
        {
            for (int i = 0; i < this.m_heroState.Size(); i++)
            {
                if (this.m_heroState[i].GetCount() != 0)
                {
                    this.m_heroState[i].SetCount(3);
                    this.SetHeroHealth((LogicHeroData) this.m_heroState[i].GetData(), 0);
                }
            }
        }

        public bool FastForwardHeroHealth(LogicHeroData data, int secs)
        {
            int remainingSecs = LogicMath.Max(0, secs);
            int attackSecs = this.GetHeroRegenerationSecondsLeft(data, true);
            int newAttackSecs = attackSecs;

            if (attackSecs >= 1)
            {
                newAttackSecs = LogicMath.Max(0, attackSecs - remainingSecs);
                remainingSecs -= attackSecs - newAttackSecs;

                this.SetHeroRegenerationSecondsLeft(data, newAttackSecs, true);
                this.GetChangeListener().CommodityCountChanged(0, data, newAttackSecs);
            }

            int defenceSecs = this.GetHeroRegenerationSecondsLeft(data, false);

            if (newAttackSecs == 0 && defenceSecs >= 1)
            {
                defenceSecs = LogicMath.Max(0, defenceSecs - remainingSecs);

                this.SetHeroRegenerationSecondsLeft(data, defenceSecs, false);
                this.GetChangeListener().CommodityCountChanged(4, data, defenceSecs);
            }

            return attackSecs >= 1 && newAttackSecs == 0;
        }

        public int GetBoosterCount(LogicBoosterData data)
        {
            for (int i = 0; i < this.m_boosterCount.Size(); i++)
            {
                if (this.m_boosterCount[i].GetData() == data)
                {
                    return this.m_boosterCount[i].GetCount();
                }
            }

            return 0;
        }

        public void SetBoosterCount(LogicBoosterData data, int count)
        {
            for (int i = 0; i < this.m_boosterCount.Size(); i++)
            {
                if (this.m_boosterCount[i].GetData() == data)
                {
                    this.m_boosterCount[i].SetCount(count);
                    return;
                }
            }

            this.m_boosterCount.Add(new LogicDataSlot(data, count));
        }

        public int GetFreeUnitCount(LogicData data)
        {
            for (int i = 0; i < this.m_freeUnitCount.Size(); i++)
            {
                if (this.m_freeUnitCount[i].GetData() == data)
                    return this.m_freeUnitCount[i].GetCount();
            }

            return 0;
        }

        public void SetFreeUnitCount(LogicData data, int count)
        {
            int index = -1;

            for (int i = 0; i < this.m_freeUnitCount.Size(); i++)
            {
                if (this.m_freeUnitCount[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                this.m_freeUnitCount[index].SetCount(count);
            }
            else
            {
                this.m_freeUnitCount.Add(new LogicDataSlot(data, count));
            }
        }

        public void SetFreeUnitCount(LogicCombatItemData data, int count, LogicLevel level)
        {
            // LogicAvatar::giveFreeUnitsHelper (0x10073f2c4) applies the percentage before rounding to whole troops.
            int cap = LogicDataTables.GetGlobals().GetFreeHeroHealthCap();
            if (data.GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
            {
                int space = data.GetHousingSpace();
                int housing = level.GetComponentManagerById(data.GetVillageType()).GetTotalMaxHousing(data.GetCombatItemType());
                int allowed = housing * LogicDataTables.GetGlobals().GetFreeUnitHousingCapPercentage() / 100;
                cap = space > 0 ? (space + 2 * allowed) / (2 * space) : 0;
            }
            int currentCount = this.GetFreeUnitCount(data);
            int newCount = LogicMath.Clamp(currentCount + count, 0, cap);

            if (newCount != currentCount)
            {
                this.SetFreeUnitCount(data, newCount);
                this.m_listener.CommodityCountChanged(9, data, newCount);
            }
        }

        public int GetHeroState(LogicHeroData data)
        {
            int index = -1;

            for (int i = 0; i < this.m_heroState.Size(); i++)
            {
                if (this.m_heroState[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                return this.m_heroState[index].GetCount();
            }

            return 0;
        }

        public void SetHeroState(LogicHeroData data, int count)
        {
            int index = -1;

            for (int i = 0; i < this.m_heroState.Size(); i++)
            {
                if (this.m_heroState[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                this.m_heroState[index].SetCount(count);
            }
            else
            {
                this.m_heroState.Add(new LogicDataSlot(data, count));
            }
        }

        public int GetHeroMode(LogicHeroData data)
        {
            int index = -1;

            for (int i = 0; i < this.m_heroMode.Size(); i++)
            {
                if (this.m_heroMode[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                return this.m_heroMode[index].GetCount();
            }

            return 0;
        }

        public void SetHeroMode(LogicHeroData data, int count)
        {
            int index = -1;

            for (int i = 0; i < this.m_heroMode.Size(); i++)
            {
                if (this.m_heroMode[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                this.m_heroMode[index].SetCount(count);
            }
            else
            {
                this.m_heroMode.Add(new LogicDataSlot(data, count));
            }
        }

        /// <summary>Repairs the state of a hero. States: 0 locked, 1 upgrading, 2 asleep, 3 ready. v17.360.13 LogicAvatar::refreshHeroState (0x100744054).</summary>
        public void RefreshHeroState(LogicHeroData data, LogicTimer upgradeTimer, bool unlocked)
        {
            if (this.m_level == null || this.m_level.GetHomeOwnerAvatar() != this)
            {
                return;
            }

            if (unlocked != (this.GetHeroState(data) != 0))
            {
                this.SetHeroState(data, unlocked ? 3 : 0);
                this.GetChangeListener().CommodityCountChanged(2, data, unlocked ? 3 : 0);
            }

            bool upgrading = this.GetHeroState(data) == 1;
            bool usableWhileUpgrading = this.m_level.CanHeroBeUsedWhileUpgrading(data);

            if (unlocked && (upgradeTimer != null ? upgrading == usableWhileUpgrading : upgrading && !usableWhileUpgrading))
            {
                int state = upgradeTimer != null && !usableWhileUpgrading ? 1 : 3;

                this.SetHeroState(data, state);
                this.GetChangeListener().CommodityCountChanged(2, data, state);
            }

            if (data.HasNoDefence())
            {
                if (this.GetHeroState(data) == 3 && !this.m_level.IsInCombatState())
                {
                    this.SetHeroState(data, 2);
                    this.GetChangeListener().CommodityCountChanged(2, data, 2);
                }
            }
            else if (this.GetHeroState(data) == 2 && LogicDataTables.GetGlobals().HeroDefenceAutoHeal())
            {
                this.SetHeroState(data, 3);
                this.GetChangeListener().CommodityCountChanged(2, data, 3);
            }
        }

        public bool IsHeroInLineup(LogicHeroData data)
        {
            return this.m_homeVillageHeroLineUp.IndexOf(data) != -1;
        }

        public void RefreshHeroLineUpFromTavern()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            this.m_homeVillageHeroLineUp.Clear();
            this.m_numHeroSlots = 0;

            LogicHeroTavernComponent heroTavernComponent = this.m_level.GetGameObjectManagerAt(0).GetHeroTavern()?.GetHeroTavernComponent();

            if (heroTavernComponent == null)
            {
                return;
            }

            LogicArrayList<LogicHeroData> attackingLineUp = heroTavernComponent.GetAttackingLineUp();

            for (int i = 0; i < attackingLineUp.Size(); i++)
            {
                if (attackingLineUp[i] != null)
                {
                    this.m_homeVillageHeroLineUp.Add(attackingLineUp[i]);
                }
            }

            this.m_numHeroSlots = heroTavernComponent.GetNumHeroSlots();
        }

        public int GetSpeedUpHealthCost(LogicHeroData data)
        {
            if (!this.IsClientAvatar() || this.GetFreeUnitCount(data) > 0)
            {
                return 0;
            }

            return LogicGamePlayUtil.GetSpeedUpCost((this.m_level.GetCalendar().GetHeroHealTimePercent() * this.GetHeroHealth(data) + 99) / 100, 2, data.GetVillageType());
        }

        public int GetVariable(LogicVariableData data)
        {
            return data != null ? this.GetVariableById(data.GetId()) : 0;
        }

        public int GetVariableById(int id)
        {
            return id >= 0 && id < this.m_variables.Size() ? this.m_variables[id] : 0;
        }

        public void SetVariable(LogicVariableData data, int count)
        {
            if (data != null)
            {
                this.SetVariableById(data.GetId(), count);
            }
        }

        public void SetVariableById(int id, int value)
        {
            if (id < 0 || id >= this.m_variables.Size())
            {
                Debugger.Warning(string.Format("Variable with id {0} is not initialized (value={1})", id, value));
            }
            else if (this.m_variables[id] != value)
            {
                this.m_variables[id] = value;
                this.m_listener.CommodityCountChanged(0, LogicDataTables.GetTable(LogicDataType.VARIABLE).GetItemAt(id), value);
            }
        }

        public int GetVariableByName(string name)
        {
            LogicVariableData data = LogicDataTables.GetVariableByName(name, null);

            if (data == null)
            {
                Debugger.Error("getVariableByName() Invalid Name " + name);
            }

            return this.GetVariable(data);
        }

        public void SetVariableByName(string name, int value)
        {
            LogicVariableData data = LogicDataTables.GetVariableByName(name, null);

            if (data == null)
            {
                Debugger.Error("setVariableByName() Invalid Name " + name);
            }

            this.SetVariable(data, value);
        }

        public int GetVillageToGoTo()
        {
            return this.GetVariableByName("VillageToGoTo");
        }

        public void SetAccountBoundFlags(int flags)
        {
            this.SetVariableByName("AccountBound", flags);
        }

        public int GetVillage2BarrackLevel()
        {
            return this.GetVariableByName("Village2BarrackLevel");
        }

        public void SetVillage2BarrackLevel(int value)
        {
            this.SetVariableByName("Village2BarrackLevel", value);
        }

        public bool IsTriggerHeroAbilityOnDeathEnabled()
        {
            return this.GetVariableByName("TriggerHeroAbilityOnDeath") != 0;
        }

        public bool GetVariableFlag(int flag)
        {
            return (this.GetVariableByName("BooleanFlags") & flag) != 0;
        }

        public void SetVariableFlag(int flag, bool value)
        {
            int flags = this.GetVariableByName("BooleanFlags");
            int newFlags = value ? flags | flag : flags & ~flag;

            if (newFlags != flags)
            {
                this.SetVariableByName("BooleanFlags", newFlags);
            }
        }

        public bool IsChallengeStarted()
        {
            return this.GetVariableByName("ChallengeStarted") != 0;
        }

        public int GetUnusedResourceCap(LogicResourceData data)
        {
            return LogicMath.Max(this.GetResourceCap(data) - this.GetResourceCount(data), 0);
        }

        public bool IsAccountBound()
        {
            // v17.360.13 LogicAvatar::isAccountBound (0x100745250)
            return this.GetVariableByName("AccountBound") != 0 && !this.IsAccountBound(LogicAvatar.ACCOUNT_BOUND_LOST_SUPERCELL_ID);
        }

        /// <summary>Whether the player has one kind of account.</summary>
        public bool IsAccountBound(int flag)
        {
            // v17.360.13 LogicAvatar::isAccountBound (0x100745280)
            return (this.GetVariableByName("AccountBound") & flag) != 0;
        }

        public int GetResourceCap(LogicResourceData data)
        {
            if (data.IsPremiumCurrency())
            {
                Debugger.Warning("LogicClientAvatar::getResourceCap shouldn't be used for diamonds");
            }
            else
            {
                int index = -1;

                for (int i = 0; i < this.m_resourceCap.Size(); i++)
                {
                    if (this.m_resourceCap[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    return this.m_resourceCap[index].GetCount();
                }
            }

            return 0;
        }

        public void SetResourceCap(LogicResourceData data, int count)
        {
            if (data.IsPremiumCurrency())
            {
                Debugger.Warning("LogicClientAvatar::setResourceCap shouldn't be used for diamonds");
            }
            else
            {
                int index = -1;

                for (int i = 0; i < this.m_resourceCap.Size(); i++)
                {
                    if (this.m_resourceCap[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    this.m_resourceCap[index].SetCount(count);
                }
                else
                {
                    this.m_resourceCap.Add(new LogicDataSlot(data, count));
                }
            }
        }

        public LogicArrayList<LogicDataSlot> GetResources()
        {
            return this.m_resourceCount;
        }

        public virtual int GetResourceCount(LogicResourceData data)
        {
            if (!data.IsPremiumCurrency())
            {
                int index = -1;

                for (int i = 0; i < this.m_resourceCount.Size(); i++)
                {
                    if (this.m_resourceCount[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    return this.m_resourceCount[index].GetCount();
                }
            }
            else
            {
                Debugger.Warning("LogicAvatar::getResourceCount shouldn't be used for diamonds");
            }

            return 0;
        }

        public void SetResourceCount(LogicResourceData data, int count)
        {
            if (!data.IsPremiumCurrency())
            {
                int index = -1;

                for (int i = 0; i < this.m_resourceCount.Size(); i++)
                {
                    if (this.m_resourceCount[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    this.m_resourceCount[index].SetCount(count);
                }
                else
                {
                    this.m_resourceCount.Add(new LogicDataSlot(data, count));
                }

                if (this.m_level != null && this.m_level.GetState() == 1)
                {
                    this.m_level.GetComponentManagerById(data.GetVillageType()).DivideAvatarResourcesToStorages();
                }
            }
            else
            {
                Debugger.Warning("LogicAvatar::setResourceCount shouldn't be used for diamonds");
            }
        }

        public bool IsDarkElixirUnlocked()
        {
            return this.GetResourceCap(LogicDataTables.GetDarkElixirData()) > 0;
        }

        /// <summary>The spells of the army and of the clan that can destroy something. v17.360.13 LogicAvatar::getDamagingSpellsTotal (0x1007422D8).</summary>
        public int GetDamagingSpellsTotal()
        {
            LogicArrayList<LogicDataSlot> spells = this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL];
            int count = 0;

            for (int i = 0; i < spells.Size(); i++)
            {
                if (((LogicSpellData) spells[i].GetData()).IsConsideredAttackingSpell(0, true))
                {
                    count += spells[i].GetCount();
                }
            }

            for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
            {
                if (this.m_allianceUnitCount[i].GetData() is LogicSpellData spellData && spellData.IsConsideredAttackingSpell(0, true))
                {
                    count += this.m_allianceUnitCount[i].GetCount();
                }
            }

            return count;
        }

        public int GetSpellsTotalCapacity()
        {
            return this.GetCombatItemTotalCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
        }

        public int GetUnitsTotalCapacity()
        {
            return this.GetCombatItemTotalCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
        }

        /// <summary>The housing space that the ready units of this type take.</summary>
        public int GetCombatItemTotalCapacity(int combatItemType)
        {
            LogicArrayList<LogicDataSlot> slots = this.m_combatItemCount[combatItemType];
            int capacity = 0;

            for (int i = 0; slots != null && i < slots.Size(); i++)
            {
                capacity += ((LogicCombatItemData) slots[i].GetData()).GetHousingSpace() * slots[i].GetCount();
            }

            return capacity;
        }

        public int GetUnitsTotal()
        {
            int count = 0;

            for (int i = 0; i < this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER].Size(); i++)
            {
                count += this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER][i].GetCount();
            }

            return count;
        }

        /// <summary>v17.360.13 LogicAvatar::getCombatItemTotal (0x100741BFC)</summary>
        public int GetCombatItemTotal(int productionQueueType)
        {
            int count = 0;

            for (int i = 0; i < this.m_combatItemCount[productionQueueType].Size(); i++)
            {
                count += this.m_combatItemCount[productionQueueType][i].GetCount();
            }

            return count;
        }

        /// <summary>v17.360.13 LogicAvatar::getDamagingUnitsTotal (0x100742188)</summary>
        public int GetDamagingUnitsTotal()
        {
            LogicArrayList<LogicDataSlot> units = this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER];
            int count = 0;

            for (int i = 0; i < units.Size(); i++)
            {
                if (((LogicCharacterData) units[i].GetData()).IsConsideredAttackingUnit(0, true))
                {
                    count += units[i].GetCount();
                }
            }

            return count;
        }

        public LogicArrayList<LogicUnitSlot> GetAllianceUnits()
        {
            return this.m_allianceUnitCount;
        }

        public int GetAllianceUnitCount(LogicCombatItemData data, int upgLevel)
        {
            int index = -1;

            for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
            {
                if (this.m_allianceUnitCount[i].GetData() == data && this.m_allianceUnitCount[i].GetLevel() == upgLevel)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                return this.m_allianceUnitCount[index].GetCount();
            }

            return 0;
        }

        public void AddAllianceUnit(LogicCombatItemData data, int upgLevel)
        {
            this.SetAllianceUnitCount(data, upgLevel, this.GetAllianceUnitCount(data, upgLevel) + 1);
            this.RefreshBattleAllianceUnits();
        }

        public void SetAllianceUnitCount(LogicCombatItemData data, int upgLevel, int count)
        {
            int index = -1;

            for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
            {
                if (this.m_allianceUnitCount[i].GetData() == data && this.m_allianceUnitCount[i].GetLevel() == upgLevel)
                {
                    index = i;
                    break;
                }
            }

            int usedCapacity = count * data.GetHousingSpace();

            if (index != -1)
            {
                usedCapacity -= this.m_allianceUnitCount[index].GetCount() * data.GetHousingSpace();
                this.m_allianceUnitCount[index].SetCount(count);
            }
            else
            {
                this.m_allianceUnitCount.Add(new LogicUnitSlot(data, upgLevel, count));
            }

            switch (data.GetProductionQueueType())
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    this.m_allianceCastleUsedCapacity = LogicMath.Max(this.m_allianceCastleUsedCapacity + usedCapacity, 0);
                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    this.m_allianceCastleUsedSiegeMachineCapacity = LogicMath.Max(this.m_allianceCastleUsedSiegeMachineCapacity + usedCapacity, 0);
                    break;
                default:
                    this.m_allianceCastleUsedSpellCapacity = LogicMath.Max(this.m_allianceCastleUsedSpellCapacity + usedCapacity, 0);
                    break;
            }
        }

        public void RemoveAllianceUnit(LogicCombatItemData data, int upgLevel)
        {
            int count = this.GetAllianceUnitCount(data, upgLevel);

            if (count > 0)
            {
                this.SetAllianceUnitCount(data, upgLevel, count - 1);
            }
            else
            {
                Debugger.Warning("LogicClientAvatar::removeAllianceUnit called but unit count is already 0");
            }

            int index = LogicUnitSlot.GetDataIndex(this.m_battleAllianceUnitCount, data, upgLevel);

            if (index != -1 && this.m_battleAllianceUnitCount[index].GetCount() >= 1)
            {
                this.m_battleAllianceUnitCount[index].SetCount(this.m_battleAllianceUnitCount[index].GetCount() - 1);
            }
        }

        public void ClearAllianceUnits()
        {
            for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
            {
                LogicUnitSlot slot = this.m_allianceUnitCount[i];
                LogicCombatItemData data = (LogicCombatItemData) slot.GetData();
                int count = slot.GetCount();

                if (count >= 1)
                {
                    this.SetAllianceUnitCount(data, slot.GetLevel(), 0);

                    for (int j = 0; j < count; j++)
                    {
                        this.m_listener.AllianceUnitRemoved(data, slot.GetLevel());
                    }
                }
            }

            this.RefreshBattleAllianceUnits();
        }

        public int GetUnitCount(LogicCombatItemData data)
        {
            LogicArrayList<LogicDataSlot> slots = this.m_combatItemCount[data.GetProductionQueueType()];
            return slots != null ? LogicDataSlot.GetCount(slots, data) : 0;
        }

        public void SetUnitCount(LogicCombatItemData data, int count)
        {
            LogicDataSlot.SetCount(this.m_combatItemCount[data.GetProductionQueueType()], data, count);
        }

        public int GetUnitCountVillage2(LogicCombatItemData data)
        {
            if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
            {
                int index = -1;

                for (int i = 0; i < this.m_unitCountVillage2.Size(); i++)
                {
                    if (this.m_unitCountVillage2[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    return this.m_unitCountVillage2[index].GetCount();
                }
            }

            return 0;
        }

        public void SetUnitCountVillage2(LogicCombatItemData data, int count)
        {
            if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
            {
                int index = -1;

                for (int i = 0; i < this.m_unitCountVillage2.Size(); i++)
                {
                    if (this.m_unitCountVillage2[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    this.m_unitCountVillage2[index].SetCount(count);
                }
                else
                {
                    this.m_unitCountVillage2.Add(new LogicDataSlot(data, count));
                }
            }
        }

        public int GetUnitCountNewVillage2(LogicCombatItemData data)
        {
            if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
            {
                int index = -1;

                for (int i = 0; i < this.m_unitCountNewVillage2.Size(); i++)
                {
                    if (this.m_unitCountNewVillage2[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    return this.m_unitCountNewVillage2[index].GetCount();
                }
            }

            return 0;
        }

        public void SetUnitCountNewVillage2(LogicCombatItemData data, int count)
        {
            if (data.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
            {
                int index = -1;

                for (int i = 0; i < this.m_unitCountNewVillage2.Size(); i++)
                {
                    if (this.m_unitCountNewVillage2[i].GetData() == data)
                    {
                        index = i;
                        break;
                    }
                }

                if (index != -1)
                {
                    this.m_unitCountNewVillage2[index].SetCount(count);
                }
                else
                {
                    this.m_unitCountNewVillage2.Add(new LogicDataSlot(data, count));
                }
            }
        }

        // LogicAvatar::setBuilderBaseUnitSlot (0x10073E7B8)
        public void SetBuilderBaseUnitSlot(LogicData slotData, LogicCombatItemData unitData, int stage)
        {
            LogicBuilderBaseUnitSlot slot = this.GetBuilderBaseUnitSlot(slotData);

            bool sort = slot == null || slot.Stage != stage;
            if (slot == null)
            {
                slot = new LogicBuilderBaseUnitSlot { Slot = slotData };
                this.m_builderBaseUnitSlots.Add(slot);
            }

            slot.Unit = unitData;
            slot.Stage = stage;
            slot.UnitCount = unitData == null ? 0 : unitData.GetDataType() == LogicDataType.HERO ? 1 :
                ((LogicCharacterData) unitData).GetUnitsInCamp(this.GetUnitUpgradeLevelWithBooster(unitData));
            slot.TotalUnitCount = slot.UnitCount;
            if (sort)
                this.SortBuilderBaseUnitSlots();
        }

        // Hero slot first, then by stage, then by slot id.
        private void SortBuilderBaseUnitSlots()
        {
            LogicArrayList<LogicBuilderBaseUnitSlot> slots = this.m_builderBaseUnitSlots;

            for (int i = 1; i < slots.Size(); i++)
            {
                for (int j = i; j > 0 && LogicAvatar.IsSlotBefore(slots[j], slots[j - 1]); j--)
                {
                    (slots[j - 1], slots[j]) = (slots[j], slots[j - 1]);
                }
            }
        }

        private static bool IsSlotBefore(LogicBuilderBaseUnitSlot slot, LogicBuilderBaseUnitSlot other)
        {
            bool hero = slot.Slot.GetBooleanValue("Hero", 0);

            if (hero != other.Slot.GetBooleanValue("Hero", 0))
            {
                return hero;
            }

            return slot.Stage != other.Stage ? slot.Stage < other.Stage : slot.Slot.GetGlobalID() < other.Slot.GetGlobalID();
        }

        public LogicBuilderBaseUnitSlot GetBuilderBaseUnitSlot(LogicData slotData)
        {
            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
            {
                if (this.m_builderBaseUnitSlots[i].Slot == slotData)
                {
                    return this.m_builderBaseUnitSlots[i];
                }
            }

            return null;
        }

        public LogicBuilderBaseUnitSlot GetBuilderBaseUnitSlotByUnit(LogicCharacter character)
        {
            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
            {
                if (this.m_builderBaseUnitSlots[i].ContainsUnit(character))
                {
                    return this.m_builderBaseUnitSlots[i];
                }
            }

            return null;
        }

        public void RemoveUnitFromBuilderBaseUnitSlot(LogicCharacter character)
        {
            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
            {
                if (this.m_builderBaseUnitSlots[i].RemoveUnit(character))
                {
                    break;
                }
            }
        }

        /// <summary>The units that wait for this stage of the attack. v17.360.13 LogicAvatar::getBuilderBaseUnitCount (0x10073E76C).</summary>
        public int GetBuilderBaseUnitCount(int stage)
        {
            int count = 0;

            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
            {
                if (this.m_builderBaseUnitSlots[i].Stage <= stage)
                {
                    count += this.m_builderBaseUnitSlots[i].UnitCount;
                }
            }

            return count;
        }

        /// <summary>Fills the camps of the Builder Base for a battle.</summary>
        public void RefreshBuilderBaseUnitCounts()
        {
            // v17.360.13 LogicAvatar::refreshBuilderBaseUnitCounts (0x10073ED58)
            for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
            {
                LogicBuilderBaseUnitSlot slot = this.m_builderBaseUnitSlots[i];
                slot.SetValue48(false);

                if (slot.Unit == null)
                {
                    slot.TotalUnitCount = 0;
                }
                else if (slot.Unit.GetDataType() == LogicDataType.HERO)
                {
                    slot.TotalUnitCount = 1;
                }
                else
                {
                    slot.TotalUnitCount = ((LogicCharacterData) slot.Unit).GetUnitsInCamp(this.GetUnitUpgradeLevelWithBooster((LogicCharacterData) slot.Unit));
                }

                slot.UnitCount = slot.TotalUnitCount;
            }
        }

        /// <summary>The chosen hero of the Builder Base fights if it is awake, else the first one that is.</summary>
        public void SetupBuilderBaseHeroSlot(LogicCalendar calendar)
        {
            // v17.360.13 LogicAvatar::setupBuilderBaseHeroSlot (0x10073EFB4)
            LogicHeroData hero = this.m_selectedBuilderBaseHero != null && this.IsHeroAvailableForAttack(this.m_selectedBuilderBaseHero) ? this.m_selectedBuilderBaseHero : null;
            LogicDataTable heroTable = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; hero == null && i < heroTable.GetItemCount(); i++)
            {
                LogicHeroData data = (LogicHeroData) heroTable.GetItemAt(i);

                if (data.GetVillageType() == 1 && this.IsHeroAvailableForAttack(data) && calendar.IsProductionEnabled(data))
                {
                    hero = data;
                }
            }

            this.SetBuilderBaseUnitSlot(LogicDataTables.GetBuilderBaseHeroSlot(), hero, 0);
        }

        public void SetBuilderBaseChangedUnitSlot(LogicData slotData, int unitGlobalId)
        {
            LogicData unitData = LogicDataTables.GetDataById(unitGlobalId, LogicDataType.CHARACTER);

            for (int i = 0; i < this.m_builderBaseChangedUnitSlots.Size(); i++)
            {
                if (this.m_builderBaseChangedUnitSlots[i].First == slotData)
                {
                    this.m_builderBaseChangedUnitSlots[i].Second = unitData;
                    return;
                }
            }

            this.m_builderBaseChangedUnitSlots.Add(new LogicDataPair { First = slotData, Second = unitData });
        }

        public LogicData GetBuilderBaseChangedUnitSlot(LogicData slotData)
        {
            for (int i = 0; i < this.m_builderBaseChangedUnitSlots.Size(); i++)
            {
                if (this.m_builderBaseChangedUnitSlots[i].First == slotData)
                {
                    return this.m_builderBaseChangedUnitSlots[i].Second;
                }
            }

            return null;
        }

        public int GetUnitUpgradeLevel(LogicCombatItemData data)
        {
            int upgradeLevel = this.GetUnitUpgradeLevelNoClamp(data);

            return data.UseUpgradeLevelByTownHall() ? upgradeLevel : LogicMath.Max(0, LogicMath.Min(upgradeLevel, data.GetUpgradeLevelCount() - 1));
        }

        /// <summary>The saved level, also when the unit has fewer levels today.</summary>
        public int GetUnitUpgradeLevelNoClamp(LogicCombatItemData data)
        {
            // v17.360.13 LogicAvatar::getUnitUpgradeLevelNoClamp (0x100743A78)
            if (data.UseUpgradeLevelByTownHall())
            {
                return data.GetUpgradeLevelByTownHall(data.GetVillageType() == 1 ? this.m_townHallLevelVillage2 : this.m_townHallLevel);
            }

            LogicSuperLicenceData licence = data.IsEnabledBySuperLicence() ? LogicSuperLicenceData.FindLicenceGivingItem(data) : null;

            return licence != null
                ? this.GetUnitUpgradeLevel(licence.GetOriginal()) - data.GetVisualUpgradeLevel(0)
                : LogicDataSlot.GetCount(this.m_combatItemUpgrade[data.GetProductionQueueType()], data);
        }

        /// <summary>The level with everything that raises it for a battle: consumables, the potion of heroes and pets, an army of the highest level.</summary>
        public int GetUnitUpgradeLevelWithBooster(LogicCombatItemData data)
        {
            if (data.IsCapitalObject())
            {
                return this.GetUnitUpgradeLevel(data);
            }

            int combatItemType = data.GetProductionQueueType();

            if (combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO && combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_PET)
            {
                return this.IsMaxedOutCombatItem(data) ? this.GetUnitUpgradeLevelForTH(data) : this.GetUnitUpgradeLevel(data);
            }

            bool maxedOut = false;

            if (this.m_level == null || !this.m_level.IsInCombatState() || this.m_level.GetHomeOwnerAvatar() != this)
            {
                maxedOut = data.GetVillageType() == 0 && (combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_PET ? this.m_consumableMaxOutPets : this.m_consumableMaxOutHeroes);
            }

            if (!maxedOut && !this.m_boosterHp)
            {
                return this.GetUnitUpgradeLevel(data);
            }

            LogicGamePlayUtil.GetBoostedLevel(this, data, out int upgLevel);
            return upgLevel;
        }

        /// <summary>The highest level that the town hall of the avatar allows, or the own one if it is higher.</summary>
        public int GetUnitUpgradeLevelForTH(LogicCombatItemData data)
        {
            int townHallLevel = this.GetTownHallLevel(data.GetVillageType());

            if (data.UseUpgradeLevelByTownHall())
            {
                return data.GetUpgradeLevelByTownHall(townHallLevel);
            }

            if (data.IsEnabledBySuperLicence())
            {
                int originalLevel = this.GetUnitUpgradeLevelForTH(LogicSuperLicenceData.FindLicenceGivingItem(data).GetOriginal());
                return LogicMath.Max(LogicMath.Min(originalLevel - data.GetVisualUpgradeLevel(0), data.GetUpgradeLevelCount() - 1), 0);
            }

            int upgLevel = this.GetUnitUpgradeLevel(data);
            int combatItemType = data.GetProductionQueueType();

            if ((combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO || combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_PET) &&
                !LogicDataTables.GetGlobals().BoosterMaxOutHeroes())
            {
                return upgLevel;
            }

            return LogicMath.Min(LogicMath.Max(upgLevel, data.GetMaxUpgradeLevelForTownHallLevel(townHallLevel)), data.GetUpgradeLevelCount() - 1);
        }

        public bool IsMaxedOutCombatItem(LogicCombatItemData data)
        {
            if (this.m_maxedOutArmy)
            {
                return true;
            }

            if (data.GetVillageType() == 0)
            {
                switch (data.GetProductionQueueType())
                {
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                        if (this.m_consumableMaxOutTroops)
                        {
                            return true;
                        }

                        break;

                    case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                        if (this.m_consumableMaxOutSpells)
                        {
                            return true;
                        }

                        break;

                    case LogicCombatItemData.COMBAT_ITEM_TYPE_PET:
                        if (this.m_consumableMaxOutPets)
                        {
                            return true;
                        }

                        break;

                    case LogicCombatItemData.COMBAT_ITEM_TYPE_HERO:
                        if (this.m_consumableMaxOutHeroes)
                        {
                            return true;
                        }

                        break;
                }
            }

            int boostedTroop = this.GetVariableById(LogicProgressTrackEventUtil.BOOSTED_TROOP_VARIABLE);
            return boostedTroop != 0 && boostedTroop == data.GetGlobalID();
        }

        public void SetUnitUpgradeLevel(LogicCombatItemData data, int count)
        {
            int upgradeCount = data.GetUpgradeLevelCount();

            if (upgradeCount <= count)
            {
                Debugger.Warning("LogicAvatar::setUnitUpgradeLevel - Level is out of bounds!");
                count = upgradeCount - 1;
            }

            LogicDataSlot.SetCount(this.m_combatItemUpgrade[data.GetProductionQueueType()], data, count);
        }

        public int GetNpcStars(LogicNpcData data)
        {
            if (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            if (data == null || !data.IsSinglePlayer())
                return 0;

            int index = -1;

            for (int i = 0; i < this.m_npcStars.Size(); i++)
            {
                if (this.m_npcStars[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                return this.m_npcStars[index].GetCount();
            }

            return 0;
        }

        public void SetNpcStars(LogicNpcData data, int count)
        {
            if (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            if (data == null || !data.IsSinglePlayer())
                return;

            int index = -1;

            for (int i = 0; i < this.m_npcStars.Size(); i++)
            {
                if (this.m_npcStars[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                this.m_npcStars[index].SetCount(count);
            }
            else
            {
                this.m_npcStars.Add(new LogicDataSlot(data, count));
            }
        }

        public int GetTotalNpcStars()
        {
            int cnt = 0;

            for (int i = 0; i < this.m_npcStars.Size(); i++)
            {
                if (((LogicNpcData) this.m_npcStars[i].GetData()).GetNpcType() == 0)
                {
                    cnt += this.m_npcStars[i].GetCount();
                }
            }

            return cnt;
        }

        /// <summary>The stars of the practice maps.</summary>
        public int GetTotalPracticeStars()
        {
            int cnt = 0;

            for (int i = 0; i < this.m_npcStars.Size(); i++)
            {
                if (((LogicNpcData) this.m_npcStars[i].GetData()).GetNpcType() == 2)
                {
                    cnt += this.m_npcStars[i].GetCount();
                }
            }

            return cnt;
        }

        public int GetLootedNpcGold(LogicNpcData data)
        {
            while (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            return data != null && data.IsSinglePlayer() ? LogicDataSlot.GetCount(this.m_lootedNpcGold, data) : 0;
        }

        public void SetLootedNpcGold(LogicNpcData data, int count)
        {
            while (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            if (count > 0 && data != null && data.IsSinglePlayer())
                LogicDataSlot.SetCount(this.m_lootedNpcGold, data, count);
        }

        public int GetLootedNpcElixir(LogicNpcData data)
        {
            while (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            return data != null && data.IsSinglePlayer() ? LogicDataSlot.GetCount(this.m_lootedNpcElixir, data) : 0;
        }

        public void SetLootedNpcElixir(LogicNpcData data, int count)
        {
            while (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            if (count > 0 && data != null && data.IsSinglePlayer())
                LogicDataSlot.SetCount(this.m_lootedNpcElixir, data, count);
        }

        public int GetLootedNpcDarkElixir(LogicNpcData data)
        {
            while (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            return data != null && data.IsSinglePlayer() ? LogicDataSlot.GetCount(this.m_lootedNpcDarkElixir, data) : 0;
        }

        public void SetLootedNpcDarkElixir(LogicNpcData data, int count)
        {
            while (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                data = challenge.GetEventSlot();

            if (count > 0 && data != null && data.IsSinglePlayer())
                LogicDataSlot.SetCount(this.m_lootedNpcDarkElixir, data, count);
        }

        /// <summary>1 when the player switched the deploy hints of this map off.</summary>
        public int GetDeployStepDisable(LogicNpcData data)
        {
            return data.IsSinglePlayer() ? LogicDataSlot.GetCount(this.m_deployStepDisable, data) : 0;
        }

        public void SetDeployStepDisable(LogicNpcData data, int count)
        {
            if (data.IsSinglePlayer() && data.GetVillageType() == 0 && data.GetNpcType() != 4)
            {
                if ((uint) count < 2)
                {
                    LogicDataSlot.SetCount(this.m_deployStepDisable, data, count);
                }
                else
                {
                    Debugger.Warning("DeployStepDisable invalid value!");
                }
            }
        }

        /// <summary>The housing space of the units that the player has chosen for a friendly battle in the Clan Capital.</summary>
        public int GetCapitalFriendlyArmyTotalCapacity(int combatItemType)
        {
            int capacity = 0;

            for (int i = 0; this.m_capitalFriendlyArmy != null && i < this.m_capitalFriendlyArmy.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) this.m_capitalFriendlyArmy[i].GetData();

                if (data.GetProductionQueueType() == combatItemType)
                {
                    capacity += data.GetHousingSpace() * this.m_capitalFriendlyArmy[i].GetCount();
                }
            }

            return capacity;
        }

        public LogicArrayList<LogicDataSlot> GetPresetUnitList(int type)
        {
            switch (type)
            {
                case 0:
                    return this.m_previousArmy;
                case 1:
                    return this.m_friendlyArmy;
                case 2:
                    return this.m_capitalFriendlyArmy;
                default:
                    return null;
            }
        }

        public int GetPresetUnitCount(LogicCombatItemData data, int type)
        {
            LogicArrayList<LogicDataSlot> slots = this.GetPresetUnitList(type);
            return slots != null ? LogicDataSlot.GetCount(slots, data) : 0;
        }

        public void SetPresetUnitCount(LogicCombatItemData data, int type, int count)
        {
            LogicArrayList<LogicDataSlot> slots = this.GetPresetUnitList(type);

            if (slots != null)
            {
                LogicDataSlot.SetCount(slots, data, count);
            }
        }

        public int GetUnitCounterForEvent(LogicCombatItemData data)
        {
            int index = -1;

            for (int i = 0; i < this.m_unitCounterForEvent.Size(); i++)
            {
                if (this.m_unitCounterForEvent[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                return this.m_unitCounterForEvent[index].GetCount();
            }

            return 0;
        }

        public void SetUnitCounterForEvent(LogicCombatItemData data, int count)
        {
            int index = -1;

            for (int i = 0; i < this.m_unitCounterForEvent.Size(); i++)
            {
                if (this.m_unitCounterForEvent[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                this.m_unitCounterForEvent[index].SetCount(count);
            }
            else
            {
                this.m_unitCounterForEvent.Add(new LogicDataSlot(data, count));
            }
        }

        public virtual void XpGainHelper(int count)
        {
            // XpGainHelper.
        }

        public int GetAllianceCastleTotalSiegeMachineCapacity()
        {
            return this.m_allianceCastleTotalSiegeMachineCapacity;
        }

        public void SetAllianceCastleTotalSiegeMachineCapacity(int value)
        {
            this.m_allianceCastleTotalSiegeMachineCapacity = value;
        }

        public int GetAllianceCastleUsedSiegeMachineCapacity()
        {
            return this.GetAllianceCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
        }

        public void SetAllianceCastleUsedSiegeMachineCapacity(int value)
        {
            this.m_allianceCastleUsedSiegeMachineCapacity = value;
        }

        public int GetLaboratoryLevel()
        {
            return this.m_laboratoryLevel;
        }

        public void SetLaboratoryLevel(int value)
        {
            this.m_laboratoryLevel = value;
        }

        public int GetLaboratoryLevelVillage2()
        {
            return this.m_laboratoryLevelVillage2;
        }

        public void SetLaboratoryLevelVillage2(int value)
        {
            this.m_laboratoryLevelVillage2 = value;
        }

        public int GetPetShopLevel()
        {
            return this.m_petShopLevel;
        }

        public void SetPetShopLevel(int value)
        {
            this.m_petShopLevel = value;
        }

        public int GetRecoveryBuildingLevel()
        {
            return this.m_recoveryBuildingLevel;
        }

        public void SetRecoveryBuildingLevel(int value)
        {
            this.m_recoveryBuildingLevel = value;
        }

        public int GetBarrackLevel()
        {
            return this.m_barrackLevel;
        }

        public void SetBarrackLevel(int value)
        {
            this.m_barrackLevel = value;
        }

        public int GetDarkBarrackLevel()
        {
            return this.m_darkBarrackLevel;
        }

        public void SetDarkBarrackLevel(int value)
        {
            this.m_darkBarrackLevel = value;
        }

        public int GetSpellFactoryLevel()
        {
            return this.m_spellFactoryLevel;
        }

        public void SetSpellFactoryLevel(int value)
        {
            this.m_spellFactoryLevel = value;
        }

        public int GetDarkSpellFactoryLevel()
        {
            return this.m_darkSpellFactoryLevel;
        }

        public void SetDarkSpellFactoryLevel(int value)
        {
            this.m_darkSpellFactoryLevel = value;
        }

        public int GetWorkshopLevel()
        {
            return this.m_workshopLevel;
        }

        public void SetWorkshopLevel(int value)
        {
            this.m_workshopLevel = value;
        }

        public void SetProductionBuildingLevel(LogicBuilding building)
        {
            // v17.360.13 LogicAvatar::setProductionBuildingLevel (0x100742ED0)
            if (building.IsCapitalObject())
            {
                return;
            }

            LogicBuildingData data = building.GetBuildingData();

            if (data.GetVillageType() != 0)
            {
                if (data.GetUnitProductionType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                {
                    this.SetVillage2BarrackLevel(building.GetUpgradeLevel());
                }

                return;
            }

            switch (data.GetUnitProductionType())
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    if (data.GetProducesUnitsOfType() == 2)
                    {
                        this.m_darkBarrackLevel = building.GetUpgradeLevel();
                    }
                    else
                    {
                        this.m_barrackLevel = building.GetUpgradeLevel();
                    }

                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    if (data.GetProducesUnitsOfType() == 2)
                    {
                        this.m_darkSpellFactoryLevel = building.GetUpgradeLevel();
                    }
                    else
                    {
                        this.m_spellFactoryLevel = building.GetUpgradeLevel();
                    }

                    break;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    this.m_workshopLevel = building.GetUpgradeLevel();
                    break;
            }
        }

        public int GetBlacksmithLevel()
        {
            return this.m_blacksmithLevel;
        }

        public void SetBlacksmithLevel(int value)
        {
            this.m_blacksmithLevel = value;
        }

        /// <summary>The lowest Hero Hall that allows the levels of all unlocked heroes of a village, or -1.</summary>
        public int GetMigratedHeroTavernLevel(int villageType)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);
            int hallLevel = -1;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) table.GetItemAt(i);

                if (this.GetHeroState(hero) != 0 && hero.GetVillageType() == villageType)
                {
                    hallLevel = LogicMath.Max(hallLevel, hero.GetRequiredHeroTavernLevel(this.GetUnitUpgradeLevel(hero)));
                }
            }

            return hallLevel;
        }

        public int GetHeroTavernLevel()
        {
            return this.m_heroTavernLevel;
        }

        public void SetHeroTavernLevel(int value)
        {
            this.m_heroTavernLevel = value;
        }

        public LogicArrayList<LogicDataSlot> GetHeroRegenTimeSecondary()
        {
            return this.m_heroRegenTimeSecondary;
        }

        public LogicArrayList<LogicDataSlot> GetLootedNpcDarkElixir()
        {
            return this.m_lootedNpcDarkElixir;
        }

        public LogicArrayList<LogicDataSlot> GetDeployStepDisable()
        {
            return this.m_deployStepDisable;
        }

        public LogicArrayList<LogicDataSlot> GetPreviousHeroMode()
        {
            return this.m_previousHeroMode;
        }

        public LogicArrayList<LogicDataSlot> GetFreeUnitCount()
        {
            return this.m_freeUnitCount;
        }

        public LogicArrayList<LogicDataSlot> GetBoosters()
        {
            return this.m_boosterCount;
        }

        public LogicArrayList<LogicDataSlot> GetSelectedSkin()
        {
            return this.m_selectedSkin;
        }

        public LogicArrayList<LogicDataSlot> GetCharacterItemUpgrade()
        {
            return this.m_characterItemUpgrade;
        }

        public LogicArrayList<LogicDataSlot> GetCharacterItemEquippedSlot()
        {
            return this.m_characterItemEquippedSlot;
        }

        public LogicArrayList<LogicDataSlot> GetCharacterItemInteractionState()
        {
            return this.m_characterItemInteractionState;
        }

        public LogicArrayList<LogicData> GetHomeVillageHeroLineUp()
        {
            return this.m_homeVillageHeroLineUp;
        }

        public int GetNumHeroSlots()
        {
            return this.m_numHeroSlots;
        }

        public void SetNumHeroSlots(int value)
        {
            this.m_numHeroSlots = value;
        }

        public LogicArrayList<LogicData> GetOwnedBuildingParts()
        {
            return this.m_ownedBuildingParts;
        }

        public virtual int GetCapitalReputationLevel()
        {
            return 0;
        }

        public bool IsBuildingPartOwned(LogicBuildingPartData data)
        {
            if (data.IsDeprecated())
            {
                return false;
            }

            if (data.GetCapitalRepLevelUnlock() >= 0 && this.GetCapitalReputationLevel() > data.GetCapitalRepLevelUnlock())
            {
                return true;
            }

            return this.m_ownedBuildingParts.IndexOf(data) != -1;
        }

        public void SetBuildingPartOwned(LogicBuildingPartData data, bool owned)
        {
            if (data.GetCapitalRepLevelUnlock() >= 0 || data.IsDeprecated())
            {
                return;
            }

            LogicAvatar.SetOwned(this.m_ownedBuildingParts, data, owned);
        }

        private static void SetOwned(LogicArrayList<LogicData> ownedData, LogicData data, bool owned)
        {
            int index = ownedData.IndexOf(data);

            if (owned && index == -1)
            {
                ownedData.Add(data);
            }
            else if (!owned && index != -1)
            {
                ownedData.Remove(index);
            }
        }

        public bool IsCharacterItemClaimed(LogicCharacterItemData data)
        {
            return this.m_characterItemClaimed.IndexOf(data) != -1;
        }

        public void SetCharacterItemClaimed(LogicCharacterItemData data, bool claimed)
        {
            if (data.IsClaimable())
            {
                LogicAvatar.SetOwned(this.m_characterItemClaimed, data, claimed);
            }
        }

        /// <param name="battleLog">the battle whose level cap applies, null: the one that is going on</param>
        public int GetCharacterItemUpgradeLevel(LogicCharacterItemData data, LogicBattleLog battleLog = null)
        {
            int upgLevel = LogicDataSlot.GetCount(this.m_characterItemUpgrade, data);
            LogicBattleModifierData battleModifierData = battleLog != null
                ? (LogicBattleModifierData) LogicDataTables.GetDataById(battleLog.GetBattleModifier(), LogicDataType.BATTLE_MODIFIER)
                : this.m_level?.GetGameMode()?.GetBattleModifierData();

            return battleModifierData != null ? battleModifierData.ApplyEquipmentLevelCap(data, upgLevel) : upgLevel;
        }

        /// <summary>The level of the item as if it had been upgraded as far as the blacksmith of the avatar allows.</summary>
        public int GetCharacterItemUpgradeLevelForBlacksmith(LogicCharacterItemData data)
        {
            return LogicMath.Min(LogicMath.Max(this.GetCharacterItemUpgradeLevel(data), data.GetMaxUpgradeLevelForBlacksmithLevel(this.m_blacksmithLevel)),
                                 data.GetUpgradeLevelCount());
        }

        /// <summary>The same with the best blacksmith that the town hall of the avatar allows.</summary>
        public int GetCharacterItemUpgradeLevelForTH(LogicCharacterItemData data)
        {
            int blacksmithLevel = LogicDataTables.GetBuildingByName("Smithy", null).GetMaxUpgradeLevelForTownHallLevel(this.m_townHallLevel);

            if (blacksmithLevel == -1)
            {
                blacksmithLevel = this.m_blacksmithLevel;
            }

            return LogicMath.Min(LogicMath.Max(this.GetCharacterItemUpgradeLevel(data), data.GetMaxUpgradeLevelForBlacksmithLevel(blacksmithLevel)),
                                 data.GetUpgradeLevelCount() - 1);
        }

        public int GetBoostedCharacterItemUpgradeLevel(LogicCharacterItemData data)
        {
            if (!this.m_consumableMaxOutEquipment)
            {
                return this.GetCharacterItemUpgradeLevel(data);
            }

            int upgLevel = this.GetCharacterItemUpgradeLevelForTH(data);
            LogicBattleModifierData battleModifierData = this.m_level.GetGameMode().GetBattleModifierData();

            return battleModifierData != null ? battleModifierData.ApplyEquipmentLevelCap(data, upgLevel) : upgLevel;
        }

        public void SetCharacterItemUpgradeLevel(LogicCharacterItemData data, int upgLevel)
        {
            LogicDataSlot.SetCount(this.m_characterItemUpgrade, data, upgLevel);
        }

        public void SetCharacterItemEquippedCharacter(LogicCharacterItemData data, LogicCharacterData character)
        {
            if (character != null)
            {
                LogicDataPair.SetSecond(this.m_characterItemEquippedCharacter, data, character);
            }
            else
            {
                int index = LogicDataPair.GetDataIndex(this.m_characterItemEquippedCharacter, data);

                if (index != -1)
                {
                    this.m_characterItemEquippedCharacter.Remove(index);
                }
            }
        }

        /// <summary>The place of the item on its hero, or -1 when no hero wears it.</summary>
        public int GetCharacterItemEquippedSlot(LogicCharacterItemData data)
        {
            for (int i = 0; i < this.m_characterItemEquippedSlot.Size(); i++)
            {
                if (this.m_characterItemEquippedSlot[i].GetData() == data)
                {
                    return this.m_characterItemEquippedSlot[i].GetCount();
                }
            }

            return -1;
        }

        public void SetCharacterItemEquippedSlot(LogicCharacterItemData data, int slot)
        {
            if (slot != -1)
            {
                LogicDataSlot.SetCount(this.m_characterItemEquippedSlot, data, slot);
                return;
            }

            for (int i = 0; i < this.m_characterItemEquippedSlot.Size(); i++)
            {
                if (this.m_characterItemEquippedSlot[i].GetData() == data)
                {
                    this.m_characterItemEquippedSlot.Remove(i);
                    break;
                }
            }
        }

        public LogicCharacterItemData GetEquippedCharacterItemInSlot(LogicCharacterData character, int slot)
        {
            for (int i = 0; i < this.m_characterItemEquippedCharacter.Size(); i++)
            {
                if (this.m_characterItemEquippedCharacter[i].Second == character)
                {
                    LogicCharacterItemData item = (LogicCharacterItemData) this.m_characterItemEquippedCharacter[i].First;

                    if (this.GetCharacterItemEquippedSlot(item) == slot)
                    {
                        return item;
                    }
                }
            }

            return null;
        }

        public bool IsCharacterItemEquipped(LogicCharacterItemData data)
        {
            return LogicDataPair.GetSecond(this.m_characterItemEquippedCharacter, data) != null;
        }

        public int GetCharacterItemInteractionState(LogicCharacterItemData data)
        {
            return LogicDataSlot.GetCount(this.m_characterItemInteractionState, data);
        }

        public void SetCharacterItemInteractionState(LogicCharacterItemData data, int state)
        {
            LogicDataSlot.SetCount(this.m_characterItemInteractionState, data, state);
        }

        /// <summary>One entry for each item place of the hero, null for an empty one.</summary>
        public void AddEquippedCharacterItems(LogicCharacterData character, LogicArrayList<LogicData> items)
        {
            for (int i = 0; character != null && i < character.GetItemSlotCount(); i++)
            {
                items.Add(this.GetEquippedCharacterItemInSlot(character, i));
            }
        }

        /// <summary>The blacksmith is high enough, the item is won, and one of the heroes that can wear it is unlocked.</summary>
        public bool IsCharacterItemUnlocked(LogicCharacterItemData data)
        {
            if (data.GetRequiredBlacksmithLevel(0) - 1 > this.m_blacksmithLevel || data.IsClaimable() && !this.IsCharacterItemClaimed(data))
            {
                return false;
            }

            for (int i = 0; i < data.GetAllowedCharacters().Size(); i++)
            {
                if (data.GetAllowedCharacters()[i] is LogicHeroData heroData && this.GetHeroState(heroData) != 0)
                {
                    return true;
                }
            }

            return false;
        }

        public LogicPetData GetPet(LogicHeroData hero, bool ignoreUpgrading)
        {
            LogicPetData pet = LogicDataPair.GetSecond(this.m_selectedPet, hero) as LogicPetData;
            return ignoreUpgrading && pet == this.m_upgradingPet ? null : pet;
        }

        public void SetPet(LogicHeroData hero, int petId)
        {
            LogicData pet = petId > 0 ? LogicDataTables.GetDataById(petId, LogicDataType.PET) : null;

            if (petId <= 0 || pet != null)
            {
                LogicDataPair.SetSecond(this.m_selectedPet, hero, pet);
            }
        }

        public LogicHeroData GetHeroForPet(LogicPetData pet)
        {
            for (int i = 0; i < this.m_selectedPet.Size(); i++)
            {
                if (this.m_selectedPet[i].Second == pet)
                {
                    return (LogicHeroData) this.m_selectedPet[i].First;
                }
            }

            return null;
        }

        public LogicSkinData GetSkin(LogicCharacterData character)
        {
            int skinId = LogicDataSlot.GetCount(this.m_selectedSkin, character);
            return (skinId > 0 ? (LogicSkinData) LogicDataTables.GetDataById(skinId, LogicDataType.SKIN) : null) ?? character.GetDefaultSkin();
        }

        /// <summary>LogicAvatar::clearSkins (0x100747A38). Keep the selection slots, restoring their default skins.</summary>
        public void ClearSkins()
        {
            for (int i = 0; i < this.m_selectedSkin.Size(); i++)
            {
                LogicDataSlot slot = this.m_selectedSkin[i];
                if (slot.GetData() is LogicCharacterData character && character.GetDefaultSkin() is LogicSkinData skin && slot.GetCount() != skin.GetGlobalID())
                {
                    slot.SetCount(skin.GetGlobalID());
                    this.m_listener.CommodityCountChanged(111, character, skin.GetGlobalID());
                }
            }
        }

        public void SetSkin(LogicCharacterData character, int skinId)
        {
            this.SetSkin(character, (LogicSkinData) LogicDataTables.GetDataById(skinId, LogicDataType.SKIN));
        }

        public void SetSkin(LogicCharacterData character, LogicSkinData skin)
        {
            if (skin == null || skin.GetCharacter() == character)
            {
                LogicDataSlot.SetCount(this.m_selectedSkin, character, skin != null ? skin.GetGlobalID() : 0);
            }
        }

        public bool HasPreviousHeroMode(LogicHeroData data)
        {
            return LogicDataSlot.GetDataIndex(this.m_previousHeroMode, data) != -1 && LogicDataSlot.GetCount(this.m_previousHeroMode, data) != -1;
        }

        public void SetPreviousHeroMode(LogicHeroData data, int mode)
        {
            LogicDataSlot.SetCount(this.m_previousHeroMode, data, mode);
        }

        /// <summary>After a battle with other hero modes the heroes get the modes of before back.</summary>
        public void ChangeHeroModesToPrevious()
        {
            // v17.360.13 LogicAvatar::changeHeroModesToPrevious (0x100744378)
            for (int i = 0; i < this.m_previousHeroMode.Size(); i++)
            {
                LogicHeroData data = (LogicHeroData) this.m_previousHeroMode[i].GetData();
                int mode = this.m_previousHeroMode[i].GetCount();

                if (mode != -1 && LogicDataSlot.GetDataIndex(this.m_heroMode, data) != -1 && this.GetHeroMode(data) != mode)
                {
                    this.SetHeroMode(data, mode);
                    this.m_listener.CommodityCountChanged(3, data, mode);
                }
            }
        }

        public void InvalidatePreviousHeroModes()
        {
            // v17.360.13 LogicAvatar::invalidatePreviousHeroModes (0x100744450)
            for (int i = 0; i < this.m_previousHeroMode.Size(); i++)
            {
                if (this.m_previousHeroMode[i].GetCount() != -1)
                {
                    LogicHeroData data = (LogicHeroData) this.m_previousHeroMode[i].GetData();

                    this.SetPreviousHeroMode(data, -1);
                    this.m_listener.CommodityCountChanged(6, data, -1);
                }
            }
        }

        public void ClearPresetUnitList(int type)
        {
            this.GetPresetUnitList(type)?.Clear();
        }

        public void SetActiveArmyLoadoutType(int type)
        {
            this.SetVariableById(164, type);
        }

        public void SetFriendlyArmyLoadoutType(int type)
        {
            this.SetVariableById(165, type);
        }

        /// <summary>After the home of this avatar is loaded: takes away what an ended event brought.</summary>
        public void LoadingHomeFinished()
        {
            // v17.360.13 LogicAvatar::loadingHomeFinished (0x1007470C8)
            if (!this.m_level.GetMissionManager().IsTutorialCompleted())
            {
                return;
            }

            for (int i = 0; LogicDataTables.GetGlobals().CleanUpPresetArmiesFromCalendarUnits() && i < 3; i++)
            {
                LogicArrayList<LogicDataSlot> units = this.GetPresetUnitList(i);

                for (int j = 0; j < units.Size(); j++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) units[j].GetData();

                    if (!this.m_level.GetCalendar().IsProductionEnabled(data))
                    {
                        units[j].SetCount(0);
                        this.m_listener.CommodityCountChanged(i == 0 ? 2 : 9 + i, data, 0);
                    }

                    if (i != 0 && units[j].GetCount() == 0)
                    {
                        units.Remove(j);
                        j -= 1;
                    }
                }
            }

            this.CleanUpCalendarUnits();

            if (LogicDataTables.GetGlobals().CleanUpAllianceUnits())
            {
                bool changed = false;

                for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
                {
                    LogicUnitSlot slot = this.m_allianceUnitCount[i];
                    LogicCombatItemData data = (LogicCombatItemData) slot.GetData();
                    int count = slot.GetCount();

                    if (count < 1 || data.CanBeDonated())
                    {
                        continue;
                    }

                    this.SetAllianceUnitCount(data, slot.GetLevel(), 0);

                    for (int j = 0; j < count; j++)
                    {
                        this.m_listener.AllianceUnitRemoved(data, slot.GetLevel());
                    }

                    changed = true;
                }

                if (changed)
                {
                    this.RefreshBattleAllianceUnits();
                }
            }
        }

        /// <summary>Takes away the units that an ended event brought, and those that the home cannot make or house.</summary>
        public void CleanUpCalendarUnits()
        {
            // v17.360.13 LogicAvatar::cleanUpCalendarUnits (0x1007476D4)
            if (!LogicDataTables.GetGlobals().CleanUpCalendarUnits())
            {
                return;
            }

            LogicCalendar calendar = this.m_level.GetCalendar();
            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(0);
            LogicArrayList<LogicComponent> storages = this.m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.UNIT_STORAGE);
            int[] freeCapacity = new int[this.m_combatItemCount.Length];
            bool changed = false;

            for (int i = 0; i < storages.Size(); i++)
            {
                LogicUnitStorageComponent storage = (LogicUnitStorageComponent) storages[i];
                freeCapacity[storage.GetStorageType()] += storage.GetMaxCapacity();
            }

            for (int i = 0; i < this.m_combatItemCount.Length; i++)
            {
                LogicArrayList<LogicDataSlot> units = this.m_combatItemCount[i];

                for (int j = 0; units != null && j < units.Size(); j++)
                {
                    LogicCombatItemData data = (LogicCombatItemData) units[j].GetData();
                    int count = units[j].GetCount();
                    int keptCount = 0;

                    if (count < 1)
                    {
                        continue;
                    }

                    if (calendar.IsProductionEnabled(data))
                    {
                        LogicBuilding productionHouse = gameObjectManager.GetHighestBuilding(data.GetProductionHouseData());

                        if (productionHouse != null && data.IsUnlockedForProductionHouseLevel(productionHouse.GetUpgradeLevel(), this.m_level))
                        {
                            keptCount = LogicMath.Min(count, freeCapacity[i] / data.GetHousingSpace());
                            freeCapacity[i] -= keptCount * data.GetHousingSpace();
                        }
                    }

                    if (keptCount < count)
                    {
                        this.CommodityCountChangeHelper(0, data, keptCount - count);
                        changed = true;
                    }
                }

                LogicUnitProduction production = gameObjectManager.GetUnitProduction(i);
                int slot = 0;

                while (production != null && slot < production.GetSlotCount())
                {
                    LogicCombatItemData data = (LogicCombatItemData) production.GetUnit(slot).GetData();
                    slot = !calendar.IsProductionEnabled(data) && production.RemoveUnit(data, slot) ? 0 : slot + 1;
                }
            }

            if (changed)
            {
                this.m_level.GetComponentManagerById(0).DivideAvatarUnitsToStorages(0);
            }
        }

        /// <summary>Puts the units in the order that the player gave the slots of the active army.</summary>
        public void SortAvatarActiveArmyToLoadoutOrder()
        {
            if (this.m_level == null || !this.IsClientAvatar() || this.IsNpcAvatar())
            {
                return;
            }

            LogicArmyLoadout loadout = this.m_level.GetArmyLoadout(LogicArmyLoadout.TYPE_ACTIVE, 0);
            bool matches = false;

            for (int i = 0; i < LogicArmySlotType.CLAN_CASTLE; i++)
            {
                matches |= loadout.GetSlotsCount(i) != 0;
            }

            for (int i = 0; matches && i < LogicArmySlotType.CLAN_CASTLE; i++)
            {
                matches = this.VerifyAvatarUnitsMatchesLoadout(loadout, i);
            }

            for (int i = 0; matches && i < LogicArmySlotType.CLAN_CASTLE; i++)
            {
                LogicArrayList<LogicDataSlot> units = this.m_combatItemCount[LogicArmySlotType.GetQueueType(i)];

                units.Clear();

                for (int j = 0; j < loadout.GetSlotsCount(i); j++)
                {
                    units.Add(new LogicDataSlot(loadout.GetSlotAt(i, j).GetCombatItemData(), loadout.GetSlotAt(i, j).GetCount()));
                }
            }
        }

        private bool VerifyAvatarUnitsMatchesLoadout(LogicArmyLoadout loadout, int slotType)
        {
            LogicArrayList<LogicDataSlot> units = this.m_combatItemCount[LogicArmySlotType.GetQueueType(slotType)];

            for (int i = 0; i < loadout.GetSlotsCount(slotType); i++)
            {
                LogicArmySlot slot = loadout.GetSlotAt(slotType, i);
                int matches = 0;

                for (int j = 0; j < units.Size(); j++)
                {
                    if (units[j].GetData() == slot.GetCombatItemData() && units[j].GetCount() == slot.GetCount())
                    {
                        matches += 1;
                    }
                }

                if (matches != 1)
                {
                    return false;
                }
            }

            return true;
        }

        public LogicArrayList<LogicData> GetCharacterItemClaimed()
        {
            return this.m_characterItemClaimed;
        }

        public LogicArrayList<LogicDataPair> GetSelectedPet()
        {
            return this.m_selectedPet;
        }

        public LogicArrayList<LogicDataPair> GetBuilderBaseChangedUnitSlots()
        {
            return this.m_builderBaseChangedUnitSlots;
        }

        public LogicArrayList<LogicDataPair> GetCharacterItemEquippedCharacter()
        {
            return this.m_characterItemEquippedCharacter;
        }

        public LogicArrayList<LogicBuilderBaseUnitSlot> GetBuilderBaseUnitSlots()
        {
            return this.m_builderBaseUnitSlots;
        }

        /// <summary>The clan troops that fit in the clan castle: those that a battle can use.</summary>
        public virtual void RefreshBattleAllianceUnits()
        {
            this.TakeBattleAllianceUnits(this.m_allianceUnitCount);
        }

        public void RefreshFriendlyBattleAllianceUnits()
        {
            this.TakeBattleAllianceUnits(this.m_friendlyAllianceUnitCount);
        }

        private void TakeBattleAllianceUnits(LogicArrayList<LogicUnitSlot> units)
        {
            int[] freeCapacity =
            {
                this.m_allianceCastleTotalCapacity, this.m_allianceCastleTotalSpellCapacity, 0, this.m_allianceCastleTotalSiegeMachineCapacity, 0
            };

            this.m_battleAllianceUnitCount.Clear();

            for (int i = 0; i < units.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();
                int combatItemType = data.GetProductionQueueType();
                int count = LogicMath.Min(units[i].GetCount(), freeCapacity[combatItemType] / data.GetHousingSpace());

                if (count >= 1)
                {
                    int index = LogicUnitSlot.GetDataIndex(this.m_battleAllianceUnitCount, data, units[i].GetLevel());

                    if (index != -1)
                    {
                        this.m_battleAllianceUnitCount[index].SetCount(count);
                    }
                    else
                    {
                        this.m_battleAllianceUnitCount.Add(new LogicUnitSlot(data, units[i].GetLevel(), count));
                    }

                    freeCapacity[combatItemType] -= count * data.GetHousingSpace();
                }
            }
        }

        public LogicArrayList<LogicUnitSlot> GetBattleAllianceUnits()
        {
            return this.m_battleAllianceUnitCount;
        }

        public int GetBattleAllianceUnitCount(LogicCombatItemData data, int upgLevel)
        {
            return LogicUnitSlot.GetCount(this.m_battleAllianceUnitCount, data, upgLevel);
        }

        /// <param name="idx">counts single siege machines, not slots</param>
        public LogicUnitSlot GetAllianceSiegeUnitData(int idx)
        {
            int count = 0;

            for (int i = 0; i < this.m_battleAllianceUnitCount.Size(); i++)
            {
                LogicUnitSlot slot = this.m_battleAllianceUnitCount[i];

                if (slot != null && slot.GetCount() >= 1 &&
                    ((LogicCombatItemData) slot.GetData()).GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    if (count <= idx && count + slot.GetCount() > idx)
                    {
                        return slot;
                    }

                    count += slot.GetCount();
                }
            }

            return null;
        }

        public int GetFriendlyAllianceUnitCount(LogicCombatItemData data, int upgLevel)
        {
            int index = this.GetFriendlyAllianceUnitIndex(data, upgLevel);
            return index != -1 ? this.m_friendlyAllianceUnitCount[index].GetCount() : 0;
        }

        private int GetFriendlyAllianceUnitIndex(LogicCombatItemData data, int upgLevel)
        {
            for (int i = 0; i < this.m_friendlyAllianceUnitCount.Size(); i++)
            {
                if (this.m_friendlyAllianceUnitCount[i].GetData() == data && this.m_friendlyAllianceUnitCount[i].GetLevel() == upgLevel)
                {
                    return i;
                }
            }

            return -1;
        }

        public void SetFriendlyAllianceUnitCount(LogicCombatItemData data, int upgLevel, int count)
        {
            int index = this.GetFriendlyAllianceUnitIndex(data, upgLevel);

            if (index != -1)
            {
                this.m_friendlyAllianceUnitCount[index].SetCount(LogicMath.Max(count, 0));
            }
            else if (count > 0)
            {
                this.m_friendlyAllianceUnitCount.Add(new LogicUnitSlot(data, upgLevel == -1 ? -1 : LogicMath.Max(upgLevel, data.GetMinDonationLevel()), count));
            }
        }

        public void SetFriendlyAllianceUnits(LogicArmyLoadout loadout)
        {
            this.ClearFriendlyAllianceUnits();

            for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.CLAN_CASTLE); i++)
            {
                LogicClanCastleArmySlot slot = loadout.GetClanCastleSlotAt(i);
                this.SetFriendlyAllianceUnitCount(slot.GetCombatItemData(), slot.GetLevel(), slot.GetCount());
            }
        }

        public void AddFriendlyAllianceUnit(LogicCombatItemData data, int upgLevel)
        {
            this.SetFriendlyAllianceUnitCount(data, upgLevel, this.GetFriendlyAllianceUnitCount(data, upgLevel) + 1);
        }

        public void RemoveFriendlyAllianceUnits(LogicCombatItemData data, int upgLevel, int count)
        {
            int newCount = this.GetFriendlyAllianceUnitCount(data, upgLevel) - count;

            if (newCount < 0)
            {
                Debugger.Warning("LogicClientAvatar::removeFriendlyAllianceUnit called but unit count is already 0");
            }
            else
            {
                this.SetFriendlyAllianceUnitCount(data, upgLevel, newCount);
            }
        }

        public void ClearFriendlyAllianceUnits()
        {
            this.m_friendlyAllianceUnitCount.Clear();
        }

        public LogicArrayList<LogicUnitSlot> GetFriendlyAllianceUnits()
        {
            return this.m_friendlyAllianceUnitCount;
        }

        public LogicHeroData GetSelectedBuilderBaseHero()
        {
            return this.m_selectedBuilderBaseHero;
        }

        public void SetSelectedBuilderBaseHero(LogicHeroData value)
        {
            // v17.360.13 LogicAvatar::setSelectedBuilderBaseHero (0x10073F074)
            if (this.m_selectedBuilderBaseHero != value && (value == null || value.GetVillageType() == 1))
            {
                this.m_selectedBuilderBaseHero = value;
                this.m_listener.CommodityCountChanged(5, LogicDataTables.GetBuilderBaseHeroSlot(), value != null ? value.GetGlobalID() : 0);
            }
        }

        public LogicData GetUpgradingPet()
        {
            return this.m_upgradingPet;
        }

        public void SetUpgradingPet(LogicData value)
        {
            this.m_upgradingPet = value;
        }

        public bool GetConsumableMaxOutTroops()
        {
            return this.m_consumableMaxOutTroops;
        }

        public void SetConsumableMaxOutTroops(bool value)
        {
            this.m_consumableMaxOutTroops = value;
        }

        public bool GetMaxedOutArmy()
        {
            return this.m_maxedOutArmy;
        }

        /// <summary>The army boost: in Game.i64 troops, siege machines and spells fight at the highest level of the town hall while this is on. Nothing reads it for a battle here yet.</summary>
        public void SetMaxedOutArmy(bool value)
        {
            this.m_maxedOutArmy = value;
        }

        public bool GetBoosterHp()
        {
            return this.m_boosterHp;
        }

        /// <summary>The hero potion: in Game.i64 heroes and pets fight at a higher level while this is on. Nothing reads it for a battle here yet.</summary>
        public void SetBoosterHp(bool value)
        {
            this.m_boosterHp = value;
        }

        public int GetStarBonusMultiplier()
        {
            return this.m_starBonusMultiplier;
        }

        public void SetStarBonusMultiplier(int value)
        {
            this.m_starBonusMultiplier = value;
        }

        public bool GetConsumableMaxOutSpells()
        {
            return this.m_consumableMaxOutSpells;
        }

        public void SetConsumableMaxOutSpells(bool value)
        {
            this.m_consumableMaxOutSpells = value;
        }

        public bool GetConsumableMaxOutHeroes()
        {
            return this.m_consumableMaxOutHeroes;
        }

        public void SetConsumableMaxOutHeroes(bool value)
        {
            this.m_consumableMaxOutHeroes = value;
        }

        public bool GetConsumableMaxOutPets()
        {
            return this.m_consumableMaxOutPets;
        }

        public void SetConsumableMaxOutPets(bool value)
        {
            this.m_consumableMaxOutPets = value;
        }

        public bool GetConsumableMaxOutEquipment()
        {
            return this.m_consumableMaxOutEquipment;
        }

        public void SetConsumableMaxOutEquipment(bool value)
        {
            this.m_consumableMaxOutEquipment = value;
        }

        public bool GetAllowDirectHeroControlWhenAttacked()
        {
            return this.m_allowDirectHeroControlWhenAttacked;
        }

        public void SetAllowDirectHeroControlWhenAttacked(bool value)
        {
            this.m_allowDirectHeroControlWhenAttacked = value;
        }

        public LogicArrayList<LogicDataSlot> GetCombatItemCount(int combatItemType)
        {
            return this.m_combatItemCount[combatItemType];
        }

        public LogicArrayList<LogicDataSlot> GetCombatItemUpgrades(int combatItemType)
        {
            return this.m_combatItemUpgrade[combatItemType];
        }

        public LogicArrayList<LogicDataSlot> GetPetUpgrades()
        {
            return this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_PET];
        }

        public LogicArrayList<LogicDataSlot> GetUnits()
        {
            return this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER];
        }

        public LogicArrayList<LogicDataSlot> GetUnitsVillage2()
        {
            return this.m_unitCountVillage2;
        }

        public LogicArrayList<LogicDataSlot> GetUnitsNewVillage2()
        {
            return this.m_unitCountNewVillage2;
        }

        public LogicArrayList<LogicDataSlot> GetSpells()
        {
            return this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL];
        }

        public LogicArrayList<LogicDataSlot> GetResourceCaps()
        {
            return this.m_resourceCap;
        }

        public void SetMissionCompleted(LogicData data, bool state)
        {
            LogicBitList completedMissions = data.GetDataType() == LogicDataType.CAPITAL_MISSION ? this.m_completedCapitalMissions : this.m_completedMissions;
            completedMissions.Set(data.GetInstanceID(), state);
        }

        public bool IsMissionCompleted(LogicData data)
        {
            if (data == null)
            {
                return false;
            }

            LogicBitList completedMissions = data.GetDataType() == LogicDataType.CAPITAL_MISSION ? this.m_completedCapitalMissions : this.m_completedMissions;
            return completedMissions.Get(data.GetInstanceID());
        }

        public int GetAchievementProgress(LogicAchievementData data)
        {
            int index = -1;

            for (int i = 0; i < this.m_achievementProgress.Size(); i++)
            {
                if (this.m_achievementProgress[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                return this.m_achievementProgress[index].GetCount();
            }

            return 0;
        }

        public void SetAchievementProgress(LogicAchievementData data, int count)
        {
            int index = -1;

            for (int i = 0; i < this.m_achievementProgress.Size(); i++)
            {
                if (this.m_achievementProgress[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                this.m_achievementProgress[index].SetCount(count);
            }
            else
            {
                this.m_achievementProgress.Add(new LogicDataSlot(data, count));
            }
        }

        public void SetAchievementRewardClaimed(LogicAchievementData data, bool claimed)
        {
            int index = -1;

            for (int i = 0; i < this.m_achievementRewardClaimed.Size(); i++)
            {
                if (this.m_achievementRewardClaimed[i] == data)
                {
                    index = i;
                    break;
                }
            }

            if (claimed)
            {
                if (index == -1)
                {
                    this.m_achievementRewardClaimed.Add(data);
                }
            }
            else
            {
                if (index != -1)
                {
                    this.m_achievementRewardClaimed.Remove(index);
                }
            }
        }

        public int GetAchievementRewardClaimedCount()
        {
            return this.m_achievementRewardClaimed.Size();
        }

        public bool IsAchievementRewardClaimed(LogicAchievementData data)
        {
            int index = -1;

            for (int i = 0; i < this.m_achievementRewardClaimed.Size(); i++)
            {
                if (this.m_achievementRewardClaimed[i] == data)
                {
                    index = i;
                    break;
                }
            }

            return index != -1;
        }

        public bool IsAchievementCompleted(LogicAchievementData data)
        {
            int index = -1;
            int progressCount = 0;

            for (int i = 0; i < this.m_achievementProgress.Size(); i++)
            {
                if (this.m_achievementProgress[i].GetData() == data)
                {
                    index = i;
                    break;
                }
            }

            if (index != -1)
            {
                progressCount = this.m_achievementProgress[index].GetCount();
            }

            return progressCount >= data.GetActionCount();
        }

        public int GetTownHallLevel()
        {
            return this.m_townHallLevel;
        }

        public int GetTownHallLevel(int villageType)
        {
            return villageType == 0 ? this.m_townHallLevel : this.m_townHallLevelVillage2;
        }

        public void SetTownHallLevel(int level)
        {
            this.m_townHallLevel = level;
        }

        public int GetVillage2TownHallLevel()
        {
            return this.m_townHallLevelVillage2;
        }

        public void SetVillage2TownHallLevel(int level)
        {
            this.m_townHallLevelVillage2 = level;
        }

        public int GetAllianceCastleLevel()
        {
            return this.m_allianceCastleLevel;
        }

        public void SetAllianceCastleLevel(int level)
        {
            this.m_allianceCastleLevel = level;

            if (this.m_allianceCastleLevel == -1)
            {
                this.m_allianceCastleTotalCapacity = 0;
                this.m_allianceCastleTotalSpellCapacity = 0;
                this.m_allianceCastleTotalSiegeMachineCapacity = 0;
            }
            else
            {
                LogicBuildingData allianceCastleData = LogicDataTables.GetAllianceCastleData();

                this.m_allianceCastleTotalCapacity = allianceCastleData.GetUnitStorageCapacity(level);
                this.m_allianceCastleTotalSpellCapacity = allianceCastleData.GetAltUnitStorageCapacity(level);
                this.m_allianceCastleTotalSiegeMachineCapacity = (byte) allianceCastleData.GetCombatStorageCapacity(level, LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE);
            }
        }

        public bool HasAllianceCastle()
        {
            return this.m_allianceCastleLevel != -1;
        }

        public int GetAllianceCastleTotalCapacity()
        {
            return this.m_allianceCastleTotalCapacity;
        }

        public int GetAllianceCastleTotalCapacity(int combatItemType)
        {
            switch (combatItemType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    return this.m_allianceCastleTotalCapacity;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    return this.m_allianceCastleTotalSpellCapacity;
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    return this.m_allianceCastleTotalSiegeMachineCapacity;
                default:
                    return 0;
            }
        }

        public int GetAllianceCastleTotalSpellCapacity()
        {
            return this.m_allianceCastleTotalSpellCapacity;
        }

        public int GetAllianceCastleUsedCapacity()
        {
            return this.GetAllianceCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER);
        }

        /// <summary>Housing of the units that go into the next battle. v17.360.13 LogicAvatar::getAllianceCastleUsedCapacity (0x100743590)</summary>
        public int GetAllianceCastleUsedCapacity(int combatItemType)
        {
            int usedCapacity = 0;

            for (int i = 0; i < this.m_battleAllianceUnitCount.Size(); i++)
            {
                LogicUnitSlot slot = this.m_battleAllianceUnitCount[i];
                LogicCombatItemData data = (LogicCombatItemData) slot.GetData();

                if (slot.GetCount() >= 1 && data.GetProductionQueueType() == combatItemType)
                {
                    usedCapacity += data.GetHousingSpace() * slot.GetCount();
                }
            }

            return usedCapacity;
        }

        public int GetAllianceCastleUsedSpellCapacity()
        {
            return this.GetAllianceCastleUsedCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL);
        }

        public int GetAllianceCastleFreeCapacity()
        {
            return this.m_allianceCastleTotalCapacity - this.GetAllianceCastleUsedCapacity();
        }

        /// <summary>Free clan castle housing for one combat item type.</summary>
        public int GetAllianceCastleFreeCapacity(int combatItemType)
        {
            switch (combatItemType)
            {
                case LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER:
                    return this.GetAllianceCastleFreeCapacity();
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                    return this.GetAllianceCastleFreeSpellCapacity();
                case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                    return this.m_allianceCastleTotalSiegeMachineCapacity - this.GetAllianceCastleUsedSiegeMachineCapacity();
                default:
                    return 0;
            }
        }

        public bool HasAnyFreeAllianceCastleCapacity()
        {
            return this.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) > 0 ||
                   this.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) > 0 ||
                   this.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) > 0;
        }

        public int GetAllianceCastleFreeSpellCapacity()
        {
            return this.m_allianceCastleTotalSpellCapacity - this.GetAllianceCastleUsedSpellCapacity();
        }

        /// <summary>v17.360.13 LogicAvatar::calculateStrength (0x100745720)</summary>
        public int CalculateStrength(int villageType)
        {
            LogicComponentManager componentManager = this.m_level.GetComponentManagerById(villageType);

            LogicArrayList<LogicPetData> pets = new LogicArrayList<LogicPetData>();
            LogicArrayList<LogicHeroData> heroes = new LogicArrayList<LogicHeroData>();
            LogicArrayList<LogicCharacterItemData> characterItems = new LogicArrayList<LogicCharacterItemData>();
            LogicArrayList<LogicCharacterData> characters = new LogicArrayList<LogicCharacterData>();
            LogicArrayList<LogicSpellData> spells = new LogicArrayList<LogicSpellData>();

            this.AddPetsUnlocked(villageType, pets);
            int[] petLevels = new int[pets.Size()];

            for (int i = 0; i < petLevels.Length; i++)
            {
                petLevels[i] = this.GetUnitUpgradeLevel(pets[i]);
            }

            this.AddHeroesUnlocked(villageType, heroes);
            int[] heroLevels = new int[heroes.Size()];

            for (int i = 0; i < heroLevels.Length; i++)
            {
                heroLevels[i] = this.GetUnitUpgradeLevel(heroes[i]);
            }

            this.AddCharacterItemsUnlocked(characterItems);
            int[] characterItemLevels = new int[characterItems.Size()];

            for (int i = 0; i < characterItemLevels.Length; i++)
            {
                characterItemLevels[i] = this.GetCharacterItemUpgradeLevel(characterItems[i]);
            }

            this.AddUnitsUnlocked(componentManager, villageType, characters);
            int[] characterLevels = new int[characters.Size()];

            for (int i = 0; i < characterLevels.Length; i++)
            {
                characterLevels[i] = this.GetUnitUpgradeLevel(characters[i]);
            }

            this.AddSpellsUnlocked(componentManager, villageType, spells);
            int[] spellLevels = new int[spells.Size()];

            for (int i = 0; i < spellLevels.Length; i++)
            {
                spellLevels[i] = this.GetUnitUpgradeLevel(spells[i]);
            }

            int spellForgeLevel = componentManager.GetMaxSpellForgeLevel();
            int miniSpellForgeLevel = componentManager.GetMaxMiniSpellForgeLevel();
            int spellCapacity = 0;

            if (spellForgeLevel != -1)
            {
                spellCapacity += LogicDataTables.GetBuildingByName("Spell Forge", null).GetAltUnitStorageCapacity(spellForgeLevel);
            }

            if (miniSpellForgeLevel != -1)
            {
                spellCapacity += LogicDataTables.GetBuildingByName("Mini Spell Factory", null).GetAltUnitStorageCapacity(miniSpellForgeLevel);
            }

            return (int) LogicStrengthUtil.CalculateAttackStrengthTotal(this.m_townHallLevel, villageType == 0 ? this.m_allianceCastleLevel : -1, pets, petLevels,
                                                                        heroes, heroLevels, characters, characterLevels, componentManager.GetTotalMaxHousing(0),
                                                                        spells, spellLevels, spellCapacity, characterItems, characterItemLevels);
        }

        /// <summary>v17.360.13 LogicAvatar::addPetsUnlocked (0x100745ADC)</summary>
        private void AddPetsUnlocked(int villageType, LogicArrayList<LogicPetData> pets)
        {
            LogicBuilding petShop = this.m_level.GetGameObjectManagerAt(0).GetPetShop();

            if (petShop == null)
            {
                return;
            }

            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.PET);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicPetData data = (LogicPetData) table.GetItemAt(i);

                if (!data.IsDeprecated() && data.GetVillageType() == villageType && petShop.GetUpgradeLevel() >= data.GetRequiredLaboratoryLevel(0))
                {
                    pets.Add(data);
                }
            }
        }

        /// <summary>v17.360.13 LogicAvatar::addHeroesUnlocked (0x100745C80)</summary>
        private void AddHeroesUnlocked(int villageType, LogicArrayList<LogicHeroData> heroes)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.HERO);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicHeroData data = (LogicHeroData) table.GetItemAt(i);

                if (data.IsProductionEnabled() && data.GetVillageType() == villageType && this.GetHeroState(data) != 0)
                {
                    heroes.Add(data);
                }
            }
        }

        /// <summary>v17.360.13 LogicAvatar::addCharacterItemsUnlocked (0x100745E1C)</summary>
        private void AddCharacterItemsUnlocked(LogicArrayList<LogicCharacterItemData> characterItems)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER_ITEM);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterItemData data = (LogicCharacterItemData) table.GetItemAt(i);

                if (this.IsCharacterItemUnlocked(data))
                {
                    characterItems.Add(data);
                }
            }
        }

        /// <summary>v17.360.13 LogicAvatar::addUnitsUnlocked (0x100746020), for all of them and not only for those that can be donated.</summary>
        private void AddUnitsUnlocked(LogicComponentManager componentManager, int villageType, LogicArrayList<LogicCharacterData> characters)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.CHARACTER);

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) table.GetItemAt(i);

                if (data.IsProductionEnabled() && !data.IsEnableByCalendar() && data.GetVillageType() == villageType &&
                    (data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER ||
                     data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE) &&
                    data.IsUnlockedForProductionHouseLevel(componentManager.GetMaxUnitProductionBuildingLevel(data.GetProductionHouseData()), this.m_level))
                {
                    characters.Add(data);
                }
            }
        }

        /// <summary>v17.360.13 LogicAvatar::addSpellsUnlocked (0x1007462B8), for all of them and not only for those that can be donated.</summary>
        private void AddSpellsUnlocked(LogicComponentManager componentManager, int villageType, LogicArrayList<LogicSpellData> spells)
        {
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SPELL);
            int spellForgeLevel = componentManager.GetMaxSpellForgeLevel();
            int miniSpellForgeLevel = componentManager.GetMaxMiniSpellForgeLevel();

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicSpellData data = (LogicSpellData) table.GetItemAt(i);

                if (data.IsProductionEnabled() && !data.IsEnableByCalendar() && data.GetVillageType() == villageType &&
                    data.IsUnlockedForProductionHouseLevel(data.GetUnitOfType() == 1 ? spellForgeLevel : miniSpellForgeLevel, this.m_level))
                {
                    spells.Add(data);
                }
            }
        }

        public virtual LogicJSONObject CreateJson()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            foreach ((string key, LogicArrayList<LogicDataSlot> slots) in new[]
                     {
                         ("m_pHeroRegenTime", this.m_heroRegenTime),
                         ("m_pHeroRegenTimeSecondary", this.m_heroRegenTimeSecondary),
                         ("m_pHeroState", this.m_heroState),
                         ("m_pHeroMode", this.m_heroMode),
                         ("m_pPreviousHeroMode", this.m_previousHeroMode),
                         ("m_pResourceCount", this.m_resourceCount),
                         ("m_pResourceCap", this.m_resourceCap),
                         ("m_pNpcStars", this.m_npcStars),
                         ("m_pLootedNpcGold", this.m_lootedNpcGold),
                         ("m_pLootedNpcElixir", this.m_lootedNpcElixir),
                         ("m_pLootedNpcDarkElixir", this.m_lootedNpcDarkElixir),
                         ("m_pDeployStepDisable", this.m_deployStepDisable),
                         ("m_pAchievementProgress", this.m_achievementProgress),
                         ("m_pUnitCounterForEvent", this.m_unitCounterForEvent),
                         ("m_pFreeUnitCount", this.m_freeUnitCount),
                         ("m_pBoosterCount", this.m_boosterCount),
                         ("m_pSelectedSkin", this.m_selectedSkin),
                         ("m_pCharacterItemUpgrade", this.m_characterItemUpgrade),
                         ("m_pCharacterItemEquippedSlot", this.m_characterItemEquippedSlot),
                         ("m_pCharacterItemInteractionState", this.m_characterItemInteractionState)
                     })
            {
                if (slots.Size() >= 1)
                {
                    jsonObject.Put(key, LogicDataSlot.WriteToJSON(slots, false));
                }
            }

            foreach ((string key, LogicArrayList<LogicDataPair> pairs) in new[]
                     {
                         ("m_pSelectedPet", this.m_selectedPet),
                         ("m_builderBaseChangedUnitSlots", this.m_builderBaseChangedUnitSlots),
                         ("m_pCharacterItemEquippedCharacter", this.m_characterItemEquippedCharacter)
                     })
            {
                if (pairs.Size() >= 1)
                {
                    jsonObject.Put(key, LogicDataPair.WriteToJSON(pairs, false));
                }
            }

            foreach ((string key, LogicArrayList<LogicData> datas) in new[]
                     {
                         ("m_pHomeVillageHeroLineUp", this.m_homeVillageHeroLineUp),
                         ("m_pAchievementRewardClaimed", this.m_achievementRewardClaimed),
                         ("m_pOwnedBuildingParts", this.m_ownedBuildingParts),
                         ("m_pCharacterItemClaimed", this.m_characterItemClaimed)
                     })
            {
                if (datas.Size() >= 1)
                {
                    LogicJSONArray dataArray = new LogicJSONArray(datas.Size());

                    for (int i = 0; i < datas.Size(); i++)
                    {
                        dataArray.Add(datas[i] != null ? new LogicJSONNumber(datas[i].GetGlobalID()) : new LogicJSONNull());
                    }

                    jsonObject.Put(key, dataArray);
                }
            }

            if (this.m_variables.Size() >= 1)
            {
                LogicJSONArray variableArray = new LogicJSONArray(this.m_variables.Size());

                for (int i = 0; i < this.m_variables.Size(); i++)
                {
                    variableArray.Add(new LogicJSONNumber(this.m_variables[i]));
                }

                jsonObject.Put("m_pVariables", variableArray);
            }

            if (this.m_builderBaseUnitSlots.Size() >= 1)
            {
                LogicJSONArray unitSlotArray = new LogicJSONArray(this.m_builderBaseUnitSlots.Size());

                for (int i = 0; i < this.m_builderBaseUnitSlots.Size(); i++)
                {
                    LogicJSONObject unitSlotObject = new LogicJSONObject();
                    this.m_builderBaseUnitSlots[i].Save(unitSlotObject);
                    unitSlotArray.Add(unitSlotObject);
                }

                jsonObject.Put("m_builderBaseUnitSlots", unitSlotArray);
            }

            if (this.m_upgradingPet != null)
            {
                LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "m_pUpgradingPet", this.m_upgradingPet);
            }

            if (this.m_selectedBuilderBaseHero != null)
            {
                LogicJSONHelper.PutDataToObjectAsInt(jsonObject, "m_pSelectedBuilderBaseHero", this.m_selectedBuilderBaseHero);
            }

            LogicJSONHelper.SetInt(jsonObject, "m_allianceCastleLevel", this.m_allianceCastleLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceCastleTotalCapacity", this.m_allianceCastleTotalCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceCastleUsedCapacity", this.m_allianceCastleUsedCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceCastleTotalSpellCapacity", this.m_allianceCastleTotalSpellCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceCastleUsedSpellCapacity", this.m_allianceCastleUsedSpellCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceCastleTotalSiegeMachineCapacity", this.m_allianceCastleTotalSiegeMachineCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_allianceCastleUsedSiegeMachineCapacity", this.m_allianceCastleUsedSiegeMachineCapacity);
            LogicJSONHelper.SetInt(jsonObject, "m_townHallLevel", this.m_townHallLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_townHallLevelVillage2", this.m_townHallLevelVillage2);
            LogicJSONHelper.SetInt(jsonObject, "m_laboratoryLevel", this.m_laboratoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_laboratoryLevelVillage2", this.m_laboratoryLevelVillage2);
            LogicJSONHelper.SetInt(jsonObject, "m_petShopLevel", this.m_petShopLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_recoveryBuildingLevel", this.m_recoveryBuildingLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_barrackLevel", this.m_barrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_darkBarrackLevel", this.m_darkBarrackLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_spellFactoryLevel", this.m_spellFactoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_darkSpellFactoryLevel", this.m_darkSpellFactoryLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_workshopLevel", this.m_workshopLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_blacksmithLevel", this.m_blacksmithLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_heroTavernLevel", this.m_heroTavernLevel);
            LogicJSONHelper.SetInt(jsonObject, "m_numHeroSlots", this.m_numHeroSlots);
            LogicJSONHelper.SetBool(jsonObject, "m_consumableMaxOutTroops", this.m_consumableMaxOutTroops);
            LogicJSONHelper.SetBool(jsonObject, "m_consumableMaxOutSpells", this.m_consumableMaxOutSpells);
            LogicJSONHelper.SetBool(jsonObject, "m_consumableMaxOutHeroes", this.m_consumableMaxOutHeroes);
            LogicJSONHelper.SetBool(jsonObject, "m_consumableMaxOutEquipment", this.m_consumableMaxOutEquipment);
            LogicJSONHelper.SetBool(jsonObject, "m_consumableMaxOutPets", this.m_consumableMaxOutPets);
            LogicJSONHelper.SetBool(jsonObject, "m_allowDirectHeroControlWhenAttacked", this.m_allowDirectHeroControlWhenAttacked);

            return jsonObject;
        }

        public virtual void ParseJson(LogicJSONObject jsonObject)
        {
            if (jsonObject == null)
            {
                Debugger.Error("Null JSON given to load.");
            }

            foreach ((string key, LogicArrayList<LogicDataSlot> slots) in new[]
                     {
                         ("m_pHeroRegenTime", this.m_heroRegenTime),
                         ("m_pHeroRegenTimeSecondary", this.m_heroRegenTimeSecondary),
                         ("m_pHeroState", this.m_heroState),
                         ("m_pHeroMode", this.m_heroMode),
                         ("m_pPreviousHeroMode", this.m_previousHeroMode),
                         ("m_pResourceCount", this.m_resourceCount),
                         ("m_pResourceCap", this.m_resourceCap),
                         ("m_pNpcStars", this.m_npcStars),
                         ("m_pLootedNpcGold", this.m_lootedNpcGold),
                         ("m_pLootedNpcElixir", this.m_lootedNpcElixir),
                         ("m_pLootedNpcDarkElixir", this.m_lootedNpcDarkElixir),
                         ("m_pDeployStepDisable", this.m_deployStepDisable),
                         ("m_pAchievementProgress", this.m_achievementProgress),
                         ("m_pUnitCounterForEvent", this.m_unitCounterForEvent),
                         ("m_pFreeUnitCount", this.m_freeUnitCount),
                         ("m_pBoosterCount", this.m_boosterCount),
                         ("m_pSelectedSkin", this.m_selectedSkin),
                         ("m_pCharacterItemUpgrade", this.m_characterItemUpgrade),
                         ("m_pCharacterItemEquippedSlot", this.m_characterItemEquippedSlot),
                         ("m_pCharacterItemInteractionState", this.m_characterItemInteractionState)
                     })
            {
                LogicDataSlot.ReadFromJSON(jsonObject.GetJSONArray(key), slots);
            }

            foreach ((string key, LogicArrayList<LogicDataPair> pairs) in new[]
                     {
                         ("m_pSelectedPet", this.m_selectedPet),
                         ("m_builderBaseChangedUnitSlots", this.m_builderBaseChangedUnitSlots),
                         ("m_pCharacterItemEquippedCharacter", this.m_characterItemEquippedCharacter)
                     })
            {
                LogicDataPair.ReadFromJSON(jsonObject.GetJSONArray(key), pairs);
            }

            foreach ((string key, LogicDataType dataType, LogicArrayList<LogicData> datas) in new[]
                     {
                         ("m_pHomeVillageHeroLineUp", LogicDataType.HERO, this.m_homeVillageHeroLineUp),
                         ("m_pAchievementRewardClaimed", LogicDataType.ACHIEVEMENT, this.m_achievementRewardClaimed),
                         ("m_pOwnedBuildingParts", LogicDataType.BUILDING_PART, this.m_ownedBuildingParts),
                         ("m_pCharacterItemClaimed", LogicDataType.CHARACTER_ITEM, this.m_characterItemClaimed)
                     })
            {
                LogicJSONArray dataArray = jsonObject.GetJSONArray(key);
                datas.Clear();

                for (int i = 0; dataArray != null && i < dataArray.Size(); i++)
                {
                    LogicData data = dataArray.Get(i) is LogicJSONNumber id ? LogicDataTables.GetDataById(id.GetIntValue()) : null;

                    if (data != null && data.GetDataType() != dataType)
                    {
                        Debugger.Error("JSON logic data: required data type mismatch");
                    }

                    datas.Add(data);
                }
            }

            LogicJSONArray variableArray = jsonObject.GetJSONArray("m_pVariables");
            this.m_variables.Clear();

            for (int i = 0; variableArray != null && i < variableArray.Size(); i++)
            {
                this.m_variables.Add(variableArray.Get(i) is LogicJSONNumber value ? value.GetIntValue() : 0);
            }

            LogicJSONArray unitSlotArray = jsonObject.GetJSONArray("m_builderBaseUnitSlots");
            this.m_builderBaseUnitSlots.Clear();

            for (int i = 0; unitSlotArray != null && i < unitSlotArray.Size(); i++)
            {
                LogicBuilderBaseUnitSlot unitSlot = new LogicBuilderBaseUnitSlot();
                unitSlot.Load(unitSlotArray.GetJSONObject(i));
                this.m_builderBaseUnitSlots.Add(unitSlot);
            }

            this.m_upgradingPet = LogicJSONHelper.GetDataFromObject(jsonObject, "m_pUpgradingPet", LogicDataType.PET, null);
            this.m_selectedBuilderBaseHero = (LogicHeroData) LogicJSONHelper.GetDataFromObject(jsonObject, "m_pSelectedBuilderBaseHero", LogicDataType.HERO, null);

            this.m_allianceCastleLevel = LogicJSONHelper.GetInt(jsonObject, "m_allianceCastleLevel", 0);
            this.m_allianceCastleTotalCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceCastleTotalCapacity", 0);
            this.m_allianceCastleUsedCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceCastleUsedCapacity", 0);
            this.m_allianceCastleTotalSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceCastleTotalSpellCapacity", 0);
            this.m_allianceCastleUsedSpellCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceCastleUsedSpellCapacity", 0);
            this.m_allianceCastleTotalSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceCastleTotalSiegeMachineCapacity", 0);
            this.m_allianceCastleUsedSiegeMachineCapacity = LogicJSONHelper.GetInt(jsonObject, "m_allianceCastleUsedSiegeMachineCapacity", 0);
            this.m_townHallLevel = LogicJSONHelper.GetInt(jsonObject, "m_townHallLevel", 0);
            this.m_townHallLevelVillage2 = LogicJSONHelper.GetInt(jsonObject, "m_townHallLevelVillage2", 0);
            this.m_laboratoryLevel = LogicJSONHelper.GetInt(jsonObject, "m_laboratoryLevel", 0);
            this.m_laboratoryLevelVillage2 = LogicJSONHelper.GetInt(jsonObject, "m_laboratoryLevelVillage2", 0);
            this.m_petShopLevel = LogicJSONHelper.GetInt(jsonObject, "m_petShopLevel", 0);
            this.m_recoveryBuildingLevel = LogicJSONHelper.GetInt(jsonObject, "m_recoveryBuildingLevel", 0);
            this.m_barrackLevel = LogicJSONHelper.GetInt(jsonObject, "m_barrackLevel", 0);
            this.m_darkBarrackLevel = LogicJSONHelper.GetInt(jsonObject, "m_darkBarrackLevel", 0);
            this.m_spellFactoryLevel = LogicJSONHelper.GetInt(jsonObject, "m_spellFactoryLevel", 0);
            this.m_darkSpellFactoryLevel = LogicJSONHelper.GetInt(jsonObject, "m_darkSpellFactoryLevel", 0);
            this.m_workshopLevel = LogicJSONHelper.GetInt(jsonObject, "m_workshopLevel", 0);
            this.m_blacksmithLevel = LogicJSONHelper.GetInt(jsonObject, "m_blacksmithLevel", 0);
            this.m_heroTavernLevel = LogicJSONHelper.GetInt(jsonObject, "m_heroTavernLevel", 0);
            this.m_numHeroSlots = LogicJSONHelper.GetInt(jsonObject, "m_numHeroSlots", 0);
            this.m_consumableMaxOutTroops = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutTroops");
            this.m_consumableMaxOutSpells = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutSpells");
            this.m_consumableMaxOutHeroes = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutHeroes");
            this.m_consumableMaxOutEquipment = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutEquipment");
            this.m_consumableMaxOutPets = LogicJSONHelper.GetBool(jsonObject, "m_consumableMaxOutPets");
            this.m_allowDirectHeroControlWhenAttacked = LogicJSONHelper.GetBool(jsonObject, "m_allowDirectHeroControlWhenAttacked");
        }

        public abstract LogicLeagueData GetLeagueTypeData();
        public abstract void SaveToReplay(LogicJSONObject jsonObject);
        public abstract void SaveSnapShot(LogicJSONObject jsonObject, LogicArrayList<LogicDataSlot> resources, LogicArrayList<LogicUnitSlot> allianceUnits, bool saveResources);
        public abstract void LoadForReplay(LogicJSONObject jsonObject);
    }

    public enum LogicAvatarAllianceRole
    {
        MEMBER = 1,
        LEADER,
        ELDER,
        CO_LEADER
    }
}
