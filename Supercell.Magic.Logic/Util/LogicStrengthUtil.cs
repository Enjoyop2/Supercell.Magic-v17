namespace Supercell.Magic.Logic.Util
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public static class LogicStrengthUtil
    {
        private const int UNIT_OF_TYPE_SQUAD = 4;

        public static float CalculateAttackStrengthTotal(int townHallLevel, int allianceCastleLevel, LogicArrayList<LogicPetData> pets, int[] petLevels,
                                                         LogicArrayList<LogicHeroData> heroes, int[] heroLevels, LogicArrayList<LogicCharacterData> characters,
                                                         int[] characterLevels, int armyCapacity, LogicArrayList<LogicSpellData> spells, int[] spellLevels,
                                                         int spellCapacity, LogicArrayList<LogicCharacterItemData> characterItems, int[] characterItemLevels)
        {
            float castleStrength = 0f;

            if (allianceCastleLevel >= 0)
            {
                castleStrength = LogicDataTables.GetAllianceCastleData().GetStrengthWeight(allianceCastleLevel) / 10f;
                Debugger.HudPrint(string.Format("(Attack Strength) Clan Castle: {0}", castleStrength));
            }

            float[] petStrengths = new float[pets.Size()];

            for (int i = 0; i < pets.Size(); i++)
            {
                petStrengths[i] = LogicStrengthUtil.CalculateStrength(pets[i], petLevels[i]);
            }

            float petStrength = LogicStrengthUtil.RemoveStrongestPetStrengthTotal(pets, petStrengths, townHallLevel);
            Debugger.HudPrint(string.Format("(Attack Strength) Pets: {0}", petStrength));

            float heroStrength = 0f;

            for (int i = 0; i < heroes.Size(); i++)
            {
                if (heroes[i].IsProductionEnabled())
                {
                    heroStrength += heroes[i].GetStrengthWeight(LogicMath.Max(heroLevels[i], heroes[i].GetRecommendedLevel(townHallLevel))) / 10f;
                }
            }

            Debugger.HudPrint(string.Format("(Attack Strength) Heroes: {0}", heroStrength));

            float[] firstItemStrengths = new float[heroes.Size()];
            float[] secondItemStrengths = new float[heroes.Size()];

            for (int i = 0; i < characterItems.Size(); i++)
            {
                LogicCharacterItemData itemData = characterItems[i];

                for (int j = 0; j < heroes.Size(); j++)
                {
                    if (!itemData.IsAllowedForCharacter(heroes[j]))
                    {
                        continue;
                    }

                    float itemStrength = itemData.IsDeprecated() || itemData.IsEnableByCalendar() ? 0f : itemData.GetStrengthWeight(characterItemLevels[i]) / 10f;

                    if (itemStrength > firstItemStrengths[j])
                    {
                        secondItemStrengths[j] = firstItemStrengths[j];
                        firstItemStrengths[j] = itemStrength;
                    }
                    else if (itemStrength > secondItemStrengths[j])
                    {
                        secondItemStrengths[j] = itemStrength;
                    }
                }
            }

            int heroTavernLevel = LogicDataTables.GetHeroTavernData().GetMaxUpgradeLevelForTownHallLevel(townHallLevel);
            float[] slotStrengths = new float[LogicDataTables.GetGlobals().GetHeroSlotCount(heroTavernLevel)];

            for (int i = 0; i < heroes.Size(); i++)
            {
                float strength = firstItemStrengths[i] + secondItemStrengths[i];

                for (int j = 0; j < slotStrengths.Length; j++)
                {
                    if (strength > slotStrengths[j])
                    {
                        // Fill later slots with the displaced value.
                        for (int k = j + 1; k < slotStrengths.Length; k++)
                        {
                            slotStrengths[k] = slotStrengths[j];
                        }

                        slotStrengths[j] = strength;
                        break;
                    }
                }
            }

            float equipmentStrength = 0f;

            for (int i = 0; i < slotStrengths.Length; i++)
            {
                equipmentStrength += slotStrengths[i];
            }

            Debugger.HudPrint(string.Format("(Attack Strength) Equipment: {0}", equipmentStrength));

            float[] characterStrengths = new float[characters.Size()];

            for (int i = 0; i < characters.Size(); i++)
            {
                characterStrengths[i] = LogicStrengthUtil.CalculateStrength(characters[i], characterLevels[i]);
            }

            float strongestTroopStrength = LogicStrengthUtil.RemoveStrongestTroopStrengthTotal(characters, characterStrengths, townHallLevel);
            float troopStrength = strongestTroopStrength * armyCapacity / 100f;
            float strongestSquadStrength = LogicStrengthUtil.RemoveStrongestSquadStrengthTotal(characters, characterStrengths, townHallLevel);
            float squadStrength = strongestSquadStrength * armyCapacity / 100f;
            Debugger.HudPrint(string.Format("(Attack Strength) Troops: ({0} * {1} army capacity) {2}", strongestTroopStrength, armyCapacity, troopStrength));
            Debugger.HudPrint(string.Format("(Attack Strength) Squads: ({0} * {1} army capacity) {2}", strongestSquadStrength, armyCapacity, squadStrength));

            float[] spellStrengths = new float[spells.Size()];

            for (int i = 0; i < spells.Size(); i++)
            {
                spellStrengths[i] = LogicStrengthUtil.CalculateStrength(spells[i], spellLevels[i]);
            }

            float strongestSpellStrength = LogicStrengthUtil.RemoveStrongestSpellStrengthTotal(spells, spellStrengths, townHallLevel);
            float spellStrength = strongestSpellStrength * spellCapacity * 0.5f;
            Debugger.HudPrint(string.Format("(Attack Strength) Spells: ({0} * {1} spell capacity) {2}", strongestSpellStrength, spellCapacity, spellStrength));

            return castleStrength + petStrength + heroStrength + equipmentStrength + troopStrength + squadStrength + spellStrength;
        }

        public static float CalculateBuilderBaseAttackStrengthTotal(int recoveryBuildingLevel, LogicArrayList<LogicHeroData> heroes, int[] heroLevels,
                                                                    LogicArrayList<LogicCharacterData> characters, int[] characterLevels, int armyCampCount,
                                                                    int reinforcementCampCount)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            float recoveryBuildingStrength = 0f;

            if (recoveryBuildingLevel >= 0)
            {
                recoveryBuildingStrength = LogicDataTables.GetRecoveryBuildingData().GetStrengthWeight(recoveryBuildingLevel);
                Debugger.HudPrint(string.Format("(Attack Strength) Healing Hut: {0}", recoveryBuildingStrength));
            }

            float heroStrength = 0f;

            for (int i = 0; i < heroes.Size(); i++)
            {
                heroStrength += heroes[i].IsProductionEnabled() ? heroes[i].GetStrengthWeight(heroLevels[i]) / 10f : 0f;
            }

            Debugger.HudPrint(string.Format("(Attack Strength) Heroes: {0}", heroStrength));

            float[] characterStrengths = new float[characters.Size()];

            for (int i = 0; i < characters.Size(); i++)
            {
                characterStrengths[i] = LogicStrengthUtil.CalculateStrength(characters[i], characterLevels[i]);
            }

            float troopTypeMultiplier = globals.GetBuilderBaseTroopTypeWeightMultiplier() * 0.01f;
            float multiplier = 1f;
            float troopStrength = 0f;

            for (int i = 0; i < characters.Size(); i++)
            {
                float strongest = 0f;
                int index = 0;

                for (int j = 0; j < characters.Size(); j++)
                {
                    if (characterStrengths[j] > strongest)
                    {
                        strongest = characterStrengths[j];
                        index = j;
                    }
                }

                if (strongest == 0f)
                {
                    break;
                }

                characterStrengths[index] = 0f;
                troopStrength += strongest * multiplier;
                multiplier *= troopTypeMultiplier;
                Debugger.HudPrint(string.Format("{0}. {1} ({2})", i + 1, characters[index].GetName(), strongest));
            }

            float armyStrength = troopStrength * armyCampCount +
                                 troopStrength * reinforcementCampCount * globals.GetBuilderBaseReinforcementCampWeightMultiplier() * 0.01f;
            Debugger.HudPrint(string.Format("(Attack Strength) Troops: ({0} * {1} * {2}/2) {3}", troopStrength, armyCampCount, reinforcementCampCount, armyStrength));

            return recoveryBuildingStrength + heroStrength + armyStrength;
        }

        public static float CalculateStrength(LogicCharacterData data, int upgradeLevel)
        {
            return data.IsProductionEnabled() || data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_PET ? data.GetStrengthWeight(upgradeLevel) / 10f : 0f;
        }

        public static float CalculateStrength(LogicSpellData data, int upgradeLevel)
        {
            return data.IsProductionEnabled() ? data.GetStrengthWeight(upgradeLevel) / 10f : 0f;
        }

        public static float RemoveStrongestPetStrengthTotal(LogicArrayList<LogicPetData> pets, float[] strengths, int townHallLevel)
        {
            const int maxPets = 4;
            Debugger.HudPrint(string.Format("TH{0} counts up to {1} pets (out of {2} available):", townHallLevel + 1, maxPets, pets.Size()));

            float total = 0f;

            for (int i = 0; i < LogicMath.Min(maxPets, pets.Size()); i++)
            {
                float strongest = 0f;
                int index = 0;

                for (int j = 0; j < pets.Size(); j++)
                {
                    if (strengths[j] > strongest)
                    {
                        strongest = strengths[j];
                        index = j;
                    }
                }

                if (strongest == 0f)
                {
                    break;
                }

                total += strongest;
                strengths[index] = 0f;
                Debugger.HudPrint(string.Format("{0}. {1} ({2})", i + 1, pets[index].GetName(), strongest));
            }

            return total;
        }

        public static float RemoveStrongestTroopStrengthTotal(LogicArrayList<LogicCharacterData> characters, float[] strengths, int townHallLevel)
        {
            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(townHallLevel);
            int siegesLeft = townHallLevelData.GetStrengthMaxSiegeTypes();
            Debugger.HudPrint(string.Format("TH{0} counts up to {1} troops (out of {2} available) with the limit of {3} sieges:", townHallLevel + 1,
                                            townHallLevelData.GetStrengthMaxTroopTypes(), characters.Size(), siegesLeft));

            float total = 0f;

            for (int i = 0; i < LogicMath.Min(townHallLevelData.GetStrengthMaxTroopTypes(), characters.Size()); i++)
            {
                float strongest = 0f;
                int index = 0;

                for (int j = 0; j < characters.Size(); j++)
                {
                    if (characters[j].GetUnitOfType() != LogicStrengthUtil.UNIT_OF_TYPE_SQUAD && strengths[j] > strongest && (siegesLeft > 0 || characters[j].GetProductionQueueType() != LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE))
                    {
                        strongest = strengths[j];
                        index = j;
                    }
                }

                if (strongest == 0f)
                {
                    break;
                }

                total += strongest;
                strengths[index] = 0f;
                Debugger.HudPrint(string.Format("{0}. {1} ({2})", i + 1, characters[index].GetName(), strongest));

                if (characters[index].GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                {
                    siegesLeft -= 1;
                }
            }

            return total;
        }

        public static float RemoveStrongestSquadStrengthTotal(LogicArrayList<LogicCharacterData> characters, float[] strengths, int townHallLevel)
        {
            int maxSquads = LogicDataTables.GetTownHallLevel(townHallLevel).GetStrengthMaxSquadTypes();
            int squadCount = 0;

            for (int i = 0; i < characters.Size(); i++)
            {
                if (characters[i].GetUnitOfType() == LogicStrengthUtil.UNIT_OF_TYPE_SQUAD)
                {
                    squadCount += 1;
                }
            }

            Debugger.HudPrint(string.Format("TH{0} counts up to {1} squads (out of {2} available):", townHallLevel + 1, maxSquads, squadCount));

            float total = 0f;

            for (int i = 0; i < LogicMath.Min(maxSquads, characters.Size()); i++)
            {
                float strongest = 0f;
                int index = 0;

                for (int j = 0; j < characters.Size(); j++)
                {
                    if (characters[j].GetUnitOfType() == LogicStrengthUtil.UNIT_OF_TYPE_SQUAD && strengths[j] > strongest)
                    {
                        strongest = strengths[j];
                        index = j;
                    }
                }

                if (strongest == 0f)
                {
                    break;
                }

                total += strongest;
                strengths[index] = 0f;
                Debugger.HudPrint(string.Format("{0}. {1} ({2})", i + 1, characters[index].GetName(), strongest));
            }

            return total;
        }

        public static float RemoveStrongestSpellStrengthTotal(LogicArrayList<LogicSpellData> spells, float[] strengths, int townHallLevel)
        {
            LogicTownhallLevelData townHallLevelData = LogicDataTables.GetTownHallLevel(townHallLevel);
            Debugger.HudPrint(string.Format("TH{0} counts up to {1} spells (out of {2} available):", townHallLevel + 1, townHallLevelData.GetStrengthMaxSpellTypes(),
                                            spells.Size()));

            float total = 0f;

            for (int i = 0; i < LogicMath.Min(townHallLevelData.GetStrengthMaxSpellTypes(), spells.Size()); i++)
            {
                float strongest = 0f;
                int index = 0;

                for (int j = 0; j < spells.Size(); j++)
                {
                    if (strengths[j] > strongest)
                    {
                        strongest = strengths[j];
                        index = j;
                    }
                }

                if (strongest == 0f)
                {
                    break;
                }

                total += strongest;
                strengths[index] = 0f;
                Debugger.HudPrint(string.Format("{0}. {1} ({2})", i + 1, spells[index].GetName(), strongest));
            }

            return total;
        }
    }
}
