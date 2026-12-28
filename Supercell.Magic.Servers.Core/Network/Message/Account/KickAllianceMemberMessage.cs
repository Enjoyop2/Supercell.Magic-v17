namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>A member of the clan (the account of the message) kicks another one.</summary>
    public class KickAllianceMemberMessage : ServerAccountMessage
    {
        public LogicLong MemberId { get; set; }
        public LogicLong KickedMemberId { get; set; }

        /// <summary>The text for the kicked player. It is null when there is none.</summary>
        public string Message { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(this.MemberId);
            stream.WriteLong(this.KickedMemberId);
            stream.WriteString(this.Message);
        }

        public override void Decode(ByteStream stream)
        {
            this.MemberId = stream.ReadLong();
            this.KickedMemberId = stream.ReadLong();
            this.Message = stream.ReadString(900000);
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.KICK_ALLIANCE_MEMBER;
        }
    }
}
