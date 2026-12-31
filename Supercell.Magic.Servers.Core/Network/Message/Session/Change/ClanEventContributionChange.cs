namespace Supercell.Magic.Servers.Core.Network.Message.Session.Change
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;

    public sealed class ClanEventContributionChange : AvatarChange
    {
        // Retries keep the original contribution ID.
        public long Receipt { get; private set; } = System.Random.Shared.NextInt64(1, long.MaxValue);
        public long ClanId { get; set; }
        public int EventId { get; set; }
        public int Count { get; set; }

        public override AvatarChangeType GetAvatarChangeType() => AvatarChangeType.CLAN_EVENT_CONTRIBUTION;

        public override void Encode(ByteStream stream)
        {
            stream.WriteVInt(this.EventId);
            stream.WriteVInt(this.Count);
            stream.WriteLongLong(this.Receipt);
            stream.WriteLongLong(this.ClanId);
        }

        public override void Decode(ByteStream stream)
        {
            this.EventId = stream.ReadVInt();
            this.Count = stream.ReadVInt();
            this.Receipt = stream.ReadLongLong();
            this.ClanId = stream.ReadLongLong();
        }

        public override void ApplyAvatarChange(LogicClientAvatar avatar) { }
        public override void ApplyAvatarChange(AllianceMemberEntry memberEntry) { }
    }
}
