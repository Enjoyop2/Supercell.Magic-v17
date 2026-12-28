namespace Supercell.Magic.Servers.Core.Network.Message.Request
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AvatarResponseMessage : ServerResponseMessage
    {
        public int Activity { get; set; }
        public LogicLong LiveReplayId { get; set; }
        public LogicClientAvatar LogicClientAvatar { get; set; }
        
        public override void Encode(ByteStream stream)
        {
            if (this.Success)
            {
                this.LogicClientAvatar.Encode(stream);
                stream.WriteBoolean(this.LiveReplayId != null);
                if (this.LiveReplayId != null)
                    stream.WriteLong(this.LiveReplayId);
                stream.WriteVInt(this.Activity);
            }
        }

        public override void Decode(ByteStream stream)
        {
            if (this.Success)
            {
                this.LogicClientAvatar = new LogicClientAvatar();
                this.LogicClientAvatar.Decode(stream);
                this.LiveReplayId = stream.ReadBoolean() ? stream.ReadLong() : null;
                this.Activity = stream.ReadVInt();
            }
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.AVATAR_RESPONSE;
        }
    }
}