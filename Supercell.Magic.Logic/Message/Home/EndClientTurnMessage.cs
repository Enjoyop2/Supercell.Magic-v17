namespace Supercell.Magic.Logic.Message.Home
{
    public class EndClientTurnMessage : BaseEndClientTurnMessage
    {
        public const int MESSAGE_TYPE = 13808;

        public EndClientTurnMessage() : this(0)
        {
            // EndClientTurnMessage.
        }

        public EndClientTurnMessage(short messageVersion) : base(messageVersion)
        {
            // EndClientTurnMessage.
        }

        public override short GetMessageType()
        {
            return EndClientTurnMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }
    }
}