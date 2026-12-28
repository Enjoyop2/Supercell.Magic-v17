namespace Supercell.Magic.Logic.Message.Alliance
{
    using Supercell.Magic.Titan.Message;

    /// <summary>Game.i64 encode at 0x100c477ec.</summary>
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

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 11;

        public override void Destruct()
        {
            base.Destruct();
        }
    }
}
