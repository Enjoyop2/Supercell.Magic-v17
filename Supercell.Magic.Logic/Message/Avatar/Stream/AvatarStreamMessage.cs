using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AvatarStreamMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25418;

		private LogicArrayList<AvatarStreamEntry> m_streamEntries;

		public AvatarStreamMessage() : this(0)
		{
			// AvatarStreamMessage.
		}

		public AvatarStreamMessage(short messageVersion) : base(messageVersion)
		{
			// AvatarStreamMessage.
		}

		public override void Decode()
		{
			base.Decode();

			int count = m_stream.ReadInt();

			m_streamEntries = null;

			if (count > -1)
			{
				m_streamEntries = new LogicArrayList<AvatarStreamEntry>(count);

				for (int i = 0; i < count; i++)
				{
					AvatarStreamEntry streamEntry = AvatarStreamEntryFactory.CreateStreamEntryByType((AvatarStreamEntryType)m_stream.ReadInt());
					streamEntry.Decode(m_stream);
					m_streamEntries.Add(streamEntry);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			if (m_streamEntries != null)
			{
				m_stream.WriteInt(m_streamEntries.Size());

				for (int i = 0; i < m_streamEntries.Size(); i++)
				{
					m_stream.WriteInt((int)m_streamEntries[i].GetStreamEntryType());
					m_streamEntries[i].Encode(m_stream);
				}
			}
			else
			{
				m_stream.WriteInt(-1);
			}
		}

		public override short GetMessageType()
		{
			return AvatarStreamMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamEntries = null;
		}

		public LogicArrayList<AvatarStreamEntry> RemoveStreamEntries()
		{
			LogicArrayList<AvatarStreamEntry> tmp = m_streamEntries;
			m_streamEntries = null;
			return tmp;
		}

		public void SetStreamEntries(LogicArrayList<AvatarStreamEntry> value)
		{
			m_streamEntries = value;
		}
	}
}