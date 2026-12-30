using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimStreakEventRewardCommand : LogicCommand
	{
		private bool m_premium;
		private bool m_alternative;
		private int m_tier;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_premium = stream.ReadBoolean();
			m_alternative = stream.ReadBoolean();
			m_tier = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteBoolean(m_premium);
			encoder.WriteBoolean(m_alternative);
			encoder.WriteVInt(m_tier);
		}

		public override int Execute(LogicLevel level)
		{
			LogicStreakEventManager streakEventManager = level.GetStreakEventManager();

			if (streakEventManager.GetEvent() == null)
			{
				return -1;
			}

			if (!streakEventManager.HasUnlockedReward(m_tier, m_premium))
			{
				return -2;
			}

			if (streakEventManager.HasClaimedReward(m_tier, m_premium))
			{
				return -3;
			}

			if (level.GetPlayerAvatar() == null)
			{
				return -4;
			}

			if (!streakEventManager.IsOnlyLeagueBoostTier(m_tier))
			{
				if (!streakEventManager.CanClaimReward(m_tier, m_premium, m_alternative))
				{
					return -5;
				}

				if (!streakEventManager.ClaimReward(m_tier, m_premium, m_alternative))
				{
					return -6;
				}
			}

			return streakEventManager.ClaimLeagueBoostForTier(m_tier) ? 0 : -7;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_STREAK_EVENT_REWARD;
		}
	}
}