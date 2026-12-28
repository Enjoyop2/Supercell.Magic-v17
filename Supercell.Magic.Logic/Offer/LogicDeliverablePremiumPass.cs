namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>v17.360.13 LogicDeliverablePremiumPass: the paid track of the running battle pass.</summary>
    public class LogicDeliverablePremiumPass : LogicDeliverable
    {
        private LogicBillingPackageData m_premiumPass;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_premiumPass = (LogicBillingPackageData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BILLING_PACKAGE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_premiumPass);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);

            if (this.m_premiumPass != null)
            {
                LogicJSONHelper.SetLogicData(jsonObject, "premiumPass", this.m_premiumPass);
            }
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_premiumPass = LogicJSONHelper.GetLogicData(jsonObject, "premiumPass") as LogicBillingPackageData;
        }

        public override int GetDeliverableType()
        {
            return 10;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (!this.CanBeDeliver(level, false))
            {
                return false;
            }

            level.GetBattlePassManager().GivePremiumSeasonAccess();
            return true;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.IsAvailable(level, 0);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            LogicBattlePassManager battlePassManager = level.GetBattlePassManager();
            LogicBattlePassSeason season = battlePassManager.GetSeason();

            return season != null && season.Type == LogicBattlePassSeason.TYPE_BATTLE_PASS && !battlePassManager.HasPremiumSeasonAccess();
        }
    }
}
