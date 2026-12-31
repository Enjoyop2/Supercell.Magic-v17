namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicStartScidOfferPurchaseCommand : LogicCommand
    {
        private string m_value16 = string.Empty;
        private string m_value32 = string.Empty;
        private int m_offerUid;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value16 = stream.ReadStringReference(1024);
            this.m_value32 = stream.ReadStringReference(4096);
            this.m_offerUid = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_value16);
            encoder.WriteStringReference(this.m_value32);
            encoder.WriteVInt(this.m_offerUid);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_SCID_OFFER_PURCHASE;
        }

        public override int Execute(LogicLevel level)
        {
            int result = LogicStartOfferPurchaseCommand.StartPurchase(level, this.m_offerUid, true);

            if (result == 0)
            {
                level.GetGameListener().StartScidOfferPurchase(this.m_offerUid, this.m_value16, this.m_value32);
            }

            return result;
        }
    }
}
