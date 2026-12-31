namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicBunkerComponent : LogicUnitStorageComponent
    {
        public const int PATROL_PATHS = 16;

        private readonly LogicGameObjectFilter m_filter;
        private LogicTimer m_requestCooldownTimer;
        private LogicTimer m_clanMailCooldownTimer;
        private LogicTimer m_replayShareCooldownTimer;
        private LogicTimer m_elderKickCooldownTimer;
        private LogicTimer m_challengeCooldownTimer;
        private LogicTimer m_arrangeWarCooldownTimer;
        private LogicArrayList<LogicVector2> m_patrolPath;

        private int m_team;
        private int m_mode;
        private int m_updateAvatarCooldown;
        private int m_bunkerSearchTime;
        private int m_troopSpawnOffset;
        private int m_unloadSpeed;
        private int m_bunkerSearchTimeOverride;
        private int m_spawnOffset;

        private bool m_deploymentStarted;
        private bool m_recordClanCastleDeployment;
        private bool m_skipSpawnOffset;
        private bool m_unitsSorted;

        public LogicBunkerComponent(LogicGameObject gameObject, int capacity) : base(gameObject, capacity)
        {
            this.m_team = 1;
            this.m_mode = 1;

            this.m_filter = new LogicGameObjectFilter();
            this.m_filter.AddGameObjectType(LogicGameObjectType.CHARACTER);
            this.m_filter.PassEnemyOnly(gameObject);

            this.m_unloadSpeed = -1;
            this.m_recordClanCastleDeployment = true;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_filter.Destruct();
            this.m_patrolPath = null;

            this.m_requestCooldownTimer = null;
            this.m_clanMailCooldownTimer = null;
            this.m_replayShareCooldownTimer = null;
            this.m_elderKickCooldownTimer = null;
            this.m_challengeCooldownTimer = null;
            this.m_arrangeWarCooldownTimer = null;
        }

        public void SetBunkerSearchTime(int value)
        {
            this.m_bunkerSearchTime = value;
        }

        public void SetBunkerSearchTimeOverride(int value)
        {
            this.m_bunkerSearchTimeOverride = value;
        }

        public void SetSpawnOffset(int value)
        {
            this.m_spawnOffset = value;
        }

        public void SetRecordClanCastleDeployment(bool value)
        {
            this.m_recordClanCastleDeployment = value;
        }

        public void SetSkipSpawnOffset(bool value)
        {
            this.m_skipSpawnOffset = value;
        }

        public void SetUnitsSorted(bool value)
        {
            this.m_unitsSorted = value;
        }

        public int GetTeam()
        {
            return this.m_team;
        }

        public void SetTeam(int value)
        {
            this.m_team = value;
        }

        public int GetMode()
        {
            return this.m_mode;
        }

        public void SetMode(int value)
        {
            this.m_mode = value;
            this.m_parent.GetListener()?.RefreshState();
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.BUNKER;
        }

        public void StartRequestCooldownTime()
        {
            if (this.m_requestCooldownTimer == null)
            {
                this.m_requestCooldownTimer = new LogicTimer();
            }

            this.m_requestCooldownTimer.StartTimer(this.GetTotalRequestCooldownTime(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public void StartClanMailCooldownTime()
        {
            if (this.m_clanMailCooldownTimer == null)
            {
                this.m_clanMailCooldownTimer = new LogicTimer();
            }

            this.m_clanMailCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetClanMailCooldown(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public void StartChallengeCooldownTime()
        {
            this.StartChallengeCooldown();
        }

        public void StartChallengeCooldown()
        {
            if (this.m_challengeCooldownTimer == null)
            {
                this.m_challengeCooldownTimer = new LogicTimer();
            }

            this.m_challengeCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetChallengeCooldown(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public void StartReplayShareCooldownTime()
        {
            if (this.m_replayShareCooldownTimer == null)
            {
                this.m_replayShareCooldownTimer = new LogicTimer();
            }

            this.m_replayShareCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetReplayShareCooldown(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public void StartArrangedWarCooldownTime()
        {
            if (this.m_arrangeWarCooldownTimer == null)
            {
                this.m_arrangeWarCooldownTimer = new LogicTimer();
            }

            this.m_arrangeWarCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetArrangeWarCooldown(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public void StopRequestCooldownTime()
        {
            if (this.m_requestCooldownTimer != null)
            {
                this.m_requestCooldownTimer.Destruct();
                this.m_requestCooldownTimer = null;
            }
        }

        public void StopReplayShareCooldownTime()
        {
            if (this.m_replayShareCooldownTimer != null)
            {
                this.m_replayShareCooldownTimer.Destruct();
                this.m_replayShareCooldownTimer = null;
            }
        }

        public int GetRequestCooldownTime()
        {
            if (this.m_requestCooldownTimer != null)
            {
                return this.m_requestCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
        }

        public void StartElderKickCooldownTime()
        {
            if (this.m_elderKickCooldownTimer == null)
            {
                this.m_elderKickCooldownTimer = new LogicTimer();
            }

            this.m_elderKickCooldownTimer.StartTimer(LogicDataTables.GetGlobals().GetElderKickCooldown(), this.m_parent.GetLevel().GetLogicTime(), false, -1);
        }

        public int GetElderCooldownTime()
        {
            return this.GetElderKickCooldownTime();
        }

        public int GetElderKickCooldownTime()
        {
            if (this.m_elderKickCooldownTimer != null)
            {
                return this.m_elderKickCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
        }

        public int GetReplayShareCooldownTime()
        {
            if (this.m_replayShareCooldownTimer != null)
            {
                return this.m_replayShareCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
        }

        public int GetArrangedWarCooldownTime()
        {
            if (this.m_arrangeWarCooldownTimer != null)
            {
                return this.m_arrangeWarCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
        }

        public int GetTotalRequestCooldownTime()
        {
            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null && homeOwnerAvatar.IsClientAvatar())
            {
                return ((LogicClientAvatar) homeOwnerAvatar).GetAllianceTroopRequestCooldown();
            }

            return LogicDataTables.GetGlobals().GetAllianceTroopRequestCooldown();
        }

        public int GetClanMailCooldownTime()
        {
            if (this.m_clanMailCooldownTimer != null)
            {
                return this.m_clanMailCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
        }

        public int GetChallengeCooldownTime()
        {
            if (this.m_challengeCooldownTimer != null)
            {
                return this.m_challengeCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());
            }

            return 0;
        }

        public override void LoadingFinished()
        {
            LogicLevel level = this.m_parent.GetLevel();
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_requestCooldownTimer?.Clamp(level, this.GetTotalRequestCooldownTime(), false);
            this.m_clanMailCooldownTimer?.Clamp(level, globals.GetClanMailCooldown(), false);
            this.m_replayShareCooldownTimer?.Clamp(level, globals.GetReplayShareCooldown(), false);
            this.m_elderKickCooldownTimer?.Clamp(level, globals.GetElderKickCooldown(), false);
            this.m_challengeCooldownTimer?.Clamp(level, globals.GetChallengeCooldown(), false);
            this.m_arrangeWarCooldownTimer?.Clamp(level, globals.GetArrangeWarCooldown(), false);

            if (level.IsNpcVillage())
            {
                this.SetMode(0);
            }

            if (level.IsInCombatState())
            {
                this.m_patrolPath = this.CreatePatrolPath();
            }
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            LogicTime time = this.m_parent.GetLevel().GetLogicTime();
            this.m_requestCooldownTimer = LogicTimer.Load(jsonObject, time, "unit_req_time", "unit_req_time_end", "unit_req_time_ff");
            this.m_clanMailCooldownTimer = LogicTimer.Load(jsonObject, time, "clan_mail_time", "clan_mail_time_end", "clan_mail_time_ff");
            this.m_replayShareCooldownTimer = LogicTimer.Load(jsonObject, time, "share_replay_time", "share_replay_time_end", "share_replay_time_ff");
            this.m_elderKickCooldownTimer = LogicTimer.Load(jsonObject, time, "elder_kick_time", "elder_kick_time_end", "elder_kick_time_ff");
            this.m_challengeCooldownTimer = LogicTimer.Load(jsonObject, time, "challenge_time", "challenge_time_end", "challenge_time_ff");
            this.m_arrangeWarCooldownTimer = LogicTimer.Load(jsonObject, time, "arrwar_time", "arrwar_time_end", "arrwar_time_ff");
            this.SetMode(LogicJSONHelper.GetInt(jsonObject, "mode", 1));
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            LogicTime time = this.m_parent.GetLevel().GetLogicTime();
            if (this.m_requestCooldownTimer?.GetRemainingSeconds(time) > 0)
            {
                this.m_requestCooldownTimer.Save(jsonObject, time, "unit_req_time", "unit_req_time_end", "unit_req_time_ff");
            }

            if (this.m_clanMailCooldownTimer?.GetRemainingSeconds(time) > 0)
            {
                this.m_clanMailCooldownTimer.Save(jsonObject, time, "clan_mail_time", "clan_mail_time_end", "clan_mail_time_ff");
            }

            if (this.m_replayShareCooldownTimer?.GetRemainingSeconds(time) > 0)
            {
                this.m_replayShareCooldownTimer.Save(jsonObject, time, "share_replay_time", "share_replay_time_end", "share_replay_time_ff");
            }

            if (this.m_elderKickCooldownTimer?.GetRemainingSeconds(time) > 0)
            {
                this.m_elderKickCooldownTimer.Save(jsonObject, time, "elder_kick_time", "elder_kick_time_end", "elder_kick_time_ff");
            }

            if (this.m_challengeCooldownTimer?.GetRemainingSeconds(time) > 0)
            {
                this.m_challengeCooldownTimer.Save(jsonObject, time, "challenge_time", "challenge_time_end", "challenge_time_ff");
            }

            if (this.m_arrangeWarCooldownTimer?.GetRemainingSeconds(time) > 0)
            {
                this.m_arrangeWarCooldownTimer.Save(jsonObject, time, "arrwar_time", "arrwar_time_end", "arrwar_time_ff");
            }

            jsonObject.Put("mode", new LogicJSONNumber(this.m_mode));
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            jsonObject.Put("mode", new LogicJSONNumber(this.m_mode));
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.SetMode(0);
        }

        public override void Tick()
        {
            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();

            int state = this.m_parent.GetLevel().GetState();

            if (homeOwnerAvatar != null && (state == 1 || state == 4))
            {
                this.m_updateAvatarCooldown += 64;

                if (this.m_updateAvatarCooldown > 1000)
                {
                    if (state == 1)
                    {
                        homeOwnerAvatar.StarBonusTickSecond();
                        homeOwnerAvatar.BuilderBaseStarBonusTickSecond();
                        homeOwnerAvatar.MaxArmyTickSecond();
                        homeOwnerAvatar.StarBonusMultiplierTickSecond();
                    }

                    homeOwnerAvatar.HeroPotionTickSecond();

                    this.m_updateAvatarCooldown -= 1000;
                }
            }

            if (!this.m_parent.IsAlive() || this.IsEmpty() || this.m_mode == 1)
            {
                return;
            }

            bool consumedByProjectiles = false;

            if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
            {
                LogicCharacter parent = (LogicCharacter) this.m_parent;

                if (parent.GetRecalled() && !parent.IsRedeploying())
                {
                    return;
                }

                consumedByProjectiles = parent.GetCharacterData().GetProjetileConsumesBunkerTroops();
            }

            if (this.m_bunkerSearchTime > 0 || consumedByProjectiles)
            {
                this.m_bunkerSearchTime -= 64;
                return;
            }

            int unitTypes = 0;
            bool unitsAllowed = true;

            if (this.m_team == 1)
            {
                int radius = this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER ? 38400 : LogicDataTables.GetGlobals().GetClanCastleRadius();

                unitTypes = LogicBunkerComponent.HasUnitsInsideRadius(radius, this.m_parent.GetMidX(), this.m_parent.GetMidY(),
                                                                      this.m_parent.GetGameObjectManager().GetGameObjects(LogicGameObjectType.CHARACTER));
                unitsAllowed = unitTypes != 0;

                LogicHitpointComponent hitpointComponent = this.m_parent.GetHitpointComponent();

                if (!unitsAllowed && hitpointComponent.GetMaxHitpoints() * 0.5f > hitpointComponent.GetHitpoints())
                {
                    for (int i = 0; i < this.GetUnitTypeCount() && !unitsAllowed; i++)
                    {
                        LogicCombatItemData unitData = this.GetUnitType(i);

                        unitsAllowed = unitData != null && unitData.GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER &&
                                       ((LogicCharacterData) unitData).IsGoblinDragonOrGiantPekka();
                    }
                }
            }

            LogicCharacterData data = null;
            int upgLevel = -1;

            if (unitsAllowed)
            {
                if (!this.m_unitsSorted)
                {
                    this.SortUnits();
                    this.m_unitsSorted = true;
                }

                for (int i = 0; i < this.GetUnitTypeCount(); i++)
                {
                    if (this.GetUnitType(i) == null || this.GetUnitCount(i) < 1)
                    {
                        continue;
                    }

                    this.m_deploymentStarted = true;

                    if (this.GetUnitType(i).GetCombatItemType() != LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    {
                        continue;
                    }

                    LogicCharacterData unitData = (LogicCharacterData) this.GetUnitType(i);

                    upgLevel = this.GetUnitLevel(i);

                    if (upgLevel < unitData.GetUpgradeLevelCount() &&
                        (unitTypes != 1 || unitData.GetAttackerItemData(upgLevel).GetTrackGroundTargets(false)) &&
                        (unitTypes != 2 || unitData.GetAttackerItemData(upgLevel).GetTrackAirTargets(false)))
                    {
                        this.RemoveUnits(unitData, upgLevel, 1);
                        data = unitData;
                        break;
                    }
                }
            }

            if (data != null)
            {
                LogicCharacterData spawnData = this.m_team == 1 && data.GetDefensiveTroop() != null ? data.GetDefensiveTroop() : data;
                LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(spawnData, this.m_parent.GetLevel(), this.m_parent.GetVillageType(), this.m_parent.GetStage());

                LogicCharacter allianceCharacter = null;

                if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER &&
                    ((LogicCharacter) this.m_parent).GetCharacterData().GetSpawnAllianceTroopsWithBunkerTroops() &&
                    this.m_parent.GetLevel().GetPlayerAvatar().GetAllianceCastleUsedCapacity() >= 1)
                {
                    LogicArrayList<LogicUnitSlot> allianceUnits = new LogicArrayList<LogicUnitSlot>();

                    allianceUnits.AddAll(this.m_parent.GetLevel().GetPlayerAvatar().GetBattleAllianceUnits());
                    LogicUnitSlot.SortArray(allianceUnits);

                    int slotIdx = 0;

                    while (slotIdx < allianceUnits.Size() && allianceUnits[slotIdx].GetCount() < 1)
                    {
                        slotIdx += 1;
                    }

                    if (slotIdx < allianceUnits.Size() && allianceUnits[slotIdx].GetData() is LogicCharacterData allianceUnitData)
                    {
                        int allianceUnitLevel = allianceUnits[slotIdx].GetLevel();
                        LogicAvatar visitorAvatar = this.m_parent.GetLevel().GetVisitorAvatar();
                        LogicBattleLog battleLog = this.m_parent.GetLevel().GetBattleLog();

                        visitorAvatar.RemoveAllianceUnit(allianceUnitData, allianceUnitLevel);
                        visitorAvatar.GetChangeListener().AllianceUnitRemoved(allianceUnitData, allianceUnitLevel);
                        battleLog.IncrementDeployedAttackerClanCastleUnits(allianceUnitData, 1, allianceUnitLevel);
                        battleLog.SetAllianceCastleUsed();

                        allianceCharacter = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(allianceUnitData, this.m_parent.GetLevel(), this.m_parent.GetVillageType(), this.m_parent.GetStage());
                        allianceCharacter.SetAllianceUnitData(allianceUnitData);
                        allianceCharacter.GetHitpointComponent().SetTeam(this.m_team);
                        allianceCharacter.SetUpgradeLevel(allianceUnitLevel);
                        allianceCharacter.SetSpawnedFromAllianceCastle();

                        if (allianceCharacter.GetCharacterData().IsJumper())
                        {
                            allianceCharacter.GetMovementComponent().EnableJump(3600000);
                        }
                    }
                }

                if (spawnData != data)
                {
                    character.SetAllianceUnitData(data);
                }

                character.GetHitpointComponent().SetTeam(this.m_team);

                upgLevel = upgLevel == -1 ? 0 : upgLevel;

                character.SetUpgradeLevel(upgLevel);
                character.SetSpawnedFromAllianceCastle();

                if (character.GetCharacterData().IsJumper())
                {
                    character.GetMovementComponent().EnableJump(3600000);
                }

                if (this.m_team != 0)
                {
                    if (LogicDataTables.GetGlobals().EnableDefendingAllianceTroopJump())
                    {
                        character.GetMovementComponent().EnableJump(3600000);
                    }

                    if (LogicDataTables.GetGlobals().AllianceTroopsPatrol())
                    {
                        character.GetCombatComponent().SetSearchRadius(LogicDataTables.GetGlobals().GetClanCastleRadius() >> 9);

                        if (this.m_parent.GetGameObjectType() == LogicGameObjectType.BUILDING)
                        {
                            character.GetMovementComponent().SetBaseBuilding(this.m_parent);
                        }
                    }

                    if (this.m_recordClanCastleDeployment)
                    {
                        this.m_parent.GetLevel().GetBattleLog().IncrementDeployedDefenderClanCastleUnits(spawnData, 1, upgLevel);
                    }
                }
                else
                {
                    LogicLevel level = this.m_parent.GetLevel();

                    bool warAttack = level.GetState() == 2 && (level.GetMatchType() == 3 || level.GetMatchType() == 7 || level.GetMatchType() == 5 && level.GetArrangedWar());

                    if (LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar()) == null && this.m_recordClanCastleDeployment && (!warAttack || level.IsBorrowedArmyAttack()))
                    {
                        LogicAvatar visitorAvatar = this.m_parent.GetLevel().GetVisitorAvatar();

                        visitorAvatar.RemoveAllianceUnit(spawnData, character.GetUpgradeLevel());
                        visitorAvatar.GetChangeListener().AllianceUnitRemoved(spawnData, character.GetUpgradeLevel());
                    }

                    if (this.m_recordClanCastleDeployment)
                    {
                        LogicBattleLog battleLog = this.m_parent.GetLevel().GetBattleLog();

                        battleLog.IncrementDeployedAttackerClanCastleUnits(spawnData, 1, upgLevel);
                        battleLog.SetAllianceCastleUsed();
                    }
                }

                if (this.m_team == 1 && this.m_parent.GetGameObjectType() != LogicGameObjectType.CHARACTER)
                {
                    int direction = (this.m_troopSpawnOffset & 1) != 0 ? -1 : 1;
                    int directionX = (this.m_troopSpawnOffset & 2) != 0 ? 0 : direction;
                    int directionY = (this.m_troopSpawnOffset & 2) != 0 ? direction : 0;

                    this.m_troopSpawnOffset = this.m_troopSpawnOffset <= 2 ? this.m_troopSpawnOffset + 1 : 0;

                    character.SetInitialPosition(this.m_parent.GetMidX() + ((this.m_parent.GetWidthInTiles() << 8) - 128) * directionX,
                                                 this.m_parent.GetMidY() + ((this.m_parent.GetHeightInTiles() << 8) - 128) * directionY);
                }
                else
                {
                    int posX = this.m_parent.GetX();
                    int posY = this.m_parent.GetY();

                    if (!this.m_skipSpawnOffset)
                    {
                        if (this.m_spawnOffset >= 1)
                        {
                            int angle = this.m_parent.GetDirection();

                            posX += (this.m_spawnOffset * LogicMath.Cos(angle)) >> 10;
                            posY += (this.m_spawnOffset * LogicMath.Sin(angle)) >> 10;
                        }
                        else
                        {
                            posX += (this.m_parent.GetWidthInTiles() << 9) - 128;
                            posY += this.m_parent.GetHeightInTiles() << 8;
                        }

                        if (!this.m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
                        {
                            posX = this.m_parent.GetX();
                            posY = this.m_parent.GetY();
                        }
                    }

                    if (!this.m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
                    {
                        LogicVector2 position = new LogicVector2();

                        if (this.m_parent.GetTileMap().GetNearestPassablePosition(posX, posY, position, 1024))
                        {
                            posX = position.m_x;
                            posY = position.m_y;
                        }

                        position.Destruct();
                    }

                    character.SetInitialPosition(posX, posY);
                    allianceCharacter?.SetInitialPosition(posX, posY);
                }

                this.m_parent.GetGameObjectManager().AddGameObject(character, -1);

                character.ActivateSpecialAbility(false, false);

                LogicSpell.ApplyActiveSpells(character);
                LogicTriggerComponent.CheckTriggers(character);

                if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter parent = (LogicCharacter) this.m_parent;

                    if (parent.GetIsClonedUnit())
                    {
                        character.SetIsClonedUnit(true, parent.GetDuplicateLifeTime());
                    }
                }

                if (allianceCharacter != null)
                {
                    this.m_parent.GetGameObjectManager().AddGameObject(allianceCharacter, -1);

                    allianceCharacter.ActivateSpecialAbility(false, false);

                    LogicSpell.ApplyActiveSpells(allianceCharacter);
                    LogicTriggerComponent.CheckTriggers(allianceCharacter);

                    LogicCharacter parent = (LogicCharacter) this.m_parent;

                    if (parent.GetIsClonedUnit())
                    {
                        allianceCharacter.SetIsClonedUnit(true, parent.GetDuplicateLifeTime());
                    }
                }
            }

            if (this.m_unloadSpeed >= 0)
            {
                this.m_bunkerSearchTime += this.m_unloadSpeed;
            }
            else
            {
                this.m_bunkerSearchTime = this.m_bunkerSearchTimeOverride > 0 ? this.m_bunkerSearchTimeOverride : LogicDataTables.GetGlobals().GetBunkerSearchTime();
            }

            this.m_bunkerSearchTime -= 64;
        }

        public override void FastForwardTime(int time)
        {
            if (this.m_requestCooldownTimer != null)
            {
                this.m_requestCooldownTimer.FastForward(time);
            }

            if (this.m_replayShareCooldownTimer != null)
            {
                this.m_replayShareCooldownTimer.FastForward(time);
            }

            if (this.m_elderKickCooldownTimer != null)
            {
                this.m_elderKickCooldownTimer.FastForward(time);
            }

            if (this.m_clanMailCooldownTimer != null)
            {
                this.m_clanMailCooldownTimer.FastForward(time);
            }

            if (this.m_challengeCooldownTimer != null)
            {
                this.m_challengeCooldownTimer.FastForward(time);
            }

            LogicAvatar homeOwnerAvatar = this.m_parent.GetLevel().GetHomeOwnerAvatar();

            if (homeOwnerAvatar != null)
            {
                homeOwnerAvatar.FastForwardStarBonusTimerSeconds(time);
                homeOwnerAvatar.FastForwardBuilderBaseStarBonusTimerSeconds(time);
            }
        }

        public LogicArrayList<LogicVector2> GetPatrolPath()
        {
            return this.m_patrolPath;
        }

        public LogicArrayList<LogicVector2> CreatePatrolPath()
        {
            int width = this.m_parent.GetWidthInTiles() << 8;
            int height = this.m_parent.GetHeightInTiles() << 8;

            if (width * width + height * height <= 0x240000)
            {
                int midX = this.m_parent.GetMidX();
                int midY = this.m_parent.GetMidY();

                LogicVector2 tmp1 = new LogicVector2();
                LogicVector2 tmp2 = new LogicVector2();
                LogicVector2 tmp3 = new LogicVector2();
                LogicVector2 tmp4 = new LogicVector2();

                tmp2.Set(midX, midY);

                LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(LogicBunkerComponent.PATROL_PATHS);

                for (int i = 0, j = 360; i < LogicBunkerComponent.PATROL_PATHS; i++, j += 720)
                {
                    tmp1.Set(midX + LogicMath.Cos(j >> 5, 1536), midY + LogicMath.Sin(j >> 5, 1536));
                    LogicHeroBaseComponent.FindPoint(this.m_parent.GetTileMap(), tmp3, tmp2, tmp1, tmp4);
                    wayPoints.Add(new LogicVector2(tmp4.m_x, tmp4.m_y));
                }

                tmp1.Destruct();
                tmp2.Destruct();
                tmp3.Destruct();
                tmp4.Destruct();

                return wayPoints;
            }
            else
            {
                int startX = this.m_parent.GetX() + (this.m_parent.GetWidthInTiles() << 9) - 128;
                int startY = this.m_parent.GetY() + (this.m_parent.GetHeightInTiles() << 9) - 128;
                int endX = this.m_parent.GetX() + 128;
                int endY = this.m_parent.GetY() + 128;

                LogicArrayList<LogicVector2> wayPoints = new LogicArrayList<LogicVector2>(4);

                wayPoints.Add(new LogicVector2(startX, startY));
                wayPoints.Add(new LogicVector2(endX, startY));
                wayPoints.Add(new LogicVector2(endX, endY));
                wayPoints.Add(new LogicVector2(startX, endY));

                return wayPoints;
            }
        }

        // 1 ground, 2 air, 3 both.
        public static int HasUnitsInsideRadius(int radius, int x, int y, LogicArrayList<LogicGameObject> gameObjects)
        {
            int unitTypes = 0;

            for (int i = 0; i < gameObjects.Size(); i++)
            {
                LogicCharacter character = (LogicCharacter) gameObjects[i];
                int unitType = character.IsFlying() ? 2 : 1;

                if ((unitTypes & unitType) != 0)
                {
                    continue;
                }

                LogicHitpointComponent hitpointComponent = character.GetHitpointComponent();
                LogicCombatComponent combatComponent = character.GetCombatComponent();

                if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetDefenceUnitProductionBuilding() != null) ||
                    character.IsInvisible() || character.GetCharacterData().GetDoesNotOpenCC() || character.HasMovementOverrideAbility() ||
                    !character.IsValidTarget272() || character.GetRecalled() && !character.IsRedeploying())
                {
                    continue;
                }

                if (character.IsAlive() && hitpointComponent != null && hitpointComponent.GetTeam() == 0 &&
                    character.GetPosition().GetDistanceSquaredTo(x, y) < radius * radius)
                {
                    unitTypes |= unitType;

                    if (unitTypes == 3)
                    {
                        break;
                    }
                }
            }

            return unitTypes;
        }

        public LogicCharacterData ConsumeBunkerUnitForAttack(out int upgLevel)
        {
            upgLevel = -1;

            if (!this.m_unitsSorted)
            {
                this.SortUnits();
                this.m_unitsSorted = true;
            }

            if (this.m_team != 0)
            {
                return null;
            }

            LogicCharacterData data = null;

            for (int i = 0; i < this.GetUnitTypeCount(); i++)
            {
                if (this.GetUnitType(i) != null && this.GetUnitCount(i) >= 1)
                {
                    this.m_deploymentStarted = true;

                    if (this.GetUnitType(i).GetCombatItemType() == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER)
                    {
                        data = (LogicCharacterData) this.GetUnitType(i);
                        upgLevel = this.GetUnitLevel(i);
                        break;
                    }
                }
            }

            if (data == null)
            {
                return null;
            }

            this.RemoveUnits(data, upgLevel, 1);

            if (this.m_recordClanCastleDeployment)
            {
                LogicAvatar visitorAvatar = this.m_parent.GetLevel().GetVisitorAvatar();

                visitorAvatar.RemoveAllianceUnit(data, upgLevel);
                visitorAvatar.GetChangeListener().AllianceUnitRemoved(data, upgLevel);

                LogicBattleLog battleLog = this.m_parent.GetLevel().GetBattleLog();

                battleLog.IncrementDeployedAttackerClanCastleUnits(data, 1, upgLevel);
                battleLog.SetAllianceCastleUsed();
            }

            return data;
        }

        public void ReleaseRemainingUnits()
        {
            LogicCharacterData data = this.ConsumeBunkerUnitForAttack(out int upgLevel);

            while (data != null)
            {
                LogicCharacterData spawnData = this.m_team == 1 && data.GetDefensiveTroop() != null ? data.GetDefensiveTroop() : data;
                LogicCharacter character = (LogicCharacter) LogicGameObjectFactory.CreateGameObject(spawnData, this.m_parent.GetLevel(), this.m_parent.GetVillageType(), this.m_parent.GetStage());

                if (spawnData != data)
                {
                    character.SetAllianceUnitData(data);
                }

                character.GetHitpointComponent().SetTeam(this.m_team);

                upgLevel = upgLevel == -1 ? 0 : upgLevel;

                character.SetUpgradeLevel(upgLevel);
                character.SetSpawnedFromAllianceCastle();

                if (character.GetCharacterData().IsJumper())
                {
                    character.GetMovementComponent().EnableJump(3600000);
                }

                if (this.m_team == 1)
                {
                    int direction = (this.m_troopSpawnOffset & 1) != 0 ? -1 : 1;
                    int directionX = (this.m_troopSpawnOffset & 2) != 0 ? 0 : direction;
                    int directionY = (this.m_troopSpawnOffset & 2) != 0 ? direction : 0;

                    this.m_troopSpawnOffset = this.m_troopSpawnOffset <= 2 ? this.m_troopSpawnOffset + 1 : 0;

                    character.SetInitialPosition(this.m_parent.GetMidX() + ((this.m_parent.GetWidthInTiles() << 8) - 128) * directionX,
                                                 this.m_parent.GetMidY() + ((this.m_parent.GetHeightInTiles() << 8) - 128) * directionY);
                }
                else
                {
                    int posX = this.m_parent.GetX();
                    int posY = this.m_parent.GetY();

                    if (!this.m_skipSpawnOffset)
                    {
                        if (this.m_spawnOffset >= 1)
                        {
                            int angle = this.m_parent.GetDirection();

                            posX += (this.m_spawnOffset * LogicMath.Cos(angle)) >> 10;
                            posY += (this.m_spawnOffset * LogicMath.Sin(angle)) >> 10;
                        }
                        else
                        {
                            posX += (this.m_parent.GetWidthInTiles() << 9) - 128;
                            posY += this.m_parent.GetHeightInTiles() << 8;
                        }

                        if (!this.m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
                        {
                            posX = this.m_parent.GetX();
                            posY = this.m_parent.GetY();
                        }
                    }

                    if (!this.m_parent.GetTileMap().IsPassablePathFinder(posX >> 8, posY >> 8))
                    {
                        LogicVector2 position = new LogicVector2();

                        if (this.m_parent.GetTileMap().GetNearestPassablePosition(posX, posY, position, 1024))
                        {
                            posX = position.m_x;
                            posY = position.m_y;
                        }

                        position.Destruct();
                    }

                    character.SetInitialPosition(posX, posY);
                }

                this.m_parent.GetGameObjectManager().AddGameObject(character, -1);

                character.ActivateSpecialAbility(false, false);

                LogicSpell.ApplyActiveSpells(character);
                LogicTriggerComponent.CheckTriggers(character);

                data = this.ConsumeBunkerUnitForAttack(out upgLevel);
            }
        }

        public void RefreshPatrolPath()
        {
            this.m_patrolPath = null;

            if (this.m_parent.GetLevel().IsInCombatState())
            {
                this.m_patrolPath = this.CreatePatrolPath();
            }
        }

        public void InitUnloadSpeed()
        {
            int maxTime = this.m_parent.GetLevel().GetLiveGlobalManager().GetSiegeUnloadMaxTime();

            if (maxTime < 1)
            {
                return;
            }

            int count = 0;

            for (int i = 0; i < this.GetUnitTypeCount(); i++)
            {
                count += this.GetUnitCount(i);
            }

            if (count > 1 && LogicDataTables.GetGlobals().GetBunkerSearchTime() * (count - 1) > maxTime)
            {
                this.m_unloadSpeed = maxTime / (count - 1);
            }
        }
    }
}
