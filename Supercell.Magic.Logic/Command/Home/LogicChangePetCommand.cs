namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Gives a pet to a hero, or takes the pet away.</summary>
    public sealed class LogicChangePetCommand : LogicCommand
    {
        private LogicPetData m_petData;
        private LogicHeroData m_heroData;

        public LogicChangePetCommand()
        {
        }

        internal LogicChangePetCommand(LogicHeroData hero, LogicPetData pet)
        {
            this.m_heroData = hero;
            this.m_petData = pet;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_petData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.PET) as LogicPetData;
            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_petData);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_PET;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicChangePetCommand::execute (0x10084ADF8)
            if (this.m_heroData == null)
            {
                return -1;
            }

            if (level.GetGameObjectManagerAt(0).GetPetShop() == null)
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar.GetHeroState(this.m_heroData) == 0)
            {
                return -8;
            }

            if (playerAvatar.GetPet(this.m_heroData, false) == this.m_petData)
            {
                return -4;
            }

            if (this.m_petData != null)
            {
                if (this.m_petData.IsSecondaryTroop() || this.m_petData.IsDeprecated() || this.m_petData.IsEnableByCalendar())
                {
                    return -2;
                }

                if (playerAvatar.GetPetShopLevel() < this.m_petData.GetRequiredLaboratoryLevel(0))
                {
                    return -5;
                }

                if (this.m_petData.GetVillageType() != this.m_heroData.GetVillageType())
                {
                    return -6;
                }

                for (LogicHeroData hero = playerAvatar.GetHeroForPet(this.m_petData); hero != null; hero = playerAvatar.GetHeroForPet(this.m_petData))
                {
                    playerAvatar.SetPet(hero, 0);
                    playerAvatar.GetChangeListener().CommodityCountChanged(112, hero, 0);
                }
            }

            int petId = this.m_petData?.GetGlobalID() ?? 0;

            playerAvatar.SetPet(this.m_heroData, petId);
            playerAvatar.GetChangeListener().CommodityCountChanged(112, this.m_heroData, petId);
            level.GetGameListener().OnPetChanged(this.m_heroData, this.m_petData);
            return 0;
        }
    }
}
