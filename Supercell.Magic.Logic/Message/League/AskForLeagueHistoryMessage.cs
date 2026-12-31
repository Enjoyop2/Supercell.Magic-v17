namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForLeagueHistoryMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 11963;

        public AskForLeagueHistoryMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;
    }
}
