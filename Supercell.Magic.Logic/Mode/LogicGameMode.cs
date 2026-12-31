namespace Supercell.Magic.Logic.Mode
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Battle;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Avatar.Stream;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicGameMode
    {
        private const int REPLAY_LEAD_IN_SUB_TICKS = 187;
        private const int SEASON_PASS_TASK_WIN_BATTLE = 168;

        private bool m_battleOver;
        private bool m_battleFinalized;
        private bool m_battlePauseDeferredForceEnd;
        private bool m_liveReplayMode;
        private bool m_skipPreSimulation;
        private bool m_liveReplayComplete;
        private bool m_friendlyAttack;

        private int m_state;
        private int m_visitType;
        private int m_currentTimestamp;
        private int m_debugFastForwardSecs;
        private bool m_debugFastForward134; // During a time skip of the debug menu.
        private int m_legendShieldTime;
        private int m_shieldTime;
        private int m_guardTime;
        private int m_personalBreakTime;
        private int m_startGuardTime;
        private int m_secondsSinceLastMaintenance;
        private int m_reengagementSeconds;
        private int m_lastAvailableReplaySubTick;
        private int m_nextStageDelayMillis = -1;
        private int m_remainingStageAttackSeconds;
        private int m_villageType;
        private int m_legendMatchmakingDuration;
        private int m_legendMatchmakingEndTimestamp;

        private readonly LogicBattleActionManager m_battleActionManager;
        private readonly LogicLevel m_level;
        private readonly LogicCommandManager m_commandManager;
        private readonly LogicCalendar m_calendar;
        private readonly LogicConfiguration m_configuration;

        private LogicTimer m_battleTimer;
        private LogicReplay m_replay;
        private LogicBattleModifierData m_battleModifierData;
        private StarBonusDeliveryData m_starBonusDeliveryData;

        public LogicGameMode()
        {
            this.m_level = new LogicLevel(this);
            this.m_battleActionManager = new LogicBattleActionManager(this.m_level);
            this.m_commandManager = new LogicCommandManager(this.m_level);
            this.m_calendar = new LogicCalendar();
            this.m_calendar.SetLevel(this.m_level);
            this.m_configuration = new LogicConfiguration();
            this.m_currentTimestamp = -1;
        }

        public bool IsLiveReplayMode() => this.m_liveReplayMode;
        public LogicBattleActionManager GetBattleActionManager() => this.m_battleActionManager;
        public bool HasPendingBattleAction() => this.m_battleActionManager.HasPendingAction();

        public int GetNextStageDelayMillis()
        {
            return this.m_nextStageDelayMillis;
        }

        public void Destruct()
        {
            this.m_level.Destruct();
            this.m_commandManager.Destruct();
            this.m_calendar.Destruct();

            if (this.m_battleTimer != null)
            {
                this.m_battleTimer.Destruct();
                this.m_battleTimer = null;
            }

            if (this.m_replay != null)
            {
                this.m_replay.Destruct();
                this.m_replay = null;
            }
        }

        // Add the running total again on the final write.
        public ChecksumHelper CalculateChecksum(LogicJSONObject root, bool includeGameObjects, bool includeAvatars = true)
        {
            ChecksumHelper checksum = new ChecksumHelper(root);

            checksum.StartObject("LogicGameMode");

            checksum.WriteValue("subtick", this.m_level.GetLogicTime().GetTick());
            checksum.WriteValue("m_currentTimestamp", this.m_currentTimestamp);

            if (includeAvatars)
            {
                if (this.m_level.GetHomeOwnerAvatar() != null)
                {
                    checksum.StartObject("homeOwner");
                    this.m_level.GetHomeOwnerAvatar().GetChecksum(checksum);
                    checksum.EndObject();
                }

                if (this.m_level.GetVisitorAvatar() != null)
                {
                    checksum.StartObject("visitor");
                    this.m_level.GetVisitorAvatar().GetChecksum(checksum);
                    checksum.EndObject();
                }
            }

            this.m_level.GetGameObjectManager().GetChecksum(checksum, includeGameObjects);

            checksum.WriteValue("m_battleSpeedMultiplier", this.m_level.GetBattleSpeedMultiplier());
            checksum.WriteValue("m_battlePauseStartSubTick", this.m_level.GetBattlePauseStartSubTick());
            checksum.WriteValue("m_battlePauseDeferredForceEnd", this.m_battlePauseDeferredForceEnd ? 1 : 0);
            checksum.WriteValue("m_battleFinalized", this.m_battleFinalized ? 1 : 0);

            if (this.m_calendar != null)
            {
                checksum.StartObject("calendar");
                this.m_calendar.GetChecksum(checksum);
                checksum.EndObject();
            }

            checksum.StartObject("heroProgression");
            this.m_level.GetHeroProgressionManager().GetChecksum(checksum);
            checksum.EndObject();
            checksum.StartObject("expendableCombatItems");
            this.m_level.GetExpendableCombatItemManager().GetChecksum(checksum);
            checksum.EndObject();

            checksum.WriteValue("checksum", checksum.GetChecksum());
            checksum.EndObject();

            return checksum;
        }

        public LogicBattleModifierData GetBattleModifierData()
        {
            return this.m_battleModifierData;
        }

        private void SetBattleModifierData(LogicBattleModifierData data)
        {
            this.m_battleModifierData = data;

            if (data != null && this.m_level.GetBattleLog() != null)
            {
                this.m_level.GetBattleLog().SetBattleModifier(data.GetGlobalID());
            }
        }

        public LogicCommandManager GetCommandManager()
        {
            return this.m_commandManager;
        }

        public LogicLevel GetLevel()
        {
            return this.m_level;
        }

        public LogicConfiguration GetConfiguration()
        {
            return this.m_configuration;
        }

        public LogicCalendar GetCalendar()
        {
            return this.m_calendar;
        }

        public LogicReplay GetReplay()
        {
            return this.m_replay;
        }

        public int GetCurrentTime()
        {
            return 16 * this.m_level.GetLogicTime().GetTick() / 1000 + this.m_currentTimestamp + this.m_debugFastForwardSecs;
        }

        public int GetStartTime()
        {
            return this.m_currentTimestamp;
        }

        public int GetDebugFastForwardSecs()
        {
            return this.m_debugFastForwardSecs;
        }

        public void SetDebugFastForwardSecs(int secs)
        {
            this.m_debugFastForwardSecs = secs;
        }

        public bool IsDebugFastForward()
        {
            return this.m_debugFastForward134;
        }

        public void SetDebugFastForward(bool enabled)
        {
            this.m_debugFastForward134 = enabled;
        }

        public int GetSecondsSinceLastMaintenance()
        {
            return this.m_secondsSinceLastMaintenance;
        }

        public int GetReengagementSeconds()
        {
            return this.m_reengagementSeconds;
        }

        public bool IsFriendlyAttack()
        {
            return this.m_friendlyAttack;
        }

        public int GetVisitType()
        {
            if (this.m_state == 4)
            {
                return this.m_visitType;
            }

            return -1;
        }

        public int GetVillageType()
        {
            if (this.m_state == 1)
            {
                return this.m_villageType;
            }

            return -1;
        }

        private void AddLootToCart()
        {
            LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
            LogicSafeResourceStorageComponent lootCart = this.m_level.GetGameObjectManagerAt(0).GetLootCart()?.GetSafeResourceStorageComponent();

            if (lootCart != null)
            {
                for (int i = 0; i < resourceTable.GetItemCount(); i++)
                {
                    LogicResourceData data = (LogicResourceData) resourceTable.GetItemAt(i);

                    if (data.IsNormalResource())
                    {
                        int loot = this.m_level.GetBattleLog().GetStolenResource(data) * LogicDataTables.GetGlobals().GetLootCartDefensePercentage() / 100;
                        int count = LogicMath.Min(LogicMath.Max(lootCart.GetCount(i), loot), lootCart.GetMax(i));

                        if (count > lootCart.GetCount(i))
                        {
                            lootCart.SetCount(i, count);
                        }
                    }
                }
            }
        }

        public void SetBattleOver(bool byPlayer = false)
        {
            if (this.m_battleOver)
            {
                return;
            }

            if (this.m_battleFinalized)
            {
                this.m_battleOver = !this.HasPendingBattleAction();
                return;
            }
            if (this.HasPendingBattleAction() && this.m_battleActionManager.GetActionType() != 200)
            {
                this.m_battlePauseDeferredForceEnd |= byPlayer;
                return;
            }
            byPlayer |= this.m_battlePauseDeferredForceEnd;
            this.m_battlePauseDeferredForceEnd = false;
            this.m_starBonusDeliveryData = null;
            LogicBattleLog battleLog = this.m_level.GetBattleLog();

            battleLog.SetBattleEnded(LogicMath.Max(this.GetBattleSeconds(), 0));

            if (this.m_level.GetVillageType() == 1)
            {
                if (!byPlayer && battleLog.GetDestructionPercentage() == 100 && this.m_level.IsStageUnlocked(1, this.m_level.GetStage() + 1))
                {
                    this.m_remainingStageAttackSeconds = this.GetRemainingAttackSeconds(false);
                    this.m_nextStageDelayMillis = LogicMath.Max(1, LogicDataTables.GetGlobals().GetDelayBetweenStages());
                    this.m_level.SetReadyForAttack(false);
                    this.m_level.GetGameObjectManager().StageCompleted();
                    this.m_level.GetGameListener().StageCompleted();
                    return;
                }

                if (this.m_level.GetStage() > 0)
                {
                    this.m_level.CombineStackedBattleLogs();
                    battleLog = this.m_level.GetBattleLog();
                }
            }

            this.m_level.GetMissionManager().Tick();

            LogicArrayList<LogicComponent> components = this.m_level.GetComponentManager().GetComponents(LogicComponentType.COMBAT);

            for (int i = 0; i < components.Size(); i++)
            {
                LogicCombatComponent combatComponent = (LogicCombatComponent) components[i];

                if (combatComponent.GetParent().IsHero())
                {
                    LogicTriggerHeroAbility.TryUseHeroAbility((LogicCharacter) combatComponent.GetParent(), this.m_level);
                }

                combatComponent.ClearBoosts();
            }

            if (this.m_state == 3)
            {
                this.m_state = 1;
                this.m_level.DefenseStateEnded();
            }
            else if (battleLog.GetBattleStarted())
            {
                LogicAvatar visitorAvatar = this.m_level.GetVisitorAvatar();
                LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();

                if (visitorAvatar.IsClientAvatar())
                {
                    if (homeOwnerAvatar.IsClientAvatar())
                    {
                        this.HandlePlayerBattleResult((LogicClientAvatar) visitorAvatar, (LogicClientAvatar) homeOwnerAvatar);
                    }
                    else if (homeOwnerAvatar.IsNpcAvatar())
                    {
                        this.HandleNpcBattleResult((LogicClientAvatar) visitorAvatar, ((LogicNpcAvatar) homeOwnerAvatar).GetNpcData());
                    }

                    if (this.m_level.GetVillageType() == 0 && this.m_level.GetCapitalDistrict() == null && LogicNpcAvatar.GetTrainerAvatar(homeOwnerAvatar) == null && !this.m_level.IsBorrowedArmyAttack())
                    {
                        ((LogicClientAvatar) visitorAvatar).SaveUsedArmyToLastUsed(battleLog);

                        if (this.m_state == 2 && !this.m_friendlyAttack && this.m_level.GetMissionManager().IsTutorialCompleted() &&
                            LogicDataTables.GetGlobals().EnableAutomaticTraining())
                        {
                            visitorAvatar.SetVariableFlag(2, true);
                        }
                    }
                }
            }

            this.SetFastForwardThreshold(battleLog);
            this.SetDefenderEmote(battleLog);
            this.m_battleFinalized = true;
            this.m_level.GetEmoteManager().BattleFinalized();
            this.m_battleOver = !this.HasPendingBattleAction();
        }

        private void SetFastForwardThreshold(LogicBattleLog battleLog)
        {
            if (this.m_calendar.GetFirstActiveCalendarEventOfType(LogicCalendarEventBattleFastForward.EVENT_TYPE) is not LogicCalendarEventBattleFastForward settings)
                return;

            switch (this.m_level.GetMatchType())
            {
                case 8:
                case 9:
                    battleLog.SetFastForwardThreshold(settings.GetBuilderBaseMinSeconds());
                    break;
                case 11:
                case 12:
                case 13:
                    battleLog.SetFastForwardThreshold(settings.GetCapitalMinSeconds());
                    break;
                default:
                    battleLog.SetFastForwardThreshold(settings.GetMinSeconds());
                    break;
            }
        }

        private void SetDefenderEmote(LogicBattleLog battleLog)
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            bool builderBase = this.m_level.GetVillageType() == 1;

            if (homeOwnerAvatar == null || !builderBase && (this.m_level.GetVillageType() != 0 || this.m_level.GetCapitalDistrict() != null))
                return;

            int result = 3 * battleLog.GetStage() + battleLog.GetStars();
            int slot = builderBase ? (result + 1) >> 1 : result;

            if (slot <= 3)
                battleLog.SetDefenderEmote(LogicEmoteManager.GetUsableEmote(homeOwnerAvatar, homeOwnerAvatar.GetEmoteActionSlot(slot)));
        }

        private int GetBattleSeconds()
        {
            if (this.m_battleTimer == null)
            {
                return 16 * this.m_level.GetLogicTime().GetTick() / 1000;
            }

            int npcLevelAttackTime = this.m_level.GetNpcLevelAttackTime();
            int attackLength = npcLevelAttackTime > 0 ? npcLevelAttackTime : LogicDataTables.GetGlobals().GetAttackLength(this.m_level.GetVillageType());

            return attackLength - this.GetRemainingAttackSeconds(true);
        }

        private void HandlePlayerBattleResult(LogicClientAvatar attacker, LogicClientAvatar defender)
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();
            LogicArrayList<LogicDataSlot> deployedUnits = this.GetAllDeployedUnits();
            LogicArrayList<LogicDataSlot> stolenResources = battleLog.GetAllStolenResources();

            int originalAttackerScore = attacker.GetScore();
            int originalDefenderScore = defender.GetScore();
            int matchType = this.m_level.GetMatchType();
            int stars = 3 * battleLog.GetStage() + battleLog.GetStars();

            attacker.ResetEventBonusUnits();

            if (this.m_level.IsHomePvpBattle())
            {
                if (LogicDataTables.GetLargeStarBonusData() != null)
                {
                    StarBonusDeliveryData deliveryData = new StarBonusDeliveryData();
                    this.m_starBonusDeliveryData = attacker.AddStarBonusStars(stars, this.m_calendar.GetStarBonusMultiplier(attacker), matchType, deliveryData) ? deliveryData : null;
                }

                LogicGamePlayUtil.CalculateCombatScore(attacker, defender, stars, false, matchType == 4, battleLog.GetDestructionPercentage(),
                                                       this.m_calendar.GetStarBonusMultiplier(attacker), false, matchType == 10);

                if (defender.GetTownHallLevel() >= LogicDataTables.GetGlobals().GetLootCartEnabledTownHall())
                {
                    this.AddLootToCart();
                }

                this.m_level.CheckShield(false);
                this.CheckTroopEventsProgress(attacker, deployedUnits, stars);

                bool multiplayer = matchType is 1 or 4;
                int reducedDifficultyAttacksLeft = attacker.GetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT);

                if (multiplayer && reducedDifficultyAttacksLeft >= 1)
                {
                    attacker.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT, reducedDifficultyAttacksLeft - 1);

                    if (reducedDifficultyAttacksLeft == 1)
                    {
                        attacker.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_SOURCE, 0);
                    }
                }

                int lootBattlesSinceReengaged = attacker.GetVariableById(LogicReengagementManager.LOOT_BATTLES_SINCE_REENGAGED);

                if (multiplayer && lootBattlesSinceReengaged >= 1)
                {
                    attacker.SetVariableById(LogicReengagementManager.LOOT_BATTLES_SINCE_REENGAGED, lootBattlesSinceReengaged - 1);
                }

                if (multiplayer && this.m_state != 5 && !LogicDataTables.GetGlobals().IsMagicShieldUnlocked() && battleLog.GetDestructionPercentage() >= 1 && !this.m_level.IsBattleShieldKnown())
                {
                    this.StartVillageGuardOfDefender(defender);
                }

                LogicProgressTrackEventUtil.HandleLootForBattleEnd(this.m_level, this.m_currentTimestamp);
            }

            if (matchType is 10 or 15)
            {
                battleLog.SetAttackerScore(attacker.GetScore() - originalAttackerScore);
                battleLog.SetDefenderScore(defender.GetScore() - originalDefenderScore);
                battleLog.SetOriginalAttackerScore(originalAttackerScore);
                battleLog.SetOriginalDefenderScore(originalDefenderScore);
            }

            if (this.m_state != 5)
            {
                this.TrackPlayerBattleResult(stars, deployedUnits, stolenResources);

                if (this.m_level.IsBorrowedArmyAttack() && stars >= 1)
                {
                    this.m_level.GetReengagementManager().FinishPart(LogicReengagementManager.PART_FIRST_ATTACK);
                }
            }
        }

        private void TrackPlayerBattleResult(int stars, LogicArrayList<LogicDataSlot> deployedUnits, LogicArrayList<LogicDataSlot> stolenResources)
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();
            LogicActionsTracker actionsTracker = this.m_level.GetActionsTracker();
            LogicClientAvatar attacker = (LogicClientAvatar) this.m_level.GetVisitorAvatar();

            switch (this.m_level.GetMatchType())
            {
                case 1:
                case 4:
                case 10:
                case 15:
                    actionsTracker.PvpHomeAttackResult(stars, battleLog.GetDestructionPercentage(), deployedUnits, stolenResources);
                    this.CollectClanProgress(attacker, stars, 5, stolenResources);
                    break;
                case 3:
                case 7:
                    actionsTracker.FriendlyHomeAttackResult(stars, battleLog.GetDestructionPercentage(), deployedUnits);
                    break;
                case 5:
                    if (stars >= 1)
                    {
                        attacker.SetVariableById(LogicGameMode.SEASON_PASS_TASK_WIN_BATTLE, attacker.GetVariableById(LogicGameMode.SEASON_PASS_TASK_WIN_BATTLE) + 1);
                    }

                    if (this.m_level.GetArrangedWar())
                        break;
                    actionsTracker.DeployAnythingInBattle(deployedUnits);
                    if (stars > this.m_level.GetPreviousBestWarStars())
                    {
                        actionsTracker.WarAttackWon(stars, deployedUnits);
                        if (this.m_level.GetWarType() == 2)
                            actionsTracker.LeagueWarStars(stars);
                    }
                    this.CollectClanProgress(attacker, stars, 6, stolenResources);
                    break;
                case 8:
                    if (this.m_level.IsBuilderPvpBattle())
                    {
                        actionsTracker.PvpBuilderAttackResult(stars, battleLog.GetDestructionPercentage() + 100 * battleLog.GetStage(), deployedUnits);
                    }
                    else
                    {
                        actionsTracker.FriendlyBuilderAttackResult(stars, battleLog.GetDestructionPercentage() + 100 * battleLog.GetStage(), deployedUnits);
                    }

                    break;
                case 13:
                    if (!this.m_friendlyAttack)
                    {
                        actionsTracker.CapitalRaidAttackResult(battleLog.GetStars() - battleLog.GetStartStars(),
                                                               battleLog.GetDestructionPercentage() - battleLog.GetStartDestructionPercentage(), deployedUnits,
                                                               stolenResources);
                        this.AddCapitalAttackBonus();
                        this.CollectClanProgress(attacker, stars, 7, stolenResources);
                    }

                    break;
            }
        }

        private void CollectClanProgress(LogicClientAvatar attacker, int stars, int starSourceType, LogicArrayList<LogicDataSlot> stolenResources)
        {
            LogicClanProgressEventUtil.ResourcesCollected(this.m_level, attacker, LogicDataTables.GetStarsData(), stars, starSourceType, null);
            this.CollectClanProgressFromLoot(attacker, stolenResources);
        }

        private void CollectClanProgressFromLoot(LogicClientAvatar attacker, LogicArrayList<LogicDataSlot> stolenResources)
        {
            for (int i = 0; i < stolenResources.Size(); i++)
            {
                LogicClanProgressEventUtil.ResourcesCollected(this.m_level, attacker, (LogicResourceData) stolenResources[i].GetData(), stolenResources[i].GetCount(), 2, null);
            }
        }

        private void AddCapitalAttackBonus()
        {
            int bonus = LogicGamePlayUtil.GetCapitalAttackBonus(this.m_level);

            if (bonus >= 1)
            {
                LogicResourceData capitalResourceData = LogicDataTables.GetCapitalResourceData();
                LogicClientAvatar attacker = (LogicClientAvatar) this.m_level.GetVisitorAvatar();

                this.m_level.GetBattleLog().SetCapitalAttackBonus(bonus);

                int freeSpace = attacker.GetUnusedResourceCap(capitalResourceData);

                if (freeSpace >= 1)
                {
                    attacker.AddCapitalResource(LogicMath.Min(freeSpace, bonus));
                }
            }
        }

        private void HandleNpcBattleResult(LogicClientAvatar attacker, LogicNpcData npcData)
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();
            int stars = 3 * battleLog.GetStage() + battleLog.GetStars();

            LogicNpcData slot = npcData is LogicCalendarEventNpcData challenge ? challenge.GetEventSlot() : npcData;
            int previousStars = attacker.GetNpcStars(npcData);

            if (stars > previousStars)
            {
                if (slot != null && slot.IsSinglePlayer())
                {
                    attacker.SetNpcStars(slot, stars);
                    attacker.GetChangeListener().CommodityCountChanged(0, slot, stars);
                }

                LogicClanProgressEventUtil.ResourcesCollected(this.m_level, attacker, LogicDataTables.GetStarsData(), stars - previousStars, 4, null);
            }

            LogicArrayList<LogicDataSlot> stolenResources = battleLog.GetAllStolenResources();
            this.m_level.GetActionsTracker().NpcStarsWon(stars, npcData, stolenResources);
            this.CollectClanProgressFromLoot(attacker, stolenResources);
        }

        public StarBonusDeliveryData GetStarBonusDeliveryData()
        {
            return this.m_starBonusDeliveryData;
        }

        private void StartVillageGuardOfDefender(LogicClientAvatar defender)
        {
            int defenseCount = defender.GetCurrentDefenseCountSinceShield() + 1;

            defender.SetCurrentDefenseCountSinceShield(defenseCount);
            defender.GetChangeListener().DefenseVillageGuardCounterChanged(defenseCount);

            int villageGuardMins = (defenseCount & 0xFFFFFF) % 3 == 0
                ? defender.GetLeagueTypeData().GetVillageGuardInMins()
                : LogicDataTables.GetGlobals().GetDefaultDefenseVillageGuard();

            this.m_level.GetHome().GetChangeListener().GuardActivated(60 * villageGuardMins);

            Debugger.HudPrint(string.Format("Battle end. No Shield, Village Guard for defender: {0}", villageGuardMins));
        }

        public LogicArrayList<LogicDataSlot> GetAllDeployedUnits()
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();
            LogicArrayList<LogicUnitSlot> allianceUnits = battleLog.GetCastedAllianceUnits();
            LogicArrayList<LogicUnitSlot> allianceSpells = battleLog.GetCastedAllianceSpells();
            LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < battleLog.GetCastedUnits().Size(); i++)
            {
                LogicDataSlot.AddCount(units, battleLog.GetCastedUnits()[i].GetData(), battleLog.GetCastedUnits()[i].GetCount());
            }

            for (int i = 0; i < allianceUnits.Size(); i++)
            {
                LogicDataSlot.AddCount(units, allianceUnits[i].GetData(), allianceUnits[i].GetCount());
            }

            for (int i = 0; i < battleLog.GetCastedSpells().Size(); i++)
            {
                LogicDataSlot.AddCount(units, battleLog.GetCastedSpells()[i].GetData(), battleLog.GetCastedSpells()[i].GetCount());
            }

            for (int i = 0; i < allianceSpells.Size(); i++)
            {
                LogicDataSlot.AddCount(units, allianceSpells[i].GetData(), allianceSpells[i].GetCount());
            }

            return units;
        }

        public void CheckTroopEventsProgress(LogicClientAvatar attacker, LogicArrayList<LogicDataSlot> deployedUnits, int stars)
        {
            LogicArrayList<LogicDataSlot> units = new LogicArrayList<LogicDataSlot>();

            for (int i = 0; i < deployedUnits.Size(); i++)
            {
                units.Add(deployedUnits[i].Clone());
            }

            this.m_level.GetBattleLog().AddDeployedSquadMembers(units);

            for (int i = 0; i < units.Size() && stars >= 1; i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) units[i].GetData();
                LogicCalendarUseTroop calendarUseTroopEvent = this.m_calendar.GetUseTroopEvents(data);

                if (calendarUseTroopEvent != null)
                {
                    int count = attacker.GetUnitCounterForEvent(data);

                    if (units[i].GetCount() >= count >> 16 && (ushort) count < calendarUseTroopEvent.GetParameter(0))
                    {
                        attacker.SetCommodityCount(6, data, count + 1);
                        attacker.GetChangeListener().CommodityCountChanged(6, data, count + 1);
                    }
                }
            }
        }

        public int GetState()
        {
            return this.m_state;
        }

        public void SetLegendShieldRemainingSeconds(int seconds)
        {
            int tick = this.m_level.GetLogicTime().GetTick();
            this.m_legendShieldTime = tick + LogicTime.GetSecondsInTicks(seconds);
            this.RefreshStartGuardTime();
        }

        private void RefreshStartGuardTime()
        {
            this.m_startGuardTime = LogicDataTables.GetGlobals().IsMagicShieldUnlocked() ? 0 : LogicMath.Max(this.m_shieldTime, this.m_level.GetLogicTime().GetTick());
        }

        public int GetLegendShieldRemainingSeconds()
        {
            return LogicMath.Max(0, LogicTime.GetTicksInSeconds(this.m_legendShieldTime - this.m_level.GetLogicTime().GetTick()));
        }


        public int GetShieldRemainingSeconds()
        {
            return LogicMath.Max(LogicTime.GetTicksInSeconds(this.m_shieldTime - this.m_level.GetLogicTime().GetTick()), 0);
        }

        public void SetShieldRemainingSeconds(int secs)
        {
            this.m_shieldTime = LogicTime.GetSecondsInTicks(secs) + this.m_level.GetLogicTime().GetTick();
            this.RefreshStartGuardTime();
        }

        public int GetVillageGuardRemainingSeconds()
        {
            if (LogicDataTables.GetGlobals().IsMagicShieldUnlocked())
            {
                return 0;
            }

            int startTime = LogicMath.Min(this.m_startGuardTime - this.m_level.GetLogicTime().GetTick(), 0);
            return LogicMath.Max(LogicTime.GetTicksInSeconds(this.m_guardTime + startTime), 0);
        }

        public void SetVillageGuardRemainingSeconds(int secs)
        {
            this.m_guardTime = LogicDataTables.GetGlobals().IsMagicShieldUnlocked() ? 0 : LogicTime.GetSecondsInTicks(secs);
            this.RefreshStartGuardTime();
        }

        public int GetPersonalBreakRemainingSeconds()
        {
            return LogicMath.Max(LogicTime.GetTicksInSeconds(this.m_personalBreakTime - this.m_level.GetLogicTime().GetTick()), 0);
        }

        public void SetPersonalBreakRemainingSeconds(int secs)
        {
            this.m_personalBreakTime = LogicTime.GetSecondsInTicks(secs) + this.m_level.GetLogicTime().GetTick();
        }

        public void SaveToJSON(LogicJSONObject jsonObject)
        {
            this.m_level.SaveToJSON(jsonObject);
        }

        public void SubTick()
        {
            if (this.m_state == 1)
            {
                this.m_calendar.Update(this.GetCurrentTime(), this.m_level.GetHomeOwnerAvatar(), this.m_level);
            }

            this.m_commandManager.SubTick();
            if (this.m_state != 2 || !this.m_battleFinalized || this.m_battleOver)
                this.m_level.SubTick();

            if (this.m_replay != null)
            {
                this.m_replay.SubTick();
            }

            if (this.m_nextStageDelayMillis > 0)
            {
                this.m_nextStageDelayMillis = LogicMath.Max(0, this.m_nextStageDelayMillis - 16);
                if (this.m_nextStageDelayMillis == 0 && this.m_state == 2)
                {
                    if (this.m_level.GetMatchType() == 9)
                    {
                        LogicJSONObject next = this.m_level.GetBuilderBaseChallengeNextStage();
                        if (next != null)
                        {
                            LogicBuilderBaseBattleNextStageCommand command = new LogicBuilderBaseBattleNextStageCommand();
                            LogicJSONObject json = new LogicJSONObject();
                            json.Put("t", new LogicJSONNumber(-1));
                            json.Put("s", new LogicJSONNumber(this.m_level.GetStage() + 1));
                            json.Put("data", new LogicJSONString(LogicJSONParser.CreateJSONString(next)));
                            command.LoadFromJSON(json);
                            if (command.Execute(this.m_level) == 0)
                            {
                                command.SetExecuteSubTick(this.m_level.GetLogicTime().GetTick());
                                this.m_replay?.RecordCommand(command);
                            }
                            command.Destruct();
                        }
                    }
                    else
                        this.m_level.GetGameListener().ReadyForNextStageAttack();
                }
            }
        }

        public bool UpdateOneSubTick()
        {
            LogicTime time = this.m_level.GetLogicTime();

            if (this.m_state != 2 || !this.m_battleOver)
            {
                this.SubTick();

                if (time.IsFullTick() && (this.m_state != 2 || !this.m_battleFinalized || this.m_battleOver))
                {
                    this.m_level.Tick();
                }
            }

            if (this.m_level.IsInCombatState() && this.m_nextStageDelayMillis == -1)
            {
                if (this.m_battleTimer != null && this.m_battleTimer.GetRemainingSeconds(time) == 0 || this.m_level.GetBattleEndPending())
                {
                    this.SetBattleOver(this.m_level.GetBattleEndPending() && this.m_level.IsBattleEndedByPlayer());
                }
            }

            this.m_level.IncreaseSubTick();

            return this.m_battleOver;
        }

        public void StartDefendState(LogicAvatar avatar)
        {
            if (this.m_state == 1 || this.m_state == 3)
            {
                this.m_state = 3;
                this.m_battleOver = false;
                this.m_battleFinalized = false;
                this.m_battlePauseDeferredForceEnd = false;
                this.m_level.DefenseStateStarted(avatar);
            }
            else
            {
                Debugger.Error("startDefendState called from invalid state");
            }
        }

        public void EndAttackPreparation()
        {
            int npcLevelAttackTime = this.m_level.GetNpcLevelAttackTime();

            if (npcLevelAttackTime >= 1)
            {
                if (this.m_battleTimer == null)
                {
                    this.m_battleTimer = new LogicTimer();
                    this.m_battleTimer.StartTimer(npcLevelAttackTime, this.m_level.GetLogicTime(), false, -1);
                }
            }
            else if (this.m_battleTimer != null)
            {
                LogicGlobals globals = LogicDataTables.GetGlobals();

                int attackLength = globals.GetAttackLength(this.m_level.GetVillageType());
                int remainingPrepSecs = this.m_battleTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) - attackLength;

                this.m_level.GetBattleLog().SetPrepTime(globals.GetAttackPreparationLengthForVillage(this.m_level.GetVillageType()) - remainingPrepSecs);

                if (remainingPrepSecs >= 1)
                {
                    this.m_battleTimer.StartTimer(attackLength, this.m_level.GetLogicTime(), false, -1);
                }

                this.m_level.GetPlayerAvatar()?.GetChangeListener()?.BattleFeedback(5, 0);
            }
        }

        public bool IsInAttackPreparationMode()
        {
            if ((this.m_state == 2 || this.m_state == 5) && (this.m_level.GetHomeOwnerAvatar().IsClientAvatar() || this.m_level.IsBorrowedArmyAttack()))
            {
                return this.GetRemainingAttackSeconds(false) > LogicDataTables.GetGlobals().GetAttackLength(this.m_level.GetVillageType());
            }

            int npcLevelAttackTime = this.m_level.GetNpcLevelAttackTime();

            return npcLevelAttackTime >= 1 && this.GetRemainingAttackSeconds(false) == npcLevelAttackTime;
        }

        public bool IsBattleOver()
        {
            return this.m_battleOver;
        }

        public bool IsBattleFinalized()
        {
            return this.m_battleFinalized;
        }

        public int GetRemainingAttackSeconds(bool noMinimum)
        {
            if (this.m_state != 2 && this.m_state != 5 || this.m_battleOver)
            {
                return 0;
            }

            if (this.m_level.IsInvulnerable())
            {
                return 1;
            }

            if (this.m_nextStageDelayMillis >= 0)
                return this.m_remainingStageAttackSeconds;

            int remainingSecs = this.m_battleTimer != null
                ? this.m_battleTimer.GetRemainingSeconds(this.m_level.GetLogicTime())
                : this.m_level.GetNpcLevelAttackTime();

            return LogicMath.Max(remainingSecs, noMinimum ? 0 : 1);
        }

        public int GetAttackTimerSecondsRemaining()
        {
            return this.m_battleTimer != null ? this.m_battleTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) : 0;
        }

        public void LoadClanWarsAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
                                            int previousAttackStars, int warType, int currentTimestamp, LogicBattleModifierData battleModifierData = null)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadAttackState called from invalid state");
            }
            else
            {
                this.m_state = 2;
                this.m_currentTimestamp = currentTimestamp;
                this.LoadGlobalsAndEvents(home);
                this.StartPreparation(0);

                if (homeOwnerAvatar.IsClientAvatar())
                {
                    this.m_level.SetMatchType(5, null);
                    this.m_level.SetWarType(warType);
                    this.SetBattleModifierData(battleModifierData);
                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    homeOwnerAvatar.SetSnapShotHeroes();
                    this.m_level.SetPreviousBestWarStars(previousAttackStars);
                    this.m_level.FastForwardTime(secondsSinceLastSave);
                    this.m_level.StripAndStoreHiddenObjects();
                    this.m_level.LoadingFinished();
                    this.m_replay = new LogicReplay(this.m_level, this.m_battleModifierData);
                }
                else
                {
                    Debugger.Error("loadSnapSHotAttack called and home owner is not client avatar");
                }
            }
        }

        private void LoadGlobalsAndEvents(LogicClientHome home)
        {
            this.m_configuration.Load(LogicJSONParser.ParseObject(home.GetGlobalsJSON().Get()));
            this.m_calendar.Load(home.GetEventsJSON().Get(), this.m_currentTimestamp);
        }

        private void ApplyCapitalContext(CapitalLoadingContext capitalContext)
        {
            if (capitalContext != null)
            {
                this.m_level.ApplyContext(capitalContext);
            }
        }

        private void StartPreparation(int villageType)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_battleTimer = new LogicTimer();
            this.m_battleTimer.StartTimer(globals.GetAttackLength(villageType) + globals.GetAttackPreparationLengthForVillage(villageType),
                                          this.m_level.GetLogicTime(), false, -1);
        }

        public void LoadReplay(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, LogicArrayList<LogicCommand> commands, int endSubTick,
                               int currentTimestamp, int matchType, bool shadow, bool skipPreSimulation, LogicBattleModifierData battleModifierData = null,
                               CapitalLoadingContext capitalContext = null)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadReplay called from invalid state");
            }
            else
            {
                this.m_liveReplayMode = false;
                this.m_liveReplayComplete = false;
                this.m_state = 5;
                this.m_currentTimestamp = currentTimestamp;

                if (home.GetGlobalsJSON().Get() != null)
                {
                    this.m_configuration.Load((LogicJSONObject) LogicJSONParser.Parse(home.GetGlobalsJSON().Get()));
                }

                if (home.GetEventsJSON().Get() != null)
                {
                    this.m_calendar.Load(home.GetEventsJSON().Get(), currentTimestamp);
                }

                this.StartPreparation(0);
                this.m_level.SetMatchType(matchType, null);
                this.m_level.SetShadow(shadow);
                this.SetBattleModifierData(battleModifierData);
                this.ApplyCapitalContext(capitalContext);
                this.m_level.SetHome(home, true, homeOwnerAvatar, visitorAvatar);
                this.m_level.LoadingFinished();
                this.m_lastAvailableReplaySubTick = endSubTick;

                for (int i = 0; i < commands.Size(); i++)
                {
                    this.m_commandManager.AddCommand(commands[i]);
                }

                this.m_skipPreSimulation = skipPreSimulation;

                if (!skipPreSimulation)
                {
                    this.PreSimulateUntilFirstCommand();
                }
            }
        }

        private void PreSimulateUntilFirstCommand()
        {
            LogicArrayList<LogicCommand> commands = this.m_commandManager.GetCommandList();
            int startSubTick = -1;

            for (int i = 0; i < commands.Size(); i++)
            {
                if (commands[i].GetCommandType() != LogicCommandType.MISSION_PROGRESS)
                {
                    startSubTick = startSubTick == -1 ? commands[i].GetExecuteSubTick() : LogicMath.Min(startSubTick, commands[i].GetExecuteSubTick());
                }
            }

            if (startSubTick == -1)
            {
                startSubTick = this.m_lastAvailableReplaySubTick;
            }

            while (startSubTick > this.m_level.GetLogicTime().GetTick() + REPLAY_LEAD_IN_SUB_TICKS)
            {
                this.UpdateOneSubTick();
            }
        }

        public void LoadLiveReplay(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int currentTimestamp, bool village2, int matchType,
                                   LogicBattleModifierData battleModifierData = null, CapitalLoadingContext capitalContext = null)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadLiveReplay called from invalid state");
            }
            else
            {
                this.m_state = 5;
                this.m_currentTimestamp = currentTimestamp;
                this.LoadGlobalsAndEvents(home);
                this.StartPreparation(village2 ? 1 : 0);
                this.m_level.SetMatchType(matchType, null);
                this.SetBattleModifierData(battleModifierData);
                this.ApplyCapitalContext(capitalContext);
                this.m_level.SetHome(home, true, homeOwnerAvatar, visitorAvatar);
                this.m_level.LoadingFinished();
                this.m_lastAvailableReplaySubTick = 0;
                this.m_liveReplayMode = true;
                this.m_liveReplayComplete = false;
            }
        }

        public void AppendLiveReplayCommands(LogicArrayList<LogicCommand> commands, int subTick, bool preSimulate, bool ignoreBattleEnd)
        {
            if (this.m_liveReplayMode)
            {
                this.m_lastAvailableReplaySubTick = LogicMath.Max(this.m_lastAvailableReplaySubTick, subTick);

                for (int i = 0; commands != null && i < commands.Size(); i++)
                {
                    this.m_commandManager.AddCommand(commands[i]);

                    if (!ignoreBattleEnd && commands[i].GetCommandType() == LogicCommandType.END_COMBAT)
                    {
                        this.SetBattleOver(true);
                        this.m_liveReplayComplete = true;
                    }
                }

                if (preSimulate)
                {
                    this.PreSimulateUntilFirstCommand();
                }
            }
        }

        public void PreSimulateForLiveReplay(int subTicks)
        {
            for (int i = 0; i < subTicks; i++)
            {
                this.UpdateOneSubTick();
            }
        }

        public int GetSubticksBehindLiveReplayFeed()
        {
            return this.m_liveReplayMode ? this.m_lastAvailableReplaySubTick - this.m_level.GetLogicTime().GetTick() : 0;
        }

        public bool IsLiveReplayFullyPlayed()
        {
            return this.m_liveReplayMode && this.m_liveReplayComplete && this.m_lastAvailableReplaySubTick <= this.m_level.GetLogicTime().GetTick();
        }

        public int GetRemainingReplaySeconds()
        {
            if (this.m_state != 5)
            {
                return 0;
            }

            if (this.m_liveReplayMode)
            {
                return this.GetRemainingAttackSeconds(false);
            }

            return LogicMath.Max((16 * (this.m_lastAvailableReplaySubTick - this.m_level.GetLogicTime().GetTick()) + 999) / 1000, 0);
        }

        public bool IsScouting()
        {
            return this.m_state == 4 && (this.m_visitType > 9 || this.m_visitType >= 1 && this.m_visitType <= 5);
        }

        public bool IsWarScout()
        {
            return this.m_state == 4 && (this.m_visitType == 1 || this.m_visitType == 4 || this.m_visitType == 5);
        }

        public bool GetHideObstacles()
        {
            if (this.IsWarScout() || this.m_state == 4 && this.m_visitType == 3)
            {
                return true;
            }

            return this.m_level.GetMatchType() == 5 || this.m_level.GetMatchType() == 7 || this.m_state == 1 && this.m_villageType == 1;
        }

        public int GetCurrentDayIndex()
        {
            return this.GetCurrentTime() / 86400;
        }

        public LogicAvatar GetClonedHomeOwner()
        {
            LogicAvatar homeOwnerAvatar = this.m_level.GetHomeOwnerAvatar();
            ByteStream stream = new ByteStream(0);

            if (homeOwnerAvatar.IsClientAvatar())
            {
                LogicClientAvatar clientAvatar = new LogicClientAvatar();

                ((LogicClientAvatar) homeOwnerAvatar).Encode(stream);
                stream.ResetOffset();
                clientAvatar.Decode(stream);

                return clientAvatar;
            }

            LogicNpcAvatar npcAvatar = new LogicNpcAvatar();

            ((LogicNpcAvatar) homeOwnerAvatar).Encode(stream);
            stream.ResetOffset();
            npcAvatar.Decode(stream);

            return npcAvatar;
        }

        public bool IsVillageGuardActive()
        {
            return this.GetShieldRemainingSeconds() == 0 && this.GetVillageGuardRemainingSeconds() > 0;
        }

        public int GetTimeUntilVillageGuardEndSeconds()
        {
            return LogicDataTables.GetGlobals().IsMagicShieldUnlocked() ? 0 : this.GetShieldRemainingSeconds() + this.GetVillageGuardRemainingSeconds();
        }

        public void SetLegendMatchmakingTimestamps(int secondsUntilEnd, int duration)
        {
            this.m_legendMatchmakingEndTimestamp = this.GetCurrentTime() + secondsUntilEnd;
            this.m_legendMatchmakingDuration = duration;
        }

        public int GetLegendMatchmakingEndTimestamp() => this.m_legendMatchmakingEndTimestamp;
        public int GetLegendMatchmakingStartTimestamp() => this.m_legendMatchmakingEndTimestamp - this.m_legendMatchmakingDuration;

        public int GetLegendLayoutCooldownTicks(int cooldownTicks)
        {
            if (cooldownTicks < 1)
            {
                return 0;
            }

            LogicGameObjectManager gameObjectManager = this.m_level.GetGameObjectManagerAt(0);
            LogicDataTable buildingTable = LogicDataTables.GetTable(LogicDataType.BUILDING);

            for (int i = 0; i < buildingTable.GetItemCount(); i++)
            {
                LogicData data = buildingTable.GetItemAt(i);

                if (LogicGamePlayUtil.TriggersCooldown(data))
                {
                    int count = gameObjectManager.GetGameObjectCountByData(data);

                    if (count >= 1 && gameObjectManager.GetBuildingTypeCountByLayout(data, 12) != count)
                    {
                        return 0;
                    }
                }
            }

            return cooldownTicks;
        }

        public void LoadHomeState(LogicClientHome home, LogicAvatar homeOwnerAvatar, int secondsSinceLastSave, int villageType, int currentTimestamp,
                                  int secondsSinceLastMaintenance, int reengagementSeconds, CapitalLoadingContext capitalContext = null)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadHomeState called from invalid state");
                return;
            }
            if (villageType == 2)
            {
                this.m_level.SetCurrentVillageType(1);
            }

            if (home != null)
            {
                bool villageChanged = false;

                this.m_state = 1;
                this.m_villageType = villageType;

                if (LogicDataTables.GetGlobals().StartInLastUsedVillage())
                {
                    int lastUsedVillage = homeOwnerAvatar.GetVillageToGoTo() & 0xF;
                    int lastUsedStage = homeOwnerAvatar.GetVillageToGoTo() >> 4;
                    int startVillage = this.m_level.GetMissionManager().GetIsTravelMissionComplete(homeOwnerAvatar) ? lastUsedVillage : 0;

                    if (startVillage > 1)
                    {
                        Debugger.Warning("VillageToGoTo too big");
                    }

                    startVillage = startVillage != 0 && reengagementSeconds <= LogicDataTables.GetGlobals().GetAutoReturnMainVillageSeconds() ? 1 : 0;

                    this.m_level.SetCurrentStage(startVillage != 0 ? lastUsedStage : 0);
                    this.m_level.SetBuilderBaseStage(lastUsedStage);
                    this.m_level.SetCurrentVillageType(startVillage);

                    villageChanged = startVillage != lastUsedVillage;
                }

                this.m_secondsSinceLastMaintenance = secondsSinceLastMaintenance;
                this.m_reengagementSeconds = reengagementSeconds;
                this.m_currentTimestamp = currentTimestamp;
                this.LoadGlobalsAndEvents(home);
                this.ApplyCapitalContext(capitalContext);
                this.m_level.SetHome(home, false, homeOwnerAvatar, null);
                this.m_level.FastForwardTime(secondsSinceLastSave);
                this.m_level.GetLastSeenManager().RemoveUnknownEventShops(this.m_calendar);

                if (LogicDataTables.GetGlobals().UseVillageObjects())
                {
                    this.m_level.AddVillageObjects();
                }

                homeOwnerAvatar.DeliverWarLoot(this.m_level);
                homeOwnerAvatar.ChangeHeroModesToPrevious();
                homeOwnerAvatar.InvalidatePreviousHeroModes();

                this.m_level.LoadingFinished();

                if (villageChanged)
                {
                    this.m_level.SaveCurrentVillageType();
                }

                this.m_shieldTime = LogicTime.GetSecondsInTicks(home.GetShieldDurationSeconds());
                this.m_guardTime = LogicTime.GetSecondsInTicks(home.GetGuardDurationSeconds());
                this.m_personalBreakTime = LogicTime.GetSecondsInTicks(home.GetPersonalBreakSeconds());
                this.m_legendShieldTime = LogicTime.GetSecondsInTicks(home.GetLegendShieldDurationSeconds());

                this.RefreshStartGuardTime();

                if (homeOwnerAvatar.IsClientAvatar())
                {
                    LogicCalendar.InitPrizeShopItemDeliverables(this.m_level, (LogicClientAvatar) homeOwnerAvatar);
                }
            }
        }

        public void LoadNpcAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int currentTimestamp)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadAttackState called from invalid state");
            }
            else
            {
                this.m_state = 2;
                this.m_currentTimestamp = currentTimestamp;
                this.LoadGlobalsAndEvents(home);

                if (homeOwnerAvatar.IsNpcAvatar())
                {
                    LogicNpcData npcData = ((LogicNpcAvatar) homeOwnerAvatar).GetNpcData();
                    LogicResourceData goldData = LogicDataTables.GetGoldData();
                    LogicResourceData elixirData = LogicDataTables.GetElixirData();
                    LogicResourceData darkElixirData = LogicDataTables.GetDarkElixirData();

                    homeOwnerAvatar.SetResourceCount(goldData, LogicMath.Max(homeOwnerAvatar.GetResourceCount(goldData) - visitorAvatar.GetLootedNpcGold(npcData), 0));
                    homeOwnerAvatar.SetResourceCount(elixirData, LogicMath.Max(homeOwnerAvatar.GetResourceCount(elixirData) - visitorAvatar.GetLootedNpcElixir(npcData), 0));
                    homeOwnerAvatar.SetResourceCount(darkElixirData,
                                                     LogicMath.Max(homeOwnerAvatar.GetResourceCount(darkElixirData) - visitorAvatar.GetLootedNpcDarkElixir(npcData), 0));

                    this.m_level.SetNpcData(npcData);
                    this.m_level.SetMatchType(npcData != null ? npcData.GetMatchType() : 2, null);
                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    this.m_level.FastForwardTime(secondsSinceLastSave);
                    this.m_level.LoadingFinished();

                    if (this.m_level.RecordNpcReplay())
                    {
                        this.m_replay = new LogicReplay(this.m_level, null);
                    }
                }
                else
                {
                    Debugger.Error("loadNpcAttackState called and home owner is not npc avatar");
                }
            }
        }

        public void LoadNpcDuelState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int currentTimestamp)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadNpcDuelState called from invalid state");
            }
            else
            {
                this.m_state = 2;
                this.m_currentTimestamp = currentTimestamp;
                this.LoadGlobalsAndEvents(home);

                this.m_level.SetMatchType(9, null);
                this.m_level.SetCurrentVillageType(1);

                if (homeOwnerAvatar.IsNpcAvatar())
                {
                    this.m_level.SetNpcData(((LogicNpcAvatar) homeOwnerAvatar).GetNpcData());
                }

                this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                this.m_level.FastForwardTime(secondsSinceLastSave);
                this.m_level.LoadingFinished();
                if (this.m_level.RecordNpcReplay())
                    this.m_replay = new LogicReplay(this.m_level, null);
            }
        }

        public void LoadVisitState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int visitType, int currentTimestamp,
                                   LogicBattleModifierData battleModifierData = null, CapitalLoadingContext capitalContext = null)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadVisitState called from invalid state");
            }
            else
            {
                this.m_state = 4;
                this.m_currentTimestamp = currentTimestamp;
                this.LoadGlobalsAndEvents(home);
                this.m_visitType = visitType;

                if (visitType != 0)
                {
                    homeOwnerAvatar.SetSnapShotHeroes();

                    if (visitType == 4 || visitType == 5)
                    {
                        this.m_level.SetWarType(1);
                    }
                    else if (visitType == 6)
                    {
                        this.m_level.SetCurrentVillageType(1);
                    }
                }

                this.m_level.SetNpcVillage(homeOwnerAvatar.IsNpcAvatar());
                this.ApplyCapitalContext(capitalContext);
                this.SetBattleModifierData(battleModifierData);
                this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                this.m_level.FastForwardTime(secondsSinceLastSave);

                homeOwnerAvatar.DeliverWarLoot(this.m_level);

                this.m_level.LoadingFinished();
            }
        }

        public void LoadMatchedAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
                                           int secondsSinceLastMaintenance, int currentTimestamp, bool legendLeague, bool shadow, CapitalLoadingContext capitalContext = null)
        {
            this.LoadMatchedAttackState(home, homeOwnerAvatar, visitorAvatar, secondsSinceLastSave, secondsSinceLastMaintenance,
                currentTimestamp, legendLeague ? 1 : 0, capitalContext, shadow, null);
        }

        public void LoadMatchedAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
            int secondsSinceLastMaintenance, int currentTimestamp, int league, CapitalLoadingContext capitalContext, bool shadow,
            LogicBattleModifierData battleModifierData)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadAttackState called from invalid state");
            }
            else
            {
                this.m_state = 2;
                this.m_currentTimestamp = currentTimestamp;
                this.m_secondsSinceLastMaintenance = secondsSinceLastMaintenance;
                this.LoadGlobalsAndEvents(home);
                this.StartPreparation(0);

                if (homeOwnerAvatar.IsClientAvatar())
                {
                    if (capitalContext != null)
                    {
                        this.m_level.ApplyContext(capitalContext);
                        this.m_level.SetMatchType(13, null);
                        this.m_level.StripAndStoreHiddenObjects();
                    }
                    else
                    {
                        this.m_level.SetMatchType(league == 1 ? 10 : league == 2 ? 15 : 1, null);
                    }

                    this.m_level.SetShadow(shadow);
                    this.SetBattleModifierData(battleModifierData);
                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    this.m_level.FastForwardTime(secondsSinceLastSave);

                    if (league is 1 or 2)
                    {
                        this.m_level.StripAndStoreHiddenObjects();
                        if (league == 1)
                            this.m_level.GetBattleLog().SetLegendaryMatch(true);
                        else
                            this.m_level.GetBattleLog().SetValue495(true);
                        homeOwnerAvatar.SetSnapShotHeroes();
                    }
                    else
                    {
                        homeOwnerAvatar.DeliverWarLoot(this.m_level);
                    }

                    this.m_level.LoadingFinished();
                    this.m_replay = new LogicReplay(this.m_level, this.m_battleModifierData);
                }
                else
                {
                    Debugger.Error("loadDirectAttackState called and home owner is not client avatar");
                }
            }
        }

        public void LoadRevengeAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
                                           LogicLong revengeId, int secondsSinceLastMaintenance, int currentTimestamp)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadAttackState called from invalid state");
            }
            else
            {
                this.m_state = 2;
                this.m_currentTimestamp = currentTimestamp;
                this.m_secondsSinceLastMaintenance = secondsSinceLastMaintenance;
                this.LoadGlobalsAndEvents(home);
                this.StartPreparation(0);

                if (homeOwnerAvatar.IsClientAvatar())
                {
                    this.m_level.SetMatchType(4, revengeId);
                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    this.m_level.FastForwardTime(secondsSinceLastSave);

                    homeOwnerAvatar.DeliverWarLoot(this.m_level);

                    this.m_level.LoadingFinished();
                    this.m_replay = new LogicReplay(this.m_level, this.m_battleModifierData);
                }
                else
                {
                    Debugger.Error("loadRevengeAttackState called and home owner is not client avatar");
                }
            }
        }

        public void LoadNextStageAttack(LogicJSONObject home)
        {
            this.m_battleTimer?.Destruct();
            this.m_battleTimer = null;
            if (this.m_level.GetNpcData() == null)
                this.StartPreparation(1);

            this.m_level.SetNextStageAttack(home);
            this.m_nextStageDelayMillis = -1;
            this.m_remainingStageAttackSeconds = 0;
            if (this.m_state == 5 && !this.m_liveReplayMode && !this.m_skipPreSimulation)
                this.PreSimulateUntilFirstCommand();
        }

        public void LoadDirectAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave, int attackType,
                                          int currentTimestamp, LogicBattleModifierData battleModifierData = null, CapitalLoadingContext capitalContext = null)
        {
            if (this.m_state != 0)
            {
                Debugger.Error("loadAttackState called from invalid state");
            }
            else
            {
                bool builderBase = attackType == 3 || attackType == 4;

                this.m_state = 2;
                this.m_currentTimestamp = currentTimestamp;
                this.LoadGlobalsAndEvents(home);

                // Only types 0, 1, 3 and 4 write this flag.
                if (builderBase)
                {
                    this.m_friendlyAttack = attackType == 4;
                }

                if (attackType == 2)
                {
                    this.m_level.SetBorrowedArmyAttack(true);
                }
                else
                {
                    this.StartPreparation(builderBase ? 1 : 0);

                    if ((uint) attackType <= 1)
                    {
                        this.m_friendlyAttack = true;
                    }
                }

                if (homeOwnerAvatar.IsClientAvatar())
                {
                    this.m_level.SetMatchType(builderBase ? 8 : attackType == 1 ? 7 : 3, null);

                    if (builderBase)
                    {
                        this.m_level.SetCurrentVillageType(1);
                    }

                    if (capitalContext != null)
                    {
                        this.m_level.ApplyContext(capitalContext);
                        this.m_level.SetMatchType(11, null);
                    }

                    this.SetBattleModifierData(battleModifierData);
                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    homeOwnerAvatar.SetSnapShotHeroes();
                    this.m_level.FastForwardTime(secondsSinceLastSave);
                    this.m_level.LoadingFinished();
                    this.m_replay = new LogicReplay(this.m_level, this.m_battleModifierData);
                }
                else
                {
                    Debugger.Error("loadDirectAttackState called and home owner is not client avatar");
                }
            }
        }
    }
}