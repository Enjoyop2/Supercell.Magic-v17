namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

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

            this.m_streamEndSubtick = this.m_stream.ReadVInt();
            this.m_attackerSpectatorCount = this.m_stream.ReadVInt();
            this.m_defenderSpectatorCount = this.m_stream.ReadVInt();

            this.m_commands = null;

            int count = this.m_stream.ReadInt();

            if (count > 512)
            {
                Debugger.Error(string.Format("LiveReplayDataMessage::decode() command count is too high! ({0})", count));
            }

            if (count > 0)
            {
                this.m_commands = new LogicArrayList<LogicCommand>(count);

                for (int i = 0; i < count; i++)
                {
                    LogicCommand command = LogicCommandManager.DecodeCommand(this.m_stream);

                    if (command != null)
                    {
                        this.m_commands.Add(command);
                    }
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteVInt(this.m_streamEndSubtick);
            this.m_stream.WriteVInt(this.m_attackerSpectatorCount);
            this.m_stream.WriteVInt(this.m_defenderSpectatorCount);

            if (this.m_commands != null)
            {
                this.m_stream.WriteInt(this.m_commands.Size());

                for (int i = 0; i < this.m_commands.Size(); i++)
                {
                    LogicCommandManager.EncodeCommand(this.m_stream, this.m_commands[i]);
                }
            }
            else
            {
                this.m_stream.WriteInt(0);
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

            this.m_streamEndSubtick = 0;
            this.m_attackerSpectatorCount = 0;
            this.m_defenderSpectatorCount = 0;
            this.m_commands = null;
        }

        public int GetStreamEndSubtick()
        {
            return this.m_streamEndSubtick;
        }

        public void SetStreamEndSubtick(int value)
        {
            this.m_streamEndSubtick = value;
        }

        public int GetAttackerSpectatorCount()
        {
            return this.m_attackerSpectatorCount;
        }

        public void SetAttackerSpectatorCount(int value)
        {
            this.m_attackerSpectatorCount = value;
        }

        public int GetDefenderSpectatorCount()
        {
            return this.m_defenderSpectatorCount;
        }

        public void SetDefenderSpectatorCount(int value)
        {
            this.m_defenderSpectatorCount = value;
        }

        public LogicArrayList<LogicCommand> RemoveCommands()
        {
            LogicArrayList<LogicCommand> tmp = this.m_commands;
            this.m_commands = null;
            return tmp;
        }

        public void SetCommands(LogicArrayList<LogicCommand> value)
        {
            this.m_commands = value;
        }
    }
}