using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicSeenBattlePassTaskCompletedCommand : LogicCommand
	{
		private int i_taskId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_taskId = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteInt(i_taskId);
		}

		public override int Execute(LogicLevel level)
		{
			LogicBattlePassManager battlePassManager = level.GetBattlePassManager();

			if (battlePassManager.GetSeason() == null)
			{
				return -1;
			}

			LogicTaskInfo taskInfo = battlePassManager.GetTaskWithId(i_taskId);

			if (taskInfo == null)
			{
				return -2;
			}

			if (!battlePassManager.IsTaskCompletionUnseen(taskInfo))
			{
				return -3;
			}

			battlePassManager.MarkTaskCompletionSeen(taskInfo);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEEN_BATTLE_PASS_TASK_COMPLETED;
		}
	}
}