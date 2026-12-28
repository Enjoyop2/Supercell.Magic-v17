namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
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

            for (int i = 0; i < resourceTable.GetItemCount(); i++)
            {
                LogicResourceData data = (LogicResourceData) resourceTable.GetItemAt(i);

                if (data.IsNormalResource() && !LogicDataTables.IsOre(data))
                {
                    int count = LogicMath.Min(playerAvatar.GetUnusedResourceCap(data), safeResourceStorageComponent.GetCount(i));

                    if (count > 0)
                    {
                        playerAvatar.CommodityCountChangeHelper(0, data, count);
                        lootCart.GetListener()?.ResourcesCollected(data, count, false);
                        safeResourceStorageComponent.SetCount(i, safeResourceStorageComponent.GetCount(i) - count);
                        safeResourceStorageComponent.SetCollectId(this.m_collectId);
                    }
                }
            }

            lootCart.GetListener()?.RefreshState();
            return 0;
        }
    }
}
