namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;

    /// <summary>Gives a hero in an army a pet, or takes the pet away.</summary>
    public sealed class LogicSelectPetInArmyLoadoutCommand : LogicCommand
    {
        private int m_loadoutIndex;
        private LogicPetData m_petData;
        private int m_heroSlotIndex;
        private int m_loadoutType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_loadoutIndex = stream.ReadVInt();
            this.m_petData = (LogicPetData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.PET);
            this.m_heroSlotIndex = stream.ReadVInt();
            this.m_loadoutType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_loadoutIndex);
            ByteStreamHelper.WriteDataReference(encoder, this.m_petData);
            encoder.WriteVInt(this.m_heroSlotIndex);
            encoder.WriteVInt(this.m_loadoutType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_PET_IN_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSelectPetInArmyLoadoutCommand::execute (0x1008D44B0)
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (level.GetGameObjectManagerAt(0).GetPetShop() == null)
            {
                return -3;
            }

            if (this.m_heroSlotIndex < 0)
            {
                return -4;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);
            int slotsCount = loadout.GetSlotsCount(LogicArmySlotType.HERO);

            if (this.m_heroSlotIndex >= slotsCount)
            {
                return -5;
            }

            LogicHeroArmySlot heroSlot = loadout.GetHeroSlotAt(this.m_heroSlotIndex);

            if (this.m_petData == heroSlot.GetPetData())
            {
                return 0;
            }

            if (this.m_petData != null)
            {
                if (this.m_petData.IsSecondaryTroop() || this.m_petData.IsDeprecated() || this.m_petData.IsEnableByCalendar())
                {
                    return -6;
                }

                if (this.m_petData.GetVillageType() != 0)
                {
                    return -7;
                }

                if (level.GetHomeOwnerAvatar().GetPetShopLevel() < this.m_petData.GetRequiredLaboratoryLevel(0))
                {
                    return -9;
                }
            }

            for (int i = 0; i < slotsCount; i++)
            {
                LogicHeroArmySlot slot = loadout.GetHeroSlotAt(i);

                if (slot.GetPetData() == this.m_petData && !slot.TrySetPetData(null))
                {
                    return -10;
                }
            }

            if (!heroSlot.TrySetPetData(this.m_petData))
            {
                return -11;
            }

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                level.ApplyActiveArmyLoadoutToHeroes(false);
            }

            return 0;
        }
    }
}
