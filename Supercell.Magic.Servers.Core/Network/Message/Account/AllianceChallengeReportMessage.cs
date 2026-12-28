namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceChallengeReportMessage : ServerAccountMessage
    {
        public LogicLong StreamId { get; set; }
        public LogicLong LiveReplayId { get; set; }

        // Stream allocates the saved replay ID and commits both documents together.
        // A challenge that failed to load has neither a replay nor a result.
        public string ReplayJSON { get; set; }
        public string BattleLog { get; set; }

        // The chat entry of a Builder Base challenge shows these instead of the log.
        public string AttackerName { get; set; }
        public int Stars { get; set; }
        public int Destruction { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(this.StreamId);
            stream.WriteBoolean(this.LiveReplayId != null);
            if (this.LiveReplayId != null)
                stream.WriteLong(this.LiveReplayId);
            stream.WriteString(this.ReplayJSON);
            stream.WriteString(this.BattleLog);
            stream.WriteString(this.AttackerName);
            stream.WriteVInt(this.Stars);
            stream.WriteVInt(this.Destruction);
        }

        public override void Decode(ByteStream stream)
        {
            this.StreamId = stream.ReadLong();
            this.LiveReplayId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.ReplayJSON = stream.ReadString(900000);
            this.BattleLog = stream.ReadString(900000);
            if (stream.IsAtEnd())
                return; // A result that an older server saved.
            this.AttackerName = stream.ReadString(900000);
            this.Stars = stream.ReadVInt();
            this.Destruction = stream.ReadVInt();
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.ALLIANCE_CHALLENGE_REPORT;
        }
    }
}