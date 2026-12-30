using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceStreamMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23825;

		private int i_ownAgeInClanInSeconds;
		private LogicArrayList<StreamEntry> m_streamEntries;

		public AllianceStreamMessage() : this(0)
		{
			// AllianceStreamMessage.
		}

		public AllianceStreamMessage(short messageVersion) : base(messageVersion)
		{
			// AllianceStreamMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_ownAgeInClanInSeconds = m_stream.ReadInt();

			int count = m_stream.ReadInt();

			if (count > -1)
			{
				m_streamEntries = new LogicArrayList<StreamEntry>(count);

				for (int i = 0; i < count; i++)
				{
					StreamEntry streamEntry = StreamEntryFactory.CreateStreamEntryByType((StreamEntryType)m_stream.ReadInt());
					streamEntry.Decode(m_stream);
					m_streamEntries.Add(streamEntry);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_ownAgeInClanInSeconds);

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
			return AllianceStreamMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 11;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_ownAgeInClanInSeconds = 0;
			m_streamEntries = null;
		}

		public int GetOwnAgeInClanInSeconds()
		{
			return i_ownAgeInClanInSeconds;
		}

		public void SetOwnAgeInClanInSeconds(int value)
		{
			i_ownAgeInClanInSeconds = value;
		}

		public void SetStreamEntries(LogicArrayList<StreamEntry> value)
		{
			m_streamEntries = value;
		}

		public LogicArrayList<StreamEntry> RemoveStreamEntries()
		{
			LogicArrayList<StreamEntry> tmp = m_streamEntries;
			m_streamEntries = null;
			return tmp;
		}
	}
}