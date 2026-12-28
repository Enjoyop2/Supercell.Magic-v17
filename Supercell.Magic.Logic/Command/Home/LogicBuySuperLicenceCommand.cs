namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Unit;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Buys a super licence with a resource or a potion.</summary>
    public sealed class LogicBuySuperLicenceCommand : LogicCommand
    {
        private const int PAY_WITH_RESOURCE = 0;
        private const int PAY_WITH_BOOSTER = 2;

        private int m_payType;
        private LogicSuperLicenceData m_licenceData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_payType = stream.ReadVInt();
            this.m_licenceData = (LogicSuperLicenceData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SUPER_LICENCE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_payType);
            ByteStreamHelper.WriteDataReference(encoder, this.m_licenceData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUY_SUPER_LICENCE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuySuperLicenceCommand::execute (0x100836CE4)
            LogicSuperLicencesManager superLicencesManager = level.GetSuperLicencesManager();

            if (superLicencesManager.HasActiveLicence(this.m_licenceData))
            {
                return -1;
            }

            if (superLicencesManager.CanBeActivatedFromEvent(this.m_licenceData) != null)
            {
                return -2;
            }

            if (!superLicencesManager.MeetsLicenceUnlockRestriction(this.m_licenceData))
            {
                return -3;
            }

            if (superLicencesManager.GetActiveLicenceCount() >= superLicencesManager.GetMaxActiveLicences())
            {
                return -4;
            }

            if (!this.m_licenceData.IsEnabled(level.GetCalendar()))
            {
                return -5;
            }

            if (!superLicencesManager.MeetsTrainedItemRestriction(this.m_licenceData))
            {
                return -6;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (this.m_payType == LogicBuySuperLicenceCommand.PAY_WITH_BOOSTER)
            {
                LogicBoosterData booster = this.m_licenceData.GetBooster();

                if (!playerAvatar.HasEnoughBoosters(booster, 1, true, level))
                {
                    return -8;
                }

                playerAvatar.CommodityCountChangeHelper(0, booster, -1);
            }
            else if (this.m_payType == LogicBuySuperLicenceCommand.PAY_WITH_RESOURCE)
            {
                int cost = superLicencesManager.GetCost(this.m_licenceData);

                if (!playerAvatar.HasEnoughResources(this.m_licenceData.GetResource(), cost, true, this, false))
                {
                    return -7;
                }

                playerAvatar.CommodityCountChangeHelper(0, this.m_licenceData.GetResource(), -cost);
            }
            else
            {
                return -9;
            }

            superLicencesManager.AddLicence(this.m_licenceData);

            if (level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                level.ApplyActiveArmyLoadout(false);
            }

            return 0;
        }
    }
}
