namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicPlaceAttackerCommand : LogicCommand
    {
        private int m_x;
        private int m_y;
        private LogicData m_data;

        private bool m_allianceSiegeMachine;
        private int m_allianceSiegeUnitIndex;
        private bool m_expendable;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_data = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER, LogicDataType.CAPITAL_CHARACTER);
            this.m_x = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
            this.m_allianceSiegeMachine = stream.ReadBoolean();
            this.m_allianceSiegeUnitIndex = stream.ReadInt();
            this.m_expendable = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_y);
            encoder.WriteBoolean(this.m_allianceSiegeMachine);
            encoder.WriteInt(this.m_allianceSiegeUnitIndex);
            encoder.WriteBoolean(this.m_expendable);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PLACE_ATTACKER;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_data = null;
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.IsReadyForAttack())
            {
                return -1;
            }

            if (level.GetVillageType() != 0)
            {
                return -6;
            }

            if (this.m_x < 0 || this.m_x >= level.GetWidth() || this.m_y < 0 || this.m_y >= level.GetHeight())
            {
                return -3;
            }

            LogicTileMap tileMap = level.GetTileMap(level.GetCurrentStage());

            if (tileMap.GetTile(this.m_x >> 9, this.m_y >> 9) == null)
            {
                return -3;
            }

            if (!tileMap.IsPassablePathFinder(this.m_x >> 8, this.m_y >> 8))
            {
                return -2;
            }

            if (!tileMap.IsValidAttackPos(this.m_x >> 9, this.m_y >> 9))
            {
                return -4;
            }

            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_data == null || playerAvatar == null)
            {
                return -5;
            }

            if (this.m_data.IsCapitalObject() != (level.GetCapitalDistrict() != null))
            {
                return -11;
            }

            LogicCharacterData characterData = (LogicCharacterData) this.m_data;
            int unitCount;

            if (trainerAvatar != null)
            {
                unitCount = trainerAvatar.GetFixedArmyUnitCount(characterData);
            }
            else if (this.m_expendable)
            {
                if (this.m_allianceSiegeMachine)
                    return -12;
                unitCount = playerAvatar.GetExpendableCount(characterData, level.GetMatchType());
            }
            else if (characterData.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
            {
                if (LogicDataTables.GetGlobals().SiegeMachineUseDoubleTapDeployFix() && level.GetBattleLog().GetFirstSiegeMachine() != null)
                {
                    return -7;
                }

                unitCount = this.m_allianceSiegeMachine ? playerAvatar.GetAllianceSiegeUnitData(this.m_allianceSiegeUnitIndex)?.GetCount() ?? 0 : playerAvatar.GetUnitCount(characterData);
            }
            else
            {
                unitCount = playerAvatar.GetUnitCount(characterData);
            }

            if (unitCount < 1)
            {
                return -7;
            }

            if (level.GetGameMode().IsInAttackPreparationMode())
            {
                level.GetGameMode().EndAttackPreparation();
            }

            LogicPlaceAttackerCommand.PlaceAttacker(playerAvatar, characterData, level, this.m_x, this.m_y, this.m_allianceSiegeMachine, null, this.m_allianceSiegeUnitIndex, this.m_expendable);
            level.CheckForReengagementReinforcements();

            return 0;
        }

        public static LogicCharacter PlaceAttacker(LogicAvatar avatar, LogicCharacterData characterData, LogicLevel level, int x, int y, bool allianceUnit = false,
                                                   LogicBuilderBaseUnitSlot slot = null, int siegeIndex = 0, bool expendable = false)
        {
            LogicNpcAvatar trainerAvatar = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicBattleLog battleLog = level.GetBattleLog();

            bool allianceSiege = allianceUnit && characterData.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
            LogicUnitSlot allianceSiegeSlot = allianceSiege ? avatar.GetAllianceSiegeUnitData(siegeIndex) : null;
            int upgLevel;

            if (allianceSiege)
            {
                upgLevel = allianceSiegeSlot?.GetLevel() ?? 0;
            }
            else if (trainerAvatar != null && slot != null)
            {
                upgLevel = trainerAvatar.GetFixedArmyUnitSlot(characterData).GetLevel();
            }
            else if (trainerAvatar == null && avatar.IsMaxedOutCombatItem(characterData) && level.GetCapitalDistrict() == null)
            {
                upgLevel = avatar.GetUnitUpgradeLevelForTH(characterData);

                if (battleLog != null)
                {
                    if (avatar.GetMaxedOutArmy())
                    {
                        battleLog.SetMaxOutArmyUsed(true);
                    }

                    battleLog.SetBoostedEventTroop(avatar.GetVariableById(LogicProgressTrackEventUtil.BOOSTED_TROOP_VARIABLE));
                    if (avatar.IsEventBoostedObject(characterData))
                        battleLog.AddEventBoostedObject(characterData);
                }
            }
            else
            {
                upgLevel = avatar.GetUnitUpgradeLevel(characterData);
            }

            if (level.GetMissionManager().GetTutorialByCategoryIfOpen(2) != null && level.GetVillageType() == 1 && trainerAvatar == null &&
                level.GetHomeOwnerAvatar() != null && level.GetHomeOwnerAvatar().IsNpcAvatar())
            {
                upgLevel = LogicMath.Clamp(LogicDataTables.GetGlobals().GetVillage2StartUnitLevel(), 0, characterData.GetUpgradeLevelCount() - 1);
            }

            bool capital = level.GetCapitalDistrict() != null;
            LogicSquadData squadData = characterData.GetSquad();
            LogicTileMap tileMap = level.GetTileMap(level.GetCurrentStage());
            LogicVector2 center = null;
            if (squadData != null)
            {
                center = new LogicVector2();
                if (!GetSquadPosition(tileMap, x, y, center, 1536, false, capital))
                    return null;
            }

            if (allianceSiege)
            {
                if (allianceSiegeSlot != null)
                {
                    avatar.RemoveAllianceUnit(characterData, allianceSiegeSlot.GetLevel());
                    avatar.GetChangeListener().AllianceUnitRemoved(characterData, allianceSiegeSlot.GetLevel());
                }
            }
            else if (level.GetVillageType() == 1)
            {
                if (slot != null)
                {
                    slot.UnitCount -= 1;
                }
            }
            else if (trainerAvatar != null)
            {
                LogicUnitSlot fixedArmySlot = trainerAvatar.GetFixedArmyUnitSlot(characterData);

                upgLevel = fixedArmySlot.GetLevel();
                fixedArmySlot.SetCount(fixedArmySlot.GetCount() - 1);
            }
            else if (expendable)
            {
                if (avatar is not LogicClientAvatar player || !player.ConsumeExpendable(characterData, level.GetMatchType()))
                    return null;
            }
            else
            {
                avatar.CommodityCountChangeHelper(0, characterData, -1);
            }

            LogicCharacter character = null;
            if (squadData != null)
            {
                int group = level.m_deploymentGroupCounter++;
                var members = new LogicArrayList<LogicCharacter>();
                LogicArrayList<LogicUnitSlot> troops = squadData.GetMembers();
                int front = GetFrontAngle(squadData, level, center);
                string[] patterns = squadData.GetSpawnPatterns().Split(';');
                string[] delays = squadData.GetSpawnDelays().Split(';');
                string abilityName = squadData.GetSquadSpecialAbilities(upgLevel);
                LogicSpecialAbilityData ability = string.IsNullOrEmpty(abilityName) ? null : LogicDataTables.GetSpecialAbilityByName(abilityName, null);
                int abilityLevel = ability == null ? 0 : int.Parse(squadData.GetSquadSpecialAbilitiesLevel(upgLevel)) - 1;

                for (int i = 0; i < troops.Size(); i++)
                {
                    var troopData = (LogicCharacterData) troops[i].GetData();
                    bool flying = troopData.IsFlying();
                    int originX = flying ? x : center.m_x;
                    int originY = flying ? y : center.m_y;
                    int memberLevel = upgLevel;
                    if (squadData.GetUseAvatarLevels())
                    {
                        if (trainerAvatar != null)
                            memberLevel = trainerAvatar.GetFixedArmyUnitSlot(troopData)?.GetLevel() ?? trainerAvatar.GetDefaultUnitLevel(troopData);
                        else if (avatar.IsMaxedOutCombatItem(troopData))
                        {
                            memberLevel = avatar.GetUnitUpgradeLevelForTH(troopData);
                            if (battleLog != null)
                            {
                                if (avatar.GetMaxedOutArmy())
                                    battleLog.SetMaxOutArmyUsed(true);
                                battleLog.SetBoostedEventTroop(avatar.GetVariableById(LogicProgressTrackEventUtil.BOOSTED_TROOP_VARIABLE));
                                if (avatar.IsEventBoostedObject(troopData))
                                    battleLog.AddEventBoostedObject(troopData);
                            }
                        }
                        else
                            memberLevel = avatar.GetUnitUpgradeLevel(troopData);
                    }

                    string pattern = i < patterns.Length ? patterns[i] : string.Empty;
                    string[] times = i < delays.Length ? delays[i].Split(':', System.StringSplitOptions.RemoveEmptyEntries) : System.Array.Empty<string>();
                    int count = troops[i].GetCount();
                    for (int j = 0; j < count; j++)
                    {
                        int delay = times.Length == 0 ? 0 : int.Parse(times[LogicMath.Min(j, times.Length - 1)]);
                        int angle = GetSpawnAngle(pattern, j, count, front, squadData.GetGlobalID());
                        int distance = troops[i].GetLevel();
                        if (pattern is "LineAlong" or "LineAcross")
                            distance = LogicMath.Abs(2 * j - count + 1) * distance / 2;
                        int troopX = originX + LogicMath.Sin(angle + 90) * distance / 1024;
                        int troopY = originY + LogicMath.Sin(angle) * distance / 1024;
                        bool passable = flying || tileMap.IsPassablePathFinder(troopX >> 8, troopY >> 8);
                        if (!passable || !capital && !tileMap.IsValidAttackPos(troopX >> 9, troopY >> 9))
                        {
                            LogicVector2 adjusted = new LogicVector2();
                            bool found = !capital && GetSquadPosition(tileMap, troopX, troopY, adjusted, 512, flying, false);
                            troopX = found ? adjusted.m_x : originX;
                            troopY = found ? adjusted.m_y : originY;
                        }

                        character = CreateAttacker(troopData, level, memberLevel, troopX, troopY, delay, ability, abilityLevel, squadData);
                        character.m_deploymentGroup = group;
                        members.Add(character);
                        if (capital)
                            character.GetCombatComponent().SetTotalTargets(0);
                        slot?.AddUnit(character);
                    }
                }
                level.GetGameListener()?.SquadPlaced(squadData, group, upgLevel, x, y, members);
            }
            else
            {
                character = LogicPlaceAttackerCommand.CreateAttacker(characterData, level, upgLevel, x, y);
                slot?.AddUnit(character);
            }

            if (slot != null)
            {
                level.GetGameListener().AttackerPlaced(slot);
            }
            else
            {
                level.GetGameListener().AttackerPlaced(characterData);
            }

            if (battleLog != null)
            {
                if (allianceUnit)
                {
                    battleLog.IncrementDeployedAttackerClanCastleUnits(characterData, 1, upgLevel);
                }
                else
                {
                    battleLog.IncrementDeployedAttackerUnits(characterData, 1, upgLevel);
                    battleLog.SetCombatItemLevel(characterData, upgLevel);
                    if (expendable)
                        battleLog.IncrementExpendableUnits(characterData, 1);
                }
            }

            return character;
        }

        private static int GetFrontAngle(LogicSquadData squad, LogicLevel level, LogicVector2 center)
        {
            string direction = squad.GetFrontDirection();
            LogicGameObject target = null;
            if (direction == "TownHall")
                target = level.GetGameObjectManager().GetTownHall(level.GetStage());
            if (target == null && direction != "PlayAreaCenter")
            {
                var filter = new LogicGameObjectFilter();
                filter.AddGameObjectType(LogicGameObjectType.BUILDING);
                target = level.GetGameObjectManager().GetClosestGameObject(center.m_x, center.m_y, filter);
            }
            int x = target?.GetMidX() ?? level.GetWidth() / 2;
            int y = target?.GetMidY() ?? level.GetHeight() / 2;
            return LogicMath.GetAngle(x - center.m_x, y - center.m_y);
        }

        // Division order affects odd group sizes.
        private static int GetSpawnAngle(string pattern, int index, int count, int front, int squadId)
        {
            switch (pattern)
            {
                case "Circle":
                    return (front + 360 / count * (index + 1) + 180) % 360;
                case "SemiCircleBehind":
                case "SemiCircleInFront":
                    int half = LogicMath.Max(count / 2, 1);
                    int angle = 90 * (100 * (half - index / 2) / half) / 100;
                    return front + (pattern == "SemiCircleBehind" ? 180 : 0) + (index % 2 == 0 ? angle : -angle);
                case "InFront":
                case "Behind":
                    return front + (pattern == "Behind" ? 180 : 0) + 360 / count * (index + 1) % 30;
                case "ArcInFront":
                case "ArcBehind":
                    return front + (pattern == "ArcBehind" ? 180 : 0) + (count == 1 ? 0 : 90 * index / (count - 1) - 45);
                case "LineAlong":
                case "LineAcross":
                    return front + (pattern == "LineAcross" ? 90 : 0) + (2 * index - count + 1 < 0 ? 180 : 0);
                default:
                    return unchecked(59 * squadId) % 360 + 360 * index / count;
            }
        }

        private static bool GetSquadPosition(LogicTileMap map, int x, int y, LogicVector2 result, int radius, bool flying, bool capital)
        {
            if (capital)
                return map.GetNearestPassablePosition(x, y, result, radius);

            int best = int.MaxValue;
            for (int sx = (x - radius) >> 8; sx <= (x + radius) >> 8; sx++)
            {
                for (int sy = (y - radius) >> 8; sy <= (y + radius) >> 8; sy++)
                {
                    if (!map.IsValidAttackPos(sx >> 1, sy >> 1) || !flying && !map.IsPassablePathFinder(sx, sy))
                        continue;
                    int distance = LogicMath.Max(LogicMath.Abs(x - (sx << 8)), LogicMath.Abs(y - (sy << 8)));
                    if (distance < best)
                    {
                        result.m_x = sx << 8;
                        result.m_y = sy << 8;
                        best = distance;
                    }
                }
            }
            return best != int.MaxValue;
        }

        private static LogicCharacter CreateAttacker(LogicCharacterData characterData, LogicLevel level, int upgLevel, int x, int y,
                                                      int delay = 0, LogicSpecialAbilityData ability = null, int abilityLevel = 0, LogicSquadData squad = null)
        {
            LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(characterData, level, level.GetVillageType(), level.GetStage());

            character.SetSpawnTimer(characterData.GetSpawnIdle());
            character.SetSpawnDelay(delay);
            character.SetValue332(delay > 0);
            character.SetUpgradeLevel(upgLevel);
            if (ability != null)
            {
                LogicSpecialAbilityComponent component = character.GetSpecialAbilityComponent();
                if (component == null)
                {
                    component = new LogicSpecialAbilityComponent(character);
                    character.AddComponent(component);
                }
                component.AddSpecialAbility(ability, abilityLevel);
            }
            character.SetInitialPosition(x, y);

            character.m_squadData = squad;
            if (characterData.IsSecondaryTroop() && level.GetCapitalDistrict() == null)
                character.GetCombatComponent().SetTotalTargets(0);

            if (character.GetCharacterData().IsJumper())
            {
                character.GetMovementComponent().EnableJump(3600000);
                character.GetCombatComponent().RefreshTarget(true);
            }

            if (character.GetCharacterData().GetNoClipping())
            {
                character.GetMovementComponent().SetNoClipping(true);
            }

            level.GetGameObjectManager().AddGameObject(character, -1);

            if (delay <= 0)
                character.GetListener()?.OnDeploy();
            character.DoAutoMergeForAttacker();
            character.ActivateSpecialAbility(false, true);
            LogicSpell.ApplyActiveSpells(character);
            LogicTriggerComponent.CheckTriggers(character);

            if (squad != null && level.GetCapitalDistrict() != null)
            {
                character.GetCombatComponent().SetTotalTargets(0);
            }

            return character;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicPlaceAttackerCommand load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);

            LogicJSONNumber dataNumber = jsonRoot.GetJSONNumber("d");

            if (dataNumber != null)
            {
                this.m_data = LogicDataTables.GetDataById(dataNumber.GetIntValue(), LogicDataType.CHARACTER, LogicDataType.CAPITAL_CHARACTER);
            }

            if (this.m_data == null)
            {
                Debugger.Error("Replay LogicPlaceAttackerCommand load failed! Character is NULL!");
            }

            this.m_x = jsonRoot.GetJSONNumber("x").GetIntValue();
            this.m_y = jsonRoot.GetJSONNumber("y").GetIntValue();
            this.m_allianceSiegeMachine = jsonRoot.GetJSONBoolean("a")?.IsTrue() ?? false;
            this.m_allianceSiegeUnitIndex = jsonRoot.GetJSONNumber("s")?.GetIntValue() ?? 0;
            this.m_expendable = jsonRoot.GetJSONBoolean("e")?.IsTrue() ?? false;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            jsonObject.Put("base", base.GetJSONForReplay());

            if (this.m_data != null)
            {
                jsonObject.Put("d", new LogicJSONNumber(this.m_data.GetGlobalID()));
            }

            jsonObject.Put("x", new LogicJSONNumber(this.m_x));
            jsonObject.Put("y", new LogicJSONNumber(this.m_y));
            jsonObject.Put("a", new LogicJSONBoolean(this.m_allianceSiegeMachine));
            jsonObject.Put("s", new LogicJSONNumber(this.m_allianceSiegeUnitIndex));

            if (this.m_expendable)
                jsonObject.Put("e", new LogicJSONBoolean(true));

            return jsonObject;
        }
    }
}