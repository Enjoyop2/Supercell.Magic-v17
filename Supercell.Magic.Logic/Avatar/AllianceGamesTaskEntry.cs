using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Avatar
{
	/// <summary>v17.360.13 AllianceGamesTaskEntry: a task of the clan games and the member who works on it.</summary>
	public class AllianceGamesTaskEntry
	{
		private LogicTask m_task;
		private LogicLong m_ownerAvatarId;

		private int m_startTime;
		private int m_expirationTime;
		private int m_progress;

		public void Encode(ChecksumEncoder encoder)
		{
			m_task.Encode(encoder);
			encoder.WriteBoolean(m_ownerAvatarId != null);

			if (m_ownerAvatarId != null)
			{
				m_ownerAvatarId.Encode(encoder);
				encoder.WriteInt(m_expirationTime);
				encoder.WriteVInt(m_progress);
				encoder.WriteInt(m_startTime);
			}
		}

		public void Decode(ByteStream stream)
		{
			m_task = new LogicTask();
			m_task.Decode(stream);
			m_ownerAvatarId = null;

			if (stream.ReadBoolean())
			{
				m_ownerAvatarId = new LogicLong();
				m_ownerAvatarId.Decode(stream);
				m_expirationTime = stream.ReadInt();
				m_progress = stream.ReadVInt();
				m_startTime = stream.ReadInt();
			}
		}

		public LogicTask GetTask()
		{
			return m_task;
		}

		public void SetTask(LogicTask task)
		{
			m_task = task;
		}

		public LogicLong GetOwnerAvatarId()
		{
			return m_ownerAvatarId;
		}

		public void SetOwnerAvatarId(LogicLong ownerAvatarId)
		{
			m_ownerAvatarId = ownerAvatarId;
		}

		public int GetExpirationTime()
		{
			return m_expirationTime;
		}

		public void SetExpirationTime(int expirationTime)
		{
			m_expirationTime = expirationTime;
		}

		public int GetProgress()
		{
			return m_progress;
		}

		public void SetProgress(int progress)
		{
			m_progress = progress;
		}

		public int GetStartTime()
		{
			return m_startTime;
		}

		public void SetStartTime(int startTime)
		{
			m_startTime = startTime;
		}

		public bool IsReserved()
		{
			return m_ownerAvatarId != null;
		}
	}
}