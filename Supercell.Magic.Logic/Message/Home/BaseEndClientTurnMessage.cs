namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public abstract class BaseEndClientTurnMessage : PiranhaMessage
    {
        private int m_subTick;
        private int m_checksum;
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

            this.m_subTick = this.m_stream.ReadInt();
            this.m_checksum = this.m_stream.ReadInt();

            this.m_commands = new LogicArrayList<LogicCommand>();

            int count = this.m_stream.ReadInt();

            if (count > 512)
            {
                Debugger.Error(string.Format("BaseEndClientTurn::decode() command count is too high! ({0})", count));
            }

            for (int i = 0; i < count; i++)
            {
                LogicCommand command = LogicCommandManager.DecodeCommand(this.m_stream);

                // Unknown types still count.
                if (command != null)
                    this.m_commands.Add(command);
                else if (this.m_stream.GetLength() - this.m_stream.GetOffset() < sizeof(int))
                    break;
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_subTick);
            this.m_stream.WriteInt(this.m_checksum);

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

        public override void Destruct()
        {
            base.Destruct();

            this.m_subTick = 0;
            this.m_checksum = 0;
            this.m_commands = null;
        }

        public int GetSubTick()
        {
            return this.m_subTick;
        }

        public void SetSubTick(int value)
        {
            this.m_subTick = value;
        }

        public int GetChecksum()
        {
            return this.m_checksum;
        }

        public void SetChecksum(int value)
        {
            this.m_checksum = value;
        }

        public LogicArrayList<LogicCommand> GetCommands()
        {
            return this.m_commands;
        }

        public void SetCommands(LogicArrayList<LogicCommand> value)
        {
            this.m_commands = value;
        }
    }
}
