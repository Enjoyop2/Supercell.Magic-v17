namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Lets a hero wear its chosen skins at random, or always the same one.</summary>
    public sealed class LogicSetRandomSkinsModeCommand : LogicCommand
    {
        private LogicHeroData m_heroData;
        private bool m_enabled;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
            this.m_enabled = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteBoolean(this.m_enabled);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_RANDOM_SKINS_MODE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetRandomSkinsModeCommand::execute (0x1008FD214)
            if (this.m_heroData == null)
            {
                return -1;
            }

            if (this.m_heroData.GetDefaultSkin() == null)
            {
                return -2;
            }

            level.ToggleSelectRandomSkinsMode(this.m_heroData, this.m_enabled);
            return 0;
        }
    }
}
