using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicClaimGamesPersonalRewardCommand : LogicCommand
	{
		private int m_threshold;
		private int m_index;
		private bool m_alternate;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_threshold = stream.ReadInt();
			m_index = stream.ReadInt();
			m_alternate = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_threshold);
			encoder.WriteInt(m_index);
			encoder.WriteBoolean(m_alternate);
		}

		public override int Execute(LogicLevel level)
		{
			LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

			if (!allianceGamesManager.HasEarnedPersonalReward())
			{
				return -1;
			}

			if (!allianceGamesManager.CheckCanClaimPersonalReward(m_threshold, m_index, m_alternate))
			{
				return -2;
			}

			return allianceGamesManager.ClaimPersonalReward(m_threshold, m_index, m_alternate) ? 0 : -3;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_GAMES_PERSONAL_REWARD;
		}
	}
}