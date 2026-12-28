namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Avatar.Change;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A hero wears an item in place of the one that is there.</summary>
    public sealed class LogicEquipCharacterItemCommand : LogicCommand
    {
        private int m_slot;
        private LogicCharacterItemData m_itemData;
        private LogicCharacterData m_characterData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_slot = stream.ReadVInt();
            this.m_itemData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM) as LogicCharacterItemData;
            this.m_characterData = ByteStreamHelper.ReadDataReference(stream) as LogicCharacterData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_slot);
            ByteStreamHelper.WriteDataReference(encoder, this.m_itemData);
            ByteStreamHelper.WriteDataReference(encoder, this.m_characterData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.EQUIP_CHARACTER_ITEM;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicEquipCharacterItemCommand::execute (0x10087926C)
            if (this.m_characterData == null)
            {
                return -1;
            }

            if (this.m_itemData == null)
            {
                return -2;
            }

            if (this.m_slot < 0 || this.m_slot >= this.m_characterData.GetItemSlotCount())
            {
                return -3;
            }

            if (!this.m_itemData.IsAllowedForCharacter(this.m_characterData))
            {
                return -4;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -5;
            }

            if (!playerAvatar.IsCharacterItemUnlocked(this.m_itemData))
            {
                return -6;
            }

            if (this.m_characterData is LogicHeroData heroData && playerAvatar.GetHeroState(heroData) == 0)
            {
                return -7;
            }

            int requiredLevel = this.m_itemData.GetRequiredCharacterLevel(playerAvatar.GetCharacterItemUpgradeLevel(this.m_itemData));

            if (playerAvatar.GetUnitUpgradeLevel(this.m_characterData) < requiredLevel - 1)
            {
                return -8;
            }

            if (playerAvatar.IsCharacterItemEquipped(this.m_itemData))
            {
                return -9;
            }

            LogicAvatarChangeListener changeListener = playerAvatar.GetChangeListener();
            LogicCharacterItemData previousItem = playerAvatar.GetEquippedCharacterItemInSlot(this.m_characterData, this.m_slot);

            if (previousItem != null)
            {
                playerAvatar.SetCharacterItemEquippedCharacter(previousItem, null);
                playerAvatar.SetCharacterItemEquippedSlot(previousItem, -1);
                changeListener.CommodityCountChanged(2, previousItem, 0);
                changeListener.CommodityCountChanged(3, previousItem, -1);
                changeListener.Slot1168(this.m_characterData, previousItem, this.m_slot);
                level.GetGameListener().Slot2120(this.m_characterData, previousItem, this.m_slot);
            }

            playerAvatar.SetCharacterItemEquippedCharacter(this.m_itemData, this.m_characterData);
            playerAvatar.SetCharacterItemEquippedSlot(this.m_itemData, this.m_slot);
            changeListener.CommodityCountChanged(2, this.m_itemData, this.m_characterData.GetGlobalID());
            changeListener.CommodityCountChanged(3, this.m_itemData, this.m_slot);
            changeListener.Slot1160(this.m_characterData, this.m_itemData, this.m_slot);
            level.GetGameListener().OnCharacterItemEquipped(this.m_characterData, this.m_itemData, this.m_slot);
            return 0;
        }
    }
}
