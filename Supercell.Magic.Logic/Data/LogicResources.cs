namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public static class LogicResources
    {
        public static LogicArrayList<LogicDataTableResource> CreateDataTableResourcesArray()
        {
            LogicArrayList<LogicDataTableResource> arrayList = new LogicArrayList<LogicDataTableResource>(LogicDataTables.TABLE_COUNT);

            arrayList.Add(new LogicDataTableResource("logic/buildings.csv", LogicDataType.BUILDING, 0));
            arrayList.Add(new LogicDataTableResource("logic/resources.csv", LogicDataType.RESOURCE, 0));
            arrayList.Add(new LogicDataTableResource("logic/characters.csv", LogicDataType.CHARACTER, 0));
            arrayList.Add(new LogicDataTableResource("csv/animations.csv", LogicDataType.ANIMATION, 0));
            arrayList.Add(new LogicDataTableResource("logic/projectiles.csv", LogicDataType.PROJECTILE, 0));
            arrayList.Add(new LogicDataTableResource("logic/regions.csv", LogicDataType.REGION, 0));
            arrayList.Add(new LogicDataTableResource("logic/building_classes.csv", LogicDataType.BUILDING_CLASS, 0));
            arrayList.Add(new LogicDataTableResource("logic/obstacles.csv", LogicDataType.OBSTACLE, 0));
            arrayList.Add(new LogicDataTableResource("logic/effects.csv", LogicDataType.EFFECT, 0));
            arrayList.Add(new LogicDataTableResource("csv/particle_emitters.csv", LogicDataType.PARTICLE_EMITTER, 0));
            arrayList.Add(new LogicDataTableResource("logic/experience_levels.csv", LogicDataType.EXPERIENCE_LEVEL, 0));
            arrayList.Add(new LogicDataTableResource("logic/traps.csv", LogicDataType.TRAP, 0));
            arrayList.Add(new LogicDataTableResource("logic/alliance_badges.csv", LogicDataType.ALLIANCE_BADGE, 0));
            arrayList.Add(new LogicDataTableResource("logic/globals.csv", LogicDataType.GLOBAL, 0));
            arrayList.Add(new LogicDataTableResource("csv/client_globals.csv", LogicDataType.CLIENT_GLOBAL, 0));
            arrayList.Add(new LogicDataTableResource("logic/alliance_portal.csv", LogicDataType.ALLIANCE_PORTAL, 0));
            arrayList.Add(new LogicDataTableResource("logic/npcs.csv", LogicDataType.NPC, 0));
            arrayList.Add(new LogicDataTableResource("logic/decos.csv", LogicDataType.DECO, 0));
            arrayList.Add(new LogicDataTableResource("csv/resource_packs.csv", LogicDataType.RESOURCE_PACK, 0));
            arrayList.Add(new LogicDataTableResource("logic/shields.csv", LogicDataType.SHIELD, 0));
            arrayList.Add(new LogicDataTableResource("logic/missions.csv", LogicDataType.MISSION, 0));
            arrayList.Add(new LogicDataTableResource("csv/billing_packages.csv", LogicDataType.BILLING_PACKAGE, 0));
            arrayList.Add(new LogicDataTableResource("logic/achievements.csv", LogicDataType.ACHIEVEMENT, 0));
            arrayList.Add(new LogicDataTableResource("csv/credits.csv", LogicDataType.CREDIT, 0));
            arrayList.Add(new LogicDataTableResource("logic/starter_pass_tasks.csv", LogicDataType.STARTER_PASS_TASK, 0));
            arrayList.Add(new LogicDataTableResource("logic/spells.csv", LogicDataType.SPELL, 0));
            arrayList.Add(new LogicDataTableResource("csv/hints.csv", LogicDataType.HINT, 0));
            arrayList.Add(new LogicDataTableResource("logic/heroes.csv", LogicDataType.HERO, 0));
            arrayList.Add(new LogicDataTableResource("logic/leagues.csv", LogicDataType.LEAGUE, 0));
            arrayList.Add(new LogicDataTableResource("logic/starter_pass.csv", LogicDataType.STARTER_PASS, 0));
            arrayList.Add(new LogicDataTableResource("logic/war.csv", LogicDataType.WAR, 0));
            arrayList.Add(new LogicDataTableResource("logic/alliance_levels.csv", LogicDataType.ALLIANCE_LEVEL, 0));
            arrayList.Add(new LogicDataTableResource("csv/helpshift.csv", LogicDataType.HELPSHIFT, 0));
            arrayList.Add(new LogicDataTableResource("logic/variables.csv", LogicDataType.VARIABLE, 0));
            arrayList.Add(new LogicDataTableResource("logic/gem_bundles.csv", LogicDataType.GEM_BUNDLE, 0));
            arrayList.Add(new LogicDataTableResource("logic/village_objects.csv", LogicDataType.VILLAGE_OBJECT, 0));
            arrayList.Add(new LogicDataTableResource("logic/calendar_event_functions.csv", LogicDataType.CALENDAR_EVENT_FUNCTION, 0));
            arrayList.Add(new LogicDataTableResource("csv/event_entries.csv", LogicDataType.EVENT_ENTRY, 0));
            arrayList.Add(new LogicDataTableResource("csv/deeplinks.csv", LogicDataType.DEEPLINK, 0));
            arrayList.Add(new LogicDataTableResource("logic/tasks.csv", LogicDataType.TASK, 0));
            arrayList.Add(new LogicDataTableResource("logic/boosters.csv", LogicDataType.BOOSTER, 0));
            arrayList.Add(new LogicDataTableResource("logic/war_leagues.csv", LogicDataType.WAR_LEAGUE, 0));
            arrayList.Add(new LogicDataTableResource("logic/weapons.csv", LogicDataType.WEAPON, 0));
            arrayList.Add(new LogicDataTableResource("logic/offer_settings.csv", LogicDataType.OFFER_SETTINGS, 0));
            arrayList.Add(new LogicDataTableResource("csv/chat_rules.csv", LogicDataType.CHAT_RULES, 0));
            arrayList.Add(new LogicDataTableResource("csv/deploy_steps.csv", LogicDataType.DEPLOY_STEP, 0));
            arrayList.Add(new LogicDataTableResource("logic/skins.csv", LogicDataType.SKIN, 0));
            arrayList.Add(new LogicDataTableResource("logic/pass_tasks.csv", LogicDataType.PASS_TASK, 0));
            arrayList.Add(new LogicDataTableResource("logic/upgrade_tasks.csv", LogicDataType.UPGRADE_TASK, 0));
            arrayList.Add(new LogicDataTableResource("logic/clan_tags.csv", LogicDataType.CLAN_TAG, 0));
            arrayList.Add(new LogicDataTableResource("logic/player_tags.csv", LogicDataType.PLAYER_TAG, 0));
            arrayList.Add(new LogicDataTableResource("csv/particle_effects_3d.csv", LogicDataType.PARTICLE_3D_EFFECT, 0));
            arrayList.Add(new LogicDataTableResource("logic/super_licences.csv", LogicDataType.SUPER_LICENCE, 0));
            arrayList.Add(new LogicDataTableResource("csv/skin_projectile_vis.csv", LogicDataType.SKIN_PROJECTILE_VIS, 0));
            arrayList.Add(new LogicDataTableResource("csv/skin_cameras.csv", LogicDataType.SKIN_CAMERA, 0));
            arrayList.Add(new LogicDataTableResource("logic/pets.csv", LogicDataType.PET, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_ruins.csv", LogicDataType.CAPITAL_RUIN, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_buildings.csv", LogicDataType.CAPITAL_BUILDING, 0));
            arrayList.Add(new LogicDataTableResource("logic/forge.csv", LogicDataType.FORGE, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_traps.csv", LogicDataType.CAPITAL_TRAP, 0));
            arrayList.Add(new LogicDataTableResource("csv/3d.csv", LogicDataType.DATA_3D, 0));
            arrayList.Add(new LogicDataTableResource("csv/preview_scenarios.csv", LogicDataType.PREVIEW_SCENARIO, 0));
            arrayList.Add(new LogicDataTableResource("logic/building_parts.csv", LogicDataType.BUILDING_PART, 0));
            arrayList.Add(new LogicDataTableResource("logic/building_parts_layout.csv", LogicDataType.BUILDING_PART_LAYOUT, 0));
            arrayList.Add(new LogicDataTableResource("csv/chiefs_journey_features.csv", LogicDataType.CHIEFS_JOURNEY_FEATURE, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_leagues.csv", LogicDataType.CAPITAL_LEAGUE, 0));
            arrayList.Add(new LogicDataTableResource("logic/reengagement_pass_tasks.csv", LogicDataType.REENGAGEMENT_PASS_TASK, 0));
            arrayList.Add(new LogicDataTableResource("logic/hero_flags.csv", LogicDataType.HERO_FLAG, 0));
            arrayList.Add(new LogicDataTableResource("logic/mini_levels.csv", LogicDataType.MINI_LEVEL, 0));
            arrayList.Add(new LogicDataTableResource("logic/seasonal_defense.csv", LogicDataType.SEASONAL_DEFENSE, 0));
            arrayList.Add(new LogicDataTableResource("logic/seasonal_defense_modules.csv", LogicDataType.SEASONAL_DEFENSE_MODULE, 0));
            arrayList.Add(new LogicDataTableResource("logic/seasonal_defense_archetypes.csv", LogicDataType.SEASONAL_DEFENSE_ARCHETYPE, 0));
            arrayList.Add(new LogicDataTableResource("logic/guardians.csv", LogicDataType.GUARDIAN, 0));
            arrayList.Add(new LogicDataTableResource("csv/assets.csv", LogicDataType.ASSET, 0));
            arrayList.Add(new LogicDataTableResource("logic/building_variants.csv", LogicDataType.BUILDING_VARIANT, 0));
            arrayList.Add(new LogicDataTableResource("csv/boombox.csv", LogicDataType.BOOMBOX, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_districts.csv", LogicDataType.CAPITAL_DISTRICT, 0));
            arrayList.Add(new LogicDataTableResource("csv/animation_expressions.csv", LogicDataType.ANIMATION_EXPRESSION, 0));
            arrayList.Add(new LogicDataTableResource("csv/animation_transitions.csv", LogicDataType.ANIMATION_TRANSITION, 0));
            arrayList.Add(new LogicDataTableResource("csv/3d_environment.csv", LogicDataType.DATA_3D_ENVIRONMENT, 0));
            arrayList.Add(new LogicDataTableResource("logic/emotes.csv", LogicDataType.EMOTE, 0));

            arrayList.Add(new LogicDataTableResource("logic/alliance_badge_layers.csv", LogicDataType.ALLIANCE_BADGE_LAYER, 0));
            arrayList.Add(new LogicDataTableResource("logic/battle_modifiers.csv", LogicDataType.BATTLE_MODIFIER, 0));
            arrayList.Add(new LogicDataTableResource("logic/bb_stages.csv", LogicDataType.BB_STAGE, 0));
            arrayList.Add(new LogicDataTableResource("logic/bb_trophies.csv", LogicDataType.BB_TROPHIES, 0));
            arrayList.Add(new LogicDataTableResource("logic/bb_unit_slots.csv", LogicDataType.BB_UNIT_SLOT, 0));
            arrayList.Add(new LogicDataTableResource("csv/builder_menu.csv", LogicDataType.BUILDER_MENU, 0));
            arrayList.Add(new LogicDataTableResource("csv/button_tags.csv", LogicDataType.BUTTON_TAG, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_characters.csv", LogicDataType.CAPITAL_CHARACTER, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_decos.csv", LogicDataType.CAPITAL_DECO, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_missions.csv", LogicDataType.CAPITAL_MISSION, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_obstacles.csv", LogicDataType.CAPITAL_OBSTACLE, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_projectiles.csv", LogicDataType.CAPITAL_PROJECTILE, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_reputation.csv", LogicDataType.CAPITAL_REPUTATION, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_spells.csv", LogicDataType.CAPITAL_SPELL, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_squads.csv", LogicDataType.CAPITAL_SQUAD, 0));
            arrayList.Add(new LogicDataTableResource("logic/capital_village_objects.csv", LogicDataType.CAPITAL_VILLAGE_OBJECT, 0));
            arrayList.Add(new LogicDataTableResource("logic/character_items.csv", LogicDataType.CHARACTER_ITEM, 0));
            arrayList.Add(new LogicDataTableResource("logic/chat_locales.csv", LogicDataType.CHAT_LOCALE, 0));
            arrayList.Add(new LogicDataTableResource("logic/collection_items.csv", LogicDataType.COLLECTION_ITEM, 0));
            arrayList.Add(new LogicDataTableResource("logic/collection_item_seasons.csv", LogicDataType.COLLECTION_ITEM_SEASON, 0));
            arrayList.Add(new LogicDataTableResource("logic/collection_rarities.csv", LogicDataType.COLLECTION_RARITY, 0));
            arrayList.Add(new LogicDataTableResource("logic/consumables.csv", LogicDataType.CONSUMABLE, 0));
            arrayList.Add(new LogicDataTableResource("logic/cookbook_armies.csv", LogicDataType.COOKBOOK_ARMY, 0));
            arrayList.Add(new LogicDataTableResource("csv/event_themes.csv", LogicDataType.EVENT_THEME, 0));
            arrayList.Add(new LogicDataTableResource("logic/expendable_combat_items.csv", LogicDataType.EXPENDABLE_COMBAT_ITEM, 0));
            arrayList.Add(new LogicDataTableResource("csv/hud_infos.csv", LogicDataType.HUD_INFO, 0));
            arrayList.Add(new LogicDataTableResource("logic/leagues2.csv", LogicDataType.LEAGUE_VILLAGE2, 0));
            arrayList.Add(new LogicDataTableResource("logic/league_tiers.csv", LogicDataType.LEAGUE_TIER, 0));
            arrayList.Add(new LogicDataTableResource("logic/league_tier_migrations.csv", LogicDataType.LEAGUE_TIER_MIGRATION, 0));
            arrayList.Add(new LogicDataTableResource("logic/legend_prestige_rewards.csv", LogicDataType.LEGEND_PRESTIGE_REWARD, 0));
            arrayList.Add(new LogicDataTableResource("logic/locales.csv", LogicDataType.LOCALE, 0));
            arrayList.Add(new LogicDataTableResource("logic/price_points.csv", LogicDataType.PRICE_POINT, 0));
            arrayList.Add(new LogicDataTableResource("logic/random_reward_boxes.csv", LogicDataType.RANDOM_REWARD_BOX, 0));
            arrayList.Add(new LogicDataTableResource("logic/random_rewards.csv", LogicDataType.RANDOM_REWARD, 0));
            arrayList.Add(new LogicDataTableResource("logic/random_reward_pools.csv", LogicDataType.RANDOM_REWARD_POOL, 0));
            arrayList.Add(new LogicDataTableResource("logic/scenery_clickables.csv", LogicDataType.SCENERY_CLICKABLE, 0));
            arrayList.Add(new LogicDataTableResource("logic/scenery_clickable_locations.csv", LogicDataType.SCENERY_CLICKABLE_LOCATION, 0));
            arrayList.Add(new LogicDataTableResource("logic/special_abilities.csv", LogicDataType.SPECIAL_ABILITY, 0));
            arrayList.Add(new LogicDataTableResource("logic/squads.csv", LogicDataType.SQUAD, 0));
            arrayList.Add(new LogicDataTableResource("logic/star_bonus.csv", LogicDataType.STAR_BONUS, 0));
            arrayList.Add(new LogicDataTableResource("logic/townhall_levels.csv", LogicDataType.TOWNHALL_LEVEL, 0));
            arrayList.Add(new LogicDataTableResource("logic/upgrade_data.csv", LogicDataType.UPGRADE_DATA, 0));
            arrayList.Add(new LogicDataTableResource("logic/village_backgrounds.csv", LogicDataType.VILLAGE_BACKGROUND, 0));
            arrayList.Add(new LogicDataTableResource("logic/villager_apprentices.csv", LogicDataType.VILLAGER_APPRENTICE, 0));

            return arrayList;
        }

        public static void Load(LogicArrayList<LogicDataTableResource> resources, int idx, CSVNode node)
        {
            LogicDataTableResource resource = resources[idx];

            switch (resource.GetTableType())
            {
                case 0:
                    LogicDataTables.InitDataTable(node, resource.GetTableIndex());
                    break;
                case 3:
                    // LogicStringTable.
                    break;
                default:
                    Debugger.Error("LogicResources::Invalid resource type");
                    break;
            }

            if (resources.Size() - 1 == idx)
            {
                LogicDataTables.CreateReferences();
            }
        }
    }
}