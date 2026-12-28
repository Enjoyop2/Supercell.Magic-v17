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

    /// <summary>The player fills the Clan Castle for raid medals.</summary>
    public sealed class LogicSelfDonateAllianceUnitsCommand : LogicCommand
    {
        private const int MAX_REQUIRED_UNITS = 128;

        private readonly LogicArrayList<LogicDataSlot> m_requiredUnits;

        public LogicSelfDonateAllianceUnitsCommand()
        {
            this.m_requiredUnits = new LogicArrayList<LogicDataSlot>();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            int count = stream.ReadVInt();

            if (count > LogicSelfDonateAllianceUnitsCommand.MAX_REQUIRED_UNITS)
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
            // v17.360.13 LogicSelfDonateAllianceUnitsCommand::execute (0x1008DB398)
            if (!LogicDataTables.GetGlobals().EnableRequiredTroopRequest() && this.m_requiredUnits.Size() > 0)
            {
                return -2;
            }

            int result = this.CheckRequiredUnits(level);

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
            int cost = 0;

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                // A treat fills the castle for free.
                if (consumableManager.GetCCRefillRemainingTime() <= 0)
                {
                    cost += ((LogicCombatItemData) this.m_requiredUnits[i].GetData()).GetDonateCost() * this.m_requiredUnits[i].GetCount();

                    if (cost > capitalRewardCount)
                    {
                        return -8;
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
                        homeOwnerAvatar.GetChangeListener().Slot312(data, upgradeLevel);
                    }
                }

                homeOwnerAvatar.GetChangeListener().Slot1136(capitalRewardData, capitalRewardCount, data, upgradeLevel, count);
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

            homeOwnerAvatar.CommodityCountChangeHelper(0, capitalRewardData, -cost);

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

        private int CheckRequiredUnits(LogicLevel level)
        {
            // v17.360.13 LogicSelfDonateAllianceUnitsCommand::checkRequiredUnits (0x1008DB72C)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            int[] housingSpace = new int[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE + 1];

            for (int i = 0; i < this.m_requiredUnits.Size(); i++)
            {
                if (this.m_requiredUnits[i] == null)
                {
                    return -10;
                }

                if (!(this.m_requiredUnits[i].GetData() is LogicCombatItemData data))
                {
                    return -3;
                }

                if (!data.CanBeDonated())
                {
                    return -4;
                }

                if (this.m_requiredUnits[i].GetCount() < 0 || this.m_requiredUnits[i].GetCount() > playerAvatar.GetAllianceCastleTotalCapacity(0))
                {
                    return -6;
                }

                if (data.DisallowDonation(0, playerAvatar.GetAllianceCastleLevel()))
                {
                    return -7;
                }

                housingSpace[data.GetCombatItemType()] += data.GetHousingSpace() * this.m_requiredUnits[i].GetCount();
            }

            return housingSpace[LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER] > playerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER) ||
                   housingSpace[LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL] > playerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SPELL) ||
                   housingSpace[LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE] > playerAvatar.GetAllianceCastleFreeCapacity(LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE)
                ? -5
                : 0;
        }
    }
}
