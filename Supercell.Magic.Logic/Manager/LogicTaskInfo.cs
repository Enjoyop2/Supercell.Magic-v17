using Supercell.Magic.Logic.Avatar;

namespace Supercell.Magic.Logic.Manager
{
	/// <summary>v17.360.13 LogicTaskInfo: a task, its progress and where the progress is stored.</summary>
	public class LogicTaskInfo
	{
		public const int TYPE_ALLIANCE_GAMES = 0;
		public const int TYPE_CALENDAR_EVENT = 1;
		public const int TYPE_BATTLE_PASS = 2;
		public const int TYPE_UPGRADE_TASK = 3;

		private readonly LogicTask m_task;
		private readonly LogicTaskProgress m_taskProgress;
		private readonly int m_value24;
		private readonly int m_value28;
		private readonly int m_value32;

		public LogicTaskInfo(LogicTask task, LogicTaskProgress taskProgress, int type, int id, int villageType)
		{
			m_task = task;
			m_taskProgress = taskProgress;
			m_value24 = type;
			m_value28 = id;
			m_value32 = villageType;
		}

		public LogicTask GetTask()
		{
			return m_task;
		}

		public LogicTaskProgress GetTaskProgress()
		{
			return m_taskProgress;
		}

		/// <summary>One of the TYPE constants.</summary>
		public int GetTaskInfoType()
		{
			return m_value24;
		}

		/// <summary>The id of the variable of a battle pass task, or the id of the event.</summary>
		public int GetId()
		{
			return m_value28;
		}

		/// <summary>The village that a building upgrade task looks at, or -1 for both.</summary>
		public int GetVillageType()
		{
			return m_value32;
		}
	}
}