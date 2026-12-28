namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Dresses a hero, pet or unit in another skin.</summary>
    public sealed class LogicChangeCharacterSkinCommand : LogicCommand
    {
        private LogicSkinData m_skinData;
        private LogicCharacterData m_characterData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_skinData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN) as LogicSkinData;
            this.m_characterData = ByteStreamHelper.ReadDataReference(stream) as LogicCharacterData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_skinData);
            ByteStreamHelper.WriteDataReference(encoder, this.m_characterData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CHANGE_CHARACTER_SKIN;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicChangeCharacterSkinCommand::execute (0x100848D44)
            if (this.m_characterData == null || this.m_skinData == null)
            {
                return -1;
            }

            if (this.m_skinData.GetCharacter() != this.m_characterData)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -3;
            }

            if (!level.HasSkin(this.m_skinData))
            {
                return -4;
            }

            if (playerAvatar.GetSkin(this.m_characterData) == this.m_skinData)
            {
                return -5;
            }

            playerAvatar.SetSkin(this.m_characterData, this.m_skinData);
            playerAvatar.GetChangeListener().CommodityCountChanged(111, this.m_characterData, this.m_skinData.GetGlobalID());
            return 0;
        }
    }
}
