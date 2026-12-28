namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>Takes units out of a slot of an army.</summary>
    public sealed class LogicRemoveUnitFromArmyLoadoutCommand : LogicCommand
    {
        private int m_count;
        private int m_slotType;
        private int m_loadoutType;
        private int m_loadoutIndex;
        private int m_slotIndex;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_count = stream.ReadVInt();
            this.m_slotType = stream.ReadVInt();
            this.m_loadoutType = stream.ReadVInt();
            this.m_loadoutIndex = stream.ReadVInt();
            this.m_slotIndex = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_count);
            encoder.WriteVInt(this.m_slotType);
            encoder.WriteVInt(this.m_loadoutType);
            encoder.WriteVInt(this.m_loadoutIndex);
            encoder.WriteVInt(this.m_slotIndex);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.REMOVE_UNIT_FROM_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicRemoveUnitFromArmyLoadoutCommand::execute (0x1008B1788)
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

            if (this.m_slotIndex < 0)
            {
                return -5;
            }

            if (this.m_count < 1)
            {
                return -6;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);

            if (this.m_slotIndex >= loadout.GetSlotsCount(this.m_slotType))
            {
                return -7;
            }

            LogicArmySlot slot = loadout.GetSlotAt(this.m_slotType, this.m_slotIndex);
            LogicCombatItemData data = slot.GetCombatItemData();

            if (slot.GetCount() < 1)
            {
                return -8;
            }

            if (data == null)
            {
                return -9;
            }

            loadout.TryChangeCount(this.m_slotType, this.m_slotIndex, -LogicMath.Min(slot.GetCount(), this.m_count));

            bool clanCastle = this.m_slotType == LogicArmySlotType.CLAN_CASTLE;

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                if (clanCastle)
                {
                    level.SetRequiredReinforcementsFromLoadout(loadout);
                }
                else
                {
                    level.ApplyActiveArmyLoadoutToUnits(data.GetProductionQueueType());
                }
            }
            else if (this.m_loadoutType == LogicArmyLoadout.TYPE_FRIENDLY)
            {
                if (clanCastle)
                {
                    LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();
                    homeOwnerAvatar.RemoveFriendlyAllianceUnits(data, data.GetMaxDonationLevel(homeOwnerAvatar.GetAllianceCastleLevel()), this.m_count);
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
