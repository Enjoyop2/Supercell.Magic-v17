using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimProgressTrackEventRewardCommand : LogicCommand
	{
		private bool b_premium;
		private bool b_alternative;
		private int i_tier;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			b_premium = stream.ReadBoolean();
			b_alternative = stream.ReadBoolean();
			i_tier = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(b_premium);
			encoder.WriteBoolean(b_alternative);
			encoder.WriteVInt(i_tier);
		}

		public override int Execute(LogicLevel level)
		{
			LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

			if (!progressTrackEventManager.IsEventShopActive())
			{
				return -1;
			}

			if (!progressTrackEventManager.HasUnlockedReward(i_tier, b_premium))
			{
				return -2;
			}

			if (progressTrackEventManager.HasClaimedReward(i_tier, b_premium))
			{
				return -3;
			}

			if (level.GetPlayerAvatar() == null)
			{
				return -4;
			}

			if (!progressTrackEventManager.CanClaimReward(i_tier, b_premium, b_alternative))
			{
				return -5;
			}

			return progressTrackEventManager.ClaimReward(i_tier, b_premium, b_alternative) ? 0 : -6;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_REWARD;
		}
	}
}