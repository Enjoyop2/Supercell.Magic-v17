namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicObjectPosition
    {
        private LogicData m_data;
        private int m_x;
        private int m_y;
        private int m_stage;
        private bool m_value21;
        private bool m_value20;
        private bool m_value22;
        private int m_value24;
        private int m_value28;
        private int m_value32;
        private int m_value36;
        private int m_value40;

        public void Decode(ByteStream stream)
        {
            this.m_data = ByteStreamHelper.ReadDataReference(stream);
            this.m_x = stream.ReadVInt();
            this.m_y = stream.ReadVInt();
            this.m_stage = stream.ReadVInt();
            this.m_value21 = stream.ReadBoolean();
            this.m_value20 = stream.ReadBoolean();
            this.m_value22 = stream.ReadBoolean();
            this.m_value24 = stream.ReadVInt();
            this.m_value28 = stream.ReadVInt();
            this.m_value32 = stream.ReadVInt();
            this.m_value36 = stream.ReadVInt();
            this.m_value40 = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_data);
            encoder.WriteVInt(this.m_x);
            encoder.WriteVInt(this.m_y);
            encoder.WriteVInt(this.m_stage);
            encoder.WriteBoolean(this.m_value21);
            encoder.WriteBoolean(this.m_value20);
            encoder.WriteBoolean(this.m_value22);
            encoder.WriteVInt(this.m_value24);
            encoder.WriteVInt(this.m_value28);
            encoder.WriteVInt(this.m_value32);
            encoder.WriteVInt(this.m_value36);
            encoder.WriteVInt(this.m_value40);
        }

        public LogicData GetData() => this.m_data;
        public void SetData(LogicData value) => this.m_data = value;
        public int GetX() => this.m_x;
        public void SetX(int value) => this.m_x = value;
        public int GetY() => this.m_y;
        public void SetY(int value) => this.m_y = value;
        public int GetStage() => this.m_stage;
        public void SetStage(int value) => this.m_stage = value;
        public bool GetValue21() => this.m_value21;
        public void SetValue21(bool value) => this.m_value21 = value;
        public bool GetValue20() => this.m_value20;
        public void SetValue20(bool value) => this.m_value20 = value;
        public bool GetValue22() => this.m_value22;
        public void SetValue22(bool value) => this.m_value22 = value;
        public int GetValue24() => this.m_value24;
        public void SetValue24(int value) => this.m_value24 = value;
        public int GetValue28() => this.m_value28;
        public void SetValue28(int value) => this.m_value28 = value;
        public int GetValue32() => this.m_value32;
        public void SetValue32(int value) => this.m_value32 = value;
        public int GetValue36() => this.m_value36;
        public void SetValue36(int value) => this.m_value36 = value;
        public int GetValue40() => this.m_value40;
        public void SetValue40(int value) => this.m_value40 = value;
    }
}
