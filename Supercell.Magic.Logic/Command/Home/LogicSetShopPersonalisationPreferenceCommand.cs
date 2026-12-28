namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Turns the personal offers of the shop on or off.</summary>
    public sealed class LogicSetShopPersonalisationPreferenceCommand : LogicCommand
    {
        private bool m_enabled;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_enabled = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_enabled);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_SHOP_PERSONALISATION_PREFERENCE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetShopPersonalisationPreferenceCommand::execute (0x100903FC4)
            if (level.GetState() != 1)
            {
                return -1;
            }

            level.SetShopPersonalisation(this.m_enabled);
            level.GetGameListener().ChangedShopPersonalisationPreference(this.m_enabled);
            return 0;
        }
    }
}
