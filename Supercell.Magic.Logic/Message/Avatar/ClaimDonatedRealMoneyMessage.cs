namespace Supercell.Magic.Logic.Message.Avatar
{
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Message;

    public sealed class ClaimDonatedRealMoneyMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11415;

        private LogicLong m_avatarStreamEntryId = new LogicLong();

        public ClaimDonatedRealMoneyMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public LogicLong GetAvatarStreamEntryId() => this.m_avatarStreamEntryId;

        public void SetAvatarStreamEntryId(LogicLong value) => this.m_avatarStreamEntryId = value;

        public override void Decode()
        {
            base.Decode();
            this.m_avatarStreamEntryId = this.m_stream.ReadLong();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteLong(this.m_avatarStreamEntryId);
        }
    }
}
