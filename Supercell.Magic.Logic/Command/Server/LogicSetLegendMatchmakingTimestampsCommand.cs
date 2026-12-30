using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	/// <summary>When the matchmaking of the Legend League ends and starts again.</summary>
	public sealed class LogicSetLegendMatchmakingTimestampsCommand : LogicServerCommand
	{
		private int m_secondsUntilEnd;
		private int m_secondsUntilStart;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_secondsUntilEnd = stream.ReadInt();
			m_secondsUntilStart = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_secondsUntilEnd);
			encoder.WriteInt(m_secondsUntilStart);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_LEGEND_MATCHMAKING_TIMESTAMPS;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetLegendMatchmakingTimestampsCommand::execute (0x1009A1948)
			if (level == null)
			{
				return -1;
			}

			if (level.GetGameMode() == null)
			{
				return -2;
			}

			if (level.GetGameMode().GetCurrentTime() == -1)
			{
				return -3;
			}

			level.GetGameMode().SetLegendMatchmakingTimestamps(m_secondsUntilEnd, m_secondsUntilStart);
			return 0;
		}
	}
}