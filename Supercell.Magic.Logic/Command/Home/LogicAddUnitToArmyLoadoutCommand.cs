namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>Puts units into an army. The units of the active army are ready at once.</summary>
    public sealed class LogicAddUnitToArmyLoadoutCommand : LogicCommand
    {
        private LogicCombatItemData m_data;
        private int m_count;
        private int m_loadoutIndex;
        private int m_slotType;
        private int m_loadoutType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_data = ByteStreamHelper.ReadDataReference(stream) as LogicCombatItemData;
            this.m_count = stream.ReadVInt();
            this.m_loadoutIndex = stream.ReadVInt();
            this.m_slotType = stream.ReadVInt();
            this.m_loadoutType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_count);
            encoder.WriteVInt(this.m_loadoutIndex);
            encoder.WriteVInt(this.m_slotType);
            encoder.WriteVInt(this.m_loadoutType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.ADD_UNIT_TO_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicAddUnitToArmyLoadoutCommand::execute (0x100813644)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (this.m_slotType == LogicArmySlotType.COUNT)
            {
                return -3;
            }

            if (!LogicArmySlotType.IsUnit(this.m_slotType))
            {
                return -4;
            }

            if (this.m_data == null)
            {
                return -5;
            }

            if (!LogicArmySlotType.IsCombatItemAllowed(this.m_slotType, this.m_data))
            {
                return -6;
            }

            if (this.m_count < 1)
            {
                return -7;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);

            if (loadout.GetCanAddItemCount(this.m_slotType, this.m_data, level) < this.m_count)
            {
                return -10;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
            int maxDonationLevel = this.m_data.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel());
            int slotIndex = loadout.GetItemIndex(this.m_slotType, this.m_data);

            if (slotIndex != -1)
            {
                loadout.TryChangeCount(this.m_slotType, slotIndex, this.m_count);
            }
            else
            {
                loadout.TryAddSlot(LogicArmySlot.TryCreate(this.m_slotType, this.m_data, this.m_count, maxDonationLevel));
            }

            bool clanCastle = this.m_slotType == LogicArmySlotType.CLAN_CASTLE;

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                if (clanCastle)
                {
                    level.SetRequiredReinforcementsFromLoadout(loadout);
                    level.ApplyRequiredReinforcementsToActiveLoadout();
                }
                else
                {
                    level.ApplyActiveArmyLoadoutToUnits(this.m_data.GetProductionQueueType());
                }
            }
            else if (this.m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
            {
                if (clanCastle)
                {
                    for (int i = 0; i < this.m_count; i++)
                    {
                        homeOwnerAvatar.AddFriendlyAllianceUnit(this.m_data, maxDonationLevel);
                    }
                }
                else
                {
                    level.ApplyFriendlyArmyLoadoutToUnits();
                }
            }

            return 0;
        }
    }
}
