namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The country that sets the prices for the player.</summary>
    public sealed class LogicUpdatePricingCountryServerCommand : LogicServerCommand
    {
        private string m_pricingCountry;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_pricingCountry = stream.ReadString(64);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteString(this.m_pricingCountry);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_PRICING_COUNTRY_SERVER;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicUpdatePricingCountryServerCommand::execute (0x1009A8BF8)
            if (level == null)
            {
                return -1;
            }

            if (level.GetState() != 1)
            {
                return -2;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -3;
            }

            if (this.m_pricingCountry != null)
            {
                playerAvatar.SetPricingCountry(this.m_pricingCountry);
            }

            return 0;
        }
    }
}
