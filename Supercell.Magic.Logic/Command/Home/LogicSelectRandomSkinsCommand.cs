namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>Chooses the skins that a hero wears at random.</summary>
    public sealed class LogicSelectRandomSkinsCommand : LogicCommand
    {
        private const int MAX_ITEMS = 50;

        private LogicArrayList<LogicSkinData> m_skins;
        private LogicHeroData m_heroData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            if (stream.ReadBoolean())
            {
                this.m_skins = new LogicArrayList<LogicSkinData>();

                for (int i = 0, size = LogicMath.Min(stream.ReadVInt(), LogicSelectRandomSkinsCommand.MAX_ITEMS); i < size; i++)
                {
                    this.m_skins.Add(ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN) as LogicSkinData);
                }
            }

            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_skins != null);

            if (this.m_skins != null)
            {
                encoder.WriteVInt(this.m_skins.Size());

                for (int i = 0; i < this.m_skins.Size(); i++)
                {
                    ByteStreamHelper.WriteDataReference(encoder, this.m_skins[i]);
                }
            }

            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_RANDOM_SKINS;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSelectRandomSkinsCommand::execute (0x1008D6BB8)
            if (this.m_heroData == null)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -2;
            }

            if (!level.GetSelectRandomSkinsMode(this.m_heroData))
            {
                return -3;
            }

            level.RemoveSelectedRandomSkinsForHero(this.m_heroData);

            for (int i = 0; this.m_skins != null && i < this.m_skins.Size(); i++)
            {
                if (this.m_skins[i] != null && this.m_skins[i].GetCharacter() == this.m_heroData)
                {
                    level.AddSelectedSkin(this.m_skins[i]);
                }
            }

            level.RefreshHeroesRandomSkins(playerAvatar);
            return 0;
        }
    }
}
