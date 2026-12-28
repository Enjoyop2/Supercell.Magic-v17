namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Turns the training of the units that a battle used up on or off.</summary>
    public sealed class LogicToggleAutomaticTrainingCommand : LogicCommand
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
            return LogicCommandType.TOGGLE_AUTOMATIC_TRAINING;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicToggleAutomaticTrainingCommand::execute (0x100937120)
            level.SetAutomaticTraining(this.m_enabled);
            return 0;
        }
    }
}
