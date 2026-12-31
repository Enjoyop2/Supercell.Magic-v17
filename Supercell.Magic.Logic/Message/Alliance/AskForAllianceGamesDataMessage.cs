namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    public sealed class AskForAllianceGamesDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 10405;


        public AskForAllianceGamesDataMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();
        }

        public override void Encode()
        {
            base.Encode();
        }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
        }
    }
}
