namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Titan.DataStream;

    /// <summary>War asks the owning Game session for current player state before admitting any battle action.</summary>
    public sealed class PrepareWarBattleMessage : ServerSessionMessage
    {
        public long AccountId { get; set; }
        public short Action { get; set; }
        public long TargetId { get; set; }
        public long RequestedWarId { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.PREPARE_WAR_BATTLE;

        public override void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.AccountId);
            stream.WriteShort(this.Action);
            stream.WriteLongLong(this.TargetId);
            stream.WriteLongLong(this.RequestedWarId);
        }

        public override void Decode(ByteStream stream)
        {
            this.AccountId = stream.ReadLongLong();
            this.Action = stream.ReadShort();
            this.TargetId = stream.ReadLongLong();
            this.RequestedWarId = stream.ReadLongLong();
        }
    }
}
