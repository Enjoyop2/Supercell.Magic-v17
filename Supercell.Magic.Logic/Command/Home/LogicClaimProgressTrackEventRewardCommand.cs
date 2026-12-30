using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimProgressTrackEventRewardCommand : LogicCommand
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
			LogicProgressTrackEventManager progressTrackEventManager = level.GetProgressTrackEventManager();

			if (!progressTrackEventManager.IsEventShopActive())
			{
				return -1;
			}

			if (!progressTrackEventManager.HasUnlockedReward(m_tier, m_premium))
			{
				return -2;
			}

			if (progressTrackEventManager.HasClaimedReward(m_tier, m_premium))
			{
				return -3;
			}

			if (level.GetPlayerAvatar() == null)
			{
				return -4;
			}

			if (!progressTrackEventManager.CanClaimReward(m_tier, m_premium, m_alternative))
			{
				return -5;
			}

			return progressTrackEventManager.ClaimReward(m_tier, m_premium, m_alternative) ? 0 : -6;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_PROGRESS_TRACK_EVENT_REWARD;
		}
	}
}