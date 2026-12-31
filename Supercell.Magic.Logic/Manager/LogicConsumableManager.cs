namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class LogicConsumableManager
    {
        public const int CLAN_CASTLE_UNITS_DEPLOYED_VARIABLE = 205;
        public const int WAR_ATTACK_COUNT_VARIABLE = 206;

        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicConsumable> m_consumables = new LogicArrayList<LogicConsumable>();

        public LogicConsumableManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONArray consumableArray = jsonObject.GetJSONArray("m_consumables");

            for (int i = 0; consumableArray != null && i < consumableArray.Size(); i++)
            {
                LogicConsumable consumable = null;

                if (consumableArray.Get(i) is LogicJSONObject consumableObject)
                {
                    consumable = new LogicConsumable();
                    consumable.Load(consumableObject, this.m_level);
                }

                this.m_consumables.Add(consumable);
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_consumables.Size() > 0)
            {
                LogicJSONArray consumableArray = new LogicJSONArray(this.m_consumables.Size());

                for (int i = 0; i < this.m_consumables.Size(); i++)
                {
                    consumableArray.Add(this.m_consumables[i] != null ? (LogicJSONNode) this.m_consumables[i].Save(this.m_level) : new LogicJSONNull());
                }

                jsonObject.Put("m_consumables", consumableArray);
            }

            return jsonObject;
        }

        public int HalveDuration(LogicConsumableData data)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i]?.GetData() != data)
                    continue;

                int seconds = this.m_consumables[i].HalveDuration(this.m_level);
                if (seconds != -1)
                    this.m_level.GetGameListener().ConsumablesChanged();
                return seconds;
            }
            return -1;
        }

        public int AdjustUses(LogicConsumableData data, int delta)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i]?.GetData() != data)
                    continue;

                int uses = this.m_consumables[i].AdjustUses(delta);
                if (uses != -1)
                    this.m_level.GetGameListener().ConsumablesChanged();
                return uses;
            }
            return -1;
        }

        public void AddConsumable(LogicConsumableData data)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData() == data)
                {
                    this.m_consumables[i].UpdateDeactivationCriteria(this.m_level);
                    this.LimitTicketTime(this.m_consumables[i]);
                    return;
                }
            }

            LogicConsumable consumable = new LogicConsumable(data, this.m_level);
            int autoFillIndex = data.IsRefillClanCastle() ? this.m_consumables.IndexOf(this.GetAutoFillCCConsumable()) : -1;
            this.m_consumables.Add(autoFillIndex != -1 ? autoFillIndex : this.m_consumables.Size(), consumable);
            this.LimitTicketTime(consumable);
        }

        public LogicConsumable GetAutoFillCCConsumable()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData().GetAutoFillCCBattles() >= 1)
                {
                    return this.m_consumables[i];
                }
            }

            return null;
        }

        public bool HasAutoFillCCBattlesRemaining()
        {
            LogicConsumable consumable = this.GetAutoFillCCConsumable();
            return consumable != null && consumable.GetAutoFillCCBattlesRemaining() > 0;
        }

        public bool UseExtraStarBonus()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetExtraStarBonusesRemaining() >= 1)
                {
                    this.m_consumables[i].IncreaseUsedExtraStarBonuses();
                    return true;
                }
            }

            return false;
        }

        public bool HasExtraStarBonus()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetExtraStarBonusesRemaining() >= 1)
                {
                    return true;
                }
            }

            return false;
        }

        public void AllianceUnitAdded(LogicCombatItemData data, int count)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i].AllianceUnitAdded(data, count);
            }
        }

        public void AllianceUnitRemoved(LogicCombatItemData data, int count)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i].AllianceUnitRemoved(data, count);
            }
        }

        private void LimitTicketTime(LogicConsumable consumable)
        {
            LogicCalendarEvent challenge = consumable.GetData().IsTicket() ? this.m_level.GetCalendar().GetNpcChallengeByConsumable(consumable.GetData()) : null;

            if (challenge != null)
            {
                consumable.LimitTime(challenge.GetEndTime() - this.m_level.GetGameMode().GetCurrentTime(), this.m_level);
            }
        }

        public void ClearConsumables()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i].Deactivate(this.m_level);
            }

            this.m_consumables.Clear();
        }

        public void IncreasedUsedHouseSpace(int count)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i].IncreaseHouseSpaceTrained(count);
            }
        }

        public void IncreaseUsedInstantTraining(int count)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i].IncreaseUsedInstantTraining(count);
            }
        }

        public void IncreaseMaxTrainingHouseSpace(int count)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i].IncreaseMaxHouseSpace(count);
            }
        }

        public void IncreasedCCRefilled(int count)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i].IncreaseCCRefilled(count);
            }
        }

        public int GetCCRefillRemaining()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetCCRefillRemaining() >= 1)
                {
                    return this.m_consumables[i].GetCCRefillRemaining();
                }
            }

            return 0;
        }

        public int GetCCRefillRemainingTime()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData().IsRefillClanCastle())
                {
                    return this.m_consumables[i].GetTimeRemaining(this.m_level);
                }
            }

            return 0;
        }

        public bool HasConsumable(LogicConsumableData data)
        {
            for (int i = this.m_consumables.Size() - 1; i >= 0; i--)
            {
                if (this.m_consumables[i].GetData() == data)
                {
                    return true;
                }
            }

            return false;
        }

        public bool HasRemainingInstantTraining()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData().IsInstantTraining())
                {
                    return true;
                }
            }

            return false;
        }

        public LogicConsumable GetDefenseLootConsumable()
        {
            if (this.m_level.GetState() == 1)
            {
                for (int i = 0; i < this.m_consumables.Size(); i++)
                {
                    LogicConsumableData data = this.m_consumables[i].GetData();

                    if (data.GetBoostDefenseLootPercentage() >= 1 && data.GetVillageType() == this.m_level.GetVillageType())
                    {
                        return this.m_consumables[i];
                    }
                }
            }

            return null;
        }

        public LogicConsumableData GetBoostDefenseLootData()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData().GetBoostDefenseLootPercentage() >= 1)
                {
                    return this.m_consumables[i].GetData();
                }
            }

            return null;
        }

        public int GetRemainingBoostUpgradeSeconds()
        {
            return this.GetUpgradeBoost()?.GetTimeRemaining(this.m_level) ?? 0;
        }

        public int GetRemainingBoostUpgradeMS()
        {
            return this.GetUpgradeBoost()?.GetTimeRemainingMS(this.m_level) ?? 0;
        }

        public int GetBoostUpgradeMultiplier()
        {
            return this.GetUpgradeBoost()?.GetData().GetBoostMultiplier() ?? 1;
        }

        public int GetRemainingBoostResearchSeconds()
        {
            return this.GetResearchBoost()?.GetTimeRemaining(this.m_level) ?? 0;
        }

        public int GetRemainingBoostResearchMS()
        {
            return this.GetResearchBoost()?.GetTimeRemainingMS(this.m_level) ?? 0;
        }

        public int GetBoostResearchMultiplier()
        {
            return this.GetResearchBoost()?.GetData().GetBoostMultiplier() ?? 1;
        }

        private LogicConsumable GetUpgradeBoost()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData().IsBoostUpgradeSpeed() && this.m_consumables[i].GetTimeRemaining(this.m_level) > 0)
                {
                    return this.m_consumables[i];
                }
            }

            return null;
        }

        private LogicConsumable GetResearchBoost()
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData().IsBoostResearchSpeed() && this.m_consumables[i].GetTimeRemaining(this.m_level) > 0)
                {
                    return this.m_consumables[i];
                }
            }

            return null;
        }

        public void LoadingFinished()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            int attackCount = playerAvatar.GetVariableByName("ConsumablesAttackCount");
            // Attacks without the loot bonus.
            int warAttackCount = playerAvatar.GetVariableById(LogicConsumableManager.WAR_ATTACK_COUNT_VARIABLE);
            bool clanCastleUsed = playerAvatar.GetVariableById(LogicConsumableManager.CLAN_CASTLE_UNITS_DEPLOYED_VARIABLE) != 0;
            LogicConsumable lootBoost = null;

            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                LogicConsumable consumable = this.m_consumables[i];

                if (consumable == null)
                {
                    continue;
                }

                consumable.UpdateActivationData(this.m_level);

                int count = attackCount;

                if (consumable.GetData().GetBoostLootPercentage() >= 1)
                {
                    lootBoost ??= consumable;
                    count = consumable == lootBoost ? attackCount - LogicMath.Clamp(warAttackCount, 0, attackCount) : 0;
                }

                count = LogicMath.Min(count, consumable.GetBattlesRemaining());

                for (int j = 0; j < count; j++)
                {
                    consumable.IncreaseBattleCount();
                }

                if (clanCastleUsed)
                {
                    if (attackCount != 0 && this.GetCCRefillRemainingTime() <= 0)
                    {
                        consumable.AutoFillCCUsed(playerAvatar);
                    }

                    consumable.GetAutoFillCCUnitsAtActivation().Clear();
                }
            }

            if (attackCount != 0)
            {
                playerAvatar.SetVariableByName("ConsumablesAttackCount", 0);
            }

            if (warAttackCount != 0)
            {
                playerAvatar.SetVariableById(LogicConsumableManager.WAR_ATTACK_COUNT_VARIABLE, 0);
            }

            if (clanCastleUsed)
            {
                playerAvatar.SetVariableById(LogicConsumableManager.CLAN_CASTLE_UNITS_DEPLOYED_VARIABLE, 0);
            }
        }

        public void Tick()
        {
            for (int i = this.m_consumables.Size() - 1; i >= 0; i--)
            {
                LogicConsumable consumable = this.m_consumables[i];

                if (consumable != null)
                {
                    consumable.Tick(this.m_level);

                    if (!consumable.IsActive())
                    {
                        this.m_consumables.Remove(i);
                    }
                }
            }
        }

        internal int GetMaxFastForwardTime()
        {
            int limit = -1;

            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                int seconds = this.m_consumables[i]?.GetTimeRemaining(this.m_level) ?? 0;

                if (seconds > 0 && (limit < 0 || seconds < limit))
                {
                    limit = seconds;
                }
            }

            return limit;
        }

        public void FastForwardTime(int secs)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i]?.FastForwardTime(secs, this.m_level);
            }
        }

        public void ActivateConsumables()
        {
            if (this.m_level.GetState() != 1)
                return;

            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i]?.IsActive() == false)
                {
                    this.m_consumables[i].Activate(this.m_level);
                }
            }
        }
    }
}
