using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceGamesTaskCompletedCommand : LogicServerCommand
	{
		private LogicTask m_task;

		public override void Decode(ByteStream stream)
		{
			m_task = new LogicTask();
			m_task.Decode(stream);
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			m_task.Encode(encoder);
			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (m_task == null)
			{
				return -1;
			}

			if (playerAvatar == null)
			{
				return -2;
			}

			level.GetAllianceGamesManager().AddPersonalScore(m_task.Points);
			playerAvatar.SetAllianceGamesTask(null);
			level.GetGameListener().FinishCompletingAllianceGamesTask(m_task);
			return 0;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_GAMES_TASK_COMPLETED;
		}

		public LogicTask GetTask() => m_task;

		public void SetTask(LogicTask value) => m_task = value;
	}
}