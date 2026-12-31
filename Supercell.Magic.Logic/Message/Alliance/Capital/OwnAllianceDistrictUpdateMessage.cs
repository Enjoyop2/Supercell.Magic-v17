namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class OwnAllianceDistrictUpdateMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 26865;

        private LogicLong m_lockedForEditingByAvatarId;
        private int m_value144;

        public OwnAllianceDistrictUpdateMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;

        public LogicLong GetLockedForEditingByAvatarId() => this.m_lockedForEditingByAvatarId;

        public void SetLockedForEditingByAvatarId(LogicLong value) => this.m_lockedForEditingByAvatarId = value;

        public int GetValue144() => this.m_value144;

        public void SetValue144(int value) => this.m_value144 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_lockedForEditingByAvatarId = this.m_stream.ReadBoolean() ? this.m_stream.ReadLong() : null;
            this.m_value144 = this.m_stream.ReadVInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteBoolean(this.m_lockedForEditingByAvatarId != null);
            if (this.m_lockedForEditingByAvatarId != null)
                this.m_stream.WriteLong(this.m_lockedForEditingByAvatarId);
            this.m_stream.WriteVInt(this.m_value144);
        }
    }
}
