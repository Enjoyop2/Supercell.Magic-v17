namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    /// <summary>The blacksmith upgrades an item of a hero for ore.</summary>
    public sealed class LogicUpgradeCharacterItemCommand : LogicCommand
    {
        private LogicCharacterItemData m_itemData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_itemData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.CHARACTER_ITEM) as LogicCharacterItemData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_itemData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPGRADE_CHARACTER_ITEM;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpgradeCharacterItemCommand::execute (0x10095240C)
            if (this.m_itemData == null)
            {
                return -1;
            }

            LogicBuilding blacksmith = level.GetGameObjectManager().GetBlacksmith();

            if (blacksmith == null)
            {
                return -2;
            }

            if (blacksmith.IsLocked())
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -4;
            }

            if (!playerAvatar.IsCharacterItemUnlocked(this.m_itemData))
            {
                return -5;
            }

            int upgradeLevel = playerAvatar.GetCharacterItemUpgradeLevel(this.m_itemData);

            if (playerAvatar.GetCharacterItemUpgradeLevelForBlacksmith(this.m_itemData) <= upgradeLevel)
            {
                return -6;
            }

            LogicArrayList<LogicResourceData> upgradeResources = this.m_itemData.GetUpgradeResources(upgradeLevel);

            if (upgradeResources == null)
            {
                return -7;
            }

            LogicArrayList<int> upgradeCosts = this.m_itemData.GetUpgradeCosts(upgradeLevel);

            if (upgradeCosts == null)
            {
                return -8;
            }

            if (upgradeResources.Size() != upgradeCosts.Size())
            {
                return -9;
            }

            LogicArrayList<LogicDataSlot> price = new LogicArrayList<LogicDataSlot>(upgradeResources.Size());

            for (int i = 0; i < upgradeResources.Size(); i++)
            {
                if (upgradeResources[i] == null)
                {
                    return -10;
                }

                price.Add(new LogicDataSlot(upgradeResources[i], upgradeCosts[i]));
            }

            if (!playerAvatar.HasEnoughResources(price, true, this, false))
            {
                return -11;
            }

            for (int i = 0; i < upgradeResources.Size(); i++)
            {
                playerAvatar.CommodityCountChangeHelper(0, upgradeResources[i], -upgradeCosts[i]);
            }

            playerAvatar.CommodityCountChangeHelper(1, this.m_itemData, 1);
            playerAvatar.GetChangeListener().Slot1176(this.m_itemData, upgradeLevel + 1);
            level.GetGameListener().OnCharacterItemUpgraded(this.m_itemData, upgradeLevel + 1);
            return 0;
        }
    }
}
