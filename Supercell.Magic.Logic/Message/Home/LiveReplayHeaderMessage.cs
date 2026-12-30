using Supercell.Magic.Logic.Command;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Home
{
	public class LiveReplayHeaderMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 23709;

		private string m_replayHeaderJSONUncompressed;
		private byte[] m_compressedReplayHeaderJSON;
		private int m_initialStreamEndSubtick;
		private LogicArrayList<LogicCommand> m_initialCommands;
		private int m_value180;
		private CapitalLoadingContext m_capitalContext;
		private LogicLong m_raidId;

		public LiveReplayHeaderMessage() : this(0)
		{
			// LiveReplayHeaderMessage.
		}

		public LiveReplayHeaderMessage(short messageVersion) : base(messageVersion)
		{
			// LiveReplayHeaderMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_replayHeaderJSONUncompressed = m_stream.ReadString(900000);
			m_compressedReplayHeaderJSON = m_stream.ReadBytes(m_stream.ReadBytesLength(), 900000);
			m_initialStreamEndSubtick = m_stream.ReadInt();

			m_initialCommands = null;

			int count = m_stream.ReadInt();

			if (count > 512)
			{
				Debugger.Error(string.Format("LiveReplayDataMessage::decode() command count is too high! ({0})", count));
			}

			if (count > 0)
			{
				m_initialCommands = new LogicArrayList<LogicCommand>(count);

				for (int i = 0; i < count; i++)
				{
					LogicCommand command = LogicCommandManager.DecodeCommand(m_stream);

					if (command != null)
					{
						m_initialCommands.Add(command);
					}
				}
			}

			m_value180 = m_stream.ReadInt();

			if (m_stream.ReadBoolean())
			{
				m_capitalContext = new CapitalLoadingContext();
				m_capitalContext.Decode(m_stream);
			}

			if (m_stream.ReadBoolean())
			{
				m_raidId = m_stream.ReadLong();
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteString(m_replayHeaderJSONUncompressed);
			m_stream.WriteBytes(m_compressedReplayHeaderJSON, GetCompressedReplayHeaderJSONLen());
			m_stream.WriteInt(m_initialStreamEndSubtick);

			if (m_initialCommands != null)
			{
				m_stream.WriteInt(m_initialCommands.Size());

				for (int i = 0; i < m_initialCommands.Size(); i++)
				{
					LogicCommandManager.EncodeCommand(m_stream, m_initialCommands[i]);
				}
			}
			else
			{
				m_stream.WriteInt(0);
			}

			m_stream.WriteInt(m_value180);

			if (m_capitalContext != null)
			{
				m_stream.WriteBoolean(true);
				m_capitalContext.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			if (m_raidId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_raidId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}
		}

		public override short GetMessageType()
		{
			return LiveReplayHeaderMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_replayHeaderJSONUncompressed = null;
			m_compressedReplayHeaderJSON = null;
			m_initialStreamEndSubtick = 0;
			m_initialCommands = null;
			m_value180 = 0;
			m_capitalContext = null;
			m_raidId = null;
		}

		public string RemoveReplayHeaderJSONUncompressed()
		{
			string tmp = m_replayHeaderJSONUncompressed;
			m_replayHeaderJSONUncompressed = null;
			return tmp;
		}

		public void SetReplayHeaderJSONUncompressed(string value)
		{
			m_replayHeaderJSONUncompressed = value;
		}

		public byte[] RemoveCompressedReplayHeaderJSON()
		{
			byte[] tmp = m_compressedReplayHeaderJSON;
			m_compressedReplayHeaderJSON = null;
			return tmp;
		}

		public void SetCompressedReplayHeaderJSON(byte[] value)
		{
			m_compressedReplayHeaderJSON = value;
		}

		public int GetInitialStreamEndSubtick()
		{
			return m_initialStreamEndSubtick;
		}

		public void SetInitialStreamEndSubtick(int value)
		{
			m_initialStreamEndSubtick = value;
		}

		public LogicArrayList<LogicCommand> RemoveInitialCommands()
		{
			LogicArrayList<LogicCommand> tmp = m_initialCommands;
			m_initialCommands = null;
			return tmp;
		}

		public void SetInitialCommands(LogicArrayList<LogicCommand> value)
		{
			m_initialCommands = value;
		}

		public int GetValue180()
		{
			return m_value180;
		}

		public void SetValue180(int value)
		{
			m_value180 = value;
		}

		public CapitalLoadingContext RemoveCapitalContext()
		{
			CapitalLoadingContext tmp = m_capitalContext;
			m_capitalContext = null;
			return tmp;
		}

		public void SetCapitalContext(CapitalLoadingContext value)
		{
			m_capitalContext = value;
		}

		public LogicLong RemoveRaidId()
		{
			LogicLong tmp = m_raidId;
			m_raidId = null;
			return tmp;
		}

		public void SetRaidId(LogicLong value)
		{
			m_raidId = value;
		}

		public int GetCompressedReplayHeaderJSONLen()
		{
			return m_compressedReplayHeaderJSON != null ? m_compressedReplayHeaderJSON.Length : 0;
		}
	}
}