namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicActionsListener: what the player did, for everything that counts it.</summary>
    public class LogicActionsListener
    {
        public virtual void AllianceUnitDonated(LogicCharacterData data)
        {
        }

        public virtual void AllianceSpellDonated(LogicSpellData data)
        {
        }

        public virtual void AllianceDonationsRequested()
        {
        }

        public virtual void ObstacleCleared()
        {
        }

        public virtual void BossKilled(LogicCharacterData data)
        {
        }

        public virtual void FriendlyHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
        }

        public virtual void PvpHomeAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
        }

        public virtual void FriendlyBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
        }

        public virtual void PvpBuilderAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units)
        {
        }

        public virtual void CapitalRaidAttackResult(int stars, int destructionPercentage, LogicArrayList<LogicDataSlot> units, LogicArrayList<LogicDataSlot> loot)
        {
        }

        public virtual void WarAttackWon(int stars)
        {
        }

        public virtual void LeagueWarStars(int stars)
        {
        }

        public virtual void NpcStarsWon(int stars, LogicNpcData data, LogicArrayList<LogicDataSlot> loot)
        {
        }

        public virtual void PvpHomeStarEarned(int seconds)
        {
        }

        public virtual void PvpBuilderStarEarned(int seconds)
        {
        }

        public virtual void LegendLeagueDefenseWon()
        {
        }

        public virtual void AwardWarBonusGold(int count)
        {
        }

        public virtual void CollectedResource(LogicResourceData data, int count)
        {
        }

        public virtual void IncreaseLoot(LogicResourceData data, int count)
        {
        }

        public virtual void BuildingDestroyedInPvP(LogicBuildingData data, int upgLevel)
        {
        }

        public virtual void DefendingHeroKilledInPVP(LogicHeroData data, int upgLevel)
        {
        }

        public virtual void StartedUpgrade(LogicData data)
        {
        }

        public virtual void FinishedUpgrade(LogicData data, int upgLevel)
        {
        }

        public virtual void FinishedGearUp(LogicData data)
        {
        }

        public virtual void StartedLabUpgrade(LogicData data)
        {
        }

        public virtual void ActivatedSuperLicence()
        {
        }

        public virtual void CompletedEventGoal()
        {
        }

        public virtual void EarnedAllianceGamesPoints(int taskScore, int scoreGain)
        {
        }

        public virtual void EarnedSeasonChallengePoints(int count)
        {
        }

        public virtual void ReceivedStarBonus()
        {
        }

        public virtual void ReceivedBuilderStarBonus()
        {
        }

        public virtual void RefreshStatus()
        {
        }
    }
}
