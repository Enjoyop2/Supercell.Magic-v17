namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicSetLeagueMedalShopItemSeenCommand : LogicCommand
    {
        private LogicData m_data;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_data = ByteStreamHelper.ReadDataReference(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
        }

        public override int Execute(LogicLevel level)
        {
            if (this.m_data == null)
            {
                return -1;
            }

            level.GetLastSeenManager().SetLeagueMedalShopItemSeen(this.m_data, true);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_LEAGUE_MEDAL_SHOP_ITEM_SEEN;
        }
    }
}
