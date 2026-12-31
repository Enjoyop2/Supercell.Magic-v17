namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Message.Home;

    public sealed class EditModeEndClientTurnMessage : BaseEndClientTurnMessage
    {
        public const int MESSAGE_TYPE = 17425;

        public EditModeEndClientTurnMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;
    }
}
