using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicUpdateLastEventBattlePassSeasonType : LogicServerCommand
	{
		private int m_seasonType;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_seasonType = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(m_seasonType);
		}

		public override int Execute(LogicLevel level)
		{
			if (level == null)
			{
				return -1;
			}

			if (level.GetState() != 1)
			{
				return -2;
			}

			if (level.GetBattlePassManager() == null)
			{
				return -3;
			}

			if ((uint)m_seasonType > 2)
			{
				return -4;
			}

			level.GetBattlePassManager().SetActiveSeasonType(m_seasonType);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_LAST_EVENT_BATTLE_PASS_SEASON_TYPE;
		}
	}
}