namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    /// <summary>v17.360.13 LogicConsumableManager: the helpers that the player uses now.</summary>
    public class LogicConsumableManager
    {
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

        /// <summary>A second consumable of the same kind makes the running one last longer.</summary>
        public void AddConsumable(LogicConsumableData data)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                if (this.m_consumables[i].GetData() == data)
                {
                    this.m_consumables[i].UpdateDeactivationCriteria(this.m_level);
                    return;
                }
            }

            this.m_consumables.Add(new LogicConsumable(data, this.m_level));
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
                if (this.m_consumables[i].GetData().IsBoostUpgradeSpeed())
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
                if (this.m_consumables[i].GetData().IsBoostResearchSpeed())
                {
                    return this.m_consumables[i];
                }
            }

            return null;
        }

        /// <summary>Counts the attacks that the player made since the last visit to the home.</summary>
        public void LoadingFinished()
        {
            if (this.m_level.GetState() != 1)
            {
                return;
            }

            int attackCount = this.m_level.GetPlayerAvatar().GetVariableByName("ConsumablesAttackCount");

            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i]?.UpdateActivationData(this.m_level);

                for (int j = 0; j < attackCount; j++)
                {
                    this.m_consumables[i]?.IncreaseBattleCount();
                }
            }

            if (attackCount != 0)
            {
                this.m_level.GetPlayerAvatar().SetVariableByName("ConsumablesAttackCount", 0);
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

        public void FastForwardTime(int secs)
        {
            for (int i = 0; i < this.m_consumables.Size(); i++)
            {
                this.m_consumables[i]?.FastForwardTime(secs, this.m_level);
            }
        }
    }
}
