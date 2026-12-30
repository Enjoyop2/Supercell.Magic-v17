using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimBattlePassRewardCommand : LogicCommand
	{
		private int i_tier;
		private bool b_premium;
		private bool b_alternative;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_tier = stream.ReadInt();
			b_premium = stream.ReadBoolean();
			b_alternative = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_tier);
			encoder.WriteBoolean(b_premium);
			encoder.WriteBoolean(b_alternative);
		}

		public override int Execute(LogicLevel level)
		{
			LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

			if (battlePassManager.GetSeason() == null)
			{
				return -1;
			}

			if (!battlePassManager.HasUnlockedReward(i_tier, b_premium))
			{
				return -2;
			}

			if (battlePassManager.HasClaimedReward(i_tier, b_premium))
			{
				return -3;
			}

			if (level.GetPlayerAvatar() == null)
			{
				return -4;
			}

			if (!battlePassManager.CanClaimReward(i_tier, b_premium, b_alternative))
			{
				return -5;
			}

			battlePassManager.ClaimReward(i_tier, b_premium, b_alternative);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_BATTLE_PASS_REWARD;
		}
	}
}