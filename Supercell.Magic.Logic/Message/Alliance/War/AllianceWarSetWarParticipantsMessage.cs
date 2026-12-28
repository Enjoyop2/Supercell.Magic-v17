namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode/decode at 0x100cd0114 / 0x100cd0194.</summary>
    public sealed class AllianceWarSetWarParticipantsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17998;

        private LogicArrayList<LogicLong> m_participantList;

        public AllianceWarSetWarParticipantsMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            int count = this.m_stream.ReadInt();

            if (count >= 61)
            {
                Debugger.Error("Too many participants provided");
            }

            this.m_participantList = null;

            if (count >= 0)
            {
                this.m_participantList = new LogicArrayList<LogicLong>(count);

                for (int i = 0; i < count; i++)
                {
                    this.m_participantList.Add(this.m_stream.ReadLong());
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_participantList?.Size() ?? -1);

            if (this.m_participantList != null)
            {
                for (int i = 0; i < this.m_participantList.Size(); i++)
                {
                    this.m_participantList[i].Encode(this.m_stream);
                }
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_participantList = null;
        }

        public LogicArrayList<LogicLong> GetParticipantList() => this.m_participantList;

        public void SetParticipantList(LogicArrayList<LogicLong> value) => this.m_participantList = value;
    }
}
