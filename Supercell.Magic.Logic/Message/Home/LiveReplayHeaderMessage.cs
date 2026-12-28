namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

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

            this.m_replayHeaderJSONUncompressed = this.m_stream.ReadString(900000);
            this.m_compressedReplayHeaderJSON = this.m_stream.ReadBytes(this.m_stream.ReadBytesLength(), 900000);
            this.m_initialStreamEndSubtick = this.m_stream.ReadInt();

            this.m_initialCommands = null;

            int count = this.m_stream.ReadInt();

            if (count > 512)
            {
                Debugger.Error(string.Format("LiveReplayDataMessage::decode() command count is too high! ({0})", count));
            }

            if (count > 0)
            {
                this.m_initialCommands = new LogicArrayList<LogicCommand>(count);

                for (int i = 0; i < count; i++)
                {
                    LogicCommand command = LogicCommandManager.DecodeCommand(this.m_stream);

                    if (command != null)
                    {
                        this.m_initialCommands.Add(command);
                    }
                }
            }

            this.m_value180 = this.m_stream.ReadInt();

            if (this.m_stream.ReadBoolean())
            {
                this.m_capitalContext = new CapitalLoadingContext();
                this.m_capitalContext.Decode(this.m_stream);
            }

            if (this.m_stream.ReadBoolean())
            {
                this.m_raidId = this.m_stream.ReadLong();
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteString(this.m_replayHeaderJSONUncompressed);
            this.m_stream.WriteBytes(this.m_compressedReplayHeaderJSON, this.GetCompressedReplayHeaderJSONLen());
            this.m_stream.WriteInt(this.m_initialStreamEndSubtick);

            if (this.m_initialCommands != null)
            {
                this.m_stream.WriteInt(this.m_initialCommands.Size());

                for (int i = 0; i < this.m_initialCommands.Size(); i++)
                {
                    LogicCommandManager.EncodeCommand(this.m_stream, this.m_initialCommands[i]);
                }
            }
            else
            {
                this.m_stream.WriteInt(0);
            }

            this.m_stream.WriteInt(this.m_value180);

            if (this.m_capitalContext != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_capitalContext.Encode(this.m_stream);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }

            if (this.m_raidId != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_stream.WriteLong(this.m_raidId);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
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

            this.m_replayHeaderJSONUncompressed = null;
            this.m_compressedReplayHeaderJSON = null;
            this.m_initialStreamEndSubtick = 0;
            this.m_initialCommands = null;
            this.m_value180 = 0;
            this.m_capitalContext = null;
            this.m_raidId = null;
        }

        public string RemoveReplayHeaderJSONUncompressed()
        {
            string tmp = this.m_replayHeaderJSONUncompressed;
            this.m_replayHeaderJSONUncompressed = null;
            return tmp;
        }

        public void SetReplayHeaderJSONUncompressed(string value)
        {
            this.m_replayHeaderJSONUncompressed = value;
        }

        public byte[] RemoveCompressedReplayHeaderJSON()
        {
            byte[] tmp = this.m_compressedReplayHeaderJSON;
            this.m_compressedReplayHeaderJSON = null;
            return tmp;
        }

        public void SetCompressedReplayHeaderJSON(byte[] value)
        {
            this.m_compressedReplayHeaderJSON = value;
        }

        public int GetInitialStreamEndSubtick()
        {
            return this.m_initialStreamEndSubtick;
        }

        public void SetInitialStreamEndSubtick(int value)
        {
            this.m_initialStreamEndSubtick = value;
        }

        public LogicArrayList<LogicCommand> RemoveInitialCommands()
        {
            LogicArrayList<LogicCommand> tmp = this.m_initialCommands;
            this.m_initialCommands = null;
            return tmp;
        }

        public void SetInitialCommands(LogicArrayList<LogicCommand> value)
        {
            this.m_initialCommands = value;
        }

        public int GetValue180()
        {
            return this.m_value180;
        }

        public void SetValue180(int value)
        {
            this.m_value180 = value;
        }

        public CapitalLoadingContext RemoveCapitalContext()
        {
            CapitalLoadingContext tmp = this.m_capitalContext;
            this.m_capitalContext = null;
            return tmp;
        }

        public void SetCapitalContext(CapitalLoadingContext value)
        {
            this.m_capitalContext = value;
        }

        public LogicLong RemoveRaidId()
        {
            LogicLong tmp = this.m_raidId;
            this.m_raidId = null;
            return tmp;
        }

        public void SetRaidId(LogicLong value)
        {
            this.m_raidId = value;
        }

        public int GetCompressedReplayHeaderJSONLen()
        {
            return this.m_compressedReplayHeaderJSON != null ? this.m_compressedReplayHeaderJSON.Length : 0;
        }
    }
}