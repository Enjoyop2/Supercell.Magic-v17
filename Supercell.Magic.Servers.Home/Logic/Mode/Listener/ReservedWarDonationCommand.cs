namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
    using System.Threading.Tasks;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Server;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Servers.Core.Network;
    using Supercell.Magic.Servers.Core.Network.Message.Request;
    using Supercell.Magic.Servers.Core.Network.Request;
    using Supercell.Magic.Servers.Core.Util;

    // The native client always simulates the advertised command. Check the reservation
    // before advertising it and keep the native Execute path identical on both sides.
    internal sealed class ReservedWarDonationCommand : LogicDonateAllianceWarUnitCommand
    {
        private readonly long m_clanId;
        private readonly int m_expires;

        internal ReservedWarDonationCommand(LogicDonateAllianceWarUnitCommand original, LogicClientAvatar donor)
        {
            this.SetId(original.GetId());
            this.SetExecuteSubTick(original.GetExecuteSubTick());
            this.SetUnused24(original.GetUnused24());
            this.SetData(original.GetUnitData(), original.GetStreamId(), original.GetQuickDonate());
            if (!donor.IsInAlliance())
                return;

            this.m_clanId = donor.GetAllianceId();
            var check = new WarDonationRequestMessage
            {
                ClanId = this.m_clanId, AvatarId = donor.GetId(), Token = this.GetStreamId(),
                UnitId = this.GetUnitData().GetGlobalID(), Level = WarDonationRequestMessage.CHECK
            };
            var deadline = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
            ServerRequestManager.Create(check, ServerManager.GetWarSocket(), 4, args =>
                deadline.TrySetResult(args.ResponseMessage is WarDonationResponseMessage { Success: true } reply ? reply.Expires : 0));
            if (deadline.Task.Wait(5000))
                this.m_expires = deadline.Task.Result;
        }

        public override int Execute(LogicLevel level)
        {
            var donor = level.GetPlayerAvatar();
            var unit = this.GetUnitData();
            bool useResources = !this.GetQuickDonate() && level.GetLiveGlobalManager().IsArmyLoadoutsEnabled();
            var resource = useResources ? unit.GetUpgradeResource(donor.GetUnitUpgradeLevel(unit)) : null;
            int stock = useResources ? donor.GetResourceCount(resource) : 0;
            int diamonds = donor.GetDiamonds();
            int freeDiamonds = donor.GetFreeDiamonds();

            // Measure what the native command actually spent, including calendar discounts.
            int result = base.Execute(level);
            var receipt = (donor.GetChangeListener() as AvatarChangeListener)?.PendingWarPayment(this.GetStreamId());
            if (receipt != null)
            {
                receipt.Diamonds = diamonds - donor.GetDiamonds();
                receipt.FreeDiamonds = freeDiamonds - donor.GetFreeDiamonds();
                if (useResources)
                {
                    receipt.ResourceId = resource.GetGlobalID();
                    receipt.ResourceAmount = stock - donor.GetResourceCount(resource);
                }
                else if (!this.GetQuickDonate())
                    receipt.Units = 1;
            }
            return result;
        }

        internal bool Valid(LogicClientAvatar donor)
        {
            return this.m_expires > TimeUtil.GetTimestamp() && donor.IsInAlliance() && (long)donor.GetAllianceId() == this.m_clanId;
        }
    }
}
