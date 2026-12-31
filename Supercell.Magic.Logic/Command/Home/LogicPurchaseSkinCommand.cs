namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicPurchaseSkinCommand : LogicCommand
    {
        private LogicSkinData m_skinData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_skinData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN) as LogicSkinData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_skinData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.PURCHASE_SKIN;
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_skinData == null)
            {
                return -1;
            }

            if (this.m_skinData.IsDefaultSkin())
            {
                return -5;
            }

            if (!this.m_skinData.CanPurchase(level.GetCalendar()))
            {
                return -2;
            }

            int price = this.m_skinData.GetPurchasePrice(level.GetCalendar());

            if (level.HasSkin(this.m_skinData))
            {
                return -3;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
            LogicResourceData resource = this.m_skinData.GetPurchaseResource();

            if (resource != LogicDataTables.GetDiamondsData())
            {
                if (!playerAvatar.HasEnoughResources(resource, price, true, null, false))
                {
                    return -5;
                }

                playerAvatar.CommodityCountChangeHelper(0, resource, -price);
            }
            else
            {
                if (!playerAvatar.HasEnoughDiamonds(price, true, level))
                {
                    return -4;
                }

                playerAvatar.UseDiamonds(price);
                playerAvatar.GetChangeListener().DiamondPurchaseMade(25, this.m_skinData.GetGlobalID(), 0, price, level.GetVillageType());
            }

            level.AddSkin(this.m_skinData);
            level.GetGameListener().OnSkinPurchased(this.m_skinData);
            return 0;
        }
    }
}
