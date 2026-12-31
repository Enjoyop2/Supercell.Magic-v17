namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicConfirmParentalConsentCommand : LogicCommand
    {
        private string m_value16 = string.Empty;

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
            level.SetParentalConsent(true);
            return 0;
        }
    }
}
