namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class AskForSuggestedAllianceMembersMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11187;

        private LogicLong m_value144;
        private LogicData m_value160;
        private LogicArrayList<LogicData> m_tags;

        public AskForSuggestedAllianceMembersMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 29;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadLong();
            this.m_value160 = ByteStreamHelper.ReadDataReference(this.m_stream);
            this.m_tags = new LogicArrayList<LogicData>();
            for (int count = this.m_stream.ReadInt(); count > 0; count--)
            {
                LogicData tag = ByteStreamHelper.ReadDataReference(this.m_stream, LogicDataType.PLAYER_TAG);
                if (tag != null)
                    this.m_tags.Add(tag);
            }
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_value144);
            ByteStreamHelper.WriteDataReference(this.m_stream, this.m_value160);
            this.m_stream.WriteInt(this.m_tags?.Size() ?? 0);
            for (int i = 0; i < (this.m_tags?.Size() ?? 0); i++)
                ByteStreamHelper.WriteDataReference(this.m_stream, this.m_tags[i]);
        }

        public LogicLong GetValue144() => this.m_value144;
        public void SetValue144(LogicLong value) => this.m_value144 = value;
        public LogicData GetValue160() => this.m_value160;
        public void SetValue160(LogicData value) => this.m_value160 = value;
        public LogicArrayList<LogicData> GetTags() => this.m_tags;
        public void SetTags(LogicArrayList<LogicData> value) => this.m_tags = value;
    }
}
