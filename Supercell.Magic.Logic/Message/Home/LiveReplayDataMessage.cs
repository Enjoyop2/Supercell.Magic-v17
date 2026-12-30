using Supercell.Magic.Logic.Command;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Message;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Message.Home
{
	public class LiveReplayDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 28320;

		private int m_streamEndSubtick;
		private int m_attackerSpectatorCount;
		private int m_defenderSpectatorCount;
		private LogicArrayList<LogicCommand> m_commands;

		public LiveReplayDataMessage() : this(0)
		{
			// LiveReplayDataMessage.
		}

		public LiveReplayDataMessage(short messageVersion) : base(messageVersion)
		{
			// LiveReplayDataMessage.
		}

		public override void Decode()
		{
			base.Decode();

			m_streamEndSubtick = m_stream.ReadVInt();
			m_attackerSpectatorCount = m_stream.ReadVInt();
			m_defenderSpectatorCount = m_stream.ReadVInt();

			m_commands = null;

			int count = m_stream.ReadInt();

			if (count > 512)
			{
				Debugger.Error(string.Format("LiveReplayDataMessage::decode() command count is too high! ({0})", count));
			}

			if (count > 0)
			{
				m_commands = new LogicArrayList<LogicCommand>(count);

				for (int i = 0; i < count; i++)
				{
					LogicCommand command = LogicCommandManager.DecodeCommand(m_stream);

					if (command != null)
					{
						m_commands.Add(command);
					}
				}
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteVInt(m_streamEndSubtick);
			m_stream.WriteVInt(m_attackerSpectatorCount);
			m_stream.WriteVInt(m_defenderSpectatorCount);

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

		public override short GetMessageType()
		{
			return LiveReplayDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_streamEndSubtick = 0;
			m_attackerSpectatorCount = 0;
			m_defenderSpectatorCount = 0;
			m_commands = null;
		}

		public int GetStreamEndSubtick()
		{
			return m_streamEndSubtick;
		}

		public void SetStreamEndSubtick(int value)
		{
			m_streamEndSubtick = value;
		}

		public int GetAttackerSpectatorCount()
		{
			return m_attackerSpectatorCount;
		}

		public void SetAttackerSpectatorCount(int value)
		{
			m_attackerSpectatorCount = value;
		}

		public int GetDefenderSpectatorCount()
		{
			return m_defenderSpectatorCount;
		}

		public void SetDefenderSpectatorCount(int value)
		{
			m_defenderSpectatorCount = value;
		}

		public LogicArrayList<LogicCommand> RemoveCommands()
		{
			LogicArrayList<LogicCommand> tmp = m_commands;
			m_commands = null;
			return tmp;
		}

		public void SetCommands(LogicArrayList<LogicCommand> value)
		{
			m_commands = value;
		}
	}
}