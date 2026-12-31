namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForLeagueSeasonDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 12020;

        public AskForLeagueSeasonDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 73;
    }
}
