namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicUpdatePurchaseCountCommand : LogicServerCommand
    {
        private int m_offerUid;
        private int m_count;

        public int GetOfferUid() => this.m_offerUid;

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_count = stream.ReadVInt();
            this.m_offerUid = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_count);
            encoder.WriteVInt(this.m_offerUid);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null || level.GetState() != 1)
            {
                return -1;
            }

            if (level.GetHomeOwnerAvatar() == null)
            {
                return -2;
            }

            level.GetOfferManager().GetOffer(this.m_offerUid)?.Purchase(this.m_count);
            level.GetOfferManager().RefreshStatus();
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_PURCHASE_COUNT;
        }

        public void SetDatas(int offerUid, int count)
        {
            this.m_offerUid = offerUid;
            this.m_count = count;
        }
    }
}
