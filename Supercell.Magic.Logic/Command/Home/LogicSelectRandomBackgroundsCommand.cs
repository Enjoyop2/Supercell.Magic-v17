namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSelectRandomBackgroundsCommand : LogicCommand
    {
        private LogicArrayList<LogicVillageBackgroundData> m_backgrounds;
        private int m_homeType;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_backgrounds = null;
            if (stream.ReadBoolean())
            {
                this.m_backgrounds = new LogicArrayList<LogicVillageBackgroundData>();

                for (int count = stream.ReadVInt(); count > 0; count--)
                {
                    this.m_backgrounds.Add(ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND) as LogicVillageBackgroundData);
                }
            }

            this.m_homeType = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_backgrounds != null);

            if (this.m_backgrounds != null)
            {
                encoder.WriteVInt(this.m_backgrounds.Size());

                for (int i = 0; i < this.m_backgrounds.Size(); i++)
                {
                    ByteStreamHelper.WriteDataReference(encoder, this.m_backgrounds[i]);
                }
            }

            encoder.WriteVInt(this.m_homeType);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_RANDOM_BACKGROUNDS;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            if (!level.GetSelectedBackgroundRandomMode(this.m_homeType))
            {
                return -4;
            }

            level.RemoveSelectedRandomBackgroundForHomeType(this.m_homeType);

            for (int i = 0; this.m_backgrounds != null && i < this.m_backgrounds.Size(); i++)
            {
                if (this.m_backgrounds[i] != null && this.m_backgrounds[i].GetHomeType() == this.m_homeType)
                {
                    level.AddSelectedRandomBackground(this.m_backgrounds[i]);
                }
            }

            level.RefreshVillagesRandomBackgrounds(playerAvatar);
            return 0;
        }
    }
}
