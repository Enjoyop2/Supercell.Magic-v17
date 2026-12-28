namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Changes the mode of a hero in the village.</summary>
    public sealed class LogicSetHeroModeHomeCommand : LogicCommand
    {
        private int m_mode;
        private LogicHeroData m_heroData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_mode = stream.ReadVInt();
            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_mode);
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_HERO_MODE_HOME;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetHeroModeHomeCommand::execute (0x1008EFD48)
            if (this.m_heroData == null)
            {
                return -1;
            }

            if (!this.m_heroData.HasHasAltMode())
            {
                return -2;
            }

            if (this.m_mode < 0 || this.m_mode > 1)
            {
                return -3;
            }

            LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

            if (homeOwnerAvatar.GetHeroMode(this.m_heroData) == this.m_mode)
            {
                return -4;
            }

            homeOwnerAvatar.SetHeroMode(this.m_heroData, this.m_mode);
            homeOwnerAvatar.GetChangeListener().CommodityCountChanged(3, this.m_heroData, this.m_mode);
            level.GetGameListener().OnHeroModeChanged(this.m_heroData, this.m_mode);
            return 0;
        }
    }
}
