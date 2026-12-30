using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimGamesPersonalRewardCommand : LogicCommand
	{
		private int i_threshold;
		private int i_index;
		private bool b_alternate;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_threshold = stream.ReadInt();
			i_index = stream.ReadInt();
			b_alternate = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_threshold);
			encoder.WriteInt(i_index);
			encoder.WriteBoolean(b_alternate);
		}

		public override int Execute(LogicLevel level)
		{
			LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

			if (!allianceGamesManager.HasEarnedPersonalReward())
			{
				return -1;
			}

			if (!allianceGamesManager.CheckCanClaimPersonalReward(i_threshold, i_index, b_alternate))
			{
				return -2;
			}

			return allianceGamesManager.ClaimPersonalReward(i_threshold, i_index, b_alternate) ? 0 : -3;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_GAMES_PERSONAL_REWARD;
		}
	}
}