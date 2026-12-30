using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Avatar
{
	public class AvatarOnlineStatusListMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 22287;

		private LogicArrayList<int> m_statusList;
		private LogicArrayList<LogicLong> m_avatarIdList;
		private int i_listType;

		public AvatarOnlineStatusListMessage() : this(0)
		{
			// AvatarOnlineStatusListMessage.
		}

		public AvatarOnlineStatusListMessage(short messageVersion) : base(messageVersion)
		{
			m_statusList = new LogicArrayList<int>();
			m_avatarIdList = new LogicArrayList<LogicLong>();
		}

		public override void Decode()
		{
			base.Decode();

			for (int i = 0, count = m_stream.ReadVInt(); i < count; i++)
			{
				m_statusList.Add(m_stream.ReadVInt());
				m_avatarIdList.Add(m_stream.ReadLong());
			}

			if (!m_stream.IsAtEnd())
			{
				i_listType = m_stream.ReadVInt();
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteVInt(m_statusList.Size());

			for (int i = 0; i < m_statusList.Size(); i++)
			{
				m_stream.WriteVInt(m_statusList[i]);
				m_stream.WriteLong(m_avatarIdList[i]);
			}

			m_stream.WriteVInt(i_listType);
		}

		public override short GetMessageType()
		{
			return AvatarOnlineStatusListMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_statusList = new LogicArrayList<int>();
			m_avatarIdList = new LogicArrayList<LogicLong>();
			i_listType = 0;
		}

		public LogicArrayList<int> GetStatusList()
		{
			return m_statusList;
		}

		public void SetStatusList(LogicArrayList<int> value)
		{
			m_statusList = value;
		}

		public LogicArrayList<LogicLong> GetAvatarIdList()
		{
			return m_avatarIdList;
		}

		public void SetAvatarIdList(LogicArrayList<LogicLong> value)
		{
			m_avatarIdList = value;
		}

		public int GetListType()
		{
			return i_listType;
		}

		public void SetListType(int value)
		{
			i_listType = value;
		}
	}
}