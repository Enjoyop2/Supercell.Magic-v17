using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimBattlePassRewardCommand : LogicCommand
	{
		private int m_tier;
		private bool m_premium;
		private bool m_alternative;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_tier = stream.ReadInt();
			m_premium = stream.ReadBoolean();
			m_alternative = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_tier);
			encoder.WriteBoolean(m_premium);
			encoder.WriteBoolean(m_alternative);
		}

		public override int Execute(LogicLevel level)
		{
			LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

			if (battlePassManager.GetSeason() == null)
			{
				return -1;
			}

			if (!battlePassManager.HasUnlockedReward(m_tier, m_premium))
			{
				return -2;
			}

			if (battlePassManager.HasClaimedReward(m_tier, m_premium))
			{
				return -3;
			}

			if (level.GetPlayerAvatar() == null)
			{
				return -4;
			}

			if (!battlePassManager.CanClaimReward(m_tier, m_premium, m_alternative))
			{
				return -5;
			}

			battlePassManager.ClaimReward(m_tier, m_premium, m_alternative);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_BATTLE_PASS_REWARD;
		}
	}
}