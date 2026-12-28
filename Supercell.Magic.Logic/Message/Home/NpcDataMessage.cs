namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Home;
    using Supercell.Magic.Titan.Message;

    public class NpcDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 24346;

        private int m_secondsSinceLastSave;
        private int m_currentTimestamp;
        private LogicClientHome m_logicClientHome;
        private LogicClientAvatar m_logicClientAvatar;
        private LogicNpcAvatar m_logicNpcAvatar;
        private bool m_npcDuel;

        public NpcDataMessage() : this(0)
        {
            // NpcDataMessage.
        }

        public NpcDataMessage(short messageVersion) : base(messageVersion)
        {
            this.m_currentTimestamp = -1;
        }

        public override void Decode()
        {
            base.Decode();

            this.m_secondsSinceLastSave = this.m_stream.ReadInt();
            this.m_currentTimestamp = this.m_stream.ReadInt();

            this.m_logicClientHome = new LogicClientHome();
            this.m_logicClientHome.Decode(this.m_stream);

            this.m_logicClientAvatar = new LogicClientAvatar();
            this.m_logicClientAvatar.Decode(this.m_stream);

            this.m_logicNpcAvatar = new LogicNpcAvatar();
            this.m_logicNpcAvatar.Decode(this.m_stream);

            this.m_npcDuel = this.m_stream.ReadBoolean();
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_secondsSinceLastSave);
            this.m_stream.WriteInt(this.m_currentTimestamp);
            this.m_logicClientHome.Encode(this.m_stream);
            this.m_logicClientAvatar.Encode(this.m_stream);
            this.m_logicNpcAvatar.Encode(this.m_stream);
            this.m_stream.WriteBoolean(this.m_npcDuel);
        }

        public override short GetMessageType()
        {
            return NpcDataMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_secondsSinceLastSave = 0;
            this.m_currentTimestamp = -1;
            this.m_logicClientHome = null;
            this.m_logicClientAvatar = null;
            this.m_logicNpcAvatar = null;
            this.m_npcDuel = false;
        }

        public int GetSecondsSinceLastSave()
        {
            return this.m_secondsSinceLastSave;
        }

        public void SetSecondsSinceLastSave(int value)
        {
            this.m_secondsSinceLastSave = value;
        }

        public int GetCurrentTimestamp()
        {
            return this.m_currentTimestamp;
        }

        public void SetCurrentTimestamp(int value)
        {
            this.m_currentTimestamp = value;
        }

        public LogicClientHome RemoveLogicClientHome()
        {
            LogicClientHome tmp = this.m_logicClientHome;
            this.m_logicClientHome = null;
            return tmp;
        }

        public void SetLogicClientHome(LogicClientHome value)
        {
            this.m_logicClientHome = value;
        }

        public LogicClientAvatar RemoveLogicClientAvatar()
        {
            LogicClientAvatar tmp = this.m_logicClientAvatar;
            this.m_logicClientAvatar = null;
            return tmp;
        }

        public void SetLogicClientAvatar(LogicClientAvatar value)
        {
            this.m_logicClientAvatar = value;
        }

        public LogicNpcAvatar RemoveLogicNpcAvatar()
        {
            LogicNpcAvatar tmp = this.m_logicNpcAvatar;
            this.m_logicNpcAvatar = null;
            return tmp;
        }

        public void SetLogicNpcAvatar(LogicNpcAvatar value)
        {
            this.m_logicNpcAvatar = value;
        }

        public bool IsNpcDuel()
        {
            return this.m_npcDuel;
        }

        public void SetNpcDuel(bool value)
        {
            this.m_npcDuel = value;
        }
    }
}