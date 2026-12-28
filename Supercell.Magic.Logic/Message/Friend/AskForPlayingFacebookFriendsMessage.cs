namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AskForPlayingFacebookFriendsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15128;

        private LogicArrayList<string> m_value144;

        public AskForPlayingFacebookFriendsMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            this.m_value144 = null;
            if (count >= 0 && count <= 10000)
            {
                this.m_value144 = new LogicArrayList<string>(count);
                for (int i = 0; i < count; i++)
                    this.m_value144.Add(this.m_stream.ReadString(900000));
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_value144?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteString(this.m_value144[i]);
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 26;

        public LogicArrayList<string> GetValue144() => this.m_value144;
        public void SetValue144(LogicArrayList<string> value) => this.m_value144 = value;
    }
}
