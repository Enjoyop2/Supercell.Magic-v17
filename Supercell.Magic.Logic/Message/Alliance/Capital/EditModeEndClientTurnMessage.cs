namespace Supercell.Magic.Logic.Message.Alliance.Capital
{
    using Supercell.Magic.Logic.Message.Home;

    /// <summary>v17.360.13 EditModeEndClientTurnMessage (vtable 0x10177C238).</summary>
    public sealed class EditModeEndClientTurnMessage : BaseEndClientTurnMessage
    {
        public const int MESSAGE_TYPE = 15567;

        public EditModeEndClientTurnMessage() : base(0) { }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 55;
    }
}
