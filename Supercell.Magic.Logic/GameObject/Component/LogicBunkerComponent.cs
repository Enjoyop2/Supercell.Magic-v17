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
        private int m_value92;
        private int m_value120;

        private bool m_value184;
        private bool m_value185;
        private bool m_value186;
        private bool m_value187;

        public LogicBunkerComponent(LogicGameObject gameObject, int capacity) : base(gameObject, capacity)
        {
            this.m_team = 1;
            this.m_mode = 1;

            this.m_filter = new LogicGameObjectFilter();
            this.m_filter.AddGameObjectType(LogicGameObjectType.CHARACTER);
            this.m_filter.PassEnemyOnly(gameObject);

            this.m_unloadSpeed = -1;
            this.m_value185 = true;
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

        /// <summary>The time until the next troop comes out.</summary>
        public void SetBunkerSearchTime(int value)
        {
            this.m_bunkerSearchTime = value;
        }

        /// <summary>The time between two troops, 0 for the one from the globals.</summary>
        public void SetValue92(int value)
        {
            this.m_value92 = value;
        }

        /// <summary>How far from the middle of the object the troops come out, 0 for its edge.</summary>
        public void SetValue120(int value)
        {
            this.m_value120 = value;
        }

        /// <summary>Whether the units are troops of a clan castle.</summary>
        public void SetValue185(bool value)
        {
            this.m_value185 = value;
        }

        /// <summary>Whether the troops come out at the position of the object itself.</summary>
        public void SetValue186(bool value)
        {
            this.m_value186 = value;
        }

        /// <summary>Whether the units are in the order in which they come out.</summary>
        public void SetValue187(bool value)
        {
            this.m_value187 = value;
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

        /// <summary>0 lets the troops come out, 1 keeps them asleep inside.</summary>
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

            if (homeOwnerAvatar != null)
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
            if (this.m_parent.GetLevel().IsInCombatState())
            {
                this.m_patrolPath = this.CreatePatrolPath();
            }
        }

        public override void Load(LogicJSONObject jsonObject)
        {
            if (this.m_requestCooldownTimer != null)
            {
                this.m_requestCooldownTimer.Destruct();
                this.m_requestCooldownTimer = null;
            }

            if (this.m_clanMailCooldownTimer != null)
            {
                this.m_clanMailCooldownTimer.Destruct();
                this.m_clanMailCooldownTimer = null;
            }

            if (this.m_replayShareCooldownTimer != null)
            {
                this.m_replayShareCooldownTimer.Destruct();
                this.m_replayShareCooldownTimer = null;
            }

            if (this.m_elderKickCooldownTimer != null)
            {
                this.m_elderKickCooldownTimer.Destruct();
                this.m_elderKickCooldownTimer = null;
            }

            if (this.m_challengeCooldownTimer != null)
            {
                this.m_challengeCooldownTimer.Destruct();
                this.m_challengeCooldownTimer = null;
            }

            if (this.m_arrangeWarCooldownTimer != null)
            {
                this.m_arrangeWarCooldownTimer.Destruct();
                this.m_arrangeWarCooldownTimer = null;
            }

            LogicJSONNumber unitRequestTimeNumber = jsonObject.GetJSONNumber("unit_req_time");

            if (unitRequestTimeNumber != null)
            {
                this.m_requestCooldownTimer = new LogicTimer();
                this.m_requestCooldownTimer.StartTimer(LogicMath.Min(unitRequestTimeNumber.GetIntValue(), this.GetTotalRequestCooldownTime()),
                                                       this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }

            LogicJSONNumber clanMailTimeNumber = jsonObject.GetJSONNumber("clan_mail_time");

            if (clanMailTimeNumber != null)
            {
                this.m_clanMailCooldownTimer = new LogicTimer();
                this.m_clanMailCooldownTimer.StartTimer(LogicMath.Min(clanMailTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetClanMailCooldown()),
                                                        this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }

            LogicJSONNumber shareReplayTimeNumber = jsonObject.GetJSONNumber("share_replay_time");

            if (shareReplayTimeNumber != null)
            {
                this.m_replayShareCooldownTimer = new LogicTimer();
                this.m_replayShareCooldownTimer.StartTimer(LogicMath.Min(shareReplayTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetReplayShareCooldown()),
                                                           this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }

            LogicJSONNumber elderKickTimeNumber = jsonObject.GetJSONNumber("elder_kick_time");

            if (elderKickTimeNumber != null)
            {
                this.m_elderKickCooldownTimer = new LogicTimer();
                this.m_elderKickCooldownTimer.StartTimer(LogicMath.Min(elderKickTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetElderKickCooldown()),
                                                         this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }

            LogicJSONNumber challengeTimeNumber = jsonObject.GetJSONNumber("challenge_time");

            if (challengeTimeNumber != null)
            {
                this.m_challengeCooldownTimer = new LogicTimer();
                this.m_challengeCooldownTimer.StartTimer(LogicMath.Min(challengeTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetChallengeCooldown()),
                                                         this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }

            LogicJSONNumber arrangeWarTimeNumber = jsonObject.GetJSONNumber("arrwar_time");

            if (arrangeWarTimeNumber != null)
            {
                this.m_arrangeWarCooldownTimer = new LogicTimer();
                this.m_arrangeWarCooldownTimer.StartTimer(LogicMath.Min(arrangeWarTimeNumber.GetIntValue(), LogicDataTables.GetGlobals().GetArrangeWarCooldown()),
                                                          this.m_parent.GetLevel().GetLogicTime(), false, -1);
            }

            this.SetMode(this.m_parent.GetLevel().IsNpcVillage() ? 0 : LogicJSONHelper.GetInt(jsonObject, "mode", 1));
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            if (this.m_requestCooldownTimer != null)
            {
                int remainingSecs = this.m_requestCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());

                if (remainingSecs > 0)
                {
                    jsonObject.Put("unit_req_time", new LogicJSONNumber(remainingSecs));
                }
            }

            if (this.m_clanMailCooldownTimer != null)
            {
                int remainingSecs = this.m_clanMailCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());

                if (remainingSecs > 0)
                {
                    jsonObject.Put("clan_mail_time", new LogicJSONNumber(remainingSecs));
                }
            }

            if (this.m_replayShareCooldownTimer != null)
            {
                int remainingSecs = this.m_replayShareCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());

                if (remainingSecs > 0)
                {
                    jsonObject.Put("share_replay_time", new LogicJSONNumber(remainingSecs));
                }
            }

            if (this.m_elderKickCooldownTimer != null)
            {
                int remainingSecs = this.m_elderKickCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());

                if (remainingSecs > 0)
                {
                    jsonObject.Put("elder_kick_time", new LogicJSONNumber(remainingSecs));
                }
            }

            if (this.m_challengeCooldownTimer != null)
            {
                int remainingSecs = this.m_challengeCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());

                if (remainingSecs > 0)
                {
                    jsonObject.Put("challenge_time", new LogicJSONNumber(remainingSecs));
                }
            }

            if (this.m_arrangeWarCooldownTimer != null)
            {
                int remainingSecs = this.m_arrangeWarCooldownTimer.GetRemainingSeconds(this.m_parent.GetLevel().GetLogicTime());

                if (remainingSecs > 0)
                {
                    jsonObject.Put("arrwar_time", new LogicJSONNumber(remainingSecs));
                }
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

                if (parent.GetRecalled() && !parent.GetValue394())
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
                                       ((LogicCharacterData) unitData).GetValue889();
                    }
                }
            }

            LogicCharacterData data = null;
            int upgLevel = -1;

            if (unitsAllowed)
            {
                if (!this.m_value187)
                {
                    this.SortUnits();
                    this.m_value187 = true;
                }

                for (int i = 0; i < this.GetUnitTypeCount(); i++)
                {
                    if (this.GetUnitType(i) == null || this.GetUnitCount(i) < 1)
                    {
                        continue;
                    }

                    this.m_value184 = true;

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

                if (spawnData != data)
                {
                    character.SetValue464(data);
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

                    if (this.m_value185)
                    {
                        this.m_parent.GetLevel().GetBattleLog().IncrementDeployedDefenderClanCastleUnits(spawnData, 1, upgLevel);
                    }
                }
                else
                {
                    LogicLevel level = this.m_parent.GetLevel();

                    bool warAttack = level.GetState() == 2 && (level.GetMatchType() == 3 || level.GetMatchType() == 7 || level.GetMatchType() == 5 && level.GetArrangedWar());

                    if (LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar()) == null && this.m_value185 && (!warAttack || level.GetValue1216()))
                    {
                        LogicAvatar visitorAvatar = this.m_parent.GetLevel().GetVisitorAvatar();

                        visitorAvatar.RemoveAllianceUnit(spawnData, character.GetUpgradeLevel());
                        visitorAvatar.GetChangeListener().AllianceUnitRemoved(spawnData, character.GetUpgradeLevel());
                    }

                    if (this.m_value185)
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

                    if (!this.m_value186)
                    {
                        if (this.m_value120 >= 1)
                        {
                            int angle = this.m_parent.GetDirection();

                            posX += (this.m_value120 * LogicMath.Cos(angle)) >> 10;
                            posY += (this.m_value120 * LogicMath.Sin(angle)) >> 10;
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

                if (this.m_parent.GetGameObjectType() == LogicGameObjectType.CHARACTER)
                {
                    LogicCharacter parent = (LogicCharacter) this.m_parent;

                    if (parent.GetIsClonedUnit())
                    {
                        character.SetIsClonedUnit(true, parent.GetDuplicateLifeTime());
                    }
                }
            }

            if (this.m_unloadSpeed >= 0)
            {
                this.m_bunkerSearchTime += this.m_unloadSpeed;
            }
            else
            {
                this.m_bunkerSearchTime = this.m_value92 > 0 ? this.m_value92 : LogicDataTables.GetGlobals().GetBunkerSearchTime();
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

        /// <returns>1 when a ground troop is inside the radius, 2 for a flying one and 3 for both.</returns>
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

                if (combatComponent != null && (combatComponent.GetUndergroundTime() > 0 || combatComponent.GetValue1288() != null) ||
                    character.IsInvisible() || character.GetCharacterData().GetDoesNotOpenCC())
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

            if (!this.m_value187)
            {
                this.SortUnits();
                this.m_value187 = true;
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
                    this.m_value184 = true;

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

            if (this.m_value185)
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
                    character.SetValue464(data);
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

                    if (!this.m_value186)
                    {
                        if (this.m_value120 >= 1)
                        {
                            int angle = this.m_parent.GetDirection();

                            posX += (this.m_value120 * LogicMath.Cos(angle)) >> 10;
                            posY += (this.m_value120 * LogicMath.Sin(angle)) >> 10;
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

        /// <summary>Many troops come out faster, so that all are out before the maximum time has passed.</summary>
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
