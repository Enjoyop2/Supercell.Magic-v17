namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public class LogicDiamondsAddedCommand : LogicServerCommand
    {
        private bool m_freeDiamonds;
        private bool m_bundlePackage;
        private bool m_value96;

        private int m_source;
        private int m_diamondsCount;
        private int m_billingPackageId = -1;
        private int m_value48;
        private int m_value52;
        private int m_value56;
        private int m_value80;
        private int m_totalSpend;
        private int m_value88;
        private int m_totalSpendScid;

        private long m_value104;

        private string m_transactionId;
        private string m_value64;

        public void SetData(bool free, int diamondCount, int billingPackage, bool bundlePackage, int source, string transactionId)
        {
            this.m_freeDiamonds = free;
            this.m_diamondsCount = diamondCount;
            this.m_billingPackageId = billingPackage;
            this.m_bundlePackage = bundlePackage;
            this.m_source = source;
            this.m_transactionId = transactionId;
        }

        public bool GetFreeDiamonds() => this.m_freeDiamonds;
        public string GetTransactionId() => this.m_transactionId;
        public int GetTotalSpend() => this.m_totalSpend;
        public int GetTotalSpendScid() => this.m_totalSpendScid;
        public void SetTotalSpend(int value) => this.m_totalSpend = value;
        public void SetTotalSpendScid(int value) => this.m_totalSpendScid = value;

        public override void Destruct()
        {
            base.Destruct();
            this.m_transactionId = null;
        }

        public override void Decode(ByteStream stream)
        {
            this.m_source = stream.ReadVInt();
            this.m_freeDiamonds = stream.ReadBoolean();
            this.m_diamondsCount = stream.ReadInt();
            this.m_billingPackageId = stream.ReadInt();
            this.m_bundlePackage = stream.ReadBoolean();
            this.m_transactionId = stream.ReadString(900000);
            this.m_value48 = stream.ReadVInt();
            this.m_value52 = stream.ReadVInt();
            this.m_value56 = stream.ReadVInt();
            this.m_value64 = stream.ReadStringReference(900000);
            this.m_value80 = stream.ReadVInt();
            this.m_totalSpend = stream.ReadVInt();
            this.m_value88 = stream.ReadVInt();
            this.m_totalSpendScid = stream.ReadVInt();
            this.m_value96 = stream.ReadBoolean();
            this.m_value104 = stream.ReadLongLong();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_source);
            encoder.WriteBoolean(this.m_freeDiamonds);
            encoder.WriteInt(this.m_diamondsCount);
            encoder.WriteInt(this.m_billingPackageId);
            encoder.WriteBoolean(this.m_bundlePackage);
            encoder.WriteString(this.m_transactionId);
            encoder.WriteVInt(this.m_value48);
            encoder.WriteVInt(this.m_value52);
            encoder.WriteVInt(this.m_value56);
            encoder.WriteStringReference(this.m_value64 ?? string.Empty);
            encoder.WriteVInt(this.m_value80);
            encoder.WriteVInt(this.m_totalSpend);
            encoder.WriteVInt(this.m_value88);
            encoder.WriteVInt(this.m_totalSpendScid);
            encoder.WriteBoolean(this.m_value96);
            encoder.WriteLongLong(this.m_value104);
            base.Encode(encoder);
        }

        public override int Execute(LogicLevel level)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar != null)
            {
                if (this.m_source == 1)
                    level.GetGameListener().DiamondsAdded(this.m_diamondsCount);
                playerAvatar.SetDiamonds(playerAvatar.GetDiamonds() + this.m_diamondsCount);

                if (this.m_freeDiamonds)
                {
                    int freeDiamonds = playerAvatar.GetFreeDiamonds();

                    if (this.m_diamondsCount < 0)
                    {
                        if (freeDiamonds > playerAvatar.GetDiamonds())
                        {
                            playerAvatar.SetFreeDiamonds(playerAvatar.GetDiamonds());
                        }
                    }
                    else
                    {
                        playerAvatar.SetFreeDiamonds(freeDiamonds + this.m_diamondsCount);
                    }
                }
                else
                {
                    if (this.m_billingPackageId > 0)
                    {
                        LogicBillingPackageData billingPackageData = (LogicBillingPackageData) LogicDataTables.GetDataById(this.m_billingPackageId, LogicDataType.BILLING_PACKAGE);

                        if (billingPackageData != null)
                        {
                            if (billingPackageData.IsRED() && !this.m_bundlePackage)
                            {
                                int redPackageState = playerAvatar.GetRedPackageState();
                                int newRedPackageState = redPackageState | 0x10;

                                if ((redPackageState & 3) != 3)
                                {
                                    newRedPackageState = (int) (newRedPackageState & 0xFFFFFFFC);
                                }

                                playerAvatar.SetRedPackageState(newRedPackageState);
                            }
                        }
                    }

                    level.GetGameListener().BillingPackageDiamondsAdded(this.m_billingPackageId, this.m_diamondsCount);
                    playerAvatar.AddCumulativePurchasedDiamonds(this.m_diamondsCount);
                    playerAvatar.SetTotalSpend(this.m_totalSpend);
                    playerAvatar.SetTotalSpendScid(this.m_totalSpendScid);
                    level.GetGameListener().DiamondsBought();
                }

                playerAvatar.GetChangeListener().DiamondsAdded(this.m_freeDiamonds, this.m_diamondsCount, this.m_source, this.m_billingPackageId,
                                                               this.m_value48, this.m_value52, this.m_value56, this.m_value64, this.m_value80,
                                                               this.m_totalSpend, this.m_value96, this.m_value104);
                return 0;
            }

            return -1;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.DIAMONDS_ADDED;
        }
    }
}