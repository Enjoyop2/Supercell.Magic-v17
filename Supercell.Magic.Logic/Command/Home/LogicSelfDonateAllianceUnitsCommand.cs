namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSelfDonateAllianceUnitsCommand : LogicCommand
    {
        private bool m_useDiamonds;
        private const int MAX_REQUIRED_UNITS = 128;

        private readonly LogicArrayList<LogicDataSlot> m_requiredUnits;

        public LogicSelfDonateAllianceUnitsCommand()
        {
            this.m_requiredUnits = new LogicArrayList<LogicDataSlot>();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_useDiamonds = stream.ReadBoolean();

            this.m_requiredUnits.Clear();
            int count = stream.ReadVInt();

            if (count > (long) (stream.GetLength() - stream.GetOffset()) * 8)
            {
                Debugger.Error("Too many items in array decode, var:m_requiredUnits");
            }

            for (int i = 0; i < count; i++)
            {
                if (stream.ReadBoolean())
                {
                    LogicDataSlot slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    this.m_requiredUnits.Add(slot);
                }
                else
                {
                    this.m_requiredUnits.Add(null);
                }
            }
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteBoolean(this.m_useDiamonds);

            encoder.WriteVInt(this.m_requiredUnits.Size());

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                encoder.WriteBoolean(this.m_requiredUnits[i] != null);
                this.m_requiredUnits[i]?.Encode(encoder);
            }
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELF_DONATE_ALLIANCE_UNITS;
        }

        public override int Execute(LogicLevel level)
        {
            if (!LogicDataTables.GetGlobals().EnableRequiredTroopRequest() && this.m_requiredUnits.Size() > 0)
            {
                return -2;
            }

            int result = LogicGamePlayUtil.CheckRequiredUnits(level, this.m_requiredUnits, LogicSelfDonateAllianceUnitsCommand.MAX_REQUIRED_UNITS);

            if (result != 0)
            {
                return result;
            }

            LogicBuilding allianceCastle = level.GetGameObjectManagerAt(0).GetAllianceCastle();

            if (allianceCastle == null)
            {
                return -1;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (this.m_requiredUnits.Size() > homeOwnerAvatar.GetAllianceCastleTotalCapacity())
            {
                return -3;
            }

            LogicConsumableManager consumableManager = level.GetConsumableManager();
            LogicResourceData capitalRewardData = LogicDataTables.GetCapitalRewardData();
            int capitalRewardCount = homeOwnerAvatar.GetResourceCount(capitalRewardData);
            LogicClientAvatar player = level.GetPlayerAvatar();
            if (this.m_useDiamonds)
            {
                if (!level.IsInHomeState())
                    return -9;
                if (!level.GetLiveGlobalManager().IsOneGemSelfDonateEnabled())
                    return -10;
                if (player == null)
                    return -11;
                if (level.GetSeasonPassManager().GetEventId() == 0 || !level.GetSeasonPassManager().HasPass() || player.GetVariableById(40) == 0)
                    return -12;
            }

            bool free = consumableManager.GetCCRefillRemainingTime() > 0 || consumableManager.HasAutoFillCCBattlesRemaining();
            int cost = 0;

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                if (!free)
                {
                    cost += (this.m_useDiamonds ? 1 : ((LogicCombatItemData) this.m_requiredUnits[i].GetData()).GetDonateCost()) * this.m_requiredUnits[i].GetCount();

                    if (cost > (this.m_useDiamonds ? player.GetDiamonds() : capitalRewardCount))
                    {
                        return this.m_useDiamonds ? -13 : -8;
                    }
                }
            }

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                LogicCombatItemData data = (LogicCombatItemData) this.m_requiredUnits[i].GetData();
                int count = this.m_requiredUnits[i].GetCount();
                int upgradeLevel = data.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel());

                for (int j = 0; j < count; j++)
                {
                    if (homeOwnerAvatar.GetAllianceCastleFreeCapacity(data.GetCombatItemType()) >= data.GetHousingSpace())
                    {
                        homeOwnerAvatar.AddAllianceUnit(data, upgradeLevel);
                        homeOwnerAvatar.GetChangeListener().AllianceUnitSelfDonated(data, upgradeLevel);
                    }
                }

                homeOwnerAvatar.GetChangeListener().AllianceUnitsSelfDonationPaid(capitalRewardData, capitalRewardCount, data, upgradeLevel, count);
                capitalRewardCount -= data.GetDonateCost() * count;
            }

            if (consumableManager.GetCCRefillRemaining() > 0)
            {
                consumableManager.IncreasedCCRefilled(1);
            }

            level.GetComponentManagerById(0).AddAvatarAllianceUnitsToCastle();

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                if (this.m_requiredUnits[i].GetData() is LogicCharacterData characterData)
                {
                    for (int j = 0; j < this.m_requiredUnits[i].GetCount(); j++)
                    {
                        allianceCastle.GetListener()?.ExtraCharacterReceivedFromAlliance(characterData, characterData.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel()));
                    }
                }
            }

            if (this.m_useDiamonds)
            {
                player.UseDiamonds(cost);
                player.GetChangeListener().DiamondPurchaseMade(36, 0, 0, cost, level.GetVillageType());
            }
            else
            {
                homeOwnerAvatar.CommodityCountChangeHelper(0, capitalRewardData, -cost);
            }

            LogicArrayList<LogicDataSlot> reinforcements = new LogicArrayList<LogicDataSlot>();
            LogicArrayList<LogicUnitSlot> allianceUnits = homeOwnerAvatar.GetAllianceUnits();

            for (int i = 0; i < allianceUnits.Size(); i++)
            {
                if (allianceUnits[i].GetCount() >= 1)
                {
                    LogicDataSlot.AddCount(reinforcements, allianceUnits[i].GetData(), allianceUnits[i].GetCount());
                }
            }

            level.SetRequiredReinforcements(reinforcements);

            if (level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                level.ApplyRequiredReinforcementsToActiveLoadout();
            }

            return 0;
        }
    }
}
