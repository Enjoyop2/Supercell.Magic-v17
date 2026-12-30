using System.Threading.Tasks;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Command.Server;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Servers.Core.Network;
using Supercell.Magic.Servers.Core.Network.Message.Request;
using Supercell.Magic.Servers.Core.Network.Request;
using Supercell.Magic.Servers.Core.Util;

namespace Supercell.Magic.Servers.Home.Logic.Mode.Listener
{
	// The native client always simulates the advertised command. Check the reservation
	// before advertising it and keep the native Execute path identical on both sides.
	internal sealed class ReservedWarDonationCommand : LogicDonateAllianceWarUnitCommand
	{
		private readonly long m_clanId;
		private readonly int m_expires;

		internal ReservedWarDonationCommand(LogicDonateAllianceWarUnitCommand original, LogicClientAvatar donor)
		{
			SetId(original.GetId());
			SetExecuteSubTick(original.GetExecuteSubTick());
			SetUnused24(original.GetUnused24());
			SetData(original.GetUnitData(), original.GetStreamId(), original.GetQuickDonate());
			if (!donor.IsInAlliance())
				return;

			m_clanId = donor.GetAllianceId();
			var check = new WarDonationRequestMessage
			{
				ClanId = m_clanId,
				AvatarId = donor.GetId(),
				Token = GetStreamId(),
				UnitId = GetUnitData().GetGlobalID(),
				Level = WarDonationRequestMessage.CHECK
			};
			var deadline = new TaskCompletionSource<int>(TaskCreationOptions.RunContinuationsAsynchronously);
			ServerRequestManager.Create(check, ServerManager.GetWarSocket(), 4, args =>
				deadline.TrySetResult(args.ResponseMessage is WarDonationResponseMessage { Success: true } reply ? reply.Expires : 0));
			if (deadline.Task.Wait(5000))
				m_expires = deadline.Task.Result;
		}

		public override int Execute(LogicLevel level)
		{
			var donor = level.GetPlayerAvatar();
			var unit = GetUnitData();
			bool useResources = !GetQuickDonate() && level.GetLiveGlobalManager().IsArmyLoadoutsEnabled();
			var resource = useResources ? unit.GetUpgradeResource(donor.GetUnitUpgradeLevel(unit)) : null;
			int stock = useResources ? donor.GetResourceCount(resource) : 0;
			int diamonds = donor.GetDiamonds();
			int freeDiamonds = donor.GetFreeDiamonds();

			// Measure what the native command actually spent, including calendar discounts.
			int result = base.Execute(level);
			var receipt = (donor.GetChangeListener() as AvatarChangeListener)?.PendingWarPayment(GetStreamId());
			if (receipt != null)
			{
				receipt.Diamonds = diamonds - donor.GetDiamonds();
				receipt.FreeDiamonds = freeDiamonds - donor.GetFreeDiamonds();
				if (useResources)
				{
					receipt.ResourceId = resource.GetGlobalID();
					receipt.ResourceAmount = stock - donor.GetResourceCount(resource);
				}
				else if (!GetQuickDonate())
					receipt.Units = 1;
			}
			return result;
		}

		internal bool Valid(LogicClientAvatar donor)
		{
			return m_expires > TimeUtil.GetTimestamp() && donor.IsInAlliance() && (long)donor.GetAllianceId() == m_clanId;
		}
	}
}