namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode/decode at 0x100ccb744 / 0x100ccb7cc.</summary>
    public sealed class AllianceWarMemberEntryListMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 25610;

        private LogicArrayList<AllianceWarMemberEntry> m_allianceWarMemberEntryList;

        public AllianceWarMemberEntryListMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();

            if (count >= 1000)
            {
                Debugger.Error("Too many entries for alliance war member entry list message");
            }

            this.m_allianceWarMemberEntryList = null;

            if (count >= 0)
            {
                this.m_allianceWarMemberEntryList = new LogicArrayList<AllianceWarMemberEntry>(count);

                for (int i = 0; i < count; i++)
                {
                    AllianceWarMemberEntry entry = new AllianceWarMemberEntry();
                    entry.Decode(this.m_stream);
                    this.m_allianceWarMemberEntryList.Add(entry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_allianceWarMemberEntryList?.Size() ?? -1);

            if (this.m_allianceWarMemberEntryList != null)
            {
                for (int i = 0; i < this.m_allianceWarMemberEntryList.Size(); i++)
                {
                    this.m_allianceWarMemberEntryList[i].Encode(this.m_stream);
                }
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_allianceWarMemberEntryList = null;
        }

        public LogicLong GetWarId() => this.m_allianceWarMemberEntryList?.Size() > 0 ? this.m_allianceWarMemberEntryList[0].GetWarId() : null;

        public LogicArrayList<AllianceWarMemberEntry> RemoveAllianceWarMemberEntryList()
        {
            LogicArrayList<AllianceWarMemberEntry> value = this.m_allianceWarMemberEntryList;
            this.m_allianceWarMemberEntryList = null;
            return value;
        }

        public void SetAllianceWarMemberEntryList(LogicArrayList<AllianceWarMemberEntry> value) => this.m_allianceWarMemberEntryList = value;
    }
}
