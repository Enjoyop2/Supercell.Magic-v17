namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Remembers whether the player donates with gems.</summary>
    public sealed class LogicSetDonationTypePreferenceCommand : LogicCommand
    {
        private const int DONATE_WITH_GEMS = 158; // row of variables.csv

        private bool m_donateWithGems;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_donateWithGems = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteBoolean(this.m_donateWithGems);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_DONATION_TYPE_PREFERENCE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetDonationTypePreferenceCommand::execute (0x1008EC854)
            level.GetPlayerAvatar().SetVariableById(LogicSetDonationTypePreferenceCommand.DONATE_WITH_GEMS, this.m_donateWithGems ? 1 : 0);
            return 0;
        }
    }
}
