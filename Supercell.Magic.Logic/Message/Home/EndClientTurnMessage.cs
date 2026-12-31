namespace Supercell.Magic.Logic.Message.Home
{
    public class EndClientTurnMessage : BaseEndClientTurnMessage
    {
        public const int MESSAGE_TYPE = 10307;

        public EndClientTurnMessage() : this(0)
        {
            // EndClientTurnMessage.
        }

        public EndClientTurnMessage(short messageVersion) : base(messageVersion)
        {
            // EndClientTurnMessage.
        }

        public override int GetMessageType()
        {
            return EndClientTurnMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }
    }
}