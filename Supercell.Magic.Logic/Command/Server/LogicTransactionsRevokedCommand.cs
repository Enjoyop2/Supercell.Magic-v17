namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicTransactionsRevokedCommand : LogicServerCommand
    {
        private int m_diamondCount;

        public void SetAmount(int diamondCount)
        {
            this.m_diamondCount = diamondCount;
        }

        public override void Destruct()
        {
            base.Destruct();
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_diamondCount = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_diamondCount);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar != null)
            {
                if (this.m_diamondCount >= 1)
                {
                    playerAvatar.UseDiamonds(this.m_diamondCount);
                    playerAvatar.AddCumulativePurchasedDiamonds(-this.m_diamondCount);
                    level.GetGameListener().DiamondsBought();
                }

                return 0;
            }

            return -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.TRANSACTIONS_REVOKED;
        }
    }
}