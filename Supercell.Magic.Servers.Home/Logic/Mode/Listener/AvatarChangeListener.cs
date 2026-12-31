namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;

    using Supercell.Magic.Servers.Core.Helper;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using System.Collections.Generic;
    using Supercell.Magic.Servers.Core.Network.Message;
    using Supercell.Magic.Servers.Core.Network.Message.Account;
    using Supercell.Magic.Servers.Core.Network.Message.Session;
    using Supercell.Magic.Servers.Core.Network.Message.Session.Change;
    using Supercell.Magic.Servers.Core.Util;

    using Supercell.Magic.Servers.Home.Logic.Mode;

    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AvatarChangeListener : ServerTimeAvatarChangeListener
    {
        private readonly List<WarDonationRequestMessage> m_warPayments = new();
        private readonly GameMode m_gameMode;
        private readonly LogicClientAvatar m_playerAvatar;
        private readonly LogicArrayList<AvatarChange> m_avatarChanges;
        
        public AvatarChangeListener(GameMode gameMode, LogicClientAvatar playerAvatar) : base(gameMode.GetLogicGameMode())
        {
            this.m_gameMode = gameMode;
            this.m_playerAvatar = playerAvatar;
            this.m_avatarChanges = new LogicArrayList<AvatarChange>(16);
        }

        public LogicArrayList<AvatarChange> RemoveAvatarChanges()
        {
            LogicArrayList<AvatarChange> arrayList = new LogicArrayList<AvatarChange>();
            arrayList.AddAll(this.m_avatarChanges);
            this.m_avatarChanges.Clear();
            return arrayList;
        }

        public override void RevengeUsed(LogicLong id)
        {
            this.m_gameMode.ClaimRevenge(id);
        }

        public override void FreeDiamondsAdded(int count, int mode)
        {
            this.m_avatarChanges.Add(new DiamondAvatarChange
            {
                Count = count
            });
        }

        public override void DiamondPurchaseMade(int type, int globalId, int level, int count, int villageType)
        {
            this.m_avatarChanges.Add(new DiamondAvatarChange
            {
                Count = -count
            });
        }

        public override void CommodityCountChanged(int commodityType, LogicData data, int count)
        {
            this.m_avatarChanges.Add(new CommodityCountAvatarChange
            {
                Type = commodityType,
                Data = data,
                Count = count
            });
        }

        internal void SendGamesAction(LogicCommandType action, LogicLong clan, int games, int task, int progress = 0, int expiration = -1)
        {
            if (clan == null)
                return;
            ServerMessageManager.SendMessage(new ClanGamesActionMessage
            {
                AccountId = clan, Player = this.m_playerAvatar.GetId(), Event = games,
                Action = action, TaskId = task, Progress = progress, Expiration = expiration
            }, 11);
        }

        public override void AllianceGamesTaskChanged(LogicTask task, int progress, int expirationTime)
        {
            if (task == null)
                return;
            // The combat calendar belongs to the defender.
            var level = this.m_gameMode.GetLogicGameMode().GetLevel();
            var games = level.GetState() == 1 ? level.GetAllianceGamesManager() : null;
            this.SendGamesAction(LogicCommandType.ALLIANCE_GAMES_TASK_END_CHANGED,
                games == null ? this.m_playerAvatar.GetAllianceId() : games.GetJoinedAllianceId(),
                games?.GetLastParticipatedGamesId() ?? 0, task.GetInstanceId(), progress, expirationTime);
        }

        public override void AllianceGamesRewardClaimed(int gamesId, LogicLong allianceId, LogicDataSlot reward, int threshold)
        {
            this.SendGamesAction(threshold < 0 ? LogicCommandType.CLAIM_GAMES_PERSONAL_REWARD : LogicCommandType.CLAIM_ALLIANCE_GAMES_REWARDS,
                allianceId, gamesId, threshold);
        }

        internal static long[] WarIds(LogicArrayList<LogicLong> players)
        {
            long[] ids = new long[players?.Size() ?? 0];
            for (int i = 0; i < ids.Length; i++)
                ids[i] = players[i] == null ? 0 : (long)players[i];
            return ids;
        }

        internal void SendWarAction(AllianceWarActionMessage action)
        {
            if (!this.m_playerAvatar.IsInAlliance())
                return;

            action.AccountId = this.m_playerAvatar.GetAllianceId();
            action.MemberId = this.m_playerAvatar.GetId();
            ServerMessageManager.SendMessage(action, 11);
        }

        public override void JoinAllianceWarLeague(int warSize, LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds)
        {
            this.SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.JOIN_ALLIANCE_WAR_LEAGUE, WarSize = warSize,
                Excluded = WarIds(excludedPlayerIds), Included = WarIds(includedPlayerIds)
            });
        }

        public override void StartWar(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds)
        {
            this.SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.START_ALLIANCE_WAR, Excluded = WarIds(excludedPlayerIds), Included = WarIds(includedPlayerIds)
            });
        }

        public override void CancelWar()
        {
            this.SendWarAction(new AllianceWarActionMessage { Action = LogicCommandType.CANCEL_ALLIANCE_WAR });
        }

        public override void StartArrangedWar(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds, LogicLong enemyClanId,
                                              string message, int timeId1, int timeId2, int value56, LogicData battleModifier)
        {
            this.SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.SEND_ARRANGED_WAR_REQUEST, Excluded = WarIds(excludedPlayerIds), Included = WarIds(includedPlayerIds),
                TargetId = enemyClanId, Text = message, Preparation = timeId1, Duration = timeId2, Attacks = value56, ModifierId = battleModifier?.GetGlobalID() ?? 0
            });
        }

        public override void AcceptArrangedWar(LogicArrayList<LogicLong> excludedPlayerIds, LogicArrayList<LogicLong> includedPlayerIds, LogicLong enemyAllianceId,
                                     LogicLong streamEntryId, LogicData battleModifierData)
        {
            if (enemyAllianceId != null && streamEntryId != null)
                this.SendWarAction(new AllianceWarActionMessage
                {
                    Action = LogicCommandType.ACCEPT_ARRANGED_WAR, TargetId = enemyAllianceId, EntryId = streamEntryId,
                    Excluded = WarIds(excludedPlayerIds), Included = WarIds(includedPlayerIds), ModifierId = battleModifierData?.GetGlobalID() ?? 0
                });
        }

        public override void TakeAllianceWarSnapshot()
        {
            if (!this.m_playerAvatar.IsInAlliance())
                return;

            LogicJSONObject json = new LogicJSONObject(64);
            this.m_gameMode.GetLogicGameMode().SaveToJSON(json);
            GameDocument snapshot = new GameDocument(this.m_playerAvatar.GetId()) { LogicClientAvatar = this.m_playerAvatar };
            snapshot.LogicClientHome.SetUncompressedHomeJSON(LogicJSONParser.CreateJSONString(json));
            this.SendWarAction(new AllianceWarActionMessage
            {
                Action = LogicCommandType.TAKE_ALLIANCE_WAR_SNAP_SHOT, Text = ServerDocument.Save(snapshot)
            });
        }

        public override void CreateWarSignupEntry(string message)
        {
            this.SendWarAction(new AllianceWarActionMessage { Action = LogicCommandType.CREATE_WAR_SIGNUP_ENTRY, Text = message });
        }

        public override void RemoveCurrentWarSignupEntry()
        {
            this.SendWarAction(new AllianceWarActionMessage { Action = LogicCommandType.REMOVE_CURRENT_WAR_SIGNUP_ENTRY });
        }

        public override void WarDonateOk(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
            // This callback runs before the debit.
            this.m_warPayments.Add(new WarDonationRequestMessage
            {
                ClanId = this.m_playerAvatar.GetAllianceId(), AvatarId = this.m_playerAvatar.GetId(),
                UnitId = data.GetGlobalID(), Token = streamId, Level = upgLevel, PaidAt = TimeUtil.GetTimestamp()
            });
        }

        internal WarDonationRequestMessage PendingWarPayment(long token)
        {
            return this.m_warPayments.Find(payment => payment.Token == token);
        }

        internal List<WarDonationRequestMessage> CopyWarPayments()
        {
            return new List<WarDonationRequestMessage>(this.m_warPayments);
        }

        internal void AcknowledgeWarPayment(long token)
        {
            this.m_warPayments.RemoveAll(payment => payment.Token == token);
        }

        public override void WarDonateFailed(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
            ServerRequestManager.Create(new WarDonationRequestMessage
            {
                ClanId = this.m_playerAvatar.GetAllianceId(), AvatarId = this.m_playerAvatar.GetId(),
                UnitId = data.GetGlobalID(), Token = streamId, Level = WarDonationRequestMessage.CANCEL
            }, ServerManager.GetWarSocket(), 4);
        }

        public override void WarPreferenceSelected(int preference)
        {
            ServerMessageManager.SendMessage(new GameAllowServerCommandMessage
            {
                AccountId = this.m_playerAvatar.GetId(),
                ServerCommand = new LogicPersonalWarPreferenceChangedCommand(preference)
            }, 9);
        }

        public override void WarPreferenceChanged(int preference)
        {
            this.m_avatarChanges.Add(new WarPreferenceAvatarChange
            {
                Preference = preference
            });
        }

        public override void ExpPointsGained(int count)
        {
            this.m_avatarChanges.Add(new ExpPointsAvatarChange
            {
                Points = count
            });
        }

        public override void ExpLevelGained(int count)
        {
            this.m_avatarChanges.Add(new ExpLevelAvatarChange
            {
                Points = count
            });
        }

        public override void AllianceJoined(LogicLong allianceId, string allianceName, int allianceBadgeId, int allianceExpLevel, LogicAvatarAllianceRole allianceRole)
        {
            this.m_avatarChanges.Add(new AllianceJoinedAvatarChange
            {
                AllianceId = allianceId,
                AllianceName = allianceName,
                AllianceBadgeId = allianceBadgeId,
                AllianceExpLevel = allianceExpLevel,
                AllianceRole = allianceRole
            });
        }

        public override void AllianceLeft()
        {
            this.m_avatarChanges.Add(new AllianceLeftAvatarChange());
        }

        public override void AllianceLevelChanged(int expLevel)
        {
            this.m_avatarChanges.Add(new AllianceLevelAvatarChange
            {
                Level = expLevel
            });
        }

        public override void AllianceUnitSelfDonated(LogicCombatItemData data, int upgradeLevel)
        {
            this.m_avatarChanges.Add(new SelfDonatedUnitAvatarChange { Data = data, UpgradeLevel = upgradeLevel });
        }

        internal bool DonationRejected { get; set; }

        public override void AllianceUnitAdded(LogicCombatItemData data, int upgLevel)
        {
            int type = data.GetProductionQueueType();
            int free = this.m_playerAvatar.GetAllianceCastleTotalCapacity(type);
            var slots = this.m_playerAvatar.GetAllianceUnits();
            for (int i = 0; i < slots.Size(); i++)
            {
                var unit = (LogicCombatItemData)slots[i].GetData();
                if (unit.GetProductionQueueType() == type)
                    free -= slots[i].GetCount() * unit.GetHousingSpace();
            }
            if (free < 0)
            {
                this.m_playerAvatar.RemoveAllianceUnit(data, upgLevel);
                this.m_playerAvatar.RefreshBattleAllianceUnits();
                this.DonationRejected = true;
                return;
            }

            this.m_avatarChanges.Add(new AllianceUnitAddedAvatarChange
            {
                Data = data,
                UpgradeLevel = upgLevel
            });
        }

        public override void AllianceUnitRemoved(LogicCombatItemData data, int upgLevel)
        {
            this.m_avatarChanges.Add(new AllianceUnitRemovedAvatarChange
            {
                Data = data,
                UpgradeLevel = upgLevel
            });
        }

        public override void AllianceUnitCountChanged(LogicCombatItemData data, int upgLevel, int count)
        {
            this.m_avatarChanges.Add(new AllianceUnitCountAvatarChange
            {
                Data = data,
                UpgradeLevel = upgLevel,
                Count = count
            });
        }

        public override void SetAllianceCastleLevel(int count)
        {
           this.m_avatarChanges.Add(new AllianceCastleLevelAvatarChange
           {
               Level = count
           });
        }

        public override void SetTownHallLevel(int count)
        {
            this.m_avatarChanges.Add(new TownHallLevelAvatarChange
            {
                Level = count
            });
        }

        public override void SetVillage2TownHallLevel(int count)
        {
            this.m_avatarChanges.Add(new TownHallV2LevelAvatarChange
            {
                Level = count
            });
        }

        public override void ClanProgressEventContributionAdded(int eventId, int count)
        {
            if (this.m_playerAvatar.GetAllianceId() is { } clan && count > 0)
                this.m_avatarChanges.Add(new ClanEventContributionChange { ClanId = clan, EventId = eventId, Count = count });
        }

        public override void StartLeagueGroupMatchmaking() => this.SelectLeague(GameMatchmakingMessage.GameMatchmakingType.RANKED);

        public override void StartLegendLeagueMatchmaking() => this.SelectLeague(GameMatchmakingMessage.GameMatchmakingType.LEGEND);

        private void SelectLeague(GameMatchmakingMessage.GameMatchmakingType type)
        {
            if (this.m_gameMode.GetLogicGameMode().GetLevel().GetGameListener() is GameListener listener)
                listener.MatchmakingType = type;
        }

        public override void LegendSeasonScoreChanged(int state, int score, int scoreChange, bool bestSeason, int villageType)
        {
            this.m_avatarChanges.Add(new LegendSeasonScoreAvatarChange
            {
                Entry = villageType == 0
                    ? this.m_playerAvatar.GetAvatarTournamentStats()
                    : this.m_playerAvatar.GetAvatarDuelTournamentStats(),
                ScoreChange = scoreChange,
                BestSeason = bestSeason,
                VillageType = villageType
            });
        }

        public override void ScoreChanged(LogicLong allianceId, int gain, int result, bool attacker, int leagueTier,
                                          int battleTime, int destructionPercentage, bool townHallDestroyed, int state)
        {
            this.m_avatarChanges.Add(new ScoreAvatarChange { Attacker = attacker, ScoreGain = gain, LeagueTier = leagueTier });
        }

        public override void ScoreChanged(LogicLong allianceId, int scoreGain, int minScoreGain, bool attacker, LogicLeagueData leagueData, LogicLeagueData prevLeagueData, int destructionPercentage)
        {
            this.m_avatarChanges.Add(new ScoreAvatarChange
            {
                Attacker = attacker,
                LeagueData = leagueData,
                PrevLeagueData = prevLeagueData,
                ScoreGain = scoreGain
            });
        }
        
        public override void DuelScoreChanged(LogicLong allianceId, int duelScoreGain, int resultType, bool attacker)
        {
            this.m_avatarChanges.Add(new DuelScoreAvatarChange
            {
                Attacker = attacker,
                DuelScoreGain = duelScoreGain,
                ResultType = resultType
            });
        }

        public override void LeagueChanged(int leagueType, LogicLong leagueInstanceId)
        {
            this.m_avatarChanges.Add(new LeagueAvatarChange
            {
                LeagueInstanceId = leagueInstanceId,
                LeagueType = leagueType
            });
        }

        public override void AttackShieldReduceCounterChanged(int count)
        {
            this.m_avatarChanges.Add(new AttackShieldReduceCounterAvatarChange
            {
                Count = count
            });
        }

        public override void DefenseVillageGuardCounterChanged(int count)
        {
            this.m_avatarChanges.Add(new DefenseVillageGuardCounterAvatarChange
            {
                Count = count
            });
        }

        public override void REDPackageStateChanged(int value)
        {
            this.m_avatarChanges.Add(new REDPackageStateAvatarChange
            {
                State = value
            });
        }

        public override bool CanChangeAvatarName(string name)
        {
            var mode = this.m_gameMode.GetLogicGameMode();
            return PlayerName.Validate(this.m_playerAvatar, name, mode.GetLevel().GetLastNameChange(),
                                       mode.GetCurrentTime(), out _) == 0;
        }

        public override void AvatarNameChangedByUser(int nameChangeState, string oldName, string newName, int cost, int villageType)
        {
            string name = PlayerName.Trim(newName);
            this.m_playerAvatar.SetName(name);
            this.NameChanged(name, nameChangeState);
        }

        public void NameChanged(string name, int nameChangeState)
        {
            this.m_avatarChanges.Add(new NameAvatarChange
            {
                Name = name,
                NameChangeState = nameChangeState
            });
        }

        public override void NpcDeployStepsChanged(LogicNpcData npcData)
        {
            this.m_gameMode.SetNpcToAttack(npcData);
        }

        public override void KickPlayer(LogicLong playerId, string message)
        {
            ServerMessageManager.SendMessage(new KickAllianceMemberMessage
            {
                AccountId = this.m_playerAvatar.GetAllianceId(),
                MemberId = this.m_playerAvatar.GetId(),
                KickedMemberId = playerId,
                Message = message
            }, 11);
        }

        public override void SendClanMail(string message)
        {
            ServerMessageManager.SendMessage(new AllianceCreateMailMessage
            {
                AccountId = this.m_playerAvatar.GetAllianceId(),
                MemberId = this.m_playerAvatar.GetId(),
                Message = message
            }, 11);
        }

        public override void ShareReplay(LogicLong replayId, string message)
        {
            ServerMessageManager.SendMessage(new AllianceShareReplayMessage
            {
                AccountId = this.m_playerAvatar.GetAllianceId(),
                MemberId = this.m_playerAvatar.GetId(),
                ReplayId = replayId,
                Message = message
            }, 11);
        }

        public override void ShareDuelReplay(LogicLong replayId, string message) => this.ShareReplay(replayId, message);

        public override void RequestAllianceUnits(int upgLevel, int usedCapacity, int maxCapacity, int spellUsedCapacity, int maxSpellCapacity, int siegeMachineUsedCapacity,
                                                  int maxSiegeMachineCapacity, LogicArrayList<LogicUnitSlot> allianceUnits, string message, LogicArrayList<LogicDataSlot> requiredUnits,
                                                  bool maxLevel)
        {
            // The new request already includes earlier self-fills.
            for (int i = 0; i < this.m_avatarChanges.Size(); i++)
                if (this.m_avatarChanges[i] is SelfDonatedUnitAvatarChange unit)
                    this.m_avatarChanges[i] = new AllianceUnitAddedAvatarChange { Data = unit.Data, UpgradeLevel = unit.UpgradeLevel };

            ServerMessageManager.SendMessage(new AllianceRequestAllianceUnitsMessage
            {
                AccountId = this.m_playerAvatar.GetAllianceId(),
                MemberId = this.m_playerAvatar.GetId(),
                Message = message,
                CastleUpgradeLevel = upgLevel,
                CastleUsedCapacity = usedCapacity,
                CastleTotalCapacity = maxCapacity,
                CastleSpellUsedCapacity = spellUsedCapacity,
                CastleSpellTotalCapacity = maxSpellCapacity,
                CastleSiegeMachineUsedCapacity = siegeMachineUsedCapacity,
                CastleSiegeMachineTotalCapacity = maxSiegeMachineCapacity,
                AllianceUnits = allianceUnits,
                RequiredUnits = requiredUnits,
                RequiredUnitsMaxLevel = maxLevel
            }, 11);
        }

        private AllianceUnitDonateResponseMessage m_pendingDonation;

        public override void AllianceUnitDonateOk(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
            // CommandExecuted sees the final charge.
            var avatar = this.m_playerAvatar;
            bool resources = !quickDonate && this.m_gameMode.GetLogicGameMode().GetLevel().GetLiveGlobalManager().IsArmyLoadoutsEnabled();
            var resource = resources ? data.GetUpgradeResource(upgLevel) : null;
            LogicData debit = quickDonate ? LogicDataTables.GetDiamondsData() : resources ? resource : data;
            this.m_pendingDonation = new AllianceUnitDonateResponseMessage
            {
                DebitId = debit.GetGlobalID(),
                DebitAmount = quickDonate ? avatar.GetDiamonds() : resources ? avatar.GetResourceCount(resource) : 1,
                FreeDiamonds = quickDonate ? avatar.GetFreeDiamonds() : 0,
                AccountId = avatar.GetAllianceId(), MemberId = avatar.GetId(), MemberName = avatar.GetName(),
                StreamId = streamId, Data = data, UpgradeLevel = upgLevel, QuickDonate = quickDonate, Success = true
            };
        }

        internal void FinishDonation()
        {
            var receipt = this.m_pendingDonation;
            this.m_pendingDonation = null;
            if (receipt == null)
                return;

            if (receipt.QuickDonate)
            {
                receipt.DebitAmount -= this.m_playerAvatar.GetDiamonds();
                receipt.FreeDiamonds -= this.m_playerAvatar.GetFreeDiamonds();
            }
            else if (LogicDataTables.GetDataById(receipt.DebitId) is LogicResourceData resource)
                receipt.DebitAmount -= this.m_playerAvatar.GetResourceCount(resource);

            ServerMessageManager.SendMessage(receipt, 11);
        }

        public override void AllianceUnitDonateFailed(LogicCombatItemData data, int upgLevel, LogicLong streamId, bool quickDonate)
        {
            ServerMessageManager.SendMessage(new AllianceUnitDonateResponseMessage
            {
                AccountId = this.m_playerAvatar.GetAllianceId(),
                MemberId = this.m_playerAvatar.GetId(),
                StreamId = streamId,
                Data = data,
                UpgradeLevel = upgLevel,
                QuickDonate = quickDonate
            }, 11);
        }

        public override void CancelFriendChallenge()
        {
            if (this.m_playerAvatar.IsInAlliance())
            {
                ServerMessageManager.SendMessage(new AllianceChallengeRequestMessage
                {
                    AccountId = this.m_playerAvatar.GetAllianceId(),
                    MemberId = this.m_playerAvatar.GetId()
                }, 11);
            }
        }

        public override void SendChallengeRequest(string message, int layoutId, bool warLayout, int villageType, LogicData battleModifier)
        {
            if (this.m_playerAvatar.IsInAlliance())
            {
                ServerMessageManager.SendMessage(new AllianceChallengeRequestMessage
                {
                    AccountId = this.m_playerAvatar.GetAllianceId(),
                    MemberId = this.m_playerAvatar.GetId(),
                    HomeJSON = villageType == 1 ? this.m_gameMode.CreateBuilderBaseChallengeSnapshot(layoutId) : this.m_gameMode.CreateChallengeSnapshot(),
                    Message = message,
                    WarLayout = warLayout,
                    BattleModifier = battleModifier,
                    VillageType = villageType
                }, 11);
            }
        }
    }
}