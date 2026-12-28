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

        private bool m_battleOver;
        private bool m_liveReplayMode;
        private bool m_value14; // the live replay has all commands of the attack
        private bool m_value116;

        private int m_state;
        private int m_visitType;
        private int m_currentTimestamp;
        private int m_debugFastForwardSecs;
        private int m_shieldTime;
        private int m_guardTime;
        private int m_personalBreakTime;
        private int m_startGuardTime;
        private int m_secondsSinceLastMaintenance;
        private int m_reengagementSeconds;
        private int m_value80; // sub tick up to which the commands of a replay are known
        private int m_value84 = -1; // milliseconds until the next stage of the battle, -1 when no stage change is going on
        private int m_value88; // remaining attack seconds while waiting for the next stage
        private int m_villageType;
        private int m_legendMatchmakingStartTimestamp;
        private int m_legendMatchmakingEndTimestamp;

        private readonly LogicLevel m_level;
        private readonly LogicCommandManager m_commandManager;
        private readonly LogicCalendar m_calendar;
        private readonly LogicConfiguration m_configuration;

        private LogicTimer m_battleTimer;
        private LogicReplay m_replay;
        private LogicBattleModifierData m_battleModifierData;

        public LogicGameMode()
        {
            this.m_level = new LogicLevel(this);
            this.m_commandManager = new LogicCommandManager(this.m_level);
            this.m_calendar = new LogicCalendar();
            this.m_calendar.SetLevel(this.m_level);
            this.m_configuration = new LogicConfiguration();
            this.m_currentTimestamp = -1;
        }

        public int GetValue84()
        {
            return this.m_value84;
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

            if (this.m_calendar != null)
            {
                checksum.StartObject("calendar");
                this.m_calendar.GetChecksum(checksum);
                checksum.EndObject();
            }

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

        public int GetSecondsSinceLastMaintenance()
        {
            return this.m_secondsSinceLastMaintenance;
        }

        public int GetReengagementSeconds()
        {
            return this.m_reengagementSeconds;
        }

        /// <returns>true in a friendly challenge and in a friendly versus battle</returns>
        public bool GetValue116()
        {
            return this.m_value116;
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

        /// <summary>The defender gets a part of what the attacker took, as long as it fits into the loot cart.</summary>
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

        /// <summary>
        ///     Heroes use the ability that they still have. v17.360.13 LogicGameMode::setBattleOver (0x100DFEB6C).
        /// </summary>
        public void SetBattleOver(bool byPlayer = false)
        {
            if (this.m_battleOver)
            {
                return;
            }

            LogicBattleLog battleLog = this.m_level.GetBattleLog();

            battleLog.SetBattleEnded(LogicMath.Max(this.GetBattleSeconds(), 0));

            if (this.m_level.GetVillageType() == 1)
            {
                if (!byPlayer && battleLog.GetDestructionPercentage() == 100 && this.m_level.IsStageUnlocked(1, this.m_level.GetStage() + 1))
                {
                    this.m_value88 = this.GetRemainingAttackSeconds(false);
                    this.m_value84 = LogicMath.Max(1, LogicDataTables.GetGlobals().GetDelayBetweenStages());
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

                    if (this.m_level.GetVillageType() == 0 && this.m_level.GetValue1296() == null && LogicNpcAvatar.GetTrainerAvatar(homeOwnerAvatar) == null && !this.m_level.GetValue1216())
                    {
                        ((LogicClientAvatar) visitorAvatar).SaveUsedArmyToLastUsed(battleLog.GetCastedUnits(), battleLog.GetCastedSpells());

                        if (this.m_state == 2 && !this.m_value116 && this.m_level.GetMissionManager().IsTutorialCompleted() &&
                            LogicDataTables.GetGlobals().EnableAutomaticTraining())
                        {
                            visitorAvatar.SetVariableFlag(2, true);
                        }
                    }
                }
            }

            this.m_battleOver = true;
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

            int originalAttackerScore = attacker.GetScore();
            int originalDefenderScore = defender.GetScore();
            int matchType = this.m_level.GetMatchType();
            int stars = 3 * battleLog.GetStage() + battleLog.GetStars();

            attacker.ResetEventBonusUnits();

            if (this.m_level.IsHomePvpBattle())
            {
                LogicGamePlayUtil.CalculateCombatScore(attacker, defender, stars, false, matchType == 4, battleLog.GetDestructionPercentage(),
                                                       this.m_calendar.GetStarBonusMultiplier(attacker), false, matchType == 10);

                if (defender.GetTownHallLevel() >= LogicDataTables.GetGlobals().GetLootCartEnabledTownHall())
                {
                    this.AddLootToCart();
                }

                this.m_level.CheckShield(false);
                this.CheckTroopEventsProgress(attacker, deployedUnits, stars);

                int reducedDifficultyAttacksLeft = attacker.GetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT);

                if (reducedDifficultyAttacksLeft >= 1)
                {
                    attacker.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_LEFT, reducedDifficultyAttacksLeft - 1);

                    if (reducedDifficultyAttacksLeft == 1)
                    {
                        attacker.SetVariableById(LogicReengagementManager.REDUCED_DIFFICULTY_ATTACKS_SOURCE, 0);
                    }
                }

                if (this.m_state != 5 && matchType != 10 && battleLog.GetDestructionPercentage() >= 1 && !this.m_level.GetValue456())
                {
                    this.StartVillageGuardOfDefender(defender);
                }

                LogicProgressTrackEventUtil.HandleLootForBattleEnd(this.m_level, this.m_currentTimestamp);
            }

            battleLog.SetAttackerScore(attacker.GetScore() - originalAttackerScore);
            battleLog.SetDefenderScore(defender.GetScore() - originalDefenderScore);
            battleLog.SetOriginalAttackerScore(originalAttackerScore);
            battleLog.SetOriginalDefenderScore(originalDefenderScore);

            if (this.m_state != 5)
            {
                this.TrackPlayerBattleResult(stars, deployedUnits);

                if (this.m_level.GetValue1216() && stars >= 1)
                {
                    this.m_level.GetReengagementManager().FinishPart(LogicReengagementManager.PART_FIRST_ATTACK);
                }
            }
        }

        private void TrackPlayerBattleResult(int stars, LogicArrayList<LogicDataSlot> deployedUnits)
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();
            LogicActionsTracker actionsTracker = this.m_level.GetActionsTracker();

            switch (this.m_level.GetMatchType())
            {
                case 1:
                case 4:
                case 10:
                    actionsTracker.PvpHomeAttackResult(stars, battleLog.GetDestructionPercentage(), deployedUnits, battleLog.GetStolenResources());
                    break;
                case 3:
                case 7:
                    actionsTracker.FriendlyHomeAttackResult(stars, battleLog.GetDestructionPercentage(), deployedUnits);
                    break;
                case 5:
                    if (!this.m_level.GetArrangedWar() && stars > this.m_level.GetValue736())
                    {
                        actionsTracker.WarAttackWon(stars);

                        if (this.m_level.GetWarType() == 2)
                        {
                            actionsTracker.LeagueWarStars(stars);
                        }
                    }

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
                    if (!this.m_value116)
                    {
                        actionsTracker.CapitalRaidAttackResult(battleLog.GetStars() - battleLog.GetStartStars(),
                                                               battleLog.GetDestructionPercentage() - battleLog.GetStartDestructionPercentage(), deployedUnits,
                                                               battleLog.GetStolenResources());
                        this.AddCapitalAttackBonus();
                    }

                    break;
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

            LogicNpcData slot = npcData is LogicNpcData.LogicCalendarEventNpcData challenge ? challenge.GetEventSlot() : npcData;
            if (slot != null && slot.IsSinglePlayer() && stars > attacker.GetNpcStars(slot))
            {
                attacker.SetNpcStars(slot, stars);
                attacker.GetChangeListener().CommodityCountChanged(0, slot, stars);
            }

            this.m_level.GetActionsTracker().NpcStarsWon(stars, npcData, battleLog.GetStolenResources());
        }

        /// <summary>Every third defense without a shield brings the guard of the league.</summary>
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

        /// <summary>Troops, heroes and spells of the attacker together with those of the clan.</summary>
        public LogicArrayList<LogicDataSlot> GetAllDeployedUnits()
        {
            LogicBattleLog battleLog = this.m_level.GetBattleLog();
            LogicArrayList<LogicUnitSlot> allianceUnits = battleLog.GetCastedAllianceUnits();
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

            return units;
        }

        /// <summary>An attack with a star counts for the troop events whose units were used often enough in it.</summary>
        public void CheckTroopEventsProgress(LogicClientAvatar attacker, LogicArrayList<LogicDataSlot> units, int stars)
        {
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

        public int GetShieldRemainingSeconds()
        {
            return LogicMath.Max(LogicTime.GetTicksInSeconds(this.m_shieldTime - this.m_level.GetLogicTime().GetTick()), 0);
        }

        public void SetShieldRemainingSeconds(int secs)
        {
            this.m_shieldTime = LogicTime.GetSecondsInTicks(secs) + this.m_level.GetLogicTime().GetTick();

            int logicTime = this.m_level.GetLogicTime().GetTick();
            int startGuardTime = this.m_shieldTime;

            if (this.m_shieldTime < logicTime)
            {
                startGuardTime = logicTime;
            }

            this.m_startGuardTime = startGuardTime;
        }

        public int GetVillageGuardRemainingSeconds()
        {
            int startTime = this.m_startGuardTime - this.m_level.GetLogicTime().GetTick();

            if (startTime > 0)
            {
                startTime = 0;
            }

            return LogicMath.Max(LogicTime.GetTicksInSeconds(this.m_guardTime + startTime), 0);
        }

        public void SetVillageGuardRemainingSeconds(int secs)
        {
            this.m_guardTime = LogicTime.GetSecondsInTicks(secs);

            int logicTime = this.m_level.GetLogicTime().GetTick();
            int startGuardTime = logicTime;

            if (this.m_shieldTime >= logicTime)
            {
                startGuardTime = this.m_shieldTime;
            }

            this.m_startGuardTime = startGuardTime;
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
            this.m_level.SubTick();

            if (this.m_replay != null)
            {
                this.m_replay.SubTick();
            }

            if (this.m_value84 > 0)
            {
                this.m_value84 = LogicMath.Max(0, this.m_value84 - 16);
                if (this.m_value84 == 0 && this.m_state == 2)
                {
                    if (this.m_level.GetMatchType() == 9)
                    {
                        LogicJSONObject next = this.m_level.GetBuilderBaseChallengeNextStage();
                        if (next != null)
                        {
                            // LogicGameMode::subTick (0x100DFE9C0) executes 1628 locally for the trainer.
                            LogicBuilderBaseBattleNextStageCommand command = new LogicBuilderBaseBattleNextStageCommand();
                            LogicJSONObject json = new LogicJSONObject();
                            json.Put("t", new LogicJSONNumber(-1));
                            json.Put("s", new LogicJSONNumber(this.m_level.GetStage() + 1));
                            json.Put("data", new LogicJSONString(LogicJSONParser.CreateJSONString(next)));
                            command.LoadFromJSON(json);
                            command.Execute(this.m_level);
                            command.Destruct();
                        }
                    }
                    else
                        this.m_level.GetGameListener().ReadyForNextStageAttack();
                }
            }
        }

        /// <returns>true once the battle is over</returns>
        public bool UpdateOneSubTick()
        {
            LogicTime time = this.m_level.GetLogicTime();

            if (this.m_state != 2 || !this.m_battleOver)
            {
                this.SubTick();

                if (time.IsFullTick())
                {
                    this.m_level.Tick();
                }
            }

            if (this.m_level.IsInCombatState() && this.m_value84 == -1)
            {
                if (this.m_battleTimer != null && this.m_battleTimer.GetRemainingSeconds(time) == 0 || this.m_level.GetBattleEndPending())
                {
                    this.SetBattleOver(this.m_level.GetBattleEndPending() && this.m_level.GetValue666());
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
                this.m_level.DefenseStateStarted(avatar);
            }
            else
            {
                Debugger.Error("startDefendState called from invalid state");
            }
        }

        /// <summary>The clock of a goblin village with an attack time starts now, any other clock goes on from the length of the attack.</summary>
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
            if ((this.m_state == 2 || this.m_state == 5) && (this.m_level.GetHomeOwnerAvatar().IsClientAvatar() || this.m_level.GetValue1216()))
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

        /// <param name="noMinimum">false: a running battle has at least 1 second left</param>
        public int GetRemainingAttackSeconds(bool noMinimum)
        {
            if (this.m_state != 2 && this.m_state != 5 || this.m_battleOver)
            {
                return 0;
            }

            if (this.m_level.GetValue923())
            {
                return 1;
            }

            if (this.m_value84 >= 0)
                return this.m_value88;

            int remainingSecs = this.m_battleTimer != null
                ? this.m_battleTimer.GetRemainingSeconds(this.m_level.GetLogicTime())
                : this.m_level.GetNpcLevelAttackTime();

            return LogicMath.Max(remainingSecs, noMinimum ? 0 : 1);
        }

        public int GetAttackTimerSecondsRemaining()
        {
            return this.m_battleTimer != null ? this.m_battleTimer.GetRemainingSeconds(this.m_level.GetLogicTime()) : 0;
        }

        /// <param name="previousAttackStars">the stars that the clan already has on this home</param>
        /// <param name="warType">1 a friendly war, 2 a war of the clan war league</param>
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
                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    this.SetBattleModifierData(battleModifierData);
                    homeOwnerAvatar.SetSnapShotHeroes();
                    this.m_level.SetValue736(previousAttackStars);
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

        /// <summary>The clock of an attack starts with the preparation.</summary>
        private void StartPreparation(int villageType)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();

            this.m_battleTimer = new LogicTimer();
            this.m_battleTimer.StartTimer(globals.GetAttackLength(villageType) + globals.GetAttackPreparationLengthForVillage(villageType),
                                          this.m_level.GetLogicTime(), false, -1);
        }

        /// <param name="skipPreSimulation">true: the replay starts with the preparation, false: shortly before the first command</param>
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
                this.m_value14 = false;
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
                this.m_value80 = endSubTick;

                for (int i = 0; i < commands.Size(); i++)
                {
                    this.m_commandManager.AddCommand(commands[i]);
                }

                if (!skipPreSimulation)
                {
                    this.PreSimulateUntilFirstCommand();
                }
            }
        }

        /// <summary>Plays everything up to 3 seconds before the first command of the player, or before the end without one. The progress of a mission is no command of the player.</summary>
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
                startSubTick = this.m_value80;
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
                this.m_value80 = 0;
                this.m_liveReplayMode = true;
                this.m_value14 = false;
            }
        }

        /// <param name="subTick">how far the attack is</param>
        /// <param name="preSimulate">true for a spectator who joins later</param>
        /// <param name="ignoreBattleEnd">false: the end of the battle ends the live replay at once</param>
        public void AppendLiveReplayCommands(LogicArrayList<LogicCommand> commands, int subTick, bool preSimulate, bool ignoreBattleEnd)
        {
            if (this.m_liveReplayMode)
            {
                this.m_value80 = subTick;

                for (int i = 0; commands != null && i < commands.Size(); i++)
                {
                    this.m_commandManager.AddCommand(commands[i]);

                    if (!ignoreBattleEnd && commands[i].GetCommandType() == LogicCommandType.END_COMBAT)
                    {
                        this.SetBattleOver();
                        this.m_value14 = true;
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
            return this.m_liveReplayMode ? this.m_value80 - this.m_level.GetLogicTime().GetTick() : 0;
        }

        public bool IsLiveReplayFullyPlayed()
        {
            return this.m_liveReplayMode && this.m_value14 && this.m_value80 <= this.m_level.GetLogicTime().GetTick();
        }

        /// <summary>A live replay shows the clock of the attack, any other one the time until its end.</summary>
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

            return LogicMath.Max((16 * (this.m_value80 - this.m_level.GetLogicTime().GetTick()) + 999) / 1000, 0);
        }

        /// <summary>The player looks at a home that they or their clan may attack.</summary>
        public bool IsScouting()
        {
            return this.m_state == 4 && (this.m_visitType > 9 || this.m_visitType >= 1 && this.m_visitType <= 5);
        }

        public bool IsWarScout()
        {
            return this.m_state == 4 && (this.m_visitType == 1 || this.m_visitType == 4 || this.m_visitType == 5);
        }

        /// <summary>War layouts do not show the obstacles of the home.</summary>
        public bool GetHideObstacles()
        {
            if (this.IsWarScout() || this.m_state == 4 && this.m_visitType == 3)
            {
                return true;
            }

            return this.m_level.GetMatchType() == 5 || this.m_level.GetMatchType() == 7 || this.m_state == 1 && this.m_villageType == 1;
        }

        /// <summary>Days since 1970.</summary>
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

        /// <summary>The guard starts when the shield ends.</summary>
        public bool IsVillageGuardActive()
        {
            return this.GetShieldRemainingSeconds() == 0 && this.GetVillageGuardRemainingSeconds() > 0;
        }

        public int GetTimeUntilVillageGuardEndSeconds()
        {
            return this.GetShieldRemainingSeconds() + this.GetVillageGuardRemainingSeconds();
        }

        /// <param name="secondsUntilStart">0: the search starts when it ends</param>
        public void SetLegendMatchmakingTimestamps(int secondsUntilEnd, int secondsUntilStart)
        {
            int currentTime = this.GetCurrentTime();

            this.m_legendMatchmakingEndTimestamp = currentTime + secondsUntilEnd;
            this.m_legendMatchmakingStartTimestamp = currentTime + (secondsUntilStart != 0 ? secondsUntilStart : secondsUntilEnd);
        }

        /// <summary>How long the layout for the Legend League (12) stays as it is. It can change at once as long as a building has no place in it.</summary>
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

            if (this.m_legendMatchmakingEndTimestamp < 1)
            {
                return cooldownTicks;
            }

            int currentTime = this.GetCurrentTime();
            int remainingSecs = this.m_legendMatchmakingEndTimestamp - currentTime;

            if (currentTime < this.m_legendMatchmakingStartTimestamp)
            {
                if (currentTime + cooldownTicks / 15 < this.m_legendMatchmakingStartTimestamp)
                {
                    return 0;
                }
            }
            else if (remainingSecs <= 0)
            {
                return cooldownTicks;
            }

            return LogicMath.Min(15 * remainingSecs, cooldownTicks);
        }

        public void LoadHomeState(LogicClientHome home, LogicAvatar homeOwnerAvatar, int secondsSinceLastSave, int villageType, int currentTimestamp,
                                  int secondsSinceLastMaintenance, int reengagementSeconds, CapitalLoadingContext capitalContext = null)
        {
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

                    // A player who was away for long starts in the main village.
                    startVillage = startVillage != 0 && reengagementSeconds <= LogicDataTables.GetGlobals().GetAutoReturnMainVillageSeconds() ? 1 : 0;

                    this.m_level.SetCurrentStage(startVillage != 0 ? lastUsedStage : 0);
                    this.m_level.SetValue944(lastUsedStage);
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

                int logicTime = this.m_level.GetLogicTime().GetTick();
                int startGuardTime = logicTime;

                if (this.m_shieldTime >= logicTime)
                {
                    startGuardTime = this.m_shieldTime;
                }

                this.m_startGuardTime = startGuardTime;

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
                this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                this.SetBattleModifierData(battleModifierData);
                this.m_level.FastForwardTime(secondsSinceLastSave);

                homeOwnerAvatar.DeliverWarLoot(this.m_level);

                this.m_level.LoadingFinished();
            }
        }

        public void LoadMatchedAttackState(LogicClientHome home, LogicAvatar homeOwnerAvatar, LogicAvatar visitorAvatar, int secondsSinceLastSave,
                                           int secondsSinceLastMaintenance, int currentTimestamp, bool legendLeague, bool shadow, CapitalLoadingContext capitalContext = null)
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
                        this.m_level.SetMatchType(legendLeague ? 10 : 1, null);
                    }

                    this.m_level.SetShadow(shadow);
                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    this.m_level.FastForwardTime(secondsSinceLastSave);

                    if (legendLeague)
                    {
                        this.m_level.StripAndStoreHiddenObjects();
                        this.m_level.GetBattleLog().SetLegendaryMatch(true);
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

        // v17.360.13 LogicGameMode::loadNextStageAttack (0x100E014DC)
        public void LoadNextStageAttack(LogicJSONObject home)
        {
            this.m_battleTimer?.Destruct();
            this.m_battleTimer = null;
            if (this.m_level.GetNpcData() == null)
                this.StartPreparation(1);

            this.m_level.SetNextStageAttack(home);
            this.m_value84 = -1;
            this.m_value88 = 0;
            if (this.m_state == 5 && !this.m_liveReplayMode)
                this.PreSimulateUntilFirstCommand();
        }

        /// <param name="attackType">0 a friendly challenge, 1 one in the war layout, 2 an attack with a borrowed army, 3 a Builder Base battle, 4 a friendly one, 5 a Capital challenge</param>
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

                // LogicGameMode::loadDirectAttackState (0x100E00F0C). Only types 0, 1, 3 and 4 write this flag.
                if (builderBase)
                {
                    this.m_value116 = attackType == 4;
                }

                if (attackType == 2)
                {
                    this.m_level.SetValue1216(true);
                }
                else
                {
                    this.StartPreparation(builderBase ? 1 : 0);

                    if ((uint) attackType <= 1)
                    {
                        this.m_value116 = true;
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

                    this.m_level.SetHome(home, false, homeOwnerAvatar, visitorAvatar);
                    homeOwnerAvatar.SetSnapShotHeroes();
                    this.SetBattleModifierData(battleModifierData);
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