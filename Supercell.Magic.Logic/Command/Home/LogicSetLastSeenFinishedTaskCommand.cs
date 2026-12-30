using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSetLastSeenFinishedTaskCommand : LogicCommand
	{
		private int m_taskId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_taskId = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(m_taskId);
		}

		public override int Execute(LogicLevel level)
		{
			if (level.GetState() != 1)
			{
				return -1;
			}

			level.GetAllianceGamesManager().SetLastSeenFinishedTaskId(m_taskId);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_LAST_SEEN_FINISHED_TASK;
		}
	}
}