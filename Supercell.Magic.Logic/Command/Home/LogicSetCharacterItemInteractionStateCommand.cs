namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSetCharacterItemInteractionStateCommand : LogicCommand
    {
        private int m_state;
        private LogicCharacterItemData m_itemData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_state = stream.ReadVInt();
            this.m_itemData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM) as LogicCharacterItemData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_state);
            ByteStreamHelper.WriteDataReference(encoder, this.m_itemData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_CHARACTER_ITEM_INTERACTION_STATE;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_itemData == null)
            {
                return -1;
            }

            if (this.m_state < 0 || this.m_state > 2)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -3;
            }

            int previousState = playerAvatar.GetCharacterItemInteractionState(this.m_itemData);

            if (previousState == this.m_state)
            {
                return -4;
            }

            playerAvatar.SetCharacterItemInteractionState(this.m_itemData, this.m_state);
            playerAvatar.GetChangeListener().CommodityCountChanged(4, this.m_itemData, this.m_state);

            if (previousState == 0)
            {
                playerAvatar.GetChangeListener().CharacterItemSeen(this.m_itemData);
                level.GetGameListener().CharacterItemSeen(this.m_itemData);
                var queen = LogicDataTables.GetHeroByName("Archer Queen", null);
                if (LogicSelectSkinInteractionStateCommand.CanSelect(playerAvatar, queen, this.m_itemData))
                    playerAvatar.SetVariableById(173, this.m_itemData.GetGlobalID());
            }

            if (this.m_state == 2)
            {
                playerAvatar.GetChangeListener().CharacterItemInteracted(this.m_itemData);
                level.GetGameListener().OnCharacterItemInteracted(this.m_itemData);
            }

            return 0;
        }
    }
}
