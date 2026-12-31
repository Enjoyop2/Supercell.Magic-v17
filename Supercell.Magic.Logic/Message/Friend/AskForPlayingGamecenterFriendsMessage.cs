namespace Supercell.Magic.Logic.Message.Friend
{
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    public sealed class AskForPlayingGamecenterFriendsMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11371;

        private LogicArrayList<string> m_gamecenterIds;

        public AskForPlayingGamecenterFriendsMessage() : base(0) { }

        public override void Decode()
        {
            base.Decode();
            int count = this.m_stream.ReadInt();
            if (count >= 0 && count <= 10000)
            {
                this.m_gamecenterIds ??= new LogicArrayList<string>(count);
                for (int i = 0; i < count; i++)
                    this.m_gamecenterIds.Add(this.m_stream.ReadString(900000));
            }
            else
            {
                this.m_gamecenterIds = null;
            }
        }

        public override void Encode()
        {
            base.Encode();
            int count = this.m_gamecenterIds?.Size() ?? -1;
            this.m_stream.WriteInt(count);
            for (int i = 0; i < count; i++)
                this.m_stream.WriteString(this.m_gamecenterIds[i]);
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 26;

        public LogicArrayList<string> GetGamecenterIds() => this.m_gamecenterIds;
        public void SetGamecenterIds(LogicArrayList<string> value) => this.m_gamecenterIds = value;
    }
}
