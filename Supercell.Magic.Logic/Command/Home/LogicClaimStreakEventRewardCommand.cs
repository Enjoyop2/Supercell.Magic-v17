using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimStreakEventRewardCommand : LogicCommand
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
			LogicStreakEventManager streakEventManager = level.GetStreakEventManager();

			if (streakEventManager.GetEvent() == null)
			{
				return -1;
			}

			if (!streakEventManager.HasUnlockedReward(i_tier, b_premium))
			{
				return -2;
			}

			if (streakEventManager.HasClaimedReward(i_tier, b_premium))
			{
				return -3;
			}

			if (level.GetPlayerAvatar() == null)
			{
				return -4;
			}

			if (!streakEventManager.IsOnlyLeagueBoostTier(i_tier))
			{
				if (!streakEventManager.CanClaimReward(i_tier, b_premium, b_alternative))
				{
					return -5;
				}

				if (!streakEventManager.ClaimReward(i_tier, b_premium, b_alternative))
				{
					return -6;
				}
			}

			return streakEventManager.ClaimLeagueBoostForTier(i_tier) ? 0 : -7;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_STREAK_EVENT_REWARD;
		}
	}
}