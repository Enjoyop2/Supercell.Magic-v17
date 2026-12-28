namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode/decode at 0x100ccc940 / 0x100ccc9b0.</summary>
    public sealed class AllianceWarParticipantsResultsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 27999;

        private int m_result;
        private LogicArrayList<LogicLong> m_value152 = new LogicArrayList<LogicLong>();

        public AllianceWarParticipantsResultsMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            this.m_result = this.m_stream.ReadVInt();

            if (this.m_result == 0)
            {
                int count = this.m_stream.ReadVInt();
                this.m_value152.Clear();

                for (int i = 0; i < count; i++)
                {
                    this.m_value152.Add(this.m_stream.ReadLong());
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteVInt(this.m_result);

            if (this.m_result == 0)
            {
                this.m_stream.WriteVInt(this.m_value152.Size());

                for (int i = 0; i < this.m_value152.Size(); i++)
                {
                    this.m_value152[i].Encode(this.m_stream);
                }
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();

            this.m_result = 0;
            this.m_value152 = null;
        }

        public int GetResult() => this.m_result;

        public void SetResult(int value) => this.m_result = value;

        public LogicArrayList<LogicLong> GetValue152() => this.m_value152;

        public void SetValue152(LogicArrayList<LogicLong> value) => this.m_value152 = value;
    }
}
