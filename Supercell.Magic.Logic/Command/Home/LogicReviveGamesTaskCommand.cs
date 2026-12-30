using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	public class LogicReviveGamesTaskCommand : LogicCommand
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
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();
			LogicTask task = playerAvatar.GetAllianceGamesTask();
			LogicTaskProgress taskProgress = playerAvatar.GetAllianceGamesTaskProgress();
			int currentTime = level.GetGameMode().GetCurrentTime();
			int gamesEndTime = level.GetAllianceGamesManager().GetLastParticipatedGamesEndTime();

			if (task == null || taskProgress == null)
			{
				return -1;
			}

			if (taskProgress.GetExpirationTime() > currentTime)
			{
				return -2;
			}

			if (gamesEndTime < currentTime)
			{
				return -3;
			}

			int cost = task.GetTaskData().GetReviveCost();

			if (cost < 1)
			{
				return -4;
			}

			if (!playerAvatar.HasEnoughDiamonds(cost, true, level))
			{
				return -5;
			}

			if (task.InstanceId != i_taskId)
			{
				return -6;
			}

			taskProgress.SetExpirationTime(LogicMath.Min(task.Duration + currentTime, gamesEndTime));
			playerAvatar.UseDiamonds(cost);
			playerAvatar.GetChangeListener().DiamondPurchaseMade(24, 0, 0, cost, 0);
			playerAvatar.GetChangeListener().AllianceGamesTaskChanged(task, taskProgress.GetProgress(), taskProgress.GetExpirationTime());
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.REVIVE_GAMES_TASK;
		}
	}
}