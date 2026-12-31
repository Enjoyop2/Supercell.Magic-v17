namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AskForPlayingTencentFriendsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10366;

        private LogicArrayList<string> m_openIds;

        public AskForPlayingTencentFriendsMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadVInt();
            if (count >= 0 && count <= 10000)
            {
                this.m_openIds ??= new LogicArrayList<string>(count);
                for (int i = 0; i < count; i++)
                    this.m_openIds.Add(this.m_stream.ReadStringReference(900000));
            }
            else
            {
                this.m_openIds = null;
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_openIds?.Size() ?? -1;
            this.m_stream.WriteVInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteStringReference(this.m_openIds[i]);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 26;

        public LogicArrayList<string> GetOpenIds() => this.m_openIds;
        public void SetOpenIds(LogicArrayList<string> value) => this.m_openIds = value;
    }
}
