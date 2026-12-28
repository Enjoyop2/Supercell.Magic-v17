namespace Supercell.Magic.Servers.Core.Database.Document
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    // Documents saved before the native avatar JSON hold v9 keys at the root and the rest in "avatar_v17".
    // They are rewritten here, once, into the document LogicClientAvatar.ParseJson reads.
    internal static class LegacyAvatarDocument
    {
        private static readonly (string Native, string Legacy, int Default)[] RootNumbers =
        {
            ("m_nameChangeState", "name_change_state", -1),
            ("m_expLevel", "xp_level", 0),
            ("m_expPoints", "xp_points", 0),
            ("m_diamonds", "diamonds", 0),
            ("m_freeDiamonds", "free_diamonds", 0),
            ("m_leagueType", "league_type", 0),
            ("m_prestigeScore", "legendary_score", 0),
            ("m_duelPrestigeScore", "legendary_score_v2", 0),
            ("m_allianceUnitTroopVisitCapacity", "alliance_unit_visit_capacity", 0),
            ("m_allianceUnitSpellVisitCapacity", "alliance_unit_spell_visit_capacity", 0),
            ("m_allianceCastleLevel", "castle_lvl", -1),
            ("m_allianceCastleTotalCapacity", "castle_total", 0),
            ("m_allianceCastleUsedCapacity", "castle_used", 0),
            ("m_allianceCastleTotalSpellCapacity", "castle_total_sp", 0),
            ("m_allianceCastleUsedSpellCapacity", "castle_used_sp", 0),
            ("m_allianceCastleTotalSiegeMachineCapacity", "siege_total_capacity", 0),
            ("m_allianceCastleUsedSiegeMachineCapacity", "siege_used_capacity", 0),
            ("m_townHallLevel", "town_hall_lvl", 0),
            ("m_townHallLevelVillage2", "th_v2_lvl", 0),
            ("m_laboratoryLevel", "laboratory_level", 0),
            ("m_laboratoryLevelVillage2", "laboratory_level_village2", 0),
            ("m_petShopLevel", "pet_shop_level", -1),
            ("m_recoveryBuildingLevel", "recovery_building_level", -1),
            ("m_barrackLevel", "barrack_level", -1),
            ("m_darkBarrackLevel", "dark_barrack_level", -1),
            ("m_spellFactoryLevel", "spell_factory_level", -1),
            ("m_darkSpellFactoryLevel", "dark_spell_factory_level", -1),
            ("m_workshopLevel", "workshop_level", -1),
            ("m_blacksmithLevel", "blacksmith_level", -1),
            ("m_heroTavernLevel", "hero_tavern_level", -1),
            ("m_score", "score", 0),
            ("m_duelScore", "duel_score", 0),
            ("m_personalWarPreference", "war_preference", 0),
            ("m_attackRating", "attack_rating", 0),
            ("m_attackKFactor", "atack_kfactor", 0),
            ("m_attackWinCount", "attack_win_cnt", 0),
            ("m_attackLoseCount", "attack_lose_cnt", 0),
            ("m_defenseWinCount", "defense_win_cnt", 0),
            ("m_defenseLoseCount", "defense_lose_cnt", 0),
            ("m_bestHvAttackStars", "treasury_gold_cnt", 0),
            ("m_bestHvAttackDestructionPercentage", "treasury_elixir_cnt", 0),
            ("m_redPackageState", "red_package_state", 0)
        };

        private static readonly (string Native, string Legacy, int Default)[] V17Numbers =
        {
            ("m_matchmakingType", "legendLeagueState", 0),
            ("m_duelWinCount", "duelWinCount", 0),
            ("m_duelLoseCount", "duelLoseCount", 0),
            ("m_duelDrawCount", "duelDrawCount", 0),
            ("m_cumulativePurchasedDiamonds", "cumulativePurchasedDiamonds", 0),
            ("m_currentAttackCountSinceShield", "attackShieldReduceCounter", 0),
            ("m_currentDefenseCountSinceShield", "defenseVillageGuardCounter", 0),
            ("m_challengeState", "challengeState", 0),
            ("m_builderBaseAttackCount", "builderBaseAttackCount", 0),
            ("m_builderBaseDefenseCount", "builderBaseDefenseCount", 0),
            ("m_newWarLootGold", "avatarStat736", 0),
            ("m_newWarLootElixir", "avatarStat740", 0),
            ("m_newWarLootDarkElixir", "avatarStat744", 0),
            ("m_newWarLootCommonOre", "avatarStat748", 0),
            ("m_newWarLootRareOre", "avatarStat752", 0),
            ("m_newWarLootEpicOre", "avatarStat756", 0),
            ("m_newArrangedWarType", "avatarStat760", 0),
            ("m_allianceUnitSiegeMachineVisitCapacity", "allianceUnitSiegeVisitCapacity", 0),
            ("m_estimatedBirthDate", "avatarMetadata940", 0),
            ("m_availableInRecruitRecommenderEndTime", "avatarMetadata780", 0),
            ("m_openIdType", "avatarMetadata992", 0),
            ("m_totalSpend", "avatarMetadata792", 0),
            ("m_totalSpendScid", "avatarMetadata796", 0),
            ("m_appStore", "avatarMetadata996", 0),
            ("m_capitalReputation", "avatarMetadata640", 0),
            ("m_capitalResources", "avatarMetadata656", 0),
            ("m_numHeroSlots", "avatarMetadata532", 0),
            ("m_lockedEventId", "avatarMetadata712", -1)
        };

        private static readonly (string Native, string Legacy, bool Default)[] V17Booleans =
        {
            ("m_allianceChatFilterEnabled", "allianceChatFilter", false),
            ("m_restricted", "avatarFlag779", false),
            ("m_availableForRecruitment", "avatarFlag778", true),
            ("m_leased", "avatarFlag1016", false),
            ("m_isEventBonusUnitsAdded", "avatarFlag1017", false),
            ("m_consumableMaxOutTroops", "avatarFlag412", false),
            ("m_consumableMaxOutSpells", "avatarFlag413", false),
            ("m_consumableMaxOutHeroes", "avatarFlag414", false),
            ("m_consumableMaxOutPets", "avatarFlag416", false),
            ("m_consumableMaxOutEquipment", "avatarFlag415", false),
            ("m_allowDirectHeroControlWhenAttacked", "avatarFlag528", false)
        };

        private static readonly (string Native, string Legacy)[] V17Strings =
        {
            ("m_pFacebookId", "facebookId"),
            ("m_pCreateCountry", "avatarMetadata944"),
            ("m_pricingCountry", "avatarMetadata952"),
            ("m_pOpenId", "avatarMetadata984")
        };

        // Slot lists and plain id lists, whose elements did not change.
        private static readonly (string Native, string Legacy)[] RootLists =
        {
            ("m_pCombatItemCount_0", "units"),
            ("m_pCombatItemCount_1", "spells"),
            ("m_pCombatItemUpgrade_0", "unit_upgrades"),
            ("m_pCombatItemUpgrade_1", "spell_upgrades"),
            ("m_pCombatItemUpgrade_2", "hero_upgrade"),
            ("m_pResourceCount", "resources"),
            ("m_pResourceCap", "resource_caps"),
            ("m_pHeroState", "hero_states"),
            ("m_pHeroRegenTime", "hero_health"),
            ("m_pHeroMode", "hero_modes"),
            ("m_pFriendlyArmy", "unit_preset2"),
            ("m_pCapitalFriendlyArmy", "unit_preset3"),
            ("m_pUnitCounterForEvent", "event_unit_counter"),
            ("m_pLootedNpcGold", "looted_npc_gold"),
            ("m_pLootedNpcElixir", "looted_npc_elixir"),
            ("m_pNpcStars", "npc_stars"),
            ("m_pAchievementProgress", "achievement_progress"),
            ("m_pAchievementRewardClaimed", "achievement_rewards")
        };

        // Where a key was renamed between v17 saves, the newest name comes first.
        private static readonly (string Native, string[] Legacy)[] V17Lists =
        {
            ("m_pCombatItemCount_3", new[] { "siegeCount" }),
            ("m_pCombatItemUpgrade_3", new[] { "siegeUpgrade" }),
            ("m_pCombatItemUpgrade_4", new[] { "petUpgrade" }),
            ("m_pHeroRegenTimeSecondary", new[] { "heroState16" }),
            ("m_pLootedNpcDarkElixir", new[] { "lootedNpcDarkElixir" }),
            ("m_pDeployStepDisable", new[] { "deployStepDisable" }),
            ("m_pPreviousHeroMode", new[] { "previousHeroMode" }),
            ("m_pFreeUnitCount", new[] { "freeUnitCount" }),
            ("m_pBoosterCount", new[] { "boosterCount" }),
            ("m_pSelectedSkin", new[] { "skinSlots", "dataSlots288" }),
            ("m_pCharacterItemUpgrade", new[] { "characterItemUpgrade" }),
            ("m_pCharacterItemEquippedSlot", new[] { "characterItemEquippedSlot" }),
            ("m_pCharacterItemInteractionState", new[] { "characterItemInteractionState" }),
            ("m_pHomeVillageHeroLineUp", new[] { "homeVillageHeroLineUp" }),
            ("m_pCharacterItemClaimed", new[] { "characterItemClaimed" }),
            ("m_playerTags", new[] { "playerTags" })
        };

        private static readonly (string Native, string[] Legacy)[] V17Pairs =
        {
            ("m_pSelectedPet", new[] { "heroPetAssignments", "dataPairs304" }),
            ("m_builderBaseChangedUnitSlots", new[] { "builderBaseDataPairs" }),
            ("m_pCharacterItemEquippedCharacter", new[] { "characterItemEquippedCharacter" })
        };

        private static readonly (string Native, string Legacy)[] TaskNumbers =
        {
            ("did", "Task"), ("iid", "TaskState8"), ("pts", "TaskState12"), ("dur", "TaskState16"),
            ("qt", "TaskState20"), ("qt2", "TaskState24"), ("dt1", "TaskState28"), ("dt2", "TaskState32")
        };

        private static readonly (string Native, string Legacy)[] TaskProgressNumbers =
        {
            ("m_expirationTime", "Progress"), ("m_progressType", "ProgressState4"), ("m_progressCount", "ProgressState8")
        };

        public static LogicJSONObject ToNativeJson(LogicJSONObject document)
        {
            LogicJSONObject avatar = new LogicJSONObject();
            LogicJSONObject v17 = document.GetJSONObject("avatar_v17") ?? new LogicJSONObject();

            foreach ((string native, string legacy, int defaultValue) in RootNumbers)
                LogicJSONHelper.SetInt(avatar, native, LogicJSONHelper.GetInt(document, legacy, defaultValue));
            foreach ((string native, string legacy, int defaultValue) in V17Numbers)
                LogicJSONHelper.SetInt(avatar, native, LogicJSONHelper.GetInt(v17, legacy, defaultValue));
            foreach ((string native, string legacy, bool defaultValue) in V17Booleans)
                LogicJSONHelper.SetBool(avatar, native, v17.GetJSONBoolean(legacy)?.IsTrue() ?? defaultValue);

            LogicJSONHelper.SetInt(avatar, "m_capitalReputationLevel", LogicMath.Max(LogicJSONHelper.GetInt(v17, "avatarMetadata644", 0), 1));
            LogicJSONHelper.SetBool(avatar, "m_nameSetByUser", LogicJSONHelper.GetBool(document, "name_set"));
            LogicJSONHelper.SetLong(avatar, "m_bestHvAttackTimestamp", LogicLong.ToLong(
                LogicJSONHelper.GetInt(document, "treasury_dark_elixir_high", 0), LogicJSONHelper.GetInt(document, "treasury_dark_elixir_cnt", 0)));
            Copy(avatar, "m_pName", document.GetJSONString("name") ?? new LogicJSONString(string.Empty));

            foreach ((string native, string legacy) in V17Strings)
                Copy(avatar, native, v17.GetJSONString(legacy));
            foreach ((string native, string legacy) in RootLists)
                Copy(avatar, native, document.GetJSONArray(legacy));
            foreach ((string native, string[] legacy) in V17Lists)
                Copy(avatar, native, GetArray(v17, legacy));

            // The previous army had a list of its own; v17 sent the first preset in its place.
            LogicJSONArray previousArmy = document.GetJSONArray("previous_army");
            Copy(avatar, "m_pPreviousArmy", previousArmy != null && previousArmy.Size() > 0 ? previousArmy : document.GetJSONArray("unit_preset1"));

            PutAlliance(avatar, document);
            PutLogicLongs(avatar, document, v17);
            PutUnitLists(avatar, document, v17);
            PutMissionsAndVariables(avatar, document, v17);
            PutReferences(avatar, v17);
            PutObjects(avatar, v17);

            return avatar;
        }

        private static void PutAlliance(LogicJSONObject avatar, LogicJSONObject document)
        {
            if (LogicJSONHelper.GetInt(document, "badge_id", -1) != -1)
            {
                LogicJSONHelper.SetLong(avatar, "m_allianceId", LogicLong.ToLong(
                    LogicJSONHelper.GetInt(document, "alliance_id_high", -1), LogicJSONHelper.GetInt(document, "alliance_id_low", -1)));
                Copy(avatar, "m_allianceName", document.GetJSONString("alliance_name"));
                LogicJSONHelper.SetInt(avatar, "m_allianceBadgeInfo", LogicJSONHelper.GetInt(document, "badge_id"));
                LogicJSONHelper.SetInt(avatar, "m_allianceRole", LogicJSONHelper.GetInt(document, "alliance_role", 0));
                LogicJSONHelper.SetInt(avatar, "m_allianceExpLevel", LogicJSONHelper.GetInt(document, "alliance_exp_level", 0));
            }
        }

        private static void PutLogicLongs(LogicJSONObject avatar, LogicJSONObject document, LogicJSONObject v17)
        {
            if (document.GetJSONNumber("league_id_high") != null && document.GetJSONNumber("league_id_low") != null)
            {
                LogicJSONHelper.SetLong(avatar, "m_leagueInstanceId", LogicLong.ToLong(
                    LogicJSONHelper.GetInt(document, "league_id_high"), LogicJSONHelper.GetInt(document, "league_id_low")));
            }

            foreach ((string native, string legacy) in new[]
                     {
                         ("m_pAccountId", "accountId"), ("m_lockedAllianceId", "lockedAllianceId"),
                         ("m_pNewWarLootDate", "warInstanceId"), ("m_pChallengeId", "challengeId")
                     })
            {
                if (v17.GetJSONNumber(legacy + "_hi") != null)
                {
                    LogicJSONHelper.SetLong(avatar, native, LogicJSONHelper.GetLogicLong(v17, legacy));
                }
            }
        }

        private static void PutUnitLists(LogicJSONObject avatar, LogicJSONObject document, LogicJSONObject v17)
        {
            Copy(avatar, "m_pAllianceUnitCount", ToPersistedLevels(document.GetJSONArray("alliance_units")));
            Copy(avatar, "m_pFriendlyAllianceUnitCount",
                document.GetJSONArray("m_pFriendlyAllianceUnitCount") ?? ToPersistedLevels(v17.GetJSONArray("friendlyAllianceUnits")));

            LogicJSONArray legacySlots = v17.GetJSONArray("builderBaseUnitSlots");
            LogicJSONArray slots = new LogicJSONArray();

            for (int i = 0; legacySlots != null && i < legacySlots.Size(); i++)
            {
                LogicJSONObject legacySlot = legacySlots.GetJSONObject(i);
                LogicJSONObject slot = new LogicJSONObject();
                LogicJSONHelper.SetInt(slot, "slot", LogicJSONHelper.GetInt(legacySlot, "slot", 0));
                LogicJSONHelper.SetInt(slot, "stage", LogicJSONHelper.GetInt(legacySlot, "stage", 0));
                LogicJSONHelper.SetInt(slot, "count", LogicJSONHelper.GetInt(legacySlot, "unitCount", 0));
                LogicJSONHelper.SetInt(slot, "total", LogicJSONHelper.GetInt(legacySlot, "totalUnitCount", 0));
                LogicJSONHelper.SetInt(slot, "unit", LogicJSONHelper.GetInt(legacySlot, "unit", 0));
                slots.Add(slot);
            }

            Copy(avatar, "m_builderBaseUnitSlots", slots);

            foreach ((string native, string[] legacy) in V17Pairs)
            {
                LogicJSONArray legacyPairs = GetArray(v17, legacy);
                LogicJSONArray pairs = new LogicJSONArray();

                for (int i = 0; legacyPairs != null && i < legacyPairs.Size(); i++)
                {
                    LogicJSONObject pair = new LogicJSONObject();
                    LogicJSONHelper.SetInt(pair, "f", LogicJSONHelper.GetInt(legacyPairs.GetJSONObject(i), "First", 0));
                    LogicJSONHelper.SetInt(pair, "s", LogicJSONHelper.GetInt(legacyPairs.GetJSONObject(i), "Second", 0));
                    pairs.Add(pair);
                }

                Copy(avatar, native, pairs);
            }
        }

        private static void PutMissionsAndVariables(LogicJSONObject avatar, LogicJSONObject document, LogicJSONObject v17)
        {
            Copy(avatar, "m_pCompletedMissions", ToBits(document.GetJSONArray("missions"), LogicDataType.MISSION));
            Copy(avatar, "m_pCompletedCapitalMissions",
                document.GetJSONObject("m_pCompletedCapitalMissions") ?? ToBits(v17.GetJSONArray("capitalMissionCompleted"), LogicDataType.CAPITAL_MISSION));

            LogicDataTable variableTable = LogicDataTables.GetTable(LogicDataType.VARIABLE);
            LogicJSONNumber[] values = new LogicJSONNumber[variableTable.GetItemCount()];
            LogicJSONArray variables = new LogicJSONArray(values.Length);

            for (int i = 0; i < values.Length; i++)
            {
                values[i] = new LogicJSONNumber(((LogicVariableData) variableTable.GetItemAt(i)).GetDefaultValue());
                variables.Add(values[i]);
            }

            LogicJSONArray legacyVariables = document.GetJSONArray("variables");

            for (int i = 0; legacyVariables != null && i < legacyVariables.Size(); i++)
            {
                LogicJSONObject slot = legacyVariables.GetJSONObject(i);

                if (LogicDataTables.GetDataById(LogicJSONHelper.GetInt(slot, "id", 0), LogicDataType.VARIABLE) is LogicVariableData variable)
                {
                    values[variable.GetId()].SetIntValue(LogicJSONHelper.GetInt(slot, "cnt", 0));
                }
            }

            avatar.Put("m_pVariables", variables);
        }

        private static void PutReferences(LogicJSONObject avatar, LogicJSONObject v17)
        {
            foreach ((string native, string legacy, string earlier, LogicDataType dataType) in new[]
                     {
                         ("m_pUpgradingPet", "excludedPet", "dataReference312", LogicDataType.PET),
                         ("m_pSelectedBuilderBaseHero", "selectedBuilderBaseHero", "activeVillageBackground", LogicDataType.HERO)
                     })
            {
                LogicData data = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(v17, legacy, LogicJSONHelper.GetInt(v17, earlier, 0)), dataType);

                if (data != null)
                {
                    LogicJSONHelper.PutDataToObjectAsInt(avatar, native, data);
                }
            }

            // Some saves held village layouts in this list.
            LogicJSONArray legacyParts = GetArray(v17, "buildingParts", "buildingPartLayouts", "dataReferences296");
            LogicJSONArray parts = new LogicJSONArray();

            for (int i = 0; legacyParts != null && i < legacyParts.Size(); i++)
            {
                if (LogicDataTables.GetDataById(legacyParts.GetJSONNumber(i).GetIntValue(), LogicDataType.BUILDING_PART) != null)
                {
                    parts.Add(legacyParts.Get(i));
                }
            }

            avatar.Put("m_pOwnedBuildingParts", parts);
        }

        private static void PutObjects(LogicJSONObject avatar, LogicJSONObject v17)
        {
            avatar.Put("m_pAvatarTournamentStats", v17.GetJSONObject("tournamentStats") ?? new LogicJSONObject());
            avatar.Put("m_pAvatarDuelTournamentStats", v17.GetJSONObject("builderBaseTournamentStats") ?? new LogicJSONObject());

            foreach ((string native, string key, string legacy) in new[]
                     {
                         ("m_pPrivacyPreferences", "m_bitfield", "privacyPreferences"),
                         ("m_pushNotificationSettings", "m_bitField", "pushNotificationSettings")
                     })
            {
                LogicJSONObject settings = new LogicJSONObject();
                LogicJSONObject legacySettings = v17.GetJSONObject(legacy);
                LogicJSONHelper.SetInt(settings, key, legacySettings != null ? LogicJSONHelper.GetInt(legacySettings, "Flags", 0) : 0);
                avatar.Put(native, settings);
            }

            LogicJSONArray legacyBans = v17.GetJSONObject("banInfo")?.GetJSONArray("entries");
            LogicJSONArray bans = new LogicJSONArray();

            for (int i = 0; legacyBans != null && i < legacyBans.Size(); i++)
            {
                LogicJSONObject legacyBan = legacyBans.GetJSONObject(i);
                LogicJSONObject ban = new LogicJSONObject();
                LogicJSONHelper.SetInt(ban, "m_id", LogicJSONHelper.GetInt(legacyBan, "m_id", 0));
                LogicJSONHelper.SetInt(ban, "m_banType", LogicJSONHelper.GetInt(legacyBan, "m_banType", 0));
                LogicJSONHelper.SetLong(ban, "m_expirationTime", LogicLong.ToLong(
                    LogicJSONHelper.GetInt(legacyBan, "expirationTimeHigh", 0), LogicJSONHelper.GetInt(legacyBan, "expirationTimeLow", 0)));
                bans.Add(ban);
            }

            LogicJSONObject banInformation = new LogicJSONObject();
            banInformation.Put("m_banInformation", bans);
            avatar.Put("m_banInformation", banInformation);

            LogicJSONObject legacyTask = v17.GetJSONObject("allianceGamesTask");

            if (legacyTask != null)
            {
                avatar.Put("m_pAllianceGamesTask", RenameNumbers(legacyTask, TaskNumbers));
                avatar.Put("m_pAllianceGamesTaskProgress", RenameNumbers(legacyTask, TaskProgressNumbers));
            }

            LogicJSONObject season = v17.GetJSONObject("battlePassSeason");

            if (season != null)
            {
                LogicJSONArray legacyPrerequisites = season.GetJSONArray("taskPrerequisites");
                LogicJSONArray prerequisites = new LogicJSONArray();

                for (int i = 0; legacyPrerequisites != null && i < legacyPrerequisites.Size(); i++)
                {
                    prerequisites.Add(legacyPrerequisites.GetJSONArray(i).Get(0));
                    prerequisites.Add(legacyPrerequisites.GetJSONArray(i).Get(1));
                }

                season.Put("prereq", prerequisites);

                LogicJSONArray tasks = season.GetJSONArray("taskSets");
                season.Remove("taskSets");
                Copy(season, "tasks", tasks);
                avatar.Put("m_pReengagementChallengesSeason", season);
            }
        }

        private static LogicJSONArray GetArray(LogicJSONObject json, params string[] keys)
        {
            foreach (string key in keys)
            {
                LogicJSONArray array = json.GetJSONArray(key);

                if (array != null)
                {
                    return array;
                }
            }

            return null;
        }

        private static LogicJSONObject RenameNumbers(LogicJSONObject source, (string Native, string Legacy)[] keys)
        {
            LogicJSONObject renamed = new LogicJSONObject();

            foreach ((string native, string legacy) in keys)
                LogicJSONHelper.SetInt(renamed, native, LogicJSONHelper.GetInt(source, legacy, 0));

            return renamed;
        }

        private static LogicJSONArray ToPersistedLevels(LogicJSONArray legacyUnits)
        {
            LogicJSONArray units = new LogicJSONArray();

            for (int i = 0; legacyUnits != null && i < legacyUnits.Size(); i++)
            {
                LogicJSONObject legacyUnit = legacyUnits.GetJSONObject(i);
                LogicJSONObject unit = new LogicJSONObject();
                LogicData data = LogicDataTables.GetDataById(LogicJSONHelper.GetInt(legacyUnit, "id", 0));
                new LogicUnitSlot(data, LogicJSONHelper.GetInt(legacyUnit, "lvl", 0), LogicJSONHelper.GetInt(legacyUnit, "cnt", 0)).WriteToJSON(unit);
                units.Add(unit);
            }

            return units;
        }

        private static LogicJSONObject ToBits(LogicJSONArray ids, LogicDataType dataType)
        {
            LogicBitList bits = new LogicBitList(LogicDataTables.GetTable(dataType).GetItemCount());

            for (int i = 0; ids != null && i < ids.Size(); i++)
            {
                LogicData data = LogicDataTables.GetDataById(ids.GetJSONNumber(i).GetIntValue(), dataType);

                if (data != null)
                {
                    bits.Set(data.GetInstanceID(), true);
                }
            }

            return bits.WriteToJSON();
        }

        private static void Copy(LogicJSONObject target, string key, LogicJSONNode value)
        {
            if (value != null)
            {
                target.Put(key, value);
            }
        }
    }
}
