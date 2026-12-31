namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class HomeUpdateCapitalHousePartsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 19758;

        private LogicArrayList<LogicData> m_houseParts = new LogicArrayList<LogicData>();

        public HomeUpdateCapitalHousePartsMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicArrayList<LogicData> GetHouseParts() => this.m_houseParts;

        public void SetHouseParts(LogicArrayList<LogicData> value) => this.m_houseParts = value;

        public override void Decode()
        {
            base.Decode();
            this.m_houseParts.Clear();
            int count = this.m_stream.ReadVInt();
            if (count > 16)
                Debugger.Error("Too many items in array decode.");
            for (int i = 0; i < count; i++)
                this.m_houseParts.Add(ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.BUILDING_PART));
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteVInt(this.m_houseParts.Size());
            for (int i = 0; i < this.m_houseParts.Size(); i++)
                ByteStreamHelper.WriteDataReference(this.m_stream, this.m_houseParts[i]);
        }
    }
}
