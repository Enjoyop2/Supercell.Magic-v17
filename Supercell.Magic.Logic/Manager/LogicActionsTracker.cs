namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public class LogicActionsTracker
    {
        private readonly LogicArrayList<LogicActionsListener> m_listeners = new LogicArrayList<LogicActionsListener>();

        public void Destruct()
        {
            this.m_listeners.Clear();
        }

        public void AddListener(LogicActionsListener listener)
        {
            Debugger.DoAssert(listener != null, "Listener can't be null");
            Debugger.DoAssert(this.m_listeners.IndexOf(listener) == -1, "Listener already added");

            this.m_listeners.Add(listener);
        }

        public void AllianceUnitDonated(LogicCharacterData data, LogicLong streamId)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].AllianceUnitDonated(data, streamId);
            }
        }

        public void AllianceSpellDonated(LogicSpellData data)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].AllianceSpellDonated(data);
            }
        }

        public void AllianceDonationsRequested()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].AllianceDonationsRequested();
            }
        }

        public void ObstacleCleared()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].ObstacleCleared();
            }
        }

        public void BossKilled(LogicCharacterData data)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].BossKilled(data);
            }
        }

        public void FriendlyHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].FriendlyHomeAttackResult(stars, destructionPercentage, units);
            }
        }

        public void PvpHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].PvpHomeAttackResult(stars, destructionPercentage, units, loot);
            }
        }

        public void FriendlyBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].FriendlyBuilderAttackResult(stars, destructionPercentage, units);
            }
        }

        public void PvpBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].PvpBuilderAttackResult(stars, destructionPercentage, units);
            }
        }

        public void CapitalRaidAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].CapitalRaidAttackResult(stars, destructionPercentage, units, loot);
            }
        }

        public void WarAttackWon(int stars, LogicArrayList<LogicDataSlot> units)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].WarAttackWon(stars, units);
            }
        }

        public void DeployAnythingInBattle(LogicArrayList<LogicDataSlot> units)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
                this.m_listeners[i].DeployAnythingInBattle(units);
        }

        public void LeagueWarStars(int stars)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].LeagueWarStars(stars);
            }
        }

        public void NpcStarsWon(int stars, LogicNpcData data, LogicArrayList<LogicDataSlot> loot)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].NpcStarsWon(stars, data, loot);
            }
        }

        public void PvpHomeStarEarned(int seconds)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].PvpHomeStarEarned(seconds);
            }
        }

        public void PvpBuilderStarEarned(int seconds)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].PvpBuilderStarEarned(seconds);
            }
        }

        public void LegendLeagueDefenseWon()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].LegendLeagueDefenseWon();
            }
        }

        public void AwardWarBonusGold(int count)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].AwardWarBonusGold(count);
            }
        }

        public void CollectedResource(LogicResourceData data, int count)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].CollectedResource(data, count);
            }
        }

        public void IncreaseLoot(LogicResourceData data, int count)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].IncreaseLoot(data, count);
            }
        }

        public void BuildingDestroyedInPvP(LogicBuildingData data, int upgLevel)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].BuildingDestroyedInPvP(data, upgLevel);
            }
        }

        public void DefendingHeroKilledInPVP(LogicHeroData data, int upgLevel)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].DefendingHeroKilledInPVP(data, upgLevel);
            }
        }

        public void StartedUpgrade(LogicData data, bool grantStamp = true)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].StartedUpgrade(data, grantStamp);
            }
        }

        public void FinishedUpgrade(LogicData data, int upgLevel)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].FinishedUpgrade(data, upgLevel);
            }
        }

        public void FinishedGearUp(LogicData data)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].FinishedGearUp(data);
            }
        }

        public void StartedLabUpgrade(LogicData data)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].StartedLabUpgrade(data);
            }
        }

        public void ActivatedSuperLicence()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].ActivatedSuperLicence();
            }
        }

        public void CompletedEventGoal()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].CompletedEventGoal();
            }
        }

        public void EarnedAllianceGamesPoints(int taskScore, int scoreGain)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].EarnedAllianceGamesPoints(taskScore, scoreGain);
            }
        }

        public void EarnedSeasonChallengePoints(int count)
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].EarnedSeasonChallengePoints(count);
            }
        }

        public void ReceivedStarBonus()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].ReceivedStarBonus();
            }
        }

        public void ReceivedBuilderStarBonus()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].ReceivedBuilderStarBonus();
            }
        }

        public void RefreshStatus()
        {
            for (int i = 0; i < this.m_listeners.Size(); i++)
            {
                this.m_listeners[i].RefreshStatus();
            }
        }
    }
}
