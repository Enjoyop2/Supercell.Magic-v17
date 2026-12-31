namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public sealed class LogicDeliverableCraftingEventPass : LogicDeliverable
    {
        private LogicBillingPackageData m_craftingEventPass;

        public override int GetDeliverableType() => 23;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_craftingEventPass = (LogicBillingPackageData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.BILLING_PACKAGE);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            ByteStreamHelper.WriteDataReference(encoder, this.m_craftingEventPass);
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            this.m_craftingEventPass = LogicJSONHelper.GetLogicData(jsonObject, "craftingEventPass", null) as LogicBillingPackageData;
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            if (this.m_craftingEventPass != null)
                LogicJSONHelper.SetLogicData(jsonObject, "craftingEventPass", this.m_craftingEventPass);
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            var manager = level.GetCraftingEventManager();
            return manager?.GetEvent() != null && !manager.HasPass();
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits) => this.IsAvailable(level, 0);

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke() || !this.CanBeDeliver(level, false))
                return false;

            level.GetCraftingEventManager().DebugGivePass();
            return true;
        }
    }
}
