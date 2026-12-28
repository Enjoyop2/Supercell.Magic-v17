namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicSellBoosterCommand : LogicCommand
    {
        private LogicBoosterData m_boosterData;
        private int m_count;

        public override void Decode(ByteStream stream)
        {
            this.m_boosterData = (LogicBoosterData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BOOSTER);
            this.m_count = stream.ReadInt();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_boosterData);
            encoder.WriteInt(this.m_count);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELL_BOOSTER;
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_boosterData == null || playerAvatar == null || this.m_count < 1 ||
                !playerAvatar.HasEnoughBoosters(this.m_boosterData, this.m_count, false, null))
            {
                return -1;
            }

            playerAvatar.CommodityCountChangeHelper(0, this.m_boosterData, -this.m_count);
            // The game pays for one item, however many are sold.
            playerAvatar.AddFreeDiamonds(this.m_boosterData.GetDiamondValue(), 11);

            return 0;
        }
    }
}
