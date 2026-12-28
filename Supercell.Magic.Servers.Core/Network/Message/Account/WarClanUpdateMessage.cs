namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Logic.Message.Alliance.War;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Message;

    /// <summary>One clan's view. Village snapshots and private data for the other clan stay on War.</summary>
    public sealed class WarClanUpdateMessage : ServerAccountMessage
    {
        public long WarId { get; set; }
        public long Version { get; set; }
        public AllianceWarHeaderData Header { get; set; }
        public int StartingLevel { get; set; }
        public int Result { get; set; } = -1;
        public int Experience { get; set; }
        public AllianceWarDataMessage Map { get; set; }
        public List<(long LiveReplayId, PiranhaMessage Message)> Events { get; } = new();

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_CLAN_UPDATE;

        public override void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.WarId);
            stream.WriteLongLong(this.Version);
            stream.WriteBoolean(this.Header != null);
            this.Header?.Encode(stream);
            stream.WriteVInt(this.StartingLevel);
            stream.WriteVInt(this.Result);
            stream.WriteVInt(this.Experience);
            stream.WriteBoolean(this.Map != null);
            if (this.Map != null)
                Write(stream, this.Map);

            stream.WriteVInt(this.Events.Count);
            foreach (var (id, message) in this.Events)
            {
                stream.WriteLongLong(id);
                stream.WriteBoolean(message is AllianceWarAttackResultsMessage);
                Write(stream, message);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.WarId = stream.ReadLongLong();
            this.Version = stream.ReadLongLong();
            this.Header = stream.ReadBoolean() ? new AllianceWarHeaderData() : null;
            this.Header?.Decode(stream);
            this.StartingLevel = stream.ReadVInt();
            this.Result = stream.ReadVInt();
            this.Experience = stream.ReadVInt();
            this.Map = stream.ReadBoolean() ? new AllianceWarDataMessage() : null;
            if (this.Map != null)
                Read(stream, this.Map);

            this.Events.Clear();
            int count = stream.ReadVInt();
            if (count is < 0 or > 200)
                throw new ArgumentOutOfRangeException(nameof(count));
            for (int i = 0; i < count; i++)
            {
                long id = stream.ReadLongLong();
                PiranhaMessage message = stream.ReadBoolean() ? new AllianceWarAttackResultsMessage() : new AllianceWarAttackEventMessage();
                Read(stream, message);
                this.Events.Add((id, message));
            }
        }

        private static void Write(ByteStream stream, PiranhaMessage message)
        {
            if (message.GetEncodingLength() == 0)
                message.Encode();
            stream.WriteBytes(message.GetMessageBytes(), message.GetEncodingLength());
        }

        private static void Read(ByteStream stream, PiranhaMessage message)
        {
            int length = stream.ReadBytesLength();
            message.GetByteStream().SetByteArray(stream.ReadBytes(length, 0xFFFFFF), length);
        }
    }
}
