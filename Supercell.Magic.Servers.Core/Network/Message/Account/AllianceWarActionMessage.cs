namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using System;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A validated Home listener callback addressed to the player's clan.</summary>
    public sealed class AllianceWarActionMessage : ServerAccountMessage
    {
        public LogicCommandType Action { get; set; }
        public long MemberId { get; set; }
        public long TargetId { get; set; }
        public long EntryId { get; set; }
        public long[] Included { get; set; } = Array.Empty<long>();
        public long[] Excluded { get; set; } = Array.Empty<long>();
        public string Text { get; set; }
        public int WarSize { get; set; }
        public int Preparation { get; set; }
        public int Duration { get; set; }
        public int Attacks { get; set; }
        public int ModifierId { get; set; }
        public bool Selected { get; set; }

        public override ServerMessageType GetMessageType() => ServerMessageType.ALLIANCE_WAR_ACTION;

        public override void Encode(ByteStream stream)
        {
            stream.WriteInt((int)this.Action);
            stream.WriteLongLong(this.MemberId);
            stream.WriteLongLong(this.TargetId);
            stream.WriteLongLong(this.EntryId);
            stream.WriteVInt(this.Included.Length);
            foreach (long id in this.Included)
                stream.WriteLongLong(id);
            stream.WriteVInt(this.Excluded.Length);
            foreach (long id in this.Excluded)
                stream.WriteLongLong(id);
            stream.WriteString(this.Text);
            if (this.Action == LogicCommandType.JOIN_ALLIANCE_WAR_LEAGUE)
                stream.WriteVInt(this.WarSize);
            stream.WriteInt(this.Preparation);
            stream.WriteInt(this.Duration);
            stream.WriteInt(this.Attacks);
            stream.WriteInt(this.ModifierId);
            stream.WriteBoolean(this.Selected);
        }

        private static long[] ReadMembers(ByteStream stream)
        {
            int count = stream.ReadVInt();
            if (count is < 0 or > 50)
                throw new ArgumentOutOfRangeException(nameof(count));

            long[] ids = new long[count];
            for (int i = 0; i < count; i++)
                ids[i] = stream.ReadLongLong();
            return ids;
        }

        public override void Decode(ByteStream stream)
        {
            this.Action = (LogicCommandType)stream.ReadInt();
            this.MemberId = stream.ReadLongLong();
            this.TargetId = stream.ReadLongLong();
            this.EntryId = stream.ReadLongLong();
            this.Included = ReadMembers(stream);
            this.Excluded = ReadMembers(stream);
            this.Text = stream.ReadString(900000);
            if (this.Action == LogicCommandType.JOIN_ALLIANCE_WAR_LEAGUE)
                this.WarSize = stream.ReadVInt();
            this.Preparation = stream.ReadInt();
            this.Duration = stream.ReadInt();
            this.Attacks = stream.ReadInt();
            this.ModifierId = stream.ReadInt();
            this.Selected = stream.ReadBoolean();
        }
    }
}
