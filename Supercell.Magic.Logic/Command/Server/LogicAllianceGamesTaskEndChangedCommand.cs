using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceGamesTaskEndChangedCommand : LogicServerCommand
	{
		private int i_taskId;
		private int i_expirationTime;

		public override void Decode(ByteStream stream)
		{
			i_taskId = stream.ReadInt();
			i_expirationTime = stream.ReadInt();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_taskId);
			encoder.WriteInt(i_expirationTime);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (i_taskId == -1)
			{
				return -1;
			}

			if (i_expirationTime < 1 || playerAvatar == null)
			{
				return -2;
			}

			if (level.GetAllianceGamesManager().GetParticipationStatus() != LogicAllianceGamesManager.STATUS_PARTICIPATING)
			{
				return -3;
			}

			LogicTask task = playerAvatar.GetAllianceGamesTask();
			LogicTaskProgress taskProgress = playerAvatar.GetAllianceGamesTaskProgress();

			if (task == null)
			{
				return -4;
			}

			if (task.InstanceId != i_taskId)
			{
				return -5;
			}

			if (taskProgress == null)
			{
				return -6;
			}

			if (playerAvatar.GetChangeListener() == null)
			{
				return -7;
			}

			if (level.GetState() != 1)
			{
				return -8;
			}

			if (taskProgress.GetExpirationTime() > i_expirationTime)
			{
				return -9;
			}

			taskProgress.SetExpirationTime(i_expirationTime);
			playerAvatar.GetChangeListener().AllianceGamesTaskChanged(task, taskProgress.GetProgress(), i_expirationTime);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_GAMES_TASK_END_CHANGED;
		}

		public int GetTaskId() => i_taskId;

		public void SetTaskId(int value) => i_taskId = value;

		public int GetExpirationTime() => i_expirationTime;

		public void SetExpirationTime(int value) => i_expirationTime = value;
	}
}