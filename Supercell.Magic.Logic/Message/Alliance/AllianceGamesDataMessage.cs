namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode at 0x100c2728c.</summary>
    public sealed class AllianceGamesDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25751;

        private LogicArrayList<AllianceGamesTaskEntry> m_allianceGamesTaskList;

        public AllianceGamesDataMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
            if (this.m_stream.ReadBoolean())
            {
                int allianceGamesTaskListCount = this.m_stream.ReadInt();
                if (allianceGamesTaskListCount >= 5000)
                    Debugger.Error("Too many entries for alliance games data");
                this.m_allianceGamesTaskList = new LogicArrayList<AllianceGamesTaskEntry>();
                for (int i = 0; i < allianceGamesTaskListCount; i++)
                {
                    AllianceGamesTaskEntry entry = new AllianceGamesTaskEntry();
                    entry.Decode(this.m_stream);
                    this.m_allianceGamesTaskList.Add(entry);
                }
            }
            else
            {
                this.m_allianceGamesTaskList = null;
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_allianceGamesTaskList != null);
            if (this.m_allianceGamesTaskList != null)
            {
                int allianceGamesTaskListCount = this.m_allianceGamesTaskList.Size();
                this.m_stream.WriteInt(allianceGamesTaskListCount);
                for (int i = 0; i < allianceGamesTaskListCount; i++)
                    this.m_allianceGamesTaskList[i].Encode(this.m_stream);
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
            this.m_allianceGamesTaskList = null;
        }

        public LogicArrayList<AllianceGamesTaskEntry> GetAllianceGamesTaskList() => this.m_allianceGamesTaskList;

        public void SetAllianceGamesTaskList(LogicArrayList<AllianceGamesTaskEntry> value) => this.m_allianceGamesTaskList = value;

        public void AddAllianceGamesTaskEntry(AllianceGamesTaskEntry value)
        {
            this.m_allianceGamesTaskList ??= new LogicArrayList<AllianceGamesTaskEntry>();
            this.m_allianceGamesTaskList.Add(value);
        }

        public LogicArrayList<AllianceGamesTaskEntry> RemoveAllianceGamesTaskList()
        {
            LogicArrayList<AllianceGamesTaskEntry> value = this.m_allianceGamesTaskList;
            this.m_allianceGamesTaskList = null;
            return value;
        }
    }
}
