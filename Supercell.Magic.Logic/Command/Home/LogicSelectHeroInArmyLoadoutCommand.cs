namespace Supercell.Magic.Logic.Command.Home
{
    using LogicArmySlotType = Supercell.Magic.Logic.Unit.LogicArmySlotType;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSelectHeroInArmyLoadoutCommand : LogicCommand
    {
        private int m_loadoutIndex;
        private LogicHeroData m_heroData;
        private int m_heroSlotIndex;
        private int m_loadoutType;

        public LogicSelectHeroInArmyLoadoutCommand()
        {
        }

        public LogicSelectHeroInArmyLoadoutCommand(LogicHeroData heroData, int heroSlotIndex, int loadoutType, int loadoutIndex)
        {
            this.m_heroData = heroData;
            this.m_heroSlotIndex = heroSlotIndex;
            this.m_loadoutType = loadoutType;
            this.m_loadoutIndex = loadoutIndex;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_heroSlotIndex = stream.ReadVInt();
            this.m_loadoutIndex = stream.ReadVInt();
            this.m_heroData = (LogicHeroData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO);
            this.m_loadoutType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_heroSlotIndex);
            encoder.WriteVInt(this.m_loadoutIndex);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteVInt(this.m_loadoutType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_HERO_IN_ARMY_LOADOUT;
        }

        public override int Execute(LogicLevel level)
        {
            if (!level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                return -1;
            }

            if (this.m_heroSlotIndex < 0)
            {
                return -3;
            }

            LogicBuilding heroTavern = level.GetGameObjectManager().GetHeroTavern();

            if (heroTavern == null)
            {
                return -4;
            }

            if (this.m_heroSlotIndex >= heroTavern.GetHeroTavernComponent().GetNumHeroSlots())
            {
                return -5;
            }

            if (this.m_heroData == null)
            {
                return -6;
            }

            if (this.m_heroData.GetVillageType() != 0)
            {
                return -7;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar.GetHeroState(this.m_heroData) == 0)
            {
                return -9;
            }

            LogicArmyLoadout loadout = level.GetArmyLoadout(this.m_loadoutType, this.m_loadoutIndex);
            int currentIndex = loadout.GetItemIndex(LogicArmySlotType.HERO, this.m_heroData);

            if (currentIndex == this.m_heroSlotIndex)
            {
                return 0;
            }

            loadout.TryInsertEmptyHeroSlots(this.m_heroSlotIndex);

            if (currentIndex != -1)
            {
                loadout.SwapSlots(LogicArmySlotType.HERO, currentIndex, this.m_heroSlotIndex);
            }
            else
            {
                LogicArrayList<LogicData> items = new LogicArrayList<LogicData>();
                LogicPetData pet = homeOwnerAvatar.GetPet(this.m_heroData, false);

                if (pet != null && (pet.IsSecondaryTroop() || pet.IsDeprecated() || pet.IsEnableByCalendar() ||
                                    pet.GetVillageType() != this.m_heroData.GetVillageType()))
                {
                    pet = null;
                }

                homeOwnerAvatar.AddEquippedCharacterItems(this.m_heroData, items);

                for (int i = 0; i < loadout.GetSlotsCount(LogicArmySlotType.HERO); i++)
                {
                    if (i != this.m_heroSlotIndex && loadout.GetHeroSlotAt(i).GetPetData() == pet)
                    {
                        pet = null;
                    }
                }

                if (!loadout.GetHeroSlotAt(this.m_heroSlotIndex).TrySetHeroData(this.m_heroData, pet, items, homeOwnerAvatar.GetHeroMode(this.m_heroData)))
                {
                    return -10;
                }
            }

            if (this.m_loadoutType == LogicArmyLoadout.TYPE_ACTIVE)
            {
                level.ApplyActiveArmyLoadoutToHeroes(false);
            }

            return 0;
        }
    }
}
