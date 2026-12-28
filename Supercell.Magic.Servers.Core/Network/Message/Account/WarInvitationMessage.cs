namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Stream owns the two chat entries. War owns the roster and the matching invitation.</summary>
    public sealed class WarInvitationMessage : ServerAccountMessage
    {
        public WarInvitationAction Operation { get; set; }
        public AllianceWarActionMessage Request { get; set; }
        public int TeamSize { get; set; }
        public AllianceWarEntry Preview { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_INVITATION;

        public override void Encode(ByteStream stream)
        {
            stream.WriteVInt((int)this.Operation);
            this.Request.Encode(stream);
            if (this.Operation == WarInvitationAction.Publish)
                stream.WriteVInt(this.TeamSize);
            if (this.Operation == WarInvitationAction.PreviewResult)
            {
                stream.WriteBoolean(this.Preview != null);
                this.Preview?.Encode(stream);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.Operation = (WarInvitationAction)stream.ReadVInt();
            this.Request = new AllianceWarActionMessage { AccountId = this.AccountId };
            this.Request.Decode(stream);
            if (this.Operation == WarInvitationAction.Publish)
                this.TeamSize = stream.ReadVInt();
            if (this.Operation == WarInvitationAction.PreviewResult && stream.ReadBoolean())
            {
                this.Preview = new AllianceWarEntry();
                this.Preview.Decode(stream);
            }
        }
    }
}
