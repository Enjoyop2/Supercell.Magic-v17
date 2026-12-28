namespace Supercell.Magic.Servers.Core.Network.Message.Core
{
    using Supercell.Magic.Servers.Core.Database.Document;
    using Supercell.Magic.Titan.DataStream;

    public class ScoringSyncMessage : ServerCoreMessage
    {
        public SeasonDocument CurrentSeasonDocument { get; set; }
        public SeasonDocument LastSeasonDocument { get; set; }

        public override void Encode(ByteStream stream)
        {
            ServerDocument.Encode(stream, this.CurrentSeasonDocument);

            if (this.LastSeasonDocument != null)
            {
                stream.WriteBoolean(true);
                ServerDocument.Encode(stream, this.LastSeasonDocument);
            }
            else
            {
                stream.WriteBoolean(false);
            }
        }

        public override void Decode(ByteStream stream)
        {
            this.CurrentSeasonDocument = ServerDocument.Decode<SeasonDocument>(stream);

            if (stream.ReadBoolean())
            {
                this.LastSeasonDocument = ServerDocument.Decode<SeasonDocument>(stream);
            }
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.SCORING_SYNC;
        }
    }
}