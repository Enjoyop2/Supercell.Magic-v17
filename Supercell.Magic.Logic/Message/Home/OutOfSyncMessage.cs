using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class OutOfSyncMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 29388;

		private int i_subtick;
		private int i_clientChecksum;
		private int i_serverChecksum;

		private LogicJSONObject m_debugJSON;

		public OutOfSyncMessage() : this(0)
		{
			// OutOfSyncMessage.
		}

		public OutOfSyncMessage(short messageVersion) : base(messageVersion)
		{
			// OutOfSyncMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_serverChecksum = m_stream.ReadInt();
			i_clientChecksum = m_stream.ReadInt();
			i_subtick = m_stream.ReadInt();

			if (m_stream.ReadBoolean())
			{
				string json = m_stream.ReadString(900000);

				if (json != null)
				{
					m_debugJSON = LogicJSONParser.ParseObject(json);
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_serverChecksum);
			m_stream.WriteInt(i_clientChecksum);
			m_stream.WriteInt(i_subtick);

			if (m_debugJSON != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteString(LogicJSONParser.CreateJSONString(m_debugJSON, 1024));
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return OutOfSyncMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_debugJSON = null;
		}

		public int GetServerChecksum()
		{
			return i_serverChecksum;
		}

		public void SetServerChecksum(int value)
		{
			i_serverChecksum = value;
		}

		public int GetClientChecksum()
		{
			return i_clientChecksum;
		}

		public void SetClientChecksum(int value)
		{
			i_clientChecksum = value;
		}

		public int GetSubTick()
		{
			return i_subtick;
		}

		public void SetSubTick(int value)
		{
			i_subtick = value;
		}

		public LogicJSONObject RemoveDebugJSON()
		{
			LogicJSONObject tmp = m_debugJSON;
			m_debugJSON = null;
			return tmp;
		}

		public void SetDebugJSON(LogicJSONObject json)
		{
			m_debugJSON = json;
		}
	}
}