namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicNpcAvatar : LogicAvatar
    {
        private LogicNpcData m_npcData;
        private LogicNpcData.LogicCalendarEventNpcData m_value560;
        private int m_lootMultiplier; // in percent

        // The army that a trainer gives to the player, null without one.
        private LogicArrayList<LogicUnitSlot> m_fixedArmyUnits;
        private LogicArrayList<LogicUnitSlot> m_fixedArmyAllianceUnits;

        public LogicNpcAvatar()
        {
            this.InitBase();
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_npcData = null;
            this.m_value560 = null;
            this.m_lootMultiplier = 0;
            this.m_fixedArmyUnits = null;
            this.m_fixedArmyAllianceUnits = null;
        }

        /// <summary>The avatar when it is an NPC that gives the player a fixed army, else null.</summary>
        public static LogicNpcAvatar GetTrainerAvatar(LogicAvatar avatar)
        {
            return avatar != null && avatar.IsNpcAvatar() && ((LogicNpcAvatar) avatar).m_fixedArmyUnits != null ? (LogicNpcAvatar) avatar : null;
        }

        public LogicArrayList<LogicUnitSlot> GetFixedArmyUnits()
        {
            return this.m_fixedArmyUnits;
        }

        public LogicArrayList<LogicUnitSlot> GetFixedArmyAllianceUnits()
        {
            return this.m_fixedArmyAllianceUnits;
        }

        public LogicNpcData GetNpcData()
        {
            return this.m_npcData;
        }

        public override int GetExpLevel()
        {
            return this.m_npcData.GetExpLevel();
        }

        public bool GetFixedArmyHasAllianceTroops()
        {
            if (this.m_fixedArmyAllianceUnits != null)
            {
                for (int i = 0; i < this.m_fixedArmyAllianceUnits.Size(); i++)
                {
                    LogicUnitSlot slot = this.m_fixedArmyAllianceUnits[i];

                    if (((LogicCombatItemData) slot.GetData()).GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER && slot.GetCount() > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public int GetDefaultUnitLevel(LogicCombatItemData data)
        {
            int laboratoryLevel = LogicDataTables.GetLaboratoryData().GetMaxUpgradeLevelForTownHallLevel(this.m_townHallLevel);

            return LogicMath.Min(data.GetMaxUpgradeLevelForLaboratoryLevel(laboratoryLevel), data.GetUpgradeLevelCount() - 1);
        }

        public int GetFixedArmyUnitCount(LogicCombatItemData data)
        {
            LogicUnitSlot slot = this.GetFixedArmyUnitSlot(data);
            return slot != null ? slot.GetCount() : 0;
        }

        /// <summary>The first slot of the unit, null when the fixed army does not have it.</summary>
        public LogicUnitSlot GetFixedArmyUnitSlot(LogicCombatItemData data)
        {
            if (this.m_fixedArmyUnits == null)
            {
                Debugger.Warning("Fixed army is missing!");
                return null;
            }

            for (int i = 0; i < this.m_fixedArmyUnits.Size(); i++)
            {
                if (this.m_fixedArmyUnits[i].GetData() == data)
                {
                    return this.m_fixedArmyUnits[i];
                }
            }

            return null;
        }

        public LogicSkinData GetFixedArmySkin(LogicCharacterData data)
        {
            LogicArrayList<LogicSkinData> skins = this.m_npcData.GetFixedArmySkins();

            for (int i = 0; i < skins.Size(); i++)
            {
                if (skins[i].GetCharacter() == data)
                {
                    return skins[i];
                }
            }

            return null;
        }

        /// <summary>The hero that a Builder Base attack brings at this stage, null without one.</summary>
        public LogicHeroData GetFixedArmyHeroStage(int stage)
        {
            if (this.m_fixedArmyUnits != null)
            {
                for (int i = 0; i < this.m_fixedArmyUnits.Size(); i++)
                {
                    if (this.m_fixedArmyUnits[i].GetData() is LogicHeroData heroData && this.m_fixedArmyUnits[i].GetCount() == stage)
                    {
                        return heroData;
                    }
                }
            }

            return null;
        }

        /// <summary>The level that the troops of a hero ability have: that of the fixed army, else the last one for the town hall.</summary>
        /// <param name="characterData">null for the troop that the ability of the hero summons</param>
        public int GetHeroSummonTroopLevel(LogicHeroData heroData, LogicCharacterData characterData)
        {
            LogicCharacterData data = characterData ?? heroData.GetAbilitySummonTroop();

            if (data == null)
            {
                return 0;
            }

            LogicUnitSlot slot = this.GetFixedArmyUnitSlot(data);
            return slot != null ? slot.GetLevel() : this.GetDefaultUnitLevel(data);
        }

        public override string GetName()
        {
            return this.m_npcData.GetPlayerName();
        }

        public override string GetAllianceName()
        {
            return this.m_npcData.GetAllianceName();
        }

        public override int GetAllianceBadgeInfo()
        {
            return this.m_npcData.GetAllianceBadge();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_lootMultiplier);
            encoder.WriteBoolean(this.m_value560 != null);
            if (this.m_value560 != null)
                this.m_value560.Encode(encoder);
            else
                ByteStreamHelper.WriteDataReference(encoder, this.m_npcData);
        }

        public void Decode(ByteStream stream)
        {
            int lootMultiplier = stream.ReadVInt();

            this.m_value560 = null;
            if (stream.ReadBoolean())
            {
                this.m_value560 = new LogicNpcData.LogicCalendarEventNpcData();
                this.m_value560.Decode(stream);
                this.SetNpcData(this.m_value560, lootMultiplier);
            }
            else
            {
                this.SetNpcData((LogicNpcData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.NPC), lootMultiplier);
            }
        }

        /// <param name="townHallLevel">of the player: a challenge has less loot for a low one</param>
        public static LogicNpcAvatar GetNpcAvatar(LogicNpcData data, int townHallLevel)
        {
            LogicNpcAvatar npcAvatar = new LogicNpcAvatar();
            if (data is LogicNpcData.LogicCalendarEventNpcData challenge)
                npcAvatar.m_value560 = challenge.Clone();

            npcAvatar.SetNpcData(data, data.GetLootMultiplier(townHallLevel));
            return npcAvatar;
        }

        public static LogicNpcAvatar GetNpcAvatar(LogicNpcData data)
        {
            LogicNpcAvatar npcAvatar = new LogicNpcAvatar();
            npcAvatar.SetNpcData(data, 100);
            return npcAvatar;
        }

        public override bool IsNpcAvatar()
        {
            return true;
        }

        public override LogicLeagueData GetLeagueTypeData()
        {
            return null;
        }

        public override void SaveToReplay(LogicJSONObject jsonObject)
        {
        }

        public override void SaveSnapShot(LogicJSONObject jsonObject, LogicArrayList<LogicDataSlot> resources, LogicArrayList<LogicUnitSlot> allianceUnits, bool saveResources)
        {
        }

        public override void LoadForReplay(LogicJSONObject jsonObject)
        {
        }

        /// <summary>
        ///     Writes an attack with the fixed army: the attacker is the player with the army of this NPC, the defender the village of the NPC.
        /// </summary>
        public void SaveToReplay(LogicClientAvatar attackerAvatar, LogicAvatar homeOwnerAvatar, LogicJSONObject attackerObject, LogicJSONObject defenderObject,
                                 LogicJSONObject levelObject)
        {
            LogicJSONHelper.SetString(attackerObject, "name", attackerAvatar.GetName());
            LogicJSONHelper.SetString(defenderObject, "name", this.GetName() ?? string.Empty);
            LogicJSONHelper.SetString(attackerObject, "alliance_name", attackerAvatar.GetAllianceName() ?? string.Empty);
            LogicJSONHelper.SetString(defenderObject, "alliance_name", this.GetAllianceName() ?? string.Empty);

            if (attackerAvatar.IsInAlliance())
            {
                LogicJSONHelper.SetInt(attackerObject, "badge_id", attackerAvatar.GetAllianceBadgeInfo());
                LogicJSONHelper.SetInt(attackerObject, "alliance_exp_level", attackerAvatar.GetAllianceExpLevel());
            }

            LogicJSONHelper.SetInt(defenderObject, "badge_id", this.GetAllianceBadgeInfo());
            LogicJSONHelper.SetInt(defenderObject, "alliance_exp_level", 0);
            LogicJSONHelper.SetInt(attackerObject, "league_type", attackerAvatar.GetLeagueType());

            if (attackerAvatar.GetId() != null)
            {
                LogicJSONHelper.SetInt(attackerObject, "avatar_id_high", attackerAvatar.GetId().GetHigherInt());
                LogicJSONHelper.SetInt(attackerObject, "avatar_id_low", attackerAvatar.GetId().GetLowerInt());
            }

            int homeType = LogicVillageBackgroundData.HOME_TYPE_NPC;

            if (this.m_npcData.UseFullMapSize())
            {
                homeType = this.m_npcData.GetCapitalDistrict() != null ? LogicVillageBackgroundData.HOME_TYPE_CAPITAL : LogicVillageBackgroundData.HOME_TYPE_HOME;
            }

            LogicJSONHelper.SetInt(levelObject, "npc_home_type", homeType);

            if (this.m_npcData.GetCapitalDistrict() != null)
            {
                levelObject.Put("capital_district", new LogicJSONNumber(this.m_level.GetValue1296().GetGlobalID()));
            }

            LogicArrayList<LogicDataSlot> heroStates = new LogicArrayList<LogicDataSlot>();
            LogicArrayList<LogicDataSlot> heroModes = new LogicArrayList<LogicDataSlot>();
            LogicArrayList<LogicDataSlot> skins = new LogicArrayList<LogicDataSlot>();

            if (this.m_fixedArmyUnits != null)
            {
                LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();
                LogicArrayList<LogicDataSlot> spells = new LogicArrayList<LogicDataSlot>();
                LogicArrayList<LogicDataSlot> siegeMachines = new LogicArrayList<LogicDataSlot>();
                LogicArrayList<LogicDataSlot> unitUpgrades = new LogicArrayList<LogicDataSlot>();
                LogicArrayList<LogicDataSlot> spellUpgrades = new LogicArrayList<LogicDataSlot>();
                LogicArrayList<LogicDataSlot> siegeMachineUpgrades = new LogicArrayList<LogicDataSlot>();
                LogicArrayList<LogicDataSlot> heroUpgrades = new LogicArrayList<LogicDataSlot>();
                LogicArrayList<LogicCharacterData> summonedTroops = new LogicArrayList<LogicCharacterData>();
                LogicJSONArray heroLineUpArray = new LogicJSONArray();

                for (int i = 0; i < this.m_fixedArmyUnits.Size(); i++)
                {
                    LogicUnitSlot slot = this.m_fixedArmyUnits[i];
                    LogicCombatItemData data = (LogicCombatItemData) slot.GetData();

                    if (data == null)
                    {
                        continue;
                    }

                    // The level of a super troop is that of its original.
                    LogicCombatItemData upgradeData = data;
                    int combatItemType = data.GetProductionQueueType();
                    int upgLevel = slot.GetLevel();

                    if (data.IsEnabledBySuperLicence())
                    {
                        upgradeData = LogicSuperLicenceData.FindLicenceGivingItem(data).GetOriginal();
                        upgLevel += data.GetVisualUpgradeLevel(0);
                    }

                    switch (combatItemType)
                    {
                        case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                            spellUpgrades.Add(new LogicDataSlot(upgradeData, upgLevel));
                            break;
                        case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                            siegeMachineUpgrades.Add(new LogicDataSlot(upgradeData, upgLevel));
                            break;
                        case LogicCombatItemData.COMBAT_ITEM_TYPE_HERO:
                            heroUpgrades.Add(new LogicDataSlot(upgradeData, upgLevel));
                            break;
                        default:
                            if (LogicDataSlot.GetDataIndex(unitUpgrades, upgradeData) == -1)
                            {
                                unitUpgrades.Add(new LogicDataSlot(upgradeData, upgLevel));
                            }
                            else if (LogicDataSlot.GetCount(unitUpgrades, upgradeData) != upgLevel)
                            {
                                Debugger.Warning("Upgrade level mismatch in challenge level");
                            }

                            break;
                    }

                    if (combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_HERO)
                    {
                        LogicArrayList<LogicDataSlot> slots = combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL
                            ? spells
                            : combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE
                                ? siegeMachines
                                : units;

                        slots.Add(new LogicDataSlot(data, slot.GetCount()));

                        if (combatItemType != LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL)
                        {
                            LogicCharacterData characterData = (LogicCharacterData) data;

                            for (int j = 0; j < characterData.GetBunkerUnitTypeCount(); j++)
                            {
                                if (characterData.GetBunkerTroopCount(j, upgLevel) >= 1)
                                {
                                    summonedTroops.Add(characterData.GetBunkerTroopType(j));
                                }
                            }
                        }

                        continue;
                    }

                    LogicHeroData heroData = (LogicHeroData) data;

                    heroLineUpArray.Add(new LogicJSONNumber(heroData.GetGlobalID()));
                    heroStates.Add(new LogicDataSlot(heroData, 3));

                    if (heroData.HasHasAltMode())
                    {
                        heroModes.Add(new LogicDataSlot(heroData, attackerAvatar.GetHeroMode(heroData)));
                    }

                    if (heroData.GetAbilitySummonTroop() != null)
                    {
                        bool summons = false;

                        for (int j = 0; j < 4 && !summons; j++)
                        {
                            // The main and the extra abilities of the first item, then those of the second.
                            LogicCharacterItemData itemData = this.GetEquippedCharacterItemInSlot(heroData, j / 2);
                            LogicArrayList<LogicSpecialAbilityData> abilities =
                                j % 2 == 0 ? itemData.GetMainAbilities(slot.GetLevel()) : itemData.GetExtraAbilities(slot.GetLevel());
                            LogicArrayList<int> abilityLevels =
                                j % 2 == 0 ? itemData.GetMainAbilityLevels(slot.GetLevel()) : itemData.GetExtraAbilityLevels(slot.GetLevel());

                            for (int k = 0; abilities != null && k < abilities.Size() && !summons; k++)
                            {
                                summons = abilities[k].GetCombatData(abilityLevels[k]).GetSpawnedTroop() == heroData.GetAbilitySummonTroop();
                            }
                        }

                        if (summons)
                        {
                            summonedTroops.Add(heroData.GetAbilitySummonTroop());
                        }
                    }

                    LogicSkinData skinData = this.GetFixedArmySkin(heroData);

                    if (skinData != null)
                    {
                        skins.Add(new LogicDataSlot(heroData, skinData.GetGlobalID()));
                    }
                }

                for (int i = 0; i < summonedTroops.Size(); i++)
                {
                    if (LogicDataSlot.GetDataIndex(unitUpgrades, summonedTroops[i]) == -1)
                    {
                        unitUpgrades.Add(new LogicDataSlot(summonedTroops[i], this.GetDefaultUnitLevel(summonedTroops[i])));
                    }
                }

                attackerObject.Put("units", LogicDataSlot.WriteToJSON(units, false));
                attackerObject.Put("spells", LogicDataSlot.WriteToJSON(spells, false));
                attackerObject.Put("sieges", LogicDataSlot.WriteToJSON(siegeMachines, false));
                attackerObject.Put("pets", LogicDataPair.WriteToJSON(this.m_selectedPet, true));
                attackerObject.Put("unit_upgrades", LogicDataSlot.WriteToJSON(unitUpgrades, false));
                attackerObject.Put("spell_upgrades", LogicDataSlot.WriteToJSON(spellUpgrades, false));
                attackerObject.Put("sieges_upgrades", LogicDataSlot.WriteToJSON(siegeMachineUpgrades, false));
                attackerObject.Put("hero_upgrade", LogicDataSlot.WriteToJSON(heroUpgrades, false));
                attackerObject.Put("pet_upgrades", LogicDataSlot.WriteToJSON(this.GetPetUpgrades(), false));
                attackerObject.Put("home_village_hero_line_up", heroLineUpArray);
                attackerObject.Put("character_item_upgrades", LogicDataSlot.WriteToJSON(this.m_characterItemUpgrade, false));
                attackerObject.Put("character_item_equipped_characters", LogicDataPair.WriteToJSON(this.m_characterItemEquippedCharacter, false));
                attackerObject.Put("character_item_equipped_slots", LogicDataSlot.WriteToJSON(this.m_characterItemEquippedSlot, false));
            }

            attackerObject.Put("hero_states", LogicDataSlot.WriteToJSON(heroStates, false));
            attackerObject.Put("hero_modes", LogicDataSlot.WriteToJSON(heroModes, false));
            attackerObject.Put("current_skins", LogicDataSlot.WriteToJSON(skins, false));
            defenderObject.Put("hero_upgrade", LogicDataSlot.WriteToJSON(this.GetCombatItemUpgrades(LogicCombatItemData.COMBAT_ITEM_TYPE_HERO), false));
            defenderObject.Put("current_skins", LogicDataSlot.WriteToJSON(this.m_selectedSkin, false));

            LogicJSONHelper.SetInt(attackerObject, "town_hall_lvl", this.m_townHallLevel);
            LogicJSONHelper.SetInt(defenderObject, "town_hall_lvl", this.m_townHallLevel);
            LogicJSONHelper.SetInt(defenderObject, "castle_lvl", this.m_allianceCastleLevel);

            if (this.m_fixedArmyAllianceUnits != null)
            {
                LogicJSONArray allianceUnitArray = new LogicJSONArray(this.m_fixedArmyAllianceUnits.Size());
                int troopCapacity = 0;
                int spellCapacity = 0;
                int siegeMachineCapacity = 0;

                for (int i = 0; i < this.m_fixedArmyAllianceUnits.Size(); i++)
                {
                    LogicUnitSlot slot = this.m_fixedArmyAllianceUnits[i];
                    LogicCombatItemData data = (LogicCombatItemData) slot.GetData();

                    if (data != null)
                    {
                        LogicJSONObject slotObject = new LogicJSONObject();
                        slot.WriteToJSON(slotObject);
                        allianceUnitArray.Add(slotObject);

                        switch (data.GetProductionQueueType())
                        {
                            case LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL:
                                spellCapacity += slot.GetCount() * data.GetHousingSpace();
                                break;
                            case LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE:
                                siegeMachineCapacity += slot.GetCount() * data.GetHousingSpace();
                                break;
                            default:
                                troopCapacity += slot.GetCount() * data.GetHousingSpace();
                                break;
                        }
                    }
                }

                attackerObject.Put("alliance_units", allianceUnitArray);

                LogicJSONHelper.SetInt(attackerObject, "castle_total", troopCapacity);
                LogicJSONHelper.SetInt(attackerObject, "castle_used", troopCapacity);
                LogicJSONHelper.SetInt(attackerObject, "castle_total_sp", spellCapacity);
                LogicJSONHelper.SetInt(attackerObject, "castle_used_sp", spellCapacity);
                LogicJSONHelper.SetInt(attackerObject, "castle_total_sm", siegeMachineCapacity);
                LogicJSONHelper.SetInt(attackerObject, "castle_used_sm", siegeMachineCapacity);
            }

            if (this.m_allianceUnitCount != null)
            {
                LogicJSONArray allianceUnitArray = new LogicJSONArray(this.m_allianceUnitCount.Size());
                int capacity = 0;

                for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
                {
                    LogicUnitSlot slot = this.m_allianceUnitCount[i];

                    if (slot.GetData() != null)
                    {
                        LogicJSONObject slotObject = new LogicJSONObject();
                        slot.WriteToJSON(slotObject);
                        allianceUnitArray.Add(slotObject);
                        capacity += slot.GetCount() * ((LogicCombatItemData) slot.GetData()).GetHousingSpace();
                    }
                }

                defenderObject.Put("alliance_units", allianceUnitArray);

                LogicJSONHelper.SetInt(defenderObject, "castle_total", capacity);
                LogicJSONHelper.SetInt(defenderObject, "castle_used", capacity);
            }

            LogicArrayList<LogicDataSlot> resources = homeOwnerAvatar.GetResources();
            LogicArrayList<LogicDataSlot> attackerResources = new LogicArrayList<LogicDataSlot>(resources.Size());

            for (int i = 0; i < resources.Size(); i++)
            {
                attackerResources.Add(new LogicDataSlot(resources[i].GetData(), attackerAvatar.GetResourceCount((LogicResourceData) resources[i].GetData())));
            }

            attackerObject.Put("resources", LogicDataSlot.WriteToJSON(attackerResources, false));
            defenderObject.Put("resources", LogicDataSlot.WriteToJSON(resources, false));

            if (this.m_npcData.GetVillageBackgrounds().Size() != 0)
            {
                LogicVillageBackgroundData backgroundData = this.m_npcData.GetVillageBackgrounds()[0];

                if (!backgroundData.IsDefaultBackground() || backgroundData.GetHomeType() == LogicVillageBackgroundData.HOME_TYPE_WAR)
                {
                    LogicJSONArray sceneryArray = new LogicJSONArray();
                    sceneryArray.Add(new LogicJSONNumber(backgroundData.GetGlobalID()));
                    levelObject.Put("npc_replay_sceneries", sceneryArray);
                }
            }

            defenderObject.Put("allow_direct_hero_control", new LogicJSONBoolean(this.m_allowDirectHeroControlWhenAttacked));
        }

        public void SetNpcData(LogicNpcData data, int lootMultiplier)
        {
            this.m_npcData = data;
            this.m_lootMultiplier = lootMultiplier;

            this.SetResourceCount(LogicDataTables.GetGoldData(), data.GetGold(lootMultiplier));
            this.SetResourceCount(LogicDataTables.GetElixirData(), data.GetElixir(lootMultiplier));
            this.SetResourceCount(LogicDataTables.GetDarkElixirData(), data.GetDarkElixir(lootMultiplier));

            this.m_allianceUnitCount = data.GetClonedAllianceUnits();
            this.m_fixedArmyUnits = data.GetClonedFixedArmyUnits();
            this.m_fixedArmyAllianceUnits = data.GetClonedFixedArmyAllianceUnits();

            if (data.GetVillageType() == 1 && this.m_fixedArmyUnits != null)
            {
                LogicDataTable slotTable = LogicDataTables.GetTable(LogicDataType.BB_UNIT_SLOT);
                int slotIndex = 1;

                this.m_builderBaseUnitSlots.Clear();

                for (int i = 0; i < this.m_fixedArmyUnits.Size(); i++)
                {
                    LogicCharacterData unitData = (LogicCharacterData) this.m_fixedArmyUnits[i].GetData();
                    int stage = this.m_fixedArmyUnits[i].GetCount();
                    bool isHero = unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO;

                    // GetFixedArmyHeroStage finds the hero of a later stage.
                    if (isHero && stage > 0)
                    {
                        continue;
                    }

                    int unitCount = isHero ? 1 : unitData.GetUnitsInCamp(this.m_fixedArmyUnits[i].GetLevel());

                    this.m_builderBaseUnitSlots.Add(new LogicBuilderBaseUnitSlot
                    {
                        Slot = isHero ? LogicDataTables.GetBuilderBaseHeroSlot() : slotTable.GetItemAt(slotIndex++),
                        Unit = unitData,
                        Stage = stage,
                        UnitCount = unitCount,
                        TotalUnitCount = unitCount
                    });
                }
            }

            this.m_combatItemCount[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] = data.GetClonedUnits();
            this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO] = data.GetClonedDefendingHeroLevels();

            LogicArrayList<LogicDataSlot> defendingHeroes = this.m_combatItemUpgrade[LogicCombatItemData.COMBAT_ITEM_TYPE_HERO];

            for (int i = 0; i < defendingHeroes.Size(); i++)
            {
                if (defendingHeroes[i].GetData() is LogicHeroData heroData && data.GetDefendingHeroSkin(i) != null)
                {
                    this.SetSkin(heroData, data.GetDefendingHeroSkin(i));
                }
            }

            LogicArrayList<LogicUnitSlot> pets = data.GetFixedArmyPets();

            for (int i = 0; i < pets.Size(); i++)
            {
                LogicHeroData heroData = (LogicHeroData) LogicDataTables.GetDataById(pets[i].GetCount(), LogicDataType.HERO);

                if (heroData != null)
                {
                    this.SetPet(heroData, pets[i].GetData().GetGlobalID());
                    this.SetUnitUpgradeLevel((LogicPetData) pets[i].GetData(), pets[i].GetLevel());
                }
            }

            LogicArrayList<LogicUnitSlot> gear = data.GetFixedArmyGear();
            LogicArrayList<LogicData> gearHeroes = new LogicArrayList<LogicData>();

            for (int i = 0; i < gear.Size(); i++)
            {
                LogicCharacterItemData itemData = (LogicCharacterItemData) LogicDataTables.GetDataById(gear[i].GetCount(), LogicDataType.CHARACTER_ITEM);

                if (itemData != null)
                {
                    LogicCharacterData characterData = (LogicCharacterData) gear[i].GetData();
                    int slot = 1;

                    if (gearHeroes.IndexOf(characterData) == -1)
                    {
                        gearHeroes.Add(characterData);
                        slot = 0;
                    }

                    this.SetCharacterItemEquippedCharacter(itemData, characterData);
                    this.SetCharacterItemEquippedSlot(itemData, slot);
                    this.SetCharacterItemUpgradeLevel(itemData, gear[i].GetLevel());
                }
            }

            this.m_allowDirectHeroControlWhenAttacked = data.GetDirectHeroControls();

            if (this.m_fixedArmyUnits != null)
            {
                this.m_homeVillageHeroLineUp.Clear();

                for (int i = 0; i < this.m_fixedArmyUnits.Size(); i++)
                {
                    if (this.m_fixedArmyUnits[i].GetData() is LogicHeroData heroData)
                    {
                        this.m_homeVillageHeroLineUp.Add(heroData);
                    }
                }
            }
        }
    }
}
