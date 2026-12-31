namespace Supercell.Magic.Logic.Message.League
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForLegendLeagueSeasonDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 16734;

        public AskForLegendLeagueSeasonDataMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 78;
    }
}
