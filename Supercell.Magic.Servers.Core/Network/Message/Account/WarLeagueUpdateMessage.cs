namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using System;
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Message;

    // Stream requests a fresh snapshot on reconnect. War can also publish changes to the whole clan.
    public sealed class WarLeagueUpdateMessage : ServerAccountMessage
    {
        public long Player { get; set; }
        public long Version { get; set; }
        public int Tier { get; set; }
        public List<AllianceWarHeaderData> Headers { get; } = new();
        public List<PiranhaMessage> Messages { get; } = new();

        public override ServerMessageType GetMessageType() => ServerMessageType.WAR_LEAGUE_UPDATE;

        public override void Encode(ByteStream stream)
        {
            stream.WriteLongLong(this.Player);
            stream.WriteLongLong(this.Version);
            stream.WriteVInt(this.Tier);
            stream.WriteVInt(this.Headers.Count);
            foreach (var header in this.Headers)
                header.Encode(stream);
            stream.WriteVInt(this.Messages.Count);
            foreach (var message in this.Messages)
            {
                if (message.GetEncodingLength() == 0)
                    message.Encode();
                stream.WriteShort(message.GetMessageType());
                stream.WriteBytes(message.GetMessageBytes(), message.GetEncodingLength());
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.Player = stream.ReadLongLong();
            this.Version = stream.ReadLongLong();
            this.Tier = stream.ReadVInt();
            int count = stream.ReadVInt();
            if (count is < 0 or > 8)
                throw new ArgumentOutOfRangeException(nameof(count));
            for (int i = 0; i < count; i++)
            {
                var header = new AllianceWarHeaderData();
                header.Decode(stream);
                this.Headers.Add(header);
            }
            count = stream.ReadVInt();
            if (count is < 0 or > 2)
                throw new ArgumentOutOfRangeException(nameof(count));
            for (int i = 0; i < count; i++)
            {
                var message = LogicMagicMessageFactory.Instance.CreateMessageByType(stream.ReadShort());
                int length = stream.ReadBytesLength();
                message.GetByteStream().SetByteArray(stream.ReadBytes(length, 0xFFFFFF), length);
                this.Messages.Add(message);
            }
        }
    }
}
