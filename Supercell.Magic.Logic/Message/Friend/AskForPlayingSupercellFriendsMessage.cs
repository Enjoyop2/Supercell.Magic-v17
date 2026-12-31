namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AskForPlayingSupercellFriendsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10517;

        private LogicArrayList<string> m_supercellIds;

        public AskForPlayingSupercellFriendsMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            if (count >= 0 && count <= 10000)
            {
                this.m_supercellIds ??= new LogicArrayList<string>(count);
                for (int i = 0; i < count; i++)
                    this.m_supercellIds.Add(this.m_stream.ReadString(900000));
            }
            else
            {
                this.m_supercellIds = null;
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_supercellIds?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteString(this.m_supercellIds[i]);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 26;

        public LogicArrayList<string> GetSupercellIds() => this.m_supercellIds;
        public void SetSupercellIds(LogicArrayList<string> value) => this.m_supercellIds = value;
    }
}
