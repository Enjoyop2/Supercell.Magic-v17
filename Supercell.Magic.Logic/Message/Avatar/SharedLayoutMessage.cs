namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;
    using Supercell.Magic.Titan.Message;

    public sealed class SharedLayoutMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 21113;
        private LogicArrayList<LogicObjectPosition> m_positions;
        private int m_villageType = -1;
        private LogicLong m_lockOwnerId;

        public SharedLayoutMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            if (count > 0)
            {
                this.m_positions = new LogicArrayList<LogicObjectPosition>();
                for (int i = 0; i < count; i++)
                {
                    var position = new LogicObjectPosition();
                    position.Decode(this.m_stream);
                    this.m_positions.Add(position);
                }
            }
            this.m_villageType = this.m_stream.ReadInt();
            if (this.m_villageType == 3)
                this.m_lockOwnerId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_positions?.Size() ?? 0;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_positions[i].Encode(this.m_stream);
            this.m_stream.WriteInt(this.m_villageType);
            if (this.m_villageType == 3)
                this.m_stream.WriteLong(this.m_lockOwnerId);
        }

        public LogicArrayList<LogicObjectPosition> GetPositions() => this.m_positions;
        public void SetPositions(LogicArrayList<LogicObjectPosition> value) => this.m_positions = value;
        public int GetVillageType() => this.m_villageType;
        public void SetVillageType(int value) => this.m_villageType = value;
        public LogicLong GetLockOwnerId() => this.m_lockOwnerId;
        public void SetLockOwnerId(LogicLong value) => this.m_lockOwnerId = value;
    }
}
