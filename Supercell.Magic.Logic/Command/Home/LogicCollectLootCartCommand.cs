namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicCollectLootCartCommand : LogicCommand
    {
        private LogicLong m_collectId = new LogicLong();

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_collectId = stream.ReadLong();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteLong(this.m_collectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.COLLECT_LOOT_CART;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override int Execute(LogicLevel level)
        {
            if (level.GetState() != 1)
            {
                return -1;
            }

            LogicVillageObject lootCart = level.GetGameObjectManager().GetLootCart();

            if (lootCart == null)
            {
                return -2;
            }

            LogicSafeResourceStorageComponent safeResourceStorageComponent = lootCart.GetSafeResourceStorageComponent();

            if (safeResourceStorageComponent == null || safeResourceStorageComponent.IsEmpty())
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicDataTable resourceTable = LogicDataTables.GetTable(LogicDataType.RESOURCE);
            LogicConsumable lootBonus = level.GetConsumableManager().GetDefenseLootConsumable();

            int bonusPercentage = lootBonus?.GetData().GetBoostDefenseLootPercentage() ?? 0;
            bool bonusUsed = false;

            for (int i = 0; i < resourceTable.GetItemCount(); i++)
            {
                LogicResourceData data = (LogicResourceData) resourceTable.GetItemAt(i);

                if (data.IsNormalResource() && !LogicDataTables.IsOre(data))
                {
                    int storedCount = safeResourceStorageComponent.GetCount(i);
                    int count = LogicMath.Min(playerAvatar.GetUnusedResourceCap(data), storedCount + (int) ((long) bonusPercentage * storedCount / 100));

                    if (count > 0)
                    {
                        playerAvatar.CommodityCountChangeHelper(0, data, count);
                        lootCart.GetListener()?.ResourcesCollected(data, count, false);
                        safeResourceStorageComponent.SetCount(i, storedCount - LogicMath.Min(storedCount, count));
                        safeResourceStorageComponent.SetCollectId(this.m_collectId);
                        LogicClanProgressEventUtil.ResourcesCollected(level, playerAvatar, data, count, 1, lootCart);
                        bonusUsed |= bonusPercentage > 0;
                    }
                }
            }

            if (bonusUsed)
            {
                lootBonus.IncreaseDefenseCount();
            }

            lootCart.GetListener()?.RefreshState();
            return 0;
        }
    }
}
