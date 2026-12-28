namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Selects the hero that fights in the Builder Base.</summary>
    public sealed class LogicChangeHeroSelectedCommand : LogicCommand
    {
        private LogicHeroData m_heroData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_HERO_SELECTED;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicChangeHeroSelectedCommand::execute (0x100849E04)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_heroData != null)
            {
                if (playerAvatar.GetHeroState(this.m_heroData) == 0)
                {
                    return -1;
                }

                if (this.m_heroData.GetVillageType() != 1)
                {
                    return -2;
                }
            }

            playerAvatar.SetSelectedBuilderBaseHero(this.m_heroData);
            level.GetGameListener().OnHeroSelectionChanged(this.m_heroData, 0);
            return 0;
        }
    }
}
