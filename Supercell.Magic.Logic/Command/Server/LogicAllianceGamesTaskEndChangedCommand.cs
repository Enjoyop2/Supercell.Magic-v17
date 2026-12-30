using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceGamesTaskEndChangedCommand : LogicServerCommand
	{
		private int m_taskId;
		private int m_expirationTime;

		public override void Decode(ByteStream stream)
		{
			m_taskId = stream.ReadInt();
			m_expirationTime = stream.ReadInt();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_taskId);
			encoder.WriteInt(m_expirationTime);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (m_taskId == -1)
			{
				return -1;
			}

			if (m_expirationTime < 1 || playerAvatar == null)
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

			if (task.InstanceId != m_taskId)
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

			if (taskProgress.GetExpirationTime() > m_expirationTime)
			{
				return -9;
			}

			taskProgress.SetExpirationTime(m_expirationTime);
			playerAvatar.GetChangeListener().AllianceGamesTaskChanged(task, taskProgress.GetProgress(), m_expirationTime);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_GAMES_TASK_END_CHANGED;
		}

		public int GetTaskId() => m_taskId;

		public void SetTaskId(int value) => m_taskId = value;

		public int GetExpirationTime() => m_expirationTime;

		public void SetExpirationTime(int value) => m_expirationTime = value;
	}
}