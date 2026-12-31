namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AskForPlayingFacebookFriendsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 15128;

        private LogicArrayList<string> m_facebookIds;

        public AskForPlayingFacebookFriendsMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            if (count >= 0 && count <= 10000)
            {
                this.m_facebookIds ??= new LogicArrayList<string>(count);
                for (int i = 0; i < count; i++)
                    this.m_facebookIds.Add(this.m_stream.ReadString(900000));
            }
            else
            {
                this.m_facebookIds = null;
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_facebookIds?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteString(this.m_facebookIds[i]);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 26;

        public LogicArrayList<string> GetFacebookIds() => this.m_facebookIds;
        public void SetFacebookIds(LogicArrayList<string> value) => this.m_facebookIds = value;
    }
}
