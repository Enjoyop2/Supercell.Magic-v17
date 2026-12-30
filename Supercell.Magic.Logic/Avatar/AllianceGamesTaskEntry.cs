using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Avatar
{
	/// <summary>v17.360.13 AllianceGamesTaskEntry: a task of the clan games and the member who works on it.</summary>
	public class AllianceGamesTaskEntry
	{
		private int
			i_startTime,
			i_expirationTime,
			i_progress;

		private LogicTask m_task;
		private LogicLong m_ownerAvatarId;

		public void Encode(ChecksumEncoder encoder)
		{
			m_task.Encode(encoder);
			encoder.WriteBoolean(m_ownerAvatarId != null);

			if (m_ownerAvatarId != null)
			{
				m_ownerAvatarId.Encode(encoder);
				encoder.WriteInt(i_expirationTime);
				encoder.WriteVInt(i_progress);
				encoder.WriteInt(i_startTime);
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
				i_expirationTime = stream.ReadInt();
				i_progress = stream.ReadVInt();
				i_startTime = stream.ReadInt();
			}
		}

		public LogicTask GetTask() =>
			m_task;

		public void SetTask(LogicTask task)
		{
			m_task = task;
		}

		public LogicLong GetOwnerAvatarId() =>
			m_ownerAvatarId;

		public void SetOwnerAvatarId(LogicLong ownerAvatarId)
		{
			m_ownerAvatarId = ownerAvatarId;
		}

		public int GetExpirationTime() =>
			i_expirationTime;

		public void SetExpirationTime(int expirationTime)
		{
			i_expirationTime = expirationTime;
		}

		public int GetProgress() =>
			i_progress;

		public void SetProgress(int progress)
		{
			i_progress = progress;
		}

		public int GetStartTime() =>
			i_startTime;

		public void SetStartTime(int startTime)
		{
			i_startTime = startTime;
		}

		public bool IsReserved() =>
			m_ownerAvatarId != null;
	}
}