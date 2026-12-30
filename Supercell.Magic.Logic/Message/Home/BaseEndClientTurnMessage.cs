using Supercell.Magic.Logic.Command;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Home
{
	public abstract class BaseEndClientTurnMessage : PiranhaMessage
	{
		private int i_subTick;
		private int i_checksum;
		private LogicArrayList<LogicCommand> m_commands;

		protected BaseEndClientTurnMessage() : this(0)
		{
			// BaseEndClientTurnMessage.
		}

		protected BaseEndClientTurnMessage(short messageVersion) : base(messageVersion)
		{
			// BaseEndClientTurnMessage.
		}

		public override void Decode()
		{
			base.Decode();

			i_subTick = m_stream.ReadInt();
			i_checksum = m_stream.ReadInt();

			m_commands = new LogicArrayList<LogicCommand>();

			int count = m_stream.ReadInt();

			if (count > 512)
			{
				Debugger.Error(string.Format("BaseEndClientTurn::decode() command count is too high! ({0})", count));
			}

			for (int i = 0; i < count; i++)
			{
				LogicCommand command = LogicCommandManager.DecodeCommand(m_stream);

				// The bytes after an unknown command cannot be read as commands.
				if (command == null)
				{
					break;
				}

				m_commands.Add(command);
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_subTick);
			m_stream.WriteInt(i_checksum);

			if (m_commands != null)
			{
				m_stream.WriteInt(m_commands.Size());

				for (int i = 0; i < m_commands.Size(); i++)
				{
					LogicCommandManager.EncodeCommand(m_stream, m_commands[i]);
				}
			}
			else
			{
				m_stream.WriteInt(0);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			i_subTick = 0;
			i_checksum = 0;
			m_commands = null;
		}

		public int GetSubTick()
		{
			return i_subTick;
		}

		public void SetSubTick(int value)
		{
			i_subTick = value;
		}

		public int GetChecksum()
		{
			return i_checksum;
		}

		public void SetChecksum(int value)
		{
			i_checksum = value;
		}

		public LogicArrayList<LogicCommand> GetCommands()
		{
			return m_commands;
		}

		public void SetCommands(LogicArrayList<LogicCommand> value)
		{
			m_commands = value;
		}
	}
}