namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>A parent agrees that the player may play.</summary>
    public sealed class LogicConfirmParentalConsentCommand : LogicCommand
    {
        private string m_value16;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_value16 = stream.ReadStringReference(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteStringReference(this.m_value16);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CONFIRM_PARENTAL_CONSENT;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicConfirmParentalConsentCommand::execute (0x10086F8E8)
            level.SetParentalConsent(true);
            return 0;
        }
    }
}
