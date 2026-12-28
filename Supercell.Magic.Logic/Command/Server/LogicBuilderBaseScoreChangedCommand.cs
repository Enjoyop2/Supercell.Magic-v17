namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The trophies of the player in the Builder Base.</summary>
    public sealed class LogicBuilderBaseScoreChangedCommand : LogicServerCommand
    {
        private int m_score;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_score = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteInt(this.m_score);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUILDER_BASE_SCORE_CHANGED;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuilderBaseScoreChangedCommand::execute (0x1009860C4)
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar == null)
            {
                return -1;
            }

            playerAvatar.SetBuilderBaseTrophies(this.m_score);
            playerAvatar.GetChangeListener().Slot1224(1, 1);
            return 0;
        }
    }
}
